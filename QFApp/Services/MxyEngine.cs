using System;
using System.Collections.Generic;
using System.Linq;

namespace QFApp.Services;

// MXY 单特类计算内核（纯 C#，不依赖 MAUI，便于单测/移植）
//
// 已验证的规则（对照 MXY 实测输出）：
//   号码类公式结果 = (Σ各属性取值 + 常量) mod 49   （余 0 记 49）
//   属性：合=各位数字和、合尾=合%10、尾=n%10、头=n/10、段=ceil(n/7)、
//         肖=((n-1)%12)+1（相对值，1=当年生肖）、波=红0蓝1绿2
//         肖位=实际生肖（鼠1…猪12），随年份旋转
//         五行=按甲子偏移取源码表（60 年一轮）
//
// 2026-12-01 由 Dth742 源码 + MXY 实测输出双向确认：
//   生肖只是“数字”（01肖…12肖），永不随年份变；
//   肖位是“实际生肖”（鼠…猪），必须随年份旋转；
//   波色永不变化；五行按甲子旋转。详见 MXY逆向笔记.md 末节。
//   结果综合：每组 N 行 → 取组内出现次数 ≥ minCount 的号码 → 跨组累计
public static class MxyEngine
{
    // 平码位置序号
    private static readonly string[] CN = { "一", "二", "三", "四", "五", "六" };

    // 生肖显示名：按年份取（1=当年生肖，2=往前一位 …）。2026 马年 → 马蛇龙兔虎牛鼠猪狗鸡猴羊
    public static string[] ShengXiaoNames(int year)
    {
        string[] all = { "鼠", "牛", "虎", "兔", "龙", "蛇", "马", "羊", "猴", "鸡", "狗", "猪" };
        int r = YearRank(year);
        string[] res = new string[12];
        for (int i = 0; i < 12; i++) res[i] = all[(r - 1 - i + 24) % 12];
        return res;
    }

    /// <summary>当年生肖在「鼠1…猪12」里的排名。2020 鼠年 → 1，2026 马年 → 7。</summary>
    public static int YearRank(int year) => ((year - 2020) % 12 + 12) % 12 + 1;

    /// <summary>
    /// 农历年（生肖年）判定：以**春节（正月初一）**为界。春节前仍算上一年。
    /// 2027 春节 = 2 月 6 日，所以 2027-01-xx 的开奖仍按 2026 马年算，2027-02-06 起才转羊年。
    /// </summary>
    public static int LunarYear(DateTime d)
    {
        int y = d.Year;
        try
        {
            DateTime cny = SpringFestival(y);
            if (cny != DateTime.MinValue && d.Date < cny.Date) return y - 1;
        }
        catch { }
        return y;
    }

    /// <summary>春节（正月初一）公历日期表，2020~2045；查不到返回 DateTime.MinValue。</summary>
    public static DateTime SpringFestival(int year)
    {
        int m = 0, day = 0;
        switch (year)
        {
            case 2020: m = 1; day = 25; break;
            case 2021: m = 2; day = 12; break;
            case 2022: m = 2; day = 1; break;
            case 2023: m = 1; day = 22; break;
            case 2024: m = 2; day = 10; break;
            case 2025: m = 1; day = 29; break;
            case 2026: m = 2; day = 17; break;
            case 2027: m = 2; day = 6; break;
            case 2028: m = 1; day = 26; break;
            case 2029: m = 2; day = 13; break;
            case 2030: m = 2; day = 3; break;
            case 2031: m = 1; day = 23; break;
            case 2032: m = 2; day = 11; break;
            case 2033: m = 1; day = 31; break;
            case 2034: m = 2; day = 19; break;
            case 2035: m = 2; day = 8; break;
            case 2036: m = 1; day = 28; break;
            case 2037: m = 2; day = 15; break;
            case 2038: m = 2; day = 4; break;
            case 2039: m = 1; day = 24; break;
            case 2040: m = 2; day = 12; break;
            case 2041: m = 2; day = 1; break;
            case 2042: m = 1; day = 22; break;
            case 2043: m = 2; day = 10; break;
            case 2044: m = 1; day = 30; break;
            case 2045: m = 2; day = 17; break;
            default: return DateTime.MinValue;
        }
        try { return new DateTime(year, m, day); } catch { return DateTime.MinValue; }
    }

    public static string YearAnimal(int year)
    {
        string[] all = { "鼠", "牛", "虎", "兔", "龙", "蛇", "马", "羊", "猴", "鸡", "狗", "猪" };
        return all[YearRank(year) - 1];
    }

    // 五行源码表 = Dth742 BaseData.cpp:17547 的 acWuhang[120]，**原样照抄、取值 0..4**
    // （源码 GetXyElementData 17832：usResult = acWuhang[nSxPos60 + usValue]，没有再 +1）。
    // 0=金 1=木 2=水 3=火 4=土（对应 206 值名表 木1 水2 火3 土4 金5 的 5 → 0）。
    // 以前把 0 写成 5（当 1..5 用），凡是含五行项的公式和值都偏 +5：
    // 7码排列模型实测命中 27 条 vs 电脑端 23 条、名次表 06/18/19 错位。
    // 索引 = 甲子偏移 + 号码，甲子偏移 = (64 - year) % 60。
    private static readonly int[] WxSource =
    {
        0, 0, 2, 2, 1, 1, 3, 3, 4, 4, 2, 2,
        1, 1, 0, 0, 4, 4, 2, 2, 3, 3, 0, 0,
        4, 4, 1, 1, 3, 3, 0, 0, 2, 2, 1, 1,
        3, 3, 4, 4, 2, 2, 1, 1, 0, 0, 4, 4,
        2, 2, 3, 3, 0, 0, 4, 4, 1, 1, 3, 3,
        0, 0, 2, 2, 1, 1, 3, 3, 4, 4, 2, 2,
        1, 1, 0, 0, 4, 4, 2, 2, 3, 3, 0, 0,
        4, 4, 1, 1, 3, 3, 0, 0, 2, 2, 1, 1,
        3, 3, 4, 4, 2, 2, 1, 1, 0, 0, 4, 4,
        2, 2, 3, 3, 0, 0, 4, 4, 1, 1, 3, 3,
    };

    /// <summary>五行值 → 名称：0金 1木 2水 3火 4土（2026 马年实盘五组数据确认）</summary>
    public static readonly string[] WuXingNames = { "金", "木", "水", "火", "土" };

