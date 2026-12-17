// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text.Json;

namespace AmericasLauncher.Services;

public sealed record LauncherUpdateResult(
    bool HasRelease,
    bool IsUpdateAvailable,
    string? LatestVersion,
    string? ReleaseUrl,
    string? DownloadUrl,
    string? ReleaseNotes,
    string Message,
    long AssetSize = 0,
    string? Sha256 = null);

/// <summary>
/// Self-update from the GitHub releases (the win-x64 zip release.yml publishes: AmericasLauncher.exe plus Data\).
/// A running exe can't be overwritten but it can be renamed, so the files are swapped in place: each old file
/// becomes *.update-old and the new one is copied next to it (rolled back if a copy fails half way). The new
/// version is then started with "--wait-pid &lt;pid&gt;"; once this process has exited it deletes the *.update-old files.
/// The player's settings live in %LocalAppData%\AmericasLauncher, so the install folder only holds release files.
/// </summary>
public sealed class LauncherUpdateService
{
    /// <summary>
    /// Version of the running launcher. It is read from the assembly, which gets it from
    /// &lt;Version&gt; in the .csproj (the release workflow sets it from the git tag),
    /// so it can never get out of sync with the release.
    /// </summary>
    public static readonly string CurrentVersionString = GetCurrentVersion();

    private static string GetCurrentVersion()
    {
        var v = typeof(LauncherUpdateService).Assembly.GetName().Version;
        return v == null ? "0.0.0" : $"{v.Major}.{v.Minor}.{Math.Max(v.Build, 0)}";
    }

    private const string Repo = "isaac-btw/AmericasLauncher";
    private const string MainActionsApi = $"https://api.github.com/repos/{Repo}/actions/runs?branch=main&status=success&per_page=1";
    private const string NightlyPrefix = $"https://nightly.link/{Repo}/";
    private const string DevArtifactZipUrl = $"https://nightly.link/{Repo}/workflows/build/main/AmericasLauncher-win-x64.zip";
    private static string DevCommitFilePath => Path.Combine(DataDir, "dev-commit.txt");
    private static string? _pendingDevSha;
    private const string LatestReleaseApi = $"https://api.github.com/repos/{Repo}/releases/latest";

    /// <summary>
    /// The web page redirects to /releases/tag/&lt;tag&gt; of the newest release. github.com pages are not counted
    /// against the API's rate limit (60 requests an hour per IP without a token), so this is the fallback when the
    /// API answers 403/429.
    /// </summary>
    private const string LatestReleasePage = $"https://github.com/{Repo}/releases/latest";

    private const string ExeName = "AmericasLauncher.exe";
    private const string OldSuffix = ".update-old";
    private const string StageSuffix = ".new";

    private static void TryDelete(string path)
    {
        try { if (File.Exists(path)) File.Delete(path); }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { }
    }

    /// <summary>"--wait-pid &lt;pid&gt;": the updated launcher waits for the old one to exit, then cleans up.</summary>
    public const string WaitPidArg = "--wait-pid";

    private static readonly HttpClient Http = CreateClient();

    private static HttpClient CreateClient()
    {
        var client = new HttpClient { Timeout = TimeSpan.FromMinutes(10) };
        client.DefaultRequestHeaders.UserAgent.ParseAdd($"AmericasLauncher/{CurrentVersionString}");
        client.DefaultRequestHeaders.Accept.ParseAdd("application/vnd.github+json");
        return client;
    }

    private static string DataDir =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AmericasLauncher");

    /// <summary>The *.update-old files the last update left behind, deleted on the next start.</summary>
    private static string CleanupListPath => Path.Combine(DataDir, "update-cleanup.txt");

    /// <summary>
    /// The folder of the real exe on disk. Environment.ProcessPath is correct for single-file publish too,
    /// where AppContext.BaseDirectory can point to a temp extraction folder.
    /// </summary>
    public static string InstallDir
    {
        get
        {
            var exe = Environment.ProcessPath;
            if (string.IsNullOrEmpty(exe) || !File.Exists(exe)) exe = Path.Combine(AppContext.BaseDirectory, ExeName);
            return Path.GetDirectoryName(exe)!;
        }
    }

