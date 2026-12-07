using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Xml.Linq;

namespace WpfApp1;

// Supply only the UI fields used by the production translator. No device I/O is started.
public partial class MainWindow : Window
{
    private readonly TextBlock DeviceStatusText = new();
    private readonly TextBlock ConnectionTypeText = new();
    private readonly TextBlock UnlockStatusText = new();
    private readonly TextBlock ABPartitionText = new();
    private readonly TextBlock SelinuxStatusText = new();
    private readonly TextBlock BottomConnectionTypeText = new();
    private readonly TextBlock BroadcastNoticeTextBlock = new();
    private readonly TextBlock LanguageSwitchLabel = new();
    private readonly Button LanguageSwitchButton = new();
    private readonly Border BroadcastNoticeHost = new();
    private Notice? _activeBroadcastNotice = null;
    private sealed record Notice(string Text, string? Url);

    public static void RunChecks()
    {
        void Check(bool condition, string message)
        {
            if (!condition) throw new InvalidOperationException(message);
        }

        Check(EnglishUiTexts.Keys.All(JapaneseUiTexts.ContainsKey), "A source key is missing in Japanese.");
        Check(JapaneseUiTexts.Keys.All(ArabicUiTexts.ContainsKey), "A source key is missing in Arabic: " +
              string.Join(" | ", JapaneseUiTexts.Keys.Where(k => !ArabicUiTexts.ContainsKey(k))));
        Check(ArabicUiTexts.Where(item => item.Value.Length == 0)
              .All(item => item.Key is "仅" or "特别"), "Only fragment keys may have an empty Arabic caption.");
        var unchangedNames = new HashSet<string>(StringComparer.Ordinal)
        {
            "紫色放大镜", "泡菜", "昔日", "皓皓的小月", "仁济", "王听", "月饼", "白纸", "波仔",
            "老板来十斤爱情回家喂猪", "林夕", "落魄鱼", "萌混果宫", "匿名网友子旋", "王小桃", "小洺", "云", "曜日"
        };
        var xaml = XDocument.Load(System.IO.Path.Combine(AppContext.BaseDirectory, "MainWindow.xaml"));
        var captions = new HashSet<string> { "Text", "Content", "Header", "ToolTip", "Title" };
        var missing = xaml.Descendants().Attributes()
            .Where(a => captions.Contains(a.Name.LocalName) && !a.Value.StartsWith('{'))
            .Select(a => a.Value)
            .Where(v => v.Any(c => c >= '\u4e00' && c <= '\u9fff'))
            .Where(v => !JapaneseUiTexts.ContainsKey(v) && !unchangedNames.Contains(v)).Distinct().ToArray();
        Check(missing.Length == 0, "Untranslated XAML captions: " + string.Join(" | ", missing));
        var missingArabic = xaml.Descendants().Attributes()
            .Where(a => captions.Contains(a.Name.LocalName) && !a.Value.StartsWith('{'))
            .Select(a => a.Value)
            .Where(v => v.Any(c => c >= '\u4e00' && c <= '\u9fff'))
            .Where(v => !ArabicUiTexts.ContainsKey(v) && !unchangedNames.Contains(v)).Distinct().ToArray();
        Check(missingArabic.Length == 0, "Untranslated Arabic XAML captions: " + string.Join(" | ", missingArabic));
        var missingArabicRuns = xaml.Descendants().Where(e => e.Name.LocalName == "Run")
            .Select(e => e.Attribute("Text")?.Value)
            .Where(v => v != null && v.Any(c => c >= '\u4e00' && c <= '\u9fff'))
            .Where(v => !ArabicUiTexts.ContainsKey(v!) && !unchangedNames.Contains(v!)).Distinct().ToArray();
        Check(missingArabicRuns.Length == 0, "Untranslated Arabic XAML runs: " + string.Join(" | ", missingArabicRuns));
        Check(TryParseCultureName("ja-JP", out var japanese) && japanese == UiLanguage.Japanese, "Japanese preference failed.");
        Check(TryParseCultureName("zh-CN", out var chinese) && chinese == UiLanguage.SimplifiedChinese, "Chinese preference failed.");
        Check(TryParseCultureName("ar", out var arabic) && arabic == UiLanguage.Arabic, "Arabic preference failed.");
        Check(TryParseCultureName("ar-SA", out var arabicSaudi) && arabicSaudi == UiLanguage.Arabic, "Regional Arabic preference failed.");
        Check(CultureNameFor(UiLanguage.Arabic) == "ar" && TryParseCultureName(CultureNameFor(UiLanguage.Arabic), out _), "Arabic preference does not round-trip.");
        Check(!TryParseCultureName("unknown", out var fallback) && fallback == UiLanguage.SimplifiedChinese, "Invalid preference fallback failed.");
        Check(NextLanguage(UiLanguage.SimplifiedChinese) == UiLanguage.English &&
              NextLanguage(UiLanguage.English) == UiLanguage.Japanese &&
              NextLanguage(UiLanguage.Japanese) == UiLanguage.Arabic &&
              NextLanguage(UiLanguage.Arabic) == UiLanguage.SimplifiedChinese, "Language cycle failed.");

        var window = new MainWindow();
        var panel = new StackPanel();
        var inherited = new TextBlock { Text = "设备信息" };
        var explicitFont = new TextBlock { Text = "设备信息", FontFamily = new FontFamily("Consolas") };
        var logBox = new System.Windows.Controls.TextBox { Text = "log" };
        var icon = new System.Windows.Controls.Image();
        var combo = new ComboBox();
        var commands = new[] { "联发科", "重启到系统", "重启到EDL", "重启到Recovery", "重启到FastbootD", "云解包方案-从云端提取线刷文件", "联想" }
            .Select(text => new ComboBoxItem { Content = text }).ToArray();
        foreach (var command in commands) combo.Items.Add(command);
        panel.Children.Add(inherited);
        panel.Children.Add(explicitFont);
        panel.Children.Add(combo);
        panel.Children.Add(logBox);
        panel.Children.Add(icon);
        window.Content = panel;
        window.SetLocalizedText(window.DeviceStatusText, "已连接");
        for (int cycle = 0; cycle < 2; cycle++)
        {
            window.ApplyUiLanguage(UiLanguage.English, persist: false);
            window.ApplyUiLanguage(UiLanguage.Japanese, persist: false);
            Check(inherited.Text == "端末情報", "Japanese caption not displayed.");
            Check(window.DeviceStatusText.Text == "接続済み", "Dynamic status not translated.");
            Check(window.LocalizeUiText("检测失败: example") == "検出に失敗しました: example", "Error punctuation was lost.");
            Check(window.LanguageSwitchButton.ToolTip.ToString()!.StartsWith("現在の言語"), "Language tooltip not Japanese.");
            foreach (var command in commands)
            {
                string raw = GetRawLocalizedContent(command)!;
                Check(command.Content.ToString() == JapaneseUiTexts[raw], "ComboBox caption not translated.");
            }
            Check(GetRawLocalizedContent(commands[0]) == "联发科", "OCDT processor identifier changed.");
            Check(GetRawLocalizedContent(commands[^1]) == "联想", "ROM API brand identifier changed.");
            window.ApplyUiLanguage(UiLanguage.Arabic, persist: false);
            Check(inherited.Text == "معلومات الجهاز", "Arabic caption not displayed.");
            Check(window.DeviceStatusText.Text == "متصل", "Dynamic status not translated to Arabic.");
            Check(window.LocalizeUiText("检测失败: example") == "فشل الكشف: example", "Arabic error punctuation was lost.");
            Check(window.LanguageSwitchButton.ToolTip.ToString()!.StartsWith("اللغة الحالية"), "Language tooltip not Arabic.");
            Check(window.FlowDirection == System.Windows.FlowDirection.RightToLeft, "Arabic window was not mirrored.");
            Check(logBox.FlowDirection == System.Windows.FlowDirection.LeftToRight, "Text boxes must stay left-to-right.");
            Check(icon.FlowDirection == System.Windows.FlowDirection.LeftToRight, "Images must not be mirrored.");
            Check(inherited.FontFamily.Source.StartsWith("Segoe UI"), "Arabic font was not applied.");
            foreach (var command in commands)
            {
                string raw = GetRawLocalizedContent(command)!;
                Check(command.Content.ToString() == ArabicUiTexts[raw], "ComboBox caption not translated to Arabic.");
            }
            Check(GetRawLocalizedContent(commands[0]) == "联发科", "OCDT processor identifier changed (Arabic).");
            Check(GetRawLocalizedContent(commands[^1]) == "联想", "ROM API brand identifier changed (Arabic).");
            window.ApplyUiLanguage(UiLanguage.SimplifiedChinese, persist: false);
            Check(window.FlowDirection == System.Windows.FlowDirection.LeftToRight, "Chinese window must be left-to-right.");
            Check(window.ReadLocalValue(FrameworkElement.FlowDirectionProperty) == DependencyProperty.UnsetValue, "Window FlowDirection was not restored.");
            Check(logBox.ReadLocalValue(FrameworkElement.FlowDirectionProperty) == DependencyProperty.UnsetValue, "Text box FlowDirection was not restored.");
            Check(icon.ReadLocalValue(FrameworkElement.FlowDirectionProperty) == DependencyProperty.UnsetValue, "Image FlowDirection was not restored.");
            Check(inherited.Text == "设备信息", "Chinese caption was not restored.");
            Check(inherited.ReadLocalValue(TextBlock.FontFamilyProperty) == DependencyProperty.UnsetValue, "Font inheritance was not restored.");
            Check(explicitFont.FontFamily.Source == "Consolas", "Explicit font was not restored.");
        }
        window.ApplyUiLanguage(UiLanguage.Japanese, persist: false);
        commands[0].Content = "new dynamic value";
        Check(GetRawLocalizedContent(commands[0]) == "new dynamic value", "Raw content helper returned a stale value.");
        window.Close();
        Console.WriteLine($"PASS: {JapaneseUiTexts.Count} Japanese and {ArabicUiTexts.Count} Arabic entries; XAML coverage, language cycling, RTL layout, identifiers, preferences and fonts.");
    }
}

internal static class Program
{
    [STAThread]
    private static void Main() => MainWindow.RunChecks();
}