    // =====================================================================================
    // 206 项属性值体系（源码 BaseData.cpp:59488 的 newshuxingdickBase / 59498 的 fmshuxingnameSxzm）
    //
    // 这 206 项是「属性值名」表：25 个类按 {模, 起始下标, 标志, 名称} 顺序拼接，下标 0..205。
    // 源码 59557 m_NameSxValueDA1Xy 也是同一份 206 项，所以这里就是原版的值编号。
    //
    // 注意：公式项（平码一…期数合）是另一套 81 项参数编号（源码 17613 anItemValue），
    // 仍保存在本类的 Names 里；两套编号不能互相顶替（.fan 的 1024 字节勾选掩码存的是
    // 81 项参数空间，源码 222-230 的默认 48 项与 ParamPool.DefaultIds 完全一致）。
    // 206 项只用于「号码 → 属性值」与属性值名的显示/定位。
    // =====================================================================================
    public const int AttrCount206 = 206;

    /// <summary>缺属性记录数据时统一的错误前缀（不静默填 0，调用方可以据此显示/记录）。</summary>
    public const string MissingAttrData = "缺属性记录数据";

    /// <summary>25 个属性类：模（值域大小）、起始下标、标志（0 固定 / 1 干支年变化 / 2 甲子变化）、名称。</summary>
    public sealed class AttrClassDef
    {
        public string Name;
        public int Mod;
        public int Start;
        public int Flag;
        public AttrClassDef(string name, int mod, int start, int flag)
        {
            Name = name;
            Mod = mod;
            Start = start;
            Flag = flag;
        }
    }

    public static readonly AttrClassDef[] AttrClasses =
    {
        new AttrClassDef("单特类", 49,   0, 0),
        new AttrClassDef("合尾类", 10,  49, 0),
        new AttrClassDef("生肖类", 12,  59, 0),
        new AttrClassDef("肖位类", 12,  71, 1),
        new AttrClassDef("尾数类", 10,  83, 0),
        new AttrClassDef("码段类",  7,  93, 0),
        new AttrClassDef("模七类",  7, 100, 0),
        new AttrClassDef("半波类",  6, 107, 0),
        new AttrClassDef("头数类",  5, 113, 0),
        new AttrClassDef("五行类",  5, 118, 2),
        new AttrClassDef("波色类",  3, 123, 0),
        new AttrClassDef("单双类",  2, 126, 0),
        new AttrClassDef("大小类",  2, 128, 0),
        new AttrClassDef("半单双",  4, 130, 0),
        new AttrClassDef("合大小",  2, 134, 0),
        new AttrClassDef("合单双",  2, 136, 0),
        new AttrClassDef("尾大小",  2, 138, 0),
        new AttrClassDef("模六类",  6, 140, 0),
        new AttrClassDef("模四类",  4, 146, 0),
        new AttrClassDef("模三类",  3, 150, 0),
        new AttrClassDef("合数类", 13, 153, 0),
        new AttrClassDef("半头类", 10, 166, 0),
        new AttrClassDef("家野类",  2, 176, 1),
        new AttrClassDef("半合类",  4, 178, 0),
        new AttrClassDef("二四余", 24, 182, 0),
    };

    // 每类的值名，顺序即值 1..模（与源码 59498 fmshuxingnameSxzm 逐字一致）
    private static readonly string[][] AttrValueNamesByClass =
    {
        RangeNames("", 1, 49, 2),                                            // 01..49
        TailNames("合尾"),                                                   // 1合尾..9合尾,0合尾
        RangeNames("肖", 1, 12, 2),                                          // 01肖..12肖
        new[] { "鼠", "牛", "虎", "兔", "龙", "蛇", "马", "羊", "猴", "鸡", "狗", "猪" },
        TailNames("尾"),                                                     // 1尾..9尾,0尾
        RangeNames("段", 1, 7, 0),                                           // 1段..7段
        RemainderNames(7),                                                   // 7余1..7余6,7余0
        new[] { "红单", "蓝双", "蓝单", "绿双", "绿单", "红双" },
        HeadNames(4),                                                        // 1头..4头,0头
        new[] { "木", "水", "火", "土", "金" },                              // 1木 2水 3火 4土 5金
        new[] { "蓝波", "绿波", "红波" },                                    // 1蓝 2绿 3红
        new[] { "单", "双" },
        new[] { "大", "小" },
        new[] { "小单", "大双", "大单", "小双" },
        new[] { "合大", "合小" },
        new[] { "合单", "合双" },
        new[] { "尾大", "尾小" },
        RemainderNames(6),                                                   // 6余1..6余0
        RemainderNames(4),                                                   // 4余1..4余0
        RemainderNames(3),                                                   // 3余1..3余0
        RangeNames("合", 1, 13, 2),                                          // 01合..13合
        new[] { "0头单", "1头双", "1头单", "2头双", "2头单", "3头双", "3头单", "4头双", "4头单", "0头双" },
        new[] { "野兽", "家畜" },
        new[] { "合双大", "合单小", "合单大", "合双小" },
        PrefixedNumberNames("24余", 1, 24, 2),                               // 24余01..24余24
    };

    /// <summary>206 个属性值名，顺序即值编号 0..205（源码 m_NameSxValueDA1Xy）。</summary>
    public static readonly string[] AttrNames = BuildAttrNames();

    /// <summary>206 项属性值名表的别名（与 AttrNames 同一个数组）。</summary>
    public static string[] Names206 => AttrNames;

    /// <summary>206 项各自的模数（该类值域大小）。</summary>
    public static readonly int[] AttrModAt = BuildAttrModAt();

    /// <summary>206 项各自的年变化标志（0 固定 / 1 干支 / 2 甲子）。</summary>
    public static readonly int[] AttrFlagAt = BuildAttrFlagAt();

    /// <summary>206 项各自所属的类下标（0..24）。</summary>
    public static readonly int[] AttrClassAt = BuildAttrClassAt();

    /// <summary>206 项各自的类的起始下标。</summary>
    public static readonly int[] AttrStartAt = BuildAttrStartAt();

    /// <summary>206 项各自在类内的序号（0 起，值 = 序号 + 1）。</summary>
    public static readonly int[] AttrOffsetAt = BuildAttrOffsetAt();

    private static readonly Dictionary<string, int> AttrIndexMap = BuildAttrIndexMap();

    private static string[] RangeNames(string suffix, int from, int count, int digits)
    {
        string[] a = new string[count];
        for (int i = 0; i < count; i++)
        {
            int n = from + i;
            a[i] = (digits > 0 ? n.ToString("D" + digits) : n.ToString()) + suffix;
        }
        return a;
    }

    private static string[] PrefixedNumberNames(string prefix, int from, int count, int digits)
    {
        string[] a = new string[count];
        for (int i = 0; i < count; i++)
        {
            int n = from + i;
            a[i] = prefix + (digits > 0 ? n.ToString("D" + digits) : n.ToString());
        }
        return a;
    }

    private static string[] TailNames(string suffix)
    {
        string[] a = new string[10];
        for (int i = 0; i < 9; i++) a[i] = (i + 1).ToString() + suffix;
        a[9] = "0" + suffix;
        return a;
    }

