using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Markup;
using System.Windows.Media;
using ComboBox = System.Windows.Controls.ComboBox;

namespace WpfApp1
{
    public partial class MainWindow
    {
        private enum UiLanguage
        {
            SimplifiedChinese,
            English,
            Japanese,
            Arabic
        }

        private static readonly IReadOnlyDictionary<string, string> EnglishUiTexts =
            new Dictionary<string, string>(StringComparer.Ordinal)
            {
                // Shell and navigation
                ["紫罗兰工具箱"] = "Violet Toolbox",
                ["主页"] = "Home",
                ["投屏"] = "Screen",
                ["刷写功能"] = "Flashing",
                ["基本刷入"] = "Basic Flash",
                ["可视刷写"] = "Visual Flash",
                ["欧加线刷"] = "OPlus Flash",
                ["EDL刷写"] = "EDL Flash",
                ["降级助手"] = "Downgrade",
                ["实用功能"] = "Tools",
                ["模块专区"] = "Modules",
                ["断点续传"] = "Downloader",
                ["文件传输"] = "Files",
                ["脱机修补"] = "Offline Patch",
                ["应用管理"] = "Apps",
                ["安卓通用"] = "Android",
                ["备份助手"] = "Backup",
                ["刷机资源"] = "Resources",
                ["下载专区"] = "Downloads",
                ["Rom专区"] = "ROMs",
                ["关于"] = "About",
                ["CMD命令行"] = "CMD",
                ["设备管理器"] = "Device Mgr",
                ["正在初始化程序环境..."] = "Initializing...",

                // Home and device information
                ["设备信息"] = "Device Information",
                ["设备状态:"] = "Status:",
                ["A/B分区:"] = "A/B slot:",
                ["连接类型:"] = "Connection:",
                ["CPU厂家:"] = "CPU vendor:",
                ["设备序列号:"] = "Serial:",
                ["CPU代号:"] = "CPU code:",
                ["设备名称:"] = "Device:",
                ["CPU名称:"] = "CPU:",
                ["设备代号:"] = "Codename:",
                ["操作系统:"] = "OS:",
                ["安卓版本:"] = "Android:",
                ["解锁状态:"] = "Unlock:",
                ["内核版本:"] = "Kernel:",
                ["构建日期:"] = "Build:",
                ["电池状态"] = "Battery",
                ["存储与内存"] = "Storage & Memory",
                ["内部存储"] = "Internal Storage",
                ["运行内存"] = "Memory",
                ["快捷重启"] = "Quick Reboot",
                ["快捷工具"] = "Quick Tools",
                ["无线调试"] = "Wireless",
                ["切换槽位"] = "Switch Slot",
                ["刷新设备"] = "Refresh",
                ["更多重启指令"] = "More Reboots",
                ["设备检测"] = "Auto Detect",
                ["工具自检"] = "Self-check",
                ["多设备"] = "Multi-device",
                ["保存设备信息"] = "Save Info",
                ["全功能使用教程"] = "Full Guide",
                ["连接指南"] = "Connection Guide",
                ["选择设备"] = "Device",
                ["已连接"] = "Connected",
                ["未连接"] = "Disconnected",
                ["正在检测中"] = "Detecting...",
                ["未检测到设备"] = "No device detected",
                ["错误"] = "Error",
                ["A槽位"] = "Slot A",
                ["B槽位"] = "Slot B",
                ["已解锁"] = "Unlocked",
                ["未解锁"] = "Locked",
                ["严格模式"] = "Enforcing",
                ["宽容模式"] = "Permissive",
                ["已关闭"] = "Disabled",
                ["单击复制"] = "Click to copy",
                ["开启后持续检测 ADB 与 Fastboot 设备"] = "Continuously detect ADB and Fastboot devices",
                ["广告位招租"] = "Advertise Here",
                ["点击打开链接"] = "Click to open link",
                ["版本信息"] = "Build Info",
                ["电池温度"] = "Battery Temp",
                ["电量"] = "Battery Level",
                ["存储空间"] = "Storage",

                // Screen mirroring
                ["屏幕操作"] = "Screen Controls",
                ["强制竖屏"] = "Portrait",
                ["强制横屏"] = "Landscape",
                ["自动旋转"] = "Auto Rotate",
                ["截屏"] = "Screenshot",
                ["按键模拟"] = "Keys",
                ["返回键"] = "Back",
                ["主页键"] = "Home",
                ["多任务"] = "Recents",
                ["锁屏"] = "Lock",
                ["音量调节"] = "Volume",
                ["音量+"] = "Volume+",
                ["音量-"] = "Volume-",
                ["静音"] = "Mute",
                ["扩展选项"] = "Options",
                ["同步剪切板"] = "Clipboard",
                ["窗口置顶"] = "On Top",
                ["屏幕常亮"] = "Stay Awake",
                ["全屏启动"] = "Fullscreen",
                ["原始角度"] = "Original",
                ["投屏窗口大小"] = "Window Size",
                ["自定义大小"] = "Custom Size",
                ["开始投屏"] = "Start",
                ["结束投屏"] = "Stop",
                ["全自动投屏"] = "Auto Mirror",
                ["虚拟按键"] = "Navigation Bar",
                ["投屏参数调节"] = "Stream Settings",
                ["屏幕清晰度"] = "Bitrate",
                ["投屏帧率："] = "Max FPS:",
                ["投屏标题调节"] = "Window Title",
                ["启动槽位"] = "Active Slot",
                ["投屏日志"] = "Mirror Log",
                ["投屏实时输出..."] = "Mirror output...",

                // Flashing and partition operations
                ["常规镜像刷入"] = "Image Flashing",
                ["请选择需要刷入的文件..."] = "Select an image...",
                ["自动重启"] = "Reboot",
                ["等待FB设备"] = "Wait FB",
                ["开始刷入"] = "Flash",
                ["Bootloader 操作"] = "Bootloader",
                ["解锁/回锁指令"] = "Unlock / Lock",
                ["执行指令"] = "Execute",
                ["小米官方线刷"] = "Xiaomi ROM",
                ["刷机包目录"] = "ROM Folder",
                ["清除数据刷机"] = "Clean All",
                ["保留数据刷机"] = "Keep Data",
                ["清除数据并回锁BL"] = "Wipe + Lock",
                ["开始线刷"] = "Flash",
                ["扩展功能"] = "Utilities",
                ["格式化设备【双清】"] = "Factory Reset",
                ["擦除谷歌锁"] = "Clear Google Lock",
                ["修复ADB异常"] = "Fix ADB",
                ["强开小米USB安全设置"] = "USB Security",
                ["ADB读一加DDR版本"] = "Read DDR",
                ["ADB强开基带调试端口"] = "Diag Port",
                ["ADB切换文件传输"] = "File Mode",
                ["欧加真OCDT分析"] = "Analyze OCDT",
                ["分区表"] = "Partitions",
                ["请输入分区名称..."] = "Search partitions...",
                ["生成XML"] = "XML",
                ["保护分区"] = "Protect",
                ["名称"] = "Name",
                ["大小"] = "Size",
                ["文件路径"] = "File",
                ["执行日志"] = "Log",
                ["刷写文件"] = "Flash File",
                ["操作"] = "Actions",
                ["刷A/B槽"] = "AB",
                ["清除数据"] = "WipeData",
                ["保留数据"] = "Keep Data",
                ["跳过CRC"] = "Skip CRC",
                ["禁用DM校验"] = "Disable DM",
                ["读分区表[开机]"] = "Read (ADB)",
                ["读分区表[FB]"] = "Read (FB)",
                ["写入分区"] = "Flash",
                ["擦除分区"] = "Erase",
                ["擦除指定分区"] = "Erase Selected",
                ["备份字库"] = "Backup NV",
                ["回读分区"] = "Read Back",
                ["备份GPT"] = "Backup GPT",
                ["停止操作"] = "Stop",
                ["等待当前分区完成后停止后续操作"] = "Stop after the current partition completes",
                ["分区名称"] = "Partition",
                ["分区大小"] = "Size",
                ["槽位管理"] = "Slots",
                ["读分区表"] = "Read Table",
                ["读版本信息"] = "Read Version",
                ["机型无误，继续刷入"] = "The model is correct; continue",

                // Files, apps, payload and downloads
                ["读取应用列表"] = "Load Apps",
                ["仅看系统应用"] = "System Apps",
                ["仅显示用户应用"] = "User Apps",
                ["包名搜索"] = "Package Search",
                ["复制包名"] = "Copy Package",
                ["查看冻结应用"] = "Frozen Apps",
                ["冻结"] = "Freeze",
                ["解冻"] = "Unfreeze",
                ["提取 APK 安装包"] = "Extract APK",
                ["清除应用数据"] = "Clear Data",
                ["卸载选中应用"] = "Uninstall",
                ["运行日志"] = "Runtime Log",
                ["来源/URL"] = "Source / URL",
                ["路径/URL"] = "Path / URL",
                ["输出路径"] = "Output Folder",
                ["保存目录"] = "Save Folder",
                ["日志"] = "Log",
                ["解包Payload"] = "Extract Payload",
                ["提取镜像"] = "Extract Images",
                ["选择目录"] = "Select Folder",
                ["打开目录"] = "Open Folder",
                ["全选"] = "Select All",
                ["✓ 全选"] = "✓ Select All",
                ["清空日志"] = "Clear Log",
                ["清空列表"] = "Clear List",
                ["并发数:"] = "Threads:",
                ["图片"] = "Photos",
                ["视频"] = "Videos",
                ["通讯录"] = "Contacts",
                ["🔄 加载图片"] = "🔄 Load Photos",
                ["💾 备份选中图片"] = "💾 Back Up Selected",
                ["📥 恢复通讯录"] = "📥 Restore Contacts",
                ["镜像下载"] = "Image Download",
                ["ROM获取"] = "ROM Download",
                ["联想查包"] = "Lenovo Package Lookup",
                ["复制下载链接"] = "Copy Download Link",
                ["修复网络异常"] = "Repair Network",
                ["快捷云提取"] = "Cloud Extraction",

                // About and common actions
                ["项目作者"] = "Author",
                ["支持开发者"] = "Support Development",
                ["感谢支持"] = "Thank You",
                ["社交媒体"] = "Social Media",
                ["技术栈与开源致谢"] = "Technology & Open-source Credits",
                ["核心开发环境"] = "Core Development Stack",
                ["赞助与支持"] = "Sponsors",
                ["品牌："] = "Brand:",
                ["系列："] = "Series:",
                ["机型："] = "Model:",
                ["版本："] = "Version:",
                ["分区："] = "Partition:",
                ["路径："] = "Path:",
                ["选择"] = "Browse",
                ["开始"] = "Start",
                ["停止"] = "Stop",
                ["关闭"] = "Close",
                ["返回"] = "Back",
                ["返回上级"] = "Back",
                ["返回主页"] = "Home",
                ["继续"] = "Continue",
                ["查询"] = "Search",
                ["搜索"] = "Search",
                ["刷新"] = "Refresh",
                ["读取信息"] = "Read Info",
                ["复制链接"] = "Copy Link",
                ["加载目录"] = "Load Folder",
                ["开始安装"] = "Install",
                ["开始查询"] = "Search",
                ["开始打包"] = "Build",
                ["开始合并"] = "Merge",
                ["开始检测设备"] = "Detect Device",
                ["开始解包"] = "Extract",
                ["开始签名"] = "Sign",
                ["开始生成"] = "Generate",
                ["开始下载"] = "Download",
                ["开始修复"] = "Repair",
                ["开始制作"] = "Create",
                ["安装APK"] = "Install APK",
                ["高级选项"] = "Options",
                ["参数调节"] = "Settings",
                ["风险提示："] = "Warning:",
                ["检测中..."] = "Detecting...",
                ["解析中..."] = "Parsing...",
                ["等待开始下载..."] = "Waiting to download...",
                ["等待用户读取分区表..."] = "Waiting for partition data...",

                // Additional labels used by the specialist tool pages
                ["开发"] = "Development",
                ["（按加入时间排序）"] = "(by join date)",
                ["（查询的刷机包均为最新版）"] = "(latest packages only)",
                ["（可选）"] = "(optional)",
                ["（默认当前用户桌面）"] = "(desktop by default)",
                ["（默认即可）"] = "(default recommended)",
                ["【第一步】下载降级助手 APK"] = "Step 1: Download Assistant APK",
                ["【第二步】查询降级包"] = "Step 2: Find Downgrade Package",
                ["【第三步】下载并推送"] = "Step 3: Download and Push",
                ["安装到 Recovery"] = "Install to Recovery",
                ["安卓版本"] = "Android Version",
                ["安卓通用卡刷转线刷"] = "Android OTA to Fastboot ROM",
                ["安卓通用AK3"] = "Android AK3",
                ["版本"] = "Version",
                ["版本信息:"] = "Version:",
                ["包名"] = "Package Name",
                ["保护基带分区和数据分区不被写入"] = "Protect modem and data partitions",
                ["保护基带指纹"] = "Protect LUN5",
                ["保护数据"] = "Protect Data",
                ["保留强制加密"] = "Keep Forced Encryption",
                ["备份基带指纹"] = "Backup NV",
                ["本地降级包"] = "Local Downgrade Package",
                ["常规脱机修补模式"] = "Standard Offline Patching",
                ["初始下载链接"] = "Original Download Link",
                ["传出文件到电脑"] = "Pull File to PC",
                ["传入文件到"] = "Push File to",
                ["串口"] = "COM Port",
                ["春秋检测"] = "Chunqiu Checker",
                ["存储器"] = "Storage Device",
                ["搭配KernelSU"] = "Use with KernelSU",
                ["冻结更新"] = "Freeze Updates",
                ["额外安装LSP"] = "Install LSP Too",
                ["发送引导"] = "Send Firehose",
                ["引导文件"] = "Firehose",
                ["云端引导"] = "Cloud",
                ["自动格式化"] = "WipeData",
                ["EDL重启"] = "EDL Reboot",
                ["非链式"] = "Non-chained",
                ["分段文件："] = "Split File:",
                ["分区表校验（实验性功能）："] = "Check GPT (Beta):",
                ["分析"] = "Analyze",
                ["分析 vbmeta"] = "Analyze vbmeta",
                ["高通"] = "Qualcomm",
                ["高通工具箱"] = "Qualcomm Tools",
                ["高通修复FastbootD关键分区"] = "Qualcomm FastbootD Repair",
                ["格式化LUN"] = "Format LUN",
                ["根目录"] = "Root Directory",
                ["官方下载器"] = "Official Downloader",
                ["管理器安装包"] = "Manager APK",
                ["管理器并安装"] = "Manager and Install",
                ["过滤多余xml"] = "Filter Extra XML",
                ["合并散包super"] = "Build super from Images",
                ["合并OFP分段Super"] = "Merge Split OFP super",
                ["恢复出厂设置"] = "Factory Reset",
                ["恢复更新"] = "Restore Updates",
                ["机型"] = "Model",
                ["加载位置："] = "Loaded From:",
                ["加载云端引导..."] = "Loading Cloud Boot Image...",
                ["架构"] = "Architecture",
                ["建议线刷后"] = "Recommended after Flashing",
                ["降级包保存目录"] = "Download Folder",
                ["降级助手 APK"] = "Downgrade Assistant APK",
                ["解包"] = "Extract",
                ["解包后的文件夹"] = "Extracted Folder",
                ["解包OFP"] = "Extract OFP",
                ["解包OPS"] = "Extract OPS",
                ["解决安卓15无法安装应用"] = "Fix Android 15 App Installation",
                ["解锁状态"] = "Unlock Status",
                ["仅在开机模式下可用（需ROOT）"] = "Booted Mode Only (ROOT Required)",
                ["仅FBD"] = "FBD",
                ["镜像"] = "Image",
                ["镜像目录："] = "Image Folder:",
                ["开机状态下读取（需ROOT）"] = "Read While Booted (ROOT Required)",
                ["开启"] = "Enable",
                ["开始隐藏"] = "Hide",
                ["可用降级版本"] = "Available Downgrade Versions",
                ["控制与恢复"] = "Control and Restore",
                ["块"] = "Blocks",
                ["快捷安装"] = "Quick Install",
                ["快捷操作"] = "Quick Actions",
                ["类型："] = "Type:",
                ["联发科"] = "MediaTek",
                ["联发科修复FastbootD关键分区"] = "MediaTek FastbootD Repair",
                ["联想"] = "Lenovo",
                ["链式"] = "Chained",
                ["路径"] = "Path",
                ["魅族"] = "Meizu",
                ["密钥认证"] = "Key Authentication",
                ["鸣谢"] = "Credits",
                ["鸣谢以下成员对代码的贡献"] = "Code Contributors",
                ["模块安装"] = "Module Installation",
                ["模式"] = "Mode",
                ["目标分区"] = "Target Partition",
                ["欧加通用AK3"] = "OPlus AK3",
                ["欧加真"] = "OPlus/Realme",
                ["排除绑定指纹和基带的关键分区"] = "Exclude fingerprint/modem partitions",
                ["排除敏感文件"] = "Exclude Sensitive Files",
                ["排除无关多余"] = "Exclude Unrelated Files",
                ["品牌"] = "Brand",
                ["平台:"] = "Platform:",
                ["启动 NDM 下载器"] = "Open NDM Downloader",
                ["启动NEKO下载器"] = "Open NEKO Downloader",
                ["起始扇区"] = "Start Sector",
                ["前后端开发 & 核心架构"] = "Full-stack Development & Architecture",
                ["强开基带调试端口"] = "Diag Port",
                ["强开OEM"] = "Open OEM",
                ["AB通刷"] = "AB",
                ["强力线刷"] = "ForceFlash",
                ["强制 rootfs"] = "Force rootfs",
                ["切换"] = "Switch",
                ["切换A槽"] = "Switch SlotA",
                ["清理残留文件"] = "Clean Residual Files",
                ["请选择快捷提取方案 ↓"] = "Choose an Extraction Method ↓",
                ["请选择一个解压好的刷机包文件..."] = "Select an extracted firmware file...",
                ["请选择隐藏环境资源包7z文件"] = "Select the environment resource 7z file",
                ["区域"] = "Region",
                ["取消"] = "Cancel",
                ["全量包"] = "Full Package",
                ["全量包模式"] = "Full ROM",
                ["软件名称"] = "Software Name",
                ["散包路径："] = "Image Folder:",
                ["删除"] = "Delete",
                ["设备"] = "Device",
                ["设备报告"] = "Device Report",
                ["设备代号"] = "Codename",
                ["设备名称"] = "Device Name",
                ["设备序列号"] = "Serial Number",
                ["生成 OCDT"] = "Generate OCDT",
                ["生成TXT线刷脚本"] = "Generate TXT Flash Script",
                ["实用软件"] = "Useful Software",
                ["使用"] = "Use",
                ["使用建议"] = "Recommendations",
                ["使用新链接继续"] = "Continue with New Link",
                ["手动选择模块文件"] = "Select Module",
                ["售后包"] = "Service Package",
                ["售后包模式"] = "Service ROM",
                ["刷机驱动"] = "USB Drivers",
                ["刷写模式"] = "Flash Mode",
                ["刷写模式："] = "Flash Mode:",
                ["刷写设置"] = "Flash Settings",
                ["刷新目录"] = "Refresh Folder",
                ["双击选择存放路径"] = "Double-click to browse",
                ["搜索分区名称"] = "Search Partitions",
                ["锁定BL"] = "Lock",
                ["特别鸣谢开源项目（名称按A~Z排序）"] = "Open-source Credits (A-Z)",
                ["提取分区"] = "Extract Partition",
                ["提取或写入"] = "Extract or Flash",
                ["添加救砖模块"] = "Add Recovery Module",
                ["停止当前页面正在执行的操作"] = "Stop",
                ["停止检测设备"] = "Stop Detection",
                ["推送卡刷包"] = "Push OTA Package",
                ["脱机修补 & 全自动ROOT"] = "Offline Patching & Automatic ROOT",
                ["网络调试端口："] = "Wireless Debugging Port:",
                ["微信"] = "WeChat",
                ["文件"] = "File",
                ["文件存放"] = "File Storage",
                ["文件大小"] = "File Size",
                ["文件选择"] = "File Selection",
                ["系列"] = "Series",
                ["系统"] = "System",
                ["下载错误"] = "Download Error",
                ["下载配置"] = "Download Settings",
                ["下载隐藏环境资源包V7.0"] = "Download Environment Resources V7.0",
                ["显示"] = "Show",
                ["线程数"] = "Threads",
                ["线刷"] = "Fastboot Flash",
                ["相册目录"] = "Photo Folder",
                ["项目号"] = "Project ID",
                ["项目号填入到此处点击生成."] = "Enter the project ID, then click Generate.",
                ["写入GPT"] = "Write GPT",
                ["新版本AOSP签名"] = "New AOSP Signature",
                ["新的动态链接"] = "New Dynamic Link",
                ["新建文件"] = "New File",
                ["新建文件夹"] = "New Folder",
                ["信息"] = "Information",
                ["修补"] = "Patch",
                ["修补 vbmeta 标志"] = "Patch vbmeta Flags",
                ["修补方案"] = "Patch Method",
                ["修补模式"] = "Patch Mode",
                ["修补日志"] = "Patch Log",
                ["修复FastbootD"] = "Fix FBD",
                ["修复Super真死"] = "Fix Super",

                // Runtime status strings produced by code rather than by the XAML.
                ["等待设备连接..."] = "Waiting for device...",
                ["等待设备连接稳定..."] = "Waiting for a stable connection...",
                ["支持自动过滤模块文件，排除无关多余文件"] = "Module files are filtered automatically; unrelated files are excluded.",
                ["检测失败"] = "Detection failed"
            };

