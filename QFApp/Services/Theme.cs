using Microsoft.Maui.Graphics;

namespace QFApp.Services;

/// <summary>
/// 全局设计 token —— 换皮肤只改这一个文件。
///
/// 配色取自 assets/qfxy.png（数据大师品牌图）：
///   玉绿球体  + 米金高光 + 深青细线 + 红/蓝/绿三色彩带（对应红波/蓝波/绿波）
/// </summary>
public static class Theme
{
    /// <summary>应用显示名（改名只改这一处 + QFApp.csproj 的 ApplicationTitle）</summary>
    public const string AppTitle = "AI数据大师";
    public const string AppSlogan = "本地离线计算 · 逍遥规则引擎";

    /// <summary>构建标记：每次出包改这里，界面和安装的包能对上号。</summary>
    public const string BuildStamp = "2026.12.04-2229";

    // ---- 主题配色：可选多套，存 Preferences（ui_theme）=----
    public static readonly (string Key, string Name, string Hex)[] Presets =
    {
        ("green", "玉绿", "#1F8A6B"),
        ("blue", "海蓝", "#2F6BFF"),
        ("purple", "紫罗兰", "#6A3FD1"),
        ("orange", "暖橙", "#F06A00"),
        ("red", "朱红", "#D93025"),
        ("teal", "青碧", "#0A9CA0"),
        ("pink", "樱粉", "#D63384"),
        ("gold", "流金", "#B8860B"),
        ("navy", "深蓝", "#1B3A8B"),
        ("ink", "墨黑", "#3A3F47"),
    };

    public static string CurrentTheme
    {
        get
        {
            try { return Microsoft.Maui.Storage.Preferences.Get("ui_theme", "green"); }
            catch { return "green"; }
        }
    }

    private static Color BaseColor()
    {
        string key = CurrentTheme;
        foreach (var p in Presets)
            if (p.Key == key) return Color.FromArgb(p.Hex);
        return Color.FromArgb("#1F8A6B");
    }

    private static Color Mix(Color a, Color b, double t)
    {
        return new Color(
            (float)(a.Red + (b.Red - a.Red) * t),
            (float)(a.Green + (b.Green - a.Green) * t),
            (float)(a.Blue + (b.Blue - a.Blue) * t));
    }

    // ---- 品牌色（随主题切换）----
    public static Color Primary => BaseColor();
    public static Color PrimaryDark => Mix(BaseColor(), Colors.Black, 0.28);
    public static Color PrimarySoft => Mix(BaseColor(), Colors.White, 0.88);
    public static Color PrimaryLine => Mix(BaseColor(), Colors.White, 0.72);

    // ---- 金色（云纹/描边/特码）----
    public static readonly Color Gold = Color.FromArgb("#C9A227");
    public static readonly Color GoldSoft = Color.FromArgb("#FBF3DC");

    // ---- 底色 / 卡片 ----
    public static readonly Color PageBackground = Color.FromArgb("#F6F4EC");
    public static readonly Color CardBackground = Color.FromArgb("#FFFFFF");
    public static readonly Color CardStroke = Color.FromArgb("#E7E3D6");
    public static readonly Color IconBackground = Color.FromArgb("#EEF3EF");

    // ---- 文字 ----
    public static readonly Color TitleText = Color.FromArgb("#1E2A26");
    public static readonly Color BodyText = Color.FromArgb("#44524C");
    public static readonly Color SubText = Color.FromArgb("#7A8C85");
    public static readonly Color MutedText = Color.FromArgb("#B9C4BE");

    // ---- 语义色 ----
    public static readonly Color Danger = Color.FromArgb("#B3121A");
    public static readonly Color Success = Color.FromArgb("#2E9E5B");
    public static readonly Color Warning = Color.FromArgb("#C9A227");

    // ---- 尺寸 ----
    public const int RadiusCard = 14;
    public const int RadiusIcon = 10;
    public const int RadiusChip = 6;
    public const double PagePadding = 16;
    public const double SectionGap = 18;

    // ---- 字号 ----
    public const double FontHero = 26;
    public const double FontTitle = 17;
    public const double FontBody = 14;
    public const double FontSub = 12;

    // ---- 号码球配色（红波/蓝波/绿波 + 特码），取自品牌图三色彩带 ----
    public static readonly Color BallRed = Color.FromArgb("#C8322B");
    public static readonly Color BallBlue = Color.FromArgb("#1B3C8C");
    public static readonly Color BallGreen = Color.FromArgb("#2E9E5B");
    public static readonly Color BallSpecial = Color.FromArgb("#C9A227");
    public static readonly Color BallIdle = Color.FromArgb("#E7E3D6");
}