    private static string[] HeadNames(int max)
    {
        string[] a = new string[max + 1];
        for (int i = 0; i < max; i++) a[i] = (i + 1).ToString() + "头";
        a[max] = "0头";
        return a;
    }

    private static string[] RemainderNames(int mod)
    {
        string[] a = new string[mod];
        for (int i = 1; i < mod; i++) a[i - 1] = mod + "余" + i;
        a[mod - 1] = mod + "余0";
        return a;
    }

    private static string[] BuildAttrNames()
    {
        string[] a = new string[AttrCount206];
        for (int c = 0; c < AttrClasses.Length; c++)
        {
            AttrClassDef d = AttrClasses[c];
            string[] names = AttrValueNamesByClass[c];
            if (names == null || names.Length != d.Mod)
                throw new InvalidOperationException("属性值名表长度不符：" + d.Name + " 应有 " + d.Mod + " 项");
            for (int i = 0; i < names.Length; i++)
            {
                int idx = d.Start + i;
                if (idx < 0 || idx >= AttrCount206) throw new InvalidOperationException("属性值名表越界：" + d.Name);
                a[idx] = names[i];
            }
        }
        for (int i = 0; i < a.Length; i++)
        {
            if (string.IsNullOrEmpty(a[i])) throw new InvalidOperationException("属性值名表有空洞：下标 " + i);
        }
        return a;
    }

    private static int[] BuildAttrClassAt()
    {
        int[] a = new int[AttrCount206];
        for (int c = 0; c < AttrClasses.Length; c++)
            for (int i = 0; i < AttrClasses[c].Mod; i++) a[AttrClasses[c].Start + i] = c;
        return a;
    }

    private static int[] BuildAttrStartAt()
    {
        int[] a = new int[AttrCount206];
        for (int c = 0; c < AttrClasses.Length; c++)
            for (int i = 0; i < AttrClasses[c].Mod; i++) a[AttrClasses[c].Start + i] = AttrClasses[c].Start;
        return a;
    }

    private static int[] BuildAttrOffsetAt()
    {
        int[] a = new int[AttrCount206];
        for (int c = 0; c < AttrClasses.Length; c++)
            for (int i = 0; i < AttrClasses[c].Mod; i++) a[AttrClasses[c].Start + i] = i;
        return a;
    }

    private static int[] BuildAttrModAt()
    {
        int[] a = new int[AttrCount206];
        for (int c = 0; c < AttrClasses.Length; c++)
            for (int i = 0; i < AttrClasses[c].Mod; i++) a[AttrClasses[c].Start + i] = AttrClasses[c].Mod;
        return a;
    }

    private static int[] BuildAttrFlagAt()
    {
        int[] a = new int[AttrCount206];
        for (int c = 0; c < AttrClasses.Length; c++)
            for (int i = 0; i < AttrClasses[c].Mod; i++) a[AttrClasses[c].Start + i] = AttrClasses[c].Flag;
        return a;
    }

    private static Dictionary<string, int> BuildAttrIndexMap()
    {
        Dictionary<string, int> d = new Dictionary<string, int>(AttrCount206, StringComparer.Ordinal);
        for (int i = 0; i < AttrNames.Length; i++)
        {
            if (AttrNames[i] != null && !d.ContainsKey(AttrNames[i])) d[AttrNames[i]] = i;
        }
        return d;
    }

    /// <summary>最近一次 ClassValue/AttrValue 的错误（空 = 正常）。缺数据时不会静默填 0。</summary>
    public static string LastAttrError { get; private set; }

    /// <summary>属性值下标（0..205）→ 类下标（0..24）；越界返回 -1。</summary>
    public static int AttrClassOf(int attrIndex)
    {
        return (attrIndex >= 0 && attrIndex < AttrCount206) ? AttrClassAt[attrIndex] : -1;
    }

    /// <summary>属性值下标 → 类名；越界返回「越界」。</summary>
    public static string AttrClassNameOf(int attrIndex)
    {
        int c = AttrClassOf(attrIndex);
        return c < 0 ? "越界" : AttrClasses[c].Name;
    }

    /// <summary>属性值下标 → 该类的模数；越界返回 0。</summary>
    public static int AttrModOf(int attrIndex)
    {
        return (attrIndex >= 0 && attrIndex < AttrCount206) ? AttrModAt[attrIndex] : 0;
    }

    /// <summary>属性值下标 → 年变化标志（0 固定 / 1 干支 / 2 甲子）；越界返回 -1。</summary>
    public static int AttrFlagOf(int attrIndex)
    {
        return (attrIndex >= 0 && attrIndex < AttrCount206) ? AttrFlagAt[attrIndex] : -1;
    }

    /// <summary>类 + 值（1..模）→ 206 值下标；越界返回 -1。</summary>
    public static int AttrValueIndex(int cls, int value)
    {
        if (cls < 0 || cls >= AttrClasses.Length) return -1;
        AttrClassDef d = AttrClasses[cls];
        if (value < 1 || value > d.Mod) return -1;
        return d.Start + value - 1;
    }

    /// <summary>类 + 值（1..模）→ 值名；越界返回「—」。</summary>
    public static string AttrValueName(int cls, int value)
    {
        int idx = AttrValueIndex(cls, value);
        return idx < 0 ? "—" : AttrNames[idx];
    }

    /// <summary>206 值下标 → 值名；越界返回「—」。</summary>
    public static string AttrNameOf(int attrIndex)
    {
        return (attrIndex >= 0 && attrIndex < AttrCount206) ? AttrNames[attrIndex] : "—";
    }

    /// <summary>值名 → 206 值下标（重名取第一个）。</summary>
    public static bool TryAttrIdx(string name, out int attrIndex)
    {
        if (string.IsNullOrEmpty(name)) { attrIndex = -1; return false; }
        return AttrIndexMap.TryGetValue(name, out attrIndex);
    }

    /// <summary>值名 → 206 值下标；找不到返回 -1。</summary>
    public static int AttrIdx(string name)
    {
        int i;
        return TryAttrIdx(name, out i) ? i : -1;
    }

    /// <summary>号码的 2020 鼠年实际生肖序号（鼠=1…猪=12），用于干支类按 12 帧旋转。</summary>
    private static int ZodiacNumber2020(int n) => ((1 - n) % 12 + 12) % 12 + 1;

    /// <summary>
    /// 五行**参数值**（0..4）= 源码 acWuhang[甲子偏移 + 号码] 原值：0金 1木 2水 3火 4土。
    /// 公式项 58..64（一五行..六五行/特五行）参与加减运算时用的就是它。
    /// </summary>
    public static int WuXingValue(int n, int year)
    {
        if (n < 0 || n > 49) return 0;
        int off = ((64 - year) % 60 + 60) % 60;
        if (off + n >= WxSource.Length) return 0;
        return WxSource[off + n];
    }