        // Japanese UI texts. The keys are the Simplified Chinese source strings, so this table
        // stays in sync with EnglishUiTexts and can be extended the same way.
        private static readonly IReadOnlyDictionary<string, string> JapaneseUiTexts =
            new Dictionary<string, string>(StringComparer.Ordinal)
            {
                // Shell and navigation
                ["紫罗兰工具箱"] = "紫羅蘭ツールボックス",
                ["主页"] = "ホーム",
                ["投屏"] = "画面ミラーリング",
                ["刷写功能"] = "フラッシュ",
                ["基本刷入"] = "基本フラッシュ",
                ["可视刷写"] = "ビジュアルフラッシュ",
                ["欧加线刷"] = "OPPO / OnePlus",
                ["EDL刷写"] = "EDL フラッシュ",
                ["降级助手"] = "ダウングレード支援",
                ["实用功能"] = "ツール",
                ["模块专区"] = "モジュール",
                ["断点续传"] = "レジュームダウンロード",
                ["文件传输"] = "ファイル転送",
                ["脱机修补"] = "オフラインパッチ",
                ["应用管理"] = "アプリ管理",
                ["安卓通用"] = "Android 共通ツール",
                ["备份助手"] = "バックアップ",
                ["刷机资源"] = "フラッシュリソース",
                ["下载专区"] = "ダウンロード",
                ["Rom专区"] = "ROM センター",
                ["关于"] = "このアプリについて",
                ["CMD命令行"] = "CMD",
                ["设备管理器"] = "デバイスマネージャー",
                ["正在初始化程序环境..."] = "初期化中...",

                // Home and device information
                ["设备信息"] = "端末情報",
                ["设备状态:"] = "状態:",
                ["A/B分区:"] = "A/B スロット:",
                ["连接类型:"] = "接続:",
                ["CPU厂家:"] = "CPU ベンダー:",
                ["设备序列号:"] = "シリアル:",
                ["CPU代号:"] = "CPU コード:",
                ["设备名称:"] = "端末名:",
                ["CPU名称:"] = "CPU:",
                ["设备代号:"] = "コードネーム:",
                ["操作系统:"] = "OS:",
                ["安卓版本:"] = "Android:",
                ["解锁状态:"] = "ロック状態:",
                ["内核版本:"] = "カーネル:",
                ["构建日期:"] = "ビルド日時:",
                ["电池状态"] = "バッテリー",
                ["存储与内存"] = "ストレージとメモリ",
                ["内部存储"] = "内部ストレージ",
                ["运行内存"] = "メモリ",
                ["快捷重启"] = "クイック再起動",
                ["快捷工具"] = "クイックツール",
                ["无线调试"] = "ワイヤレスデバッグ",
                ["切换槽位"] = "スロット切替",
                ["刷新设备"] = "更新",
                ["更多重启指令"] = "その他の再起動",
                ["设备检测"] = "自動検出",
                ["工具自检"] = "セルフチェック",
                ["多设备"] = "マルチデバイス",
                ["保存设备信息"] = "情報を保存",
                ["全功能使用教程"] = "使い方ガイド",
                ["连接指南"] = "接続ガイド",
                ["选择设备"] = "デバイス",
                ["已连接"] = "接続済み",
                ["未连接"] = "未接続",
                ["正在检测中"] = "検出中...",
                ["未检测到设备"] = "デバイスが見つかりません",
                ["错误"] = "エラー",
                ["A槽位"] = "スロット A",
                ["B槽位"] = "スロット B",
                ["已解锁"] = "解除済み",
                ["未解锁"] = "ロック中",
                ["严格模式"] = "Enforcing",
                ["宽容模式"] = "Permissive",
                ["已关闭"] = "無効",
                ["单击复制"] = "クリックでコピー",
                ["开启后持续检测 ADB 与 Fastboot 设备"] = "ADB と Fastboot デバイスを常時検出します",
                ["广告位招租"] = "広告掲載募集中",
                ["点击打开链接"] = "クリックでリンクを開く",
                ["版本信息"] = "ビルド情報",
                ["电池温度"] = "バッテリー温度",
                ["电量"] = "バッテリー残量",
                ["存储空间"] = "ストレージ",

                // Screen mirroring
                ["屏幕操作"] = "画面操作",
                ["强制竖屏"] = "縦画面",
                ["强制横屏"] = "横画面",
                ["自动旋转"] = "自動回転",
                ["截屏"] = "スクリーンショット",
                ["按键模拟"] = "キー操作",
                ["返回键"] = "戻る",
                ["主页键"] = "ホーム",
                ["多任务"] = "タスク",
                ["锁屏"] = "ロック",
                ["音量调节"] = "音量",
                ["音量+"] = "音量+",
                ["音量-"] = "音量-",
                ["静音"] = "ミュート",
                ["扩展选项"] = "オプション",
                ["同步剪切板"] = "クリップボード同期",
                ["窗口置顶"] = "最前面",
                ["屏幕常亮"] = "常時点灯",
                ["全屏启动"] = "全画面で起動",
                ["原始角度"] = "元の角度",
                ["投屏窗口大小"] = "ウィンドウサイズ",
                ["自定义大小"] = "カスタムサイズ",
                ["开始投屏"] = "開始",
                ["结束投屏"] = "停止",
                ["全自动投屏"] = "自動ミラーリング",
                ["虚拟按键"] = "ナビゲーションバー",
                ["投屏参数调节"] = "ミラーリング設定",
                ["屏幕清晰度"] = "ビットレート",
                ["投屏帧率："] = "最大 FPS:",
                ["投屏标题调节"] = "ウィンドウタイトル",
                ["启动槽位"] = "起動スロット",
                ["投屏日志"] = "ミラーリングログ",
                ["投屏实时输出..."] = "ミラーリング出力...",

                // Flashing and partition operations
                ["常规镜像刷入"] = "イメージ書き込み",
                ["请选择需要刷入的文件..."] = "イメージを選択...",
                ["自动重启"] = "自動再起動",
                ["等待FB设备"] = "FB 待機",
                ["开始刷入"] = "書き込み",
                ["Bootloader 操作"] = "Bootloader",
                ["解锁/回锁指令"] = "ロック解除 / 再ロック",
                ["执行指令"] = "実行",
                ["小米官方线刷"] = "Xiaomi 公式フラッシュ",
                ["刷机包目录"] = "ROM フォルダ",
                ["清除数据刷机"] = "データ消去してフラッシュ",
                ["保留数据刷机"] = "データ保持してフラッシュ",
                ["清除数据并回锁BL"] = "消去 + 再ロック",
                ["开始线刷"] = "書き込み",
                ["扩展功能"] = "ユーティリティ",
                ["格式化设备【双清】"] = "初期化",
                ["擦除谷歌锁"] = "Google ロック解除",
                ["修复ADB异常"] = "ADB 修復",
                ["强开小米USB安全设置"] = "USB セキュリティ",
                ["ADB读一加DDR版本"] = "DDR 読み取り",
                ["ADB强开基带调试端口"] = "Diag ポート",
                ["ADB切换文件传输"] = "ファイルモード",
                ["欧加真OCDT分析"] = "OCDT 解析",
                ["分区表"] = "パーティション表",
                ["请输入分区名称..."] = "パーティション検索...",
                ["生成XML"] = "XML 生成",
                ["保护分区"] = "保護",
                ["名称"] = "名前",
                ["大小"] = "サイズ",
                ["文件路径"] = "ファイルパス",
                ["执行日志"] = "ログ",
                ["刷写文件"] = "書き込みファイル",
                ["操作"] = "操作",
                ["刷A/B槽"] = "A/B 両スロット",
                ["清除数据"] = "データ消去",
                ["保留数据"] = "データ保持",
                ["跳过CRC"] = "CRC スキップ",
                ["禁用DM校验"] = "DM 検証を無効化",
                ["读分区表[开机]"] = "読取 (ADB)",
                ["读分区表[FB]"] = "読取 (FB)",
                ["写入分区"] = "書き込み",
                ["擦除分区"] = "消去",
                ["擦除指定分区"] = "選択を消去",
                ["备份字库"] = "全パーティションをバックアップ",
                ["回读分区"] = "読み戻し",
                ["备份GPT"] = "GPT バックアップ",
                ["停止操作"] = "停止",
                ["等待当前分区完成后停止后续操作"] = "現在のパーティション完了後に停止します",
                ["分区名称"] = "パーティション",
                ["分区大小"] = "サイズ",
                ["槽位管理"] = "スロット",
                ["读分区表"] = "パーティション表を読取",
                ["读版本信息"] = "バージョン読取",
                ["机型无误，继续刷入"] = "機種は一致しています。続行します",

                // Files, apps, payload and downloads
                ["读取应用列表"] = "アプリ一覧",
                ["仅看系统应用"] = "システムアプリ",
                ["仅显示用户应用"] = "ユーザーアプリ",
                ["包名搜索"] = "パッケージ検索",
                ["复制包名"] = "パッケージ名をコピー",
                ["查看冻结应用"] = "凍結アプリ",
                ["冻结"] = "凍結",
                ["解冻"] = "凍結解除",
                ["提取 APK 安装包"] = "APK 抽出",
                ["清除应用数据"] = "データ消去",
                ["卸载选中应用"] = "アンインストール",
                ["运行日志"] = "実行ログ",
                ["来源/URL"] = "取得元 / URL",
                ["路径/URL"] = "パス / URL",
                ["输出路径"] = "出力先",
                ["保存目录"] = "保存先",
                ["日志"] = "ログ",
                ["解包Payload"] = "Payload 展開",
                ["提取镜像"] = "イメージ抽出",
                ["选择目录"] = "フォルダ選択",
                ["打开目录"] = "フォルダを開く",
                ["全选"] = "すべて選択",
                ["✓ 全选"] = "✓ すべて選択",
                ["清空日志"] = "ログを消去",
                ["清空列表"] = "リストを消去",
                ["并发数:"] = "スレッド数:",
                ["图片"] = "写真",
                ["视频"] = "動画",
                ["通讯录"] = "連絡先",
                ["🔄 加载图片"] = "🔄 写真を読み込む",
                ["💾 备份选中图片"] = "💾 選択をバックアップ",
                ["📥 恢复通讯录"] = "📥 連絡先を復元",
                ["镜像下载"] = "イメージ取得",
                ["ROM获取"] = "ROM 取得",
                ["联想查包"] = "Lenovo パッケージ検索",
                ["复制下载链接"] = "リンクをコピー",
                ["修复网络异常"] = "ネットワーク修復",
                ["快捷云提取"] = "クラウド抽出",

                // About and common actions
                ["项目作者"] = "作者",
                ["支持开发者"] = "開発を支援",
                ["感谢支持"] = "ありがとうございます",
                ["社交媒体"] = "SNS",
                ["技术栈与开源致谢"] = "技術スタックと OSS クレジット",
                ["核心开发环境"] = "開発環境",
                ["赞助与支持"] = "スポンサー",
                ["品牌："] = "ブランド:",
                ["系列："] = "シリーズ:",
                ["机型："] = "機種:",
                ["版本："] = "バージョン:",
                ["分区："] = "パーティション:",
                ["路径："] = "パス:",
                ["选择"] = "参照",
                ["开始"] = "開始",
                ["停止"] = "停止",
                ["关闭"] = "閉じる",
                ["返回"] = "戻る",
                ["返回上级"] = "上の階層へ",
                ["返回主页"] = "ホーム",
                ["继续"] = "続行",
                ["查询"] = "検索",
                ["搜索"] = "検索",
                ["刷新"] = "更新",
                ["读取信息"] = "情報を読み取る",
                ["复制链接"] = "リンクをコピー",
                ["加载目录"] = "フォルダを読み込む",
                ["开始安装"] = "インストール",
                ["开始查询"] = "検索",
                ["开始打包"] = "作成",
                ["开始合并"] = "結合",
                ["开始检测设备"] = "デバイス検出",
                ["开始解包"] = "展開",
                ["开始签名"] = "署名",
                ["开始生成"] = "生成",
                ["开始下载"] = "ダウンロード",
                ["开始修复"] = "修復",
                ["开始制作"] = "作成",
                ["安装APK"] = "APK をインストール",
                ["高级选项"] = "詳細設定",
                ["参数调节"] = "設定",
                ["风险提示："] = "リスクについて:",
                ["检测中..."] = "検出中...",
                ["解析中..."] = "解析中...",
                ["等待开始下载..."] = "ダウンロード待機中...",
                ["等待用户读取分区表..."] = "パーティション情報の読み取りを待機中...",

                // Additional labels used by the specialist tool pages
                ["开发"] = "開発",
                ["（按加入时间排序）"] = "（参加順）",
                ["（查询的刷机包均为最新版）"] = "（最新版のみ）",
                ["（可选）"] = "（任意）",
                ["（默认当前用户桌面）"] = "（既定ではデスクトップ）",
                ["（默认即可）"] = "（既定のままで可）",
                ["【第一步】下载降级助手 APK"] = "手順 1: ダウングレード支援 APK を取得",
                ["【第二步】查询降级包"] = "手順 2: ダウングレードパッケージを検索",
                ["【第三步】下载并推送"] = "手順 3: 取得して転送",
                ["安装到 Recovery"] = "Recovery へインストール",
                ["安卓版本"] = "Android バージョン",
                ["安卓通用卡刷转线刷"] = "Android OTA から Fastboot ROM へ",
                ["安卓通用AK3"] = "Android AK3",
                ["版本"] = "バージョン",
                ["版本信息:"] = "バージョン:",
                ["包名"] = "パッケージ名",
                ["保护基带分区和数据分区不被写入"] = "モデムとデータのパーティションを保護します",
                ["保护基带指纹"] = "LUN5 を保護",
                ["保护数据"] = "データを保護",
                ["保留强制加密"] = "強制暗号化を維持",
                ["备份基带指纹"] = "NV バックアップ",
                ["本地降级包"] = "ローカルパッケージ",
                ["常规脱机修补模式"] = "通常のオフラインパッチ",
                ["初始下载链接"] = "元のダウンロードリンク",
                ["传出文件到电脑"] = "PC へファイルを取得",
                ["传入文件到"] = "ファイル転送先：",
                ["串口"] = "COM ポート",
                ["春秋检测"] = "春秋检测",
                ["存储器"] = "ストレージデバイス",
                ["搭配KernelSU"] = "KernelSU と併用",
                ["冻结更新"] = "更新を凍結",
                ["额外安装LSP"] = "LSP もインストール",
                ["发送引导"] = "Firehose を送信",
                ["引导文件"] = "Firehose",
                ["云端引导"] = "クラウド",
                ["自动格式化"] = "自動フォーマット",
                ["EDL重启"] = "EDL 再起動",
                ["非链式"] = "非チェーン",
                ["分段文件："] = "分割ファイル:",
                ["分区表校验（实验性功能）："] = "GPT 検証 (ベータ):",
                ["分析"] = "解析",
                ["分析 vbmeta"] = "vbmeta を解析",
                ["高通"] = "Qualcomm",
                ["高通工具箱"] = "Qualcomm ツール",
                ["高通修复FastbootD关键分区"] = "Qualcomm FastbootD 修復",
                ["格式化LUN"] = "LUN フォーマット",
                ["根目录"] = "ルートディレクトリ",
                ["官方下载器"] = "公式ダウンローダー",
                ["管理器安装包"] = "マネージャー APK",
                ["管理器并安装"] = "マネージャーをインストール",
                ["过滤多余xml"] = "不要な XML を除外",
                ["合并散包super"] = "イメージから super を作成",
                ["合并OFP分段Super"] = "分割 OFP super を結合",
                ["恢复出厂设置"] = "初期化",
                ["恢复更新"] = "更新を再開",
                ["机型"] = "機種",
                ["加载位置："] = "読み込み元:",
                ["加载云端引导..."] = "クラウドイメージを読み込み中...",
                ["架构"] = "アーキテクチャ",
                ["建议线刷后"] = "書き込み後に推奨",
                ["降级包保存目录"] = "ダウンロード先",
                ["降级助手 APK"] = "ダウングレード支援 APK",
                ["解包"] = "展開",
                ["解包后的文件夹"] = "展開先フォルダ",
                ["解包OFP"] = "OFP を展開",
                ["解包OPS"] = "OPS を展開",
                ["解决安卓15无法安装应用"] = "Android 15 のアプリ導入問題を修復",
                ["解锁状态"] = "ロック状態",
                ["仅在开机模式下可用（需ROOT）"] = "起動中のみ（ROOT 必須）",
                ["仅FBD"] = "FBD のみ",
                ["镜像"] = "イメージ",
                ["镜像目录："] = "イメージフォルダ:",
                ["开机状态下读取（需ROOT）"] = "起動中に読み取り（ROOT 必須）",
                ["开启"] = "有効",
                ["开始隐藏"] = "隠す",
                ["可用降级版本"] = "利用可能なダウングレード版",
                ["控制与恢复"] = "制御と復元",
                ["块"] = "ブロック",
                ["快捷安装"] = "クイックインストール",
                ["快捷操作"] = "クイック操作",
                ["类型："] = "種類:",
                ["联发科"] = "MediaTek",
                ["联发科修复FastbootD关键分区"] = "MediaTek FastbootD 修復",
                ["联想"] = "Lenovo",
                ["链式"] = "チェーン",
                ["路径"] = "パス",
                ["魅族"] = "Meizu",
                ["密钥认证"] = "鍵認証",
                ["鸣谢"] = "クレジット",
                ["鸣谢以下成员对代码的贡献"] = "コード貢献者",
                ["模块安装"] = "モジュールのインストール",
                ["模式"] = "モード",
                ["目标分区"] = "対象パーティション",
                ["欧加通用AK3"] = "OPlus AK3",
                ["欧加真"] = "OPlus / Realme",
                ["排除绑定指纹和基带的关键分区"] = "指紋とモデムのパーティションを除外します",
                ["排除敏感文件"] = "機密ファイルを除外",
                ["排除无关多余"] = "不要なファイルを除外",
                ["品牌"] = "ブランド",
                ["平台:"] = "プラットフォーム:",
                ["启动 NDM 下载器"] = "NDM ダウンローダーを起動",
                ["启动NEKO下载器"] = "NEKO ダウンローダーを起動",
                ["起始扇区"] = "開始セクター",
                ["前后端开发 & 核心架构"] = "開発 & アーキテクチャ",
                ["强开基带调试端口"] = "Diag ポート",
                ["强开OEM"] = "OEM を有効化",
                ["AB通刷"] = "A/B 両スロット",
                ["强力线刷"] = "強制書き込み",
                ["强制 rootfs"] = "rootfs を強制",
                ["切换"] = "切替",
                ["切换A槽"] = "スロット A に切替",
                ["清理残留文件"] = "残存ファイルを削除",
                ["请选择快捷提取方案 ↓"] = "抽出方法を選択 ↓",
                ["请选择一个解压好的刷机包文件..."] = "展開済みのファームウェアを選択...",
                ["请选择隐藏环境资源包7z文件"] = "環境リソースの 7z ファイルを選択",
                ["区域"] = "地域",
                ["取消"] = "キャンセル",
                ["全量包"] = "フルパッケージ",
                ["全量包模式"] = "フル ROM",
                ["软件名称"] = "ソフト名",
                ["散包路径："] = "イメージフォルダ:",
                ["删除"] = "削除",
                ["设备"] = "端末",
                ["设备报告"] = "デバイスレポート",
                ["设备代号"] = "コードネーム",
                ["设备名称"] = "端末名",
                ["设备序列号"] = "端末シリアル番号",
                ["生成 OCDT"] = "OCDT を生成",
                ["生成TXT线刷脚本"] = "TXT フラッシュスクリプトを生成",
                ["实用软件"] = "便利なソフト",
                ["使用"] = "使用",
                ["使用建议"] = "推奨事項",
                ["使用新链接继续"] = "新しいリンクで続行",
                ["手动选择模块文件"] = "モジュールを選択",
                ["售后包"] = "サービスパッケージ",
                ["售后包模式"] = "サービス ROM",
                ["刷机驱动"] = "USB ドライバー",
                ["刷写模式"] = "フラッシュモード",
                ["刷写模式："] = "フラッシュモード:",
                ["刷写设置"] = "フラッシュ設定",
                ["刷新目录"] = "フォルダを更新",
                ["双击选择存放路径"] = "ダブルクリックで選択",
                ["搜索分区名称"] = "パーティション検索",
                ["锁定BL"] = "ロック",
                ["特别鸣谢开源项目（名称按A~Z排序）"] = "OSS クレジット (A-Z)",
                ["提取分区"] = "パーティション抽出",
                ["提取或写入"] = "抽出または書き込み",
                ["添加救砖模块"] = "復旧モジュールを追加",
                ["停止当前页面正在执行的操作"] = "停止",
                ["停止检测设备"] = "検出を停止",
                ["推送卡刷包"] = "OTA パッケージを転送",
                ["脱机修补 & 全自动ROOT"] = "オフラインパッチ & 自動 ROOT",
                ["网络调试端口："] = "ワイヤレスデバッグポート:",
                ["微信"] = "WeChat",
                ["文件"] = "ファイル",
                ["文件存放"] = "ファイル保存先",
                ["文件大小"] = "ファイルサイズ",
                ["文件选择"] = "ファイル選択",
                ["系列"] = "シリーズ",
                ["系统"] = "システム",
                ["下载错误"] = "ダウンロードエラー",
                ["下载配置"] = "ダウンロード設定",
                ["下载隐藏环境资源包V7.0"] = "環境リソース V7.0 を取得",
                ["显示"] = "表示",
                ["线程数"] = "スレッド数",
                ["线刷"] = "Fastboot フラッシュ",
                ["相册目录"] = "写真フォルダ",
                ["项目号"] = "プロジェクト ID",
                ["项目号填入到此处点击生成."] = "プロジェクト ID を入力して生成をクリックしてください。",
                ["写入GPT"] = "GPT を書き込み",
                ["新版本AOSP签名"] = "新しい AOSP 署名",
                ["新的动态链接"] = "新しい動的リンク",
                ["新建文件"] = "新規ファイル",
                ["新建文件夹"] = "新規フォルダ",
                ["信息"] = "情報",
                ["修补"] = "パッチ",
                ["修补 vbmeta 标志"] = "vbmeta フラグをパッチ",
                ["修补方案"] = "パッチ方式",
                ["修补模式"] = "パッチモード",
                ["修补日志"] = "パッチログ",
                ["修复FastbootD"] = "FBD 修復",
                ["修复Super真死"] = "Super 修復",

                // Runtime status strings produced by code rather than by the XAML.
                ["等待设备连接..."] = "デバイス接続を待機中...",
                ["等待设备连接稳定..."] = "デバイス接続の安定を待機中...",
                ["检测失败"] = "検出に失敗しました",

                [" 📷\n图片"] = " 📷\n写真",
                [" 🎬\n视频"] = " 🎬\n動画",
                ["  📞\n通讯录"] = "  📞\n連絡先",
                ["哔哩哔哩：泡菜学不会"] = "bilibili：泡菜学不会",
                ["酷安：泡菜学不会"] = "Coolapk：泡菜学不会",
                ["抖音：泡菜学不会"] = "Douyin：泡菜学不会",
                // Remaining captions, instructions and safety messages in MainWindow.xaml.
                ["USB3.0补丁"] = "USB 3.0 パッチ",
                ["以管理员权限运行 USB 3.0 兼容性补丁"] = "管理者権限で USB 3.0 互換性パッチを実行",
                ["一加全自动ROOT模式"] = "OnePlus 自動 Root モード",
                ["自动识别KMI"] = "KMI を自動検出",
                ["自动识别KMI并选择"] = "KMI を自動検出して選択",
                ["自动刷入并安装APK"] = "自動フラッシュと APK インストール",
                ["保留 AVB2.0 / dm-verity"] = "AVB 2.0 / dm-verity を維持",
                ["使用本功能将消耗服务器流量"] = "サーバー通信量の目安：",
                ["≈10MB/次"] = "1 回あたり約 10 MB",
                ["，您当前已消耗"] = "、使用済み通信量：",
                ["0MB流量."] = "0 MB",
                ["制作"] = "作成",
                ["boot 路径"] = "boot のパス",
                ["ak3 路径"] = "AK3 のパス",
                ["AVB 签名"] = "AVB 署名",
                ["不知道自己当前版本使用新旧方案的先分析一下"] = "新旧どちらの方式か不明な場合は、先に解析してください",
                ["勾选后点击开始刷入将等待60秒检测Fastboot设备"] = "有効にすると、フラッシュ開始時に Fastboot 端末の接続を最大 60 秒待機します",
                ["前两个为解锁指令 后两个为回锁指令"] = "最初の 2 つはアンロック、後の 2 つは再ロックのコマンドです",
                ["【需ROOT】解决投屏报错adb push"] = "【Root 必須】ミラーリング時の adb push エラーを修復",
                ["需ROOT"] = "Root 必須",
                ["需要ROOT"] = "Root 必須",
                ["用于分析OCDT中的项目号是否为空"] = "OCDT のプロジェクト ID が空かどうかを解析します",
                ["flash_all*.bat 或 rawprogram*.xml"] = "flash_all*.bat または rawprogram*.xml",
                ["回读完成后，生成 rawprogram*.xml文件"] = "読み戻し後に rawprogram*.xml を生成",
                ["已选 0/0 · 0 B"] = "選択済み 0/0 · 0 B",
                ["该分区已受保护，当前禁止写入"] = "このパーティションは保護されているため、書き込みできません",
                ["对小米线刷BAT，或Fastboot模式下选择的RawProgram生效"] = "Xiaomi のフラッシュ用 BAT または Fastboot モードで選択した RawProgram に適用",
                ["仅对已选择的小米线刷 BAT 脚本生效"] = "選択した Xiaomi のフラッシュ用 BAT スクリプトにのみ適用",
                ["跳过 crclist 和 sparsecrclist 分区，仅对小米线刷 BAT 脚本生效"] = "crclist と sparsecrclist をスキップします。Xiaomi のフラッシュ用 BAT スクリプトにのみ適用",
                ["刷写 vbmeta 时添加 --disable-verity 和 --disable-verification"] = "vbmeta のフラッシュ時に --disable-verity と --disable-verification を追加",
                ["Fastboot模式下读取分区表"] = "Fastboot モードでパーティション表を読み取る",
                ["隐藏ROOT"] = "Root を非表示にする",
                ["资料目录："] = "リソースフォルダ：",
                ["隐藏方案"] = "Root 非表示の方式",
                ["Magisk Alpha方案  支持版本：28101~28104"] = "Magisk Alpha：対応バージョン 28101～28104",
                ["Magisk Alpha方案  支持版本：29000~最新"] = "Magisk Alpha：対応バージョン 29000 以降",
                ["SUkiSU LKM方案  支持版本：≥4.1 （KernelSU适用≥3.2）【新】"] = "SukiSU LKM：4.1 以降（KernelSU は 3.2 以降）【新】",
                ["SUkiSU GKI/Built-in方案  支持版本：≥3.18"] = "SukiSU GKI/Built-in：3.18 以降",
                ["本功能建议线刷后搭配KernelSU使用，本界面特别鸣谢@王听 @月饼 开发"] = "フラッシュ後に KernelSU と併用することを推奨します。この画面の開発協力：@王听 @月饼",
                ["特别"] = "特別",
                ["应用检测"] = "アプリ検出",
                ["拖动一个或多个模块到窗口，自动识别"] = "モジュールをウィンドウにドラッグすると自動認識します",
                ["支持自动过滤模块文件，"] = "モジュールファイルを自動で判別できます。",
                ["VioletDownload 多线程下载器"] = "VioletDownload マルチスレッドダウンローダー",
                ["适用于普通文件多线程下载、欧加真普通刷机包链接以及 ColorOS16 动态链接下载，支持断点续传和新旧链接无缝衔接。"] = "通常のファイル、OPPO / OnePlus / realme のファームウェア、ColorOS 16 の動的リンクに対応。中断したダウンロードの再開やリンクの差し替えが可能です。",
                ["下载前请确保保存目录有足够的磁盘空间。若空间不足导致下载错误，请清理磁盘后继续下载。"] = "ダウンロード前に保存先の空き容量を確認してください。容量不足で失敗した場合は、空き容量を確保してから再開できます。",
                ["普通下载建议先用 8 或 16 线程；如果链接不稳定，可先降低线程数后再尝试继续下载。"] = "通常は 8 または 16 スレッドを推奨します。接続が不安定な場合はスレッド数を減らして再開してください。",
                ["暂停"] = "一時停止",
                ["自定义请求头（可选）"] = "カスタムリクエストヘッダー（任意）",
                ["每行一个请求头，例如：Authorization: Bearer xxx 或 Cookie: a=b"] = "1 行に 1 つのヘッダーを入力（例：Authorization: Bearer xxx、Cookie: a=b）",
                ["当前路径，点击复制"] = "現在のパス（クリックでコピー）",
                ["重命名"] = "名前を変更",
                ["正在读取目录..."] = "フォルダを読み込み中...",
                ["无需打开文件传输模式，仅充电模式下可进行正常文件传输，支持直接从电脑端批量拖动文件到窗口传输文件，加载根目录文件需要提前在设备上授予SHELL ROOT权限。"] = "USB の充電モードでもファイルを転送できます。PC から複数のファイルをドラッグして転送可能です。ルートディレクトリを読み込むには、端末で SHELL に Root 権限を付与してください。",
                ["ROOT管理器"] = "Root マネージャー",
                ["用户上传"] = "ユーザー提供",
                ["4系内核AK3"] = "4.x カーネル用 AK3",
                ["NDM下载器"] = "NDM ダウンローダー",
                ["一加专用AK3"] = "OnePlus 用 AK3",
                ["您可以双击打开文件夹目录或双击运行程序，支持访问官网"] = "ダブルクリックでフォルダを開くかプログラムを実行できます。公式サイトにもアクセスできます",
                ["来上传您的自己的文件到服务器."] = "からファイルをサーバーにアップロードできます。",
                ["支持本地/云端全量包_欧加散包_无需解压直接提取"] = "ローカル／クラウドのフルパッケージや OPLUS の個別イメージに対応。事前展開せずに抽出できます",
                ["请选择解包后文件的保存路径文件夹..."] = "展開したファイルの保存先を選択...",
                ["Rom获取"] = "ROM 取得",
                ["C16动态解析"] = "C16 動的リンク解析",
                ["预设机型："] = "機種プリセット：",
                ["请输入 8 位 SN 或 10 位 MTM"] = "8 桁の SN または 10 桁の MTM を入力",
                ["支持 8 位 SN、10 位 MTM，或直接选择预设机型自动输出刷机包。"] = "8 桁の SN、10 桁の MTM、または機種プリセットからファームウェアを検索できます。",
                ["BUG反馈"] = "不具合を報告",
                ["该分区已受基带指纹保护，当前禁止写入"] = "モデム／指紋関連パーティションの保護が有効なため、書き込みできません",
                ["操作正在进行中，请勿断开数据线..."] = "処理中です。USB ケーブルを抜かないでください...",
                ["重启到系统"] = "システムを再起動",
                ["重启到EDL"] = "EDL に再起動",
                ["重启到Recovery"] = "Recovery に再起動",
                ["重启到FastbootD"] = "FastbootD に再起動",
                ["（可选，查询前自动安装）"] = "（任意、検索前に自動インストール）",
                ["若查询不到降级包，请先将设备联网并手动检查系统更新，然后重新查询。"] = "パッケージが見つからない場合は、端末をインターネットに接続してシステム更新を手動確認し、再検索してください。",
                ["必须下载安装到需降级的设备"] = "ダウングレードする端末にダウンロードしてインストールしてください",
                ["单击任意一行选择版本并解析云端信息，右侧可复制原始下载链接。"] = "行をクリックするとバージョンを選択し、クラウド情報を取得します。右側から元のダウンロードリンクをコピーできます。",
                ["ColorOS 版本"] = "ColorOS バージョン",
                ["OTA 版本名"] = "OTA バージョン名",
                ["本功能仅适用于已经熔断的 OPPO 和一加设备进行大安卓版本降级；未熔断设备使用可能导致不可逆熔断。"] = "この機能は、ARB のヒューズがすでに切られた OPPO / OnePlus 端末で Android のメジャーバージョンを下げる場合にのみ使用してください。未処理の端末では、不可逆なヒューズ切断が発生する可能性があります。",
                ["降级会清空数据，请提前备份重要数据。本界面下载的刷机包可用于官方 OTA 安装或 Fastboot 卡刷转线刷模式安装。"] = "ダウングレードするとデータが消去されます。事前にバックアップしてください。ここで取得したパッケージは、公式 OTA または OTA から Fastboot への変換モードでインストールできます。",
                ["本功能适用于 OPPO 和一加设备，不适用于真我设备。特别鸣谢：酷安 @皓皓的小月。"] = "OPPO / OnePlus 端末向けの機能です。realme には対応していません。開発協力：酷安 @皓皓的小月。",
                ["准备就绪"] = "準備完了",
                ["正在检测设备..."] = "端末を検出中...",
                ["该项目由哔哩哔哩UP主”泡菜学不会“开发，开发此项目希望能为安卓玩机生态贡献自己的一份力量。"] = "bilibili の「泡菜学不会」が開発しています。Android 端末のカスタマイズを楽しむコミュニティへの貢献を目指しています。",
                ["支付宝"] = "Alipay",
                ["如果您喜欢本程序，欢迎赞赏支持，金额不限。您的支持是本程序持续免费维护和改进的动力！"] = "このアプリを気に入っていただけたら、ご支援をお願いします。金額は問いません。皆さまの支援が、無料での保守と改善を続ける力になります。",
                ["虚位以待..."] = "参加者募集中...",
                ["感谢以下用户的慷慨捐赠，你们的支持是工具持续免费维护的动力！"] = "ご寄付いただいた皆さまに感謝します。皆さまの支援が無料での保守を支えています！",
                ["以及众多未留名的爱心网友，致以最诚挚的感谢！"] = "お名前を公表されていない支援者の皆さまにも、心より感謝します！",
                ["应用列表"] = "アプリ一覧",
                ["仅"] = "のみ",
                ["用户应用"] = "ユーザーアプリ",
                ["支持多选应用后进行卸载、冻结、提取 APK 等批量操作。"] = "複数のアプリを選択して、アンインストール、凍結、APK 抽出などを一括実行できます。",
                ["目前仅支持小米"] = "現在は Xiaomi のみ対応",
                ["OFP文件："] = "OFP ファイル：",
                ["OPS文件："] = "OPS ファイル：",
                ["未解包请先切换到欧加线刷区域解包"] = "未展開の場合は、先に OPPO / OnePlus フラッシュ画面で展開してください",
                ["的分区："] = "のパーティション：",
                ["OCDT生成"] = "OCDT 生成",
                ["例如：23803"] = "例：23803",
                ["变体:"] = "バリアント:",
                ["选择对应的处理器和项目号后点击生成。项目号可在解压后的售后线刷包 version_info.txt 中查看 project= 字段。"] = "プロセッサーとプロジェクト ID を選び、「生成」をクリックしてください。ID は展開済みサービスパッケージの version_info.txt 内の project= で確認できます。",
                ["分区表校验仅适用于全量包模式；通过比对刷机包中的部分底层分区与设备分区表内容，判断当前刷机包是否与设备匹配，预防刷错包导致黑砖"] = "パーティション表の検証はフルパッケージモード専用です。一部の低レベルパーティションを端末の表と照合し、不適合なパッケージによる起動不能を防ぎます。",
                ["全量包链接 or Payload.bin路径..."] = "フルパッケージの URL または payload.bin のパス...",
                ["云解包方案-从云端提取线刷文件"] = "クラウド展開：フラッシュ用ファイルを抽出",
                ["请选择Payload.bin文件或全量包Zip文件..."] = "payload.bin またはフルパッケージの ZIP を選択...",
                ["请选择解包好的文件夹或解包输出路径..."] = "展開済みフォルダまたは展開先を選択...",
                ["勾选此项将同时刷入A和B两个分区,并且可以安全的切换设备槽位"] = "A/B 両スロットにフラッシュして、安全にスロットを切り替えられるようにします",
                ["部分大分区刷不进去时可选择此模式修复super，默认刷A槽位"] = "大きなパーティションを書き込めない場合に super を修復します。既定ではスロット A にフラッシュします",
                ["没有Fastboot的机型勾选这个，天玑处理器设备请勿勾选"] = "Fastboot に対応しない機種で有効にしてください。Dimensity 搭載端末では有効にしないでください",
                ["ARB熔断检测"] = "ARB ヒューズ状態を確認",
                ["选择一个散包文件夹或将散包拖动到此自动选择..."] = "個別イメージのフォルダを選択するか、ここにドラッグ...",
                ["FBD模式"] = "FBD モード",
                ["FB模式"] = "FB モード",
                ["自动救砖模式"] = "自動復旧モード",
                ["解包Payload仅在全量包模式下可用"] = "Payload 展開はフルパッケージモード専用です",
                ["切换至 English"] = "English に切り替え",
                ["Y700二代"] = "Y700 第 2 世代",
                ["Y700三代"] = "Y700 第 3 世代",
                ["Y700四代"] = "Y700 第 4 世代",
                ["Y700五代"] = "Y700 第 5 世代",
                ["选择 boot 镜像"] = "boot イメージを選択",
                ["选择 boot/init_boot 镜像"] = "boot/init_boot イメージを選択",
                ["选择 vbmeta 镜像"] = "vbmeta イメージを選択",
                ["选择 recovery 镜像"] = "recovery イメージを選択",
                ["选择 vbmeta_system 镜像"] = "vbmeta_system イメージを選択",
                ["支持自动过滤模块文件，排除无关多余文件"] = "モジュールファイルを自動で判別し、無関係なファイルを除外します。",
                ["温馨提示：全自动ROOT功能和脱机修补功能所使用的KMI补丁文件均来自ROOT管理器官方，修补方式也和官方一致，ROOT有风险，由于部分机子版本原因，若使用过程中出现无限重启卡第一屏的情况，请长按电源和音量下键尝试进入Fastboot模式，并刷入与当前设备系统版本一致的boot.img或init_boot.img文件后即可正常开机，本程序只提供云端下载与批处理服务，正确使用时变砖概率趋近与0，一切后果与本程序无关，看不懂上面的话的请勿使用本功能！！！"] = "注意：自動 Root とオフラインパッチでは、Root マネージャー公式の KMI パッチと同じ方式を使用します。Root 化にはリスクがあります。再起動を繰り返す、または起動画面で止まる場合は、電源キーと音量下キーを長押しして Fastboot モードに入り、現在のシステムと同じバージョンの boot.img または init_boot.img をフラッシュしてください。本アプリはクラウドからの取得と一括処理を提供します。自己責任で使用し、手順を理解できない場合は実行しないでください。"
            };

