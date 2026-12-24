using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Xml;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;
using Microsoft.Maui.Devices;
using Microsoft.Maui.Graphics;
using QFApp.Services.HeCai.mvcs.controller.tm_tool;
using QFApp.Services.HeCai.mvcs.model;
using QFApp.Services.HeCai.mvcs.model.enums.tm_tool;
using QFApp.Services.HeCai.mvcs.model.tm_tool;

namespace QFApp.Services.HeCai.mvcs.view.componts.tm_tool;

[XamlFilePath("mvcs\\view\\componts\\tm_tool\\Ball_TiaoMa_View.xaml")]
public class Ball_TiaoMa_View : ContentView
{
	public static readonly BindableProperty BallModelProperty = BindableProperty.Create("BallModel", typeof(Ball), typeof(Ball_TiaoMa_View), (object)new Ball(), (BindingMode)1);

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ContentView me;

	public Ball BallModel
	{
		get
		{
			return (Ball)GetValue(BallModelProperty);
		}
		set
		{
			if (value != null)
			{
				SetValue(BallModelProperty, (object)value);
			}
		}
	}

	public Ball_TiaoMa_View()
	{
		InitializeComponent();
	}

	private void TapGestureRecognizer_Tapped(object sender, TappedEventArgs e)
	{
		if (e.Parameter is Ball ball)
		{
			if (!MyGlobalData.Instance.IsLockKillOrOutCode)
			{
				ball.IsKillCode = false;
				ball.IsOutCode = false;
			}
			ball.Selected = !ball.Selected;
			ball.SelectedManual = ball.Selected;
			BallManager.Instance.ComputeSelectedCount();
			if (SettingOption.Instance.EnableHapticFeedback)
			{
				HapticFeedback.Default.Perform((HapticFeedbackType)0);
			}
		}
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("me")]
	private void InitializeComponent()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected Obj, but got Unknown
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected Obj, but got Unknown
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected Obj, but got Unknown
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected Obj, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected Obj, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected Obj, but got Unknown
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected Obj, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected Obj, but got Unknown
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected Obj, but got Unknown
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected Obj, but got Unknown
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected Obj, but got Unknown
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected Obj, but got Unknown
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected Obj, but got Unknown
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Expected Obj, but got Unknown
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Expected Obj, but got Unknown
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected Obj, but got Unknown
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Expected Obj, but got Unknown
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Expected Obj, but got Unknown
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Expected Obj, but got Unknown
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Expected Obj, but got Unknown
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Expected Obj, but got Unknown
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Expected Obj, but got Unknown
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Expected Obj, but got Unknown
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Expected Obj, but got Unknown
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Expected Obj, but got Unknown
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Expected Obj, but got Unknown
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Expected Obj, but got Unknown
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Expected Obj, but got Unknown
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Expected Obj, but got Unknown
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Expected Obj, but got Unknown
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Expected Obj, but got Unknown
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Expected Obj, but got Unknown
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Expected Obj, but got Unknown
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Expected Obj, but got Unknown
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Expected Obj, but got Unknown
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Expected Obj, but got Unknown
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Expected Obj, but got Unknown
		//IL_0213: Expected Obj, but got Unknown
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Expected Obj, but got Unknown
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Expected Obj, but got Unknown
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Expected Obj, but got Unknown
		//IL_02aa: Expected Obj, but got Unknown
		//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0311: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Unknown result type (might be due to invalid IL or missing references)
		//IL_0367: Unknown result type (might be due to invalid IL or missing references)
		//IL_036c: Unknown result type (might be due to invalid IL or missing references)
		//IL_036f: Expected Obj, but got Unknown
		//IL_0374: Expected Obj, but got Unknown
		//IL_0374: Unknown result type (might be due to invalid IL or missing references)
		//IL_0386: Unknown result type (might be due to invalid IL or missing references)
		//IL_039d: Expected Obj, but got Unknown
		//IL_03b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0408: Unknown result type (might be due to invalid IL or missing references)
		//IL_042c: Expected Obj, but got Unknown
		//IL_0427: Unknown result type (might be due to invalid IL or missing references)
		//IL_0431: Expected Obj, but got Unknown
		//IL_0436: Expected Obj, but got Unknown
		//IL_045c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0461: Unknown result type (might be due to invalid IL or missing references)
		//IL_046c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0471: Unknown result type (might be due to invalid IL or missing references)
		//IL_0481: Unknown result type (might be due to invalid IL or missing references)
		//IL_0491: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d5: Expected Obj, but got Unknown
		//IL_04d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04da: Expected Obj, but got Unknown
		//IL_04df: Expected Obj, but got Unknown
		//IL_0509: Unknown result type (might be due to invalid IL or missing references)
		//IL_050e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0519: Unknown result type (might be due to invalid IL or missing references)
		//IL_051e: Unknown result type (might be due to invalid IL or missing references)
		//IL_057a: Unknown result type (might be due to invalid IL or missing references)
		//IL_057f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0582: Expected Obj, but got Unknown
		//IL_0587: Expected Obj, but got Unknown
		//IL_0587: Unknown result type (might be due to invalid IL or missing references)
		//IL_0599: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c4: Expected Obj, but got Unknown
		//IL_05bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c9: Expected Obj, but got Unknown
		//IL_05ce: Expected Obj, but got Unknown
		//IL_05e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_060c: Unknown result type (might be due to invalid IL or missing references)
		//IL_061c: Unknown result type (might be due to invalid IL or missing references)
		//IL_062c: Unknown result type (might be due to invalid IL or missing references)
		//IL_063c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0660: Expected Obj, but got Unknown
		//IL_065b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0665: Expected Obj, but got Unknown
		//IL_066a: Expected Obj, but got Unknown
		//IL_0694: Unknown result type (might be due to invalid IL or missing references)
		//IL_0699: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b5: Expected Obj, but got Unknown
		//IL_06b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ce: Expected Obj, but got Unknown
		//IL_06c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d3: Expected Obj, but got Unknown
		//IL_06d8: Expected Obj, but got Unknown
		//IL_0704: Unknown result type (might be due to invalid IL or missing references)
		//IL_0720: Unknown result type (might be due to invalid IL or missing references)
		//IL_0725: Unknown result type (might be due to invalid IL or missing references)
		//IL_0730: Unknown result type (might be due to invalid IL or missing references)
		//IL_0735: Unknown result type (might be due to invalid IL or missing references)
		//IL_079b: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a3: Expected Obj, but got Unknown
		//IL_07a8: Expected Obj, but got Unknown
		//IL_07a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_07cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_07db: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e5: Expected Obj, but got Unknown
		//IL_07e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ea: Expected Obj, but got Unknown
		//IL_07ef: Expected Obj, but got Unknown
		//IL_0808: Unknown result type (might be due to invalid IL or missing references)
		//IL_080d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0818: Unknown result type (might be due to invalid IL or missing references)
		//IL_081d: Unknown result type (might be due to invalid IL or missing references)
		//IL_082d: Unknown result type (might be due to invalid IL or missing references)
		//IL_083d: Unknown result type (might be due to invalid IL or missing references)
		//IL_084d: Unknown result type (might be due to invalid IL or missing references)
		//IL_085d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0881: Expected Obj, but got Unknown
		//IL_087c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0886: Expected Obj, but got Unknown
		//IL_088b: Expected Obj, but got Unknown
		//IL_08a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_08bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0922: Unknown result type (might be due to invalid IL or missing references)
		//IL_0927: Unknown result type (might be due to invalid IL or missing references)
		//IL_092a: Expected Obj, but got Unknown
		//IL_092f: Expected Obj, but got Unknown
		//IL_092f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0941: Unknown result type (might be due to invalid IL or missing references)
		//IL_0953: Unknown result type (might be due to invalid IL or missing references)
		//IL_0962: Unknown result type (might be due to invalid IL or missing references)
		//IL_096c: Expected Obj, but got Unknown
		//IL_0967: Unknown result type (might be due to invalid IL or missing references)
		//IL_0971: Expected Obj, but got Unknown
		//IL_0976: Expected Obj, but got Unknown
		//IL_09a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_09bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_09cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_09db: Unknown result type (might be due to invalid IL or missing references)
		//IL_09eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_09fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a1f: Expected Obj, but got Unknown
		//IL_0a1a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a24: Expected Obj, but got Unknown
		//IL_0a29: Expected Obj, but got Unknown
		//IL_0a53: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a58: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a63: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a68: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ace: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ad3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ad6: Expected Obj, but got Unknown
		//IL_0adb: Expected Obj, but got Unknown
		//IL_0adb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b0e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b18: Expected Obj, but got Unknown
		//IL_0b13: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b1d: Expected Obj, but got Unknown
		//IL_0b22: Expected Obj, but got Unknown
		//IL_0b3b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b40: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b4b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b50: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b60: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b70: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b80: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b90: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bb4: Expected Obj, but got Unknown
		//IL_0baf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bb9: Expected Obj, but got Unknown
		//IL_0bbe: Expected Obj, but got Unknown
		//IL_0bda: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bdf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c55: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c5a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c5d: Expected Obj, but got Unknown
		//IL_0c62: Expected Obj, but got Unknown
		//IL_0c62: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c74: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c86: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c95: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c9f: Expected Obj, but got Unknown
		//IL_0c9a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ca4: Expected Obj, but got Unknown
		//IL_0ca9: Expected Obj, but got Unknown
		//IL_0cd9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cde: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ce9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cfe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d0e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d1e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d2e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d52: Expected Obj, but got Unknown
		//IL_0d4d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d57: Expected Obj, but got Unknown
		//IL_0d5c: Expected Obj, but got Unknown
		//IL_0da6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0db6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dbb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e17: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e1c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e1f: Expected Obj, but got Unknown
		//IL_0e24: Expected Obj, but got Unknown
		//IL_0e24: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e36: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e48: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e57: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e61: Expected Obj, but got Unknown
		//IL_0e5c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e66: Expected Obj, but got Unknown
		//IL_0e6b: Expected Obj, but got Unknown
		//IL_0e84: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e89: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e94: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e99: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ea9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eb9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ec9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ed9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0efd: Expected Obj, but got Unknown
		//IL_0ef8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f02: Expected Obj, but got Unknown
		//IL_0f07: Expected Obj, but got Unknown
		//IL_0f25: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f2a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f35: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f3a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f4a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f5a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f6a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f7a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f9e: Expected Obj, but got Unknown
		//IL_0f99: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fa3: Expected Obj, but got Unknown
		//IL_0fa8: Expected Obj, but got Unknown
		//IL_0fe4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fe9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ffb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1005: Expected Obj, but got Unknown
		//IL_1005: Unknown result type (might be due to invalid IL or missing references)
		//IL_1017: Unknown result type (might be due to invalid IL or missing references)
		//IL_1021: Expected Obj, but got Unknown
		//IL_101c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1026: Expected Obj, but got Unknown
		//IL_102b: Expected Obj, but got Unknown
		//IL_106e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1084: Unknown result type (might be due to invalid IL or missing references)
		//IL_109f: Unknown result type (might be due to invalid IL or missing references)
		//IL_10a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_10af: Unknown result type (might be due to invalid IL or missing references)
		//IL_10b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_1110: Unknown result type (might be due to invalid IL or missing references)
		//IL_1115: Unknown result type (might be due to invalid IL or missing references)
		//IL_1118: Expected Obj, but got Unknown
		//IL_111d: Expected Obj, but got Unknown
		//IL_111d: Unknown result type (might be due to invalid IL or missing references)
		//IL_112f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1141: Unknown result type (might be due to invalid IL or missing references)
		//IL_1150: Unknown result type (might be due to invalid IL or missing references)
		//IL_115a: Expected Obj, but got Unknown
		//IL_1155: Unknown result type (might be due to invalid IL or missing references)
		//IL_115f: Expected Obj, but got Unknown
		//IL_1164: Expected Obj, but got Unknown
		//IL_118b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1190: Unknown result type (might be due to invalid IL or missing references)
		//IL_119b: Unknown result type (might be due to invalid IL or missing references)
		//IL_11a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_11b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_11c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_11d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_11e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1204: Expected Obj, but got Unknown
		//IL_11ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_1209: Expected Obj, but got Unknown
		//IL_120e: Expected Obj, but got Unknown
		//IL_1235: Unknown result type (might be due to invalid IL or missing references)
		//IL_123a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1245: Unknown result type (might be due to invalid IL or missing references)
		//IL_124a: Unknown result type (might be due to invalid IL or missing references)
		//IL_125a: Unknown result type (might be due to invalid IL or missing references)
		//IL_126a: Unknown result type (might be due to invalid IL or missing references)
		//IL_127a: Unknown result type (might be due to invalid IL or missing references)
		//IL_128a: Unknown result type (might be due to invalid IL or missing references)
		//IL_12ae: Expected Obj, but got Unknown
		//IL_12a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_12b3: Expected Obj, but got Unknown
		//IL_12b8: Expected Obj, but got Unknown
		//IL_12f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_12f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1300: Unknown result type (might be due to invalid IL or missing references)
		//IL_1305: Unknown result type (might be due to invalid IL or missing references)
		//IL_1361: Unknown result type (might be due to invalid IL or missing references)
		//IL_1366: Unknown result type (might be due to invalid IL or missing references)
		//IL_1369: Expected Obj, but got Unknown
		//IL_136e: Expected Obj, but got Unknown
		//IL_136e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1380: Unknown result type (might be due to invalid IL or missing references)
		//IL_1392: Unknown result type (might be due to invalid IL or missing references)
		//IL_13a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_13ab: Expected Obj, but got Unknown
		//IL_13a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_13b0: Expected Obj, but got Unknown
		//IL_13b5: Expected Obj, but got Unknown
		//IL_13ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_13d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_13de: Unknown result type (might be due to invalid IL or missing references)
		//IL_13e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_13f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_1403: Unknown result type (might be due to invalid IL or missing references)
		//IL_1413: Unknown result type (might be due to invalid IL or missing references)
		//IL_1423: Unknown result type (might be due to invalid IL or missing references)
		//IL_1447: Expected Obj, but got Unknown
		//IL_1442: Unknown result type (might be due to invalid IL or missing references)
		//IL_144c: Expected Obj, but got Unknown
		//IL_1451: Expected Obj, but got Unknown
		//IL_147c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1486: Expected Obj, but got Unknown
		//IL_1481: Unknown result type (might be due to invalid IL or missing references)
		//IL_148b: Expected Obj, but got Unknown
		//IL_14ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_14cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_14f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_14fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1506: Unknown result type (might be due to invalid IL or missing references)
		//IL_150b: Unknown result type (might be due to invalid IL or missing references)
		//IL_151b: Unknown result type (might be due to invalid IL or missing references)
		//IL_152b: Unknown result type (might be due to invalid IL or missing references)
		//IL_153b: Unknown result type (might be due to invalid IL or missing references)
		//IL_154b: Unknown result type (might be due to invalid IL or missing references)
		//IL_156f: Expected Obj, but got Unknown
		//IL_156a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1574: Expected Obj, but got Unknown
		//IL_1579: Expected Obj, but got Unknown
		//IL_15d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_15eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1616: Unknown result type (might be due to invalid IL or missing references)
		//IL_161b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1626: Unknown result type (might be due to invalid IL or missing references)
		//IL_162b: Unknown result type (might be due to invalid IL or missing references)
		//IL_163b: Unknown result type (might be due to invalid IL or missing references)
		//IL_164b: Unknown result type (might be due to invalid IL or missing references)
		//IL_165b: Unknown result type (might be due to invalid IL or missing references)
		//IL_166b: Unknown result type (might be due to invalid IL or missing references)
		//IL_168f: Expected Obj, but got Unknown
		//IL_168a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1694: Expected Obj, but got Unknown
		//IL_1699: Expected Obj, but got Unknown
		//IL_16b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_16bf: Expected Obj, but got Unknown
		//IL_16df: Unknown result type (might be due to invalid IL or missing references)
		//IL_16e9: Expected Obj, but got Unknown
		//IL_16e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_16ee: Expected Obj, but got Unknown
		OnIdiomExtension val = new OnIdiomExtension();
		OnIdiomExtension val2 = new OnIdiomExtension();
		ReferenceExtension val3 = new ReferenceExtension();
		BindingExtension val4 = new BindingExtension();
		BindingExtension val5 = new BindingExtension();
		TapGestureRecognizer val6 = new TapGestureRecognizer();
		StaticResourceExtension val7 = new StaticResourceExtension();
		BindingExtension val8 = new BindingExtension();
		OnIdiomExtension val9 = new OnIdiomExtension();
		StaticResourceExtension val10 = new StaticResourceExtension();
		BindingExtension val11 = new BindingExtension();
		StaticResourceExtension val12 = new StaticResourceExtension();
		ToolThemeEnum toolThemeEnum = ToolThemeEnum.简约;
		SettingOption instance = SettingOption.Instance;
		BindingExtension val13 = new BindingExtension();
		Ellipse val14 = new Ellipse();
		StaticResourceExtension val15 = new StaticResourceExtension();
		BindingExtension val16 = new BindingExtension();
		StaticResourceExtension val17 = new StaticResourceExtension();
		ToolThemeEnum toolThemeEnum2 = ToolThemeEnum.默认;
		SettingOption instance2 = SettingOption.Instance;
		BindingExtension val18 = new BindingExtension();
		Image val19 = new Image();
		Grid val20 = new Grid();
		StaticResourceExtension val21 = new StaticResourceExtension();
		BindingExtension val22 = new BindingExtension();
		BindingExtension val23 = new BindingExtension();
		OnIdiomExtension val24 = new OnIdiomExtension();
		StaticResourceExtension val25 = new StaticResourceExtension();
		ToolModeEnum toolModeEnum = ToolModeEnum.挑码;
		BindingExtension val26 = new BindingExtension();
		SettingOption instance3 = SettingOption.Instance;
		BindingExtension val27 = new BindingExtension();
		MultiBinding val28 = new MultiBinding();
		Label val29 = new Label();
		StaticResourceExtension val30 = new StaticResourceExtension();
		BindingExtension val31 = new BindingExtension();
		Border val32 = new Border();
		BindingExtension val33 = new BindingExtension();
		Grid val34 = new Grid();
		BindingExtension val35 = new BindingExtension();
		Polyline val36 = new Polyline();
		Grid val37 = new Grid();
		Ball_TiaoMa_View ball_TiaoMa_View;
		NameScope val38 = (NameScope)(((object)NameScope.GetNameScope((BindableObject)(object)(ball_TiaoMa_View = this))) ?? ((object)new NameScope()));
		NameScope.SetNameScope((BindableObject)(object)ball_TiaoMa_View, (INameScope)(object)val38);
		((INameScope)val38).RegisterName("me", (object)ball_TiaoMa_View);
		if (((Element)ball_TiaoMa_View).StyleId == null)
		{
			((Element)ball_TiaoMa_View).StyleId = "me";
		}
		((Element)val37).transientNamescope = (INameScope)(object)val38;
		((Element)val6).transientNamescope = (INameScope)(object)val38;
		((Element)val20).transientNamescope = (INameScope)(object)val38;
		((Element)val14).transientNamescope = (INameScope)(object)val38;
		((Element)val19).transientNamescope = (INameScope)(object)val38;
		((Element)val29).transientNamescope = (INameScope)(object)val38;
		((Element)val32).transientNamescope = (INameScope)(object)val38;
		((Element)val34).transientNamescope = (INameScope)(object)val38;
		((Element)val36).transientNamescope = (INameScope)(object)val38;
		me = (ContentView)(object)ball_TiaoMa_View;
		val.Phone = "31";
		val.Default = "50";
		XamlServiceProvider val39 = new XamlServiceProvider();
		val39.Add(typeof(IProvideValueTarget), (object)new ValueTargetProvider((object)val37, (object)VisualElement.WidthRequestProperty));
		val39.Add(typeof(IXmlLineInfoProvider), (object)new XmlLineInfoProvider((IXmlLineInfo)new XmlLineInfo(9, 12)));
		object obj = ((IMarkupExtension)val).ProvideValue((IServiceProvider)val39);
		((BindableObject)val37).SetValue(VisualElement.WidthRequestProperty, (obj == null || !typeof(BindingBase).IsAssignableFrom(obj.GetType())) ? ((object)(double)obj) : obj);
		val2.Phone = "31";
		val2.Default = "50";
		XamlServiceProvider val40 = new XamlServiceProvider();
		val40.Add(typeof(IProvideValueTarget), (object)new ValueTargetProvider((object)val37, (object)VisualElement.HeightRequestProperty));
		val40.Add(typeof(IXmlLineInfoProvider), (object)new XmlLineInfoProvider((IXmlLineInfo)new XmlLineInfo(9, 49)));
		object obj2 = ((IMarkupExtension)val2).ProvideValue((IServiceProvider)val40);
		((BindableObject)val37).SetValue(VisualElement.HeightRequestProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? ((object)(double)obj2) : obj2);
		((BindableObject)val37).SetValue(View.MarginProperty, (object)new Thickness(0.5, 1.5));
		// 固定 36×36 居中，列宽变化时不会被拉成椭圆
		((BindableObject)val37).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.Center);
		((BindableObject)val37).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
		val3.Name = "me";
		XamlServiceProvider val41 = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 3];
		array[0] = val4;
		array[1] = val37;
		array[2] = ball_TiaoMa_View;
		SimpleValueTargetProvider val42 = new SimpleValueTargetProvider(array, (object)typeof(BindingExtension).GetRuntimeProperty("Source"), (INameScope[])(object)new NameScope[4] { val38, val38, val38, val38 }, (object)ball_TiaoMa_View);
		object obj3 = (object)val42;
		val41.Add(typeFromHandle, (object)val42);
		val41.Add(typeof(IReferenceProvider), obj3);
		val41.Add(typeof(IRootObjectProvider), obj3);
		object source = ((IMarkupExtension)val3).ProvideValue((IServiceProvider)val41);
		val4.Source = source;
		val4.Path = "BallModel";
		XamlServiceProvider val43 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val44 = new XmlNamespaceResolver();
		val44.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val44.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val44.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val44.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
		val44.Add("tmToolEnums", "clr-namespace:QFApp.Services.HeCai.mvcs.model.enums.tm_tool");
		val43.Add(typeFromHandle2, (object)new XamlTypeResolver((IXmlNamespaceResolver)val44, typeof(Ball_TiaoMa_View).Assembly));
		BindingBase val45 = ((IMarkupExtension<BindingBase>)(object)val4).ProvideValue((IServiceProvider)val43);
		((BindableObject)val37).SetBinding(BindableObject.BindingContextProperty, val45);
		val6.Tapped += ball_TiaoMa_View.TapGestureRecognizer_Tapped;
		XamlServiceProvider val46 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val47 = new XmlNamespaceResolver();
		val47.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val47.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val47.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val47.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
		val47.Add("tmToolEnums", "clr-namespace:QFApp.Services.HeCai.mvcs.model.enums.tm_tool");
		val46.Add(typeFromHandle3, (object)new XamlTypeResolver((IXmlNamespaceResolver)val47, typeof(Ball_TiaoMa_View).Assembly));
		BindingBase val48 = ((IMarkupExtension<BindingBase>)(object)val5).ProvideValue((IServiceProvider)val46);
		((BindableObject)val6).SetBinding(TapGestureRecognizer.CommandParameterProperty, val48);
		((View)val37).GestureRecognizers.Add((IGestureRecognizer)(object)val6);
		val7.Key = "MyBallSelectedToAlpha";
		StaticResourceExtension val49 = new StaticResourceExtension
		{
			Key = "MyBallSelectedToAlpha"
		};
		XamlServiceProvider val50 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 4];
		array2[0] = val8;
		array2[1] = val20;
		array2[2] = val37;
		array2[3] = ball_TiaoMa_View;
		SimpleValueTargetProvider val51 = new SimpleValueTargetProvider(array2, (object)typeof(BindingExtension).GetRuntimeProperty("Converter"), (INameScope[])(object)new NameScope[5] { val38, val38, val38, val38, val38 }, (object)ball_TiaoMa_View);
		object obj4 = (object)val51;
		val50.Add(typeFromHandle4, (object)val51);
		val50.Add(typeof(IReferenceProvider), obj4);
		val50.Add(typeof(IRootObjectProvider), obj4);
		val50.Add(typeof(IXmlLineInfoProvider), (object)new XmlLineInfoProvider((IXmlLineInfo)new XmlLineInfo(13, 15)));
		object converter = val49.ProvideValue((IServiceProvider)val50);
		val8.Converter = (IValueConverter)converter;
		val8.Path = "Selected";
		XamlServiceProvider val52 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val53 = new XmlNamespaceResolver();
		val53.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val53.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val53.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val53.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
		val53.Add("tmToolEnums", "clr-namespace:QFApp.Services.HeCai.mvcs.model.enums.tm_tool");
		val52.Add(typeFromHandle5, (object)new XamlTypeResolver((IXmlNamespaceResolver)val53, typeof(Ball_TiaoMa_View).Assembly));
		BindingBase val54 = ((IMarkupExtension<BindingBase>)(object)val8).ProvideValue((IServiceProvider)val52);
		((BindableObject)val20).SetBinding(VisualElement.OpacityProperty, val54);
		val9.Default = "5";
		val9.Phone = "2";
		XamlServiceProvider val55 = new XamlServiceProvider();
		val55.Add(typeof(IProvideValueTarget), (object)new ValueTargetProvider((object)val20, (object)View.MarginProperty));
		val55.Add(typeof(IXmlLineInfoProvider), (object)new XmlLineInfoProvider((IXmlLineInfo)new XmlLineInfo(13, 96)));
		object obj5 = ((IMarkupExtension)val9).ProvideValue((IServiceProvider)val55);
		((BindableObject)val20).SetValue(View.MarginProperty, (obj5 == null || !typeof(BindingBase).IsAssignableFrom(obj5.GetType())) ? ((object)(Thickness)obj5) : obj5);
		val10.Key = "MyBallRgbToColorConverter";
		StaticResourceExtension val56 = new StaticResourceExtension
		{
			Key = "MyBallRgbToColorConverter"
		};
		XamlServiceProvider val57 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 5];
		array3[0] = val11;
		array3[1] = val14;
		array3[2] = val20;
		array3[3] = val37;
		array3[4] = ball_TiaoMa_View;
		SimpleValueTargetProvider val58 = new SimpleValueTargetProvider(array3, (object)typeof(BindingExtension).GetRuntimeProperty("Converter"), (INameScope[])(object)new NameScope[6] { val38, val38, val38, val38, val38, val38 }, (object)ball_TiaoMa_View);
		object obj6 = (object)val58;
		val57.Add(typeFromHandle6, (object)val58);
		val57.Add(typeof(IReferenceProvider), obj6);
		val57.Add(typeof(IRootObjectProvider), obj6);
		val57.Add(typeof(IXmlLineInfoProvider), (object)new XmlLineInfoProvider((IXmlLineInfo)new XmlLineInfo(14, 22)));
		object converter2 = val56.ProvideValue((IServiceProvider)val57);
		val11.Converter = (IValueConverter)converter2;
		val11.Path = "Rgb";
		XamlServiceProvider val59 = new XamlServiceProvider();
		Type? typeFromHandle7 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val60 = new XmlNamespaceResolver();
		val60.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val60.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val60.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val60.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
		val60.Add("tmToolEnums", "clr-namespace:QFApp.Services.HeCai.mvcs.model.enums.tm_tool");
		val59.Add(typeFromHandle7, (object)new XamlTypeResolver((IXmlNamespaceResolver)val60, typeof(Ball_TiaoMa_View).Assembly));
		BindingBase val61 = ((IMarkupExtension<BindingBase>)(object)val11).ProvideValue((IServiceProvider)val59);
		((BindableObject)val14).SetBinding(Shape.FillProperty, val61);
		val12.Key = "IsEqualConverter";
		StaticResourceExtension val62 = new StaticResourceExtension
		{
			Key = "IsEqualConverter"
		};
		XamlServiceProvider val63 = new XamlServiceProvider();
		Type? typeFromHandle8 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 5];
		array4[0] = val13;
		array4[1] = val14;
		array4[2] = val20;
		array4[3] = val37;
		array4[4] = ball_TiaoMa_View;
		SimpleValueTargetProvider val64 = new SimpleValueTargetProvider(array4, (object)typeof(BindingExtension).GetRuntimeProperty("Converter"), (INameScope[])(object)new NameScope[6] { val38, val38, val38, val38, val38, val38 }, (object)ball_TiaoMa_View);
		object obj7 = (object)val64;
		val63.Add(typeFromHandle8, (object)val64);
		val63.Add(typeof(IReferenceProvider), obj7);
		val63.Add(typeof(IRootObjectProvider), obj7);
		val63.Add(typeof(IXmlLineInfoProvider), (object)new XmlLineInfoProvider((IXmlLineInfo)new XmlLineInfo(14, 100)));
		object converter3 = val62.ProvideValue((IServiceProvider)val63);
		val13.Converter = (IValueConverter)converter3;
		val13.ConverterParameter = toolThemeEnum;
		val13.Source = instance;
		val13.Path = "AppTheme";
		XamlServiceProvider val65 = new XamlServiceProvider();
		Type? typeFromHandle9 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val66 = new XmlNamespaceResolver();
		val66.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val66.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val66.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val66.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
		val66.Add("tmToolEnums", "clr-namespace:QFApp.Services.HeCai.mvcs.model.enums.tm_tool");
		val65.Add(typeFromHandle9, (object)new XamlTypeResolver((IXmlNamespaceResolver)val66, typeof(Ball_TiaoMa_View).Assembly));
		BindingBase val67 = ((IMarkupExtension<BindingBase>)(object)val13).ProvideValue((IServiceProvider)val65);
		((BindableObject)val14).SetBinding(VisualElement.IsVisibleProperty, val67);
		((Layout)val20).Children.Add((IView)(object)val14);
		val15.Key = "MyRgbToBallSkinConverter";
		StaticResourceExtension val68 = new StaticResourceExtension
		{
			Key = "MyRgbToBallSkinConverter"
		};
		XamlServiceProvider val69 = new XamlServiceProvider();
		Type? typeFromHandle10 = typeof(IProvideValueTarget);
		object[] array5 = new object[0 + 5];
		array5[0] = val16;
		array5[1] = val19;
		array5[2] = val20;
		array5[3] = val37;
		array5[4] = ball_TiaoMa_View;
		SimpleValueTargetProvider val70 = new SimpleValueTargetProvider(array5, (object)typeof(BindingExtension).GetRuntimeProperty("Converter"), (INameScope[])(object)new NameScope[6] { val38, val38, val38, val38, val38, val38 }, (object)ball_TiaoMa_View);
		object obj8 = (object)val70;
		val69.Add(typeFromHandle10, (object)val70);
		val69.Add(typeof(IReferenceProvider), obj8);
		val69.Add(typeof(IRootObjectProvider), obj8);
		val69.Add(typeof(IXmlLineInfoProvider), (object)new XmlLineInfoProvider((IXmlLineInfo)new XmlLineInfo(15, 20)));
		object converter4 = val68.ProvideValue((IServiceProvider)val69);
		val16.Converter = (IValueConverter)converter4;
		val16.Path = "Rgb";
		XamlServiceProvider val71 = new XamlServiceProvider();
		Type? typeFromHandle11 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val72 = new XmlNamespaceResolver();
		val72.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val72.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val72.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val72.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
		val72.Add("tmToolEnums", "clr-namespace:QFApp.Services.HeCai.mvcs.model.enums.tm_tool");
		val71.Add(typeFromHandle11, (object)new XamlTypeResolver((IXmlNamespaceResolver)val72, typeof(Ball_TiaoMa_View).Assembly));
		BindingBase val73 = ((IMarkupExtension<BindingBase>)(object)val16).ProvideValue((IServiceProvider)val71);
		((BindableObject)val19).SetBinding(Image.SourceProperty, val73);
		val17.Key = "IsEqualConverter";
		StaticResourceExtension val74 = new StaticResourceExtension
		{
			Key = "IsEqualConverter"
		};
		XamlServiceProvider val75 = new XamlServiceProvider();
		Type? typeFromHandle12 = typeof(IProvideValueTarget);
		object[] array6 = new object[0 + 5];
		array6[0] = val18;
		array6[1] = val19;
		array6[2] = val20;
		array6[3] = val37;
		array6[4] = ball_TiaoMa_View;
		SimpleValueTargetProvider val76 = new SimpleValueTargetProvider(array6, (object)typeof(BindingExtension).GetRuntimeProperty("Converter"), (INameScope[])(object)new NameScope[6] { val38, val38, val38, val38, val38, val38 }, (object)ball_TiaoMa_View);
		object obj9 = (object)val76;
		val75.Add(typeFromHandle12, (object)val76);
		val75.Add(typeof(IReferenceProvider), obj9);
		val75.Add(typeof(IRootObjectProvider), obj9);
		val75.Add(typeof(IXmlLineInfoProvider), (object)new XmlLineInfoProvider((IXmlLineInfo)new XmlLineInfo(15, 99)));
		object converter5 = val74.ProvideValue((IServiceProvider)val75);
		val18.Converter = (IValueConverter)converter5;
		val18.ConverterParameter = toolThemeEnum2;
		val18.Source = instance2;
		val18.Path = "AppTheme";
		XamlServiceProvider val77 = new XamlServiceProvider();
		Type? typeFromHandle13 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val78 = new XmlNamespaceResolver();
		val78.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val78.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val78.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val78.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
		val78.Add("tmToolEnums", "clr-namespace:QFApp.Services.HeCai.mvcs.model.enums.tm_tool");
		val77.Add(typeFromHandle13, (object)new XamlTypeResolver((IXmlNamespaceResolver)val78, typeof(Ball_TiaoMa_View).Assembly));
		BindingBase val79 = ((IMarkupExtension<BindingBase>)(object)val18).ProvideValue((IServiceProvider)val77);
		((BindableObject)val19).SetBinding(VisualElement.IsVisibleProperty, val79);
		((BindableObject)val19).SetValue(Image.AspectProperty, (object)(Aspect)0);
		((Layout)val20).Children.Add((IView)(object)val19);
		((Layout)val37).Children.Add((IView)(object)val20);
		val21.Key = "MySelectedToAlpha";
		StaticResourceExtension val80 = new StaticResourceExtension
		{
			Key = "MySelectedToAlpha"
		};
		XamlServiceProvider val81 = new XamlServiceProvider();
		Type? typeFromHandle14 = typeof(IProvideValueTarget);
		object[] array7 = new object[0 + 4];
		array7[0] = val22;
		array7[1] = val29;
		array7[2] = val37;
		array7[3] = ball_TiaoMa_View;
		SimpleValueTargetProvider val82 = new SimpleValueTargetProvider(array7, (object)typeof(BindingExtension).GetRuntimeProperty("Converter"), (INameScope[])(object)new NameScope[5] { val38, val38, val38, val38, val38 }, (object)ball_TiaoMa_View);
		object obj10 = (object)val82;
		val81.Add(typeFromHandle14, (object)val82);
		val81.Add(typeof(IReferenceProvider), obj10);
		val81.Add(typeof(IRootObjectProvider), obj10);
		val81.Add(typeof(IXmlLineInfoProvider), (object)new XmlLineInfoProvider((IXmlLineInfo)new XmlLineInfo(17, 17)));
		object converter6 = val80.ProvideValue((IServiceProvider)val81);
		val22.Converter = (IValueConverter)converter6;
		val22.Path = "Selected";
		XamlServiceProvider val83 = new XamlServiceProvider();
		Type? typeFromHandle15 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val84 = new XmlNamespaceResolver();
		val84.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val84.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val84.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val84.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
		val84.Add("tmToolEnums", "clr-namespace:QFApp.Services.HeCai.mvcs.model.enums.tm_tool");
		val83.Add(typeFromHandle15, (object)new XamlTypeResolver((IXmlNamespaceResolver)val84, typeof(Ball_TiaoMa_View).Assembly));
		BindingBase val85 = ((IMarkupExtension<BindingBase>)(object)val22).ProvideValue((IServiceProvider)val83);
		((BindableObject)val29).SetBinding(VisualElement.OpacityProperty, val85);
		val23.Path = "NumStr";
		XamlServiceProvider val86 = new XamlServiceProvider();
		Type? typeFromHandle16 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val87 = new XmlNamespaceResolver();
		val87.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val87.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val87.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val87.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
		val87.Add("tmToolEnums", "clr-namespace:QFApp.Services.HeCai.mvcs.model.enums.tm_tool");
		val86.Add(typeFromHandle16, (object)new XamlTypeResolver((IXmlNamespaceResolver)val87, typeof(Ball_TiaoMa_View).Assembly));
		BindingBase val88 = ((IMarkupExtension<BindingBase>)(object)val23).ProvideValue((IServiceProvider)val86);
		((BindableObject)val29).SetBinding(Label.TextProperty, val88);
		((BindableObject)val29).SetValue(Label.FontAttributesProperty, (object)(FontAttributes)1);
		val24.Phone = "13";
		val24.Default = "18";
		XamlServiceProvider val89 = new XamlServiceProvider();
		val89.Add(typeof(IProvideValueTarget), (object)new ValueTargetProvider((object)val29, (object)Label.FontSizeProperty));
		val89.Add(typeof(IXmlLineInfoProvider), (object)new XmlLineInfoProvider((IXmlLineInfo)new XmlLineInfo(17, 141)));
		object obj11 = ((IMarkupExtension)val24).ProvideValue((IServiceProvider)val89);
		((BindableObject)val29).SetValue(Label.FontSizeProperty, (obj11 == null || !typeof(BindingBase).IsAssignableFrom(obj11.GetType())) ? ((object)(double)obj11) : obj11);
		((BindableObject)val29).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.Center);
		((BindableObject)val29).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
		val25.Key = "MyBallLabelColorMultiConverter";
		StaticResourceExtension val90 = new StaticResourceExtension
		{
			Key = "MyBallLabelColorMultiConverter"
		};
		XamlServiceProvider val91 = new XamlServiceProvider();
		Type? typeFromHandle17 = typeof(IProvideValueTarget);
		object[] array8 = new object[0 + 4];
		array8[0] = val28;
		array8[1] = val29;
		array8[2] = val37;
		array8[3] = ball_TiaoMa_View;
		SimpleValueTargetProvider val92 = new SimpleValueTargetProvider(array8, (object)typeof(MultiBinding).GetRuntimeProperty("Converter"), (INameScope[])(object)new NameScope[5] { val38, val38, val38, val38, val38 }, (object)ball_TiaoMa_View);
		object obj12 = (object)val92;
		val91.Add(typeFromHandle17, (object)val92);
		val91.Add(typeof(IReferenceProvider), obj12);
		val91.Add(typeof(IRootObjectProvider), obj12);
		val91.Add(typeof(IXmlLineInfoProvider), (object)new XmlLineInfoProvider((IXmlLineInfo)new XmlLineInfo(19, 31)));
		object converter7 = val90.ProvideValue((IServiceProvider)val91);
		val28.Converter = (IMultiValueConverter)converter7;
		val28.ConverterParameter = toolModeEnum;
		val26.Path = "Selected";
		XamlServiceProvider val93 = new XamlServiceProvider();
		Type? typeFromHandle18 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val94 = new XmlNamespaceResolver();
		val94.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val94.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val94.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val94.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
		val94.Add("tmToolEnums", "clr-namespace:QFApp.Services.HeCai.mvcs.model.enums.tm_tool");
		val93.Add(typeFromHandle18, (object)new XamlTypeResolver((IXmlNamespaceResolver)val94, typeof(Ball_TiaoMa_View).Assembly));
		BindingBase item = ((IMarkupExtension<BindingBase>)(object)val26).ProvideValue((IServiceProvider)val93);
		val28.Bindings.Add(item);
		val27.Path = "AppTheme";
		val27.Source = instance3;
		XamlServiceProvider val95 = new XamlServiceProvider();
		Type? typeFromHandle19 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val96 = new XmlNamespaceResolver();
		val96.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val96.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val96.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val96.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
		val96.Add("tmToolEnums", "clr-namespace:QFApp.Services.HeCai.mvcs.model.enums.tm_tool");
		val95.Add(typeFromHandle19, (object)new XamlTypeResolver((IXmlNamespaceResolver)val96, typeof(Ball_TiaoMa_View).Assembly));
		BindingBase item2 = ((IMarkupExtension<BindingBase>)(object)val27).ProvideValue((IServiceProvider)val95);
		val28.Bindings.Add(item2);
		((BindableObject)val29).SetBinding(Label.TextColorProperty, (BindingBase)(object)val28);
		((Layout)val37).Children.Add((IView)(object)val29);
		val30.Key = "InvertedBoolConverter";
		StaticResourceExtension val97 = new StaticResourceExtension
		{
			Key = "InvertedBoolConverter"
		};
		XamlServiceProvider val98 = new XamlServiceProvider();
		Type? typeFromHandle20 = typeof(IProvideValueTarget);
		object[] array9 = new object[0 + 4];
		array9[0] = val31;
		array9[1] = val32;
		array9[2] = val37;
		array9[3] = ball_TiaoMa_View;
		SimpleValueTargetProvider val99 = new SimpleValueTargetProvider(array9, (object)typeof(BindingExtension).GetRuntimeProperty("Converter"), (INameScope[])(object)new NameScope[5] { val38, val38, val38, val38, val38 }, (object)ball_TiaoMa_View);
		object obj13 = (object)val99;
		val98.Add(typeFromHandle20, (object)val99);
		val98.Add(typeof(IReferenceProvider), obj13);
		val98.Add(typeof(IRootObjectProvider), obj13);
		val98.Add(typeof(IXmlLineInfoProvider), (object)new XmlLineInfoProvider((IXmlLineInfo)new XmlLineInfo(25, 18)));
		object converter8 = val97.ProvideValue((IServiceProvider)val98);
		val31.Converter = (IValueConverter)converter8;
		val31.Path = "SelectedManual";
		XamlServiceProvider val100 = new XamlServiceProvider();
		Type? typeFromHandle21 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val101 = new XmlNamespaceResolver();
		val101.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val101.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val101.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val101.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
		val101.Add("tmToolEnums", "clr-namespace:QFApp.Services.HeCai.mvcs.model.enums.tm_tool");
		val100.Add(typeFromHandle21, (object)new XamlTypeResolver((IXmlNamespaceResolver)val101, typeof(Ball_TiaoMa_View).Assembly));
		BindingBase val102 = ((IMarkupExtension<BindingBase>)(object)val31).ProvideValue((IServiceProvider)val100);
		((BindableObject)val32).SetBinding(VisualElement.IsVisibleProperty, val102);
		((BindableObject)val32).SetValue(Border.StrokeProperty, (object)new SolidColorBrush(new Color(2f / 15f, 139f / 255f, 2f / 15f, 127f / 255f)));
		((BindableObject)val32).SetValue(Border.StrokeThicknessProperty, (object)1.0);
		((BindableObject)val32).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.End);
		((BindableObject)val32).SetValue(View.MarginProperty, (object)new Thickness(2.0));
		((Layout)val37).Children.Add((IView)(object)val32);
		val33.Path = "IsOutCode";
		XamlServiceProvider val103 = new XamlServiceProvider();
		Type? typeFromHandle22 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val104 = new XmlNamespaceResolver();
		val104.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val104.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val104.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val104.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
		val104.Add("tmToolEnums", "clr-namespace:QFApp.Services.HeCai.mvcs.model.enums.tm_tool");
		val103.Add(typeFromHandle22, (object)new XamlTypeResolver((IXmlNamespaceResolver)val104, typeof(Ball_TiaoMa_View).Assembly));
		BindingBase val105 = ((IMarkupExtension<BindingBase>)(object)val33).ProvideValue((IServiceProvider)val103);
		((BindableObject)val34).SetBinding(VisualElement.IsVisibleProperty, val105);
		((BindableObject)val34).SetValue(VisualElement.BackgroundProperty, (object)Brush.Yellow);
		((BindableObject)val34).SetValue(VisualElement.WidthRequestProperty, (object)4.0);
		((BindableObject)val34).SetValue(VisualElement.HeightRequestProperty, (object)4.0);
		((BindableObject)val34).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Start);
		((BindableObject)val34).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.End);
		((Layout)val37).Children.Add((IView)(object)val34);
		val35.Path = "IsKillCode";
		XamlServiceProvider val106 = new XamlServiceProvider();
		Type? typeFromHandle23 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val107 = new XmlNamespaceResolver();
		val107.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val107.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val107.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val107.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
		val107.Add("tmToolEnums", "clr-namespace:QFApp.Services.HeCai.mvcs.model.enums.tm_tool");
		val106.Add(typeFromHandle23, (object)new XamlTypeResolver((IXmlNamespaceResolver)val107, typeof(Ball_TiaoMa_View).Assembly));
		BindingBase val108 = ((IMarkupExtension<BindingBase>)(object)val35).ProvideValue((IServiceProvider)val106);
		((BindableObject)val36).SetBinding(VisualElement.IsVisibleProperty, val108);
		((BindableObject)val36).SetValue(Polyline.PointsProperty, ((TypeConverter)new PointCollectionConverter()).ConvertFromInvariantString("28,0 0,28"));
		((BindableObject)val36).SetValue(Shape.StrokeProperty, (object)new SolidColorBrush(new Color(32f / 255f, 31f / 255f, 31f / 255f, 1f)));
		((BindableObject)val36).SetValue(Shape.StrokeThicknessProperty, (object)4.0);
		((Layout)val37).Children.Add((IView)(object)val36);
		((BindableObject)ball_TiaoMa_View).SetValue(ContentView.ContentProperty, (object)val37);
	}
}