    /// <summary>号码 → 五行属性值（命中判定用，1..5）：acWuhang 的 0 补成 5（金）。</summary>
    public static int WuXingTargetValue(int n, int year)
    {
        int w = WuXingValue(n, year);
        return w == 0 ? 5 : w;
    }

    private static readonly Dictionary<int, int[][]> YearFrameCache = new Dictionary<int, int[][]>();

    /// <summary>
    /// 干支年变化类（标志 1）的 12 帧表：帧 0 = 2020 鼠年基表，帧 r = 源码 SetShuxingNianBianhua
    /// 生成的第 r 帧（源码 59289）。返回的数组下标 = 号码，值 = 属性值。
    /// </summary>
    public static int[] ShuxingTable(int cls, int year)
    {
        if (cls < 0 || cls >= AttrClasses.Length) { LastAttrError = "属性类下标越界：" + cls; return null; }
        AttrClassDef d = AttrClasses[cls];
        if (d.Flag == 1) return YearFrame(cls, YearBucket(year));
        if (d.Flag == 2)
        {
            int[] t = new int[50];
            for (int n = 1; n <= 49; n++) t[n] = WuXingTargetValue(n, year);
            return t;
        }
        int[] fixedTable = new int[50];
        for (int n = 1; n <= 49; n++) fixedTable[n] = XyClassTables.Flat[cls * 50 + n];
        return fixedTable;
    }

    /// <summary>年份桶：0=鼠年 … 11=猪年（2020 鼠年 → 0）。</summary>
    public static int YearBucket(int year) => ((year - 2020) % 12 + 12) % 12;

    private static int[] YearFrame(int cls, int bucket)
    {
        int[][] frames;
        if (!YearFrameCache.TryGetValue(cls, out frames))
        {
            frames = BuildYearFrames(cls);
            YearFrameCache[cls] = frames;
        }
        return frames[bucket < 0 || bucket > 11 ? 0 : bucket];
    }

    private static int[][] BuildYearFrames(int cls)
    {
        AttrClassDef d = AttrClasses[cls];
        int mod = d.Mod;
        int[] baseRow = new int[50];
        for (int n = 1; n <= 49; n++) baseRow[n] = XyClassTables.Flat[cls * 50 + n];
        int[][] frames = new int[12][];
        frames[0] = baseRow;

        if (mod >= 12 && mod % 12 == 0)
        {
            // 源码 59315 分支：每帧整体平移 mod/12 个值
            int juli = mod / 12;
            for (int r = 1; r < 12; r++)
            {
                int[] f = new int[50];
                int begin = ((-r * juli) % mod + mod) % mod;
                for (int nCol = 0; nCol < mod; nCol++)
                {
                    int oldValue = 1 + ((begin + nCol) % mod);
                    int newValue = 1 + nCol;
                    for (int n = 1; n <= 49; n++)
                    {
                        if (baseRow[n] == oldValue) f[n] = newValue;
                    }
                }
                frames[r] = f;
            }
            return frames;
        }

        if (mod == 2 || mod == 3 || mod == 4 || mod == 6)
        {
            // 源码 59372 分支：按 12 生肖分组，逐年把「生肖 r 位的值」换到别的生肖上
            int[] zodiacValue = new int[13];
            for (int n = 1; n <= 49; n++)
            {
                int z = ZodiacNumber2020(n);
                if (zodiacValue[z] == 0) zodiacValue[z] = baseRow[n];
            }
            for (int r = 1; r < 12; r++)
            {
                int[] f = new int[50];
                for (int n = 1; n <= 49; n++)
                {
                    int z = ((ZodiacNumber2020(n) - 1 + r) % 12) + 1;
                    f[n] = zodiacValue[z];
                }
                frames[r] = f;
            }
            return frames;
        }

        // 其它模数的干支类：源码不生成年变化，保持基表
        for (int r = 1; r < 12; r++) frames[r] = baseRow;
        return frames;
    }

    /// <summary>
    /// 号码 → 某类属性值（1..模）。固定类查基表；干支类查 12 帧表；五行类查甲子偏移。
    /// 数据缺失时返回 0 并设置 LastAttrError（错误文本以「缺属性记录数据」开头），绝不静默填默认值。
    /// </summary>
    public static int ClassValue(int cls, int ball, int year)
    {
        if (cls < 0 || cls >= AttrClasses.Length)
        {
            LastAttrError = "属性类下标越界：" + cls;
            return 0;
        }
        if (ball < 1 || ball > 49)
        {
            LastAttrError = "号码越界：" + ball;
            return 0;
        }
        AttrClassDef d = AttrClasses[cls];
        int v;
        if (d.Flag == 1)
        {
            v = YearFrame(cls, YearBucket(year))[ball];
        }
        else if (d.Flag == 2)
        {
            // 号码→属性值（命中判定用）是 1..5，acWuhang 的 0 要补成 5（金）；
            // 公式项 58..64 参与加减时用的是不补的 0..4 —— 见 WuXingValue / WuXingTargetValue。
            v = WuXingTargetValue(ball, year);
        }
        else
        {
            v = XyClassTables.Flat[cls * 50 + ball];
        }
        if (v < 1 || v > d.Mod)
        {
            LastAttrError = MissingAttrData + "：类=" + d.Name + "，号码=" + ball.ToString("00") + "，年=" + year;
            return 0;
        }
        LastAttrError = "";
        return v;
    }

    /// <summary>号码 → 206 值下标（类由下标决定，值 = ClassValue）。</summary>
    public static int AttrValue(int attrIndex, int ball, int year)
    {
        if (attrIndex < 0 || attrIndex >= AttrCount206)
        {
            LastAttrError = "属性值下标越界：" + attrIndex;
            return 0;
        }
        return ClassValue(AttrClassAt[attrIndex], ball, year);
    }

    // ---- 球模方式（源码 CalXy1DataM49 29362 / GetXy2GongshiTiquMs 35432） ----

    public const int CalcModeDefault = 0;   // 逍遥默认：算术结果 % 属性模数，0 补成模数
    public const int CalcModeBall = 1;      // 球模：算术结果 % 球模(49)，0 补成 49 → 查该号码的属性值

    /// <summary>球模：算术结果 → 号码（%49，0 补成 49）。</summary>
    public static int NumberOfResult(int sum)
    {
        int n = sum % 49;
        if (n < 0) n += 49;
        return n == 0 ? 49 : n;
    }

    /// <summary>默认方式：算术结果 % 属性模数，0 补成模数。</summary>
    public static int DefaultValue(int sum, int mod)
    {
        if (mod < 1) mod = 1;
        int r = sum % mod;
        if (r < 0) r += mod;
        return r == 0 ? mod : r;
    }