        // Arabic UI texts. The keys are the Simplified Chinese source strings, exactly like the
        // English and Japanese tables, so every table can be extended the same way. Technical
        // terms (ADB, Fastboot, EDL, GPT, Payload, APK, OCDT, ...) intentionally stay in Latin script.
        // Some captions are assembled from several <Run> fragments in the XAML; their Arabic
        // fragments are worded so that the concatenation reads correctly right-to-left
        // (an empty value deliberately hides a fragment that has no Arabic counterpart).
        private static readonly IReadOnlyDictionary<string, string> ArabicUiTexts =
            new Dictionary<string, string>(StringComparer.Ordinal)
            {
                ["紫罗兰工具箱"] = "Violet Toolbox",
                ["主页"] = "الرئيسية",
                ["投屏"] = "بث الشاشة",
                ["刷写功能"] = "وظائف الفلاش",
                ["基本刷入"] = "الفلاش الأساسي",
                ["可视刷写"] = "الفلاش المرئي",
                ["欧加线刷"] = "فلاش OPlus",
                ["EDL刷写"] = "فلاش EDL",
                ["降级助手"] = "مساعد الرجوع",
                ["实用功能"] = "أدوات عملية",
                ["模块专区"] = "قسم الموديولات",
                ["断点续传"] = "استكمال التنزيل",
                ["文件传输"] = "نقل الملفات",
                ["脱机修补"] = "التصحيح دون اتصال",
                ["应用管理"] = "إدارة التطبيقات",
                ["安卓通用"] = "أندرويد العام",
                ["备份助手"] = "النسخ الاحتياطي",
                ["刷机资源"] = "موارد الفلاش",
                ["下载专区"] = "قسم التنزيلات",
                ["Rom专区"] = "قسم الروم",
                ["关于"] = "حول",
                ["CMD命令行"] = "سطر أوامر CMD",
                ["设备管理器"] = "مدير الأجهزة",
                ["正在初始化程序环境..."] = "جارٍ تهيئة بيئة البرنامج...",
                ["设备信息"] = "معلومات الجهاز",
                ["设备状态:"] = "حالة الجهاز:",
                ["A/B分区:"] = "قسم A/B:",
                ["连接类型:"] = "نوع الاتصال:",
                ["CPU厂家:"] = "مصنّع المعالج:",
                ["设备序列号:"] = "الرقم التسلسلي:",
                ["CPU代号:"] = "رمز المعالج:",
                ["设备名称:"] = "اسم الجهاز:",
                ["CPU名称:"] = "اسم المعالج:",
                ["设备代号:"] = "الاسم الرمزي:",
                ["操作系统:"] = "نظام التشغيل:",
                ["安卓版本:"] = "إصدار أندرويد:",
                ["解锁状态:"] = "حالة الفتح:",
                ["内核版本:"] = "إصدار النواة:",
                ["构建日期:"] = "تاريخ البناء:",
                ["电池状态"] = "حالة البطارية",
                ["存储与内存"] = "التخزين والذاكرة",
                ["内部存储"] = "التخزين الداخلي",
                ["运行内存"] = "الذاكرة العشوائية",
                ["快捷重启"] = "إعادة تشغيل سريعة",
                ["快捷工具"] = "أدوات سريعة",
                ["无线调试"] = "التصحيح اللاسلكي",
                ["切换槽位"] = "تبديل الـ Slot",
                ["刷新设备"] = "تحديث",
                ["更多重启指令"] = "المزيد من أوامر إعادة التشغيل",
                ["设备检测"] = "كشف تلقائي",
                ["工具自检"] = "فحص ذاتي",
                ["多设备"] = "أجهزة متعددة",
                ["保存设备信息"] = "حفظ معلومات الجهاز",
                ["全功能使用教程"] = "الدليل الكامل",
                ["连接指南"] = "دليل الاتصال",
                ["选择设备"] = "الجهاز",
                ["已连接"] = "متصل",
                ["未连接"] = "غير متصل",
                ["正在检测中"] = "جارٍ الكشف...",
                ["未检测到设备"] = "لم يتم العثور على جهاز",
                ["错误"] = "خطأ",
                ["A槽位"] = "Slot A",
                ["B槽位"] = "Slot B",
                ["已解锁"] = "مفتوح",
                ["未解锁"] = "مقفل",
                ["严格模式"] = "صارم",
                ["宽容模式"] = "متساهل",
                ["已关闭"] = "معطّل",
                ["单击复制"] = "انقر للنسخ",
                ["开启后持续检测 ADB 与 Fastboot 设备"] = "عند التفعيل يتم الكشف باستمرار عن أجهزة ADB وFastboot",
                ["广告位招租"] = "مساحة إعلانية للإيجار",
                ["点击打开链接"] = "انقر لفتح الرابط",
                ["版本信息"] = "معلومات الإصدار",
                ["电池温度"] = "حرارة البطارية",
                ["电量"] = "مستوى البطارية",
                ["存储空间"] = "مساحة التخزين",
                ["屏幕操作"] = "التحكم بالشاشة",
                ["强制竖屏"] = "عمودي",
                ["强制横屏"] = "أفقي",
                ["自动旋转"] = "تدوير تلقائي",
                ["截屏"] = "لقطة شاشة",
                ["按键模拟"] = "محاكاة الأزرار",
                ["返回键"] = "رجوع",
                ["主页键"] = "الرئيسية",
                ["多任务"] = "المهام الأخيرة",
                ["锁屏"] = "قفل",
                ["音量调节"] = "الصوت",
                ["音量+"] = "الصوت+",
                ["音量-"] = "الصوت-",
                ["静音"] = "كتم",
                ["扩展选项"] = "خيارات إضافية",
                ["同步剪切板"] = "مزامنة الحافظة",
                ["窗口置顶"] = "النافذة فوق الكل",
                ["屏幕常亮"] = "إبقاء الشاشة مضاءة",
                ["全屏启动"] = "ملء الشاشة",
                ["原始角度"] = "الزاوية الأصلية",
                ["投屏窗口大小"] = "حجم نافذة العرض",
                ["自定义大小"] = "حجم مخصص",
                ["开始投屏"] = "بدء العرض",
                ["结束投屏"] = "إيقاف العرض",
                ["全自动投屏"] = "عرض تلقائي كامل",
                ["虚拟按键"] = "شريط التنقل",
                ["投屏参数调节"] = "إعدادات البث",
                ["屏幕清晰度"] = "جودة الشاشة",
                ["投屏帧率："] = "معدل الإطارات:",
                ["投屏标题调节"] = "عنوان النافذة",
                ["启动槽位"] = "الـ Slot النشط",
                ["投屏日志"] = "سجل العرض",
                ["投屏实时输出..."] = "مخرجات العرض...",
                ["常规镜像刷入"] = "فلاش الصور",
                ["请选择需要刷入的文件..."] = "اختر ملف صورة...",
                ["自动重启"] = "إعادة تشغيل",
                ["等待FB设备"] = "انتظار جهاز FB",
                ["开始刷入"] = "فلاش",
                ["Bootloader 操作"] = "Bootloader",
                ["解锁/回锁指令"] = "فتح / قفل",
                ["执行指令"] = "تنفيذ",
                ["小米官方线刷"] = "فلاش Xiaomi الرسمي",
                ["刷机包目录"] = "مجلد الروم",
                ["清除数据刷机"] = "مسح الكل",
                ["保留数据刷机"] = "الاحتفاظ بالبيانات",
                ["清除数据并回锁BL"] = "مسح وقفل BL",
                ["开始线刷"] = "فلاش",
                ["扩展功能"] = "أدوات إضافية",
                ["格式化设备【双清】"] = "ضبط المصنع",
                ["擦除谷歌锁"] = "مسح قفل Google",
                ["修复ADB异常"] = "إصلاح ADB",
                ["强开小米USB安全设置"] = "أمان USB لشاومي",
                ["ADB读一加DDR版本"] = "قراءة إصدار DDR",
                ["ADB强开基带调试端口"] = "منفذ التشخيص",
                ["ADB切换文件传输"] = "وضع الملفات",
                ["欧加真OCDT分析"] = "تحليل OCDT",
                ["分区表"] = "الأقسام",
                ["请输入分区名称..."] = "ابحث عن قسم...",
                ["生成XML"] = "XML",
                ["保护分区"] = "حماية",
                ["名称"] = "الاسم",
                ["大小"] = "الحجم",
                ["文件路径"] = "الملف",
                ["执行日志"] = "السجل",
                ["刷写文件"] = "ملف الفلاش",
                ["操作"] = "إجراءات",
                ["刷A/B槽"] = "A/B",
                ["清除数据"] = "مسح البيانات",
                ["保留数据"] = "الاحتفاظ بالبيانات",
                ["跳过CRC"] = "تخطي CRC",
                ["禁用DM校验"] = "تعطيل DM",
                ["读分区表[开机]"] = "قراءة (ADB)",
                ["读分区表[FB]"] = "قراءة (FB)",
                ["写入分区"] = "فلاش",
                ["擦除分区"] = "مسح",
                ["擦除指定分区"] = "مسح المحدد",
                ["备份字库"] = "نسخ NV احتياطي",
                ["回读分区"] = "قراءة عكسية",
                ["备份GPT"] = "نسخ GPT احتياطي",
                ["停止操作"] = "إيقاف",
                ["等待当前分区完成后停止后续操作"] = "الإيقاف بعد اكتمال القسم الحالي",
                ["分区名称"] = "القسم",
                ["分区大小"] = "الحجم",
                ["槽位管理"] = "الـ Slots",
                ["读分区表"] = "قراءة الجدول",
                ["读版本信息"] = "قراءة الإصدار",
                ["机型无误，继续刷入"] = "الطراز صحيح، تابع الفلاش",
                ["读取应用列表"] = "تحميل التطبيقات",
                ["仅看系统应用"] = "تطبيقات النظام",
                ["仅显示用户应用"] = "تطبيقات المستخدم",
                ["包名搜索"] = "بحث بالحزمة",
                ["复制包名"] = "نسخ اسم الحزمة",
                ["查看冻结应用"] = "التطبيقات المجمّدة",
                ["冻结"] = "تجميد",
                ["解冻"] = "إلغاء التجميد",
                ["提取 APK 安装包"] = "استخراج APK",
                ["清除应用数据"] = "مسح البيانات",
                ["卸载选中应用"] = "إلغاء التثبيت",
                ["运行日志"] = "سجل التشغيل",
                ["来源/URL"] = "المصدر / URL",
                ["路径/URL"] = "المسار / URL",
                ["输出路径"] = "مجلد الإخراج",
                ["保存目录"] = "مجلد الحفظ",
                ["日志"] = "السجل",
                ["解包Payload"] = "استخراج Payload",
                ["提取镜像"] = "استخراج الصور",
                ["选择目录"] = "اختيار مجلد",
                ["打开目录"] = "فتح المجلد",
                ["全选"] = "تحديد الكل",
                ["✓ 全选"] = "✓ تحديد الكل",
                ["清空日志"] = "مسح السجل",
                ["清空列表"] = "مسح القائمة",
                ["并发数:"] = "عدد الخيوط:",
                ["图片"] = "الصور",
                ["视频"] = "الفيديوهات",
                ["通讯录"] = "جهات الاتصال",
                ["🔄 加载图片"] = "🔄 تحميل الصور",
                ["💾 备份选中图片"] = "💾 نسخ الصور المحددة",
                ["📥 恢复通讯录"] = "📥 استعادة جهات الاتصال",
                ["镜像下载"] = "تنزيل الصور",
                ["ROM获取"] = "تنزيل الروم",
                ["联想查包"] = "البحث عن حزم Lenovo",
                ["复制下载链接"] = "نسخ رابط التنزيل",
                ["修复网络异常"] = "إصلاح الشبكة",
                ["快捷云提取"] = "استخراج سحابي سريع",
                ["项目作者"] = "مطوّر المشروع",
                ["支持开发者"] = "ادعم المطوّر",
                ["感谢支持"] = "شكرًا لدعمكم",
                ["社交媒体"] = "التواصل الاجتماعي",
                ["技术栈与开源致谢"] = "التقنيات وشكر المصادر المفتوحة",
                ["核心开发环境"] = "بيئة التطوير الأساسية",
                ["赞助与支持"] = "الرعاة والداعمون",
                ["品牌："] = "العلامة التجارية:",
                ["系列："] = "السلسلة:",
                ["机型："] = "الطراز:",
                ["版本："] = "الإصدار:",
                ["分区："] = "القسم:",
                ["路径："] = "المسار:",
                ["选择"] = "استعراض",
                ["开始"] = "بدء",
                ["停止"] = "إيقاف",
                ["关闭"] = "إغلاق",
                ["返回"] = "رجوع",
                ["返回上级"] = "رجوع",
                ["返回主页"] = "الرئيسية",
                ["继续"] = "متابعة",
                ["查询"] = "استعلام",
                ["搜索"] = "بحث",
                ["刷新"] = "تحديث",
                ["读取信息"] = "قراءة المعلومات",
                ["复制链接"] = "نسخ الرابط",
                ["加载目录"] = "تحميل المجلد",
                ["开始安装"] = "بدء التثبيت",
                ["开始查询"] = "بدء البحث",
                ["开始打包"] = "بدء التجميع",
                ["开始合并"] = "بدء الدمج",
                ["开始检测设备"] = "بدء كشف الجهاز",
                ["开始解包"] = "بدء الاستخراج",
                ["开始签名"] = "بدء التوقيع",
                ["开始生成"] = "بدء الإنشاء",
                ["开始下载"] = "بدء التنزيل",
                ["开始修复"] = "بدء الإصلاح",
                ["开始制作"] = "بدء الصنع",
                ["安装APK"] = "تثبيت APK",
                ["高级选项"] = "خيارات متقدمة",
                ["参数调节"] = "الإعدادات",
                ["风险提示："] = "تحذير:",
                ["检测中..."] = "جارٍ الكشف...",
                ["解析中..."] = "جارٍ التحليل...",
                ["等待开始下载..."] = "في انتظار بدء التنزيل...",
                ["等待用户读取分区表..."] = "في انتظار قراءة جدول الأقسام...",
                ["开发"] = "التطوير",
                ["（按加入时间排序）"] = "(مرتبة حسب تاريخ الانضمام)",
                ["（查询的刷机包均为最新版）"] = "(الحزم المعروضة هي الأحدث فقط)",
                ["（可选）"] = "(اختياري)",
                ["（默认当前用户桌面）"] = "(سطح مكتب المستخدم الحالي افتراضيًا)",
                ["（默认即可）"] = "(يُفضّل الافتراضي)",
                ["【第一步】下载降级助手 APK"] = "الخطوة 1: تنزيل APK مساعد الرجوع",
                ["【第二步】查询降级包"] = "الخطوة 2: البحث عن حزمة الرجوع",
                ["【第三步】下载并推送"] = "الخطوة 3: التنزيل والدفع للجهاز",
                ["安装到 Recovery"] = "تثبيت في Recovery",
                ["安卓版本"] = "إصدار أندرويد",
                ["安卓通用卡刷转线刷"] = "تحويل حزمة OTA إلى Fastboot ROM",
                ["安卓通用AK3"] = "أندرويد AK3 العام",
                ["版本"] = "الإصدار",
                ["版本信息:"] = "معلومات الإصدار:",
                ["包名"] = "اسم الحزمة",
                ["保护基带分区和数据分区不被写入"] = "حماية أقسام الراديو والبيانات من الكتابة",
                ["保护基带指纹"] = "حماية بصمة الراديو",
                ["保护数据"] = "حماية البيانات",
                ["保留强制加密"] = "الإبقاء على التشفير الإجباري",
                ["备份基带指纹"] = "نسخ بصمة الراديو احتياطيًا",
                ["本地降级包"] = "حزمة رجوع محلية",
                ["常规脱机修补模式"] = "التصحيح القياسي دون اتصال",
                ["初始下载链接"] = "رابط التنزيل الأصلي",
                ["传出文件到电脑"] = "سحب ملف إلى الكمبيوتر",
                ["传入文件到"] = "دفع ملف إلى",
                ["串口"] = "منفذ COM",
                ["春秋检测"] = "فاحص Chunqiu",
                ["存储器"] = "جهاز التخزين",
                ["搭配KernelSU"] = "استخدام مع KernelSU",
                ["冻结更新"] = "تجميد التحديثات",
                ["额外安装LSP"] = "تثبيت LSP أيضًا",
                ["发送引导"] = "إرسال Firehose",
                ["引导文件"] = "ملف Firehose",
                ["云端引导"] = "سحابي",
                ["自动格式化"] = "تهيئة تلقائية",
                ["EDL重启"] = "إعادة تشغيل EDL",
                ["非链式"] = "غير متسلسل",
                ["分段文件："] = "الملف المجزّأ:",
                ["分区表校验（实验性功能）："] = "فحص جدول الأقسام (تجريبي):",
                ["分析"] = "تحليل",
                ["分析 vbmeta"] = "تحليل vbmeta",
                ["高通"] = "Qualcomm",
                ["高通工具箱"] = "أدوات Qualcomm",
                ["高通修复FastbootD关键分区"] = "إصلاح أقسام FastbootD لـ Qualcomm",
                ["格式化LUN"] = "تهيئة LUN",
                ["根目录"] = "المجلد الجذر",
                ["官方下载器"] = "المنزّل الرسمي",
                ["管理器安装包"] = "APK المدير",
                ["管理器并安装"] = "وتثبيته",
                ["过滤多余xml"] = "تصفية XML الزائد",
                ["合并散包super"] = "بناء super من الصور",
                ["合并OFP分段Super"] = "دمج super OFP المجزّأ",
                ["恢复出厂设置"] = "ضبط المصنع",
                ["恢复更新"] = "استعادة التحديثات",
                ["机型"] = "الطراز",
                ["加载位置："] = "محمّل من:",
                ["加载云端引导..."] = "جارٍ تحميل صورة الإقلاع السحابية...",
                ["架构"] = "المعمارية",
                ["建议线刷后"] = "يُنصح به بعد الفلاش",
                ["降级包保存目录"] = "مجلد حزم الرجوع",
                ["降级助手 APK"] = "APK مساعد الرجوع",
                ["解包"] = "استخراج",
                ["解包后的文件夹"] = "المجلد المستخرج",
                ["解包OFP"] = "استخراج OFP",
                ["解包OPS"] = "استخراج OPS",
                ["解决安卓15无法安装应用"] = "إصلاح تعذّر تثبيت التطبيقات على أندرويد 15",
                ["解锁状态"] = "حالة الفتح",
                ["仅在开机模式下可用（需ROOT）"] = "متاح في وضع التشغيل فقط (يتطلب ROOT)",
                ["仅FBD"] = "FBD فقط",
                ["镜像"] = "الصورة",
                ["镜像目录："] = "مجلد الصور:",
                ["开机状态下读取（需ROOT）"] = "القراءة أثناء التشغيل (يتطلب ROOT)",
                ["开启"] = "تفعيل",
                ["开始隐藏"] = "بدء الإخفاء",
                ["可用降级版本"] = "إصدارات الرجوع المتاحة",
                ["控制与恢复"] = "التحكم والاستعادة",
                ["块"] = "كتل",
                ["快捷安装"] = "تثبيت سريع",
                ["快捷操作"] = "إجراءات سريعة",
                ["类型："] = "النوع:",
                ["联发科"] = "MediaTek",
                ["联发科修复FastbootD关键分区"] = "إصلاح أقسام FastbootD لـ MediaTek",
                ["联想"] = "Lenovo",
                ["链式"] = "متسلسل",
                ["路径"] = "المسار",
                ["魅族"] = "Meizu",
                ["密钥认证"] = "مصادقة المفتاح",
                ["鸣谢"] = "شكر وتقدير",
                ["鸣谢以下成员对代码的贡献"] = "شكر خاص للأعضاء التالين على مساهماتهم في الكود",
                ["模块安装"] = "تثبيت الموديولات",
                ["模式"] = "الوضع",
                ["目标分区"] = "القسم المستهدف",
                ["欧加通用AK3"] = "OPlus AK3 العام",
                ["欧加真"] = "OPlus/Realme",
                ["排除绑定指纹和基带的关键分区"] = "استثناء الأقسام المرتبطة ببصمة الجهاز والراديو",
                ["排除敏感文件"] = "استثناء الملفات الحساسة",
                ["排除无关多余"] = "استثناء الملفات غير ذات الصلة",
                ["品牌"] = "العلامة التجارية",
                ["平台:"] = "المنصة:",
                ["启动 NDM 下载器"] = "فتح منزّل NDM",
                ["启动NEKO下载器"] = "فتح منزّل NEKO",
                ["起始扇区"] = "القطاع الأول",
                ["前后端开发 & 核心架构"] = "تطوير الواجهة والخلفية والبنية الأساسية",
                ["强开基带调试端口"] = "منفذ التشخيص",
                ["强开OEM"] = "فتح OEM",
                ["AB通刷"] = "A/B",
                ["强力线刷"] = "فلاش إجباري",
                ["强制 rootfs"] = "فرض rootfs",
                ["切换"] = "تبديل",
                ["切换A槽"] = "التبديل إلى Slot A",
                ["清理残留文件"] = "تنظيف الملفات المتبقية",
                ["请选择快捷提取方案 ↓"] = "اختر طريقة الاستخراج السريع ↓",
                ["请选择一个解压好的刷机包文件..."] = "اختر ملف حزمة روم مستخرجة...",
                ["请选择隐藏环境资源包7z文件"] = "اختر ملف 7z لموارد البيئة المخفية",
                ["区域"] = "المنطقة",
                ["取消"] = "إلغاء",
                ["全量包"] = "حزمة كاملة",
                ["全量包模式"] = "وضع الحزمة الكاملة",
                ["软件名称"] = "اسم البرنامج",
                ["散包路径："] = "مسار الصور:",
                ["删除"] = "حذف",
                ["设备"] = "الجهاز",
                ["设备报告"] = "تقرير الجهاز",
                ["设备代号"] = "الاسم الرمزي",
                ["设备名称"] = "اسم الجهاز",
                ["设备序列号"] = "الرقم التسلسلي",
                ["生成 OCDT"] = "إنشاء OCDT",
                ["生成TXT线刷脚本"] = "إنشاء سكربت فلاش TXT",
                ["实用软件"] = "برامج مفيدة",
                ["使用"] = "استخدام",
                ["使用建议"] = "توصيات الاستخدام",
                ["使用新链接继续"] = "المتابعة بالرابط الجديد",
                ["手动选择模块文件"] = "اختيار ملف الموديول يدويًا",
                ["售后包"] = "حزمة الخدمة",
                ["售后包模式"] = "وضع حزمة الخدمة",
                ["刷机驱动"] = "تعريفات USB",
                ["刷写模式"] = "وضع الفلاش",
                ["刷写模式："] = "وضع الفلاش:",
                ["刷写设置"] = "إعدادات الفلاش",
                ["刷新目录"] = "تحديث المجلد",
                ["双击选择存放路径"] = "انقر مرتين لاختيار مسار الحفظ",
                ["搜索分区名称"] = "البحث في الأقسام",
                ["锁定BL"] = "قفل BL",
                ["特别鸣谢开源项目（名称按A~Z排序）"] = "شكر خاص للمشاريع مفتوحة المصدر (مرتبة من A إلى Z)",
                ["提取分区"] = "استخراج قسم",
                ["提取或写入"] = "استخراج أو كتابة",
                ["添加救砖模块"] = "إضافة موديول إنقاذ",
                ["停止当前页面正在执行的操作"] = "إيقاف العملية الجارية في هذه الصفحة",
                ["停止检测设备"] = "إيقاف كشف الجهاز",
                ["推送卡刷包"] = "دفع حزمة OTA",
                ["脱机修补 & 全自动ROOT"] = "التصحيح دون اتصال وROOT التلقائي",
                ["网络调试端口："] = "منفذ التصحيح اللاسلكي:",
                ["微信"] = "WeChat",
                ["文件"] = "ملف",
                ["文件存放"] = "مكان الملفات",
                ["文件大小"] = "حجم الملف",
                ["文件选择"] = "اختيار الملف",
                ["系列"] = "السلسلة",
                ["系统"] = "النظام",
                ["下载错误"] = "خطأ في التنزيل",
                ["下载配置"] = "إعدادات التنزيل",
                ["下载隐藏环境资源包V7.0"] = "تنزيل حزمة موارد البيئة المخفية V7.0",
                ["显示"] = "إظهار",
                ["线程数"] = "عدد الخيوط",
                ["线刷"] = "فلاش Fastboot",
                ["相册目录"] = "مجلد الصور",
                ["项目号"] = "رقم المشروع",
                ["项目号填入到此处点击生成."] = "أدخل رقم المشروع هنا ثم انقر على إنشاء.",
                ["写入GPT"] = "كتابة GPT",
                ["新版本AOSP签名"] = "توقيع AOSP الجديد",
                ["新的动态链接"] = "رابط ديناميكي جديد",
                ["新建文件"] = "ملف جديد",
                ["新建文件夹"] = "مجلد جديد",
                ["信息"] = "معلومات",
                ["修补"] = "تصحيح",
                ["修补 vbmeta 标志"] = "تصحيح أعلام vbmeta",
                ["修补方案"] = "طريقة التصحيح",
                ["修补模式"] = "وضع التصحيح",
                ["修补日志"] = "سجل التصحيح",
                ["修复FastbootD"] = "إصلاح FastbootD",
                ["修复Super真死"] = "إصلاح Super",
                ["等待设备连接..."] = "في انتظار اتصال الجهاز...",
                ["等待设备连接稳定..."] = "في انتظار استقرار الاتصال...",
                ["检测失败"] = "فشل الكشف",
                [" 📷\n图片"] = " 📷\nالصور",
                [" 🎬\n视频"] = " 🎬\nالفيديوهات",
                ["  📞\n通讯录"] = "  📞\nجهات الاتصال",
                ["哔哩哔哩：泡菜学不会"] = "bilibili: 泡菜学不会",
                ["酷安：泡菜学不会"] = "Coolapk: 泡菜学不会",
                ["抖音：泡菜学不会"] = "Douyin: 泡菜学不会",
                ["USB3.0补丁"] = "ترقيع USB 3.0",
                ["以管理员权限运行 USB 3.0 兼容性补丁"] = "تشغيل ترقيع توافق USB 3.0 بصلاحيات المسؤول",
                ["一加全自动ROOT模式"] = "وضع ROOT التلقائي لـ OnePlus",
                ["自动识别KMI"] = "كشف KMI تلقائيًا",
                ["自动识别KMI并选择"] = "كشف KMI تلقائيًا واختياره",
                ["自动刷入并安装APK"] = "فلاش تلقائي وتثبيت APK",
                ["保留 AVB2.0 / dm-verity"] = "الإبقاء على AVB 2.0 / dm-verity",
                ["使用本功能将消耗服务器流量"] = "استخدام هذه الميزة يستهلك من حركة بيانات الخادم",
                ["≈10MB/次"] = "≈10 ميجابايت للمرة",
                ["，您当前已消耗"] = "، وقد استهلكتَ حتى الآن",
                ["0MB流量."] = "0 ميجابايت.",
                ["制作"] = "إنشاء",
                ["boot 路径"] = "مسار boot",
                ["ak3 路径"] = "مسار AK3",
                ["AVB 签名"] = "توقيع AVB",
                ["不知道自己当前版本使用新旧方案的先分析一下"] = "إن لم تكن تعرف هل إصدارك يستخدم الطريقة الجديدة أم القديمة فقم بالتحليل أولًا",
                ["勾选后点击开始刷入将等待60秒检测Fastboot设备"] = "عند التفعيل، سيتم الانتظار حتى 60 ثانية لاكتشاف جهاز Fastboot بعد النقر على بدء الفلاش",
                ["前两个为解锁指令 后两个为回锁指令"] = "الأمران الأولان لفتح القفل والأخيران لإعادة القفل",
                ["【需ROOT】解决投屏报错adb push"] = "[يتطلب ROOT] إصلاح خطأ adb push عند بث الشاشة",
                ["需ROOT"] = "يتطلب ROOT",
                ["需要ROOT"] = "يتطلب ROOT",
                ["用于分析OCDT中的项目号是否为空"] = "لتحليل ما إذا كان رقم المشروع في OCDT فارغًا",
                ["flash_all*.bat 或 rawprogram*.xml"] = "flash_all*.bat أو rawprogram*.xml",
                ["回读完成后，生成 rawprogram*.xml文件"] = "بعد اكتمال القراءة العكسية يتم إنشاء ملف rawprogram*.xml",
                ["已选 0/0 · 0 B"] = "تم تحديد 0/0 · 0 B",
                ["该分区已受保护，当前禁止写入"] = "هذا القسم محمي، والكتابة عليه غير مسموحة حاليًا",
                ["对小米线刷BAT，或Fastboot模式下选择的RawProgram生效"] = "يسري على ملف BAT لفلاش Xiaomi أو على RawProgram المحدد في وضع Fastboot",
                ["仅对已选择的小米线刷 BAT 脚本生效"] = "يسري فقط على سكربت BAT الخاص بفلاش Xiaomi المحدد",
                ["跳过 crclist 和 sparsecrclist 分区，仅对小米线刷 BAT 脚本生效"] = "يتخطى أقسام crclist وsparsecrclist، ويسري فقط على سكربت BAT الخاص بفلاش Xiaomi",
                ["刷写 vbmeta 时添加 --disable-verity 和 --disable-verification"] = "يضيف --disable-verity و--disable-verification عند فلاش vbmeta",
                ["Fastboot模式下读取分区表"] = "قراءة جدول الأقسام في وضع Fastboot",
                ["隐藏ROOT"] = "إخفاء ROOT",
                ["资料目录："] = "مجلد الموارد:",
                ["隐藏方案"] = "طريقة الإخفاء",
                ["Magisk Alpha方案  支持版本：28101~28104"] = "طريقة Magisk Alpha — الإصدارات المدعومة: 28101~28104",
                ["Magisk Alpha方案  支持版本：29000~最新"] = "طريقة Magisk Alpha — الإصدارات المدعومة: 29000 إلى الأحدث",
                ["SUkiSU LKM方案  支持版本：≥4.1 （KernelSU适用≥3.2）【新】"] = "طريقة SukiSU LKM — الإصدارات المدعومة: ≥4.1 (KernelSU ≥3.2) [جديد]",
                ["SUkiSU GKI/Built-in方案  支持版本：≥3.18"] = "طريقة SukiSU GKI/Built-in — الإصدارات المدعومة: ≥3.18",
                ["本功能建议线刷后搭配KernelSU使用，本界面特别鸣谢@王听 @月饼 开发"] = "يُنصح باستخدام هذه الميزة مع KernelSU بعد الفلاش. شكر خاص لـ @王听 و@月饼 على تطوير هذه الواجهة",
                ["特别"] = "",
                ["应用检测"] = "كشف التطبيقات",
                ["拖动一个或多个模块到窗口，自动识别"] = "اسحب موديولًا أو أكثر إلى النافذة ليتم التعرف تلقائيًا على مدير",
                ["支持自动过滤模块文件，"] = "يدعم التصفية التلقائية لملفات الموديولات،",
                ["VioletDownload 多线程下载器"] = "VioletDownload منزّل متعدد الخيوط",
                ["适用于普通文件多线程下载、欧加真普通刷机包链接以及 ColorOS16 动态链接下载，支持断点续传和新旧链接无缝衔接。"] = "مناسب لتنزيل الملفات العادية بعدة خيوط، وروابط حزم OPPO/OnePlus/realme العادية وروابط ColorOS16 الديناميكية، ويدعم استكمال التنزيل والتبديل السلس بين الروابط القديمة والجديدة.",
                ["下载前请确保保存目录有足够的磁盘空间。若空间不足导致下载错误，请清理磁盘后继续下载。"] = "تأكد من وجود مساحة كافية في مجلد الحفظ قبل التنزيل. إذا فشل التنزيل بسبب نقص المساحة فنظّف القرص ثم تابع التنزيل.",
                ["普通下载建议先用 8 或 16 线程；如果链接不稳定，可先降低线程数后再尝试继续下载。"] = "للتنزيل العادي يُنصح بالبدء بـ 8 أو 16 خيطًا؛ وإذا كان الرابط غير مستقر فقلّل عدد الخيوط ثم حاول المتابعة.",
                ["暂停"] = "إيقاف مؤقت",
                ["自定义请求头（可选）"] = "ترويسات طلب مخصصة (اختياري)",
                ["每行一个请求头，例如：Authorization: Bearer xxx 或 Cookie: a=b"] = "ترويسة واحدة في كل سطر، مثل: Authorization: Bearer xxx أو Cookie: a=b",
                ["当前路径，点击复制"] = "المسار الحالي، انقر للنسخ",
                ["重命名"] = "إعادة تسمية",
                ["正在读取目录..."] = "جارٍ قراءة المجلد...",
                ["无需打开文件传输模式，仅充电模式下可进行正常文件传输，支持直接从电脑端批量拖动文件到窗口传输文件，加载根目录文件需要提前在设备上授予SHELL ROOT权限。"] = "لا حاجة لتفعيل وضع نقل الملفات؛ يمكن نقل الملفات في وضع الشحن فقط، ويمكنك سحب عدة ملفات من الكمبيوتر إلى النافذة مباشرة. لتحميل المجلد الجذر امنح SHELL صلاحية ROOT على الجهاز مسبقًا.",
                ["ROOT管理器"] = "مدير ROOT",
                ["用户上传"] = "من المستخدمين",
                ["4系内核AK3"] = "AK3 لنواة 4.x",
                ["NDM下载器"] = "منزّل NDM",
                ["一加专用AK3"] = "AK3 خاص بـ OnePlus",
                ["您可以双击打开文件夹目录或双击运行程序，支持访问官网"] = "انقر مرتين لفتح مجلد أو تشغيل برنامج، ويمكنك أيضًا زيارة الموقع الرسمي",
                ["来上传您的自己的文件到服务器."] = "لرفع ملفاتك الخاصة إلى الخادم.",
                ["支持本地/云端全量包_欧加散包_无需解压直接提取"] = "يدعم الحزم الكاملة المحلية/السحابية وحزم OPlus المفككة، مع الاستخراج المباشر دون فك الضغط",
                ["请选择解包后文件的保存路径文件夹..."] = "اختر مجلد حفظ الملفات المستخرجة...",
                ["Rom获取"] = "تنزيل الروم",
                ["C16动态解析"] = "تحليل رابط C16 الديناميكي",
                ["预设机型："] = "الطراز المسبق:",
                ["请输入 8 位 SN 或 10 位 MTM"] = "أدخل SN من 8 خانات أو MTM من 10 خانات",
                ["支持 8 位 SN、10 位 MTM，或直接选择预设机型自动输出刷机包。"] = "يدعم SN من 8 خانات وMTM من 10 خانات، أو اختر طرازًا مسبقًا لإخراج حزمة الروم تلقائيًا.",
                ["BUG反馈"] = "الإبلاغ عن خطأ",
                ["该分区已受基带指纹保护，当前禁止写入"] = "هذا القسم محمي ببصمة الراديو، والكتابة عليه غير مسموحة حاليًا",
                ["操作正在进行中，请勿断开数据线..."] = "العملية جارية، لا تفصل كابل USB...",
                ["重启到系统"] = "إعادة التشغيل إلى النظام",
                ["重启到EDL"] = "إعادة التشغيل إلى EDL",
                ["重启到Recovery"] = "إعادة التشغيل إلى Recovery",
                ["重启到FastbootD"] = "إعادة التشغيل إلى FastbootD",
                ["（可选，查询前自动安装）"] = "(اختياري، يتم التثبيت تلقائيًا قبل الاستعلام)",
                ["若查询不到降级包，请先将设备联网并手动检查系统更新，然后重新查询。"] = "إن لم يتم العثور على حزمة رجوع، فصِل الجهاز بالإنترنت وابحث يدويًا عن تحديثات النظام ثم أعد الاستعلام.",
                ["必须下载安装到需降级的设备"] = "يجب تنزيله وتثبيته على الجهاز المراد الرجوع بإصداره",
                ["单击任意一行选择版本并解析云端信息，右侧可复制原始下载链接。"] = "انقر على أي صف لاختيار الإصدار وتحليل المعلومات السحابية، ويمكنك نسخ رابط التنزيل الأصلي بالزر المجاور.",
                ["ColorOS 版本"] = "إصدار ColorOS",
                ["OTA 版本名"] = "اسم إصدار OTA",
                ["本功能仅适用于已经熔断的 OPPO 和一加设备进行大安卓版本降级；未熔断设备使用可能导致不可逆熔断。"] = "هذه الميزة مخصصة فقط لأجهزة OPPO وOnePlus التي تم صهر الفيوز (ARB) فيها للرجوع إلى إصدار أندرويد رئيسي أقدم؛ واستخدامها على أجهزة لم يُصهر فيها الفيوز قد يسبب صهرًا لا رجعة فيه.",
                ["降级会清空数据，请提前备份重要数据。本界面下载的刷机包可用于官方 OTA 安装或 Fastboot 卡刷转线刷模式安装。"] = "الرجوع إلى إصدار أقدم يمسح البيانات، لذا خذ نسخة احتياطية مسبقًا. يمكن استخدام الحزم المنزَّلة من هذه الواجهة للتثبيت عبر OTA الرسمي أو بوضع تحويل حزمة OTA إلى Fastboot.",
                ["本功能适用于 OPPO 和一加设备，不适用于真我设备。特别鸣谢：酷安 @皓皓的小月。"] = "هذه الميزة لأجهزة OPPO وOnePlus ولا تناسب أجهزة realme. شكر خاص: Coolapk @皓皓的小月.",
                ["准备就绪"] = "جاهز",
                ["正在检测设备..."] = "جارٍ كشف الجهاز...",
                ["该项目由哔哩哔哩UP主”泡菜学不会“开发，开发此项目希望能为安卓玩机生态贡献自己的一份力量。"] = "هذا المشروع من تطوير صانع المحتوى على bilibili «泡菜学不会»، ويأمل أن يساهم في منظومة تخصيص أجهزة أندرويد.",
                ["支付宝"] = "Alipay",
                ["如果您喜欢本程序，欢迎赞赏支持，金额不限。您的支持是本程序持续免费维护和改进的动力！"] = "إن أعجبك هذا البرنامج فنرحب بدعمك بأي مبلغ. دعمكم هو ما يمكّننا من مواصلة الصيانة والتحسين المجاني للبرنامج!",
                ["虚位以待..."] = "نرحب بانضمامك...",
                ["感谢以下用户的慷慨捐赠，你们的支持是工具持续免费维护的动力！"] = "شكرًا للمستخدمين التالين على تبرعاتهم السخية، فدعمكم هو ما يبقي الأداة مجانية ومصانة باستمرار!",
                ["以及众多未留名的爱心网友，致以最诚挚的感谢！"] = "ولكل الأصدقاء الكرام الذين لم يذكروا أسماءهم، خالص الشكر والتقدير!",
                ["应用列表"] = "قائمة التطبيقات",
                ["仅"] = "",
                ["用户应用"] = "تطبيقات المستخدم فقط",
                ["支持多选应用后进行卸载、冻结、提取 APK 等批量操作。"] = "يمكنك تحديد عدة تطبيقات لإلغاء تثبيتها أو تجميدها أو استخراج APK وغيرها من العمليات الجماعية.",
                ["目前仅支持小米"] = "مدعوم حاليًا لأجهزة Xiaomi فقط",
                ["OFP文件："] = "ملف OFP:",
                ["OPS文件："] = "ملف OPS:",
                ["未解包请先切换到欧加线刷区域解包"] = "إن لم يتم الاستخراج، فبدّل أولًا إلى منطقة فلاش OPlus واستخرجه هناك",
                ["的分区："] = "الأقسام:",
                ["OCDT生成"] = "إنشاء OCDT",
                ["例如：23803"] = "مثال: 23803",
                ["变体:"] = "المتغير:",
                ["选择对应的处理器和项目号后点击生成。项目号可在解压后的售后线刷包 version_info.txt 中查看 project= 字段。"] = "اختر المعالج ورقم المشروع ثم انقر على إنشاء. يمكنك رؤية رقم المشروع في حقل project= داخل ملف version_info.txt من حزمة الخدمة المستخرجة.",
                ["分区表校验仅适用于全量包模式；通过比对刷机包中的部分底层分区与设备分区表内容，判断当前刷机包是否与设备匹配，预防刷错包导致黑砖"] = "فحص جدول الأقسام متاح فقط في وضع الحزمة الكاملة؛ يقارن بعض الأقسام منخفضة المستوى في الحزمة بجدول أقسام الجهاز لمعرفة توافقها ومنع فلاش حزمة خاطئة تؤدي إلى توقف الجهاز تمامًا.",
                ["全量包链接 or Payload.bin路径..."] = "رابط الحزمة الكاملة أو مسار Payload.bin...",
                ["云解包方案-从云端提取线刷文件"] = "الاستخراج السحابي: استخراج ملفات الفلاش من السحابة",
                ["请选择Payload.bin文件或全量包Zip文件..."] = "اختر ملف Payload.bin أو ملف ZIP للحزمة الكاملة...",
                ["请选择解包好的文件夹或解包输出路径..."] = "اختر المجلد المستخرج أو مسار الإخراج...",
                ["勾选此项将同时刷入A和B两个分区,并且可以安全的切换设备槽位"] = "عند التفعيل سيتم الفلاش على القسمين A وB معًا ويمكن تبديل Slot الجهاز بأمان",
                ["部分大分区刷不进去时可选择此模式修复super，默认刷A槽位"] = "إذا تعذّر فلاش بعض الأقسام الكبيرة فاستخدم هذا الوضع لإصلاح super، وافتراضيًا يتم الفلاش على Slot A",
                ["没有Fastboot的机型勾选这个，天玑处理器设备请勿勾选"] = "فعّل هذا الخيار للأجهزة التي لا تدعم Fastboot، ولا تفعّله لأجهزة معالجات Dimensity",
                ["ARB熔断检测"] = "كشف حالة ARB",
                ["选择一个散包文件夹或将散包拖动到此自动选择..."] = "اختر مجلد الصور المفككة أو اسحبه إلى هنا للاختيار التلقائي...",
                ["FBD模式"] = "وضع FBD",
                ["FB模式"] = "وضع FB",
                ["自动救砖模式"] = "وضع الإنقاذ التلقائي",
                ["解包Payload仅在全量包模式下可用"] = "استخراج Payload متاح فقط في وضع الحزمة الكاملة",
                ["切换至 English"] = "التبديل إلى English",
                ["Y700二代"] = "Y700 الجيل الثاني",
                ["Y700三代"] = "Y700 الجيل الثالث",
                ["Y700四代"] = "Y700 الجيل الرابع",
                ["Y700五代"] = "Y700 الجيل الخامس",
                ["选择 boot 镜像"] = "اختر صورة boot",
                ["选择 boot/init_boot 镜像"] = "اختر صورة boot/init_boot",
                ["选择 vbmeta 镜像"] = "اختر صورة vbmeta",
                ["选择 recovery 镜像"] = "اختر صورة recovery",
                ["选择 vbmeta_system 镜像"] = "اختر صورة vbmeta_system",
                ["温馨提示：全自动ROOT功能和脱机修补功能所使用的KMI补丁文件均来自ROOT管理器官方，修补方式也和官方一致，ROOT有风险，由于部分机子版本原因，若使用过程中出现无限重启卡第一屏的情况，请长按电源和音量下键尝试进入Fastboot模式，并刷入与当前设备系统版本一致的boot.img或init_boot.img文件后即可正常开机，本程序只提供云端下载与批处理服务，正确使用时变砖概率趋近与0，一切后果与本程序无关，看不懂上面的话的请勿使用本功能！！！"] = "تنبيه: ملفات تصحيح KMI المستخدمة في ميزتي ROOT التلقائي والتصحيح دون اتصال مصدرها مدير ROOT الرسمي، وطريقة التصحيح مطابقة للطريقة الرسمية. ROOT ينطوي على مخاطر؛ وبسبب اختلاف إصدارات بعض الأجهزة، إن حدثت إعادة تشغيل متكررة أو توقف عند الشاشة الأولى فاضغط مطولًا على زر التشغيل مع خفض الصوت للدخول إلى وضع Fastboot، ثم قم بفلاش ملف boot.img أو init_boot.img المطابق لإصدار نظام جهازك الحالي ليعمل الجهاز بشكل طبيعي. يقدّم هذا البرنامج خدمات التنزيل السحابي والمعالجة الدفعية فقط، واحتمال تعطّل الجهاز عند الاستخدام الصحيح يقارب الصفر، ولا يتحمل البرنامج أي مسؤولية عن أي عواقب. إن لم تفهم ما سبق فلا تستخدم هذه الميزة!!!",
                ["支持自动过滤模块文件，排除无关多余文件"] = "تتم تصفية ملفات الموديولات تلقائيًا مع استبعاد الملفات غير ذات الصلة."
            };

