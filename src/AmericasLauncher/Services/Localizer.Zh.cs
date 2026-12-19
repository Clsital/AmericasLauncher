// SPDX-License-Identifier: GPL-3.0-only
namespace AmericasLauncher.Services;

// English text ||| Simplified Chinese text. {0}, {1}: any text; {n0}: a number. Lines starting with # are comments.
public static partial class Localizer
{
    private const string ZhData = """
- New Update available ||| - 有新的更新可用
Minimize ||| 最小化
Maximize / Restore ||| 最大化 / 还原
Close ||| 关闭
Github Page ||| GitHub 页面
Home ||| 主页
Launch ||| 启动
Save ||| 存档
Mods ||| 模组
Port Status ||| 移植进度
Runners ||| 运行器
Settings ||| 设置
Language ||| 语言
A new launcher update is available ||| 启动器有新版本可用
Questions & Requests? ||| 有问题与建议？
Collapse menu ||| 收起菜单
Expand menu ||| 展开菜单
General ||| 常规
Library ||| 库
More ||| 更多
Show runner pages ||| 显示运行器页面
Hide runner pages ||| 隐藏运行器页面
Latest ||| 最新
Contributors ||| 贡献者
release ||| 个版本
releases ||| 个版本
Newer ||| 较新
Older ||| 较旧
change ||| 项更改
changes ||| 项更改
areas ||| 个方面
fix ||| 项修复
fixes ||| 项修复
Fix ||| 修复
Click here ||| 点击这里
Rename this runner ||| 重命名此运行器
Launch options for this runner ||| 此运行器的启动选项
Runner Status ||| 运行器状态
Please select a runner ||| 请选择运行器
Runner Settings ||| 运行器设置
GPU: Off ||| GPU：关闭
Console: OFF ||| 主机：关闭
Console: N/A ||| 主机：不适用
Choose your graphics card (AMD, Nvidia, or Off). When Off, recommended settings are disabled. ||| 选择你的显卡（AMD、Nvidia 或关闭）。关闭时，推荐设置将被禁用。
Click to cycle between Xbox Series X, Xbox Series S, and OFF for this runner. ||| 点击可在此运行器的 Xbox Series X、Xbox Series S 和关闭之间循环切换。
↻  Update Source ||| ↻  更新源码
Download or update the runner's source with git. Nothing is built or run. ||| 使用 git 下载或更新运行器的源码。不会构建或运行任何内容。
Install / Update ||| 安装 / 更新
⚙  Build ||| ⚙  构建
Build the source that is already downloaded. The source is not updated. ||| 构建已下载的源码。不会更新源码。
▶  Launch Game ||| ▶  启动游戏
Ultrawide (native) ||| 超宽屏（原生）
Start maximized ||| 启动时最大化窗口
Emulator version: - ||| 模拟器版本：-
Emulator version: not installed ||| 模拟器版本：未安装
Emulator version: unknown ||| 模拟器版本：未知
Emulator version: {0} ||| 模拟器版本：{0}
Source: {0} · not built yet ||| 源码：{0} · 尚未构建
Source: {0} · built: {1} ||| 源码：{0} · 已构建：{1}
Game Folder and Game Exe are not selected. Please select them in Settings. ||| 尚未选择游戏文件夹和游戏可执行文件。请在设置中选择。
Send ||| 发送
Git is unavailable ||| Git 不可用
Downloaded, not built ||| 已下载，未构建
Not installed ||| 未安装
Checking for updates... ||| 正在检查更新...
Source newer than build ||| 源码比构建版本新
Up to date ||| 已是最新
New update available ||| 有新的更新可用
Could not check for updates ||| 无法检查更新
Best with Both ||| 最佳搭配：两者
Best with AMD ||| 最佳搭配：AMD
Best with Nvidia ||| 最佳搭配：Nvidia
Best with Unknown ||| 最佳搭配：未知
Custom GitHub Repository ||| 自定义 GitHub 仓库
Green: Runner is installed and up to date. ||| 绿色：运行器已安装且为最新。
Red: Runner repository was deleted or is no longer working. ||| 红色：运行器仓库已被删除或已失效。
Yellow: New source upstream (Update Source), or downloaded but not built yet (Build). ||| 黄色：上游有新源码（更新源码），或已下载但尚未构建（构建）。
Yellow: Runner is installed, but an update is available. ||| 黄色：运行器已安装，但有可用更新。
Black: Runner is not built yet. ||| 黑色：运行器尚未构建。
Black: Runner is not installed yet. ||| 黑色：运行器尚未安装。
Welcome to Americas Launcher ||| 欢迎使用 Americas Launcher
Install a runner, choose your settings and launch your own copy of the game. The Launcher is free and will always remain free. ||| 安装一个运行器，选择你的设置，然后启动你自己的游戏副本。本启动器永久免费。
Quick Play ||| 快速开始
Start setup ||| 开始配置
Check Update ||| 检查更新
Build ||| 构建
Play ||| 开始游戏
Update ||| 更新
Quick Play settings ||| 快速开始设置
Change Settings ||| 更改设置
New Setup ||| 新建配置
Delete Setup ||| 删除配置
Planned / Future Updates ||| 计划 / 未来更新
•  More launcher languages will be added over time (English, Russian, Spanish, French, Turkish, Polish, Portuguese and Simplified Chinese are already available). ||| •  更多启动器语言将陆续添加（英语、俄语、西班牙语、法语、土耳其语、波兰语、葡萄牙语和简体中文已可用）。
•  The Kelvaroq runner will be added. It is still being built by its own developer and will be added here once it is published. ||| •  将加入 Kelvaroq 运行器。它仍由其开发者制作中，发布后会加入这里。
•  Runner updates will be supported, and the launcher will be kept up to date with them. ||| •  将支持运行器更新，启动器也会随之保持最新。
Release Notes ||| 更新日志
Record run ||| 开始采集
Frame count ||| 帧数
Slowest {0} · FPS ||| 最慢 {0} · FPS
Measure performance ||| 测量性能
Use the same route and settings. FPS is based on PresentMon intervals. ||| 请使用相同的路线和设置。FPS 根据 PresentMon 时间间隔计算。
Import CSV ||| 导入 CSV
Copy report ||| 复制报告
Export JSON ||| 导出 JSON
Clear results ||| 清除结果
Average FPS ||| 平均 FPS
Duration (s) ||| 持续时间（秒）
Swap chains ||| 交换链
Start a game or import a PresentMon CSV. ||| 请启动游戏或导入 PresentMon 的 CSV 文件。
Run this PresentMon console? Capture starts after 5 seconds. ||| 运行此 PresentMon 控制台程序？将在 5 秒后开始采集。
Reports include measurements only. ||| 报告仅包含测量数据。
Capture failed. Check the game and PresentMon. ||| 采集失败。请检查游戏和 PresentMon。
Choose a CSV for one process with MsBetweenPresents. ||| 请选择包含 MsBetweenPresents 列的单进程 CSV 文件。
Report copied. ||| 已复制报告。
Copy or save log ||| 复制或保存日志
Copy log ||| 复制日志
Save log ||| 保存日志
Log copied. ||| 已复制日志。
Common paths are hidden. Remove any remaining personal details before sharing. ||| 已隐藏常见路径。分享前请删除其他个人信息。
Apply ||| 应用
Vodka in Larp Based ||| Larp Based 中的 Vodka
Gimzzy in Larp Based ||| Larp Based 中的 Gimzzy
Not every runtime is required to run the game. You can download only the ones you need. ||| 运行游戏不需要所有运行库。只需下载所需的运行库。
Buy me a coffee ||| 请我喝杯咖啡
Runner: {0}. Check Update, Build, then Play. ||| 运行器：{0}。请依次检查更新、构建，然后开始游戏。
Set up once: pick a runner and its settings. After that it is just Check Update, Build and Play. ||| 只需配置一次：选择运行器及其设置。之后只需检查更新、构建和开始游戏。
Darner has nothing to build: Update downloads darner.exe. ||| Darner 无需构建：更新会直接下载 darner.exe。
Setup saved. Press Check Update. ||| 配置已保存。请按检查更新。
Checking... ||| 正在检查...
darner.exe is not downloaded yet. Press Update. ||| darner.exe 尚未下载。请按更新。
A new release is available ({0}). Press Update. ||| 有新版本可用（{0}）。请按更新。
A new release is available. Press Update. ||| 有新版本可用。请按更新。
Up to date. ||| 已是最新。
Not installed yet. Press Update to download it, then Build. ||| 尚未安装。请按更新下载，然后构建。
This Custom Runner has no GitHub URL yet. Use the gear > Change Settings. ||| 此自定义运行器还没有 GitHub 网址。请使用齿轮 > 更改设置。
Could not read the latest release. ||| 无法读取最新版本。
Could not check (offline or git missing). ||| 无法检查（离线或缺少 git）。
Could not check: {0} ||| 无法检查：{0}
Rename runner ||| 重命名运行器
Name for this Custom Runner: ||| 此自定义运行器的名称：
OK ||| 确定
Cancel ||| 取消
Next ||| 下一步
1. Choose the runner for Quick Play: ||| 1. 选择用于快速开始的运行器：
Darner: DLSS settings ||| Darner：DLSS 设置
{0}: Custom Runner settings ||| {0}：自定义运行器设置
{0}: Recommended settings & Launch options ||| {0}：推荐设置与启动选项
Save and finish setup ||| 保存并完成配置
Save and close ||| 保存并关闭
New Custom Runner ||| 新建自定义运行器
{0}: settings ||| {0}：设置
Add runner ||| 添加运行器
Enter the GitHub URL of this Custom Runner first. ||| 请先输入此自定义运行器的 GitHub 网址。
Delete the Quick Play setup? Installed runners and their settings are kept. ||| 删除快速开始配置？已安装的运行器及其设置会保留。
Start a new setup? It replaces the current one. ||| 开始新的配置？它将替换当前配置。
  by TrustNo1-Coder |||   作者：TrustNo1-Coder
Formerly Nvidia - VIctory: renamed to Darner, but it still runs the same. Best with Nvidia. Install downloads the newest darner.exe from the Darner releases on git.gtahub.st; Play with Framegen starts it and shows its log below. ||| 原为 Nvidia - VIctory：已更名为 Darner，但运行方式不变。搭配 Nvidia 效果最佳。安装会从 git.gtahub.st 上的 Darner 发布页下载最新的 darner.exe；使用帧生成开始游戏会启动它并在下方显示日志。
1. Get the runner ||| 1. 获取运行器
Install ▾ ||| 安装 ▾
Install last ||| 安装最新版
Install old ||| 安装旧版
Downloads the newest darner.exe. ||| 下载最新的 darner.exe。
Install last downloads the newest darner.exe. Install old lets you pick an earlier release. Both ask where to save it. ||| 安装最新版会下载最新的 darner.exe。安装旧版可选择较早的版本。两者都会询问保存位置。
Pick an earlier release of darner.exe, for when the newest one is broken. ||| 选择较早的 darner.exe 版本，用于最新版出现问题时。
Install an older version ||| 安装旧版本
Choose a release of darner.exe to download: ||| 选择要下载的 darner.exe 版本：
Loading releases... ||| 正在加载版本列表...
Could not load the releases: {0} ||| 无法加载版本列表：{0}
No releases with a darner.exe were found. ||| 未找到包含 darner.exe 的版本。
{0}  (installed) ||| {0}  （已安装）
Check for Updates ||| 检查更新
Checks whether the runner has a newer release. ||| 检查运行器是否有更新的版本。
2. Play ||| 2. 开始游戏
Play with Framegen ||| 使用帧生成开始游戏
Starts the downloaded darner.exe. ||| 启动已下载的 darner.exe。
Stop ||| 停止
3. DLSS settings ||| 3. DLSS 设置
The same settings as the game's F1 menu, saved to darner-settings.txt (only these are changed; the rest of the file stays as it is). Applies at the next start. ||| 与游戏内 F1 菜单相同的设置，保存到 darner-settings.txt（只修改这些项，文件其余内容保持不变）。在下次启动时生效。
To change these settings, install the Darner runner and run the game once. The settings file is created automatically when it runs. ||| 要更改这些设置，请安装 Darner 运行器并运行一次游戏。运行时设置文件会自动创建。
Frame generation ||| 帧生成
FRAME GEN TYPE ||| 帧生成类型
FRAME RATE CAP ||| 帧率上限
CONSOLE ||| 主机模式
SERIES X PICTURE ||| Series X 画面
SERIES S PICTURE (sets the DLSS mode) ||| Series S 画面（设置 DLSS 模式）
DLSS MODEL ||| DLSS 模型
MFG Unlocker (mod, RTX 20/30) ||| 多帧生成（MFG）解锁器（模组，RTX 20/30）
A mod, not from this project: DLSS frame generation on RTX 20 and 30 cards. ||| 非本项目提供的模组：在 RTX 20/30 系列显卡上启用 DLSS 帧生成。
FPS at the top ||| 顶部显示帧率
Shows the frame rate at the top of the picture. ||| 在画面顶部显示帧率。
Stats panel (F3) ||| 统计面板（F3）
The stats panel in the game. ||| 游戏内的统计面板。
Fullscreen (no border) ||| 全屏（无边框）
Mouse capture ||| 鼠标捕获
Mouse and keyboard ||| 鼠标和键盘
Plays with mouse and keyboard (F1 > KEY BINDINGS in the game changes the keys). ||| 使用鼠标和键盘游玩（游戏内 F1 > 按键绑定可更改按键）。
Keybinds ||| 按键绑定
Preload shaders (next start only) ||| 预加载着色器（仅下次启动）
Makes every shader before the game starts: takes a while, maybe a long time. Done once, at the next Play with Framegen. ||| 在游戏启动前生成所有着色器：需要一些时间，可能很久。仅在下次使用帧生成开始游戏时执行一次。
Other settings ||| 其他设置
The rest of the game's F1 menu: picture tweaks, controls and performance switches. Saved with the same Save button. ||| 游戏 F1 菜单的其余部分：画面微调、控制方式和性能开关，使用同一个“保存设置”按钮保存。
Save settings ||| 保存设置
Tip: once you are inside the game, press F1 to open the game's own settings menu (DLSS, frame generation, frame rate cap and more). ||| 提示：进入游戏后，按 F1 打开游戏自身的设置菜单（DLSS、帧生成、帧率上限等）。
Log ||| 日志
Installed: {0} (release {1}) ||| 已安装：{0}（版本 {1}）
Installed: {0} ||| 已安装：{0}
Not installed yet. Click Install. ||| 尚未安装。请点击安装。
Downloading darner.exe... ||| 正在下载 darner.exe...
Downloading darner.exe... {n0}% ||| 正在下载 darner.exe... {n0}%
Downloading darner.exe... {n0} MB ||| 正在下载 darner.exe... {n0} MB
Install failed: {0} ||| 安装失败：{0}
Latest release: {0}. The installed version is unknown: click Install to update. ||| 最新版本：{0}。已安装版本未知：点击安装以更新。
Up to date (release {0}). ||| 已是最新（版本 {0}）。
An update is available ({0} -> {1}). Click Install to update. ||| 有可用更新（{0} -> {1}）。点击安装以更新。
Could not check (offline?). ||| 无法检查（离线？）。
Loaded from {0} ||| 已从 {0} 加载
Saved. Applies at the next start of darner.exe. ||| 已保存。在下次启动 darner.exe 时生效。
Could not save: {0} ||| 无法保存：{0}
Choose the folder with your game files and exe ||| 选择包含游戏文件和可执行文件的文件夹
darner.exe must be downloaded into the folder where your game files and the game's exe are (the folder that contains game_scarlett_master.exe). ||| darner.exe 必须下载到包含游戏文件和游戏可执行文件的文件夹（即包含 game_scarlett_master.exe 的文件夹）。
Next, choose that folder. ||| 接下来，选择该文件夹。
Mouse and keyboard defaults (Darner) ||| 鼠标和键盘默认值（Darner）
Turn on "Mouse and keyboard" and save. In the game, press F1 > Key bindings (mouse and keyboard) to change the keys. They are saved in bindings.ini in {0}. ||| 开启“鼠标和键盘”并保存。在游戏内按 F1 > 按键绑定（鼠标和键盘）更改按键。按键保存在 {0} 的 bindings.ini 中。
Sensitivity ||| 灵敏度
Move up ||| 向上移动
Move down ||| 向下移动
Move left ||| 向左移动
Move right ||| 向右移动
Right trigger (RT) ||| 右扳机（RT）
Left trigger (LT) ||| 左扳机（LT）
Left bumper (LB) ||| 左肩键（LB）
Right bumper (RB) ||| 右肩键（RB）
Left stick click (LS) ||| 左摇杆按下（LS）
Right stick click (RS) ||| 右摇杆按下（RS）
Menu ||| 菜单
View ||| 视图
D-pad up ||| 方向键上
D-pad down ||| 方向键下
D-pad left ||| 方向键左
D-pad right ||| 方向键右
Data is fetched live from  ||| 数据实时获取自 
Loading... ||| 正在加载...
Refresh ||| 刷新
Overall progress · closest effort to playable ||| 总体进度 · 最接近可玩程度
Top 3 avg: --% ||| 前 3 平均：--%
Top 3 avg: {0}% · Reached: {1} ||| 前 3 平均：{0}% · 已达成：{1}
Story progress ||| 剧情进度
Rendering ||| 渲染
Performance ||| 性能
Stability ||| 稳定性
What changed ||| 更新内容
Click any runner to open its GitHub repository in your browser. ||| 点击任意运行器，在浏览器中打开其 GitHub 仓库。
Open GitHub ↗ ||| 打开 GitHub ↗
Standalone program. Opens its GitHub repository. ||| 独立程序。打开其 GitHub 仓库。
Report a test ||| 报告测试结果
Failed to load: {0} ||| 加载失败：{0}
All Victory-based runners support this page. ||| 所有基于 Victory 的运行器都支持此页面。
Save folder ||| 存档文件夹
Found automatically: %LOCALAPPDATA%\darner\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| 自动查找：%LOCALAPPDATA%\darner\data\<TITLE_ID>\saves。每台电脑的标题 ID 不同，因此启动器会为你查找。此处无法更改文件夹。
Open save folder ||| 打开存档文件夹
No save folder yet. Install the Darner runner and run the game once; the folder is created automatically. ||| 还没有存档文件夹。请安装 Darner 运行器并运行一次游戏；文件夹会自动创建。
Only works with the Darner based runner. ||| 仅适用于基于 Darner 的运行器。
Mods folder ||| 模组文件夹
%LOCALAPPDATA%\darner\mods. The launcher creates it if it is missing. The runner loads every .dll in it at the next start. The folder cannot be changed here. ||| %LOCALAPPDATA%\darner\mods。若不存在，启动器会创建它。运行器会在下次启动时加载其中的每个 .dll。此处无法更改文件夹。
Open mods folder ||| 打开模组文件夹
No mods are installed. ||| 未安装任何模组。
Installed in the mods folder: {0} ||| 模组文件夹中已安装：{0}
The mods folder could not be created: {0} ||| 无法创建模组文件夹：{0}
Open folder ||| 打开文件夹
Could not open the folder: {0} ||| 无法打开文件夹：{0}
Configure your game directory, executable path, storage, and launcher updates. ||| 配置游戏目录、可执行文件路径、存储和启动器更新。
Auto Update: OFF ||| 自动更新：关闭
Auto Update: ON ||| 自动更新：开启
Discord RPC: OFF ||| Discord RPC：关闭
Discord RPC: ON ||| Discord RPC：开启
Show Build: OFF ||| 显示版本：关闭
Show Build: ON ||| 显示版本：开启
Current version ||| 当前版本
Current version: v{0} ||| 当前版本：v{0}
Update Now ||| 立即更新
Game Folder ||| 游戏文件夹
Select Game Folder ||| 选择游戏文件夹
Game Executable ||| 游戏可执行文件
Select Game Exe ||| 选择游戏可执行文件
In Settings, select the folder containing your game files. ||| 请在设置中选择包含游戏文件的文件夹。
In Settings, select the game's .exe file inside the Game Folder. ||| 请在设置中选择游戏文件夹内的游戏 .exe 文件。
Use the folder containing this .exe as your new Game Folder? ||| 要将此 .exe 所在的文件夹用作新的游戏文件夹吗？
Open Settings ||| 打开设置
Custom Runners ||| 自定义运行器
Runners you added from the Launch list. Enter the GitHub repository URL without .git at the end. Example: https://github.com/Marvisak/VIctory ||| 你从“启动”列表中添加的运行器。输入 GitHub 仓库网址，末尾不要带 .git。示例：https://github.com/Marvisak/VIctory
Its name and URL are cleared. Installed files are kept. ||| 其名称和网址将被清除。已安装的文件会保留。
GitHub repository URL ||| GitHub 仓库网址
Example: https://github.com/Marvisak/VIctory (no .git at the end) ||| 示例：https://github.com/Marvisak/VIctory（末尾不带 .git）
Progress and logs for {0} are on its page. ||| {0} 的进度和日志在其页面上。
Recommended Settings & Launch Options ||| 推荐设置与启动选项
What each runner's project recommends (pick your GPU on the Launch screen) and your own extra arguments and variables for it. Yours win over the recommended ones. ||| 各运行器项目推荐的设置（在启动页面选择你的 GPU），以及你自己为其添加的额外参数和变量。你的设置优先于推荐设置。
Recommended settings ||| 推荐设置
Recommended settings: ON ||| 推荐设置：开启
Recommended settings: OFF ||| 推荐设置：关闭
Launch options ||| 启动选项
RUNNER ||| 运行器
EXTRA ARGUMENTS ||| 额外参数
Added after the runner's own arguments, e.g. --console series-s ||| 添加在运行器自身参数之后，例如 --console series-s
ENVIRONMENT VARIABLES ||| 环境变量
Name ||| 名称
Value ||| 值
Remove ||| 移除
None yet. Add one, or paste a list of NAME=value lines. ||| 还没有。添加一个，或粘贴多行 NAME=value 列表。
+ Add ||| + 添加
Add a variable ||| 添加变量
Paste list ||| 粘贴列表
Add NAME=value lines from the clipboard ||| 从剪贴板添加 NAME=value 行
Copy list ||| 复制列表
Copy these variables as NAME=value lines ||| 将这些变量复制为 NAME=value 行
Remove all ||| 全部移除
Remove every variable for this runner ||| 移除此运行器的所有变量
Storage & Cache ||| 存储与缓存
Cool Start removes default builds and caches. Saves, mods and custom folders are kept. ||| 酷启会删除默认位置的构建和缓存。存档、模组和自定义文件夹将保留。
Remove the builds and caches listed below? ||| 要删除下列构建和缓存吗？
This deletes files in these folders except data, saves and mods. Your local save exports, custom folders and game files are kept. ||| 将删除这些文件夹中除 data、saves 和 mods 以外的文件。已导出的本地存档、自定义文件夹和游戏文件将保留。
Cool Start (Reset) ||| 酷启（重置）
Review default builds and caches before deleting them ||| 删除前检查默认位置的构建和缓存
Refresh Sizes ||| 刷新大小
Custom Directories ||| 自定义目录
Runners Folder ||| 运行器文件夹
Browse... ||| 浏览...
Reset ||| 重置
Pipeline Cache ||| 管线缓存
Pipeline / Shader Cache ||| 管线 / 着色器缓存
Delete Cache ||| 删除缓存
Installed Runners ||| 已安装的运行器
Delete ||| 删除
Review Before Build: OFF ||| 构建前审查：关闭
Review Before Build: ON ||| 构建前审查：开启
Splits Install / Update into Update Source (downloads the runner with git, builds and runs nothing) and Build (builds the downloaded source without updating it), so a runner's new code can be checked before it is built. ||| 将安装 / 更新拆分为“更新源码”（用 git 下载运行器，不构建也不运行）和“构建”（构建已下载的源码，不更新），以便在构建前检查运行器的新代码。
Select Custom Runners Directory ||| 选择自定义运行器目录
Select Custom Pipeline / Shader Cache Directory ||| 选择自定义管线 / 着色器缓存目录
Select the game folder ||| 选择游戏文件夹
Select the game exe (game_scarlett_master.exe) ||| 选择游戏可执行文件（game_scarlett_master.exe）
Recommended settings are disabled for Darner (the runner manages its own settings). ||| Darner 的推荐设置已禁用（运行器自行管理设置）。
GPU is set to Off — recommended settings are disabled. ||| GPU 已设为关闭——推荐设置已禁用。
This runner has no recommended settings. ||| 此运行器没有推荐设置。
Arguments: {0} ||| 参数：{0}
Environment variables: none. ||| 环境变量：无。
Environment variables: ||| 环境变量：
No runners are installed yet. Install one on the Launch page first. ||| 尚未安装任何运行器。请先在启动页面安装一个。
Nothing to paste: copy lines like NAME=value first. ||| 没有可粘贴的内容：请先复制 NAME=value 格式的行。
Nothing to copy yet. ||| 还没有可复制的内容。
Copied {n0} variable(s) to the clipboard. ||| 已将 {n0} 个变量复制到剪贴板。
Could not copy: {0} ||| 无法复制：{0}
Not saved: {0} ||| 未保存：{0}
Saved. No launch options. It starts normally. ||| 已保存。没有启动选项。将正常启动。
No launch options. It starts normally. ||| 没有启动选项。将正常启动。
Saved. {n0} variable(s), arguments: {1}. ||| 已保存。{n0} 个变量，参数：{1}。
Saved. {n0} variable(s). ||| 已保存。{n0} 个变量。
{n0} variable(s), arguments: {1}. ||| {n0} 个变量，参数：{1}。
{n0} variable(s). ||| {n0} 个变量。
Add a name. ||| 请输入名称。
A name cannot contain =. ||| 名称不能包含 =。
This name is already in a row above. ||| 该名称已在上方某行中存在。
No releases published yet (current: v{0}). ||| 尚未发布任何版本（当前：v{0}）。
Update available: {0} (current: v{1}). ||| 有可用更新：{0}（当前：v{1}）。
You are up to date (v{0}). ||| 已是最新（v{0}）。
Latest release: {0} (current: v{1}). ||| 最新版本：{0}（当前：v{1}）。
Could not check for updates: {0} ||| 无法检查更新：{0}
Update failed: {0} ||| 更新失败：{0}
Update {0} found, but its download is not ready yet. ||| 发现更新 {0}，但其下载尚未准备好。
Updating to {0}... the launcher restarts by itself. ||| 正在更新到 {0}... 启动器会自动重启。
Updating to {0}: {1} ||| 正在更新到 {0}：{1}
Auto Update failed: {0} ||| 自动更新失败：{0}
Downloading update... ||| 正在下载更新...
Extracting update... ||| 正在解压更新...
Restarting launcher... ||| 正在重启启动器...
Error ||| 错误
Cool Start (Clean Reset) ||| 酷启（完全重置）
Cool Start will delete all installed runners (Victory / XCL), pipeline/shader cache, and reset Americas Launcher local files. ||| 酷启将删除所有已安装的运行器（Victory / XCL）、管线/着色器缓存，并重置 Americas Launcher 本地文件。
Are you sure you want to start fresh? ||| 确定要重新开始吗？
Cool Start complete. All runners and local files have been reset. ||| 酷启完成。所有运行器和本地文件已重置。
Cool Start failed: {0} ||| 酷启失败：{0}
Remove all {n0} environment variable(s) for {1}? ||| 要移除 {n0} 个环境变量（{1}）吗？
Remove all variables ||| 移除所有变量
Failed to delete pipeline cache: {0} ||| 删除管线缓存失败：{0}
Failed to delete {0}: {1} ||| 删除 {0} 失败：{1}
No GitHub URL is set for this runner yet. ||| 此运行器尚未设置 GitHub 网址。
Could not open browser: {0} ||| 无法打开浏览器：{0}
Before you launch ||| 启动之前
Show Pre-launch Tips: ON ||| 显示启动前提示：开启
Show Pre-launch Tips: OFF ||| 显示启动前提示：关闭
Shows the tips before a game starts. Turn this off to skip that dialog; it can be turned back on here at any time. ||| 在游戏启动前显示提示。关闭后可跳过该对话框，随时可在此重新开启。
Don't show this again ||| 不再显示
Before the game starts: ||| 游戏开始前：
• The Pipeline option no longer exists. The game already collects its cache while you play. By the second or third time you play, the pipelines are built. ||| • 管线选项已不存在。游戏会在游玩时自行收集缓存。到第二次或第三次游玩时，管线就已构建完成。
• The Xbox Series S / X option does not work with some runners. If you get a black screen or a crash, try the other Xbox Series version. ||| • Xbox Series S / X 选项在某些运行器上无效。如果出现黑屏或崩溃，请尝试另一个 Xbox Series 版本。
• Using each runner's recommended settings is advised. You can see the recommended settings and what they do in Settings. ||| • 建议使用各运行器的推荐设置。可在设置中查看推荐设置及其作用。
What limits FPS (F2) ||| 帧率瓶颈提示（F2）
A line at the top says what holds the frame rate back (the card, the CPU, shaders still being made) and what may help. F2 turns it on or off while you play. ||| 屏幕顶部会显示当前限制帧率的因素（显卡、CPU、仍在编译的着色器）以及可尝试的优化方向；游戏中按 F2 开关。
Controls ||| 控制方式
Auto: Controller prompts, keyboard ones when mouse and keyboard is on. Gamepad, DualSense: Controllers only. Keyboard: The game always sees the keyboard and mouse. ||| 自动：根据当前输入设备显示手柄或键鼠提示。手柄 / DualSense：只显示手柄提示。键盘：游戏始终接收键盘和鼠标输入。
Vehicle auto-center ||| 载具镜头自动回正
On: The game swings the camera back behind a vehicle you drive. Off: The camera stays where you turned it. ||| 开启：驾驶载具时，镜头会自动摆回车尾方向。关闭：镜头停在你转动到的位置。
English keyboard ||| 英文键盘布局
On: An english keyboard layout is used in the game window, so another language input does not take the keys. ||| 开启：游戏窗口使用英文键盘布局，避免其他输入法截获按键。
GPU (part of its name) ||| 显卡（名称片段）
Which graphics card runs the game, on a pc with more than one. Auto lets windows and the game pick. ||| 多显卡电脑上指定由哪块显卡运行游戏。自动：交给 Windows 和游戏选择。
Frame gen paused in movies ||| 过场动画暂停帧生成
On: Frame generation pauses while the game plays a movie. In the world the game works on a movie nearly every frame, so on may leave frame generation off the whole time. ||| 开启：播放过场动画时暂停帧生成。由于世界场景中几乎每帧都在处理类似过场的数据，开启后可能导致帧生成长时间无法启用。
Force 3x on RTX 40 (mod) ||| RTX 40 强制 3 倍帧生成（模组）
RTX 40: 3x DLSS frame gen through MFG unlocker (a mod). No flip metering on RTX 40: Pacing is less even than 2x. If the card gives fewer, 2x stays. Applies at next start. ||| RTX 40 显卡通过 MFG 解锁器（模组）实现 3 倍 DLSS 帧生成。RTX 40 不支持翻转计量，帧节奏不如 2 倍均匀；显卡性能不足时会回退到 2 倍。下次启动生效。
Light estimate ||| 光照估算
Light for places the game lights with its ray tracing, made without it. Higher is brighter in shade. Off: None, so rooms and shadows are darker. ||| 为开启光线追踪的区域生成替代光照，数值越高阴影处越亮。关闭：不生成替代光照，房间和阴影会更暗。
Gray shadow lift ||| 暗部阴影提亮
Brightens dark scene pixels before the interface. 0% is off, 100% is the maximum gray lift. Applies live and saves without restarting. ||| 在界面绘制前提亮画面中的暗部像素。0% 关闭，100% 为最大提亮幅度；实时生效，无需重启。
Neutral probe light ||| 中性补光
On: Plain gray light where the light estimate has none, in place of a coloured cast. No effect with ray tracing on or light estimate off. ||| 开启：光照估算没有光照时，用纯灰色光代替带色偏的光。开启光线追踪或关闭光照估算时无效。
Reflection estimate ||| 反射估算
On: Reflections get a stand-in for what they would show, in place of the sky. It can take odd colours: Off if reflections look wrong. ||| 开启：用替代内容代替天空反射。可能出现颜色异常；反射不正确时请关闭。
Fog cap ||| 雾气亮度上限
The most light the fog and haze may have. Lower keeps fog from glowing too bright. None: As the game makes it. ||| 雾和霾允许的最大亮度。数值越低，雾气越不容易过亮；无：保持游戏默认。
Ray tracing ||| 光线追踪
The ray tracing of the game: Light, shadows, reflections. Looks best, but slower, and it needs more card memory. Off: Light estimate stands in. ||| 游戏的光线追踪：光照、阴影、反射。画质最好，但速度较慢且占用更多显存。关闭：由光照估算替代。
Water light ||| 水面光照
On: The water gets the light of its own depth. Off: The water is darker and bluer, a little faster. ||| 开启：水面会根据自身深度获得光照。关闭：水面更暗、更蓝，速度略快。
Face relocation and heat haze ||| 面部重定位与热浪
Left out: Two steps of the game are skipped, the face relocation and the heat haze. Faster, and they broke the picture on some cards. Run: The game does both. ||| 省略：跳过游戏的两个后处理步骤——面部重定位与热浪扭曲。速度更快，但部分显卡上会破坏画面。运行：执行这两个步骤。
Repainted textures ||| 纹理重绘检测
Textures the game paints again without saying so are looked at this often. Oftener shows changes sooner, but costs time. Off: The usual checks. ||| 检查游戏静默重绘纹理的频率。频率越高，变化显示越及时，但更耗时；关闭：使用默认检查频率。
Early depth test ||| 提前深度测试
On: Pixels hidden behind others are dropped before they are coloured, as on the console. Faster. Off is for tests. ||| 开启：被其他物体遮挡的像素在着色前就被剔除，与主机版一致，速度更快。关闭仅用于测试。
Skip big copy-backs ||| 跳过大缓冲回读
On: What shaders write into big buffers stays on the card, not copied back to the pc each frame. Faster. Off only to test a missing part of the picture. ||| 开启：着色器写入大缓冲的内容留在显卡上，不再每帧回读到内存，速度更快。仅在排查画面缺失时关闭。
Soft views (no cut freezes) ||| 软视图（过场不卡死）
On: Memory the game maps twice is kept as copies, not as windows views, which froze the game at cuts. ||| 开启：游戏重复映射的内存保存为副本，而不是窗口视图；窗口视图曾导致过场动画卡死。
Texture no wait ||| 纹理异步加载
On: A texture still loading is shown with what is there, not waited for. Fewer stalls, a blurry texture for a moment. ||| 开启：仍在加载的纹理先显示已有内容，不阻塞等待，可减少卡顿；纹理可能短暂模糊。
Relay (speed, triangles) ||| 绘制中继（提速，可能三角形异常）
Sends the drawing of the game to the card from a thread of ours. Higher stages are faster, and may show broken triangles on some pcs: Lower it if they do. ||| 用独立线程把游戏的绘制指令提交给显卡。级别越高越快，但部分电脑可能出现三角形破损；出现异常时调低。
Card steps ||| GPU 端步骤
Steps that waited for the card on the CPU are done on the card in order. Higher stages are faster: Lower it if the picture breaks. ||| 原本在 CPU 上等待显卡的步骤改为在显卡上按顺序执行。级别越高越快；画面异常时调低。
Constants after placed copies ||| 副本写入后常量直读
On: A fill that reads what a copy just wrote takes it from the card, not after a wait. Faster on some pcs. ||| 开启：填充操作读取刚写入副本的数据时直接从显卡读取，不再等待。部分电脑上更快。
Narrow GPU barriers ||| 精简 GPU 同步屏障
On: The waits between GPU work cover only what is used, not everything. Can be faster. A test: Off if the picture breaks. ||| 开启：GPU 任务之间的等待只覆盖实际用到的资源，而不是全部。可能更快；属于试验项，画面异常时关闭。
Indirect batch ||| 间接绘制批处理
Draws the game has the card work out are sent in batches. Higher stages batch more: Faster. Lower it if parts of the picture go missing. ||| 由显卡计算的绘制指令会分批提交。级别越高批处理越多、速度越快；画面缺失时调低。
Card compares from (KB) ||| GPU 端变更检测阈值（KB）
The smallest game buffer checked for changes on the card in place of the CPU. 64 checks more of them there: Less CPU time, more card memory. ||| 改为在显卡上检测变化的最小缓冲大小。64 表示更多缓冲交给显卡检测：减少 CPU 占用，但增加显存占用。
Constants heap in place ||| 常量堆原地驻留
On: The small graphics heap of the game lives in card memory in place, not as copies. A test: Off if the picture breaks. ||| 开启：游戏的小型图形常量堆直接驻留在显存中，而不是创建副本。属于试验项，画面异常时关闭。
Thin lists ||| 精简绘制列表
Video memory limit ||| 显存上限
Caps the video memory the game uses, leaving room for other programs. A number in MB, at least 2048. Empty: Windows' budget. ||| 限制游戏可用的显存，为其他程序留出空间。输入 MB 数值，至少 2048；留空则使用 Windows 的默认预算。
Clear shader cache ||| 清除着色器缓存
On: Deletes the translated shaders at start, so they are built again. Use after an update breaks the picture. ||| 开启：启动时删除已转换的着色器并重新构建。更新导致画面异常后使用。
Preload shaders ||| 预加载着色器
On: Builds all shaders before the game starts. Fewer stutters later, but a long first wait. ||| 开启：在游戏启动前编译全部着色器。之后卡顿更少，但首次启动等待较久。
On: The drawing calls of the game are recorded on our threads. Usually faster. Frame generation needs it, or async submit. ||| 开启：游戏的绘制调用记录在独立线程上，通常更快。帧生成需要它，或改用异步提交。
Join parts ||| 合并提交批次
How many parts of the game work are sent to the card as one. 8 sends fewer, bigger pieces: Less CPU time. ||| 把多少份游戏工作合并为一次提交给显卡。8 表示更少、更大的批次：减少 CPU 占用。
Async submit (frame gen without thin) ||| 异步提交（无需精简列表的帧生成）
On: Work for the card is sent from a thread of ours, in order. Lets frame generation run with thin lists off. ||| 开启：发往显卡的工作由独立线程按顺序提交。可在关闭精简绘制列表时启用帧生成。
Controls and display ||| 控制与显示
Performance (advanced) ||| 性能（高级）
Picture ||| 画面
Hardware ray tracing ||| 硬件光线追踪
The rays of the game on the ray tracing cores of the card. A trial: in place of Ray tracing above, not with it. The ray tracing shaders are translated again. ||| 使用显卡的光线追踪核心处理游戏光线。试验项：替代上方的光线追踪，不能同时使用。光线追踪着色器会重新转换。
More options ||| 更多选项
Delete darner.exe in folder ||| 删除文件夹中的 darner.exe
Deletes the darner.exe in the folder you chose. ||| 删除你所选文件夹中的 darner.exe。
Stop the game before deleting darner.exe. ||| 删除 darner.exe 前请先停止游戏。
There is no darner.exe to delete yet. Install the runner first. ||| 还没有可删除的 darner.exe。请先安装运行器。
Could not delete darner.exe: {0} ||| 无法删除 darner.exe：{0}
1. Custom Runner 1 ||| 1. 自定义运行器 1
2. Custom Runner 2 ||| 2. 自定义运行器 2
3. Custom Runner 3 ||| 3. 自定义运行器 3
1. Get FoxHound ||| 1. 获取 FoxHound
1080p to 1440p ||| 1080p 到 1440p
1113x626 (Balanced) ||| 1113x626（均衡）
1280x720 (Quality) ||| 1280x720（质量）
2. Game Settings ||| 2. 游戏设置
3. Settings ||| 3. 设置
30 (the game) ||| 30（游戏默认）
640x360 (Ultra Performance, fastest) ||| 640x360（超级性能，最快）
6x (most) ||| 6 倍（最高）
960x540 (Performance) ||| 960x540（性能）
Auto ||| 自动
Auto (by mode) ||| 自动（按模式）
Balanced ||| 均衡
DARK AREAS (number, e.g. 0.8) ||| 暗部区域（数值，例如 0.8）
DISPLAY ||| 显示
DLAA (native) ||| DLAA（原生）
Default ||| 默认
Downloads foxhound-windows-x64.zip from the latest release and unpacks it. ||| 从最新版本下载 foxhound-windows-x64.zip 并解压。
FRAME RATE ||| 帧率
FSR 3 (older cards) ||| FSR 3（较旧显卡）
Full (default) ||| 完整（默认）
Game exe (game_scarlett_master.exe) ||| 游戏可执行文件（game_scarlett_master.exe）
Half ||| 一半
High ||| 高
Install ||| 安装
LOG (e.g. warn) ||| 日志（例如 warn）
Launch Game ||| 启动游戏
Low ||| 低
Medium ||| 中
Needs a restart. Loading screens and menu art stay at full resolution on every setting. ||| 需要重启。无论何种设置，加载界面和菜单美术都保持完整分辨率。
None ||| 无
Off ||| 关闭
Open FoxHound ||| 打开 FoxHound
PROCESS PRIORITY ||| 进程优先级
PROFILE ||| 配置文件
Quality ||| 质量
RESOLUTION ||| 分辨率
Releases page ||| 发布页面
Runs standalone. Install downloads the FoxHound zip and unpacks it; Launch Game starts Foxhound.exe, which has its own settings window (press F1 in the game for its settings). ||| 独立运行。安装会下载 FoxHound 压缩包并解压；启动游戏 会启动 Foxhound.exe，它有自己的设置窗口（在游戏中按 F1 打开其设置）。
STREAMLINE FOLDER (for DLSS; bin\x64 of NVIDIA's Streamline SDK) ||| STREAMLINE 文件夹（用于 DLSS；NVIDIA Streamline SDK 的 bin\x64）
Series S (faster) ||| Series S（更快）
Starts Foxhound.exe. Its settings (resolution, DLSS, folders ...) are in its own window. ||| 启动 Foxhound.exe。其设置（分辨率、DLSS、文件夹等）在其自己的窗口中。
TEXTURE LOADING ||| 纹理加载
TEXTURE QUALITY (lower uses less video memory) ||| 纹理质量（越低占用显存越少）
Ultra Performance ||| 超级性能
VRAM LIMIT (GB, or auto) ||| 显存限制（GB，或自动）
WATER (value from launcher.ini) ||| 水面（取自 launcher.ini 的值）
Written as it is. Use the value your launcher.ini already has. ||| 按原样写入。请使用 launcher.ini 中已有的值。
Americas Launcher crashed ||| Americas Launcher 意外退出
Turn on "Mouse and keyboard" and save. In the game, press F1 > Key bindings (mouse and keyboard) to change the keys. ||| 开启“鼠标和键盘”并保存。在游戏内按 F1 > 按键绑定（鼠标和键盘）更改按键。
Could not save: ||| 无法保存：
Downloading FoxHound... ||| 正在下载 FoxHound...
Run Foxhound.exe once first: the settings file is created then. ||| 请先运行一次 Foxhound.exe：设置文件会在那时创建。
Saved. FoxHound uses them the next time it starts. ||| 已保存。FoxHound 下次启动时会使用这些设置。
Streamline folder (bin\x64) ||| Streamline 文件夹（bin\x64）
Unpacking... ||| 正在解压...
The mods folder could not be created: ||| 无法创建模组文件夹：
Could not check: ||| 无法检查：
Custom Runner ||| 自定义运行器
Auto Update failed: ||| 自动更新失败：
Could not check for updates: ||| 无法检查更新：
Failed to load: ||| 加载失败：
Install failed:  ||| 安装失败： 
Loaded from ||| 已从以下位置加载
Update failed: ||| 更新失败：
Checking the download... ||| 正在校验下载文件…
Downloading update... {0}% ||| 正在下载更新… {0}%
Installing update... ||| 正在安装更新…
Launch options could not be opened ({0}). Changes will not be saved until the launcher is restarted. ||| 无法打开启动选项（{0}）。重启启动器之前，所做的更改不会保存。
Launch options could not be read ({0}). Changes will not be saved until the launcher is restarted. ||| 无法读取启动选项（{0}）。重启启动器之前，所做的更改不会保存。
Launch options could not be read ({0}). The file was kept as {1}. ||| 无法读取启动选项（{0}）。原文件已保留为 {1}。
The launch options file was damaged; it was kept as {0} and rewritten. ||| 启动选项文件已损坏。原文件已保留为 {0}，并已重新生成配置。
Unknown error ||| 未知错误
# Darner settings: drop-down values and the extra groups of the F1 menu page.
On ||| 开启
2x ||| 2 倍
3x ||| 3 倍
4x ||| 4 倍
5x ||| 5 倍
FSR 4 (experimental) ||| FSR 4（实验性）
1920x1080 (DLAA) ||| 1920x1080（DLAA）
Memory ||| 显存
Tools ||| 工具
Keyboard ||| 键盘
Gamepad ||| 手柄
DualSense (native) ||| DualSense（原生）
Left out ||| 省略
Run (slower, smears) ||| 运行（较慢，有拖影）
Every frame ||| 每帧
Every 4 frames ||| 每 4 帧
0% (off) ||| 0%（关闭）
10% ||| 10%
20% ||| 20%
30% ||| 30%
40% ||| 40%
50% ||| 50%
60% ||| 60%
70% ||| 70%
80% ||| 80%
90% ||| 90%
100% (max) ||| 100%（最大）
1 (off) ||| 1（关闭）
0 (off) ||| 0（关闭）
# FoxHound page: values filled by MainWindow.FoxHound.cs.
1080p class: Series S (lightest) ||| 1080p 档：Series S（最轻量）
1440p: Series X (tested) ||| 1440p：Series X（已测试）
4K: Series X profile ||| 4K：Series X 配置
Fullscreen (borderless) ||| 全屏（无边框）
Borderless window ||| 无边框窗口
Window with a title bar ||| 带标题栏的窗口
30 fps (the title's own) ||| 30 fps（游戏自带）
60 fps (experimental) ||| 60 fps（实验性）
Detail on demand ||| 按需加载细节
All detail loaded ||| 全部细节已加载
Normal ||| 普通
Above normal ||| 高于普通
Profile 1 ||| 配置文件 1
Profile 2 ||| 配置文件 2
Profile 3 ||| 配置文件 3
Profile 4 ||| 配置文件 4
Saved in {0}. FoxHound reads them when it starts. Keys this page does not show are kept as they are. ||| 已保存至 {0}。FoxHound 启动时会读取这些设置；本页未显示的键保持原样。
No FoxHound settings yet. Run Foxhound.exe once and choose its game folder; then these settings appear here. ||| 还没有 FoxHound 设置。请先运行一次 Foxhound.exe 并选择游戏文件夹，然后这些设置会显示在这里。
Check for updates ||| 检查更新
Custom Runner 1 ||| 自定义 runner 1
Custom Runner 2 ||| 自定义 runner 2
Custom Runner 3 ||| 自定义 runner 3
FRAME GENERATION ||| 帧生成
GAME EXE (game_scarlett_master.exe) ||| 游戏可执行文件 (game_scarlett_master.exe)
Prebuilt: Install last or Install old downloads leila.exe. Nothing is built. ||| 预编译文件：“安装最新版”或“安装旧版”会下载 leila.exe，不会编译任何内容。
Could not load the FoxHound releases: {0} ||| 无法加载 FoxHound 版本列表：{0}
(experimental) ||| （实验性）
(installed) ||| （已安装）
No releases with a foxhound zip were found. ||| 未找到包含 foxhound zip 的版本。
Choose a FoxHound release to download: ||| 选择要下载的 FoxHound 版本：
Install last downloads the newest stable FoxHound. Install old lets you pick any release, experimental ones included. ||| “安装最新版”下载最新的稳定版 FoxHound。“安装旧版”可选择任意版本，包括实验版。
Downloads the newest stable foxhound-windows-x64.zip. Experimental releases are not used. ||| 下载最新的稳定版 foxhound-windows-x64.zip。不会使用实验版。
Pick any FoxHound release, including experimental ones. ||| 选择任意 FoxHound 版本，包括实验版。
Darner Save ||| Darner 存档
VIctory Based Runners Save ||| 基于 VIctory 的运行器存档
Darner Mods ||| Darner 模组
VIctory Based Runners Mods ||| 基于 VIctory 的运行器模组
Works with the Victory based runners. ||| 适用于基于 Victory 的运行器。
No save folder yet. Run a Victory-based runner once; the folder is created automatically. ||| 尚无存档文件夹。运行一次基于 Victory 的运行器，文件夹会自动创建。
Found automatically: %LOCALAPPDATA%\victory\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| 自动查找：%LOCALAPPDATA%\victory\data\<TITLE_ID>\saves。每台电脑的 title ID 不同，启动器会为您查找。此处无法更改该文件夹。
%LOCALAPPDATA%\victory\mods. The launcher creates it if it is missing. The folder cannot be changed here. ||| %LOCALAPPDATA%\victory\mods。缺失时启动器会自动创建。此处无法更改该文件夹。
Recommended Runners for now ||| 目前推荐的运行器
NVIDIA ||| NVIDIA
AMD ||| AMD
•  Darner ||| •  Darner
•  Foxhound ||| •  Foxhound
•  ReVIctory ||| •  ReVIctory
Mods Installer ||| 模组安装器
ViceX-Darner ||| ViceX-Darner
GitHub ||| GitHub
Check for updates ||| 检查更新
Delete ||| 删除
Clear all mods ||| 清空所有模组
Darner Mods Folder ||| Darner 模组文件夹
VIctory Based Runners Mods Folder ||| VIctory 系列运行器模组文件夹
Not installed for any runner. ||| 未安装到任何运行器。
Warning: the mods listed here are the responsibility of their authors. Check the GitHub page yourself and make sure you trust a mod before you install or update it. This launcher does not check them for safety. ||| 警告：此处列出的模组由其作者负责。在安装或更新模组前，请自行查看 GitHub 页面，并确认您信任该模组。本启动器不检查模组的安全性。
Working... ||| 处理中...
Check manually added exe ||| 检查手动添加的 exe
Pick a darner.exe you put in place yourself. It counts as downloaded; its version is shown as unknown. ||| 选择您自行放置的 darner.exe。它将视为已下载，版本显示为未知。
Delete everything about darner ||| 删除与 Darner 相关的所有内容
Deletes darner.exe and the darner folder in %LOCALAPPDATA% (settings, cache, NVIDIA files, saves). ||| 删除 darner.exe 以及 %LOCALAPPDATA% 中的 darner 文件夹（设置、缓存、NVIDIA 文件、存档）。
Stop the game before deleting darner. ||| 删除 darner 前请先关闭游戏。
There is nothing to delete yet. Install the runner first. ||| 暂无可删除的内容。请先安装运行器。
Wait until darner has finished. ||| 请等待 darner 完成。
Choose the darner.exe you added yourself ||| 选择您自行添加的 darner.exe
The file must be darner.exe. ||| 文件必须是 darner.exe。
Checking darner.exe against all releases... ||| 正在将 darner.exe 与所有版本进行比对...
darner.exe is set. Note: game_scarlett_master.exe was not found in that folder; darner must be in the game's folder. ||| darner.exe 已设置。注意：该文件夹中未找到 game_scarlett_master.exe；darner 必须位于游戏文件夹中。
NVIDIA REFLEX ||| NVIDIA REFLEX
On ||| 开
On + Boost ||| 开 + Boost
UPSCALE ||| 超分辨率
SERIES X INPUT (sets the DLSS mode) ||| SERIES X 输入（设置 DLSS 模式）
SERIES S INPUT (sets the DLSS mode) ||| SERIES S 输入（设置 DLSS 模式）
SERIES X OUTPUT ||| SERIES X 输出
SERIES S OUTPUT ||| SERIES S 输出
Off (no DLSS) ||| 关闭（无 DLSS）
Off (no DLSS): 1280x720 ||| 关闭（无 DLSS）：1280x720
DLAA: 1920x1080 (not supported on Series S) ||| DLAA：1920x1080（Series S 不支持）
Quality: 1280x720 ||| 质量：1280x720
Balanced: 1113x626 ||| 平衡：1113x626
Performance: 960x540 ||| 性能：960x540
Ultra Performance: 640x360 ||| 超级性能：640x360
1920x1080 (the game's) ||| 1920x1080（游戏原生）
2560x1440 (experimental) ||| 2560x1440（实验性）
3840x2160 (experimental, 8 GB cards may run out of memory) ||| 3840x2160（实验性，8 GB 显卡可能内存不足）
Needs DLSS on, or FSR 4 as the frame generation type. ||| 需要开启 DLSS，或将帧生成类型设为 FSR 4。
Get NVIDIA DLSS files ||| 获取 NVIDIA DLSS 文件
Get AMD FSR files ||| 获取 AMD FSR 文件
Open darner-settings.txt ||| 打开 darner-settings.txt
Preloads the shaders once, for this start only, then launches the game. ||| 仅本次启动时预加载一次着色器，然后启动游戏。
Downloads: each button opens a window that runs the Darner command (darner get-dlss, or darner get-fsr) and stays open until you close it. ||| 下载：每个按钮都会打开一个窗口运行 Darner 命令（darner get-dlss 或 darner get-fsr），直到您关闭它为止。
Pipeline / shared cache for Darner ||| Darner 的管线 / 共享缓存
Storage & Cache ||| 存储与缓存
Auto Save ||| 自动存档
Re-Save ||| 恢复存档
Darner Save folder ||| Darner 存档文件夹
VIctory Based Runners Save folder ||| VIctory 系列运行器存档文件夹
Saves from the saves folder of the GitHub repository. Install puts the chosen save into Darner, the Victory based runners, or both. ||| 来自 GitHub 仓库 saves 文件夹的存档。“安装”会把所选存档放入 Darner、VIctory 系列运行器，或两者。
Controls and display ||| 控制与显示
Performance (advanced) ||| 性能（高级）
FPS and stats position ||| FPS 与统计信息位置
Which corner the frame-rate line and the stats panel sit in. Pick one where they do not cover the game's own display, such as health (top left) or cash and ammo (top right). ||| 帧率行和统计面板所在的角落。请选择不会遮挡游戏自身显示的位置，例如生命值（左上）或金钱和弹药（右上）。
Top left ||| 左上
Top right ||| 右上
Bottom left ||| 左下
Bottom right ||| 右下
Stats panel transparency ||| 统计面板透明度
How see-through the stats panel is. ||| 统计面板的透明程度。
HDR (turn on Windows HDR first) ||| HDR（请先开启 Windows 的 HDR）
On: The game renders HDR for your screen's brightness. Off: SDR, as before. ||| 开：游戏根据屏幕亮度输出 HDR。关：与之前一样使用 SDR。
Map key speed ||| 地图按键速度
How far the keys push the stick in the map and menus, so WASD moves the selection slower. 1 is full speed, as the game has it. On foot keys are not changed. ||| 按键在地图和菜单中推动摇杆的幅度，因此 WASD 移动选择会更慢。1 为游戏原本的全速。步行时的按键不变。
0.5 (default) ||| 0.5（默认）
1 (full) ||| 1（全速）
Skip intro videos ||| 跳过开场视频
On: Skips the logos and intro videos at the start. Videos during play still play. ||| 开：跳过开始时的标志和开场视频。游戏中的视频仍会播放。
Sharpen amount ||| 锐化强度
Sharpens the picture DLSS makes, before the interface is drawn. Higher is sharper. Only with DLSS on. ||| 在绘制界面之前锐化 DLSS 生成的画面。数值越高越锐利。仅在开启 DLSS 时有效。
Sharpener ||| 锐化器
NIS follows edges. CAS sharpens fine texture too. CAS only works on a picture of 8-bit colour; else NIS. ||| NIS 沿边缘锐化。CAS 也会锐化细小纹理。CAS 仅适用于 8 位色彩画面，否则使用 NIS。
Texture LOD bias ||| 纹理 LOD 偏移
A texture level-of-detail bias added to the samplers the game makes. OFF is the game's own. ||| 添加到游戏采样器的纹理细节层级偏移。OFF 为游戏自身的设置。
AUTO (DLSS) ||| 自动（DLSS）
AUTO SOFT ||| 自动柔和
Card reads game memory ||| 显卡读取游戏内存
On: The card reads parts of the game memory where they are, not a copy. Less PC memory. May be slower or not work with every card. Off: copies, as before. ||| 开：显卡直接读取游戏内存的部分内容，而不是复制。占用更少的电脑内存。可能较慢，或在某些显卡上无法工作。关：与之前一样使用复制。
Off (copies) ||| 关（复制）
Part ||| 部分
Part and buffers ||| 部分及缓冲区
World Smith Trainer VI ||| World Smith Trainer VI
Install worldsmith.dll into: ||| 将 worldsmith.dll 安装到：
Choose at least one runner. ||| 请至少选择一个运行器。
WARNING: This warning applies to ALL mods in this list. The mods are the responsibility of their authors. Check each mod's GitHub page yourself and make sure you trust it before you install it. ||| 警告：此警告适用于本列表中的所有模组。模组由其作者负责。安装前请自行查看每个模组的 GitHub 页面，并确认您信任它。
1. Get ReVIctory ||| 1. 获取 ReVIctory
Launch ReVIctory ||| 启动 ReVIctory
Running... ||| 运行中...
Choose a ReVIctory release to download: ||| 选择要下载的 ReVIctory 版本：
Install downloads victory.exe into your Game Folder (set in Settings). Launch Game starts it; Stop Game ends it. ||| 安装会将 victory.exe 下载到设置中的游戏文件夹。启动游戏会运行它；停止游戏会结束它。
Set the Game Folder in Settings first. victory.exe is downloaded into it. ||| 请先在设置中选择游戏文件夹，victory.exe 将下载到那里。
Delete victory.exe in folder ||| 删除文件夹中的 victory.exe
Delete everything about ReVIctory ||| 删除有关 ReVIctory 的所有内容
ASPECT RATIO (Series X 1440p picture) ||| 宽高比（Series X 1440p 画面）
1.5. Get Community Fix ||| 1.5. 获取社区补丁
3. Game settings ||| 3. 游戏设置
A community patch/fix for larp.exe, but it is not required. When you update the runner normally, you need to apply this patch again. ||| larp.exe 的社区补丁/修复，但不是必需的。正常更新 runner 后，需要重新应用此补丁。
(Patch applied) ||| （已应用补丁）
(Not applied, but not required) ||| （未应用，但不是必需的）
Install V ||| 安装 V
Delete Community fix ||| 删除社区补丁
Change game folder ||| 更改游戏文件夹
Change folder ||| 更改文件夹
Pick the game folder. It is also the Game Folder in Settings, and game-dir.txt is rewritten with it. ||| 选择游戏文件夹。它同时也是设置中的 Game Folder，并会用它重写 game-dir.txt。
Choose the game folder ||| 选择游戏文件夹
Choose a fix release (newest first): ||| 选择一个修复版本（最新的在前）：
Choose a CNF release to download: ||| 选择要下载的 CNF 版本：
Download the normal runner first: 1. Get the runner. ||| 请先下载普通 runner：1. 获取 runner。
Not applied yet. Click Install V. ||| 尚未应用。请点击“安装 V”。
Puts back the normal larp.exe (larp-original.exe). Works only while the fix is applied. ||| 恢复普通的 larp.exe（larp-original.exe）。仅在已应用补丁时可用。
GPU: AMD ||| GPU: AMD
GPU: Nvidia ||| GPU: Nvidia
GitHub ↗ ||| GitHub ↗
•  CNF ||| •  CNF
Your current save was kept in a backup folder called saves.old, next to the saves folder, for: {0}. ||| 您当前的存档已保存在存档文件夹旁的备份文件夹 saves.old 中，用于：{0}。
This backup stays the same from now on, however often you install. To bring your current save back, press Re-Save. ||| 此后无论安装多少次，此备份都保持不变。要恢复当前存档，请按 Re-Save。
VIctory Based Runners ||| 基于 VIctory 的运行器
There is no victory.exe to delete yet. Install the runner first. ||| 还没有可删除的 victory.exe。请先安装运行器。
{0} is not in the CNF folder. Install CNF again. ||| {0} 不在 CNF 文件夹中。请重新安装 CNF。
Delete everything in the mods folder of {0}? ||| 删除 {0} 的 mods 文件夹中的所有内容？
Some files could not be deleted: ||| 部分文件无法删除：
Frame-rate cap ||| 帧率上限
Upscaler ||| 超分辨率
Upscaler mode ||| 超分辨率模式
Upscaler sharpening ||| 超分辨率锐化
Frame generator ||| 帧生成器
Texture detail ||| 纹理细节
Render scale (title's) ||| 渲染缩放（游戏自身）
Temporal anti-aliasing ||| 时间抗锯齿
Motion blur ||| 运动模糊
Motion blur limit ||| 运动模糊上限
Motion blur scale ||| 运动模糊缩放
Gamma ||| 伽马
Sync interval ||| 同步间隔
Desired frame rate ||| 期望帧率
Sun shadow quality ||| 太阳阴影质量
Global illumination quality ||| 全局光照质量
Graphics quality preset ||| 画质预设
Lighting quality ||| 光照质量
Local shadow quality ||| 局部阴影质量
Mirror quality ||| 镜面质量
Particle quality ||| 粒子质量
Reflection quality ||| 反射质量
Subsurface scattering ||| 次表面散射
Tessellation ||| 曲面细分
Texture quality ||| 纹理质量
Volumetrics quality ||| 体积效果质量
Water quality ||| 水面质量
Asynchronous compute ||| 异步计算
Light through thin surfaces ||| 透过薄表面的光
Ray-tracing structure quality ||| 光线追踪结构质量
Damage models ||| 损伤模型
Decal quality ||| 贴花质量
Decoration texture shift ||| 装饰纹理偏移
Deep surface quality ||| 深层表面质量
Sun screen-space shadows ||| 太阳屏幕空间阴影
Fur display quality ||| 毛发显示质量
Grass detail distance ||| 草地细节距离
Hair memory budget ||| 头发内存预算
Hair simulation quality ||| 头发模拟质量
Object detail distance ||| 物体细节距离
Texture distance, all ||| 纹理距离（全部）
Texture distance, high mat ||| 纹理距离（高细节材质）
Texture distance, medium mat ||| 纹理距离（中细节材质）
Texture distance, low mat ||| 纹理距离（低细节材质）
Texture distance, buildings ||| 纹理距离（建筑）
Texture distance, objects ||| 纹理距离（物体）
Texture distance, HD models ||| 纹理距离（HD 模型）
Texture distance, lone HD ||| 纹理距离（孤立 HD）
Texture distance, distant ||| 纹理距离（远处）
Texture distance, far 1 ||| 纹理距离（远 1）
Texture distance, far 2 ||| 纹理距离（远 2）
Texture distance, far 3 ||| 纹理距离（远 3）
Texture distance, far 4 ||| 纹理距离（远 4）
Small object cull size ||| 小物体剔除大小
Texture upgrades a frame ||| 每帧纹理升级数
Texture streaming quality ||| 纹理流送质量
Lens flare resolution shift ||| 镜头光晕分辨率偏移
People texture limit ||| 人物纹理上限
People props texture limit ||| 人物道具纹理上限
Parallax occlusion quality ||| 视差遮蔽质量
Ray-traced sun shadows ||| 光线追踪太阳阴影
Ray-traced local shadows ||| 光线追踪局部阴影
Ray-traced distant lights ||| 光线追踪远处光源
Ray-traced moving shadows ||| 光线追踪移动阴影
See-through shadow quality ||| 透视表面阴影质量
Tinted see-through shadows ||| 有色透视表面阴影
Grass shadows ||| 草地阴影
Long shadows ||| 长阴影
Particle shadows ||| 粒子阴影
Soft shadows ||| 柔和阴影
Sharpening strength (adv.) ||| 锐化强度（高级）
Screen-space samples ||| 屏幕空间采样
Transfer queues ||| 传输队列
Tree quality ||| 树木质量
Tree tessellation ||| 树木曲面细分
Imposter quality ||| 替身模型质量
Vehicle detail bias ||| 载具细节偏差
Vehicle texture limit ||| 载具纹理上限
High-detail vehicles ||| 高细节载具
Volumetric lighting quality ||| 体积光照质量
Volumetric full resolution ||| 全分辨率体积效果
Water lighting quality ||| 水面光照质量
Water reflection width ||| 水面反射宽度
Water reflection height ||| 水面反射高度
Water screen-space reflection ||| 水面屏幕空间反射
Water simulation quality ||| 水面模拟质量
Water wave simulation ||| 水波模拟
Water tessellation ||| 水面曲面细分
Weapon texture limit ||| 武器纹理上限
Height-map shadow quality ||| 高度图阴影质量
Map multisampling ||| 地图多重采样
Variable-rate shading ||| 可变速率着色
Time-of-day quality ||| 昼夜效果质量
Texture level bias ||| 纹理级别偏移
Output size the title renders at: its window, its back buffers and the targets sized from the output (the render size is a part of it). Takes effect at the next start (the title makes its window and back buffers at this size once, at start). ||| 游戏渲染的输出尺寸：其窗口、后备缓冲以及根据输出尺寸调整的目标（渲染尺寸是其中的一部分）。在下次启动时生效（游戏会在启动时以此尺寸创建一次窗口和后备缓冲）。
Frames a second the title aims for: the frame interval it asks for and the least step of its game clock. Takes effect at once. ||| 游戏瞄准的每秒帧数：它请求的帧间隔以及其游戏时钟的最小步长。立即生效。
What upscales the picture: NVIDIA DLSS, or AMD FSR (FSR 4 on the AMD cards that have it, else FSR 3.1), in place of the title's own, which renders at two thirds of the output size (off). Takes effect at once: the title makes its renderer's resources again. ||| 放大图像的方式：NVIDIA DLSS 或 AMD FSR（支持的 AMD 显卡使用 FSR 4，否则使用 FSR 3.1），取代游戏自带的放大方式（游戏以输出尺寸的三分之二渲染，关闭时）。立即生效：游戏会重新创建其渲染资源。
Render size while DLSS or FSR upscales, each side as a part of the output's: quality 0.667, balanced 0.58, performance 0.5, ultra performance 0.333, to the nearest multiple of 16 pixels. Takes effect at once: the title makes its renderer's resources again. ||| DLSS 或 FSR 放大时的渲染尺寸，每条边占输出的比例：质量 0.667、平衡 0.58、性能 0.5、超级性能 0.333，并取最接近的 16 像素倍数。立即生效：游戏会重新创建其渲染资源。
Sharpening of the upscaled picture: FSR's own under FSR, NVIDIA Image Scaling's under DLSS, none with the title's own upscaler. The title's own sharpening never runs with an upscaler. Takes effect at once. ||| 放大图像的锐化：使用 FSR 时为 FSR 自带锐化，使用 DLSS 时为 NVIDIA Image Scaling 锐化，使用游戏自带放大时无锐化。游戏自带的锐化在使用放大时从不运行。立即生效。
Pictures generated between the title's frames: one, two or three to each (2x to 4x; FSR makes one). Needs DLSS or FSR upscaling. Takes effect at once. ||| 游戏帧之间生成的画面：每帧一、二或三张（2 倍至 4 倍；FSR 只生成一张）。需要 DLSS 或 FSR 放大。立即生效。
What generates the pictures between the title's frames: NVIDIA DLSS frame generation, or AMD FSR's. Either works with either upscaler. Takes effect at once. ||| 在游戏帧之间生成画面的方式：NVIDIA DLSS 帧生成或 AMD FSR 帧生成。两者都可与任一放大方式配合使用。立即生效。
The driver starts each frame's game tick as late as the card can take the frame, so what the pad does shows sooner. Boost also holds the card at its highest clock. NVIDIA cards. Takes effect at once. ||| 驱动程序会在显卡能承受的最晚时刻开始每帧的游戏时钟，因此手柄的操作会更快显示。Boost 还会让显卡保持在最高频率。NVIDIA 显卡。立即生效。
Streamed textures one or two levels coarser than the title asks for, at every distance: each level down takes about three quarters off the nearest textures' memory on the card. For a card whose memory fills (the VRAM row of the panel, F9). Takes effect at once. ||| 流送纹理比游戏请求的低一到两级，适用于所有距离：每降一级，显卡上最近纹理的内存约减少四分之三。适用于显存会被占满的显卡（面板中的 VRAM 行，F9）。立即生效。
The title's temporal anti-aliasing: 0 turns it off, above 0 on (1 is the title's default). Takes effect at once: the title makes its renderer's resources again. ||| 游戏的时间抗锯齿：0 为关闭，大于 0 为开启（1 为游戏默认值）。立即生效：游戏会重新创建其渲染资源。
Longest blur, the limit of the motion blur's length (the title's default is 16). Takes effect at once. ||| 最长模糊，即运动模糊长度的上限（游戏默认值为 16）。立即生效。
Strength of the motion blur, a factor on its length (the title's default is 1). Takes effect at once. ||| 运动模糊强度，作用于其长度的系数（游戏默认值为 1）。立即生效。
Display refreshes a frame; it sets the frame rate only while the frame-rate cap is 0. Takes effect at once: the title makes its renderer's resources again. ||| 屏幕刷新率决定一帧的时长；仅当帧率上限为 0 时才设置帧率。立即生效：游戏会重新创建其渲染资源。
Quality of the sun's shadows. Takes effect at once: the title makes its renderer's resources again. ||| 太阳阴影的质量。立即生效：游戏会重新创建其渲染资源。
Quality of the global illumination. Takes effect at once: the title makes its renderer's resources again. ||| 全局光照的质量。立即生效：游戏会重新创建其渲染资源。
The title's graphics preset number; no reader of it was found. Takes effect at once. ||| 游戏的画质预设编号；未找到读取它的程序。立即生效。
Quality of the lighting. Takes effect at once. ||| 光照质量。立即生效。
Quality of mirror reflections. Takes effect at once: the title makes its renderer's resources again. ||| 镜面反射的质量。立即生效：游戏会重新创建其渲染资源。
Quality of particles. Takes effect at once. ||| 粒子的质量。立即生效。
Quality of reflections. Takes effect at once: the title makes its renderer's resources again. ||| 反射的质量。立即生效：游戏会重新创建其渲染资源。
Quality of subsurface scattering (skin and the like). Takes effect at once: the title makes its renderer's resources again. ||| 次表面散射的质量（皮肤等）。立即生效：游戏会重新创建其渲染资源。
Tessellation level. Takes effect at once. ||| 曲面细分级别。立即生效。
Texture quality; no reader of it was found. Takes effect at once. ||| 纹理质量；未找到读取它的程序。立即生效。
Quality of volumetric effects (fog, light shafts). Takes effect at once. ||| 体积效果（雾、光束）的质量。立即生效。
Quality of water. Takes effect at once. ||| 水面的质量。立即生效。
Quality of light through thin surfaces (leaves, cloth). Takes effect at once. ||| 光线透过薄表面（树叶、布料）的质量。立即生效。
Quality of the ray-tracing structures. Takes effect at once. ||| 光线追踪结构的质量。立即生效。
Damage models of vehicles and objects. Takes effect at once. ||| 载具和物体的损伤模型。立即生效。
Quality of decals. Takes effect at once. ||| 贴花的质量。立即生效。
Quality of deep surfaces (snow, mud, sand that deforms). Takes effect at once: the title makes its renderer's resources again. ||| 深层表面（雪、泥、会变形的沙）的质量。立即生效：游戏会重新创建其渲染资源。
Quality of the sun's screen-space shadows. Takes effect at once. ||| 太阳屏幕空间阴影的质量。立即生效。
Quality of fur. Takes effect at once. ||| 毛发的质量。立即生效。
Distance scale of grass detail. Takes effect at once. ||| 草地细节的距离比例。立即生效。
Memory budget of hair on the card. Takes effect at once. ||| 显卡上头发的内存预算。立即生效。
Quality of the hair simulation. Takes effect at once. ||| 头发模拟的质量。立即生效。
Distance scale of object detail. Takes effect at once. ||| 物体细节的距离比例。立即生效。
Size under which small objects are not drawn. Takes effect at once. ||| 低于此尺寸的小物体将不绘制。立即生效。
Quality of texture streaming. Takes effect at once. ||| 纹理流送的质量。立即生效。
Quality of parallax occlusion mapping. Takes effect at once. ||| 视差遮蔽映射的质量。立即生效。
Ray-traced shadows of the sun. Takes effect at once. ||| 光线追踪的太阳阴影。立即生效。
Ray-traced shadows of local lights. Takes effect at once. ||| 光线追踪的局部光源阴影。立即生效。
Ray-traced shadows of distant lights. Takes effect at once. ||| 光线追踪的远处光源阴影。立即生效。
Ray-traced shadows of moving objects. Takes effect at once. ||| 光线追踪的移动物体阴影。立即生效。
Quality of shadows of see-through surfaces. Takes effect at once. ||| 透视表面阴影的质量。立即生效。
Tinted shadows of see-through surfaces. Takes effect at once. ||| 透视表面的有色阴影。立即生效。
Quality of grass shadows. Takes effect at once. ||| 草地阴影的质量。立即生效。
Long shadows. Takes effect at once. ||| 长阴影。立即生效。
Shadows of particles. Takes effect at once. ||| 粒子阴影。立即生效。
Soft shadows. Takes effect at once: the title makes its renderer's resources again. ||| 柔和阴影。立即生效：游戏会重新创建其渲染资源。
Samples of the screen-space reflection and occlusion. Takes effect at once. ||| 屏幕空间反射与遮蔽的采样数。立即生效。
Quality of trees. Takes effect at once. ||| 树木的质量。立即生效。
Tessellation of trees. Takes effect at once. ||| 树木的曲面细分。立即生效。
Quality of imposters (flat stand-ins for distant objects). Takes effect at once. ||| 替身（远处物体的平面替代）的质量。立即生效。
Detail bias of vehicles. Takes effect at once. ||| 载具的细节偏差。立即生效。
Quality of the lighting of volumetric effects. Takes effect at once: the title makes its renderer's resources again. ||| 体积效果光照的质量。立即生效：游戏会重新创建其渲染资源。
Quality of the lighting of water. Takes effect at once: the title makes its renderer's resources again. ||| 水面光照的质量。立即生效：游戏会重新创建其渲染资源。
Width of the water reflection. Takes effect at once. ||| 水面反射的宽度。立即生效。
Height of the water reflection. Takes effect at once. ||| 水面反射的高度。立即生效。
Screen-space reflections on water. Takes effect at once. ||| 水面上的屏幕空间反射。立即生效。
Quality of the water simulation. Takes effect at once: the title makes its renderer's resources again. ||| 水面模拟的质量。立即生效：游戏会重新创建其渲染资源。
Quality of the water surface wave simulation. Takes effect at once. ||| 水面波浪模拟的质量。立即生效。
Tessellation of water. Takes effect at once. ||| 水面的曲面细分。立即生效。
Quality of the world height-map shadows. Takes effect at once. ||| 世界高度图阴影的质量。立即生效。
Multisampling of the map. Takes effect at once. ||| 地图的多重采样。立即生效。
Variable-rate shading. Takes effect at once. ||| 可变速率着色。立即生效。
Quality of the time-of-day effects. Takes effect at once. ||| 昼夜效果的质量。立即生效。
Texture level bias added by hand (below 0 sharper, above 0 blurrier). Takes effect at once. ||| 手动添加的纹理级别偏移（低于 0 更清晰，高于 0 更模糊）。立即生效。
Screen effects ||| 屏幕效果
Vignette ||| 暗角
The picture's own vignette. Off removes it. On is the game's own. Needs a restart. ||| 画面自带的暗角。关闭即移除，开启为游戏自带效果。需要重启。
Aim and speed vignette ||| 瞄准与速度暗角
The darker vignette when aiming or moving fast. Off removes it; the exposure metering then stays as it is in those moments. On is the game's own. Needs a restart. ||| 瞄准或快速移动时更暗的暗角。关闭即移除，此时曝光测量保持不变。开启为游戏自带效果。需要重启。
Dark screen edges ||| 屏幕暗边
The darkening at the top, bottom and sides. Off removes it. On is the game's own. Needs a restart. ||| 顶部、底部和两侧的变暗效果。关闭即移除，开启为游戏自带效果。需要重启。
Screen overlay ||| 屏幕叠加
The full-screen texture over the picture. Off removes it. On is the game's own. Needs a restart. ||| 画面上方的全屏纹理。关闭即移除，开启为游戏自带效果。需要重启。
Lens flare ||| 镜头光晕
Lens flare. Off removes it. Patches the 1.0.2.1 executable; another build is left alone. On is the game's own. Needs a restart. ||| 镜头光晕。关闭即移除。会修补 1.0.2.1 可执行文件；其他版本不受影响。开启为游戏自带效果。需要重启。
Depth of field ||| 景深
The blur of what is nearer or farther than the focus. Off removes it. On is the game's own. Needs a restart. ||| 焦点前后物体的模糊效果。关闭即移除，开启为游戏自带效果。需要重启。
The ray tracing of the game: Light, shadows, reflections. Off: Light estimate stands in. Software: The game's own ray tracing, slower and needs more card memory. Hardware: Its rays run on the ray tracing cores of the card. A trial. ||| 游戏的光线追踪：光照、阴影、反射。关闭：由光照估算代替。软件：游戏自带的光线追踪，较慢且需要更多显卡内存。硬件：光线在显卡的光线追踪核心上运行。试验性功能。
Hardware ||| 硬件
Software ||| 软件
Installing {0}... ||| 正在安装 {0}...
{0} = {1} written to settings.ini. ||| {0} = {1} 已写入 settings.ini。
Installed for: {0} ||| 已安装到：{0}
Update available: {0} ||| 有可用更新：{0}
Latest version: {0} ||| 最新版本：{0}
Up to date ({0}). ||| 已是最新（{0}）。
Installed: {0}. Update available: {1}. ||| 已安装：{0}。有可用更新：{1}。
Installed: {0} (up to date). ||| 已安装：{0}（已是最新）。
Latest release: {0}. Click Install to download it. ||| 最新版本：{0}。点击“安装”即可下载。
Input: {0} ||| 输入：{0}
Output: {0} ||| 输出：{0}
■  Stop Game ||| ■  停止游戏
Updated ||| 已更新
Updated: {0} ||| 已更新：{0}
1 level down ||| 低 1 级
2 levels down ||| 低 2 级
boost ||| 提升
full ||| 完整
ultra ||| 超
{0}  (experimental) ||| {0}  （实验性）
Cleared. This Custom Runner's buttons are disabled until a GitHub URL is set. ||| 已清除。在设置 GitHub 网址之前，此自定义运行器的按钮处于禁用状态。
Saved: {0} ||| 已保存：{0}
This runner has no console selection. ||| 此运行器没有控制台选项。
the latest release has no darner.exe. ||| 最新版本没有 darner.exe。
the latest release has no {0}. ||| 最新版本没有 {0}。
the latest release has no {0}. Use the Releases page. ||| 最新版本没有 {0}。请使用发布页面。
Foxhound.exe was not found in the zip. ||| 压缩包中未找到 Foxhound.exe。
Installed in {0} ||| 已安装到 {0}
The installed version is unknown. Latest release: {0}. Click Install to get it. ||| 已安装版本未知。最新版本：{0}。点击“安装”获取。
Add variable ||| 添加变量
No GitHub URL set yet. Set it in Custom Runners above. ||| 尚未设置 GitHub 网址。请在上方的“自定义运行器”中设置。
Exe runs ||| 程序运行
First frame ||| 首帧
Main menu ||| 主菜单
In the world ||| 进入世界
Playable ||| 可游玩
Complete ||| 完成
Groundwork ||| 基础工作
RT on ||| RT 开
RT off ||| RT 关
{n0} testers · {n1} with evidence ||| {n0} 名测试者 · {n1} 名提供证据
All files ||| 所有文件
The title's own render size as a part of the output size; while DLSS or FSR upscales its size is used instead. Takes effect at once: the title makes its renderer's resources again. ||| 游戏自身的渲染尺寸作为输出尺寸的一部分；当 DLSS 或 FSR 进行放大时，则改用其尺寸。立即生效：游戏会重新创建其渲染资源。
Quality of the shadows of local lights. Takes effect at once: the title makes its renderer's resources again. ||| 局部光源阴影的质量。立即生效：游戏会重新创建其渲染资源。
Lets the title run work on its asynchronous compute queue. Takes effect at once. ||| 允许游戏在其异步计算队列上运行工作。立即生效。
Resolution of decoration textures, as a power-of-two shift down. Takes effect at once: the title makes its renderer's resources again. ||| 装饰纹理的分辨率，以二的幂次向下位移表示。立即生效：游戏会重新创建其渲染资源。
Texture detail distance scale, all textures. Takes effect at once. ||| 纹理细节距离比例，所有纹理。立即生效。
Texture detail distance scale, high-detail materials. Takes effect at once. ||| 纹理细节距离比例，高细节材质。立即生效。
Texture detail distance scale, medium-detail materials. Takes effect at once. ||| 纹理细节距离比例，中细节材质。立即生效。
Texture detail distance scale, low-detail materials. Takes effect at once. ||| 纹理细节距离比例，低细节材质。立即生效。
Texture detail distance scale, buildings. Takes effect at once. ||| 纹理细节距离比例，建筑。立即生效。
Texture detail distance scale, objects. Takes effect at once. ||| 纹理细节距离比例，物体。立即生效。
Texture detail distance scale, high-detail models. Takes effect at once. ||| 纹理细节距离比例，高细节模型。立即生效。
Texture detail distance scale, high-detail models without a parent. Takes effect at once. ||| 纹理细节距离比例，无父级的高细节模型。立即生效。
Texture detail distance scale, distant models. Takes effect at once. ||| 纹理细节距离比例，远处模型。立即生效。
Texture detail distance scale, far models, level 1. Takes effect at once. ||| 纹理细节距离比例，远景模型，等级 1。立即生效。
Texture detail distance scale, far models, level 2. Takes effect at once. ||| 纹理细节距离比例，远景模型，等级 2。立即生效。
Texture detail distance scale, far models, level 3. Takes effect at once. ||| 纹理细节距离比例，远景模型，等级 3。立即生效。
Texture detail distance scale, far models, level 4. Takes effect at once. ||| 纹理细节距离比例，远景模型，等级 4。立即生效。
Texture detail upgrades the streamer makes a frame at most. Takes effect at once. ||| 流送器每帧最多执行的纹理细节升级。立即生效。
Resolution of lens flares, as a power-of-two division of the screen. Takes effect at once. ||| 镜头光晕的分辨率，为屏幕的二的幂次分之一。立即生效。
Highest texture quality of people. Takes effect at once. ||| 人物的最高纹理质量。立即生效。
Highest texture quality of people's props. Takes effect at once. ||| 人物道具的最高纹理质量。立即生效。
Lets the title use its transfer queues. Takes effect at once. ||| 允许游戏使用其传输队列。立即生效。
Highest texture quality of vehicles. Takes effect at once. ||| 载具的最高纹理质量。立即生效。
Vehicles in high detail at once. Takes effect at once. ||| 同时以高细节显示的载具。立即生效。
Ray marching of volumetric effects at an unclamped resolution. Takes effect at once: the title makes its renderer's resources again. ||| 以不受限分辨率进行体积效果的光线步进。立即生效：游戏会重新创建其渲染资源。
Highest texture quality of weapons. Takes effect at once. ||| 武器的最高纹理质量。立即生效。
  by ReTerryDavis ||| 作者：ReTerryDavis
  by readmet3xt-lab ||| 作者：readmet3xt-lab
  by recklessfish ||| 作者：recklessfish
Top 10 of The race, from  ||| The race 前 10，来自
The title's motion blur. Takes effect at once: the title makes its renderer's resources again. ||| 游戏的运动模糊。立即生效：游戏会重新创建其渲染资源。
The picture's gamma, 2.4 at the title's default of 15 (gamma x 0.0533 + 1.6). Takes effect at once. ||| 画面伽马值，在游戏默认值 15 时为 2.4（gamma x 0.0533 + 1.6）。立即生效。
A frame rate the title keeps beside the cap; no reader of it was found. Takes effect at once. ||| 游戏在上限旁保持的帧率；未找到读取它的程序。立即生效。
A second sharpening strength, of the advanced part; no reader of it was found. Takes effect at once. ||| 高级部分的第二个锐化强度；未找到读取它的程序。立即生效。
Installed in {0} (release {1}) ||| 已安装于 {0}（版本 {1}）
Only Install "Update" if you have a full build! ||| 只有在已安装完整版时才安装 "Update"！
Export/Import Save ||| 导出/导入存档
Export Save ||| 导出存档
Import Save ||| 导入存档
Choose the runner whose save you want to export. ||| 请选择要导出存档的运行器。
No installed runner has a saves folder yet. ||| 已安装的运行器中尚无存档文件夹。
Exported {0}. ||| 已导出 {0}。
Do not select a sub-folder or a parent folder of the saves folder. You must select the saves folder itself. ||| 请勿选择存档文件夹的子文件夹或父文件夹，必须直接选择存档文件夹本身。
Name this save ||| 为此存档命名
Give the save a name: ||| 请为存档命名：
A save with this name already exists. ||| 已存在同名存档。
Imported {0}. ||| 已导入 {0}。
Export failed: {0} ||| 导出失败：{0}
Import failed: {0} ||| 导入失败：{0}
The folder must be named "saves". Choose the saves folder itself. ||| 文件夹必须名为 "saves"。请选择存档文件夹本身。
The name contains characters that are not allowed in a file name. ||| 名称包含文件名中不允许的字符。
Choose folder ||| 选择文件夹
MFG Unlocker for Nvidia ||| 适用于 Nvidia 的 MFG Unlocker
Unlocks Multi Frame Generation for Nvidia cards. It does NOT work on AMD cards! ||| 为 Nvidia 显卡解锁多帧生成。AMD 显卡无法使用！
Install MFG Unlocker into: ||| 将 MFG Unlocker 安装到：
Could not read the MFG Unlocker release page: {0} ||| 无法读取 MFG Unlocker 发布页面：{0}
The newest release has no MFGUnlocker zip. ||| 最新版本没有 MFGUnlocker 压缩包。
Could not read the MFG Unlocker releases: {0} ||| 无法读取 MFG Unlocker 的发布版本：{0}
No MFG Unlocker release with a zip was found. ||| 未找到带压缩包的 MFG Unlocker 版本。
Choose an MFG Unlocker version to download: ||| 选择要下载的 MFG Unlocker 版本：
Install an older MFG Unlocker ||| 安装较早的 MFG Unlocker 版本
Delete MFGUnlocker.dll from: {0}? Other mods are not touched. ||| 从 {0} 删除 MFGUnlocker.dll？其他模组不会受影响。
Could not install MFG Unlocker: {0} ||| 无法安装 MFG Unlocker：{0}
The zip has no MFGUnlocker.dll. ||| 压缩包中没有 MFGUnlocker.dll。
(newest) ||| （最新）
Select Version (+ Pre-Release) ||| 选择版本（全部）
Stable Last ||| 最新稳定版
Controller Navigation: ON ||| 手柄导航：开
Controller Navigation: OFF ||| 手柄导航：关
Move through the launcher with an Xbox (XInput) controller: D-pad or left stick to move, A to select, B to go back, LB/RB to switch pages. Paused while a game is running. PlayStation pads work through Steam Input or DS4Windows. ||| 使用 Xbox（XInput）手柄浏览启动器：方向键或左摇杆移动，A 选择，B 返回，LB/RB 切换页面。游戏运行时暂停。PlayStation 手柄可通过 Steam Input 或 DS4Windows 使用。
Delete the selected local save. GitHub saves cannot be deleted. ||| 删除所选的本地存档。GitHub 存档无法删除。
Only local saves can be deleted. Saves from GitHub are not affected. ||| 只能删除本地存档。GitHub 存档不会受影响。
Delete this local save? This cannot be undone. ||| 删除此本地存档？此操作无法撤销。
Could not delete the save: {0} ||| 无法删除存档：{0}
Deleted {0}. ||| 已删除 {0}。
Quit ||| 退出
Quit Americas Launcher? ||| 退出 Americas Launcher？
Game ||| 游戏
Runners & Storage ||| 运行器与存储
Check folders.txt and finish any pending folder move in Darner, then refresh. ||| 请检查 folders.txt，在 Darner 中完成尚未结束的文件夹移动操作，然后刷新。
Check the Vodka data folder in Launch Options before managing saves. ||| 管理存档前，请在启动选项中检查 Vodka 数据文件夹。
Limit startup update checks to once every 10 hours ||| 启动时每 10 小时最多检查一次更新
Uninstall Darner… ||| 卸载 Darner…
Uninstall ReVIctory… ||| 卸载 ReVIctory…
Saves, data and mods are kept by default. ||| 默认保留存档、数据和模组。
Delete only {0}? Other files are kept. ||| 仅删除 {0}？其他文件将保留。
Remove {0} and its local files? The game folder is kept. ||| 移除 {0} 及其本地文件？游戏文件夹将保留。
Clear this box to also delete saves, data and mods. ||| 取消勾选此项也会删除存档、数据和模组。
Keep saves, data and mods ||| 保留存档、数据和模组
Remove only bin\larp.exe? Other files in this custom folder are kept. ||| 仅删除 bin\larp.exe？将保留此自定义文件夹中的其他文件。
Launcher updates ||| 启动器更新
Yes ||| 是
No ||| 否
Folders ||| 文件夹
soon ||| 即将推出
Update Available ||| 有可用更新
Launcher Language ||| 启动器语言
Show Runners Name: ON ||| 显示 runner 名称：开
Show the runner's name on Discord while a game is running. Turn this off to only show GTA VI. ||| 游戏运行时在 Discord 中显示 runner 名称。关闭则只显示 GTA VI。
Pipeline / shared cache for CNF ||| CNF 的管线/共享缓存
Pipeline / shared cache for Original CNF ||| Original CNF 的管线/共享缓存
Pipeline / shared cache for Larpcity ||| Larpcity 的管线/共享缓存
Pipeline / shared cache for Larp-AMD ||| Larp-AMD 的管线/共享缓存
Show your Americas Launcher status on Discord while the launcher is open. ||| 启动器打开时，在 Discord 上显示 Americas Launcher 状态。
Show the active build name on Discord while a game is running. Turn this off to only show GTA VI. ||| 游戏运行时在 Discord 上显示当前版本名称。关闭后仅显示 GTA VI。
If Windows Security flags Original CNF, keep the file blocked. Check the download source and ask the runner’s maintainers to review the alert before running it. ||| 如果 Windows 安全中心对 Original CNF 发出警报，请保持文件处于阻止状态。请核实下载来源，并在运行前请运行器维护者检查警报。
Mods for CNF may not work yet. This has not been tested. ||| CNF 的模组可能暂时无法使用，尚未测试。
%LOCALAPPDATA%\CNF-Larp\mods. The launcher creates it if it is missing. The folder cannot be changed here. ||| %LOCALAPPDATA%\CNF-Larp\mods。如果缺失，启动器会创建它。此处无法更改该文件夹。
Found automatically: %LOCALAPPDATA%\CNF-Larp\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| 自动查找：%LOCALAPPDATA%\CNF-Larp\data\<TITLE_ID>\saves。每台电脑的标题 ID 不同，因此启动器会自动为你查找。此处无法更改该文件夹。
Not found yet. Start CNF once so its data\TITLE_ID\saves folder is created, then press Refresh. ||| 尚未找到。请先启动一次 CNF 以创建 data\TITLE_ID\saves 文件夹，然后点击 Refresh。
Not found yet. Start CNF once, so its data\TITLE_ID folder is made, then open this page again. ||| 尚未找到。请先启动一次 CNF 以创建 data\TITLE_ID 文件夹，然后重新打开此页面。
Play Series S ||| 运行 Series S
Play Series X ||| 运行 Series X
The GitHub addresses of the runners are here. Click a runner to open its page in your browser. ||| 这里是各 runner 的 GitHub 地址。点击某个 runner 即可在浏览器中打开其页面。
Which runner's saves do you want to bring back? ||| 要恢复哪个 runner 的存档？
There is no saves.old backup to bring back yet. A backup is made the first time you press Install. ||| 尚没有可恢复的 saves.old 备份。第一次点击 Install 时会创建备份。
Restore the original saves for {0}? ||| 要恢复 {0} 的原始存档吗？
The oldest backup is from {0}. ||| 最早的备份创建于 {0}。
Your current saves will move to saves.replaced and replace any previous copy there. ||| 当前存档将移至 saves.replaced 文件夹，并替换其中已有的副本。
Re-Saved: {0}. ||| 已恢复：{0}
Installed {0} into {1}. ||| 已将 {0} 安装到 {1}。
Start {0} once first, so its saves folder (data\<TITLE_ID>\saves) is created. Nothing was installed there. ||| 请先启动一次 {0}，以创建其存档文件夹（data\<TITLE_ID>\saves）。未在那里安装任何内容。
Choose a save in the list first. ||| 请先在列表中选择一个存档。
Loading saves... ||| 正在加载存档...
No saves in the list yet. ||| 列表中暂无存档。
Wait until CNF has finished. ||| 请等待 CNF 完成。
Set the Game Folder in Settings first. game-dir.txt is written with it. ||| 请先在设置中设置 Game Folder，game-dir.txt 将据此写入。
Install downloads larp.zip, extracts it and writes game-dir.txt with your Game Folder. Play runs series-s.cmd or series-x.cmd. ||| Install 会下载 larp.zip 并解压，同时用你的 Game Folder 写入 game-dir.txt。Play 会运行 series-s.cmd 或 series-x.cmd。
Downloads the newest larp.zip. ||| 下载最新的 larp.zip。
Different build ||| 版本不同
Installed build: {0}. Use Install to switch to {1}. ||| 已安装的版本：{0}。点击“安装”切换到 {1}。
Install save ||| 安装存档
(applied) ||| （已应用）
This deletes victory.exe and the whole folder {0}, including its settings, cache and saves. Continue? ||| 这将删除 victory.exe 和整个文件夹 {0}，包括其设置、缓存和存档。继续吗？
This deletes darner.exe and the whole folder {0}, including its settings, cache, NVIDIA files and any Darner saves. Continue? ||| 这将删除 darner.exe 和整个文件夹 {0}，包括其设置、缓存、NVIDIA 文件和所有 Darner 存档。继续吗？
Delete ViceX-Darner (vicex.dll and the vicex folder) from: {0}? Other mods are not touched. ||| 从 {0} 中删除 ViceX-Darner（vicex.dll 和 vicex 文件夹）？其他模组不会被改动。
Delete worldsmith.dll from: {0}? Other mods are not touched. ||| 从 {0} 中删除 worldsmith.dll？其他模组不会被改动。
Could not check for updates (offline?). ||| 无法检查更新（是否离线？）
Could not check the release page: {0} ||| 无法检查发布页面：{0}
Could not delete everything about ReVIctory: {0} ||| 无法完全删除 ReVIctory：{0}
Could not delete everything about darner: {0} ||| 无法完全删除 darner：{0}
Could not delete everything: {0} ||| 无法全部删除：{0}
Could not delete victory.exe: {0} ||| 无法删除 victory.exe：{0}
Could not install ViceX-Darner: {0} ||| 无法安装 ViceX-Darner：{0}
Could not install World Smith Trainer VI: {0} ||| 无法安装 World Smith Trainer VI：{0}
Could not load the CNF releases: {0} ||| 无法加载 CNF 版本：{0}
Could not load the ReVIctory releases: {0} ||| 无法加载 ReVIctory 版本：{0}
Could not load the fix releases: {0} ||| 无法加载修复版本：{0}
Could not load the other releases from the release page: {0} ||| 无法从发布页面加载其他版本：{0}
Could not load the saves list: {0} ||| 无法加载存档列表：{0}
Could not make the saves.old backup: {0} ||| 无法创建 saves.old 备份：{0}
Could not open the file: {0} ||| 无法打开文件：{0}
Could not read the CNF release page: {0} ||| 无法读取 CNF 发布页面：{0}
Could not read the ViceX-Darner release page: {0} ||| 无法读取 ViceX-Darner 发布页面：{0}
Could not read the World Smith Trainer VI release page: {0} ||| 无法读取 World Smith Trainer VI 发布页面：{0}
Could not read the fix releases: {0} ||| 无法读取修复版本：{0}
Could not start Foxhound.exe: {0} ||| 无法启动 Foxhound.exe：{0}
Could not start darner.exe: {0} ||| 无法启动 darner.exe：{0}
Re-Save failed: {0} ||| Re-Save 失败：{0}
Failed to delete Darner cache: {0} ||| 无法删除 Darner 缓存：{0}
Failed to delete the CNF cache: {0} ||| 无法删除 CNF 缓存：{0}
Changes are written to {0} at once. Some take effect at the next start. ||| 更改会立即写入 {0}。部分更改将在下次启动时生效。
Not written: {0} ||| 未写入：{0}
Install failed (is the game still running?): {0} ||| 安装失败（游戏是否仍在运行？）：{0}
Delete failed (is the game still running?): {0} ||| 删除失败（游戏是否仍在运行？）：{0}
Downloading larp.zip... ||| 正在下载 larp.zip...
Downloading victory.exe... ||| 正在下载 victory.exe...
Downloads the newest leila.exe into the folder you choose. ||| 将最新的 leila.exe 下载到所选文件夹。
Downloads the newest victory.exe. ||| 下载最新的 victory.exe。
Deletes the victory.exe in the game folder. ||| 删除游戏文件夹中的 victory.exe。
Deletes victory.exe and the revictory folder in %LOCALAPPDATA% (settings, cache, saves). ||| 删除 victory.exe 以及 %LOCALAPPDATA% 中的 revictory 文件夹（设置、缓存、存档）。
Install darner.exe first (Install last or Install old). ||| 请先安装 darner.exe（Install last 或 Install old）。
Install last downloads the newest victory.exe. Install old lets you pick any release. ||| Install last 会下载最新的 victory.exe。Install old 可让你选择任意版本。
No Windows fix was found in the releases. ||| 发布中未找到适用于 Windows 的修复。
No darner.exe is in that folder yet. Click Install to download it there. ||| 该文件夹中还没有 darner.exe。点击 Install 即可下载到此处。
No releases with a larp.zip were found. ||| 未找到包含 larp.zip 的发布。
No releases with a leila.exe were found. ||| 未找到包含 leila.exe 的发布。
No releases with a victory.exe were found. ||| 未找到包含 victory.exe 的发布。
Open Release ||| 打开发布
Open this build's test report on portwatch-vi.xyz ||| 在 portwatch-vi.xyz 上打开此版本的测试报告
Open this project's repository ||| 打开项目仓库
Opens portwatch-vi.xyz in your browser to report a test. ||| 在浏览器中打开 portwatch-vi.xyz 以报告测试。
Pick a victory.exe you put in place yourself. It counts as downloaded; its version is shown as unknown if no release matches. ||| 选择你自己放入的 victory.exe。它会被视为已下载；如果没有匹配的发布，其版本将显示为未知。
Pick an earlier release of leila.exe. ||| 选择较早的 leila.exe 版本。
Pick any ReVIctory release. ||| 选择任意 ReVIctory 发布。
Pick any release. ||| 选择任意发布。
Pick the folder where darner.exe is (the folder with the game's exe). Nothing is downloaded. ||| 选择 darner.exe 所在的文件夹（即游戏 exe 所在的文件夹）。不会下载任何内容。
Stop the game before deleting ReVIctory. ||| 删除 ReVIctory 之前请先停止游戏。
Stop the game before deleting victory.exe. ||| 删除 victory.exe 之前请先停止游戏。
The file must be victory.exe. ||| 文件必须是 victory.exe。
Wait until victory.exe has finished. ||| 请等待 victory.exe 完成。
Choose the victory.exe you added yourself ||| 选择你自己添加的 victory.exe
Checking victory.exe against all releases... ||| 正在将 victory.exe 与所有发布进行比对...
Choose a release of leila.exe to download: ||| 选择要下载的 leila.exe 版本：
Choose the folder for leila.exe (Leila sets up its game folder on first start) ||| 选择 leila.exe 的文件夹（Leila 会在首次启动时设置其游戏文件夹）
Closest effort to playable ||| 最接近可玩的程度
CNF Mods Folder ||| CNF 模组文件夹
CNF Save folder ||| CNF 存档文件夹
Install "{0}" into: ||| 将“{0}”安装到：
Top 10 of The race, from ||| The race 前 10，来自
The options of the game's F10 menu. Each change is written to settings.ini. ||| 游戏 F10 菜单的选项。每次更改都会写入 settings.ini。
F9 shows the performance panel (frame rate and time, memory); F10 the settings menu: the upscaler (DLSS or FSR) with its mode and sharpening, frame generation (by DLSS or FSR) and Reflex, kept for the next launch. ||| F9 显示性能面板（帧率、时间、内存）；F10 显示设置菜单：超分辨率（DLSS 或 FSR）及其模式和锐化、帧生成（DLSS 或 FSR）和 Reflex，并保留到下次启动。
First launch only: CNF compiles shaders — this can take tens of minutes (about 30–40 min reported on a 16 GB card); loads are slow, don't close it. If the screen stays grey/idle after compiling, press Enter in the game window once. ||| 仅首次启动时：CNF 会编译着色器——这可能需要几十分钟（16 GB 显卡上报告约 30–40 分钟）；加载缓慢，请勿关闭。若编译完成后屏幕保持灰色/空闲，请在游戏窗口中按一次回车键。
Frame rate ||| 帧率
Graphical fidelity ||| 画质
Memory use ||| 内存占用
GPU: N/A ||| GPU: 无
Game executable (*.exe) ||| 游戏可执行文件 (*.exe)
DLSS {0} draws the input size and upscales it to the output. ||| DLSS {0} 以输入尺寸渲染，并放大到输出尺寸。
DLSS {0} draws this size and upscales it to 1080p. ||| DLSS {0} 以此尺寸渲染，并放大到 1080p。
by {0} ||| 作者：{0}
darner-settings.txt does not exist yet. Start Darner once: the game creates it. ||| darner-settings.txt 尚不存在。请先启动一次 Darner，游戏会创建它。
Could not connect to git.gtahub.st. The site may be blocked on your network or temporarily unavailable. Check your internet connection (or try a different network), then try again. ||| 无法连接到 git.gtahub.st。该网站可能在你的网络中被屏蔽，或暂时无法访问。请检查网络连接（或尝试其他网络）后重试。
Check manually added CNF ||| 检查手动添加的 CNF
Pick a CNF-Larp folder you put in place yourself. Updates, the shared cache and the saves then use that folder. ||| 选择你自己放置的 CNF-Larp 文件夹。之后的更新、共享缓存和存档都将使用该文件夹。
Move CNF folder ||| 移动 CNF 文件夹
Larpcity (Community) ||| Larpcity (Community)
Downloads the newest worldsmith.dll. ||| 下载最新的 worldsmith.dll。
Original CNF Mods Folder ||| Original CNF 模组文件夹
Mods for Original CNF do not work yet. This has not been tested. ||| Original CNF 的模组暂时无法使用，尚未经过测试。
Larpcity (Community) Mods Folder ||| Larpcity (Community) 模组文件夹
The mods folder inside the Community CNF-Larp folder. The launcher creates it if it is missing. The folder cannot be changed here. ||| Community CNF-Larp 文件夹内的模组文件夹。缺失时启动器会自动创建。此处无法更改该文件夹。
Larp-AMD Mods Folder ||| Larp-AMD 模组文件夹
The mods folder inside the Larp-AMD folder. The launcher creates it if it is missing. The folder cannot be changed here. ||| Larp-AMD 文件夹内的模组文件夹。缺失时启动器会自动创建。此处无法更改该文件夹。
Installs worldsmith.dll into the runners you choose: Darner, VIctory Based Runners, Vodka, Community CNF-Larp and Larp-AMD. Original CNF is not included. ||| 将 worldsmith.dll 安装到您选择的运行器：Darner、VIctory Based Runners、Vodka、Community CNF-Larp 和 Larp-AMD。不包括 Original CNF。
Choose a World Smith Trainer VI version to download: ||| 选择要下载的 World Smith Trainer VI 版本：
Install an older World Smith Trainer VI ||| 安装旧版 World Smith Trainer VI
Could not read the World Smith Trainer VI releases: {0} ||| 无法读取 World Smith Trainer VI 发布版本：{0}
No World Smith Trainer VI release with a worldsmith.dll was found. ||| 未找到包含 worldsmith.dll 的 World Smith Trainer VI 发布版本。
•  Larpcity (Community) ||| •  Larpcity (Community)
•  Original CNF ||| •  Original CNF
•  Larp-AMD ||| •  Larp-AMD
Original CNF save folder ||| 原版 CNF 存档文件夹
Larpcity (Community) save folder ||| 社区 CNF-Larp 存档文件夹
Phone photos ||| 手机照片
Export PNG ||| 导出 PNG
No phone photos found. Choose the game's storage folder. ||| 未找到手机照片。请选择游戏的 storage 文件夹。
Cannot read this folder. Choose the game's storage folder. ||| 无法读取此文件夹。请选择游戏的 storage 文件夹。
Cannot read this photo. Try another file or refresh. ||| 无法读取此照片。请尝试其他文件或刷新。
Could not export. Choose a new PNG file name. ||| 无法导出。请为 PNG 文件选择新名称。
The game may ignore files in the second saves folder. Back up both folders before making changes. ||| 游戏可能会忽略第二个 saves 文件夹中的文件。更改前请先备份这两个文件夹。
Gimzzy save folder ||| Gimzzy 存档文件夹
Not found yet. Start Gimzzy once so its data\TITLE_ID\saves folder is created, then press Refresh. ||| 尚未找到。请先启动一次 Gimzzy 以创建 data\TITLE_ID\saves 文件夹，然后点击 Refresh。
Achievements ||| 成就
Only IDs and progress recorded on this PC are available. ||| 仅显示此电脑上记录的 ID 和进度。
Recorded {0} · Completed {1} ||| 已记录 {0} 项 · 已完成 {1} 项
No local progress yet. LarpCity v1.3.1 and earlier do not record achievements. ||| 暂无本地进度。LarpCity v1.3.1 及更早版本不记录成就。
Some records could not be read. Check the data folder and refresh. ||| 无法读取部分记录。请检查数据文件夹并刷新。
Choose data folder ||| 选择数据文件夹
Larp-AMD save folder ||| Larp-AMD 存档文件夹
Found automatically in the CNF-Larp-Community folder: data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| 自动位于 CNF-Larp-Community 文件夹中：data\<TITLE_ID>\saves。每台电脑的标题 ID 都不同，因此启动器会为您查找。此处无法更改该文件夹。
Found automatically in the CNF-Larp-AMD folder: data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| 自动位于 CNF-Larp-AMD 文件夹中：data\<TITLE_ID>\saves。每台电脑的标题 ID 都不同，因此启动器会为您查找。此处无法更改该文件夹。
Install downloads the zip release from git.gtahub.st/github/iceboerg00--larp-amd, then runs configure.cmd in the log below. Play runs series-s.cmd or series-x.cmd. ||| 安装会从 git.gtahub.st/github/iceboerg00--larp-amd 下载 zip 版本，然后在下方日志中运行 configure.cmd。Play 运行 series-s.cmd 或 series-x.cmd。
Original CNF ||| 原版 CNF
original CNF build ||| 原版 CNF 构建
Community CNF-Larp ||| 社区 CNF-Larp
Larp-AMD ||| Larp-AMD
Community Larp for AMD Gpu ||| 适用于 AMD 显卡的社区 Larp
Install downloads the nvidia-FULL or amd-FULL release from github.com/larpcity/larp, then runs configure.cmd in the log below. Play runs series-s.cmd or series-x.cmd. ||| 安装会从 github.com/larpcity/larp 下载 nvidia-FULL 或 amd-FULL 版本，然后在下方日志中运行 configure.cmd。Play 运行 series-s.cmd 或 series-x.cmd。
Broken for now. It will be fixed later. ||| 目前已损坏，之后会修复。
Please continue from the log below. ||| 请继续查看下方日志。
Install downloads larp.zip, extracts it and then runs configure.cmd in the log below. Play runs series-s.cmd or series-x.cmd. ||| Install 会下载 larp.zip 并解压，然后在下方日志中运行 configure.cmd。Play 会运行 series-s.cmd 或 series-x.cmd。
Set the Game Folder in Settings first. configure.cmd asks for it as its first question. ||| 请先在设置中设置 Game Folder。configure.cmd 会把它作为第一个问题询问。
Download it manually and set it up by choosing the CNF folder with the gear icon at the top right. ||| 请手动下载，然后点击右上角的齿轮图标选择 CNF 文件夹进行设置。
(please extract the file from the zip) ||| （请先从 zip 中解压文件）
Set default folder ||| 设置默认文件夹
Use the standard CNF-Larp folder in your AppData again. Files are not moved. ||| 重新使用 AppData 中的标准 CNF-Larp 文件夹。文件不会被移动。
Move the whole CNF-Larp folder to another place. Updates, the shared cache and the saves then use the new place. ||| 将整个 CNF-Larp 文件夹移动到其他位置。之后的更新、共享缓存和存档都将使用新位置。
Choose the CNF-Larp folder ||| 选择 CNF-Larp 文件夹
Choose where to move CNF-Larp ||| 选择 CNF-Larp 的移动位置
This folder does not look like CNF-Larp. Pick the folder that contains bin\larp.exe, series-s.cmd or series-x.cmd. ||| 此文件夹看起来不像 CNF-Larp。请选择包含 bin\larp.exe、series-s.cmd 或 series-x.cmd 的文件夹。
The CNF-Larp folder will be moved to a new place. Moving it can break system settings that point to the old folder, for example shortcuts or links. Continue carefully? ||| CNF-Larp 文件夹将被移动到新位置。移动可能会破坏指向旧文件夹的系统设置，例如快捷方式或链接。请谨慎继续吗？
CNF is not installed here, so there is nothing to move. ||| 此处未安装 CNF，因此没有可移动的内容。
A folder named CNF-Larp already exists in {0}. Pick another place. ||| {0} 中已存在名为 CNF-Larp 的文件夹。请选择其他位置。
Could not move CNF-Larp: {0} ||| 无法移动 CNF-Larp：{0}
CNF-Larp was moved to: {0} ||| CNF-Larp 已移动到：{0}
Pick a place outside the CNF-Larp folder. ||| 请选择 CNF-Larp 文件夹之外的位置。
Preparing the move... ||| 正在准备移动...
Moving CNF-Larp: {0}% ({1} of {2}) ||| 正在移动 CNF-Larp：{0}%（{1} / {2}）
Found automatically in the CNF-Larp folder: data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| 自动查找于 CNF-Larp 文件夹中：data\<TITLE_ID>\saves。每台电脑的标题 ID 不同，因此启动器会自动为你查找。此处无法更改该文件夹。
The mods folder inside the CNF-Larp folder. The launcher creates it if it is missing. The folder cannot be changed here. ||| CNF-Larp 文件夹内的模组文件夹。如果缺失，启动器会创建它。此处无法更改该文件夹。
  by ReTerryDavis |||   作者：ReTerryDavis
  by TrustNo1-Coder |||   作者：TrustNo1-Coder
  by readmet3xt-lab |||   作者：readmet3xt-lab
  by recklessfish |||   作者：recklessfish
%LocalAppData%\darner\cache ||| %LocalAppData%\darner\cache
Add local folder ||| 添加本地文件夹
CNF-Larp was copied to  ||| CNF-Larp 已复制到 
Change Console ||| 更改控制台
Choose the Game Folder and the Game Executable in Settings first. ||| 请先在设置中选择游戏文件夹和游戏可执行文件。
Cool Start failed:  ||| Cool Start 失败： 
Cool Start will delete all installed runners (Victory / XCL), pipeline/shader cache, and reset Americas Launcher local files.\n\nAre you sure you want to start fresh? ||| Cool Start 将删除所有已安装的运行器（Victory / XCL）、管线/着色器缓存，并重置 Americas Launcher 本地文件。\n\n确定要重新开始吗？
Could not check the release page:  ||| 无法检查发布页面： 
Could not delete darner.exe:  ||| 无法删除 darner.exe： 
Could not delete everything about ReVIctory:  ||| 无法彻底删除 ReVIctory： 
Could not delete everything about darner:  ||| 无法彻底删除 darner： 
Could not delete everything:  ||| 无法全部删除： 
Could not delete victory.exe:  ||| 无法删除 victory.exe： 
Could not install World Smith Trainer VI:  ||| 无法安装 World Smith Trainer VI： 
Could not load the other releases from the release page:  ||| 无法从发布页面加载其他版本： 
Could not make the saves.old backup:  ||| 无法创建 saves.old 备份： 
Could not move CNF-Larp:  ||| 无法移动 CNF-Larp： 
Could not move everything:  ||| 无法全部移动： 
Could not move the file:  ||| 无法移动文件： 
Could not open browser:  ||| 无法打开浏览器： 
Could not open the file:  ||| 无法打开文件： 
Could not open the folder:  ||| 无法打开文件夹： 
Could not read the World Smith Trainer VI release page:  ||| 无法读取 World Smith Trainer VI 发布页面： 
Could not read the World Smith Trainer VI releases:  ||| 无法读取 World Smith Trainer VI 版本： 
Could not rename the folder to CNF-Larp:  ||| 无法将文件夹重命名为 CNF-Larp： 
Could not start darner.exe:  ||| 无法启动 darner.exe： 
Data is fetched live from  ||| 数据实时获取自 
Delete everything in the mods folder of  ||| 删除以下 mods 文件夹中的所有内容： 
Delete worldsmith.dll from:  ||| 删除 worldsmith.dll，位置： 
Export a save from this PC into a local zip, or import one back. ||| 将本机存档导出为本地 zip，或将其导入回来。
Export/Import ▾ ||| 导出/导入 ▾
Failed to delete Darner cache:  ||| 无法删除 Darner 缓存： 
Failed to delete pipeline cache:  ||| 无法删除管线缓存： 
Found automatically in the CNF-Larp folder: data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| 在 CNF-Larp 文件夹中自动查找：data\&lt;TITLE_ID&gt;\saves。每台电脑的标题 ID 不同，启动器会为您查找。此处无法更改该文件夹。
Found automatically in the CNF-Larp-AMD folder: data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| 在 CNF-Larp-AMD 文件夹中自动查找：data\&lt;TITLE_ID&gt;\saves。每台电脑的标题 ID 不同，启动器会为您查找。此处无法更改该文件夹。
Found automatically in the CNF-Larp-Community folder: data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| 在 CNF-Larp-Community 文件夹中自动查找：data\&lt;TITLE_ID&gt;\saves。每台电脑的标题 ID 不同，启动器会为您查找。此处无法更改该文件夹。
Found automatically: %LOCALAPPDATA%\darner\data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| 自动查找：%LOCALAPPDATA%\darner\data\&lt;TITLE_ID&gt;\saves。每台电脑的标题 ID 不同，启动器会为您查找。此处无法更改该文件夹。
Found automatically: %LOCALAPPDATA%\victory\data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| 自动查找：%LOCALAPPDATA%\victory\data\&lt;TITLE_ID&gt;\saves。每台电脑的标题 ID 不同，启动器会为您查找。此处无法更改该文件夹。
Install failed:  ||| 安装失败： 
Launch Options ||| 启动选项
Move folder ||| 移动文件夹
Shared saves ||| 共享存档
Share progress across runners and keep each runner’s original saves. ||| 在运行器之间共享进度，并保留每个运行器的原始存档。
Sharing with {0} ||| 与以下运行器共享：{0}
Shared progress is kept. Turn on to resume or change runners. ||| 共享进度已保留。开启后可继续游戏或更改运行器。
Shared save folder ||| 共享存档文件夹
View saves ||| 查看存档
Choose runners ||| 选择运行器
Choose at least two runners for the same game. All saves from the starting runner will be copied. ||| 请为同一游戏选择至少两个运行器。系统会复制起始运行器的所有存档。
Use compatible save versions. The launcher does not merge or convert saves. ||| 请使用相互兼容的存档版本。启动器不会合并或转换存档。
Start here ||| 从这里开始
Turn on ||| 开启
Resume shared saves ||| 继续使用共享存档
Choose at least two runners. Progress made while sharing was off stays separate. ||| 请选择至少两个运行器。关闭共享期间的游戏进度会单独保留。
Resume ||| 继续
No readable saves ||| 没有可读取的存档
Different game title. ||| 游戏不同。
Start two runners for the same game and save in at least one of them. ||| 请使用两个运行器分别启动同一游戏，并至少在其中一个运行器中保存游戏。
Last saved by {0} ||| 上次保存所用的运行器：{0}
Unknown runner ||| 未知运行器
Restore each runner’s original saves? Shared progress will stay in this folder. ||| 要恢复每个运行器的原始存档吗？共享进度将保留在此文件夹中。
Could not read shared saves. Check the folder and refresh. ||| 无法读取共享存档。请检查文件夹并刷新。
Finish the interrupted move or restore before playing. ||| 请先完成中断的移动或恢复操作再开始游戏。
Turn off sharing to finish restoring the original saves. ||| 请关闭共享以完成原始存档的恢复。
Windows could not switch save folders for {0}. Close File Explorer tabs and apps using the save folders or their subfolders, then try again. ||| Windows 无法切换 {0} 的存档文件夹。请关闭正在使用存档文件夹或其子文件夹的文件资源管理器选项卡和应用，然后重试。
Close the game and wait for save or folder operations to finish first. ||| 请先关闭游戏并等待存档或文件夹操作完成。
The selected runner folder or its shared link changed. ||| 所选运行器的文件夹或其共享存档链接已更改。
A saved original already exists. ||| 原始存档的副本已存在。
Shared save backups ||| 共享存档备份
Move back to the default folder ||| 移回默认文件夹
Move shared saves to this folder? ||| 要将共享存档移至此文件夹吗？
Private saves and backup history will stay where they are. ||| 个人存档和备份历史记录将保留在原位置。
Restore the shared backup from {0}? ||| 要恢复 {0} 的共享备份吗？
This replaces shared progress for every participating runner. The launcher will verify a backup first. Private saves stay unchanged. ||| 这将替换所有参与共享的运行器的共享进度。启动器会先验证一份备份。个人存档保持不变。
Shared saves and the best independent save each get {0} backup slots. ||| 共享存档和最佳独立存档各有 {0} 个备份槽位。
New ||| 新建
Not found yet. Start CNF once so its data\\TITLE_ID\\saves folder is created, then press Refresh. ||| 尚未找到。请先启动一次 CNF，以创建 data\\TITLE_ID\\saves 文件夹，然后点击刷新。
Open this runner's GitHub page in your browser. ||| 在浏览器中打开此运行器的 GitHub 页面。
Please select the required information from the log. ||| 请从日志中选择所需信息。
Re-Save brings back the saves from before Install for:  ||| Re-Save 将恢复以下内容在安装前的存档： 
Re-Save failed:  ||| Re-Save 失败： 
Setup completed. ||| 安装完成。
Some files could not be deleted:\n ||| 部分文件无法删除：\n
Start  ||| 开始 
Streamline folder (bin\\x64) ||| Streamline 文件夹（bin\\x64）
The console version you select here will be saved, and subsequent launches will start the selected console directly. You can change this option later from the settings in the top right of Quick Play. ||| 您在此选择的主机版本会被保存，之后启动时将直接启动所选主机。您可以稍后在 Quick Play 右上角的设置中更改此选项。
The folder must be named \ ||| 文件夹必须命名为 \
This deletes darner.exe and the whole folder  ||| 这将删除 darner.exe 以及整个文件夹： 
This deletes victory.exe and the whole folder  ||| 这将删除 victory.exe 以及整个文件夹： 
This folder does not look like CNF-Larp. Pick the folder that contains bin\\larp.exe, series-s.cmd or series-x.cmd. ||| 此文件夹看起来不是 CNF-Larp。请选择包含 bin\\larp.exe、series-s.cmd 或 series-x.cmd 的文件夹。
Top 10 of The race, from  ||| 赛事前十名，来自 
Wait until the CNF runner has finished, then delete it. ||| 请等待 CNF 运行器结束后再删除它。
Your current save was kept in a backup folder called saves.old, next to the saves folder, for:  ||| 您当前的存档已保留在与 saves 文件夹相邻的 saves.old 备份文件夹中，用于： 
Your own extra arguments and environment variables for each runner. ||| 每个运行器的额外参数和环境变量。
darner.exe must be downloaded into the folder where your game files and the game's exe are  ||| darner.exe 必须下载到存放游戏文件和游戏 exe 的文件夹中 
Adding OptiScaler will be available from the mod list. ||| 添加 OptiScaler 的功能将在 mod 列表中提供。
Easier setup: a getting-started guide will be added so new users can get going faster. ||| 更简单的设置：将添加入门指南，帮助新用户更快上手。
•  Larp-AMD in CNF ||| •  CNF 中的 Larp-AMD
•  Larpcity in CNF ||| •  CNF 中的 Larpcity
•  Original CNF in CNF ||| •  CNF 中的原版 CNF
Quick Play will be more useful and better looking. ||| Quick Play 将更实用，外观也更好看。
The Mods section will be improved and its mod list expanded. ||| Mods 板块将得到改进，mod 列表也将扩展。
Vodka, Larp-dilih and Gimzzy runners will be added. ||| 将添加 Vodka、Larp-dilih 和 Gimzzy 运行器。
Want a new language in the launcher? Send your language request through the questions and requests link in the bottom left. ||| 想在启动器中使用新语言？请通过左下角的问题与请求链接提交您的语言请求。
Add Custom Runner ||| 添加自定义运行器
Add to favourites ||| 添加到收藏
Remove from favourites ||| 从收藏中移除
Remove this custom runner? ||| 要移除此自定义运行器吗？
Open page ||| 打开页面
Installed ||| 已安装
Has its own page: Launch > {0} ||| 有自己的页面：启动 > {0}
Settings on its own page ||| 设置在其专属页面
Open its page: settings, updates and the log. ||| 打开它的页面：设置、更新和日志。
Game Settings ||| 游戏设置
The console version you select here will be saved, and subsequent launches will start the selected console directly. You can change this option later from the settings in the top right of the Quick Play card. ||| 您在此选择的主机版本会被保存，之后启动时将直接启动所选主机。您可以稍后在 Quick Play 右上角的设置中更改此选项。
# Launcher 3.0 (Vodka, Gimzzy, Larp Based, interface size)
Open Vodka's GitHub page in your browser. ||| 在浏览器中打开 Vodka 的 GitHub 页面。
Select Version ||| 选择版本
Pick any GitHub release, pre-releases included. Its commit is downloaded and built. ||| 选择任意 GitHub 版本，包括预发布版。会下载并构建其提交。
Checks whether a newer release or commit is available. ||| 检查是否有更新的版本或提交。
New source is downloaded. Build it to get vodka.exe. ||| 已下载新的源码。构建它以获得 vodka.exe。
First launch only: Vodka compiles shaders — this can take tens of minutes (about 30–40 min reported on a 16 GB card); loads are slow, don't close it. If the screen stays grey/idle after compiling, press Enter in the game window once. ||| 仅限首次启动：Vodka 会编译着色器——可能需要几十分钟（16 GB 显卡上约 30–40 分钟）；加载较慢，请勿关闭。若编译后画面一直灰屏或无响应，请在游戏窗口中按一次 Enter。
Larpcity in Larp Based ||| Larp Based 中的 Larpcity
Original CNF in Larp Based ||| Larp Based 中的原版 CNF
Larp-AMD in Larp Based ||| Larp Based 中的 Larp-AMD
Built from source (Stable or Select Version) ||| 从源码构建（稳定版或所选版本）
Gimzzy - Based Larp-CNF Runner ||| Gimzzy - 基于 Larp 的 Larp-CNF 运行器
Vodka Mods Folder ||| Vodka 模组文件夹
The mods folder inside the Vodka folder (%LOCALAPPDATA%\larp\mods by default). Vodka loads every .dll and .asi in it at the next start. It also loads the mods in the mods folder beside vodka.exe, which is not shown here. The folder cannot be changed here. ||| Vodka 文件夹内的模组文件夹（默认 %LOCALAPPDATA%\larp\mods）。Vodka 会在下次启动时加载其中所有 .dll 和 .asi。它还会加载 vodka.exe 旁边 mods 文件夹中的模组，该文件夹不在此处显示。此处无法更改该文件夹。
Gimzzy Mods Folder ||| Gimzzy 模组文件夹
The mods folder inside the Gimzzy folder. The launcher does not create it. The folder cannot be changed here. ||| Gimzzy 文件夹内的模组文件夹。启动器不会创建它。此处无法更改该文件夹。
Gimzzy does not load mods yet. Files in this folder have no effect. ||| Gimzzy 尚不加载模组。此文件夹中的文件不会生效。
Pipeline / shared cache for Vodka ||| Vodka 的管线 / 共享缓存
Interface size ||| 界面大小
# Play time
Play time ||| 游戏时长
No play time yet. It is counted from Play until the game closes. ||| 还没有游戏时长。从点击开始游戏到游戏关闭期间计时。
{n0} h {n1} min ||| {n0} 小时 {n1} 分钟
{n0} h ||| {n0} 小时
{n0} min ||| {n0} 分钟
less than a minute ||| 不到一分钟
Played: {0} ||| 已玩：{0}
In all: {0} ||| 总计：{0}
Running now ||| 正在运行
Last played {0} ||| 上次游玩 {0}
Played {0} this time, {1} in all. ||| 本次游玩 {0}，总计 {1}。
# Start from a shortcut (--play)
Quick Play is not set up yet. Set it up on Home first. ||| 尚未设置快速游戏。请先在主页设置。
{0} is not installed. Install it on the Larp Based page first. ||| {0} 尚未安装。请先在 Larp Based 页面安装。
{0} is not installed. Install it in the launcher first. ||| {0} 尚未安装。请先在启动器中安装。
There is no runner called '{0}'. Use cnf-original, cnf-community, cnf-amd, cnf-gimzzy, quickplay or a runner's id (vodka, sandbar, ...). ||| 没有名为 '{0}' 的运行器。请使用 cnf-original, cnf-community, cnf-amd, cnf-gimzzy, quickplay 或运行器 id（vodka、sandbar、...）。
# Discord button
Discord ||| Discord
Join our Discord for support ||| 加入我们的 Discord 获取支持
# Portwatch Mods
Browse Portwatch mods ||| 浏览 Portwatch 模组
Portwatch Mods ||| Portwatch 模组
Search mods or creators ||| 搜索模组或作者
All categories ||| 所有分类
Most liked ||| 最受欢迎
Newest ||| 最新发布
Mod menus ||| 模组菜单
Script hooks ||| 脚本钩子
Graphics ||| 画面
Fun ||| 趣味
Multiplayer ||| 多人游戏
Launchers ||| 启动器
Other ||| 其他
Choose a runner ||| 选择运行器
No eligible runners ||| 没有可用的运行器
Only reported working ||| 仅显示用户反馈可用的模组
Creator’s page ↗ ||| 作者主页 ↗
Compatibility ||| 兼容性
Positive reports / total reports ||| 可用报告数 / 报告总数
No compatibility reports yet. ||| 暂无兼容性报告。
Reported working ||| 用户反馈可用
No reports for this runner. Check compatibility with the creator. ||| 暂无此运行器的报告，请向作者确认兼容性。
Compatibility is uncertain. Check the creator’s instructions. ||| 兼容性尚不明确，请查看作者的说明。
Choose a runner in the built-in installer. ||| 请在内置安装程序中选择运行器。
Follow the creator’s setup instructions for this project. ||| 请按作者的说明设置此项目。
Install a supported runner, then refresh. ||| 请先安装支持的运行器，然后刷新。
Choose a runner to review the install. ||| 选择运行器以预览安装内容。
Open installer ||| 打开安装程序
Review install ||| 预览安装
View project ||| 查看项目
Review installation ||| 确认安装内容
Only install mods from creators you trust. Mods can run code when you start the runner. ||| 请仅安装来自可信作者的模组。模组可在运行器启动时执行代码。
Files to add ||| 将添加的文件
Existing files will not be replaced. ||| 不会替换现有文件。
VIctory runners share their mods folder. ||| VIctory 系列运行器共用一个模组文件夹。
No matching mods. Try a different search or filter. ||| 没有匹配的模组，请更换关键词或筛选条件。
See the creator’s page for details. ||| 详情请查看作者主页。
Loading Portwatch mods… ||| 正在加载 Portwatch 模组…
Live reports are unavailable. Showing Portwatch’s published catalog. ||| 无法获取实时报告，当前显示 Portwatch 已发布的目录。
Could not load the Portwatch catalog. ||| 无法加载 Portwatch 目录。
Checking the latest release… ||| 正在检查最新版本…
Choose the release file for your runner. ||| 请选择适用于该运行器的发布文件。
Downloading and checking files… ||| 正在下载并校验文件…
Installing… ||| 正在安装…
Cancelled. ||| 已取消。
The request timed out. Try again. ||| 请求超时，请重试。
No published release was found. Open the creator’s page. ||| 未找到已发布的版本，请打开作者主页。
No supported release file with a SHA-256 was found. Open the creator’s page. ||| 未找到带 SHA-256 校验值的受支持文件，请打开作者主页。
This package needs a custom setup. Open the creator’s page for installation instructions. ||| 此包需要特殊设置，请查看作者主页上的安装说明。
The runner changed or is busy. Check the selection and try again. ||| 运行器已更改或正忙，请确认所选运行器后重试。
This file already exists. No existing files will be replaced. ||| 文件已存在。不会替换任何现有文件。
Install VISE with the required plugins in this runner first. ||| 请先为此运行器安装 VISE 和所需插件。
This package needs ViceHook in the runner’s mods folder. ||| 此包需要在运行器的模组文件夹中安装 ViceHook。
This ASI needs a single identifiable loader. Check the creator’s instructions for VISE or ViceHook. ||| 此 ASI 需要且只能识别出一个加载器。请查看作者关于 VISE 或 ViceHook 的说明。
The download does not match GitHub’s SHA-256. No files were installed. ||| 下载文件的 SHA-256 与 GitHub 提供的值不符，未安装任何文件。
GitHub is limiting requests. Try again later or open the creator’s page. ||| GitHub 正在限制请求，请稍后重试或打开作者主页。
This runner has no dedicated mods folder. Check its settings or use the creator’s instructions. ||| 此运行器没有专用模组文件夹，请检查设置或查看作者的说明。
Wait for the current operation or game to finish. ||| 请等待当前操作或游戏结束。
Adds one shortcut to Steam that opens the launcher. Steam must be closed while it is added. ||| 向 Steam 添加一个用于打开启动器的快捷方式。添加时必须关闭 Steam。
Adds your own station to the radio wheel: local music, YouTube, Plex or Spotify. Install runs the author's installer for each chosen runner (VISE is installed too if it is missing). Delete keeps your music and settings. VISE is removed too when no other mod uses it. ||| 将你自己的电台添加到广播轮盘：本地音乐、YouTube、Plex 或 Spotify。安装会为每个所选运行器运行作者的安装程序（如果缺少 VISE，也会一并安装）。删除会保留你的音乐和设置。如果没有其他模组使用 VISE，也会一并删除。
Allow Co-Op ||| 允许合作模式
Before you start the game, press Runtime and download the required files. ||| 开始游戏前，请点击运行时并下载所需文件。
Direct3D Agility SDK is missing. Download it in Runtime to enable Play. ||| 缺少 Direct3D Agility SDK。请在运行时中下载以启用运行。
Download a ready-made build from the repository's GitHub releases. Nothing is built. ||| 从仓库的 GitHub 发布页下载现成的构建版本。不会进行任何编译。
Download the runtime files (DLSS, Streamline, FSR, ...) next to vodka.exe. ||| 将运行时文件（DLSS、Streamline、FSR 等）下载到 vodka.exe 旁边。
Download the runtime files MiniXS uses, into its folder. ||| 将 MiniXS 使用的运行时文件下载到其文件夹中。
Downloads the newest release and runs its installer. ||| 下载最新版本并运行其安装程序。
Downloads the newest stable MiniXS.exe. ||| 下载最新的稳定版 MiniXS.exe。
Drop a runner folder to use it ||| 拖入运行器文件夹即可使用
For Darner, enable mods when asked during install. You can also change Load mods under Game Settings → Other settings → Tools. Restart the game, then press F8. ||| 对于 Darner，安装时被询问时请启用模组。你也可以在 游戏设置 → 其他设置 → 工具 下更改“加载模组”。重启游戏，然后按 F8。
Found automatically: %LOCALAPPDATA%\larp\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| 自动找到：%LOCALAPPDATA%\larp\data\<TITLE_ID>\saves。每台电脑的标题 ID 都不同，因此启动器会为你查找。此处无法更改该文件夹。
Game settings: to change the game's settings, press F10 in the game. ||| 游戏设置：如需更改游戏设置，请在游戏中按 F10。
Gameplay mod for VIctory, darner and the larp runners. Install asks which runner it is for. ||| 适用于 VIctory、darner 和 larp 运行器的玩法模组。安装时会询问它适用于哪个运行器。
Install Stable ||| 安装稳定版
Install latest release ||| 安装最新版本
Keyboard and mouse controls for Vodka, through the release's own installer. Install downloads the newest release and checks it. ||| 适用于 Vodka 的键盘和鼠标控制，通过该版本自带的安装程序。安装会下载最新版本并进行校验。
More runners will be added in the future. ||| 未来将添加更多运行器。
Music folder ||| 音乐文件夹
New Mods ||| 新模组
Nothing is copied, moved or downloaded. ||| 不会复制、移动或下载任何内容。
Open the LarpCity error guide ||| 打开 LarpCity 错误指南
Pick any release, pre-releases included. ||| 选择任意版本，包括预发布版本。
Remove truekeys from Vodka ||| 从 Vodka 中移除 truekeys
Steam shows this name for the Americas Launcher shortcut. Click Add your runner to steam again after changing it. ||| Steam 会将此名称显示为 Americas Launcher 快捷方式的名称。更改后请再次点击“将你的运行器添加到 Steam”。
The commit of the latest GitHub release (recommended). ||| GitHub 最新发布版本的提交（推荐）。
The newest release with a Windows zip or exe. ||| 包含 Windows zip 或 exe 的最新版本。
Unlock notifications, a progress list and the 100% checklist. Installs Achievements.dll into the runners you choose: Vodka, Community CNF-Larp, Larp-AMD and MiniXS. Press F11 in the game to see the list. ||| 解锁通知、进度列表和 100% 检查清单。将 Achievements.dll 安装到你选择的运行器中：Vodka、社区版 CNF-Larp、Larp-AMD 和 MiniXS。在游戏中按 F11 查看列表。
custom3 ||| custom3
dlaa ||| dlaa
dlss ||| dlss
fsr ||| fsr
fsr4 ||| fsr4
gimzzy ||| gimzzy
https://buymeacoffee.com/americaslauncher ||| https://buymeacoffee.com/americaslauncher
https://git.gtahub.st/recklessfish/CNF-Larp/ ||| https://git.gtahub.st/recklessfish/CNF-Larp/
minixs ||| minixs
new:game ||| new:game
new:gimzzy ||| new:gimzzy
new:larp ||| new:larp
new:launch ||| new:launch
new:mods ||| new:mods
new:runtime ||| new:runtime
new:savebackup ||| new:savebackup
new:vodka ||| new:vodka
original ||| 原版
portwatch-vi.xyz ||| portwatch-vi.xyz
runnerNew ||| runnerNew
series-s ||| series-s
series-x ||| series-x
ultraperformance ||| ultraperformance
vodka ||| vodka
zh-Hans ||| zh-Hans
zh-Hant ||| zh-Hant
Changes are saved at once. The game reads most of them while it runs. ||| 更改会立即保存。游戏运行时会读取其中大部分内容。
Choose a SumoNoir Achievements version to download: ||| 选择要下载的 SumoNoir Achievements 版本：
Choose a Custom Radio with Vise Mod version to download: ||| 选择要下载的 Custom Radio with Vise Mod 版本：
Choose the folder that has {0} ||| 选择包含 {0} 的文件夹
Choose the parent folder of Vodka's data, cache or mods folder. ||| 选择 Vodka 数据、缓存或模组文件夹的上级文件夹。
Close Steam first, then try again. Steam rewrites its shortcut file while it runs, so the change would be lost. ||| 请先关闭 Steam，然后重试。Steam 运行时会重写其快捷方式文件，因此更改会丢失。
Close the game first, then install or remove truekeys. ||| 请先关闭游戏，然后安装或移除 truekeys。
Close the game first. A save cannot be restored while a game is running. ||| 请先关闭游戏。游戏运行时无法还原存档。
Continue? ||| 继续?
Contributions ||| 贡献
Cool Start ||| 冷启动
Cool Start finished. Your save exports, data, mods and custom folders were kept. ||| 冷启动已完成。你的存档导出、数据、模组和自定义文件夹已保留。
Could not download Kerosene:  ||| 无法下载 Kerosene: 
Could not download Menyoo DX12:  ||| 无法下载 Menyoo DX12: 
Could not download Custom Radio with Vise Mod:  ||| 无法下载 Custom Radio with Vise Mod: 
Could not get the Custom Radio with Vise Mod installer to remove it:  ||| 无法获取 Custom Radio with Vise Mod 安装程序以进行移除: 
Could not install SumoNoir Achievements:  ||| 无法安装 SumoNoir Achievements: 
Could not move the MiniXS folder:  ||| 无法移动 MiniXS 文件夹: 
Could not move the Vodka folder:  ||| 无法移动 Vodka 文件夹: 
Could not open the music folder:  ||| 无法打开音乐文件夹: 
Could not open truekeys.ini:  ||| 无法打开 truekeys.ini: 
Could not read the SumoNoir Achievements release page:  ||| 无法读取 SumoNoir Achievements 发布页面: 
Could not read the SumoNoir Achievements releases:  ||| 无法读取 SumoNoir Achievements 版本: 
Could not read the Custom Radio with Vise Mod release page:  ||| 无法读取 Custom Radio with Vise Mod 发布页面: 
Could not read the Custom Radio with Vise Mod releases:  ||| 无法读取 Custom Radio with Vise Mod 版本: 
Could not start the Kerosene script:  ||| 无法启动 Kerosene 脚本: 
Could not start the Menyoo installer:  ||| 无法启动 Menyoo 安装程序: 
Could not start the Custom Radio with Vise Mod installer:  ||| 无法启动 Custom Radio with Vise Mod 安装程序: 
Delete Achievements.dll from:  ||| 从以下位置删除 Achievements.dll: 
Download the runtime files that Vodka uses. "Download all" puts every file next to vodka.exe. ||| 下载 Vodka 使用的运行时文件。“全部下载”会将每个文件放到 vodka.exe 旁边。
Enable mods for Darner? Darner will load every DLL in its mods folder the next time it starts. ||| 要为 Darner 启用模组吗? Darner 下次启动时将加载其模组文件夹中的每个 DLL。
Install Achievements.dll into: ||| 将 Achievements.dll 安装到:
Install an older SumoNoir Achievements ||| 安装较旧的 SumoNoir Achievements
Install an older Custom Radio with Vise Mod ||| 安装较旧的 Custom Radio with Vise Mod
Install into the plugins folder of: ||| 安装到以下位置的 plugins 文件夹:
Installs on this PC ||| 安装在此电脑上
Kerosene is not installed for any runner. ||| Kerosene 未为任何运行器安装。
Larp build (not recognised) ||| Larp 构建（无法识别）
LarpCity ·  ||| LarpCity · 
Move Vodka folder ||| 移动 Vodka 文件夹
No SumoNoir Achievements release with an Achievements.dll was found. ||| 未找到包含 Achievements.dll 的 SumoNoir Achievements 版本。
No Custom Radio with Vise Mod release with  ||| 未找到包含以下内容的 Custom Radio with Vise Mod 版本: 
No default builds or caches to remove. Custom folders are kept. ||| 没有可删除的默认构建或缓存。自定义文件夹会保留。
No larp or Vodka runner with its game exe was found. Set the runner's folder first (under its Play button). ||| 未找到带游戏 exe 的 larp 或 Vodka 运行器。请先设置运行器的文件夹（在其“运行”按钮下）。
No releases with a Windows zip or exe were found. ||| 未找到包含 Windows zip 或 exe 的版本。
No runner has a saves folder yet. Start a runner once so its saves folder (data\TITLE_ID\saves) is created. ||| 还没有运行器有存档文件夹。请先启动一次运行器，以创建其存档文件夹（data\TITLE_ID\saves）。
No runner was found in that folder. Drop the folder that holds the runner's .exe. ||| 该文件夹中未找到运行器。请拖入包含运行器 .exe 的文件夹。
No runner with its game exe was found. Install the runner first, then try again. ||| 未找到带游戏 exe 的运行器。请先安装运行器，然后重试。
No runner with its game exe was found. Set the runner's folder first (under its Play button). ||| 未找到带游戏 exe 的运行器。请先设置运行器的文件夹（在其“运行”按钮下）。
No saves were found in that folder. Choose a saves folder, the data folder that holds TITLE_ID\saves, or the runner folder that holds data. ||| 该文件夹中未找到存档。请选择存档文件夹、包含 TITLE_ID\saves 的 data 文件夹，或包含 data 的运行器文件夹。
Nothing found. Drag the runner's folder onto the launcher instead. ||| 未找到任何内容。请改为将运行器的文件夹拖到启动器上。
Pick a place outside the Vodka folder. ||| 请选择 Vodka 文件夹以外的位置。
Portable mode needs a writable folder. Move the launcher to a folder you can write to. ||| 便携模式需要可写入的文件夹。请将启动器移动到可写入的文件夹中。
Remove truekeys from the game folder? Its truekeys.ini (your key bindings) is deleted too. Copy that file first if you want to keep it. ||| 要从游戏文件夹中移除 truekeys 吗? 其 truekeys.ini（你的按键绑定）也会被删除。如果想保留，请先复制该文件。
Restore this save into  ||| 将此存档还原到 
Search finished. ||| 搜索完成。
Set the game first (its folder and game.exe). truekeys goes into the game's folder. ||| 请先设置游戏（其文件夹和 game.exe）。truekeys 会放入游戏文件夹。
Several runners use this folder. Check the folder shown under each runner's Play button before deleting it. ||| 多个运行器使用此文件夹。删除前，请查看每个运行器“运行”按钮下显示的文件夹。
Something went wrong. The launcher stays open; restart it if it does not behave as expected. The details are also in crash.log. ||| 出现错误。启动器保持打开；如果运行异常，请重启。详细信息也保存在 crash.log 中。
That folder is gone. ||| 该文件夹已不存在。
The Vodka folder was moved to:  ||| Vodka 文件夹已移动到: 
The current save there is backed up first, then replaced. The replaced folder is also kept as saves.replaced until the next restore or install. ||| 当前存档会先备份，然后被替换。被替换的文件夹会保留为 saves.replaced，直到下一次还原或安装。
The game has not created its settings file yet. Start the game once (Launch Game), then open Game Settings again. ||| 游戏尚未创建设置文件。请先启动一次游戏（启动游戏），然后重新打开游戏设置。
The game is in more than one folder. Choose the one to play; you can change it in Settings. ||| 游戏位于多个文件夹中。请选择要游玩的那个；你可以在设置中更改。
The game was not found. Choose the Game Folder and Game Executable yourself. ||| 未找到游戏。请自行选择游戏文件夹和游戏可执行文件。
The launcher does not know this build. Choose the page that should run it. Install or Update on that page would replace its files, and the launcher asks before it does. ||| 启动器无法识别此构建。请选择应运行它的页面。该页面上的安装或更新会替换其文件，启动器会先询问。
The minixs folder in that location is not empty. Pick another folder. ||| 该位置中的 minixs 文件夹不为空。请选择其他文件夹。
The save folder is gone. Start Vodka once, then press Refresh. ||| 存档文件夹已不存在。请先启动一次 Vodka，然后点击刷新。
The save folder is gone. Start a Victory based runner once, then press Refresh. ||| 存档文件夹已不存在。请先启动一次基于 Victory 的运行器，然后点击刷新。
The save folder is gone. Start the runner once, then press Refresh. ||| 存档文件夹已不存在。请先启动一次运行器，然后点击刷新。
The setup was not completed: configure did not finish. Check the log, then choose this CNF version in Quick Play again to run configure again. ||| 设置未完成：配置未结束。请检查日志，然后在快速启动中再次选择此 CNF 版本以重新运行配置。
This backup is locked. ||| 此备份已被锁定。
This replaces the runner files in a folder you chose yourself: ||| 这将替换你自行选择的文件夹中的运行器文件:
This runs the program below with nvprofile. It changes the NVIDIA driver profile for vodka.exe and any other applications sharing it. The setting stays after uninstalling Vodka. ||| 这将使用 nvprofile 运行下面的程序。它会更改 vodka.exe 以及与其共享该设置的其他应用程序的 NVIDIA 驱动配置文件。卸载 Vodka 后，该设置仍会保留。
This truekeys release has no SHA-256 list, so its download cannot be checked. Install it anyway? ||| 此 truekeys 版本没有 SHA-256 列表，无法校验其下载内容。仍要安装吗?
This victory.exe does not say which runner it is. Choose the runner that should use it. ||| 此 victory.exe 未说明其所属运行器。请选择应使用它的运行器。
To add a CNF folder you downloaded yourself, click Choose folder under the Play button, or drop the folder onto the launcher. ||| 要添加你自行下载的 CNF 文件夹，请点击“运行”按钮下的“选择文件夹”，或将文件夹拖到启动器上。
Use this folder for {0}? ||| 将此文件夹用于 {0}?
VISE was not removed, because its installer could not be downloaded:  ||| 由于无法下载其安装程序，未移除 VISE: 
VIctory build (not recognised) ||| VIctory 构建（无法识别）
Vodka now uses  ||| Vodka 现在使用 
Wait for the current operation or game to finish before changing a Custom Runner. ||| 更改自定义运行器前，请等待当前操作或游戏完成。
Wait for the current operation or game to finish before changing the folder. ||| 更改文件夹前，请等待当前操作或游戏完成。
Wait for the current operation or game to finish before deleting files. ||| 删除文件前，请等待当前操作或游戏完成。
Wait for the current operation or game to finish before resetting storage. ||| 重置存储前，请等待当前操作或游戏完成。
Which CNF version should Quick Play use? ||| 快速启动应使用哪个 CNF 版本?
Which copy of the game? ||| 游戏的哪个副本?
Which runner is Kerosene for? ||| Kerosene 用于哪个运行器?
Which runner is Menyoo for? ||| Menyoo 用于哪个运行器?
Which runner is this? ||| 这是哪个运行器?
You can change it in Settings. ||| 你可以在设置中更改。
You have ||| 你有
Your game was found and selected: ||| 已找到并选择你的游戏:
is ready to install ||| 已准备好安装
truekeys is not installed in the game folder yet. ||| truekeys 尚未安装到游戏文件夹中。
{0} is not in that folder. Pick the folder that holds its .exe. ||| {0} 不在该文件夹中。请选择包含其 .exe 的文件夹。
Select your language ||| 选择您的语言
Welcome to Americas Launcher. This launcher automatically sets up, updates, builds, and launches Xbox Series X|S (GDK) compatibility layers. This project is intended only for games you legally own, unpacked on your own PC. Americas Launcher does not include, download, or distribute games, keys, or console SDK files. ||| 欢迎使用 Americas Launcher。本启动器会自动设置、更新、构建并启动 Xbox Series X|S (GDK) 兼容层。本项目仅适用于您合法拥有且已在自己电脑上解压的游戏。Americas Launcher 不包含、不下载、也不分发游戏、密钥或主机 SDK 文件。
Lets Start: ||| 开始吧：
Select Game folder and exe: ||| 选择游戏文件夹和 exe：
We recommend selecting the game folder and exe. ||| 建议选择游戏文件夹和 exe。
The game exe must be directly inside the game folder. If it is not, first move the game exe into the game folder. ||| 游戏 exe 必须直接位于游戏文件夹中。如果不在，请先把游戏 exe 移动到游戏文件夹中。
Let's begin ||| 开始吧
Welcome to ||| 欢迎使用
Press Play to start the game with your runner. If you skipped the runner, press Start setup here first. ||| 按“开始游戏”即可用你的运行器启动游戏。如果你跳过了运行器，请先在此处按“开始配置”。
Install, update and start the other runners. ||| 安装、更新并启动其他运行器。
Add mods to your runners and open their mod folders. ||| 为运行器添加模组并打开模组文件夹。
Change the game folder, the exe, the language and more. ||| 更改游戏文件夹、exe、语言等。
You can choose them on the first page of this setup. ||| 你可以在本设置的第一页选择它们。
Set folder and exe ||| 文件夹和 exe
How to use ||| 使用方法
empty ||| 空
Back ||| 返回
Skip ||| 跳过
Finish ||| 完成
Welcome ||| 欢迎
to ||| 使用
Setup your Runner ||| 设置您的 Runner
Xbox console ||| Xbox 主机
Resolution ||| 分辨率
Installing ||| 正在安装
Install Done ||| 安装完成
Building ||| 正在构建
Build Done ||| 构建完成
The install did not finish. Check the log. ||| 安装未完成，请查看日志。
The build did not finish. Check the log. ||| 构建未完成，请查看日志。
Building can take 5 to 10 minutes. Please wait. ||| 构建可能需要 5 到 10 分钟，请耐心等待。
MiniXS installs its latest stable release. Nothing needs to be built. ||| MiniXS 会安装最新的稳定版本，无需构建。
Click one of the runners below to set up your runner, or click Other runners to install other runners. ||| 点击下方的 runner 来设置您的 runner，或点击 其他 runner 安装其他 runner。
Other runners ||| 其他 runner
Some files in this runner's source were changed on this PC, and the update changes them too: ||| 此运行器源代码中的部分文件在本机上被修改过，而更新也会更改这些文件：
Replace them with the new version? A copy of your files is saved first. ||| 要用新版本替换它们吗？会先保存一份你的文件副本。
Uninstall ||| 卸载
Uninstall this recomp from your device. ||| 从你的设备上卸载此 recomp。
Uninstall Darner from your device. ||| 从你的设备上卸载 Darner。
Uninstall this CNF runner from your device. ||| 从你的设备上卸载此 CNF 运行器。
Delete FoxHound's installed files? ||| 删除 FoxHound 的已安装文件？
The launcher did not download this copy, so it does not delete it. ||| 此副本不是启动器下载的，因此不会删除。
VarIable Weather Everywhere ||| VarIable Weather Everywhere
FasterMP ||| FasterMP
More varied weather ||| 更多样的天气
When this mod runs, Vodka's own Weather fix setting is turned off. ||| 运行此模组时，Vodka 自带的 Weather fix 设置会被关闭。
Weather Settings ||| 天气设置
Opens VarIableWeather.ini in the mods folder. ||| 在模组文件夹中打开 VarIableWeather.ini。
Weather comes in spells: fair weather from the game, then unsettled weather of clouds, rain, thunder and storms. Install asks which runner it is for. Weather Settings edits VarIableWeather.ini (spell lengths, variance, hurricanes). ||| 天气以时段出现：先是游戏自带的天气，然后是多云、降雨、雷暴和风暴的多变天气。安装时会询问用于哪个运行器。天气设置用于编辑 VarIableWeather.ini（时段长度、变化程度、飓风）。
Press F8 in the game to open the FasterMP menu. Choose a server to join and play together. ||| 在游戏中按 F8 打开 FasterMP 菜单。选择一个服务器一起游戏。
Host server ||| 托管服务器
Opens the hosting guide. ||| 打开托管指南。
Multiplayer for Larp: see each other, drive, fight and talk together. Install asks which runner it is for. Host server explains how to run a server. ||| Larp 多人游戏：彼此可见，一起驾驶、战斗和语音聊天。安装时会询问用于哪个运行器。托管服务器说明如何运行服务器。
Vodka-RDNA ||| Vodka-RDNA
Vodka - AMD Radeon ||| Vodka - AMD Radeon
Theme ||| 主题
Dark ||| 深色
Light ||| 浅色
System ||| 跟随系统
Off by default. Turn it on to share one save folder between runners of the same game. Each runner keeps its own settings. ||| 默认关闭。开启后，同一游戏的各个启动器共用一个存档文件夹。每个启动器保留自己的设置。
# Text that was English only until now: automatic save backup, key bindings, game settings (HDR, DualSense, streaming),
# mods (Kerosene, Menyoo, Vise Mod, Leonida Exchange), the game screen, play time, Steam and the advice shown when a game fails.
Versions this old have many bugs that are already fixed. Update to get the latest features and a smoother experience. ||| 这么旧的版本有许多早已修复的漏洞。请更新，以获得最新功能和更流畅的体验。
Your launcher is very out of date ||| 你的启动器版本非常老旧
Three slots for your own runners. Enter the GitHub repository URL without .git at the end. Example: https://github.com/Marvisak/VIctory ||| 三个槽位，用于存放你自己的运行器。请输入 GitHub 仓库地址，结尾不要带 .git。例如：https://github.com/Marvisak/VIctory
Backups ||| 备份
Selected save ||| 所选存档
Search saves ||| 搜索存档
Pick a save from the list ||| 从列表中选择一个存档
Data is fetched live from ||| 数据实时获取自
A new release is available ({0} -> {1}). Click Install to update. ||| 有新版本可用（{0} -> {1}）。点击“安装”以更新。
by ReTerryDavis ||| by ReTerryDavis
by TrustNo1-Coder ||| by TrustNo1-Coder
by recklessfish ||| by recklessfish
by readmet3xt-lab ||| by readmet3xt-lab
%LocalAppData%\CNF-Larp\cache ||| %LocalAppData%\CNF-Larp\cache
A folder named {0} already exists in {1}. Pick another place. ||| {1} 中已存在名为 {0} 的文件夹。请选择其他位置。
Could not rename the folder to CNF-Larp: {0} ||| 无法将文件夹重命名为 CNF-Larp：{0}
Failed to delete the {0} cache: {1} ||| 删除 {0} 缓存失败：{1}
A folder named CNF-Larp already exists in {0}. Rename or move it first. ||| {0} 中已存在名为 CNF-Larp 的文件夹。请先重命名或移动它。
CNF-Larp was copied to {0}, and CNF now uses that folder. {1} ||| CNF-Larp 已复制到 {0}，CNF 现在使用该文件夹。{1}
Delete {0}? Its whole folder is removed, including everything saved in it. ||| 删除 {0}？其整个文件夹将被移除，包括其中保存的所有内容。
•  Adding OptiScaler will be available from the mod list. ||| •  可以从模组列表中添加 OptiScaler。
•  Easier setup: a getting-started guide will be added so new users can get going faster. ||| •  更简单的配置：将加入入门指南，让新用户更快上手。
•  Quick Play will be more useful and better looking. ||| •  “快速开始”将更实用、更美观。
•  The Mods section will be improved and its mod list expanded. ||| •  模组板块将得到改进，模组列表也会扩充。
•  Vodka, Larp-dilih and Gimzzy runners will be added. ||| •  将加入 Vodka、Larp-dilih 和 Gimzzy 运行器。
•  Want a new language in the launcher? Send your language request through the questions and requests link in the bottom left. ||| •  想让启动器支持新的语言？请通过左下角的“问题与建议”链接提交你的语言需求。
Delete winmm.dll from: {0}? Other mods are not touched. ||| 从以下位置删除 winmm.dll：{0}？其他模组不会受影响。
Output ||| 输出
Mouse ||| 鼠标
Camera ||| 视角
Vehicle ||| 载具
Controller ||| 控制器
Bindings ||| 按键绑定
Other controls ||| 其他控制
HUD and stats ||| HUD 和统计信息
On-screen indicators ||| 屏幕指示器
Performance panels ||| 性能面板
Small panel ||| 小面板
Memory budgets ||| 内存预算
Upscaling ||| 超分辨率
Detail ||| 细节
Frames ||| 帧
Compatibility mods ||| 兼容性模组
Latency ||| 延迟
Shadows ||| 阴影
Textures ||| 纹理
Water and volumetrics ||| 水面和体积效果
Untested: read by the title, their effect here is not known ||| 未经测试：游戏会读取这些设置，但其在此处的效果未知
Movement and interaction ||| 移动与交互
Combat ||| 战斗
Driving ||| 驾驶
Aircraft ||| 飞行器
Camera and puzzles ||| 视角与解谜
D-pad and menus ||| 方向键与菜单
Folder: {0} ||| 文件夹：{0}
Folder not found ||| 未找到文件夹
Build: {0} ||| 构建版本：{0}
xbs_logo_480.png was not found in the Game Folder. ||| 在游戏文件夹中未找到 xbs_logo_480.png。
The game reads these changes at its next start. Title settings: {0} ||| 游戏将在下次启动时读取这些更改。游戏配置：{0}
Windows HDR is off or unavailable on {0}. ||| {0} 上的 Windows HDR 已关闭或不可用。
{0} does not support HDR in its current configuration. ||| {0} 在当前配置下不支持 HDR。
Windows display information is unavailable. Manual HDR settings are available. ||| 无法获取 Windows 显示器信息。可以手动进行 HDR 设置。
Install downloads the nvidia-FULL or amd-FULL release from git.gtahub.st/gamingwithhomie69/larpcity, then runs configure.cmd in the log below. Play runs series-s.cmd or series-x.cmd. ||| “安装”会从 git.gtahub.st/gamingwithhomie69/larpcity 下载 nvidia-FULL 或 amd-FULL 版本，然后在下方日志中运行 configure.cmd。“开始游戏”会运行 series-s.cmd 或 series-x.cmd。
Small ||| 小
Classic PC (default) ||| 经典 PC（默认）
Modern PC ||| 现代 PC
Custom ||| 自定义
Menu style ||| 菜单样式
Appearance of the F10 menu. ||| F10 菜单的外观。
Menu background transparency (%) ||| 菜单背景透明度（%）
Amount of the game visible behind the new menu. ||| 新菜单背后可见的游戏画面比例。
Menu text size ||| 菜单文字大小
Text and button size in the new menu. ||| 新菜单中文字和按钮的大小。
Default console for the runner. The launcher?s Play Series S and Play Series X buttons select the corresponding console. ||| 运行器的默认主机类型。启动器的“运行 Series S”和“运行 Series X”按钮会选择相应的主机类型。
Window mode ||| 窗口模式
Window mode at startup. ||| 启动时的窗口模式。
Stretch to the window ||| 拉伸至窗口
Stretch the picture to fill the window. ||| 将画面拉伸以填满窗口。
Input mode ||| 输入模式
Automatic, mouse and keyboard, or gamepad. ||| 自动、鼠标键盘或手柄。
Button icons ||| 按键图标
Choose which button icons the game displays. ||| 选择游戏显示的按键图标。
DualSense adaptive triggers ||| DualSense 自适应扳机
Enable adaptive trigger effects on DualSense controllers. ||| 在 DualSense 手柄上启用自适应扳机效果。
DualSense trigger intensity ||| DualSense 扳机力度
Force applied by DualSense adaptive triggers. ||| DualSense 自适应扳机施加的力度。
DualSense light bar ||| DualSense 灯条
Follow the game or use a fixed lightbar color. ||| 跟随游戏，或使用固定的灯条颜色。
DualSense USB haptics ||| DualSense USB 触觉反馈
Send haptic audio to the USB controller. ||| 向 USB 手柄发送触觉音频。
DualSense haptics gain ||| DualSense 触觉反馈增益
Gain applied to the controller haptics. ||| 应用于手柄触觉反馈的增益。
Frame generation pacing ||| 帧生成节奏
Choose LarpCity or Streamline pacing for NVIDIA frame generation. ||| 为 NVIDIA 帧生成选择 LarpCity 或 Streamline 节奏。
Enable the installed multi-frame generation unlocker. ||| 启用已安装的多帧生成解锁补丁。
Start-up advice ||| 启动建议
Check memory speed and shader heap at startup. ||| 启动时检查内存速度和着色器堆。
Performance panel at start (F9) ||| 启动时的性能面板（F9）
Start with no panel, a small panel, or the medium panel. ||| 启动时不显示面板、显示小面板或显示中等面板。
Panels size ||| 面板大小
Size of the performance panel. ||| 性能面板的大小。
Panel corner ||| 面板角落
Position of the performance panel. ||| 性能面板的位置。
Panel background ||| 面板背景
Opacity of the panel background. ||| 面板背景的不透明度。
Truekeys for Vodka ||| Vodka 专用的 Truekeys
Panel colour ||| 面板颜色
Color of the panel background. ||| 面板背景的颜色。
Frame time and 1% low ||| 帧时间和 1% 低帧
Show frame time and 1% low in the small performance panel. ||| 在小性能面板中显示帧时间和 1% 低帧。
Start the game once to generate its title settings. ||| 启动一次游戏以生成其游戏配置。
Could not read settings: {0} ||| 无法读取设置：{0}
Turn on Windows HDR first. Applies at the next launch. ||| 请先开启 Windows HDR。将在下次启动时生效。
Enable HDR10 ||| 启用 HDR10
Game monitor ||| 游戏显示器
Move the game window to this display after launch and use its HDR brightness values. ||| 启动后将游戏窗口移到此显示器，并使用其 HDR 亮度值。
Peak luminance (nits) ||| 峰值亮度（尼特）
HUD paper white (nits) ||| HUD 纸白（尼特）
Windows fills this value automatically. Save a value from {0} to {1} to override it. ||| 此值由 Windows 自动填写。保存一个 {0} 到 {1} 之间的值即可覆盖它。
Use the current display value ||| 使用当前显示器的值
Could not save the monitor name: {0} ||| 无法保存显示器名称：{0}
{0} · Windows HDR on ||| {0} · Windows HDR 已开启
{0} · Windows HDR on · Windows peak {1} nits ||| {0} · Windows HDR 已开启 · Windows 峰值 {1} 尼特
{0} · Windows HDR on · Windows peak {1} nits · SDR white {2} nits ||| {0} · Windows HDR 已开启 · Windows 峰值 {1} 尼特 · SDR 白色 {2} 尼特
{0} · Windows HDR on · Windows peak unavailable ||| {0} · Windows HDR 已开启 · Windows 峰值不可用
{0} · Windows HDR on · Windows peak unavailable · SDR white {1} nits ||| {0} · Windows HDR 已开启 · Windows 峰值不可用 · SDR 白色 {1} 尼特
Enter a whole number from {0} to {1}. ||| 请输入 {0} 到 {1} 之间的整数。
Active streaming budget: {0} MB (package) ||| 当前流送预算：{0} MB（数据包）
Active streaming budget: {0} MB (F10) ||| 当前流送预算：{0} MB（F10）
Active streaming budget: console default ||| 当前流送预算：主机默认值
The Series S and X scripts take their frame-rate cap from options.ini. ||| Series S 和 Series X 脚本从 options.ini 读取帧率上限。
Package streaming budget (MB) ||| 数据包流送预算（MB）
Default uses the F10 streaming budget. ||| “默认”使用 F10 的流送预算。
Used when the package budget is default. Choose default to clear the F10 override. ||| 在数据包预算为“默认”时使用。选择“默认”可清除 F10 的覆盖值。
The F10 streaming budget changed. Reopen settings. ||| F10 流送预算已更改。请重新打开设置。
The installed launch.ps1 sets LARP_{0} to {1}. ||| 已安装的 launch.ps1 将 LARP_{0} 设为 {1}。
GPU memory budget (MiB) ||| 显存预算（MiB）
1 to 1048576. Leave blank for the system budget. ||| 1 到 1048576。留空则使用系统预算。
Saved. ||| 已保存。
The saved game monitor ||| 已保存的游戏显示器
{0} (runner default) ||| {0}（运行器默认）
{0} is unavailable. Using {1} until it reconnects. ||| {0} 不可用。在它重新连接之前将使用 {1}。
LarpCity v1.3.0 falls back to SDR while Windows HDR is off on its first output ({0}). ||| 当 Windows 在其第一个输出设备（{0}）上关闭 HDR 时，LarpCity v1.3.0 会回退到 SDR。
Larp (shader heap) ||| Larp（着色器堆）
Apply assigns larp.exe to “{0}” and changes the heap for every application using that profile. ||| “应用”会将 larp.exe 分配给“{0}”，并更改使用该配置文件的所有应用的堆大小。
NVIDIA profile “{0}”. Changes apply to every application using this profile. ||| NVIDIA 配置文件“{0}”。更改会应用于使用此配置文件的所有应用。
Apply updates both “{0}” and “{1}”. Changes apply to every application using either profile. ||| “应用”会同时更新“{0}”和“{1}”。更改会应用于使用这两个配置文件之一的所有应用。
Move forward / Gas ||| 前进 / 油门
Move backward / Brake ||| 后退 / 刹车
Move left / Steer left ||| 左移 / 左转
Move right / Steer right ||| 右移 / 右转
Jump / Confirm (A) ||| 跳跃 / 确认（A）
Melee (X) ||| 近战（X）
Crouch / Back (B) ||| 蹲下 / 返回（B）
Enter / Hijack (Y) ||| 上车 / 劫车（Y）
Interact (D-pad Right) ||| 互动（方向键右）
Weapon wheel (LB) ||| 武器轮盘（LB）
Cover / Next inventory (RB) ||| 掩体 / 下一物品（RB）
Sprint / Horn (LS) ||| 冲刺 / 喇叭（LS）
Look behind (RS) ||| 向后看（RS）
Focus / Special (LS+RS) ||| 专注 / 特殊能力（LS+RS）
Pause / Menu (Start) ||| 暂停 / 菜单（Start）
Camera / View (Back) ||| 视角 / 视图（Back）
D-pad Up (Phone) ||| 方向键上（手机）
Shoot fallback (RT) ||| 射击后备键（RT）
Aim fallback (LT) ||| 瞄准后备键（LT）
Driving handbrake (A) ||| 驾驶手刹（A）
Mouse -> Right stick ||| 鼠标 -> 右摇杆
Walk (hold) ||| 行走（按住）
Horn (in vehicle) ||| 喇叭（驾驶时）
Radio / vehicle menu (in vehicle) ||| 电台 / 载具菜单（驾驶时）
Headlights (in vehicle) ||| 车灯（驾驶时）
Puzzle drag: left stick (hold) ||| 解谜拖动：左摇杆（按住）
Puzzle drag: right stick (R icon) ||| 解谜拖动：右摇杆（R 图标）
Aircraft: throttle up / climb ||| 飞行器：加大油门 / 爬升
Aircraft: throttle down / descend ||| 飞行器：减小油门 / 下降
Aircraft: yaw left (X) ||| 飞行器：向左偏航（X）
Aircraft: yaw right (B) ||| 飞行器：向右偏航（B）
Aircraft: pitch forward (nose down) ||| 飞行器：机头下压
Aircraft: pitch back (nose up) ||| 飞行器：机头上仰
Aircraft: roll left ||| 飞行器：向左滚转
Aircraft: roll right ||| 飞行器：向右滚转
Aircraft: fire (RB) ||| 飞行器：开火（RB）
Aircraft: landing gear (L3) ||| 飞行器：起落架（L3）
Additional melee key (X) ||| 额外近战键（X）
Confirm (A) ||| 确认（A）
Cancel (B) ||| 取消（B）
Pause (Start) ||| 暂停（Start）
Map (Start) ||| 地图（Start）
Unknown controls profile. ||| 未知的控制配置文件。
This action accepts one key or mouse button. ||| 此操作只能设置一个按键或鼠标按钮。
Bindings changed on disk. Reopen the settings and try again. ||| 磁盘上的按键绑定已更改。请重新打开设置并重试。
Enter a recognized key, record a key or mouse button, or enter none. ||| 请输入可识别的按键，录制一个按键或鼠标按钮，或输入 none。
Changes the NVIDIA driver profile for larp.exe. Windows asks for administrator access when you apply a change. ||| 更改 larp.exe 的 NVIDIA 驱动配置文件。应用更改时 Windows 会请求管理员权限。
Reading NVIDIA driver profile... ||| 正在读取 NVIDIA 驱动配置文件...
Current: {0} MiB ||| 当前：{0} MiB
Current: driver default (512 MiB) ||| 当前：驱动默认值（512 MiB）
Could not start LarpCity. ||| 无法启动 LarpCity。
Choose the folder for FoxHound ||| 选择 FoxHound 的文件夹
Choose the folder with your game files and victory.exe ||| 选择包含游戏文件和 victory.exe 的文件夹
Choose the new folder ||| 选择新文件夹
{0} already exists in that folder. Remove it or pick another folder. ||| 该文件夹中已存在 {0}。请将其移除或选择其他文件夹。
Choose the new folder for FoxHound ||| 选择 FoxHound 的新文件夹
Close LarpCity to save controls here, or change them in the game's F10 menu. ||| 请关闭 LarpCity 以便在此处保存控制设置，或在游戏的 F10 菜单中进行更改。
The installed LarpCity version changed. Reopen settings before saving bindings. ||| 已安装的 LarpCity 版本已更改。保存按键绑定前请重新打开设置。
Controls profile ||| 控制配置文件
Classic PC and Modern PC apply presets. Saving a changed binding switches to Custom and keeps the other bindings. ||| “经典 PC”和“现代 PC”会应用预设。保存更改后的按键绑定会切换到“自定义”，并保留其他按键绑定。
Enable mouse and keyboard ||| 启用鼠标和键盘
Mouse sensitivity ||| 鼠标灵敏度
Invert mouse Y axis ||| 反转鼠标 Y 轴
Invert mouse wheel ||| 反转鼠标滚轮
Auto-center the camera when driving ||| 驾驶时自动回正视角
Keyboard driving ||| 键盘驾驶
Walking speed ||| 步行速度
Left-click melee ||| 左键近战
Aim-down-sights sensitivity ||| 开镜灵敏度
Stick drag range ||| 摇杆拖动范围
Mouse flight controls ||| 鼠标飞行控制
The control changed on disk. Reopen settings. ||| 控制设置在磁盘上已更改。请重新打开设置。
Used when Input mode is Auto. ||| 在输入模式为“自动”时使用。
Enter {0} from {1} to {2}. ||| 请输入 {0}，范围从 {1} 到 {2}。
Each listed key or mouse button triggers this action. Separate alternatives with commas. ||| 列出的每个按键或鼠标按钮都会触发此操作。多个按键之间用逗号分隔。
controls.ini ({0}). {1} Enter none to clear. ||| controls.ini（{0}）。{1} 输入 none 可清除。
Replace ||| 替换
Record ||| 录制
Record a new binding. ||| 录制新的按键绑定。
Add key ||| 添加按键
Keep the current bindings and record another. ||| 保留当前按键绑定并再录制一个。
Revert edit ||| 撤销编辑
Restore this binding’s last saved keys. ||| 恢复此按键绑定上次保存的按键。
Unsaved binding discarded. ||| 未保存的按键绑定已放弃。
Press a key or mouse button. Esc cancels. ||| 请按下一个按键或鼠标按钮。按 Esc 取消。
Press input… ||| 请按下按键…
HDR10 output ||| HDR10 输出
Load mods ||| 加载模组
Loads all DLLs in Darner's mods folder the next time the game starts. Only keep mods you trust in that folder. ||| 下次启动游戏时加载 Darner 模组文件夹中的所有 DLL。请只在此文件夹中保留你信任的模组。
Coming soon ||| 即将推出
Runtime ||| 运行时
Default (the game's saved setting) ||| 默认（游戏已保存的设置）
•  Vodka (Inside of Launch page) ||| •  Vodka（位于“启动”页面内）
•  Larpcity in Larp-CNF ||| •  Larp-CNF 中的 Larpcity
•  Original CNF in Larp-CNF ||| •  Larp-CNF 中的 Original CNF
•  Larp-AMD in Larp-CNF ||| •  Larp-CNF 中的 Larp-AMD
•  The UI will be completely changed and moved to a more modern UI. ||| •  界面将彻底改版，换成更现代的界面。
•  Larp-dilih and Gimzzy runners will be added. ||| •  将加入 Larp-dilih 和 Gimzzy 运行器。
Vodka Save folder ||| Vodka 存档文件夹
Found automatically: %LOCALAPPDATA%\larp\data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| 自动找到：%LOCALAPPDATA%\larp\data\&lt;TITLE_ID&gt;\saves。每台电脑的标题 ID 都不同，因此启动器会自动为你查找。此文件夹无法在此处更改。
Show Runners Name: OFF ||| 显示 runner 名称：关闭
xbs_splash.png was not found in the Game Folder. ||| 在游戏文件夹中未找到 xbs_splash.png。
Vodka (Inside of Launch page) ||| Vodka（位于“启动”页面内）
Larpcity in Larp-CNF ||| Larp-CNF 中的 Larpcity
Original CNF in Larp-CNF ||| Larp-CNF 中的 Original CNF
Larp-AMD in Larp-CNF ||| Larp-CNF 中的 Larp-AMD
The UI will be completely changed and moved to a more modern UI. ||| 界面将彻底改版，换成更现代的界面。
Larp-dilih and Gimzzy runners will be added. ||| 将加入 Larp-dilih 和 Gimzzy 运行器。
Error fix ||| 错误修复
Română ||| Română
Install Experimental ||| 安装实验版
The latest commit of the development branch. May be unstable. ||| 开发分支的最新提交。可能不稳定。
Vodka's data folder (not set) ||| Vodka 的数据文件夹（未设置）
{0}: no saves folder found. ||| {0}：未找到存档文件夹。
{0} has not changed since the last backup. ||| {0} 自上次备份以来没有变化。
{0} is being written by the game. The next check tries again. ||| 游戏正在写入 {0}。下次检查时会重试。
{0}: the saves folder is empty. ||| {0}：存档文件夹为空。
Backed up {0}: {1}, {2}. ||| 已备份 {0}：{1}，{2}。
Backed up {0}: {1}, {2}. The oldest backup made room. ||| 已备份 {0}：{1}，{2}。为腾出空间，最早的备份已被移除。
Backed up {0}. ||| 已备份 {0}。
Backed up {0}. The oldest backup made room. ||| 已备份 {0}。为腾出空间，最早的备份已被移除。
{0} is already backed up ({1}). ||| {0} 已有备份（{1}）。
All {n0} slots are locked. Unlock or delete a backup to make room. ||| 全部 {n0} 个槽位都已锁定。请解锁或删除一个备份以腾出空间。
No saves found yet. ||| 尚未找到存档。
{0}: automatic backup failed: {1} ||| {0}：自动备份失败：{1}
A backup is running. Try again in a moment. ||| 备份正在进行中。请稍后重试。
{0} (launcher started): {1} ||| {0}（启动器启动时）：{1}
{0} (game closed): {1} ||| {0}（游戏关闭后）：{1}
{0} (turned on): {1} ||| {0}（开启时）：{1}
{0} (every {n1} min): {2} ||| {0}（每 {n1} 分钟）：{2}
Automatic backup ||| 自动备份
Looks in every runner for the best save (the most story progress, or the newest: see Best save) and keeps it in one of {n0} backup slots. Runs when the launcher starts, every few minutes, and after a game closes. An unchanged save is not backed up twice; when the slots are full, the oldest backup that is not locked makes room. ||| 在每个运行器中查找最佳存档（剧情进度最高，或最新的存档：见“最佳存档”），并将其保存在 {n0} 个备份槽位之一中。在启动器启动时、每隔几分钟以及游戏关闭后运行。未变化的存档不会重复备份；槽位已满时，会移除最早的未锁定备份以腾出空间。
Automatic backup: ON ||| 自动备份：开启
Automatic backup: OFF ||| 自动备份：关闭
Most progress, then newest ||| 剧情进度优先，其次最新
Newest, then most progress ||| 最新优先，其次剧情进度
Only on start and after a game ||| 仅在启动时和游戏关闭后
Every {n0} minutes ||| 每 {n0} 分钟
Best save ||| 最佳存档
No saves found yet. Start a runner and save the game once, or add a folder below. ||| 尚未找到存档。请启动一个运行器并保存一次游戏，或在下方添加文件夹。
Best save now: {0} · {1} · {2} · saved {3} ||| 当前最佳存档：{0} · {1} · {2} · 保存于 {3}
Back up best save now ||| 立即备份最佳存档
Backing up {0}... ||| 正在备份 {0}...
Open backups folder ||| 打开备份文件夹
Last check: {0} ||| 上次检查：{0}
Add folder ||| 添加文件夹
Add a saves folder the launcher does not know, e.g. a copy on another drive ||| 添加启动器尚不认识的存档文件夹，例如其他驱动器上的副本
Saves found ||| 找到的存档
No saves folder yet: {0}. ||| 尚无存档文件夹：{0}。
A runner makes its saves folder (data\TITLE_ID\saves) the first time it runs. ||| 运行器首次运行时会创建其存档文件夹（data\TITLE_ID\saves）。
Added folder ||| 已添加的文件夹
Could not read: {0} ||| 无法读取：{0}
No saves folder found in {0} ||| 在 {0} 中未找到存档文件夹
No save slots in this folder yet. ||| 此文件夹中尚无存档位。
Last: {0} · {n1} save slot ||| 上次：{0} · {n1} 个存档位
Last: {0} · {n1} save slots ||| 上次：{0} · {n1} 个存档位
untitled ||| 未命名
Restore ||| 恢复
Unlock ||| 解锁
Lock ||| 锁定
Manual ||| 手动
Locked ||| 已锁定
Put this save back into a runner's saves folder ||| 将此存档放回某个运行器的存档文件夹
Locked: this backup is kept when the slots fill up. ||| 已锁定：槽位填满时会保留此备份。
Unlocked: this backup can make room for newer ones. ||| 已解锁：此备份可能被移除，以便为较新的备份腾出空间。
Let the rotation delete this backup when the slots are full ||| 允许轮换在槽位已满时删除此备份
Keep this backup: the rotation never deletes a locked backup ||| 保留此备份：轮换绝不会删除已锁定的备份
Empty slot ||| 空槽位
Untitled save ||| 未命名存档
Saved in game {0} · backed up {1} · {2} ||| 游戏内保存于 {0} · 备份于 {1} · {2}
Saved in game {0} · backed up {1} · {2} · Before restore ||| 游戏内保存于 {0} · 备份于 {1} · {2} · 恢复前
backed up {0} · {1} ||| 备份于 {0} · {1}
backed up {0} · {1} · Before restore ||| 备份于 {0} · {1} · 恢复前
Delete the backup "{0}" from {1}? This cannot be undone. ||| 删除 {1} 中的备份“{0}”？此操作无法撤销。
Deleting... ||| 正在删除...
Deleted the backup from {0}. ||| 已删除 {0} 中的备份。
Restore this save into {0}? ||| 将此存档恢复到 {0}？
Restoring into {0}... ||| 正在恢复到 {0}...
Before restore ||| 恢复前
Restored "{0}" into {1}. {2} ||| 已将“{0}”恢复到 {1}。{2}
Restore "{0}" into: ||| 将“{0}”恢复到：
{0}  (where it came from) ||| {0}（原始位置）
Add to Steam ||| 添加到 Steam
Steam was not found on this computer (no SteamPath in the registry). ||| 在此电脑上未找到 Steam（注册表中没有 SteamPath）。
Added "{0}" to {n1} Steam account(s). ||| 已将“{0}”添加到 {n1} 个 Steam 账户。
Updated "{0}" in {n1} Steam account(s). ||| 已在 {n1} 个 Steam 账户中更新“{0}”。
No Steam account folder was found. ||| 未找到 Steam 账户文件夹。
Start Steam again to see it in your library. ||| 重新启动 Steam 后即可在库中看到它。
Set the game first: its folder and game.exe. ||| 请先设置游戏：游戏文件夹和 game.exe。
Installed: version unknown. ||| 已安装：版本未知。
Installed: version unknown. Up to date. ||| 已安装：版本未知。已是最新。
Installed: {0}. Up to date. ||| 已安装：{0}。已是最新。
Installed: version unknown. Newer version {0} is out: press Install. ||| 已安装：版本未知。已有更新的版本 {0}：请点击“安装”。
Installed: {0}. Newer version {1} is out: press Install. ||| 已安装：{0}。已有更新的版本 {1}：请点击“安装”。
Not installed. ||| 未安装。
Not installed. Latest version: {0}. ||| 未安装。最新版本：{0}。
Could not open truekeys.ini: {0} ||| 无法打开 truekeys.ini：{0}
Done. ||| 完成。
VODKA's bindings.ini was not found, so VODKA's keyboard mode could not be switched off. Start VODKA once, then reinstall truekeys. ||| 未找到 VODKA 的 bindings.ini，因此无法关闭 VODKA 的键盘模式。请启动一次 VODKA，然后重新安装 truekeys。
Could not change VODKA's bindings.ini: {0} ||| 无法更改 VODKA 的 bindings.ini：{0}
truekeys-installer.exe did not start. ||| truekeys-installer.exe 未能启动。
Graphics (settings.ini) ||| 画面（settings.ini）
Draw distance ||| 绘制距离
Crowd density ||| 行人密度
Traffic density ||| 车流密度
Install Kerosene ||| 安装 Kerosene
Could not start the Kerosene script: {0} ||| 无法启动 Kerosene 脚本：{0}
Kerosene log ||| Kerosene 日志
Could not start the Kerosene script. ||| 无法启动 Kerosene 脚本。
Finished. ||| 已完成。
Downloading the newest Kerosene... ||| 正在下载最新版 Kerosene...
Could not download Kerosene: {0} ||| 无法下载 Kerosene：{0}
Running the Kerosene installer... ||| 正在运行 Kerosene 安装程序...
Delete Kerosene ||| 删除 Kerosene
Remove Kerosene from {n0} mods folder(s)? ||| 从 {n0} 个模组文件夹中移除 Kerosene？
Kerosene.asi, ViceHook.dll and the larp loader (xinput1_4.dll) are deleted. ||| Kerosene.asi、ViceHook.dll 和 larp 加载器（xinput1_4.dll）将被删除。
The Kerosene folder (settings, bookmarks, outfits) is kept. ||| Kerosene 文件夹（设置、书签、服装）会保留。
Removing Kerosene... ||| 正在移除 Kerosene...
Removed {n0} file(s). The Kerosene folder (settings, bookmarks, outfits) was kept. ||| 已移除 {n0} 个文件。Kerosene 文件夹（设置、书签、服装）已保留。
Could not remove: ||| 无法移除：
Close the game and try again. ||| 请关闭游戏后重试。
Removed. ||| 已移除。
Some files could not be removed. ||| 部分文件无法移除。
Running the Kerosene updater... ||| 正在运行 Kerosene 更新程序...
Install Menyoo DX12 ||| 安装 Menyoo DX12
1   Trainer (solo mod menu) ||| 1   Trainer（单人模组菜单）
2   Online Co-Op (shared world) ||| 2   在线合作（共享世界）
3   Both (Trainer + Online Co-Op) ||| 3   两者都要（Trainer + 在线合作）
Install mode ||| 安装模式
Could not start the Menyoo installer: {0} ||| 无法启动 Menyoo 安装程序：{0}
Menyoo DX12 log ||| Menyoo DX12 日志
Could not start the installer. ||| 无法启动安装程序。
Downloading the newest Menyoo DX12... ||| 正在下载最新版 Menyoo DX12...
Could not download Menyoo DX12: {0} ||| 无法下载 Menyoo DX12：{0}
Running the Menyoo installer... ||| 正在运行 Menyoo 安装程序...
Update Menyoo DX12 ||| 更新 Menyoo DX12
Menyoo DX12 is not installed for any runner. Use Install first. ||| Menyoo DX12 未为任何运行器安装。请先点击“安装”。
Running the Menyoo updater... ||| 正在运行 Menyoo 更新程序...
Delete Menyoo DX12 ||| 删除 Menyoo DX12
Menyoo DX12 is not installed for any runner. ||| Menyoo DX12 未为任何运行器安装。
Remove Menyoo DX12 from {0}? ||| 从 {0} 中移除 Menyoo DX12？
Running the Menyoo uninstaller... ||| 正在运行 Menyoo 卸载程序...
Preparing the Menyoo package... ||| 正在准备 Menyoo 数据包...
Opening the Co-Op firewall rule... ||| 正在打开合作模式防火墙规则...
Could not read the Custom Radio with Vise Mod release page: {0} ||| 无法读取 Custom Radio with Vise Mod 的发布页面：{0}
Could not open the music folder: {0} ||| 无法打开音乐文件夹：{0}
Remove Custom Radio with Vise Mod from: {0}? Your music and settings are kept. VISE stays installed. Close the game first. ||| 从以下位置移除 Custom Radio with Vise Mod：{0}？你的音乐和设置会保留，VISE 保持安装状态。请先关闭游戏。
Could not get the Custom Radio with Vise Mod installer to remove it: {0} ||| 无法获取 Custom Radio with Vise Mod 安装程序以进行移除：{0}
Remove Custom Radio with Vise Mod ||| 移除 Custom Radio with Vise Mod
Running the Custom Radio with Vise Mod uninstaller... ||| 正在运行 Custom Radio with Vise Mod 卸载程序...
Could not read the Custom Radio with Vise Mod releases: {0} ||| 无法读取 Custom Radio with Vise Mod 的版本列表：{0}
No Custom Radio with Vise Mod release with {0} was found. ||| 未找到包含 {0} 的 Custom Radio with Vise Mod 版本。
Could not download Custom Radio with Vise Mod: {0} ||| 无法下载 Custom Radio with Vise Mod：{0}
Running the Custom Radio with Vise Mod installer... ||| 正在运行 Custom Radio with Vise Mod 安装程序...
Could not start the Custom Radio with Vise Mod installer: {0} ||| 无法启动 Custom Radio with Vise Mod 安装程序：{0}
Custom Radio with Vise Mod log ||| Custom Radio with Vise Mod 日志
Not installed. Click Install. ||| 未安装。请点击“安装”。
Installed: {0}. Download the Direct3D Agility SDK in Runtime first, Play stays off until then. ||| 已安装：{0}。请先在“运行时”页面下载 Direct3D Agility SDK，在此之前“开始游戏”保持不可用。
Installed: {0}. Set the Game Executable in Settings. ||| 已安装：{0}。请在设置中设置游戏可执行文件。
unknown ||| 未知
No stable release was found. ||| 未找到稳定版本。
No version was picked. ||| 未选择版本。
Select MiniXS version ||| 选择 MiniXS 版本
Up to date: {0} is the newest stable release. ||| 已是最新：{0} 是最新的稳定版本。
Up to date: {0} is the newest release, pre-releases included. ||| 已是最新：{0} 是最新的版本（含预发布版本）。
New stable release: {0} -> {1}. Use Install to update. ||| 有新的稳定版本：{0} -> {1}。请点击“安装”以更新。
New release: {0} -> {1}. Use Install to update. ||| 有新版本：{0} -> {1}。请点击“安装”以更新。
Wait until MiniXS has finished. ||| 请等待 MiniXS 完成。
Choose the folder for MiniXS (a minixs folder is created inside it) ||| 选择 MiniXS 的文件夹（会在其中创建一个 minixs 文件夹）
Could not move the MiniXS folder: {0} ||| 无法移动 MiniXS 文件夹：{0}
Vodka's source is not downloaded. Pick Install Stable in the Vodka Install Source menu first. ||| Vodka 的源码尚未下载。请先在 Vodka 安装来源菜单中选择“安装稳定版”。
Download all ||| 全部下载
Creates the "Larp (shader heap)" NVIDIA driver profile. Run it once, from an administrator console. ||| 创建“Larp（着色器堆）”NVIDIA 驱动配置文件。请在管理员控制台中运行一次。
NV-Profile did not start: {0} ||| NV-Profile 未能启动：{0}
MiniXS runtime ||| MiniXS 运行时
Could not read the SumoNoir Achievements release page: {0} ||| 无法读取 SumoNoir Achievements 的发布页面：{0}
Delete Achievements.dll from: {0}? Other mods are not touched. Your progress and settings are kept. ||| 从以下位置删除 Achievements.dll：{0}？其他模组不会受影响。你的进度和设置会保留。
Could not read the SumoNoir Achievements releases: {0} ||| 无法读取 SumoNoir Achievements 的版本列表：{0}
Could not install SumoNoir Achievements: {0} ||| 无法安装 SumoNoir Achievements：{0}
Save Backup ||| 存档备份
Resolution and the game's graphics settings. ||| 分辨率和游戏的画面设置。
Install Release ▾ ||| 安装发行版 ▾
Choose a release ||| 选择一个发行版
Vodka - Nvidia Only ||| Vodka - Nvidia Only
Trainer and Online Co-Op menu for DirectX 12 runners. Install asks which runner it is for. ||| 适用于 DirectX 12 运行器的 Trainer 和在线合作菜单。安装时会询问用于哪个运行器。
Custom Radio with Vise Mod ||| Custom Radio with Vise Mod
Adds your own station to the radio wheel: local music, YouTube, Plex or Spotify. Install runs the author's installer for each chosen runner (VISE is installed too if it is missing). Delete keeps your music, settings and VISE. ||| 在电台轮盘中添加你自己的电台：本地音乐、YouTube、Plex 或 Spotify。安装时会为每个所选运行器运行作者提供的安装程序（如果缺少 VISE，也会一并安装）。删除会保留你的音乐、设置和 VISE。
Downloads the newest Achievements.dll. ||| 下载最新的 Achievements.dll。
Find my game ||| 查找我的游戏
Show game name in Steam: OFF ||| 在 Steam 中显示游戏名称：关闭
Show game name in Steam: ON ||| 在 Steam 中显示游戏名称：开启
Game name shown in Steam ||| 在 Steam 中显示的游戏名称
Add your runner to steam ||| 将你的运行器添加到 Steam
Failed to delete Darner cache: ||| 删除 Darner 缓存失败：
Failed to delete pipeline cache: ||| 删除管线缓存失败：
Re-Save brings back the saves from before Install for: ||| Re-Save 将恢复以下内容在安装前的存档：
This deletes darner.exe and the whole folder ||| 这将删除 darner.exe 及其整个文件夹
This deletes victory.exe and the whole folder ||| 这将删除 victory.exe 及其整个文件夹
Back up saves ||| 备份存档
Keyboard controls ||| 键盘控制
Runner folder ||| 运行器文件夹
Saves folder ||| 存档文件夹
Stop game ||| 停止游戏
Use the rest of the launcher ||| 使用启动器的其他功能
Game running ||| 游戏运行中
Live log ||| 实时日志
While you play ||| 游戏进行时
Type here to answer a question from the runner, then press Enter. ||| 在此处输入内容以回答运行器提出的问题，然后按 Enter。
Stopping… ||| 正在停止…
Return to game screen ||| 返回游戏界面
The game is not waiting for any input. ||| 游戏当前没有等待任何输入。
Total play time ||| 总游戏时长
That folder does not exist yet. ||| 该文件夹尚不存在。
Tip: inside the game, press F1 for the game's own menu. Settings changed here apply the next time the game starts. ||| 提示：在游戏中按 F1 可打开游戏自带的菜单。此处更改的设置会在下次启动游戏时生效。
Stop the running game before starting another one. ||| 请先停止正在运行的游戏，再启动另一个。
This game was already running, so its live log and input are not available here. ||| 此游戏此前已在运行，因此此处无法使用它的实时日志和输入。
Could not stop the game. Close it from the game itself or Task Manager. ||| 无法停止游戏。请在游戏中关闭它，或使用任务管理器结束它。
Back up your progress, install saves and open the save folders. ||| 备份你的进度，安装存档并打开存档文件夹。
Trainers, menus and add-ons for your runners. ||| 适用于你的运行器的 Trainer、菜单和附加内容。
Trainer ||| Trainer
About ||| 关于
Trainer and co-op menu ||| Trainer 和合作模式菜单
Radio ||| 电台
Gameplay ||| 游戏玩法
The version you have, and when the launcher looks for a new one. ||| 你当前的版本，以及启动器何时检查新版本。
Where your copy of the game is. Every runner reads it from here. ||| 你的游戏副本所在的位置。所有运行器都从这里读取。
Your own runners, their addresses and their launch options. ||| 你自己的运行器、它们的地址和启动选项。
What the launcher keeps on this PC, and how to free space. ||| 启动器在此电脑上保留的内容，以及如何释放空间。
Add the launcher to your Steam library. ||| 将启动器添加到你的 Steam 库。
Language, size and how the launcher behaves. ||| 语言、大小以及启动器的行为方式。
Now playing ||| 正在游玩
Back to launcher ||| 返回启动器
This session ||| 本次游戏
Started ||| 开始时间
Last save backup ||| 上次存档备份
Shortcuts ||| 快捷方式
Session details ||| 本次游戏详情
Play time by runner ||| 各运行器的游戏时长
Open game screen ||| 打开游戏界面
Play is locked until this game is closed. ||| 在此游戏关闭前，“开始游戏”处于锁定状态。
Version ||| 版本
None yet ||| 暂无
Backup history ||| 备份历史
No backups yet ||| 暂无备份
The first one appears here after a runner has saved the game. ||| 运行器保存游戏后，第一条记录会显示在这里。
Best save now ||| 当前最佳存档
Copy path ||| 复制路径
Copied ||| 已复制
Installed: release {0} ||| 已安装：发行版 {0}
Keeps your best save in {0} backup slots. ||| 将你的最佳存档保存在 {0} 个备份槽位中。
{0} of {1} ||| {0} / {1}
Check ||| 检查
Back up ||| 备份
Modmee Character Editor ||| Modmee Character Editor
Character editor ||| 角色编辑器
Downloads the newest release. ||| 下载最新的版本。
Only works with the VISE mod. If VISE is not installed, it will not work. ||| 仅在安装了 VISE 模组时可用。如果未安装 VISE，它将无法工作。
Edit your character in the game. Install asks which runner it is for. ||| 在游戏中编辑你的角色。安装时会询问用于哪个运行器。
Latest release: {0} ||| 最新版本：{0}
Could not read latest version. ||| 无法读取最新版本。
Installed: release {0} ({1}). Update to a newer release or pick another one. ||| 已安装：发行版 {0}（{1}）。请更新到更新的发行版，或选择其他发行版。
Continue ||| 继续
Which runner is Modmee Character Editor for? ||| Modmee Character Editor 用于哪个运行器？
May not work for all runners. Known to work on Vodka, Larpcity, and Original Larp. ||| 可能并非对所有运行器都有效。已知可在 Vodka、Larpcity 和 Original Larp 上使用。
Fetching latest release... ||| 正在获取最新版本...
No zip asset found in latest release. ||| 最新版本中未找到 zip 资源。
Fetching releases... ||| 正在获取版本列表...
No releases found. ||| 未找到任何版本。
Installing... ||| 正在安装...
Ultimate Edition and Vice City Pack added in your game. ||| 已在你的游戏中添加 Ultimate Edition 和 Vice City Pack。
Adds the Ultimate Edition and Vice City Pack store ids to Vodka's launch options (LARP_OWNED). ||| 将 Ultimate Edition 和 Vice City Pack 的商店 ID 添加到 Vodka 的启动选项（LARP_OWNED）中。
Turned off while VarIable Weather Everywhere is installed for Vodka (Mods page). ||| 当为 Vodka 安装了 VarIable Weather Everywhere（模组页面）时，此项会关闭。
Skip intro ||| 跳过开场
Series S ||| Series S
Series X ||| Series X
The game picture will show here after the Quick Play setup. ||| 完成“快速开始”的配置后，游戏图片将显示在这里。
Runner default ||| 运行器默认
F10 streaming budget (MB) ||| F10 流送预算（MB）
ready ||| 就绪
Downloading... ||| 正在下载...
Pick a release. Its commit is downloaded and built. Pre-releases are included. ||| 选择一个版本。将下载并构建其对应的提交。包含预发布版本。
Install Source ▾ ||| 安装来源 ▾
Update Source ▾ ||| 更新来源 ▾
Gimzzy - Based from Larp ||| Gimzzy - 基于 Larp
Resolution the game starts with ||| 游戏启动时的分辨率
Truekeys-Only for ||| 仅使用 Truekeys 的运行器
Update Release ▾ ||| 更新发行版 ▾
(pre-release) ||| （预发布版本）
New release available ||| 有新版本可用
Move folder… ||| 移动文件夹…
Move… ||| 移动…
Open saves folder ||| 打开存档文件夹
Use the launcher's own folder ||| 使用启动器自身的文件夹
Open saves and mods folder ||| 打开存档和模组文件夹
Use another saves folder… ||| 使用其他存档文件夹…
Move saves, cache and mods… ||| 移动存档、缓存和模组…
Reset saves folder ||| 重置存档文件夹
Using your copy ||| 正在使用你的副本
Your copy is no longer there ||| 你的副本已不在原位置
Installed in ||| 安装位置
Source downloaded, not built ||| 源码已下载，尚未构建
Already have it? ||| 已经拥有了？
Use the copy on your PC instead of downloading it again. ||| 使用你电脑上的副本，而不用重新下载。
Find it for me ||| 帮我查找
Open ||| 打开
Manage ||| 管理
Use a different copy… ||| 使用其他副本…
Search this PC… ||| 在此电脑中搜索…
Stop using this copy ||| 不再使用此副本
Searching your drives… ||| 正在搜索你的驱动器…
In use ||| 使用中
Use this ||| 使用此副本
Searching ||| 正在搜索
Best ||| 最佳
Take this folder off the list. Nothing is deleted. ||| 从列表中移除此文件夹。不会删除任何内容。
Choose a saves folder, a runner's data folder, or the runner folder ||| 选择存档文件夹、运行器的 data 文件夹或运行器文件夹
Open release page ||| 打开发布页面
Available ||| 可用
All ||| 全部
Security ||| 安全
Improved ||| 改进
Changed ||| 变更
Refactored ||| 重构
Fixed ||| 修复
Removed ||| 移除
This page is outside the launcher and opens in your web browser: ||| 此页面位于启动器之外，将在你的浏览器中打开：
Open it? ||| 要打开吗？
Open in browser ||| 在浏览器中打开
Unverified download ||| 未经校验的下载
That .exe is a 32-bit program, not the game. In Settings, select game_scarlett_master.exe inside the Game Folder. ||| 该 .exe 是 32 位程序，不是游戏。请在设置中选择游戏文件夹内的 game_scarlett_master.exe。
Game Exe is the launcher or a runner, not the game. In Settings, select the game's own .exe (usually game_scarlett_master.exe). ||| 游戏可执行文件是启动器或某个运行器，而不是游戏。请在设置中选择游戏本身的 .exe（通常是 game_scarlett_master.exe）。
The runner does not recognise this game file ||| 运行器无法识别此游戏文件
In Settings, set Game Exe to game_scarlett_master.exe from your own game dump. A patched or modded exe, a different game version, or the launcher's own exe will not work. If it is the right file, update the runner's source and build it again. ||| 请在设置中将游戏可执行文件设为你自己游戏副本中的 game_scarlett_master.exe。打过补丁或装有模组的 exe、其他版本的游戏或启动器自身的 exe 都无法使用。如果文件没有问题，请更新运行器的源码并重新构建。
The game ran on the wrong graphics card or out of video memory ||| 游戏运行在了错误的显卡上，或显存不足
Replacement shaders are missing ||| 缺少替换着色器
The runner's files are incomplete. Install it again, or build it again, and keep the shader-replace folder next to its exe. ||| 运行器的文件不完整。请重新安装或重新构建，并确保 shader-replace 文件夹与其 exe 位于同一目录。
This graphics card or driver is not supported ||| 此显卡或驱动不受支持
The Direct3D runtime is too old ||| Direct3D 运行时版本过旧
The graphics driver reset (device removed) ||| 显卡驱动已重置（设备已移除）
NVIDIA: raise the driver's shader heap (Vodka: Runtime, then NVIDIA profile; LarpCity: Game Settings, Shader Heap). Use Series S on cards with 12 GB or less, update the graphics driver, and remove overclocks and undervolts. ||| NVIDIA：请调大驱动的着色器堆（Vodka：运行时，然后是 NVIDIA 配置文件；LarpCity：游戏设置，着色器堆）。显存为 12 GB 或更小的显卡请使用 Series S，更新显卡驱动，并取消超频和降压设置。
The AMD graphics driver crashed ||| AMD 显卡驱动已崩溃
Update the AMD driver and the runner, then delete the runner's shader cache (Settings, Storage) and start again. ||| 请更新 AMD 驱动和运行器，然后删除运行器的着色器缓存（设置，存储），并重新启动。
The game crashed (access violation) ||| 游戏已崩溃（访问冲突）
Update the runner, turn off mods, remove CPU and graphics overclocks, and try Series S. If it keeps happening, send the runner's crashes.log to the runner's project. ||| 请更新运行器，关闭模组，取消 CPU 和显卡的超频，并尝试 Series S。如果问题仍然存在，请将运行器的 crashes.log 发送给该运行器的项目。
This processor is missing an instruction the runner uses ||| 此处理器缺少运行器所需的一条指令
The CPU needs AVX2. If you built the runner yourself, clear any RUSTFLAGS target-cpu=native setting and build it again. ||| CPU 需要支持 AVX2。如果你是自己构建的运行器，请清除所有 RUSTFLAGS target-cpu=native 设置，然后重新构建。
Installed {0} to {1}. ||| 已将 {0} 安装到 {1}。
Removed from {0}. ||| 已从 {0} 中移除。
No {0} in {1}. ||| {1} 中没有 {0}。
Delete FasterMP from {0}? ||| 从 {0} 中删除 FasterMP？
Delete VarIable Weather Everywhere from {0}? Its VarIableWeather.ini settings are deleted too. ||| 从 {0} 中删除 VarIable Weather Everywhere？其 VarIableWeather.ini 设置也会被删除。
New Setup: {0} ||| 新配置：{0}
Runner: {0}. Check Update, then Play Series S or Series X. ||| 运行器：{0}。请检查更新，然后运行 Series S 或 Series X。
Install latest release ({0}) ||| 安装最新版本（{0}）
Reinstall latest release ({0}) ||| 重新安装最新版本（{0}）
Release {0} is installed, but Launch Game starts the build from source. Install a release to use it again. ||| 已安装发行版 {0}，但“启动游戏”会启动从源码构建的版本。请重新安装一个发行版以再次使用它。
Choose a {0} release to download: ||| 选择要下载的 {0} 版本：
{n0} of {n1} ||| {n0} / {n1}
{n0} of {n1} components ||| {n1} 个组件中的 {n0} 个
Use Pre-Settings ||| 使用预设
Sets the runtime files, Ultimate Edition, launch options and game settings for an AMD or NVIDIA card. ||| 根据 AMD 或 NVIDIA 显卡设置运行时文件、Ultimate Edition、启动选项和游戏设置。
The newest release whose tag starts with v. ||| 标签以 v 开头的最新版本。
Pick any release whose tag starts with v, from the list. ||| 从列表中选择任意一个标签以 v 开头的版本。
The game's F10 menu: picture, upscaling, latency, ray tracing and the rest. ||| 游戏的 F10 菜单：画面、超分辨率、延迟、光线追踪及其他设置。
Hide this notice ||| 隐藏此提示
Found automatically: %LOCALAPPDATA%\larp-more-better\data\<TITLE_ID>\saves. The folder cannot be changed here. ||| 自动找到：%LOCALAPPDATA%\larp-more-better\data\<TITLE_ID>\saves。此文件夹无法在此处更改。
Larp More Better Save folder ||| Larp More Better 存档文件夹
Installs worldsmith.dll into the runners you choose: Darner, VIctory - Bogdy, Vodka, Vodka-RDNA, Community CNF-Larp and Larp-AMD. Original CNF is not included. Note: For Vodka and Vodka-RDNA, the mod only loads when started from AmericasLauncher. ||| 将 worldsmith.dll 安装到你选择的运行器中：Darner、VIctory - Bogdy、Vodka、Vodka-RDNA、Community CNF-Larp 和 Larp-AMD。不包括 Original CNF。注意：对于 Vodka 和 Vodka-RDNA，该模组仅在从 AmericasLauncher 启动时加载。
Trading mod ||| 交易模组
This About section explains what Leonida Exchange is and what its buttons do. It is a trading mod for the game; Install adds it to the runner you choose, Update moves installed copies to the newest release, and Delete removes it again. GitHub opens the project page with its source, release notes and bug reports, so you can read what the mod changes before you install it. ||| 此“关于”部分介绍 Leonida Exchange 是什么以及它的各个按钮的功能。它是游戏的一个交易模组：“安装”会将其添加到你选择的运行器，“更新”会将已安装的副本升级到最新版本，“删除”会将其移除。GitHub 会打开项目页面，其中包含源码、更新日志和问题报告，你可以在安装前了解该模组的改动。
Installs Leonida Exchange 1.1.0 (VISE 0.6.0) into the runner you choose: Vodka, Vodka-RDNA, Project-Kovak, VIctory - Bogdy, Larpcity (Community) or Larp-AMD. Needs game build 1.0.2.1. The author's compatibility list does not include VIctory - Bogdy, so it is not tested there. Close the game before you install or delete. ||| 将 Leonida Exchange 1.1.0（VISE 0.6.0）安装到你选择的运行器中：Vodka、Vodka-RDNA、Project-Kovak、VIctory - Bogdy、Larpcity (Community) 或 Larp-AMD。需要游戏版本 1.0.2.1。作者的兼容性列表不包括 VIctory - Bogdy，因此未在该运行器上测试。安装或删除前请关闭游戏。
Delete removes only the files the launcher installed and restores the files it replaced. Your saves and LeonidaExchange.history are kept. ||| “删除”只会移除启动器安装的文件，并恢复被它替换的文件。你的存档和 LeonidaExchange.history 会保留。
Truekeys does not work in some missions and may prevent you from completing them. Mod makers are working on these issues. ||| Truekeys 在某些任务中无法使用，可能导致你无法完成这些任务。模组作者正在解决这些问题。
Menyoo may trigger a virus warning as a false positive. If you cannot download it, try another mod. Mod makers are working on this issue. ||| Menyoo 可能会触发病毒误报。如果无法下载，请尝试其他模组。模组作者正在解决此问题。
Add a mod: a zip, a .dll or a .asi ||| 添加模组：zip、.dll 或 .asi 文件
VIctory - Bogdy Mods Folder ||| VIctory - Bogdy 模组文件夹
A zip keeps its own layout: a mods folder inside it goes here, anything else goes beside victory-amd.exe. A .dll goes here, a .asi goes beside the game. The data folder is never written by a mod. ||| zip 会保留其自身的目录结构：其中的 mods 文件夹会被放到这里，其他内容则放到 victory-amd.exe 旁边。.dll 放到这里，.asi 放到游戏旁边。data 文件夹永远不会被模组写入。
Launcher settings ||| 启动器设置
The version you have, when the launcher looks for a new one, where the game is, and the launch options of each runner. ||| 你当前的版本、启动器何时检查新版本、游戏的位置，以及每个运行器的启动选项。
When on, the launcher opens filling the screen every time it starts. Turn it off to open it in a normal window. ||| 开启后，启动器每次启动时都会全屏打开。关闭后则以普通窗口打开。
# Text added since v3.4.8: the Mods page groups, the Shortcut button, the build commit,
# and the messages of PandaMart, ViceX, x3GPS and Larp More Better.
Shortcut ||| 快捷方式
Create a Desktop or Start menu shortcut that starts the game with this runner. ||| 创建一个桌面或开始菜单快捷方式，用于通过此运行器启动游戏。
Create a Desktop or Start menu shortcut that starts the game with this CNF version and console. ||| 创建一个桌面或开始菜单快捷方式，用于通过此 CNF 版本和主机类型启动游戏。
Trainers ||| Trainer
Game Extension and Fix ||| 游戏扩展与修复
World Smith Trainer VI adds a trainer menu with options you switch on from inside the game. Installs worldsmith.dll ||| World Smith Trainer VI 会添加一个 Trainer 菜单，其中的选项可以在游戏内开启。会安装 worldsmith.dll
Works with: {0} ||| 适用于：{0}
Leonida Exchange is a trading mod for the game. Install adds it to the runner you choose, Update moves installed copies to the newest release, and Delete removes it again. GitHub opens the project page with its source, release notes and bug reports. ||| Leonida Exchange 是游戏的一个交易模组。“安装”会将其添加到你选择的运行器，“更新”会将已安装的副本升级到最新版本，“删除”会将其移除。GitHub 会打开项目页面，其中包含源码、更新日志和问题报告。
Shop mod ||| 商店模组
PandaMart adds a shop to VODKA's story mode. Its phone app sells cars, homes, businesses, boats and furniture from the Pandakea catalog. It works offline, in story mode only. ||| PandaMart 为 VODKA 的故事模式添加了一家商店。它的手机应用出售 Pandakea 目录中的汽车、住宅、企业、船只和家具。可离线使用，仅限故事模式。
Trainer and Online Co-Op menu for DirectX 12 runners. Spawn vehicles and characters, change player and world options, and play together online in co-op sessions. Install asks which runner it is for. ||| 适用于 DirectX 12 运行器的 Trainer 和在线合作菜单。生成载具和角色，更改玩家和世界选项，并在合作会话中一起在线游玩。安装时会询问用于哪个运行器。
Character editor: change your character's looks in the game, such as body, face and outfit. Install asks which runner it is for. ||| 角色编辑器：在游戏中更改角色的外观，例如体型、面部和服装。安装时会询问用于哪个运行器。
Mods for VIctory and the larp runners ||| 适用于 VIctory 和 larp 运行器的模组
Remove the ViceX files (only the ones ViceX added) ||| 移除 ViceX 文件（仅限 ViceX 添加的文件）
ViceX is a mod pack from the DracoZs/ViceX project. Install copies its mods folder into the runner you choose: Vodka, Vodka-RDNA, Larpcity or Darner. Check for updates compares your copy with the newest vX.Y.Z release, and the trash button removes only the files the launcher copied. Key: F4. ||| ViceX 是来自 DracoZs/ViceX 项目的一个模组合集。“安装”会将其 mods 文件夹复制到你选择的运行器中：Vodka、Vodka-RDNA、Larpcity 或 Darner。“检查更新”会将你的副本与最新的 vX.Y.Z 版本比较，垃圾桶按钮只会移除启动器复制过来的文件。按键：F4。
In-game GPS routing and minimap zoom ||| 游戏内 GPS 路线规划与小地图缩放
Remove x3GPS.dll (only the copy the launcher made) ||| 移除 x3GPS.dll（仅限启动器创建的那份副本）
x3GPS improves the in-game GPS. Its route takes sensible roads, including wrong-way roads, and heads for the better side of the pin. It plans by shortest distance rather than quickest, and lets you set the minimap zoom. Key: Home opens and closes its menu. Works on game build 1.0.2.1 only. ||| x3GPS 改进了游戏内的 GPS。它的路线会走合理的道路（包括逆行的单行道），并前往图钉更合适的一侧。它按最短距离而不是最快时间来规划路线，并允许你设置小地图缩放。按键：Home 打开和关闭其菜单。仅适用于游戏版本 1.0.2.1。
Gameplay mod for VIctory, darner and the larp runners: it changes how the game plays. Install asks which runner it is for. ||| 适用于 VIctory、darner 和 larp 运行器的游戏玩法模组：它会改变游戏的玩法。安装时会询问用于哪个运行器。
Copy ||| 复制
Build commit ||| 构建提交号
Could not determine the launcher executable path. ||| 无法确定启动器可执行文件的路径。
Choose the Desktop, the Start menu or both. ||| 请选择桌面、开始菜单，或两者都要。
Install Vodka first. PandaMart goes into the mods folder beside vodka.exe. ||| 请先安装 Vodka。PandaMart 需要放到 vodka.exe 旁边的模组文件夹中。
Close the game first, then install PandaMart. ||| 请先关闭游戏，然后再安装 PandaMart。
GitHub gave no SHA-256 digest for this PandaMart download, so it cannot be checked. Install it anyway? ||| GitHub 没有提供此 PandaMart 下载的 SHA-256 摘要，因此无法校验。仍要安装吗？
Close the game first, then remove PandaMart. ||| 请先关闭游戏，然后再移除 PandaMart。
ViceX is not installed for any runner. ||| ViceX 未为任何运行器安装。
Remove ViceX ||| 移除 ViceX
{0} is not installed yet. Install it first, then install ViceX. ||| {0} 尚未安装。请先安装它，然后再安装 ViceX。
Remove the ViceX files from {0}? ||| 移除 {0} 中的 ViceX 文件？
Only the files ViceX added are deleted. Your other mods stay. ||| 只会删除 ViceX 添加的文件。你的其他模组会保留。
x3GPS is not installed for any runner. ||| x3GPS 未为任何运行器安装。
Remove x3GPS ||| 移除 x3GPS
{0} is not installed yet. Install it first, then install x3GPS. ||| {0} 尚未安装。请先安装它，然后再安装 x3GPS。
Remove x3GPS from {0}? ||| 从 {0} 中移除 x3GPS？
Only x3GPS.dll is deleted. Your other mods stay. ||| 只会删除 x3GPS.dll。你的其他模组会保留。
Wait until LMB has finished. ||| 请等待 LMB 完成。
The game's settings file is not there yet. Run Configure and start the game once. ||| 游戏的设置文件还不存在。请先运行 Configure 并启动一次游戏。
Set your Game Folder in the launcher settings first. ||| 请先在启动器设置中设置游戏文件夹。
Install Larp More Better first. ||| 请先安装 Larp More Better。
""";
}