    /// <summary>
    /// False when running from the source tree (dotnet run / bin\Debug): installing there would overwrite the build
    /// output, so the update opens the release page instead.
    /// </summary>
    public static bool CanSelfUpdate
    {
        get
        {
            for (var dir = new DirectoryInfo(InstallDir); dir != null; dir = dir.Parent)
                if (File.Exists(Path.Combine(dir.FullName, "AmericasLauncher.csproj"))) return false;
            return true;
        }
    }

    public async Task<LauncherUpdateResult> CheckForUpdateAsync(CancellationToken ct = default)
    {
        using var resp = await Http.GetAsync(MainActionsApi, ct);
        if (!resp.IsSuccessStatusCode)
        {
            return new LauncherUpdateResult(
                HasRelease: false,
                IsUpdateAvailable: false,
                LatestVersion: null,
                ReleaseUrl: $"https://github.com/{Repo}/actions?query=branch%3Amain",
                DownloadUrl: null,
                ReleaseNotes: null,
                Message: $"Could not check main branch builds (HTTP {(int)resp.StatusCode}).");
        }

        using var doc = JsonDocument.Parse(await resp.Content.ReadAsStringAsync(ct));
        if (!doc.RootElement.TryGetProperty("workflow_runs", out var runs) || runs.GetArrayLength() == 0)
            return NoRelease();

        var latestRun = runs[0];
        var fullSha = latestRun.TryGetProperty("head_sha", out var shaEl) ? shaEl.GetString() ?? "" : "";
        var shortSha = fullSha.Length > 7 ? fullSha[..7] : fullSha;
        var title = latestRun.TryGetProperty("display_title", out var titleEl) ? titleEl.GetString() ?? "" : "";
        var htmlUrl = latestRun.TryGetProperty("html_url", out var urlEl) ? urlEl.GetString() : $"https://github.com/{Repo}/actions";

        var currentSha = "";
        try { if (File.Exists(DevCommitFilePath)) currentSha = File.ReadAllText(DevCommitFilePath).Trim(); } catch { }

        _pendingDevSha = shortSha;
        var isNew = !string.IsNullOrWhiteSpace(shortSha) && !string.Equals(currentSha, shortSha, StringComparison.OrdinalIgnoreCase);

        if (isNew)
        {
            var curLabel = string.IsNullOrWhiteSpace(currentSha) ? "dev" : currentSha;
            return new LauncherUpdateResult(
                HasRelease: true,
                IsUpdateAvailable: true,
                LatestVersion: shortSha,
                ReleaseUrl: htmlUrl,
                DownloadUrl: DevArtifactZipUrl,
                ReleaseNotes: $"Latest main commit ({shortSha}):\n{title}",
                Message: $"New main build available: {shortSha} (current: {curLabel}).");
        }

        return new LauncherUpdateResult(
            HasRelease: true,
            IsUpdateAvailable: false,
            LatestVersion: shortSha,
            ReleaseUrl: htmlUrl,
            DownloadUrl: DevArtifactZipUrl,
            ReleaseNotes: title,
            Message: $"You are up to date (main @ {shortSha}).");
    }