        private readonly Dictionary<(DependencyObject Owner, DependencyProperty Property), object?>
            _localizedOriginalValues = new();

        private UiLanguage _currentUiLanguage = UiLanguage.SimplifiedChinese;

        // Keep local values (including UnsetValue) so Chinese resumes its original styles.
        private readonly Dictionary<(DependencyObject Owner, DependencyProperty Property), object>
            _translatedLayoutOriginalValues = new();

        private static readonly DataTemplate CompactTranslatedButtonTemplate = (DataTemplate)XamlReader.Parse(
            "<DataTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'>" +
            "<Viewbox Stretch='Uniform' StretchDirection='DownOnly'>" +
            "<TextBlock Text='{Binding}' TextWrapping='NoWrap'/></Viewbox></DataTemplate>");

        private sealed class LocalizedTextState
        {
            public LocalizedTextState(string rawText)
            {
                RawText = rawText;
            }

            public string RawText { get; }
        }

        // Keep command/API identifiers separate from their translated ComboBox captions.
        private static readonly DependencyProperty LocalizedContentSourceProperty =
            DependencyProperty.RegisterAttached("LocalizedContentSource", typeof(string), typeof(MainWindow));

        private static string? GetRawLocalizedContent(ContentControl? control)
        {
            string? current = control?.Content?.ToString();
            if (control?.GetValue(LocalizedContentSourceProperty) is string raw &&
                ((EnglishUiTexts.TryGetValue(raw, out string? english) && current == english) ||
                 (JapaneseUiTexts.TryGetValue(raw, out string? japanese) && current == japanese) ||
                 (ArabicUiTexts.TryGetValue(raw, out string? arabic) && current == arabic)))
            {
                return raw;
            }
            return current;
        }