    /// <summary>
    /// 球模方式取值：号码 = 算术结果 % 49（0→49），属性值 = 该号码在本类的属性值。
    /// 数据缺失时抛 InvalidOperationException（「缺属性记录数据…」），不退化成号码/0。
    /// </summary>
    public static int BallValue(int sum, int cls, int year)
    {
        int no = NumberOfResult(sum);
        int v = ClassValue(cls, no, year);
        if (v <= 0)
        {
            string clsName = (cls >= 0 && cls < AttrClasses.Length) ? AttrClasses[cls].Name : "#" + cls;
            throw new InvalidOperationException(MissingAttrData + "：类=" + clsName
                + "，号码=" + no.ToString("00") + "，年=" + year + "（" + LastAttrError + "）");
        }
        return v;
    }

    /// <summary>按计算方式取值（0 默认 / 1 球模）。公式项求和后交给对应方式。</summary>
    public static int EvalMode(int[] attrs, int[] terms, int constValue, int mode, int cls, int year)
    {
        int s = constValue;
        if (terms != null)
        {
            for (int i = 0; i < terms.Length; i++) s += attrs[terms[i]];
        }
        if (mode == CalcModeBall) return BallValue(s, cls, year);
        int mod = (cls >= 0 && cls < AttrClasses.Length) ? AttrClasses[cls].Mod : 49;
        return DefaultValue(s, mod);
    }

    /// <summary>按类名走球模方式（找不到类时抛异常，不猜默认类）。</summary>
    public static int BallValue(int sum, string className, int year)
    {
        int cls = XyClassValue.IndexOf(className);
        if (cls < 0) throw new InvalidOperationException("未知属性类：" + className);
        return BallValue(sum, cls, year);
    }

    // ---- 模数：原版「属性决定结果模数」（公式类 → 模） ----

    /// <summary>25 个公式类名（与 Dth742 源码 newshuxingdickBase[25] 一致）</summary>
    public static readonly string[] ClassNames =
    {
        "单特类", "合尾类", "生肖类", "肖位类", "尾数类", "码段类", "模七类", "半波类",
        "头数类", "五行类", "波色类", "单双类", "大小类", "半单双", "合大小", "合单双",
        "尾大小", "模六类", "模四类", "模三类", "合数类", "半头类", "家野类", "半合类", "二四余"
    };

    public static readonly int[] ClassMods =
    {
        49, 10, 12, 12, 10, 7, 7, 6,
        5, 5, 3, 2, 2, 4, 2, 2,
        2, 6, 4, 3, 13, 10, 2, 4, 24
    };

    /// <summary>类名 → 模数；未知返回 0。</summary>
    public static int ModOfClass(string name)
    {
        if (string.IsNullOrEmpty(name)) return 0;
        for (int i = 0; i < ClassNames.Length; i++)
        {
            if (string.Equals(ClassNames[i], name, StringComparison.Ordinal)) return ClassMods[i];
        }
        return 0;
    }

    // 81 个基础属性的模数：顺序已对齐原版 pyindex81，所以可以直接按区间划
    private static readonly int[] BaseAttrMod = BuildBaseAttrMod();

    private static int[] BuildBaseAttrMod()
    {
        int[] m = new int[81];
        for (int i = 0; i < 81; i++) m[i] = 49;      // 单特类：平码/特码数/总分数/上期数/年月日/合
        for (int i = 12; i <= 29; i++) m[i] = 10;    // 合尾类 12-20 + 尾数类 21-29
        for (int i = 30; i <= 43; i++) m[i] = 12;    // 生肖类 30-36 + 肖位类 37-43
        for (int i = 44; i <= 50; i++) m[i] = 7;     // 码段类
        for (int i = 51; i <= 64; i++) m[i] = 5;     // 头数类 51-57 + 五行类 58-64
        for (int i = 65; i <= 71; i++) m[i] = 3;     // 波色类
        return m;
    }

    /// <summary>基础属性下标 → 模数（0..80）。扩展项一律回落到 49，由调用方另指定。</summary>
    public static int ModOfAttribute(int idx)
    {
        if (idx >= 0 && idx < BaseAttrMod.Length) return BaseAttrMod[idx];
        return 49;
    }

    /// <summary>一条公式的模数 = 首项属性的模数（原版由公式类决定）。</summary>
    public static int ModOfTerms(int[] terms)
    {
        if (terms == null || terms.Length == 0) return 49;
        return ModOfAttribute(terms[0]);
    }

    private static readonly Dictionary<int, int[]> WxCache = new Dictionary<int, int[]>();

    /// <summary>某年的五行表（下标=号码，值 0..4 = 金木水火土）。</summary>
    public static int[] WuXingTable(int year)
    {
        if (!WxCache.TryGetValue(year, out int[] arr))
        {
            int off = ((64 - year) % 60 + 60) % 60;
            arr = new int[50];
            for (int n = 1; n <= 49; n++) arr[n] = WxSource[off + n] % 5;
            WxCache[year] = arr;
        }
        return arr;
    }

    private static readonly HashSet<int> Red = new HashSet<int>
    { 1, 2, 7, 8, 12, 13, 18, 19, 23, 24, 29, 30, 34, 35, 40, 45, 46 };
    private static readonly HashSet<int> Blue = new HashSet<int>
    { 3, 4, 9, 10, 14, 15, 20, 25, 26, 31, 36, 37, 41, 42, 47, 48 };

    // 公式参数名表（81 个基础参数 + 自定参数×7 位置）。
    // 源码 17613 的 anItemValue 就是这 81 项；.fan 的 1024 字节「查询参数表」、
    // 参数选择\默认选择.csx 也是这套下标（源码 222-230 的 48 项默认值）。保持原编号不动。
    // 206 项「属性值名」是另一套编号，见 AttrNames / Names206（源码 59557 m_NameSxValueDA1Xy）。
    public static readonly string[] Names;
    private static readonly Dictionary<string, int> Index;
    /// <summary>参数空间上限覆盖（0 = 按 XY\自定参数.ca5 实时算）。见 CanshuMax。</summary>
    public static int CanshuLimit = 0;
    /// <summary>
    /// 参数空间上限 = 源码 g_nXyCanshuTotal（BaseData.cpp 59788/59848）：
    /// <c>81 + 自定参数条数 × 7</c>，条数取 <c>XY\自定参数.ca5</c>（没有该文件 = 0 条 → 81）。
    /// 必须按**用户数据目录里真实装的那份**算：包内置的 108 条参数只是界面参数库，
    /// 不能凭空把空间撑到 837 —— 否则 .fan 参数表里 &gt;=81 的勾选会被当成有效参数参与组合，
    /// 而电脑端（XY 里没有自定参数时）会把这些勾选全部丢弃：
    /// 49码排列模型 实测电脑端 43 参数/1157 条，我们 127 参数/10000 条撞上限；
    /// 杀一尾 电脑端 39 参数/91 条，我们 53 参数/31779 条。
    /// 可用 QFAPP_CANSHU_LIMIT 覆盖（排障/对拍用）。
    /// </summary>
    public static int CanshuMax
    {
        get
        {
            if (CanshuLimit > 0 && CanshuLimit <= Names.Length) return CanshuLimit;
            int lim = InstalledCanshuTotal();
            if (lim < 81) lim = 81;
            if (lim > Names.Length) lim = Names.Length;
            return lim;
        }
    }