    private async Task<LauncherUpdateResult> LegacyCheckForUpdateAsync(CancellationToken ct = default)
    {
        using var resp = await Http.GetAsync(LatestReleaseApi, ct);
        if (resp.StatusCode == HttpStatusCode.NotFound) return NoRelease();

        if (resp.StatusCode is HttpStatusCode.Forbidden or HttpStatusCode.TooManyRequests)
        {
            var reset = RateLimitResetNote(resp);
            LogProblem($"update check: the GitHub API answered {(int)resp.StatusCode}{reset}, using the release page instead");
            try
            {
                return await CheckViaReleasePageAsync(ct);
            }
            catch (Exception ex) when ((ex is HttpRequestException or TaskCanceledException) && !ct.IsCancellationRequested)
            {
                LogProblem("update check: the release page fallback failed: " + ex.Message);
                throw new HttpRequestException(
                    $"GitHub's request limit for this network was reached{reset}. Please try again later.", ex, resp.StatusCode);
            }
        }

        resp.EnsureSuccessStatusCode();
        using var doc = JsonDocument.Parse(await resp.Content.ReadAsStringAsync(ct));
        var root = doc.RootElement;

        var tag = Str(root, "tag_name")?.Trim() ?? "";
        var url = Str(root, "html_url");
        var notes = Str(root, "body");
        var asset = FindZipAsset(root);
        var downloadUrl = asset is { } a ? Str(a, "browser_download_url") : null;
        long size = asset is { } s && s.TryGetProperty("size", out var sizeEl) && sizeEl.TryGetInt64(out var n) ? n : 0;
        // GitHub adds "digest": "sha256:<hex>" to every asset; the download is checked against it.
        var digest = asset is { } d ? Str(d, "digest") : null;
        var sha256 = digest != null && digest.StartsWith("sha256:", StringComparison.OrdinalIgnoreCase)
            ? digest[7..].ToLowerInvariant()
            : null;

        return Compare(tag, url, downloadUrl, notes, size, sha256);
    }

    /// <summary>
    /// The same check without the API: the tag comes from where the release page redirects to, and the zip is the
    /// one release.yml uploads (AmericasLauncher-&lt;tag&gt;-win-x64.zip). A HEAD request tells whether it is there
    /// yet and its size, which the download is checked against. The API's SHA-256 digest is not available here.
    /// </summary>
    private static async Task<LauncherUpdateResult> CheckViaReleasePageAsync(CancellationToken ct)
    {
        Uri? page;
        using (var req = HeadRequest(LatestReleasePage, "text/html"))
        using (var resp = await Http.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, ct))
        {
            if (resp.StatusCode == HttpStatusCode.NotFound) return NoRelease();
            resp.EnsureSuccessStatusCode();
            page = resp.RequestMessage?.RequestUri;
        }

        // Without any release, GitHub redirects to /releases instead of /releases/tag/<tag>.
        const string marker = "/releases/tag/";
        var path = page?.AbsolutePath ?? "";
        var at = path.IndexOf(marker, StringComparison.OrdinalIgnoreCase);
        if (page == null || at < 0) return NoRelease();
        var tag = Uri.UnescapeDataString(path[(at + marker.Length)..].Trim('/'));
        if (tag.Length == 0) return NoRelease();