        private static string LanguagePreferencePath =>
            Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "VioletTool",
                "ui-language.txt");

        // Maps a UI language to the culture used for culture-sensitive formatting.
        private static string CultureNameFor(UiLanguage language) => language switch
        {
            UiLanguage.English => "en-US",
            UiLanguage.Japanese => "ja-JP",
            UiLanguage.Arabic => "ar",
            _ => "zh-CN"
        };

        // Maps a culture name back to a UI language; used when reading the saved preference.
        private static bool TryParseCultureName(string cultureName, out UiLanguage language)
        {
            switch (cultureName.Trim().ToLowerInvariant())
            {
                case "zh":
                case "zh-cn":
                    language = UiLanguage.SimplifiedChinese;
                    return true;
                case "en":
                case "en-us":
                    language = UiLanguage.English;
                    return true;
                case "ja":
                case "ja-jp":
                    language = UiLanguage.Japanese;
                    return true;
                case "ar":
                case "ar-sa":
                case "ar-ae":
                case "ar-eg":
                    language = UiLanguage.Arabic;
                    return true;
                default:
                    language = UiLanguage.SimplifiedChinese;
                    return false;
            }
        }

        // Returns the translation table for the language, or null when the Chinese source
        // strings are already the text that should be displayed.
        private static IReadOnlyDictionary<string, string>? TextsFor(UiLanguage language) =>
            language switch
            {
                UiLanguage.English => EnglishUiTexts,
                UiLanguage.Japanese => JapaneseUiTexts,
                UiLanguage.Arabic => ArabicUiTexts,
                _ => null
            };