    private static int _limCache = -1;
    private static string _limKey = "";

    /// <summary>按 XY\自定参数.ca5 的真实条数算 g_nXyCanshuTotal（文件变了就重算）。
    /// 2026-12-12：**默认恒为 81**（只用 81 个基础参数），和电脑版/逍遥一致。
    /// 原因：旧版首次启动会把包内那份 108 条的 自定参数.ca5 复制进 XY，参数空间被撑到
    /// 81+108×7=837，.fan 参数表里 ≥81 的勾选变成有效参数 → 同一个方案在 iOS 上变成
    /// 「127 个参数」（电脑端 43 个），查询条件（绝对定位&gt;=N）分布全变，一条公式都查不到。
    /// 现在只有显式设置 QFAPP_CSX_SPACE=1 才按文件条数算（给自定参数用户留口子）。
    public static int InstalledCanshuTotal()
    {
        bool useCustom = false;
        try { useCustom = Environment.GetEnvironmentVariable("QFAPP_CSX_SPACE") == "1"; } catch { }
        string ca5 = "";
        if (useCustom)
        {
            try { ca5 = XyDirs.Cfg("自定参数.ca5"); } catch { }
        }
        string key = useCustom ? ca5 : "fixed81";
        try
        {
            if (System.IO.File.Exists(ca5))
            {
                System.IO.FileInfo fi = new System.IO.FileInfo(ca5);
                key += "|" + fi.Length + "|" + fi.LastWriteTimeUtc.Ticks;
            }
            else key += "|none";
        }
        catch { }
        if (_limCache >= 0 && key == _limKey) return _limCache;
        int n = 0;
        try
        {
            if (System.IO.File.Exists(ca5))
            {
                byte[] all = System.IO.File.ReadAllBytes(ca5);
                for (int off = 0; off + 720 <= all.Length; off += 720)
                {
                    int mo = BitConverter.ToInt32(all, off);
                    if (mo > 1 && mo < 50) n++;
                }
            }
        }
        catch
        {
            n = 0;
        }
        _limCache = 81 + n * 7;
        _limKey = key;
        return _limCache;
    }
    // 扩展属性：对应 PartitionData 的分组下标与位置下标
    private static readonly List<int> ExtPart = new List<int>();
    private static readonly List<int> ExtPos = new List<int>();

    static MxyEngine()
    {
        // 81 个基础属性的顺序 = 原版 pyindex81（Dth742 BaseData.cpp 的 m_XyElementNameDA1）：
        // 同类聚集，不是按平码交错。下标就是原版编号，方案/公式/自定义属性都依赖它。
        List<string> names = new List<string>();
        foreach (string c in CN) names.Add("平码" + c);               // 0-5   平码一..六
        names.Add("特码数");                                          // 6
        names.Add("总分数");                                          // 7
        names.Add("上期数");                                          // 8
        names.Add("开奖年");                                          // 9
        names.Add("开奖月");                                          // 10
        names.Add("开奖日");                                          // 11
        foreach (string c in CN) names.Add(c + "合尾");               // 12-17 一合尾..六合尾
        names.Add("特合尾");                                          // 18
        names.Add("总合尾");                                          // 19
        names.Add("期合尾");                                          // 20
        foreach (string c in CN) names.Add("平" + c + "尾");          // 21-26
        names.Add("特码尾");                                          // 27
        names.Add("总分尾");                                          // 28
        names.Add("期数尾");                                          // 29
        foreach (string c in CN) names.Add("平" + c + "肖");          // 30-35
        names.Add("特码肖");                                          // 36
        foreach (string c in CN) names.Add(c + "肖位");               // 37-42 一肖位..六肖位
        names.Add("特肖位");                                          // 43
        foreach (string c in CN) names.Add("平" + c + "段");          // 44-49
        names.Add("特码段");                                          // 50
        foreach (string c in CN) names.Add("平" + c + "头");          // 51-56
        names.Add("特码头");                                          // 57
        foreach (string c in CN) names.Add(c + "五行");               // 58-63 一五行..六五行
        names.Add("特五行");                                          // 64
        foreach (string c in CN) names.Add("平" + c + "波");          // 65-70
        names.Add("特码波");                                          // 71
        foreach (string c in CN) names.Add("平" + c + "合");          // 72-77 平一合..平六合
        names.Add("特码合");                                          // 78
        names.Add("总分合");                                          // 79
        names.Add("期数合");                                          // 80

        // 自定参数：源码 59826-59848 —— 81 之后按「每条参数 7 个位置(一..六/特)」逐个编号，
        // g_nXyCanshuTotal = 81 + 参数条数 × 7。用 XyTables 里的 108 条参数（= 参数.json），
        // 原来这里是手写的 22 组近似（只有 154 个位置），参数空间因此少了一大半。
        for (int q = 0; q < XyTables.ParamCount; q++)
        {
            for (int pi = 0; pi < 7; pi++)
            {
                names.Add(XyAttr.ParamPosName(q, pi));
                ExtPart.Add(q);
                ExtPos.Add(pi);
            }
        }

        Names = names.ToArray();
        // 参数空间上限：源码 g_nXyCanshuTotal = 81 + 自定参数条数*7（BaseData.cpp 59788/59848）。
        // 电脑端数据目录里没有 自定参数.ca5 时，nMaxRow=0 → 上限只有 81，
        // 方案 1024 字节参数表里 >=81 的勾选全部越界作废（查询枚举只数 0..80）。
        // 本版默认沿用全量 Names.Length（不改既有行为）；可用 QFAPP_CANSHU_LIMIT 指定真实上限做对照。
        int lim0;
        string limText = Environment.GetEnvironmentVariable("QFAPP_CANSHU_LIMIT");
        if (!string.IsNullOrEmpty(limText) && int.TryParse(limText, out lim0) && lim0 >= 81 && lim0 <= Names.Length)
            CanshuLimit = lim0;
        // 参数空间上限不再默认取「全量 Names.Length」，而是按源码 g_nXyCanshuTotal 实时算
        // （81 + XY\自定参数.ca5 的真实条数×7，没有文件 = 81）：见 CanshuMax / InstalledCanshuTotal。
        // 以前默认 837，.fan 参数表里 >=81 的勾选全部参与组合，公式集合比电脑端大得多
        // （49码排列模型 10000 撞上限 vs 电脑端 1157；杀一尾 31779 vs 91）。
        Index = new Dictionary<string, int>(Names.Length);
        for (int i = 0; i < Names.Length; i++)
        {
            Index[Names[i]] = i;
        }
        ValidateAttrTables();
    }

