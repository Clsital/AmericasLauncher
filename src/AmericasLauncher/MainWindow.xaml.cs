using System.IO;
using System.IO.Compression;
using System.Net.Http;
using System.Threading.Tasks;
using System.Text.Json;
using System.Windows;

namespace AmericasLauncher;

public partial class MainWindow : Window
{
    private const string Repo = "isaac-btw/AmericasLauncher";
    private const string MainActionsApi = $"https://api.github.com/repos/{Repo}/actions/runs?branch=main&status=success&per_page=1";
    private const string DevArtifactZipUrl = $"https://nightly.link/{Repo}/workflows/build/main/AmericasLauncher-win-x64.zip";

    private static readonly HttpClient Http = CreateClient();
    private string? _latestSha;

    private static HttpClient CreateClient()
    {
        var c = new HttpClient { Timeout = TimeSpan.FromMinutes(10) };
        c.DefaultRequestHeaders.UserAgent.ParseAdd("AmericasLauncherDevUpdater/1.0");
        c.DefaultRequestHeaders.Accept.ParseAdd("application/vnd.github+json");
        return c;
    }

    private static string AppDir
    {
        get
        {
            var exe = Environment.ProcessPath;
            return string.IsNullOrEmpty(exe) ? AppContext.BaseDirectory : Path.GetDirectoryName(exe)!;
        }
    }

    private static string CommitFile => Path.Combine(AppDir, "dev-commit.txt");

    public MainWindow()
    {
        InitializeComponent();
    }

    private async void CheckUpdate_Click(object sender, RoutedEventArgs e)
    {
        CheckButton.IsEnabled = false;
        UpdateButton.IsEnabled = false;
        StatusText.Text = "Checking latest main build...";
        CommitText.Text = "";

        try
        {
            using var resp = await Http.GetAsync(MainActionsApi);
            resp.EnsureSuccessStatusCode();
            using var doc = JsonDocument.Parse(await resp.Content.ReadAsStringAsync());

            if (!doc.RootElement.TryGetProperty("workflow_runs", out var runs) || runs.GetArrayLength() == 0)
            {
                StatusText.Text = "No successful main builds found.";
                return;
            }

            var latest = runs[0];
            var fullSha = latest.TryGetProperty("head_sha", out var sEl) ? sEl.GetString() ?? "" : "";
            var shortSha = fullSha.Length > 7 ? fullSha[..7] : fullSha;
            var title = latest.TryGetProperty("display_title", out var tEl) ? tEl.GetString() ?? "" : "";

            var currentSha = File.Exists(CommitFile) ? File.ReadAllText(CommitFile).Trim() : "";
            _latestSha = shortSha;

            if (string.Equals(currentSha, shortSha, StringComparison.OrdinalIgnoreCase))
            {
                StatusText.Text = $"Up to date (main @ {shortSha}).";
                CommitText.Text = title;
                UpdateButton.IsEnabled = true; // allow re-install if desired
            }
            else
            {
                var cur = string.IsNullOrWhiteSpace(currentSha) ? "none" : currentSha;
                StatusText.Text = $"Update available: {shortSha} (installed: {cur})";
                CommitText.Text = title;
                UpdateButton.IsEnabled = true;
            }
        }
        catch (Exception ex)
        {
            StatusText.Text = "Check failed: " + ex.Message;
        }
        finally
        {
            CheckButton.IsEnabled = true;
        }
    }

    /// <summary>
    /// nightly.link answers 500/502/503/504 now and then, most often after several downloads in a row. Those answers
    /// are tried again a few times with a growing pause; any other answer is returned as it is.
    /// </summary>
    private static async Task<HttpResponseMessage> GetDownloadAsync(string url, Action<string> onStatus)
    {
        const int attempts = 4;
        for (var attempt = 1; ; attempt++)
        {
            var resp = await Http.GetAsync(url, HttpCompletionOption.ResponseHeadersRead);
            var busy = resp.StatusCode is System.Net.HttpStatusCode.InternalServerError or System.Net.HttpStatusCode.BadGateway
                or System.Net.HttpStatusCode.ServiceUnavailable or System.Net.HttpStatusCode.GatewayTimeout;
            if (!busy || attempt == attempts) return resp;
            resp.Dispose();
            onStatus($"Download server answered {(int)resp.StatusCode}, retrying ({attempt + 1} of {attempts})...");
            await Task.Delay(TimeSpan.FromSeconds(3 * attempt * attempt));
        }
    }

    private async void Update_Click(object sender, RoutedEventArgs e)
    {
        CheckButton.IsEnabled = false;
        UpdateButton.IsEnabled = false;
        StatusText.Text = "Downloading latest main build...";

        var tempZip = Path.Combine(Path.GetTempPath(), "AmericasLauncher-main-dev.zip");
        var tempExtract = Path.Combine(Path.GetTempPath(), "AmericasLauncher-main-dev-extract");

        try
        {
            if (File.Exists(tempZip)) File.Delete(tempZip);
            if (Directory.Exists(tempExtract)) Directory.Delete(tempExtract, recursive: true);

            using (var resp = await GetDownloadAsync(DevArtifactZipUrl, s => StatusText.Text = s))
            {
                if (!resp.IsSuccessStatusCode)
                    throw new HttpRequestException(
                        $"The download server (nightly.link) answered {(int)resp.StatusCode} several times in a row. " +
                        "Its artifact cache may be busy. Try again in a few minutes.", null, resp.StatusCode);
                await using var fs = File.Create(tempZip);
                await resp.Content.CopyToAsync(fs);
            }

            StatusText.Text = "Extracting to folder...";
            ZipFile.ExtractToDirectory(tempZip, tempExtract, overwriteFiles: true);

            var srcDir = tempExtract;
            if (!File.Exists(Path.Combine(tempExtract, "AmericasLauncher.exe")))
            {
                var subDirs = Directory.GetDirectories(tempExtract);
                if (subDirs.Length == 1 && File.Exists(Path.Combine(subDirs[0], "AmericasLauncher.exe")))
                    srcDir = subDirs[0];
            }

            foreach (var file in Directory.GetFiles(srcDir, "*", SearchOption.AllDirectories))
            {
                var rel = Path.GetRelativePath(srcDir, file);
                var dest = Path.Combine(AppDir, rel);
                Directory.CreateDirectory(Path.GetDirectoryName(dest)!);
                File.Copy(file, dest, overwrite: true);
            }

            if (!string.IsNullOrWhiteSpace(_latestSha))
                File.WriteAllText(CommitFile, _latestSha);

            StatusText.Text = $"Updated to main @ {_latestSha ?? "latest"}! You can now open AmericasLauncher.exe.";
        }
        catch (Exception ex)
        {
            StatusText.Text = "Update failed: " + ex.Message;
        }
        finally
        {
            try { if (File.Exists(tempZip)) File.Delete(tempZip); } catch { }
            try { if (Directory.Exists(tempExtract)) Directory.Delete(tempExtract, recursive: true); } catch { }
            CheckButton.IsEnabled = true;
            UpdateButton.IsEnabled = true;
        }
    }
}