        // Chinese is the source language: the XAML and code already contain those strings,
        // so the UI is restored to its original values instead of being translated.
        private bool NeedsTranslation => _currentUiLanguage != UiLanguage.SimplifiedChinese;

        // The window is authored with Microsoft YaHei UI, a Simplified Chinese face. Under it
        // Japanese kana fall back to whatever font Windows substitutes, which looks wrong to a
        // Japanese reader, so the Japanese UI is switched to a Japanese face that still covers the
        // Chinese characters used for device names and other pass-through text.
        //
        // Note: the sidebar column width deliberately stays at its authored 130px. Widening it
        // for longer translated labels shifts and narrows the whole content area (the right-hand
        // cards lose ~26px and the inner columns ~46px), which visibly unsettles the layout.
        private static string? UiFontFamilyFor(UiLanguage language) => language switch
        {
            UiLanguage.Japanese => "Yu Gothic UI, Microsoft YaHei UI",
            // Segoe UI / Tahoma carry the Arabic glyphs and joining forms; Microsoft YaHei UI still
            // covers the Chinese pass-through text (device names, brands, log output).
            UiLanguage.Arabic => "Segoe UI, Tahoma, Microsoft YaHei UI",
            _ => null
        };

        // The original font family of every element this class restyles, so Chinese can be
        // restored exactly as authored.
        private readonly Dictionary<DependencyObject, object> _translatedFontOriginalValues = new();