    /// <summary>启动自检：206 项表必须与源码 25 类逐一吻合，不吻合就直接报出来（不静默）。</summary>
    private static void ValidateAttrTables()
    {
        int pos = 0;
        for (int c = 0; c < AttrClasses.Length; c++)
        {
            AttrClassDef d = AttrClasses[c];
            if (d.Start != pos || d.Mod < 1)
                throw new InvalidOperationException("206 属性类别表不连续：" + d.Name + " start=" + d.Start + " 期望 " + pos);
            if (AttrValueNamesByClass[c] == null || AttrValueNamesByClass[c].Length != d.Mod)
                throw new InvalidOperationException("206 属性值名数量不符：" + d.Name);
            pos += d.Mod;
        }
        if (pos != AttrCount206)
            throw new InvalidOperationException("206 属性总数不符：" + pos);
        if (AttrNames.Length != AttrCount206)
            throw new InvalidOperationException("AttrNames 长度不符：" + AttrNames.Length);
        if (XyClassTables.Count != AttrClasses.Length)
            throw new InvalidOperationException("XyClassTables 类数不符：" + XyClassTables.Count);
        for (int c = 0; c < AttrClasses.Length; c++)
        {
            if (!string.Equals(XyClassValue.NameOf(c), AttrClasses[c].Name, StringComparison.Ordinal)
                || XyClassValue.ModOf(c) != AttrClasses[c].Mod)
            {
                throw new InvalidOperationException("XyClassTables 与 206 属性类别表不一致：第 " + c + " 类");
            }
        }
    }

    public static int Count => Names.Length;

    public static int Idx(string name) => Index[name];

    public static bool TryIdx(string name, out int idx) => Index.TryGetValue(name, out idx);

    // ---- 基础属性函数 ----
    public static int DigitSum(int n)
    {
        int s = 0;
        while (n > 0)
        {
            s += n % 10;
            n /= 10;
        }
        return s;
    }

    /// <summary>
    /// 生肖取值 = 相对序号 ((n-1) % 12) + 1，1 就是「当年生肖」。
    /// 源码「生肖类」的 12 个值名就叫 01肖…12肖 —— 它是纯数字，永不随年份变。
    /// 实测（2022 老澳 0171 期）：09→9 16→4 20→8 27→3 30→6 42→6 49→1
    /// </summary>
    public static int ShengXiaoOf(int n) => ((n - 1) % 12) + 1;

    /// <summary>外部导入的生肖表覆盖（换肖用，口径是「实际生肖」= 肖位）；null 表示按年份推算</summary>
    public static int[] XiaoOverride;

    /// <summary>
    /// 肖位 = 实际生肖（鼠=1 … 猪=12），必须随年份旋转。
    /// 肖位(n, year) = ((R - s) mod 12) + 1    s = 生肖相对值，R = 当年生肖排名
    /// 实测：2022 虎年(R=3) 42→10、49→3；2026 马年(R=7) 01→7，马=01 13 25 37 49
    /// </summary>
    public static int XiaoWei(int n, int year)
    {
        if (XiaoOverride != null && XiaoOverride.Length > n) return XiaoOverride[n];
        int s = ShengXiaoOf(n);
        return ((YearRank(year) - s) % 12 + 12) % 12 + 1;
    }

    public static int Duan(int n) => (n + 6) / 7;

    /// <summary>界面配色用：0=红 1=蓝 2=绿（HomePage/BallHistoryPage 的 switch 依赖这个 0 基值）。</summary>
    public static int Wave(int n) => Red.Contains(n) ? 0 : (Blue.Contains(n) ? 1 : 2);

    /// <summary>
    /// 公式用的波色属性值：红=0、蓝=1、绿=2（源码 BaseData.cpp:17561 <c>acBoshe[50]</c>，
    /// 属性值在 17817 用 <c>acBoshe[usValue]</c> 填 usResult，红波就是 0）。
    /// 38016 原来的 3/1/2 是 newByte600[10] 那张**显示/连续波色**表（BaseData.cpp:1446
    /// m_LhcGuide2[LOldBo]，switch 里 3=红），拿它填公式属性值会让所有含红波的公式整体偏 +3，
    /// 连带把查询次数、数据中心名次全部算错（2026-345 12肖排列模型实测）。
    /// </summary>
    public static int WaveValue(int n) => Wave(n);

    /// <summary>五行（0..4），按年份取表。2022 时得到 01/08/09/22… = 0，与实测一致。</summary>
    public static int WuXing(int n, int year) => WuXingTable(year)[n];

    /// <summary>由一期开奖数据算出全部属性值。</summary>
    /// <param name="balls">落球序 6 个平码 + 特码</param>
    /// <param name="sizeOrder">true=大小序（D 类公式），false=落球序（L 类）</param>
    public static int[] Attributes(int[] balls, bool sizeOrder,
        int period, int prevTotal, int year, int month, int day, int prevPeriod = 0)
    {
        int[] v = new int[Names.Length];
        int[] flat = new int[6];
        Array.Copy(balls, flat, 6);
        if (sizeOrder)
        {
            Array.Sort(flat);
        }
        int special = balls[6];
        int total = 0;
        for (int i = 0; i < 7; i++) total += balls[i];

        // 按原版 81 属性顺序逐项填（属性之间不再有固定偏移，直接按名字取下标）
        for (int i = 0; i < 6; i++)
        {
            int n = flat[i];
            string c = CN[i];
            v[Index["平码" + c]] = n;
            v[Index[c + "合尾"]] = DigitSum(n) % 10;
            v[Index["平" + c + "尾"]] = n % 10;
            v[Index["平" + c + "肖"]] = ShengXiaoOf(n);
            v[Index[c + "肖位"]] = XiaoWei(n, year);
            v[Index["平" + c + "段"]] = Duan(n);
            v[Index["平" + c + "头"]] = n / 10;
            v[Index[c + "五行"]] = WuXingValue(n, year);
            v[Index["平" + c + "波"]] = WaveValue(n);
            v[Index["平" + c + "合"]] = DigitSum(n);
        }

        v[Index["特码数"]] = special;
        v[Index["特合尾"]] = DigitSum(special) % 10;
        v[Index["特码尾"]] = special % 10;
        v[Index["特码肖"]] = ShengXiaoOf(special);
        v[Index["特肖位"]] = XiaoWei(special, year);
        v[Index["特码段"]] = Duan(special);
        v[Index["特码头"]] = special / 10;
        v[Index["特五行"]] = WuXingValue(special, year);
        v[Index["特码波"]] = WaveValue(special);
        v[Index["特码合"]] = DigitSum(special);

        v[Index["期数合"]] = DigitSum(period);
        v[Index["期数尾"]] = period % 10;
        v[Index["期合尾"]] = DigitSum(period) % 10;
        v[Index["总分合"]] = DigitSum(total);
        v[Index["总分尾"]] = total % 10;
        v[Index["总合尾"]] = DigitSum(total) % 10;
        v[Index["总分数"]] = total;
        // 源码 BaseData.cpp:17760：参数下标 8 = m_nTimes（该行期号），不是上期和值
        // 2026-12-09 实测校准：逍遥 2026-342 的「上期数」= 342（该行期号），
        // 我们原来填 341（上一行期号）→ 所有含「上期数」的公式常数整体偏 1，集合 100% 对不上。
        v[Index["上期数"]] = period;
        v[Index["开奖年"]] = year;
        v[Index["开奖月"]] = month;
        v[Index["开奖日"]] = day;

        int extBase = Names.Length - ExtPart.Count;
        for (int k = 0; k < ExtPart.Count; k++)
        {
            int pos = ExtPos[k];
            int num = pos < 6 ? flat[pos] : special;
            v[extBase + k] = XyAttr.ParamValue(ExtPart[k], pos, num);
        }
        return v;
    }

