using System;

namespace QFApp.Services;

/// <summary>
/// 功能执行的「返回值」通道（照抄逍遥的 nRet）。
///
/// 源码里每一步成不成，只看一个东西：CFanganXy::ComputeStep → ChuliFanganWindowN →
/// HandleFangangTiaojianInN → MakeXy… 的返回值 nRet。
///   · nRet = 1：参数/文件/输入都合法，计算跑完了（**哪怕一条结果也没有**）→ 成功
///     —— 例：MakeXy2GongshiZuheTiaoxuan 54641 只要进了「nRunning &gt;= 0」就 nRet = 1，
///        挑选了 0 条照样成功；MakeXy1ChaXun 19536 同理。
///   · nRet = 0：参数不成立、文件打不开、条件解析不出来、期次位置不对、抛异常 → 失败
///     —— 例：54612「没有公式组合条件或公式库无效」、54519「期次位置不对」。
/// 结果条数（nHuodeGongshi）**从来不参与**成败判定，只写进结果文本里的「挑选了 N 条」。
///
/// 所以本文件只做一个极小的东西：让功能在执行不下去的地方「报一个 nRet=0」。
/// 判定不看输出文本里有没有某个词（那套 60 多项关键词白名单已经删掉了），只看这个返回值。
///
/// 线程静态：方案运算在后台线程里跑，同一个线程内的嵌套调用（例如「送数据中心」里再调
/// 「批量」）共享同一份状态，内层失败了会冒泡到外层，和源码 nRet 一路 return 0 一致。
/// </summary>
public static class XyFuncStatus
{
	[ThreadStatic] private static int _depth;
	[ThreadStatic] private static bool _failed;
	[ThreadStatic] private static string _reason;

	/// <summary>功能调用开始（最外层才清零，嵌套调用保留内层的失败）。</summary>
	public static void Enter()
	{
		if (_depth == 0)
		{
			_failed = false;
			_reason = "";
		}
		_depth++;
	}

	/// <summary>功能调用结束。</summary>
	public static void Exit()
	{
		if (_depth > 0) _depth--;
	}

	/// <summary>
	/// 功能自己报「这一步没做成」（源码该分支 return 0）。
	/// 返回传入的文本，方便写成 <c>return XyFuncStatus.Fail("文件不存在…");</c>，
	/// 这样页面上仍然看得到原因，而步骤层按返回值判失败。
	/// </summary>
	public static string Fail(string reason)
	{
		if (!_failed)
		{
			_failed = true;
			_reason = reason ?? "执行失败";
		}
		return reason;
	}

	/// <summary>本次功能调用是否已经报过失败（= 源码 nRet &lt; 1）。</summary>
	public static bool Failed
	{
		get { return _failed; }
	}

	/// <summary>失败原因（第一条）。</summary>
	public static string Reason
	{
		get { return _reason ?? ""; }
	}
}
