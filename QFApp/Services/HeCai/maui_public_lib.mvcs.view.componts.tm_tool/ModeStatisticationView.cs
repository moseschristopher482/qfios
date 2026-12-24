using System;
using System.CodeDom.Compiler;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Windows.Input;
using System.Xml;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Layouts;
using Syncfusion.Maui.Toolkit;
using Syncfusion.Maui.Toolkit.Buttons;
using QFApp.Services.HeCai.mvcs.controller.tm_tool;
using QFApp.Services.HeCai.mvcs.model.enums.tm_tool;
using QFApp.Services.HeCai.mvcs.model.tm_tool;

namespace QFApp.Services.HeCai.mvcs.view.componts.tm_tool;

[XamlFilePath("mvcs\\view\\componts\\tm_tool\\ModeStatisticationView.xaml")]
public class ModeStatisticationView : ContentView
{
	public static readonly BindableProperty IsFilterParenthesesContentProperty = BindableProperty.Create("IsFilterParenthesesContent", typeof(bool), typeof(ModeStatisticationView), (object)true, (BindingMode)1);

	public static readonly BindableProperty IsFullNumedReductionProperty = BindableProperty.Create("IsFullNumedReduction", typeof(bool), typeof(ModeStatisticationView), (object)false, (BindingMode)1);

	public static readonly BindableProperty ShowBtnNumsLabelProperty = BindableProperty.Create("ShowBtnNumsLabel", typeof(string), typeof(ModeStatisticationView), (object)"显示数字", (BindingMode)1);

	public static readonly BindableProperty ShowBtnNumsProperty = BindableProperty.Create("ShowBtnNums", typeof(bool), typeof(ModeStatisticationView), (object)true, (BindingMode)1);

	private StatisticationModeController statisticationModeController;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ContentView me;

	public bool ShowBtnNums
	{
		get
		{
			return (bool)GetValue(ShowBtnNumsProperty);
		}
		set
		{
			SetValue(ShowBtnNumsProperty, (object)value);
			ShowBtnNumsLabel = (value ? "隐藏数字" : "显示数字");
		}
	}

	public bool IsFilterParenthesesContent
	{
		get
		{
			return (bool)GetValue(IsFilterParenthesesContentProperty);
		}
		set
		{
			SetValue(IsFilterParenthesesContentProperty, (object)value);
		}
	}

	public bool IsFullNumedReduction
	{
		get
		{
			return (bool)GetValue(IsFullNumedReductionProperty);
		}
		set
		{
			SetValue(IsFullNumedReductionProperty, (object)value);
		}
	}

	public string ShowBtnNumsLabel
	{
		get
		{
			return (string)GetValue(ShowBtnNumsLabelProperty);
		}
		set
		{
			SetValue(ShowBtnNumsLabelProperty, (object)value);
		}
	}