        var escapedTag = Uri.EscapeDataString(tag);
        var zipUrl = $"https://github.com/{Repo}/releases/download/{escapedTag}/AmericasLauncher-{escapedTag}-win-x64.zip";
        string? downloadUrl = null;
        long size = 0;
        using (var req = HeadRequest(zipUrl, "*/*"))
        using (var resp = await Http.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, ct))
        {
            // Not there yet (the release workflow is still uploading it): reported like a release without its zip.
            if (resp.IsSuccessStatusCode)
            {
                downloadUrl = zipUrl;
                size = resp.Content.Headers.ContentLength ?? 0;
            }
        }

        return Compare(tag, page.GetLeftPart(UriPartial.Path), downloadUrl, null, size, null);
    }

    /// <summary>
    /// A HEAD request to github.com. It sets its own Accept header: the client's default (the API's JSON type)
    /// makes some github.com pages answer 406.
    /// </summary>
    private static HttpRequestMessage HeadRequest(string url, string accept)
    {
        var req = new HttpRequestMessage(HttpMethod.Head, url);
        req.Headers.Accept.ParseAdd(accept);
        return req;
    }

    private static LauncherUpdateResult NoRelease() => new(
        HasRelease: false,
        IsUpdateAvailable: false,
        LatestVersion: null,
        ReleaseUrl: null,
        DownloadUrl: null,
        ReleaseNotes: null,
        Message: $"No releases published yet (current: v{CurrentVersionString}).");

    private static LauncherUpdateResult Compare(string tag, string? url, string? downloadUrl, string? notes, long size, string? sha256)
    {
        LauncherUpdateResult Result(bool available, string message) =>
            new(true, available, tag, url, downloadUrl, notes, message, size, sha256);

        if (Version.TryParse(tag.TrimStart('v', 'V'), out var remoteVer) &&
            Version.TryParse(CurrentVersionString, out var currentVer))
        {
            return Norm(remoteVer) > Norm(currentVer)
                ? Result(true, $"Update available: {tag} (current: v{CurrentVersionString}).")
                : Result(false, $"You are up to date (v{CurrentVersionString}).");
        }

        return Result(false, $"Latest release: {tag} (current: v{CurrentVersionString}).");
    }

    /// <summary>" (resets at 14:05)" from the X-RateLimit-Reset header (Unix seconds), or "" when it is missing.</summary>
    private static string RateLimitResetNote(HttpResponseMessage resp)
    {
        if (resp.Headers.TryGetValues("X-RateLimit-Reset", out var values) &&
            long.TryParse(values.FirstOrDefault(), out var unix))
            return $" (resets at {DateTimeOffset.FromUnixTimeSeconds(unix).ToLocalTime():HH:mm})";
        return "";
    }

    /// <summary>Releases are Windows-only: the win-x64 zip, or any zip (pre-v1.7.0 single-asset releases).</summary>
    private static JsonElement? FindZipAsset(JsonElement release)
    {
        if (!release.TryGetProperty("assets", out var assets) || assets.ValueKind != JsonValueKind.Array) return null;
        JsonElement? anyZip = null;
        foreach (var asset in assets.EnumerateArray())
        {
            var name = Str(asset, "name") ?? "";
            if (!name.EndsWith(".zip", StringComparison.OrdinalIgnoreCase) || Str(asset, "browser_download_url") == null) continue;
            if (name.Contains("win-x64", StringComparison.OrdinalIgnoreCase)) return asset;
            anyZip ??= asset;
        }
        return anyZip;
    }

    private static string? Str(JsonElement e, string name) =>
        e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;

    /// <summary>Compares major.minor.build only (assembly versions carry a 4th part, tags don't).</summary>
    private static Version Norm(Version v) => new(v.Major, Math.Max(0, v.Minor), Math.Max(0, v.Build));

    /// <summary>Writes an update problem to %LocalAppData%\AmericasLauncher\update.log. Never throws.</summary>
    public static void LogProblem(string text)
    {
        try
        {
            Directory.CreateDirectory(DataDir);
            File.AppendAllText(Path.Combine(DataDir, "update.log"), $"[{DateTime.Now}] v{CurrentVersionString}: {text}{Environment.NewLine}");
        }
        catch { /* logging must never break the launcher */ }
    }

    /// <summary>
    /// Downloads the release zip, checks it (size, SHA-256), swaps the files in place and starts the new version.
    /// The caller shuts the launcher down when this returns. On any failure the old version stays as it was.
    /// </summary>
    /// <summary>
    /// The Dev build comes through nightly.link, which answers 502/503/504 now and then while it fetches the artifact.
    /// Those answers are retried a few times with a growing pause; any other answer is returned as it is.
    /// </summary>
    private static async Task<HttpResponseMessage> GetDownloadWithRetryAsync(string url, Action<string> onStatus, CancellationToken ct)
    {
        if (!url.StartsWith(NightlyPrefix, StringComparison.Ordinal))
            return await Http.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, ct);

        const int attempts = 4;
        for (var attempt = 1; ; attempt++)
        {
            HttpResponseMessage? resp = null;
            try
            {
                resp = await Http.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, ct);
                var busy = resp.StatusCode is HttpStatusCode.InternalServerError or HttpStatusCode.BadGateway
                    or HttpStatusCode.ServiceUnavailable or HttpStatusCode.GatewayTimeout;
                if (!busy || attempt == attempts) return resp;
                LogProblem($"dev download: nightly.link answered {(int)resp.StatusCode}, attempt {attempt} of {attempts}");
            }
            catch (HttpRequestException ex) when (attempt < attempts && !ct.IsCancellationRequested)
            {
                LogProblem($"dev download: request failed ({ex.Message}), attempt {attempt} of {attempts}");
            }
            resp?.Dispose();
            onStatus($"Download server is busy, retrying ({attempt + 1} of {attempts})...");
            await Task.Delay(TimeSpan.FromSeconds(3 * attempt * attempt), ct);
        }
    }

    public async Task DownloadAndApplyUpdateAsync(LauncherUpdateResult release, Action<string> onStatus, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(release.DownloadUrl))
            throw new InvalidOperationException("This release has no download yet.");

        var work = Path.Combine(Path.GetTempPath(), "AmericasLauncherUpdate");
        if (Directory.Exists(work)) Directory.Delete(work, recursive: true);
        Directory.CreateDirectory(work);
        var zip = Path.Combine(work, "update.zip");

        onStatus("Downloading update...");
        using (var resp = await GetDownloadWithRetryAsync(release.DownloadUrl, onStatus, ct))
        {
            if (!resp.IsSuccessStatusCode && release.DownloadUrl.StartsWith(NightlyPrefix, StringComparison.Ordinal))
                throw new HttpRequestException(
                    $"The Dev download server (nightly.link) answered {(int)resp.StatusCode} several times in a row. " +
                    "Its artifact cache may be busy. Try again in a few minutes.", null, resp.StatusCode);
            resp.EnsureSuccessStatusCode();
            var total = resp.Content.Headers.ContentLength ?? release.AssetSize;
            await using var source = await resp.Content.ReadAsStreamAsync(ct);
            await using var file = File.Create(zip);
            var buffer = new byte[81920];
            long done = 0;
            var lastPercent = -1;
            int read;
            while ((read = await source.ReadAsync(buffer, ct)) > 0)
            {
                await file.WriteAsync(buffer.AsMemory(0, read), ct);
                done += read;
                var percent = total > 0 ? (int)(done * 100 / total) : -1;
                if (percent >= 0 && percent != lastPercent)
                {
                    lastPercent = percent;
                    onStatus($"Downloading update... {percent}%");
                }
            }
        }

        onStatus("Checking the download...");
        if (release.AssetSize > 0 && new FileInfo(zip).Length != release.AssetSize)
            throw new InvalidDataException("The download is incomplete.");
        if (release.Sha256 != null)
        {
            await using var file = File.OpenRead(zip);
            var hash = Convert.ToHexString(await SHA256.HashDataAsync(file, ct)).ToLowerInvariant();
            if (hash != release.Sha256) throw new InvalidDataException("The download does not match the release checksum.");
        }

        onStatus("Extracting update...");
        var staging = Path.Combine(work, "files");
        await Task.Run(() => ZipFile.ExtractToDirectory(zip, staging), ct);
        var newRoot = FindAppRoot(staging) ?? throw new InvalidDataException(
            $"{ExeName} was not found in the downloaded zip. The wrong platform zip may have been downloaded. Please update manually.");

        onStatus("Installing update...");
        var installDir = InstallDir;
        await Task.Run(() => Apply(newRoot, installDir), ct);

        onStatus("Restarting launcher...");
        try
        {
            if (!string.IsNullOrWhiteSpace(_pendingDevSha))
            {
                Directory.CreateDirectory(DataDir);
                File.WriteAllText(DevCommitFilePath, _pendingDevSha);
            }
        }
        catch { }
        Process.Start(new ProcessStartInfo(Path.Combine(installDir, ExeName), $"{WaitPidArg} {Environment.ProcessId}")
        {
            UseShellExecute = false,
            WorkingDirectory = installDir,
        });

        try { Directory.Delete(work, recursive: true); }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { /* %TEMP%, harmless */ }
    }

    /// <summary>The zip has the files at its root; tolerate one wrapping folder.</summary>
    private static string? FindAppRoot(string staging)
    {
        if (File.Exists(Path.Combine(staging, ExeName))) return staging;
        var dirs = Directory.GetDirectories(staging);
        return dirs.Length == 1 && File.Exists(Path.Combine(dirs[0], ExeName)) ? dirs[0] : null;
    }

    /// <summary>
    /// Copies the new files over the install folder. A file that exists (the running exe too) is renamed to
    /// *.update-old first; if any step fails, everything done so far is put back and the error is rethrown.
    /// </summary>
    private static void Apply(string newRoot, string installDir)
    {
        var sources = Directory.EnumerateFiles(newRoot, "*", SearchOption.AllDirectories).ToList();

        // Phase 1: copy every new file to "<target>.new" next to its target. The installed files are not touched here,
        // so a crash in this phase leaves a working install (only stray .new files, removed below on the next run).
        var staged = new List<string>();
        try
        {
            foreach (var source in sources)
            {
                var target = Path.Combine(installDir, Path.GetRelativePath(newRoot, source));
                Directory.CreateDirectory(Path.GetDirectoryName(target)!);
                var stage = target + StageSuffix;
                File.Copy(source, stage, overwrite: true);
                staged.Add(stage);
                if (new FileInfo(source).Length != new FileInfo(stage).Length)
                    throw new IOException($"The copy of {Path.GetFileName(source)} is incomplete.");
            }
        }
        catch
        {
            foreach (var stage in staged) TryDelete(stage);
            throw;
        }

        // Phase 2: swap them in. Each old file becomes *.update-old, so it can be put back if something fails.
        var done = new List<(string Target, string? Old)>();
        try
        {
            foreach (var source in sources)
            {
                var target = Path.Combine(installDir, Path.GetRelativePath(newRoot, source));
                string? old = null;
                if (File.Exists(target))
                {
                    old = target + OldSuffix;
                    if (File.Exists(old)) File.Delete(old);
                    File.Move(target, old);   // works for the running exe too
                }
                done.Add((target, old));
                File.Move(target + StageSuffix, target);
            }

            // The launcher cannot start without a readable Data\runners.json; a broken one is rolled back like a failed copy.
            var runners = Path.Combine(installDir, "Data", "runners.json");
            if (File.Exists(runners))
                System.Text.Json.JsonSerializer.Deserialize<List<Models.RunnerProfile>>(File.ReadAllText(runners));
        }
        catch
        {
            foreach (var stage in staged) TryDelete(stage);
            for (var i = done.Count - 1; i >= 0; i--)
            {
                var (target, old) = done[i];
                try
                {
                    if (File.Exists(target)) File.Delete(target);
                    if (old != null) File.Move(old, target);
                }
                catch (Exception e) when (e is IOException or UnauthorizedAccessException) { }
            }
            throw;
        }

        // remembered so the next start deletes them (only these: the install folder may be a shared one)
        try
        {
            Directory.CreateDirectory(DataDir);
            File.AppendAllLines(CleanupListPath, done.Where(d => d.Old != null).Select(d => d.Old!));
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { /* only leaves *.update-old files */ }
    }

    /// <summary>
    /// After a self-update: waits for the old process ("--wait-pid &lt;pid&gt;") to exit, so the settings it saves
    /// while closing are the ones this one loads, then deletes the *.update-old files it left (in the background).
    /// Never throws; a file still in use is tried again on the next start.
    /// </summary>
    public static void FinishUpdate(string[] args)
    {
        var i = Array.IndexOf(args, WaitPidArg);
        if (i >= 0 && i + 1 < args.Length && int.TryParse(args[i + 1], out var pid))
        {
            try
            {
                using var old = Process.GetProcessById(pid);
                old.WaitForExit(10000);
            }
            catch (Exception e) when (e is ArgumentException or InvalidOperationException) { /* already gone */ }
        }
        if (!File.Exists(CleanupListPath)) return;

        _ = Task.Run(() =>
        {
            try
            {

                var left = new List<string>();
                foreach (var file in File.ReadAllLines(CleanupListPath).Where(l => l.EndsWith(OldSuffix, StringComparison.OrdinalIgnoreCase)).Distinct())
                {
                    try { if (File.Exists(file)) File.Delete(file); }
                    catch (Exception e) when (e is IOException or UnauthorizedAccessException) { left.Add(file); }
                }
                if (left.Count == 0) File.Delete(CleanupListPath);
                else File.WriteAllLines(CleanupListPath, left);
            }
            catch (Exception e) { LogProblem("update cleanup failed: " + e.Message); }
        });
    }
}