        // Cycles 简体中文 -> English -> 日本語 -> العربية -> 简体中文.
        private static UiLanguage NextLanguage(UiLanguage current) => current switch
        {
            UiLanguage.SimplifiedChinese => UiLanguage.English,
            UiLanguage.English => UiLanguage.Japanese,
            UiLanguage.Japanese => UiLanguage.Arabic,
            _ => UiLanguage.SimplifiedChinese
        };

        // Arabic is read right-to-left, so the whole window is mirrored while it is active.
        private static bool UsesRightToLeftLayout(UiLanguage language) => language == UiLanguage.Arabic;

        // The original local FlowDirection of every element this class mirrors or pins to
        // left-to-right, so the authored layout can be restored exactly.
        private readonly Dictionary<DependencyObject, object> _flowDirectionOriginalValues = new();

        private void InitializeLanguageUi()
        {
            _currentUiLanguage = LoadLanguagePreference();
            ApplyUiLanguage(_currentUiLanguage, persist: false);
            ContentRendered += (_, _) =>
            {
                if (NeedsTranslation)
                {
                    TranslateUiTree(this);
                    RefreshDynamicLocalizedUi();
                    ApplyTranslatedLayout(this);
                }
            };
        }

        private void LanguageSwitchButton_Click(object sender, RoutedEventArgs e)
        {
            ApplyUiLanguage(NextLanguage(_currentUiLanguage), persist: true);
        }