    /// <summary>单条公式求值：terms 为属性下标，+ const，mod 49（0→49）。</summary>
    public static int Eval(int[] attrs, int[] terms, int constValue)
    {
        int s = constValue;
        for (int i = 0; i < terms.Length; i++)
        {
            s += attrs[terms[i]];
        }
        int r = s % 49;
        if (r < 0) r += 49;
        return r == 0 ? 49 : r;
    }

    /// <summary>按指定模求值（原版不同属性类型用不同模：号码49、生肖/肖位12、尾10、头5、波3）。</summary>
    public static int EvalMod(int[] attrs, int[] terms, int constValue, int mod)
    {
        return EvalMod(attrs, terms, constValue, mod, null);
    }

    /// <summary>带符号的求值：signs[i] &lt; 0 表示该项是减项（原版负数参数项）。</summary>
    public static int EvalMod(int[] attrs, int[] terms, int constValue, int mod, int[] signs)
    {
        int s = constValue;
        for (int i = 0; i < terms.Length; i++)
        {
            int v = attrs[terms[i]];
            s += (signs != null && i < signs.Length && signs[i] < 0) ? -v : v;
        }
        int r = s % mod;
        while (r <= 0) r += mod;
        return r;
    }

    /// <summary>生成公式池：固定 期数合+总分合，另取 3 个互不相同的其余属性，常量 1。</summary>
    public static List<int[]> BuildPool()
    {
        int head1 = Idx("期数合"), head2 = Idx("总分合");
        List<int> free = new List<int>();
        for (int i = 0; i < Names.Length; i++)
        {
            if (i != head1 && i != head2) free.Add(i);
        }
        List<int[]> pool = new List<int[]>(free.Count * (free.Count - 1) * (free.Count - 2) / 6);
        for (int a = 0; a < free.Count; a++)
        {
            for (int b = a + 1; b < free.Count; b++)
            {
                for (int c = b + 1; c < free.Count; c++)
                {
                    pool.Add(new[] { head1, head2, free[a], free[b], free[c] });
                }
            }
        }
        return pool;
    }

    /// <summary>随机生成公式库：期数合+总分合 + 3 个互不相同属性 + 常量 1。</summary>
    public static List<int[]> BuildRandomPool(int count, int seed)
    {
        int head1 = Idx("期数合"), head2 = Idx("总分合");
        List<int> free = new List<int>();
        for (int i = 0; i < Names.Length; i++)
        {
            if (i != head1 && i != head2) free.Add(i);
        }
        Random rnd = new Random(seed);
        HashSet<string> seen = new HashSet<string>();
        List<int[]> pool = new List<int[]>(count);
        int guard = 0;
        while (pool.Count < count && guard < count * 20)
        {
            guard++;
            int a = free[rnd.Next(free.Count)];
            int b = free[rnd.Next(free.Count)];
            int c = free[rnd.Next(free.Count)];
            if (a == b || b == c || a == c) continue;
            int[] tri = new[] { a, b, c };
            Array.Sort(tri);
            string key = tri[0] + "," + tri[1] + "," + tri[2];
            if (!seen.Add(key)) continue;
            pool.Add(new[] { head1, head2, tri[0], tri[1], tri[2] });
        }
        return pool;
    }

    /// <summary>对整个公式池求值。</summary>
    /// <summary>
    /// 批量求值。模数由调用方给（= 公式类的模），原版绝不分项取模。
    /// 默认 49 保持既有行为。
    /// </summary>
    public static int[] EvalAll(int[] attrs, List<int[]> pool, int mod = 49)
    {
        int[] res = new int[pool.Count];
        for (int i = 0; i < pool.Count; i++)
        {
            res[i] = EvalMod(attrs, pool[i], 1, mod);
        }
        return res;
    }

    /// <summary>给一组属性下标求模数（扩展项按 XyAttr 自己的模）。</summary>
    public static int ModOfExtItem(int id)
    {
        return XyAttr.ModOfItem(id);
    }

    /// <summary>直接分组统计 + 结果综合：每组 size 行，取组内次数 ≥ minCount 的号码，跨组累计。</summary>
    public static int[] Synthesize(int[] results, int size = 10, int minCount = 3)
    {
        int[] sel = new int[50];
        int[] cnt = new int[50];
        for (int start = 0; start < results.Length; start += size)
        {
            Array.Clear(cnt, 0, cnt.Length);
            int end = Math.Min(start + size, results.Length);
            for (int i = start; i < end; i++)
            {
                cnt[results[i]]++;
            }
            for (int n = 1; n <= 49; n++)
            {
                if (cnt[n] >= minCount) sel[n]++;
            }
        }
        return sel;
    }

    /// <summary>把分布排成 〖k次〗:01,02 (2码) 文本。</summary>
    public static string Describe(int[] sel)
    {
        List<string> lines = new List<string>();
        for (int k = 0; k <= sel.Length; k++)
        {
            List<int> nums = new List<int>();
            for (int n = 1; n <= 49; n++)
            {
                if (sel[n] == k) nums.Add(n);
            }
            if (nums.Count == 0) continue;
            lines.Add("〖" + k + "次〗: " + string.Join(",", nums.Select(x => x.ToString("00"))) + "  (" + nums.Count + "码)");
        }
        return string.Join("\n", lines);
    }
}