	public ICommand? OneClickKillOrOutCodeCommand
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Expected Obj, but got Unknown
			return (ICommand?)new Command((Action)(() =>
			{
				try
				{
					// 只保留统计器模式：不再跳去挑码模式
					TiaoMaModeController.Instance.KillCodeStr = MyGlobalData.Instance.InputData;
					TiaoMaModeController.Instance.ShowKillCode = true;
				}
				catch (Exception)
				{
				}
			}));
		}
	}

	public ICommand? ShowNumBtnsCommand
	{
		get
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected Obj, but got Unknown
			return (ICommand?)new Command((Action)(() =>
			{
				ShowBtnNums = !ShowBtnNums;
			}));
		}
	}

	public ICommand? ClearInpuDataCommand
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Expected Obj, but got Unknown
			return (ICommand?)new Command((Action)(async () =>
			{
				if (Application.Current != null)
				{
					Page page = Application.Current.Windows[0].Page;
					if (page != null && await page.DisplayAlertAsync("警告!", "是否清空?", "是", "否"))
					{
						MyGlobalData.Instance.ClearInputData();
						for (int i = 0; i < MyGlobalData.Instance.ZodiacCategoryListForTongji.Count; i++)
						{
							CategorySelectedInfo categorySelectedInfo = MyGlobalData.Instance.ZodiacCategoryListForTongji[i];
							categorySelectedInfo.Selected = false;
							categorySelectedInfo.IsKillCode = false;
							categorySelectedInfo.IsOutCode = false;
							categorySelectedInfo.SelectedNum = 0;
						}
						ObservableCollection<CategorySelectedInfo>[] array = MyGlobalData.Instance._Arr();
						foreach (ObservableCollection<CategorySelectedInfo> observableCollection in array)
						{
							for (int k = 0; k < observableCollection.Count; k++)
							{
								CategorySelectedInfo categorySelectedInfo2 = observableCollection[k];
								categorySelectedInfo2.Selected = false;
								categorySelectedInfo2.IsKillCode = false;
								categorySelectedInfo2.IsOutCode = false;
								categorySelectedInfo2.SelectedNum = 0;
							}
						}
						for (int l = 0; l < BallManager.Instance.BallList.Count; l++)
						{
							BallManager.Instance.BallList[l].Selected = false;
							BallManager.Instance.BallList[l].SelectedManual = false;
							BallManager.Instance.BallList[l].IsKillCode = false;
							BallManager.Instance.BallList[l].IsOutCode = false;
						}
						BallManager.Instance.ComputeSelectedCount();
					}
				}
			}));
		}
	}

	public ICommand? StatFromInputDataCommand
	{
		get
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected Obj, but got Unknown
			return (ICommand?)new Command((Action)(() =>
			{
				statisticationModeController.Build(IsFullNumedReduction, IsFilterParenthesesContent);
			}));
		}
	}

	public ModeStatisticationView()
	{
		InitializeComponent();
		statisticationModeController = new StatisticationModeController();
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
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected Obj, but got Unknown
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected Obj, but got Unknown
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Expected Obj, but got Unknown
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected Obj, but got Unknown
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected Obj, but got Unknown
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected Obj, but got Unknown
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected Obj, but got Unknown
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Expected Obj, but got Unknown
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Expected Obj, but got Unknown
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Expected Obj, but got Unknown
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Expected Obj, but got Unknown
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Expected Obj, but got Unknown
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Expected Obj, but got Unknown
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Expected Obj, but got Unknown
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Expected Obj, but got Unknown
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Expected Obj, but got Unknown
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Expected Obj, but got Unknown
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Expected Obj, but got Unknown
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Expected Obj, but got Unknown
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Expected Obj, but got Unknown
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Expected Obj, but got Unknown
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Expected Obj, but got Unknown
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Expected Obj, but got Unknown
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Expected Obj, but got Unknown
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Expected Obj, but got Unknown
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Expected Obj, but got Unknown
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Expected Obj, but got Unknown
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Expected Obj, but got Unknown
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Expected Obj, but got Unknown
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Expected Obj, but got Unknown
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Expected Obj, but got Unknown
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Expected Obj, but got Unknown
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Expected Obj, but got Unknown
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Expected Obj, but got Unknown
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Expected Obj, but got Unknown
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Expected Obj, but got Unknown
		//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Expected Obj, but got Unknown
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c5: Expected Obj, but got Unknown
		//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Expected Obj, but got Unknown
		//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0310: Unknown result type (might be due to invalid IL or missing references)
		//IL_03de: Unknown result type (might be due to invalid IL or missing references)
		//IL_041c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0487: Unknown result type (might be due to invalid IL or missing references)
		//IL_04af: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_052d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0532: Unknown result type (might be due to invalid IL or missing references)
		//IL_0535: Expected Obj, but got Unknown
		//IL_053a: Expected Obj, but got Unknown
		//IL_053a: Unknown result type (might be due to invalid IL or missing references)
		//IL_054c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0563: Expected Obj, but got Unknown
		//IL_0579: Unknown result type (might be due to invalid IL or missing references)
		//IL_057e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0589: Unknown result type (might be due to invalid IL or missing references)
		//IL_058e: Unknown result type (might be due to invalid IL or missing references)
		//IL_059e: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_05be: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_05de: Unknown result type (might be due to invalid IL or missing references)
		//IL_0602: Expected Obj, but got Unknown
		//IL_05fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0607: Expected Obj, but got Unknown
		//IL_060c: Expected Obj, but got Unknown
		//IL_0623: Unknown result type (might be due to invalid IL or missing references)
		//IL_074e: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_07de: Unknown result type (might be due to invalid IL or missing references)
		//IL_0858: Unknown result type (might be due to invalid IL or missing references)
		//IL_085d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0860: Expected Obj, but got Unknown
		//IL_0865: Expected Obj, but got Unknown
		//IL_0865: Unknown result type (might be due to invalid IL or missing references)
		//IL_0877: Unknown result type (might be due to invalid IL or missing references)
		//IL_088e: Expected Obj, but got Unknown
		//IL_08a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_08bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_08cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_08dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_08fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_090c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0930: Expected Obj, but got Unknown
		//IL_092b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0935: Expected Obj, but got Unknown
		//IL_093a: Expected Obj, but got Unknown
		//IL_0a7b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a85: Expected Obj, but got Unknown
		//IL_0a80: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a8a: Expected Obj, but got Unknown
		//IL_0ab6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac0: Expected Obj, but got Unknown
		//IL_0af1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b01: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b06: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b16: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b26: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b36: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b46: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b56: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b7a: Expected Obj, but got Unknown
		//IL_0b75: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b7f: Expected Obj, but got Unknown
		//IL_0b84: Expected Obj, but got Unknown
		//IL_0bbf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c3c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cf8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d38: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d3d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0db2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0db5: Expected Obj, but got Unknown
		//IL_0dba: Expected Obj, but got Unknown
		//IL_0dba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dcc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0de3: Expected Obj, but got Unknown
		//IL_0dfc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e01: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e0c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e11: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e21: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e31: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e41: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e51: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e61: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e85: Expected Obj, but got Unknown
		//IL_0e80: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e8a: Expected Obj, but got Unknown
		//IL_0e8f: Expected Obj, but got Unknown
		//IL_0f48: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f77: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f7c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ff1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ff4: Expected Obj, but got Unknown
		//IL_0ff9: Expected Obj, but got Unknown
		//IL_0ff9: Unknown result type (might be due to invalid IL or missing references)
		//IL_100b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1022: Expected Obj, but got Unknown
		//IL_103b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1040: Unknown result type (might be due to invalid IL or missing references)
		//IL_104b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1050: Unknown result type (might be due to invalid IL or missing references)
		//IL_1060: Unknown result type (might be due to invalid IL or missing references)
		//IL_1070: Unknown result type (might be due to invalid IL or missing references)
		//IL_1080: Unknown result type (might be due to invalid IL or missing references)
		//IL_1090: Unknown result type (might be due to invalid IL or missing references)
		//IL_10a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_10c4: Expected Obj, but got Unknown
		//IL_10bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_10c9: Expected Obj, but got Unknown
		//IL_10ce: Expected Obj, but got Unknown
		//IL_10ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_10f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1161: Unknown result type (might be due to invalid IL or missing references)
		//IL_1166: Unknown result type (might be due to invalid IL or missing references)
		//IL_1169: Expected Obj, but got Unknown
		//IL_116e: Expected Obj, but got Unknown
		//IL_116e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1180: Unknown result type (might be due to invalid IL or missing references)
		//IL_1197: Expected Obj, but got Unknown
		//IL_11b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_11b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_11c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_11c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_11d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_11e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_11f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1205: Unknown result type (might be due to invalid IL or missing references)
		//IL_1215: Unknown result type (might be due to invalid IL or missing references)
		//IL_1239: Expected Obj, but got Unknown
		//IL_1234: Unknown result type (might be due to invalid IL or missing references)
		//IL_123e: Expected Obj, but got Unknown
		//IL_1243: Expected Obj, but got Unknown
		//IL_130a: Unknown result type (might be due to invalid IL or missing references)
		//IL_134a: Unknown result type (might be due to invalid IL or missing references)
		//IL_134f: Unknown result type (might be due to invalid IL or missing references)
		//IL_13bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_13c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_13c7: Expected Obj, but got Unknown
		//IL_13cc: Expected Obj, but got Unknown
		//IL_13cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_13de: Unknown result type (might be due to invalid IL or missing references)
		//IL_13f5: Expected Obj, but got Unknown
		//IL_140e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1413: Unknown result type (might be due to invalid IL or missing references)
		//IL_141e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1423: Unknown result type (might be due to invalid IL or missing references)
		//IL_1433: Unknown result type (might be due to invalid IL or missing references)
		//IL_1443: Unknown result type (might be due to invalid IL or missing references)
		//IL_1453: Unknown result type (might be due to invalid IL or missing references)
		//IL_1463: Unknown result type (might be due to invalid IL or missing references)
		//IL_1473: Unknown result type (might be due to invalid IL or missing references)
		//IL_1497: Expected Obj, but got Unknown
		//IL_1492: Unknown result type (might be due to invalid IL or missing references)
		//IL_149c: Expected Obj, but got Unknown
		//IL_14a1: Expected Obj, but got Unknown
		//IL_155a: Unknown result type (might be due to invalid IL or missing references)
		//IL_159a: Unknown result type (might be due to invalid IL or missing references)
		//IL_159f: Unknown result type (might be due to invalid IL or missing references)
		//IL_160f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1614: Unknown result type (might be due to invalid IL or missing references)
		//IL_1617: Expected Obj, but got Unknown
		//IL_161c: Expected Obj, but got Unknown
		//IL_161c: Unknown result type (might be due to invalid IL or missing references)
		//IL_162e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1645: Expected Obj, but got Unknown
		//IL_165e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1663: Unknown result type (might be due to invalid IL or missing references)
		//IL_166e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1673: Unknown result type (might be due to invalid IL or missing references)
		//IL_1683: Unknown result type (might be due to invalid IL or missing references)
		//IL_1693: Unknown result type (might be due to invalid IL or missing references)
		//IL_16a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_16b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_16c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_16e7: Expected Obj, but got Unknown
		//IL_16e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_16ec: Expected Obj, but got Unknown
		//IL_16f1: Expected Obj, but got Unknown
		Label val = new Label();
		Label val2 = new Label();
		ReferenceExtension val3 = new ReferenceExtension();
		BindingExtension val4 = new BindingExtension();
		Setter val5 = new Setter();
		VisualState val6 = new VisualState();
		Setter val7 = new Setter();
		VisualState val8 = new VisualState();
		VisualStateGroup val9 = new VisualStateGroup();
		VisualStateGroupList val10 = new VisualStateGroupList();
		CheckBox val11 = new CheckBox();
		HorizontalStackLayout val12 = new HorizontalStackLayout();
		Label val13 = new Label();
		ReferenceExtension val14 = new ReferenceExtension();
		BindingExtension val15 = new BindingExtension();
		Setter val16 = new Setter();
		VisualState val17 = new VisualState();
		Setter val18 = new Setter();
		VisualState val19 = new VisualState();
		VisualStateGroup val20 = new VisualStateGroup();
		VisualStateGroupList val21 = new VisualStateGroupList();
		CheckBox val22 = new CheckBox();
		HorizontalStackLayout val23 = new HorizontalStackLayout();
		HorizontalStackLayout val24 = new HorizontalStackLayout();
		FlexLayout val25 = new FlexLayout();
		MyGlobalData instance = MyGlobalData.Instance;
		BindingExtension val26 = new BindingExtension();
		Editor val27 = new Editor();
		ReferenceExtension val28 = new ReferenceExtension();
		BindingExtension val29 = new BindingExtension();
		SfButton val30 = new SfButton();
		ReferenceExtension val31 = new ReferenceExtension();
		BindingExtension val32 = new BindingExtension();
		ReferenceExtension val33 = new ReferenceExtension();
		BindingExtension val34 = new BindingExtension();
		SfButton val35 = new SfButton();
		HorizontalStackLayout val36 = new HorizontalStackLayout();
		ReferenceExtension val37 = new ReferenceExtension();
		BindingExtension val38 = new BindingExtension();
		SfButton val39 = new SfButton();
		ReferenceExtension val40 = new ReferenceExtension();
		BindingExtension val41 = new BindingExtension();
		SfButton val42 = new SfButton();
		HorizontalStackLayout val43 = new HorizontalStackLayout();
		FlexLayout val44 = new FlexLayout();
		Grid val45 = new Grid();
		ModeStatisticationView modeStatisticationView;
		NameScope val46 = (NameScope)(((object)NameScope.GetNameScope((BindableObject)(object)(modeStatisticationView = this))) ?? ((object)new NameScope()));
		NameScope.SetNameScope((BindableObject)(object)modeStatisticationView, (INameScope)(object)val46);
		((INameScope)val46).RegisterName("me", (object)modeStatisticationView);
		if (((Element)modeStatisticationView).StyleId == null)
		{
			((Element)modeStatisticationView).StyleId = "me";
		}
		((Element)val45).transientNamescope = (INameScope)(object)val46;
		((Element)val25).transientNamescope = (INameScope)(object)val46;
		((Element)val).transientNamescope = (INameScope)(object)val46;
		((Element)val24).transientNamescope = (INameScope)(object)val46;
		((Element)val12).transientNamescope = (INameScope)(object)val46;
		((Element)val2).transientNamescope = (INameScope)(object)val46;
		((Element)val11).transientNamescope = (INameScope)(object)val46;
		NameScope val47 = new NameScope();
		NameScope val48 = val47;
		((INameScope)val47).RegisterName("CommonStates", (object)val9);
		((INameScope)val48).RegisterName("Normal", (object)val6);
		((INameScope)val48).RegisterName("IsChecked", (object)val8);
		((Element)val23).transientNamescope = (INameScope)(object)val46;
		((Element)val13).transientNamescope = (INameScope)(object)val46;
		((Element)val22).transientNamescope = (INameScope)(object)val46;
		NameScope val49 = new NameScope();
		NameScope val50 = val49;
		((INameScope)val49).RegisterName("CommonStates", (object)val20);
		((INameScope)val50).RegisterName("Normal", (object)val17);
		((INameScope)val50).RegisterName("IsChecked", (object)val19);
		((Element)val27).transientNamescope = (INameScope)(object)val46;
		((Element)val44).transientNamescope = (INameScope)(object)val46;
		((Element)val36).transientNamescope = (INameScope)(object)val46;
		((Element)val30).transientNamescope = (INameScope)(object)val46;
		((Element)val35).transientNamescope = (INameScope)(object)val46;
		((Element)val43).transientNamescope = (INameScope)(object)val46;
		((Element)val39).transientNamescope = (INameScope)(object)val46;
		((Element)val42).transientNamescope = (INameScope)(object)val46;
		me = (ContentView)(object)modeStatisticationView;
		((BindableObject)val45).SetValue(Grid.RowDefinitionsProperty, (object)new RowDefinitionCollection(new RowDefinition[3]
		{
			new RowDefinition(new GridLength(20.0)),
			new RowDefinition(GridLength.Star),
			new RowDefinition(GridLength.Auto)
		}));
		((BindableObject)val45).SetValue(View.MarginProperty, (object)new Thickness(10.0, 4.0, 10.0, 4.0));
		((BindableObject)val25).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
		((BindableObject)val25).SetValue(FlexLayout.JustifyContentProperty, (object)(FlexJustify)5);
		((BindableObject)val).SetValue(Label.TextProperty, (object)"统计数据:");
		((BindableObject)val).SetValue(Label.FontSizeProperty, (object)12.0);
		((BindableObject)val).SetValue(Label.FontAttributesProperty, (object)(FontAttributes)1);
		((BindableObject)val).SetValue(Label.TextColorProperty, (object)Color.FromArgb("#1F2A36"));
		((BindableObject)val).SetValue(Label.VerticalTextAlignmentProperty, (object)(TextAlignment)1);
		((Layout)val25).Children.Add((IView)(object)val);
		((BindableObject)val12).SetValue(StackBase.SpacingProperty, (object)0.0);
		((BindableObject)val12).SetValue(View.MarginProperty, (object)new Thickness(0.0, 0.0, 5.0, 0.0));
		((BindableObject)val2).SetValue(Label.TextProperty, (object)"括号过滤");
		((BindableObject)val2).SetValue(Label.FontSizeProperty, (object)10.0);
		((BindableObject)val2).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.End);
		((BindableObject)val2).SetValue(Label.HorizontalTextAlignmentProperty, (object)(TextAlignment)2);
		((BindableObject)val2).SetValue(Label.VerticalTextAlignmentProperty, (object)(TextAlignment)1);
		((BindableObject)val2).SetValue(Label.TextColorProperty, (object)Color.FromArgb("#1F2A36"));
		((BindableObject)val2).SetValue(View.MarginProperty, (object)new Thickness(0.0, 0.0, 4.0, 0.0));
		((Layout)val12).Children.Add((IView)(object)val2);
		val3.Name = "me";
		XamlServiceProvider val51 = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 7];
		array[0] = val4;
		array[1] = val11;
		array[2] = val12;
		array[3] = val24;
		array[4] = val25;
		array[5] = val45;
		array[6] = modeStatisticationView;
		SimpleValueTargetProvider val52 = new SimpleValueTargetProvider(array, (object)typeof(BindingExtension).GetRuntimeProperty("Source"), (INameScope[])(object)new NameScope[8] { val46, val46, val46, val46, val46, val46, val46, val46 }, (object)modeStatisticationView);
		object obj = (object)val52;
		val51.Add(typeFromHandle, (object)val52);
		val51.Add(typeof(IReferenceProvider), obj);
		val51.Add(typeof(IRootObjectProvider), obj);
		object source = ((IMarkupExtension)val3).ProvideValue((IServiceProvider)val51);
		val4.Source = source;
		val4.Path = "IsFilterParenthesesContent";
		XamlServiceProvider val53 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val54 = new XmlNamespaceResolver();
		val54.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val54.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val54.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
		val54.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val54.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
		val54.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
		val53.Add(typeFromHandle2, (object)new XamlTypeResolver((IXmlNamespaceResolver)val54, typeof(ModeStatisticationView).Assembly));
		BindingBase val55 = ((IMarkupExtension<BindingBase>)(object)val4).ProvideValue((IServiceProvider)val53);
		((BindableObject)val11).SetBinding(CheckBox.IsCheckedProperty, val55);
		((BindableObject)val11).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.Start);
		val9.Name = "CommonStates";
		val6.Name = "Normal";
		val5.Property = CheckBox.ColorProperty;
		val5.Value = "White";
		val5.Value = Colors.White;
		val6.Setters.Add(val5);
		val9.States.Add(val6);
		val8.Name = "IsChecked";
		val7.Property = CheckBox.ColorProperty;
		val7.Value = "Green";
		val7.Value = Colors.Green;
		val8.Setters.Add(val7);
		val9.States.Add(val8);
		val10.Add(val9);
		((BindableObject)val11).SetValue(VisualStateManager.VisualStateGroupsProperty, (object)val10);
		((Layout)val12).Children.Add((IView)(object)val11);
		((Layout)val24).Children.Add((IView)(object)val12);
		((BindableObject)val23).SetValue(StackBase.SpacingProperty, (object)2.0);
		((BindableObject)val23).SetValue(View.MarginProperty, (object)new Thickness(0.0, 0.0, 5.0, 0.0));
		((BindableObject)val13).SetValue(Label.TextProperty, (object)"次数去重");
		((BindableObject)val13).SetValue(Label.FontSizeProperty, (object)10.0);
		((BindableObject)val13).SetValue(Label.HorizontalTextAlignmentProperty, (object)(TextAlignment)2);
		((BindableObject)val13).SetValue(Label.VerticalTextAlignmentProperty, (object)(TextAlignment)1);
		((BindableObject)val13).SetValue(Label.TextColorProperty, (object)Color.FromArgb("#1F2A36"));
		((Layout)val23).Children.Add((IView)(object)val13);
		val14.Name = "me";
		XamlServiceProvider val56 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 7];
		array2[0] = val15;
		array2[1] = val22;
		array2[2] = val23;
		array2[3] = val24;
		array2[4] = val25;
		array2[5] = val45;
		array2[6] = modeStatisticationView;
		SimpleValueTargetProvider val57 = new SimpleValueTargetProvider(array2, (object)typeof(BindingExtension).GetRuntimeProperty("Source"), (INameScope[])(object)new NameScope[8] { val46, val46, val46, val46, val46, val46, val46, val46 }, (object)modeStatisticationView);
		object obj2 = (object)val57;
		val56.Add(typeFromHandle3, (object)val57);
		val56.Add(typeof(IReferenceProvider), obj2);
		val56.Add(typeof(IRootObjectProvider), obj2);
		object source2 = ((IMarkupExtension)val14).ProvideValue((IServiceProvider)val56);
		val15.Source = source2;
		val15.Path = "IsFullNumedReduction";
		XamlServiceProvider val58 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val59 = new XmlNamespaceResolver();
		val59.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val59.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val59.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
		val59.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val59.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
		val59.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
		val58.Add(typeFromHandle4, (object)new XamlTypeResolver((IXmlNamespaceResolver)val59, typeof(ModeStatisticationView).Assembly));
		BindingBase val60 = ((IMarkupExtension<BindingBase>)(object)val15).ProvideValue((IServiceProvider)val58);
		((BindableObject)val22).SetBinding(CheckBox.IsCheckedProperty, val60);
		((BindableObject)val22).SetValue(ToolTipProperties.TextProperty, (object)"根据最小次数>0进行次数去重");
		val20.Name = "CommonStates";
		val17.Name = "Normal";
		val16.Property = CheckBox.ColorProperty;
		val16.Value = "White";
		val16.Value = Color.FromArgb("#5A6675");
		val17.Setters.Add(val16);
		val20.States.Add(val17);
		val19.Name = "IsChecked";
		val18.Property = CheckBox.ColorProperty;
		val18.Value = "Green";
		val18.Value = Color.FromArgb("#2F6BFF");
		val19.Setters.Add(val18);
		val20.States.Add(val19);
		val21.Add(val20);
		((BindableObject)val22).SetValue(VisualStateManager.VisualStateGroupsProperty, (object)val21);
		((Layout)val23).Children.Add((IView)(object)val22);
		((Layout)val24).Children.Add((IView)(object)val23);
		((Layout)val25).Children.Add((IView)(object)val24);
		((Layout)val45).Children.Add((IView)(object)val25);
		((BindableObject)val27).SetValue(Grid.RowProperty, (object)1);
		((BindableObject)val27).SetValue(VisualElement.BackgroundProperty, (object)new SolidColorBrush(Colors.White));
		((BindableObject)val27).SetValue(Editor.TextColorProperty, (object)Color.FromArgb("#1F2A36"));
		((BindableObject)val27).SetValue(Editor.PlaceholderColorProperty, (object)Color.FromArgb("#8A97A5"));
		((BindableObject)val27).SetValue(Editor.FontSizeProperty, (object)14.0);
		val26.Source = instance;
		val26.Path = "InputData";
		XamlServiceProvider val61 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val62 = new XmlNamespaceResolver();
		val62.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val62.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val62.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
		val62.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val62.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
		val62.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
		val61.Add(typeFromHandle5, (object)new XamlTypeResolver((IXmlNamespaceResolver)val62, typeof(ModeStatisticationView).Assembly));
		BindingBase val63 = ((IMarkupExtension<BindingBase>)(object)val26).ProvideValue((IServiceProvider)val61);
		((BindableObject)val27).SetBinding(Editor.TextProperty, val63);
		((BindableObject)val27).SetValue(View.MarginProperty, (object)new Thickness(0.0, 5.0, 0.0, 0.0));
		((BindableObject)val27).SetValue(Editor.PlaceholderProperty, (object)"输入号码或属性：如 01 02 单数 双数（用空格/逗号分隔），也可点下方属性快速添加");
		((Layout)val45).Children.Add((IView)(object)val27);
		((BindableObject)val44).SetValue(Grid.RowProperty, (object)2);
		((BindableObject)val44).SetValue(FlexLayout.WrapProperty, (object)(FlexWrap)1);
		((BindableObject)val44).SetValue(View.MarginProperty, (object)new Thickness(0.0, 5.0, 0.0, 0.0));
		((BindableObject)val44).SetValue(FlexLayout.JustifyContentProperty, (object)(FlexJustify)5);
		((BindableObject)val30).SetValue(SfButton.BackgroundProperty, (object)new SolidColorBrush(Color.FromArgb("#2F6BFF")));
		((BindableObject)val30).SetValue(VisualElement.WidthRequestProperty, (object)80.0);
		((BindableObject)val30).SetValue(ButtonBase.FontSizeProperty, (object)12.0);
		((BindableObject)val30).SetValue(VisualElement.HeightRequestProperty, (object)25.0);
		((BindableObject)val30).SetValue(SfButton.TextColorProperty, (object)Colors.White);
		((BindableObject)val30).SetValue(SfButton.CornerRadiusProperty, (object)new CornerRadius(8.0));
		((BindableObject)val30).SetValue(ButtonBase.FontAttributesProperty, (object)(FontAttributes)1);
		((BindableObject)val30).SetValue(ButtonBase.TextProperty, (object)"一键杀/出");
		val28.Name = "me";
		XamlServiceProvider val64 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 6];
		array3[0] = val29;
		array3[1] = val30;
		array3[2] = val36;
		array3[3] = val44;
		array3[4] = val45;
		array3[5] = modeStatisticationView;
		SimpleValueTargetProvider val65 = new SimpleValueTargetProvider(array3, (object)typeof(BindingExtension).GetRuntimeProperty("Source"), (INameScope[])(object)new NameScope[7] { val46, val46, val46, val46, val46, val46, val46 }, (object)modeStatisticationView);
		object obj3 = (object)val65;
		val64.Add(typeFromHandle6, (object)val65);
		val64.Add(typeof(IReferenceProvider), obj3);
		val64.Add(typeof(IRootObjectProvider), obj3);
		object source3 = ((IMarkupExtension)val28).ProvideValue((IServiceProvider)val64);
		val29.Source = source3;
		val29.Path = "OneClickKillOrOutCodeCommand";
		XamlServiceProvider val66 = new XamlServiceProvider();
		Type? typeFromHandle7 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val67 = new XmlNamespaceResolver();
		val67.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val67.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val67.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
		val67.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val67.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
		val67.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
		val66.Add(typeFromHandle7, (object)new XamlTypeResolver((IXmlNamespaceResolver)val67, typeof(ModeStatisticationView).Assembly));
		BindingBase val68 = ((IMarkupExtension<BindingBase>)(object)val29).ProvideValue((IServiceProvider)val66);
		((BindableObject)val30).SetBinding(ButtonBase.CommandProperty, val68);
		((VisualElement)val30).IsVisible = false;   // 只保留统计器模式：隐藏「一键杀/出」
		((BindableObject)val35).SetValue(SfButton.BackgroundProperty, (object)new SolidColorBrush(Color.FromArgb("#34C759")));
		((BindableObject)val35).SetValue(VisualElement.WidthRequestProperty, (object)80.0);
		((BindableObject)val35).SetValue(ButtonBase.FontSizeProperty, (object)12.0);
		((BindableObject)val35).SetValue(VisualElement.HeightRequestProperty, (object)25.0);
		((BindableObject)val35).SetValue(SfButton.TextColorProperty, (object)Colors.White);
		((BindableObject)val35).SetValue(SfButton.CornerRadiusProperty, (object)new CornerRadius(8.0));
		((BindableObject)val35).SetValue(ButtonBase.FontAttributesProperty, (object)(FontAttributes)1);
		val31.Name = "me";
		XamlServiceProvider val69 = new XamlServiceProvider();
		Type? typeFromHandle8 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 6];
		array4[0] = val32;
		array4[1] = val35;
		array4[2] = val36;
		array4[3] = val44;
		array4[4] = val45;
		array4[5] = modeStatisticationView;
		SimpleValueTargetProvider val70 = new SimpleValueTargetProvider(array4, (object)typeof(BindingExtension).GetRuntimeProperty("Source"), (INameScope[])(object)new NameScope[7] { val46, val46, val46, val46, val46, val46, val46 }, (object)modeStatisticationView);
		object obj4 = (object)val70;
		val69.Add(typeFromHandle8, (object)val70);
		val69.Add(typeof(IReferenceProvider), obj4);
		val69.Add(typeof(IRootObjectProvider), obj4);
		object source4 = ((IMarkupExtension)val31).ProvideValue((IServiceProvider)val69);
		val32.Source = source4;
		val32.Path = "ShowBtnNumsLabel";
		XamlServiceProvider val71 = new XamlServiceProvider();
		Type? typeFromHandle9 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val72 = new XmlNamespaceResolver();
		val72.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val72.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val72.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
		val72.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val72.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
		val72.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
		val71.Add(typeFromHandle9, (object)new XamlTypeResolver((IXmlNamespaceResolver)val72, typeof(ModeStatisticationView).Assembly));
		BindingBase val73 = ((IMarkupExtension<BindingBase>)(object)val32).ProvideValue((IServiceProvider)val71);
		((BindableObject)val35).SetBinding(ButtonBase.TextProperty, val73);
		val33.Name = "me";
		XamlServiceProvider val74 = new XamlServiceProvider();
		Type? typeFromHandle10 = typeof(IProvideValueTarget);
		object[] array5 = new object[0 + 6];
		array5[0] = val34;
		array5[1] = val35;
		array5[2] = val36;
		array5[3] = val44;
		array5[4] = val45;
		array5[5] = modeStatisticationView;
		SimpleValueTargetProvider val75 = new SimpleValueTargetProvider(array5, (object)typeof(BindingExtension).GetRuntimeProperty("Source"), (INameScope[])(object)new NameScope[7] { val46, val46, val46, val46, val46, val46, val46 }, (object)modeStatisticationView);
		object obj5 = (object)val75;
		val74.Add(typeFromHandle10, (object)val75);
		val74.Add(typeof(IReferenceProvider), obj5);
		val74.Add(typeof(IRootObjectProvider), obj5);
		object source5 = ((IMarkupExtension)val33).ProvideValue((IServiceProvider)val74);
		val34.Source = source5;
		val34.Path = "ShowNumBtnsCommand";
		XamlServiceProvider val76 = new XamlServiceProvider();
		Type? typeFromHandle11 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val77 = new XmlNamespaceResolver();
		val77.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val77.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val77.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
		val77.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val77.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
		val77.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
		val76.Add(typeFromHandle11, (object)new XamlTypeResolver((IXmlNamespaceResolver)val77, typeof(ModeStatisticationView).Assembly));
		BindingBase val78 = ((IMarkupExtension<BindingBase>)(object)val34).ProvideValue((IServiceProvider)val76);
		((BindableObject)val35).SetBinding(ButtonBase.CommandProperty, val78);
		((Layout)val36).Children.Add((IView)(object)val35);
		((Layout)val44).Children.Add((IView)(object)val36);
		((BindableObject)val39).SetValue(SfButton.BackgroundProperty, (object)new SolidColorBrush(Color.FromArgb("#E53935")));
		((BindableObject)val39).SetValue(VisualElement.WidthRequestProperty, (object)60.0);
		((BindableObject)val39).SetValue(ButtonBase.FontSizeProperty, (object)12.0);
		((BindableObject)val39).SetValue(VisualElement.HeightRequestProperty, (object)25.0);
		((BindableObject)val39).SetValue(SfButton.TextColorProperty, (object)Colors.White);
		((BindableObject)val39).SetValue(SfButton.CornerRadiusProperty, (object)new CornerRadius(8.0));
		((BindableObject)val39).SetValue(ButtonBase.FontAttributesProperty, (object)(FontAttributes)1);
		((BindableObject)val39).SetValue(ButtonBase.TextProperty, (object)"清空");
		val37.Name = "me";
		XamlServiceProvider val79 = new XamlServiceProvider();
		Type? typeFromHandle12 = typeof(IProvideValueTarget);
		object[] array6 = new object[0 + 6];
		array6[0] = val38;
		array6[1] = val39;
		array6[2] = val43;
		array6[3] = val44;
		array6[4] = val45;
		array6[5] = modeStatisticationView;
		SimpleValueTargetProvider val80 = new SimpleValueTargetProvider(array6, (object)typeof(BindingExtension).GetRuntimeProperty("Source"), (INameScope[])(object)new NameScope[7] { val46, val46, val46, val46, val46, val46, val46 }, (object)modeStatisticationView);
		object obj6 = (object)val80;
		val79.Add(typeFromHandle12, (object)val80);
		val79.Add(typeof(IReferenceProvider), obj6);
		val79.Add(typeof(IRootObjectProvider), obj6);
		object source6 = ((IMarkupExtension)val37).ProvideValue((IServiceProvider)val79);
		val38.Source = source6;
		val38.Path = "ClearInpuDataCommand";
		XamlServiceProvider val81 = new XamlServiceProvider();
		Type? typeFromHandle13 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val82 = new XmlNamespaceResolver();
		val82.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val82.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val82.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
		val82.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val82.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
		val82.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
		val81.Add(typeFromHandle13, (object)new XamlTypeResolver((IXmlNamespaceResolver)val82, typeof(ModeStatisticationView).Assembly));
		BindingBase val83 = ((IMarkupExtension<BindingBase>)(object)val38).ProvideValue((IServiceProvider)val81);
		((BindableObject)val39).SetBinding(ButtonBase.CommandProperty, val83);
		((Layout)val43).Children.Add((IView)(object)val39);
		((BindableObject)val42).SetValue(SfButton.BackgroundProperty, (object)new SolidColorBrush(Color.FromArgb("#2F6BFF")));
		((BindableObject)val42).SetValue(VisualElement.WidthRequestProperty, (object)60.0);
		((BindableObject)val42).SetValue(ButtonBase.FontSizeProperty, (object)12.0);
		((BindableObject)val42).SetValue(VisualElement.HeightRequestProperty, (object)25.0);
		((BindableObject)val42).SetValue(SfButton.TextColorProperty, (object)Colors.White);
		((BindableObject)val42).SetValue(SfButton.CornerRadiusProperty, (object)new CornerRadius(8.0));
		((BindableObject)val42).SetValue(ButtonBase.FontAttributesProperty, (object)(FontAttributes)1);
		((BindableObject)val42).SetValue(ButtonBase.TextProperty, (object)"统计");
		val40.Name = "me";
		XamlServiceProvider val84 = new XamlServiceProvider();
		Type? typeFromHandle14 = typeof(IProvideValueTarget);
		object[] array7 = new object[0 + 6];
		array7[0] = val41;
		array7[1] = val42;
		array7[2] = val43;
		array7[3] = val44;
		array7[4] = val45;
		array7[5] = modeStatisticationView;
		SimpleValueTargetProvider val85 = new SimpleValueTargetProvider(array7, (object)typeof(BindingExtension).GetRuntimeProperty("Source"), (INameScope[])(object)new NameScope[7] { val46, val46, val46, val46, val46, val46, val46 }, (object)modeStatisticationView);
		object obj7 = (object)val85;
		val84.Add(typeFromHandle14, (object)val85);
		val84.Add(typeof(IReferenceProvider), obj7);
		val84.Add(typeof(IRootObjectProvider), obj7);
		object source7 = ((IMarkupExtension)val40).ProvideValue((IServiceProvider)val84);
		val41.Source = source7;
		val41.Path = "StatFromInputDataCommand";
		XamlServiceProvider val86 = new XamlServiceProvider();
		Type? typeFromHandle15 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val87 = new XmlNamespaceResolver();
		val87.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val87.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val87.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
		val87.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val87.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
		val87.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
		val86.Add(typeFromHandle15, (object)new XamlTypeResolver((IXmlNamespaceResolver)val87, typeof(ModeStatisticationView).Assembly));
		BindingBase val88 = ((IMarkupExtension<BindingBase>)(object)val41).ProvideValue((IServiceProvider)val86);
		((BindableObject)val42).SetBinding(ButtonBase.CommandProperty, val88);
		((Layout)val43).Children.Add((IView)(object)val42);
		((Layout)val44).Children.Add((IView)(object)val43);
		((Layout)val45).Children.Add((IView)(object)val44);
		((BindableObject)modeStatisticationView).SetValue(ContentView.ContentProperty, (object)val45);
	}
}