        private void ApplyUiLanguage(UiLanguage language, bool persist)
        {
            RestoreLocalizedValues();

            _currentUiLanguage = language;
            string cultureName = CultureNameFor(language);
            CultureInfo uiCulture = CultureInfo.GetCultureInfo(cultureName);
            CultureInfo.DefaultThreadCurrentUICulture = uiCulture;
            Thread.CurrentThread.CurrentUICulture = uiCulture;
            // WPF substitutes digits according to the text language (Arabic can turn 0-9 into
            // Arabic-Indic digits), which would alter serial numbers, IP addresses, ports and
            // sizes. The Arabic UI therefore keeps a Latin text language tag; the UI culture above
            // is still Arabic.
            Language = XmlLanguage.GetLanguage(UsesRightToLeftLayout(language) ? "en-US" : cultureName);

            if (NeedsTranslation)
            {
                TranslateUiTree(this);
            }

            RefreshDynamicLocalizedUi();
            UpdateLanguageSwitchButton();

            if (NeedsTranslation)
            {
                ApplyTranslatedLayout(this);
            }

            if (persist)
            {
                SaveLanguagePreference(language);
            }
        }

        // Applies the font adjustment that translated texts need. Runs after the tree walk so
        // that every element has already been visited.
        private void ApplyTranslatedLayout(DependencyObject root)
        {
            ApplyUiFont(root);
            ApplyFlowDirection(root);
        }

        // Mirrors the window for right-to-left languages. Icons, images, the battery gauge and
        // text boxes (logs, file paths, URLs, command output) are pinned back to left-to-right so
        // that artwork is not flipped and technical text keeps its natural order.
        private void ApplyFlowDirection(DependencyObject root)
        {
            if (!UsesRightToLeftLayout(_currentUiLanguage))
            {
                return;
            }

            if (root is FrameworkElement rootElement)
            {
                SetFlowDirectionValue(rootElement, System.Windows.FlowDirection.RightToLeft);
            }

            var pending = new Stack<DependencyObject>();
            var visited = new HashSet<DependencyObject>();
            pending.Push(root);

            while (pending.Count > 0)
            {
                DependencyObject current = pending.Pop();
                if (!visited.Add(current))
                {
                    continue;
                }

                if (current is FrameworkElement element && !ReferenceEquals(element, root) &&
                    ShouldStayLeftToRight(element))
                {
                    SetFlowDirectionValue(element, System.Windows.FlowDirection.LeftToRight);
                }

                foreach (object child in LogicalTreeHelper.GetChildren(current))
                {
                    if (child is DependencyObject dependencyChild)
                    {
                        pending.Push(dependencyChild);
                    }
                }

                if (current is Visual or System.Windows.Media.Media3D.Visual3D)
                {
                    int visualChildCount = VisualTreeHelper.GetChildrenCount(current);
                    for (int index = 0; index < visualChildCount; index++)
                    {
                        pending.Push(VisualTreeHelper.GetChild(current, index));
                    }
                }
            }
        }

        private static bool ShouldStayLeftToRight(FrameworkElement element)
        {
            // SvgViewbox (SharpVectors) is matched by name so that this file does not need a
            // reference to the SVG library.
            return element is System.Windows.Controls.Image or System.Windows.Controls.TextBox or
                       System.Windows.Controls.RichTextBox ||
                   element.GetType().Name is "SvgViewbox" or "HorizontalBattery";
        }

        private void SetFlowDirectionValue(FrameworkElement element, System.Windows.FlowDirection direction)
        {
            if (BindingOperations.IsDataBound(element, FrameworkElement.FlowDirectionProperty))
            {
                return;
            }

            if (!_flowDirectionOriginalValues.ContainsKey(element))
            {
                _flowDirectionOriginalValues.Add(
                    element,
                    element.ReadLocalValue(FrameworkElement.FlowDirectionProperty));
            }

            element.SetCurrentValue(FrameworkElement.FlowDirectionProperty, direction);
        }

        private void ApplyUiFont(DependencyObject root)
        {
            string? fontFamily = UiFontFamilyFor(_currentUiLanguage);
            if (fontFamily == null)
            {
                return;
            }

            var font = new System.Windows.Media.FontFamily(fontFamily);
            var pending = new Stack<DependencyObject>();
            var visited = new HashSet<DependencyObject>();
            pending.Push(root);

            while (pending.Count > 0)
            {
                DependencyObject current = pending.Pop();
                if (!visited.Add(current))
                {
                    continue;
                }

                if (current is TextBlock or System.Windows.Controls.TextBox or Run
                    or System.Windows.Controls.Control &&
                    !BindingOperations.IsDataBound(current, TextElement.FontFamilyProperty))
                {
                    if (!_translatedFontOriginalValues.ContainsKey(current))
                    {
                        _translatedFontOriginalValues.Add(current, current.ReadLocalValue(TextElement.FontFamilyProperty));
                    }

                    current.SetCurrentValue(TextElement.FontFamilyProperty, font);
                }

                foreach (object child in LogicalTreeHelper.GetChildren(current))
                {
                    if (child is DependencyObject dependencyChild)
                    {
                        pending.Push(dependencyChild);
                    }
                }

                if (current is Visual or System.Windows.Media.Media3D.Visual3D)
                {
                    int visualChildCount = VisualTreeHelper.GetChildrenCount(current);
                    for (int index = 0; index < visualChildCount; index++)
                    {
                        pending.Push(VisualTreeHelper.GetChild(current, index));
                    }
                }
            }
        }

        private void TranslateUiTree(DependencyObject root)
        {
            var pending = new Stack<DependencyObject>();
            var visited = new HashSet<DependencyObject>();
            pending.Push(root);

            while (pending.Count > 0)
            {
                DependencyObject current = pending.Pop();
                if (!visited.Add(current))
                {
                    continue;
                }

                TranslateObject(current);

                // HandyControl items and rich headers are not reliably logical/visual
                // children before their templates have been materialized at startup.
                if (current is HandyControl.Controls.SimpleItemsControl simpleItems)
                {
                    foreach (object item in simpleItems.Items)
                    {
                        if (item is DependencyObject dependencyItem)
                            pending.Push(dependencyItem);
                    }
                }
                if (current is HandyControl.Controls.HeaderedSimpleItemsControl headered &&
                    headered.Header is DependencyObject header)
                {
                    pending.Push(header);
                }

                foreach (object child in LogicalTreeHelper.GetChildren(current))
                {
                    if (child is DependencyObject dependencyChild)
                    {
                        pending.Push(dependencyChild);
                    }
                }

                if (current is Visual or System.Windows.Media.Media3D.Visual3D)
                {
                    int visualChildCount = VisualTreeHelper.GetChildrenCount(current);
                    for (int index = 0; index < visualChildCount; index++)
                    {
                        pending.Push(VisualTreeHelper.GetChild(current, index));
                    }
                }
            }
        }

        private void TranslateObject(DependencyObject target)
        {
            if (target is ComboBox { Name: "EdlResetComboBox", SelectedIndex: -1 } resetCombo)
            {
                TranslateProperty(resetCombo, ComboBox.TextProperty);
            }

            if (target is Window)
            {
                TranslateProperty(target, Window.TitleProperty);
            }

            if (target is TextBlock textBlock)
            {
                if (textBlock.Tag is LocalizedTextState)
                {
                    RefreshDynamicTextBlock(textBlock);
                }
                else
                {
                    TranslateProperty(target, TextBlock.TextProperty);
                }
            }

            if (target is Run)
            {
                TranslateProperty(target, Run.TextProperty);
            }

            if (target is ContentControl)
            {
                TranslateProperty(target, ContentControl.ContentProperty);
            }

            if (target is HeaderedContentControl)
            {
                TranslateProperty(target, HeaderedContentControl.HeaderProperty);
            }

            if (target is HeaderedItemsControl)
            {
                TranslateProperty(target, HeaderedItemsControl.HeaderProperty);
            }

            if (target is HandyControl.Controls.HeaderedSimpleItemsControl)
            {
                TranslateProperty(
                    target,
                    HandyControl.Controls.HeaderedSimpleItemsControl.HeaderProperty);
            }

            if (target is FrameworkElement)
            {
                TranslateProperty(target, ToolTipService.ToolTipProperty);
            }
        }

        private void TranslateProperty(DependencyObject owner, DependencyProperty property)
        {
            if (BindingOperations.IsDataBound(owner, property))
            {
                return;
            }

            IReadOnlyDictionary<string, string>? texts = TextsFor(_currentUiLanguage);
            if (texts == null)
            {
                return;
            }

            object originalValue = owner.GetValue(property);
            if (originalValue is not string sourceText ||
                !texts.TryGetValue(sourceText, out string? translatedText))
            {
                return;
            }

            var key = (owner, property);
            if (!_localizedOriginalValues.ContainsKey(key))
            {
                _localizedOriginalValues.Add(key, originalValue);
            }

            if (property == ContentControl.ContentProperty)
            {
                owner.SetValue(LocalizedContentSourceProperty, sourceText);
            }
            owner.SetCurrentValue(property, translatedText);

            // Latin and Japanese labels can be wider than the Chinese originals they replace,
            // so shrink them to fit instead of letting them overflow their button or label.
            if (property == ContentControl.ContentProperty &&
                owner is System.Windows.Controls.Primitives.ButtonBase button &&
                button.ContentTemplate == null && button.ContentTemplateSelector == null &&
                !BindingOperations.IsDataBound(button, ContentControl.ContentTemplateProperty))
            {
                SetTranslatedLayoutValue(button, ContentControl.ContentTemplateProperty,
                    CompactTranslatedButtonTemplate);
                SetTranslatedLayoutValue(button, UIElement.ClipToBoundsProperty, true);
            }

            if (property == TextBlock.TextProperty && owner is TextBlock label &&
                label.TextWrapping == TextWrapping.NoWrap)
            {
                SetTranslatedLayoutValue(label, TextBlock.TextTrimmingProperty, TextTrimming.CharacterEllipsis);
                SetTranslatedLayoutValue(label, UIElement.ClipToBoundsProperty, true);
            }
        }

        private void SetTranslatedLayoutValue(DependencyObject owner, DependencyProperty property, object value)
        {
            if (BindingOperations.IsDataBound(owner, property)) return;
            var key = (owner, property);
            if (!_translatedLayoutOriginalValues.ContainsKey(key))
                _translatedLayoutOriginalValues.Add(key, owner.ReadLocalValue(property));
            owner.SetCurrentValue(property, value);
        }

        private string LocalizeUiText(string sourceText)
        {
            IReadOnlyDictionary<string, string>? texts = TextsFor(_currentUiLanguage);
            if (texts == null)
            {
                return sourceText;
            }

            if (texts.TryGetValue(sourceText, out string? translatedText))
            {
                return translatedText;
            }

            const string detectionFailurePrefix = "检测失败:";
            if (sourceText.StartsWith(detectionFailurePrefix, StringComparison.Ordinal))
            {
                return LocalizeUiText("检测失败") + sourceText[(detectionFailurePrefix.Length - 1)..];
            }

            return sourceText;
        }

        private void SetLocalizedText(TextBlock textBlock, string rawText)
        {
            textBlock.Tag = new LocalizedTextState(rawText);
            textBlock.Text = LocalizeUiText(rawText);
        }

        private static string GetRawLocalizedText(TextBlock textBlock)
        {
            return textBlock.Tag is LocalizedTextState state
                ? state.RawText
                : textBlock.Text;
        }

        private void RefreshDynamicLocalizedUi()
        {
            RefreshDynamicTextBlock(DeviceStatusText);
            RefreshDynamicTextBlock(ConnectionTypeText);
            RefreshDynamicTextBlock(UnlockStatusText);
            RefreshDynamicTextBlock(ABPartitionText);
            RefreshDynamicTextBlock(SelinuxStatusText);
            RefreshDynamicTextBlock(BottomConnectionTypeText);
            RefreshDynamicTextBlock(BroadcastNoticeTextBlock);

            if (_activeBroadcastNotice != null)
            {
                string localizedNotice = LocalizeUiText(_activeBroadcastNotice.Text);
                BroadcastNoticeHost.ToolTip = _activeBroadcastNotice.Url == null
                    ? localizedNotice
                    : $"{localizedNotice}\n{LocalizeUiText("点击打开链接")}";
            }
        }

        private void RefreshDynamicTextBlock(TextBlock? textBlock)
        {
            if (textBlock?.Tag is LocalizedTextState state)
            {
                textBlock.Text = LocalizeUiText(state.RawText);
            }
        }

        private void RestoreLocalizedValues()
        {
            foreach (var item in _flowDirectionOriginalValues)
            {
                if (item.Value == DependencyProperty.UnsetValue)
                    item.Key.ClearValue(FrameworkElement.FlowDirectionProperty);
                else
                    item.Key.SetCurrentValue(FrameworkElement.FlowDirectionProperty, item.Value);
            }
            _flowDirectionOriginalValues.Clear();

            foreach (var item in _translatedFontOriginalValues)
            {
                if (item.Value == DependencyProperty.UnsetValue)
                    item.Key.ClearValue(TextElement.FontFamilyProperty);
                else
                    item.Key.SetCurrentValue(TextElement.FontFamilyProperty, item.Value);
            }
            _translatedFontOriginalValues.Clear();

            foreach (var item in _translatedLayoutOriginalValues)
            {
                if (item.Value == DependencyProperty.UnsetValue)
                    item.Key.Owner.ClearValue(item.Key.Property);
                else
                    item.Key.Owner.SetCurrentValue(item.Key.Property, item.Value);
            }
            _translatedLayoutOriginalValues.Clear();

            foreach (KeyValuePair<(DependencyObject Owner, DependencyProperty Property), object?> item
                     in _localizedOriginalValues)
            {
                if (item.Key.Property == ComboBox.TextProperty &&
                    item.Key.Owner is ComboBox { SelectedIndex: >= 0 })
                    continue;
                item.Key.Owner.SetCurrentValue(item.Key.Property, item.Value);
                if (item.Key.Property == ContentControl.ContentProperty)
                    item.Key.Owner.ClearValue(LocalizedContentSourceProperty);
            }

            _localizedOriginalValues.Clear();
        }

        private void UpdateLanguageSwitchButton()
        {
            // The label shows the language that is currently active, so it never reads as the
            // wrong language. The tooltip names the language the next click will switch to.
            (string label, string currentName, string nextName) = _currentUiLanguage switch
            {
                UiLanguage.SimplifiedChinese => ("中", "简体中文", "English"),
                UiLanguage.English => ("EN", "English", "日本語"),
                UiLanguage.Japanese => ("日", "日本語", "العربية"),
                _ => ("ع", "العربية", "简体中文")
            };

            LanguageSwitchLabel.Text = label;
            string description = _currentUiLanguage switch
            {
                UiLanguage.SimplifiedChinese => $"当前：{currentName}，点击切换至 {nextName}",
                UiLanguage.Japanese => $"現在の言語：{currentName}。クリックで {nextName} に切り替え",
                UiLanguage.Arabic => $"اللغة الحالية: {currentName} — انقر للتبديل إلى {nextName}",
                _ => $"Current: {currentName} — click for {nextName}"
            };
            LanguageSwitchButton.ToolTip = description;
            LanguageSwitchButton.SetValue(
                AutomationProperties.NameProperty,
                description);
        }

        private static UiLanguage LoadLanguagePreference()
        {
            try
            {
                if (File.Exists(LanguagePreferencePath))
                {
                    string savedValue = File.ReadAllText(LanguagePreferencePath).Trim();
                    if (TryParseCultureName(savedValue, out UiLanguage savedLanguage))
                    {
                        return savedLanguage;
                    }
                }
            }
            catch
            {
                // Preference read failures should never prevent the main window from opening.
            }

            return UiLanguage.SimplifiedChinese;
        }

        private static void SaveLanguagePreference(UiLanguage language)
        {
            try
            {
                string? directory = Path.GetDirectoryName(LanguagePreferencePath);
                if (!string.IsNullOrWhiteSpace(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                File.WriteAllText(LanguagePreferencePath, CultureNameFor(language));
            }
            catch
            {
                // The language still changes for this session if the preference cannot be saved.
            }
        }
    }
}
