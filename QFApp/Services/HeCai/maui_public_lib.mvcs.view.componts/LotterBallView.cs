using System;
using System.CodeDom.Compiler;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Xml;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;
using Microsoft.Maui.Graphics;
using QFApp.Services.HeCai.mvcs.model;

namespace QFApp.Services.HeCai.mvcs.view.componts;

[XamlFilePath("mvcs\\view\\componts\\LotterBallView.xaml")]
public class LotterBallView : ContentView
{
	public static readonly BindableProperty ShowBigOrSmallProperty = BindableProperty.Create("ShowBigOrSmall", typeof(bool), typeof(LotterBallView), (object)false, (BindingMode)1);

	public static readonly BindableProperty ShowSingleOrDoubleProperty = BindableProperty.Create("ShowSingleOrDouble", typeof(bool), typeof(LotterBallView), (object)false, (BindingMode)1);

	public static readonly BindableProperty ShowMergeBigOrSmallProperty = BindableProperty.Create("ShowMergeSingleOrDouble", typeof(bool), typeof(LotterBallView), (object)false, (BindingMode)1);

	public static readonly BindableProperty ShowMergeSingleOrDoubleProperty = BindableProperty.Create("ShowMergeSingleOrDouble", typeof(bool), typeof(LotterBallView), (object)false, (BindingMode)1);

	public static readonly BindableProperty ShowTailBigOrSmallProperty = BindableProperty.Create("ShowTailBigOrSmall", typeof(bool), typeof(LotterBallView), (object)false, (BindingMode)1);

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ContentView me;

	public bool ShowBigOrSmall
	{
		get
		{
			return (bool)GetValue(ShowBigOrSmallProperty);
		}
		set
		{
			SetValue(ShowBigOrSmallProperty, (object)value);
		}
	}

	public bool ShowSingleOrDouble
	{
		get
		{
			return (bool)GetValue(ShowSingleOrDoubleProperty);
		}
		set
		{
			SetValue(ShowSingleOrDoubleProperty, (object)value);
		}
	}

	public bool ShowMergeBigOrSmall
	{
		get
		{
			return (bool)GetValue(ShowMergeBigOrSmallProperty);
		}
		set
		{
			SetValue(ShowMergeBigOrSmallProperty, (object)value);
		}
	}

	public bool ShowMergeSingleOrDouble
	{
		get
		{
			return (bool)GetValue(ShowMergeSingleOrDoubleProperty);
		}
		set
		{
			SetValue(ShowMergeSingleOrDoubleProperty, (object)value);
		}
	}

	public bool ShowTailBigOrSmall
	{
		get
		{
			return (bool)GetValue(ShowTailBigOrSmallProperty);
		}
		set
		{
			SetValue(ShowTailBigOrSmallProperty, (object)value);
		}
	}

	public LotterBallView()
	{
		InitializeComponent();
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
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Expected Obj, but got Unknown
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
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Expected Obj, but got Unknown
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Expected Obj, but got Unknown
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Expected Obj, but got Unknown
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Expected Obj, but got Unknown
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Expected Obj, but got Unknown
		//IL_0262: Expected Obj, but got Unknown
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_032f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0334: Unknown result type (might be due to invalid IL or missing references)
		//IL_0337: Expected Obj, but got Unknown
		//IL_033c: Expected Obj, but got Unknown
		//IL_033c: Unknown result type (might be due to invalid IL or missing references)
		//IL_034e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0360: Unknown result type (might be due to invalid IL or missing references)
		//IL_036f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0379: Expected Obj, but got Unknown
		//IL_0374: Unknown result type (might be due to invalid IL or missing references)
		//IL_037e: Expected Obj, but got Unknown
		//IL_0383: Expected Obj, but got Unknown
		//IL_03e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0492: Unknown result type (might be due to invalid IL or missing references)
		//IL_0497: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b3: Expected Obj, but got Unknown
		//IL_04b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cc: Expected Obj, but got Unknown
		//IL_04c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d1: Expected Obj, but got Unknown
		//IL_04d6: Expected Obj, but got Unknown
		//IL_0502: Unknown result type (might be due to invalid IL or missing references)
		//IL_0596: Unknown result type (might be due to invalid IL or missing references)
		//IL_0679: Unknown result type (might be due to invalid IL or missing references)
		//IL_067e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0690: Unknown result type (might be due to invalid IL or missing references)
		//IL_069a: Expected Obj, but got Unknown
		//IL_069a: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b3: Expected Obj, but got Unknown
		//IL_06ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b8: Expected Obj, but got Unknown
		//IL_06bd: Expected Obj, but got Unknown
		//IL_0700: Unknown result type (might be due to invalid IL or missing references)
		//IL_0716: Unknown result type (might be due to invalid IL or missing references)
		//IL_0748: Unknown result type (might be due to invalid IL or missing references)
		//IL_0765: Unknown result type (might be due to invalid IL or missing references)
		//IL_076a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0775: Unknown result type (might be due to invalid IL or missing references)
		//IL_077a: Unknown result type (might be due to invalid IL or missing references)
		//IL_078a: Unknown result type (might be due to invalid IL or missing references)
		//IL_079a: Unknown result type (might be due to invalid IL or missing references)
		//IL_07be: Expected Obj, but got Unknown
		//IL_07b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c3: Expected Obj, but got Unknown
		//IL_07c8: Expected Obj, but got Unknown
		//IL_07f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0851: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a5e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b12: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b17: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b73: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b78: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b7b: Expected Obj, but got Unknown
		//IL_0b80: Expected Obj, but got Unknown
		//IL_0b80: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b92: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ba9: Expected Obj, but got Unknown
		//IL_0bc2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bc7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bd2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bd7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bf7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c1b: Expected Obj, but got Unknown
		//IL_0c16: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c20: Expected Obj, but got Unknown
		//IL_0c25: Expected Obj, but got Unknown
		//IL_0c3c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cdc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d90: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d95: Unknown result type (might be due to invalid IL or missing references)
		//IL_0df1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0df6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0df9: Expected Obj, but got Unknown
		//IL_0dfe: Expected Obj, but got Unknown
		//IL_0dfe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e10: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e27: Expected Obj, but got Unknown
		//IL_0e40: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e45: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e50: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e55: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e65: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e75: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e99: Expected Obj, but got Unknown
		//IL_0e94: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e9e: Expected Obj, but got Unknown
		//IL_0ea3: Expected Obj, but got Unknown
		//IL_0eba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f5a: Unknown result type (might be due to invalid IL or missing references)
		//IL_100e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1013: Unknown result type (might be due to invalid IL or missing references)
		//IL_106f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1074: Unknown result type (might be due to invalid IL or missing references)
		//IL_1077: Expected Obj, but got Unknown
		//IL_107c: Expected Obj, but got Unknown
		//IL_107c: Unknown result type (might be due to invalid IL or missing references)
		//IL_108e: Unknown result type (might be due to invalid IL or missing references)
		//IL_10a5: Expected Obj, but got Unknown
		//IL_10be: Unknown result type (might be due to invalid IL or missing references)
		//IL_10c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_10ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_10d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_10e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_10f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_1117: Expected Obj, but got Unknown
		//IL_1112: Unknown result type (might be due to invalid IL or missing references)
		//IL_111c: Expected Obj, but got Unknown
		//IL_1121: Expected Obj, but got Unknown
		//IL_1138: Unknown result type (might be due to invalid IL or missing references)
		//IL_11d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_128c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1291: Unknown result type (might be due to invalid IL or missing references)
		//IL_12ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_12f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_12f5: Expected Obj, but got Unknown
		//IL_12fa: Expected Obj, but got Unknown
		//IL_12fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_130c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1323: Expected Obj, but got Unknown
		//IL_133c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1341: Unknown result type (might be due to invalid IL or missing references)
		//IL_134c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1351: Unknown result type (might be due to invalid IL or missing references)
		//IL_1361: Unknown result type (might be due to invalid IL or missing references)
		//IL_1371: Unknown result type (might be due to invalid IL or missing references)
		//IL_1395: Expected Obj, but got Unknown
		//IL_1390: Unknown result type (might be due to invalid IL or missing references)
		//IL_139a: Expected Obj, but got Unknown
		//IL_139f: Expected Obj, but got Unknown
		//IL_13b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1456: Unknown result type (might be due to invalid IL or missing references)
		//IL_150a: Unknown result type (might be due to invalid IL or missing references)
		//IL_150f: Unknown result type (might be due to invalid IL or missing references)
		//IL_156b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1570: Unknown result type (might be due to invalid IL or missing references)
		//IL_1573: Expected Obj, but got Unknown
		//IL_1578: Expected Obj, but got Unknown
		//IL_1578: Unknown result type (might be due to invalid IL or missing references)
		//IL_158a: Unknown result type (might be due to invalid IL or missing references)
		//IL_15a1: Expected Obj, but got Unknown
		//IL_15ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_15bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_15ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_15cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_15df: Unknown result type (might be due to invalid IL or missing references)
		//IL_15ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_1613: Expected Obj, but got Unknown
		//IL_160e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1618: Expected Obj, but got Unknown
		//IL_161d: Expected Obj, but got Unknown
		//IL_1634: Unknown result type (might be due to invalid IL or missing references)
		OnIdiomExtension val = new OnIdiomExtension();
		Ellipse val2 = new Ellipse();
		StaticResourceExtension val3 = new StaticResourceExtension();
		BindingExtension val4 = new BindingExtension();
		OnIdiomExtension val5 = new OnIdiomExtension();
		Image val6 = new Image();
		BindingExtension val7 = new BindingExtension();
		OnIdiomExtension val8 = new OnIdiomExtension();
		Label val9 = new Label();
		Grid val10 = new Grid();
		BindingExtension val11 = new BindingExtension();
		Label val12 = new Label();
		Label val13 = new Label();
		BindingExtension val14 = new BindingExtension();
		Label val15 = new Label();
		HorizontalStackLayout val16 = new HorizontalStackLayout();
		BindingExtension val17 = new BindingExtension();
		ReferenceExtension val18 = new ReferenceExtension();
		BindingExtension val19 = new BindingExtension();
		Label val20 = new Label();
		BindingExtension val21 = new BindingExtension();
		ReferenceExtension val22 = new ReferenceExtension();
		BindingExtension val23 = new BindingExtension();
		Label val24 = new Label();
		BindingExtension val25 = new BindingExtension();
		ReferenceExtension val26 = new ReferenceExtension();
		BindingExtension val27 = new BindingExtension();
		Label val28 = new Label();
		BindingExtension val29 = new BindingExtension();
		ReferenceExtension val30 = new ReferenceExtension();
		BindingExtension val31 = new BindingExtension();
		Label val32 = new Label();
		BindingExtension val33 = new BindingExtension();
		ReferenceExtension val34 = new ReferenceExtension();
		BindingExtension val35 = new BindingExtension();
		Label val36 = new Label();
		VerticalStackLayout val37 = new VerticalStackLayout();
		LotterBallView lotterBallView;
		NameScope val38 = (NameScope)(((object)NameScope.GetNameScope((BindableObject)(object)(lotterBallView = this))) ?? ((object)new NameScope()));
		NameScope.SetNameScope((BindableObject)(object)lotterBallView, (INameScope)(object)val38);
		((INameScope)val38).RegisterName("me", (object)lotterBallView);
		if (((Element)lotterBallView).StyleId == null)
		{
			((Element)lotterBallView).StyleId = "me";
		}
		((Element)val37).transientNamescope = (INameScope)(object)val38;
		((Element)val10).transientNamescope = (INameScope)(object)val38;
		((Element)val2).transientNamescope = (INameScope)(object)val38;
		((Element)val6).transientNamescope = (INameScope)(object)val38;
		((Element)val9).transientNamescope = (INameScope)(object)val38;
		((Element)val16).transientNamescope = (INameScope)(object)val38;
		((Element)val12).transientNamescope = (INameScope)(object)val38;
		((Element)val13).transientNamescope = (INameScope)(object)val38;
		((Element)val15).transientNamescope = (INameScope)(object)val38;
		((Element)val20).transientNamescope = (INameScope)(object)val38;
		((Element)val24).transientNamescope = (INameScope)(object)val38;
		((Element)val28).transientNamescope = (INameScope)(object)val38;
		((Element)val32).transientNamescope = (INameScope)(object)val38;
		((Element)val36).transientNamescope = (INameScope)(object)val38;
		me = (ContentView)(object)lotterBallView;
		((BindableObject)val2).SetValue(Shape.FillProperty, (object)new SolidColorBrush(new Color(223f / 255f, 223f / 255f, 223f / 255f, 1f)));
		((BindableObject)val2).SetValue(Shape.StrokeThicknessProperty, (object)0.0);
		val.Default = "4";
		val.Phone = "1";
		XamlServiceProvider val39 = new XamlServiceProvider();
		val39.Add(typeof(IProvideValueTarget), (object)new ValueTargetProvider((object)val2, (object)View.MarginProperty));
		val39.Add(typeof(IXmlLineInfoProvider), (object)new XmlLineInfoProvider((IXmlLineInfo)new XmlLineInfo(10, 57)));
		object obj = ((IMarkupExtension)val).ProvideValue((IServiceProvider)val39);
		((BindableObject)val2).SetValue(View.MarginProperty, (obj == null || !typeof(BindingBase).IsAssignableFrom(obj.GetType())) ? ((object)(Thickness)obj) : obj);
		((Layout)val10).Children.Add((IView)(object)val2);
		val3.Key = "MyRgbToBallSkinConverter";
		StaticResourceExtension val40 = new StaticResourceExtension
		{
			Key = "MyRgbToBallSkinConverter"
		};
		XamlServiceProvider val41 = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 5];
		array[0] = val4;
		array[1] = val6;
		array[2] = val10;
		array[3] = val37;
		array[4] = lotterBallView;
		SimpleValueTargetProvider val42 = new SimpleValueTargetProvider(array, (object)typeof(BindingExtension).GetRuntimeProperty("Converter"), (INameScope[])(object)new NameScope[6] { val38, val38, val38, val38, val38, val38 }, (object)lotterBallView);
		object obj2 = (object)val42;
		val41.Add(typeFromHandle, (object)val42);
		val41.Add(typeof(IReferenceProvider), obj2);
		val41.Add(typeof(IRootObjectProvider), obj2);
		val41.Add(typeof(IXmlLineInfoProvider), (object)new XmlLineInfoProvider((IXmlLineInfo)new XmlLineInfo(11, 20)));
		object converter = val40.ProvideValue((IServiceProvider)val41);
		val4.Converter = (IValueConverter)converter;
		val4.Path = "Rgb";
		val4.TypedBinding = (TypedBindingBase)(object)new TypedBinding<I_Ball, CategoryEnum>((Func<I_Ball, (CategoryEnum, bool)>)((I_Ball P_0) => (P_0 != null) ? (P_0.Rgb, true) : default((CategoryEnum, bool))), (Action<I_Ball, CategoryEnum>)((I_Ball P_0, CategoryEnum P_1) =>
		{
			if (P_0 != null)
			{
				P_0.Rgb = P_1;
			}
		}), new Tuple<Func<I_Ball, object>, string>[1]
		{
			new Tuple<Func<I_Ball, object>, string>((I_Ball P_0) => P_0, "Rgb")
		});
		((BindingBase)val4.TypedBinding).Mode = val4.Mode;
		val4.TypedBinding.Converter = val4.Converter;
		val4.TypedBinding.ConverterParameter = val4.ConverterParameter;
		((BindingBase)val4.TypedBinding).StringFormat = val4.StringFormat;
		val4.TypedBinding.Source = val4.Source;
		val4.TypedBinding.UpdateSourceEventName = val4.UpdateSourceEventName;
		((BindingBase)val4.TypedBinding).FallbackValue = val4.FallbackValue;
		((BindingBase)val4.TypedBinding).TargetNullValue = val4.TargetNullValue;
		BindingBase typedBinding = (BindingBase)(object)val4.TypedBinding;
		((BindableObject)val6).SetBinding(Image.SourceProperty, typedBinding);
		val5.Default = "5";
		val5.Phone = "2";
		XamlServiceProvider val43 = new XamlServiceProvider();
		val43.Add(typeof(IProvideValueTarget), (object)new ValueTargetProvider((object)val6, (object)View.MarginProperty));
		val43.Add(typeof(IXmlLineInfoProvider), (object)new XmlLineInfoProvider((IXmlLineInfo)new XmlLineInfo(11, 98)));
		object obj3 = ((IMarkupExtension)val5).ProvideValue((IServiceProvider)val43);
		((BindableObject)val6).SetValue(View.MarginProperty, (obj3 == null || !typeof(BindingBase).IsAssignableFrom(obj3.GetType())) ? ((object)(Thickness)obj3) : obj3);
		((BindableObject)val6).SetValue(Image.AspectProperty, (object)(Aspect)0);
		((Layout)val10).Children.Add((IView)(object)val6);
		val7.StringFormat = "{0:D2}";
		val7.Path = "Num";
		val7.TypedBinding = (TypedBindingBase)(object)new TypedBinding<I_Ball, uint>((Func<I_Ball, (uint, bool)>)((I_Ball P_0) => (P_0 != null) ? (P_0.Num, true) : default((uint, bool))), (Action<I_Ball, uint>)((I_Ball P_0, uint P_1) =>
		{
			if (P_0 != null)
			{
				P_0.Num = P_1;
			}
		}), new Tuple<Func<I_Ball, object>, string>[1]
		{
			new Tuple<Func<I_Ball, object>, string>((I_Ball P_0) => P_0, "Num")
		});
		((BindingBase)val7.TypedBinding).Mode = val7.Mode;
		val7.TypedBinding.Converter = val7.Converter;
		val7.TypedBinding.ConverterParameter = val7.ConverterParameter;
		((BindingBase)val7.TypedBinding).StringFormat = val7.StringFormat;
		val7.TypedBinding.Source = val7.Source;
		val7.TypedBinding.UpdateSourceEventName = val7.UpdateSourceEventName;
		((BindingBase)val7.TypedBinding).FallbackValue = val7.FallbackValue;
		((BindingBase)val7.TypedBinding).TargetNullValue = val7.TargetNullValue;
		BindingBase typedBinding2 = (BindingBase)(object)val7.TypedBinding;
		((BindableObject)val9).SetBinding(Label.TextProperty, typedBinding2);
		((BindableObject)val9).SetValue(Label.FontAttributesProperty, (object)(FontAttributes)1);
		((BindableObject)val9).SetValue(Label.TextColorProperty, (object)Colors.Black);
		val8.Phone = "14";
		val8.Default = "14";
		XamlServiceProvider val44 = new XamlServiceProvider();
		val44.Add(typeof(IProvideValueTarget), (object)new ValueTargetProvider((object)val9, (object)Label.FontSizeProperty));
		val44.Add(typeof(IXmlLineInfoProvider), (object)new XmlLineInfoProvider((IXmlLineInfo)new XmlLineInfo(19, 105)));
		object obj4 = ((IMarkupExtension)val8).ProvideValue((IServiceProvider)val44);
		((BindableObject)val9).SetValue(Label.FontSizeProperty, (obj4 == null || !typeof(BindingBase).IsAssignableFrom(obj4.GetType())) ? ((object)(double)obj4) : obj4);
		((BindableObject)val9).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.Center);
		((BindableObject)val9).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
		((Layout)val10).Children.Add((IView)(object)val9);
		((Layout)val37).Children.Add((IView)(object)val10);
		((BindableObject)val16).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.Center);
		val11.Path = "Zodiac";
		XamlServiceProvider val45 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val46 = new XmlNamespaceResolver();
		val46.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val46.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val46.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model");
		val45.Add(typeFromHandle2, (object)new XamlTypeResolver((IXmlNamespaceResolver)val46, typeof(LotterBallView).Assembly));
		BindingBase val47 = ((IMarkupExtension<BindingBase>)(object)val11).ProvideValue((IServiceProvider)val45);
		((BindableObject)val12).SetBinding(Label.TextProperty, val47);
		((BindableObject)val12).SetValue(Label.FontAttributesProperty, (object)(FontAttributes)1);
		((BindableObject)val12).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.End);
		((BindableObject)val12).SetValue(Label.FontSizeProperty, (object)12.0);
		((BindableObject)val12).SetValue(Label.TextColorProperty, (object)Colors.Black);
		((Layout)val16).Children.Add((IView)(object)val12);
		((BindableObject)val13).SetValue(Label.TextProperty, (object)"/");
		((BindableObject)val13).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.Center);
		((BindableObject)val13).SetValue(Label.FontSizeProperty, (object)12.0);
		((BindableObject)val13).SetValue(Label.TextColorProperty, (object)Colors.Black);
		((Layout)val16).Children.Add((IView)(object)val13);
		val14.Path = "FiveElement";
		val14.TypedBinding = (TypedBindingBase)(object)new TypedBinding<I_Ball, CategoryEnum>((Func<I_Ball, (CategoryEnum, bool)>)((I_Ball P_0) => (P_0 != null) ? (P_0.FiveElement, true) : default((CategoryEnum, bool))), (Action<I_Ball, CategoryEnum>)((I_Ball P_0, CategoryEnum P_1) =>
		{
			if (P_0 != null)
			{
				P_0.FiveElement = P_1;
			}
		}), new Tuple<Func<I_Ball, object>, string>[1]
		{
			new Tuple<Func<I_Ball, object>, string>((I_Ball P_0) => P_0, "FiveElement")
		});
		((BindingBase)val14.TypedBinding).Mode = val14.Mode;
		val14.TypedBinding.Converter = val14.Converter;
		val14.TypedBinding.ConverterParameter = val14.ConverterParameter;
		((BindingBase)val14.TypedBinding).StringFormat = val14.StringFormat;
		val14.TypedBinding.Source = val14.Source;
		val14.TypedBinding.UpdateSourceEventName = val14.UpdateSourceEventName;
		((BindingBase)val14.TypedBinding).FallbackValue = val14.FallbackValue;
		((BindingBase)val14.TypedBinding).TargetNullValue = val14.TargetNullValue;
		BindingBase typedBinding3 = (BindingBase)(object)val14.TypedBinding;
		((BindableObject)val15).SetBinding(Label.TextProperty, typedBinding3);
		((BindableObject)val15).SetValue(Label.FontAttributesProperty, (object)(FontAttributes)1);
		((BindableObject)val15).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.Start);
		((BindableObject)val15).SetValue(Label.FontSizeProperty, (object)12.0);
		((BindableObject)val15).SetValue(Label.TextColorProperty, (object)Colors.Black);
		((Layout)val16).Children.Add((IView)(object)val15);
		((Layout)val37).Children.Add((IView)(object)val16);
		val17.Path = "BigOrSamll";
		val17.TypedBinding = (TypedBindingBase)(object)new TypedBinding<I_Ball, CategoryEnum>((Func<I_Ball, (CategoryEnum, bool)>)((I_Ball P_0) => (P_0 != null) ? (P_0.BigOrSamll, true) : default((CategoryEnum, bool))), (Action<I_Ball, CategoryEnum>)((I_Ball P_0, CategoryEnum P_1) =>
		{
			if (P_0 != null)
			{
				P_0.BigOrSamll = P_1;
			}
		}), new Tuple<Func<I_Ball, object>, string>[1]
		{
			new Tuple<Func<I_Ball, object>, string>((I_Ball P_0) => P_0, "BigOrSamll")
		});
		((BindingBase)val17.TypedBinding).Mode = val17.Mode;
		val17.TypedBinding.Converter = val17.Converter;
		val17.TypedBinding.ConverterParameter = val17.ConverterParameter;
		((BindingBase)val17.TypedBinding).StringFormat = val17.StringFormat;
		val17.TypedBinding.Source = val17.Source;
		val17.TypedBinding.UpdateSourceEventName = val17.UpdateSourceEventName;
		((BindingBase)val17.TypedBinding).FallbackValue = val17.FallbackValue;
		((BindingBase)val17.TypedBinding).TargetNullValue = val17.TargetNullValue;
		BindingBase typedBinding4 = (BindingBase)(object)val17.TypedBinding;
		((BindableObject)val20).SetBinding(Label.TextProperty, typedBinding4);
		val18.Name = "me";
		XamlServiceProvider val48 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 4];
		array2[0] = val19;
		array2[1] = val20;
		array2[2] = val37;
		array2[3] = lotterBallView;
		SimpleValueTargetProvider val49 = new SimpleValueTargetProvider(array2, (object)typeof(BindingExtension).GetRuntimeProperty("Source"), (INameScope[])(object)new NameScope[5] { val38, val38, val38, val38, val38 }, (object)lotterBallView);
		object obj5 = (object)val49;
		val48.Add(typeFromHandle3, (object)val49);
		val48.Add(typeof(IReferenceProvider), obj5);
		val48.Add(typeof(IRootObjectProvider), obj5);
		object source = ((IMarkupExtension)val18).ProvideValue((IServiceProvider)val48);
		val19.Source = source;
		val19.Path = "ShowBigOrSmall";
		XamlServiceProvider val50 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val51 = new XmlNamespaceResolver();
		val51.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val51.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val51.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model");
		val50.Add(typeFromHandle4, (object)new XamlTypeResolver((IXmlNamespaceResolver)val51, typeof(LotterBallView).Assembly));
		BindingBase val52 = ((IMarkupExtension<BindingBase>)(object)val19).ProvideValue((IServiceProvider)val50);
		((BindableObject)val20).SetBinding(VisualElement.IsVisibleProperty, val52);
		((BindableObject)val20).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.Center);
		((BindableObject)val20).SetValue(Label.FontSizeProperty, (object)12.0);
		((BindableObject)val20).SetValue(Label.TextColorProperty, (object)Colors.Gray);
		((Layout)val37).Children.Add((IView)(object)val20);
		val21.Path = "SingleOrDouble";
		val21.TypedBinding = (TypedBindingBase)(object)new TypedBinding<I_Ball, CategoryEnum>((Func<I_Ball, (CategoryEnum, bool)>)((I_Ball P_0) => (P_0 != null) ? (P_0.SingleOrDouble, true) : default((CategoryEnum, bool))), (Action<I_Ball, CategoryEnum>)((I_Ball P_0, CategoryEnum P_1) =>
		{
			if (P_0 != null)
			{
				P_0.SingleOrDouble = P_1;
			}
		}), new Tuple<Func<I_Ball, object>, string>[1]
		{
			new Tuple<Func<I_Ball, object>, string>((I_Ball P_0) => P_0, "SingleOrDouble")
		});
		((BindingBase)val21.TypedBinding).Mode = val21.Mode;
		val21.TypedBinding.Converter = val21.Converter;
		val21.TypedBinding.ConverterParameter = val21.ConverterParameter;
		((BindingBase)val21.TypedBinding).StringFormat = val21.StringFormat;
		val21.TypedBinding.Source = val21.Source;
		val21.TypedBinding.UpdateSourceEventName = val21.UpdateSourceEventName;
		((BindingBase)val21.TypedBinding).FallbackValue = val21.FallbackValue;
		((BindingBase)val21.TypedBinding).TargetNullValue = val21.TargetNullValue;
		BindingBase typedBinding5 = (BindingBase)(object)val21.TypedBinding;
		((BindableObject)val24).SetBinding(Label.TextProperty, typedBinding5);
		val22.Name = "me";
		XamlServiceProvider val53 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 4];
		array3[0] = val23;
		array3[1] = val24;
		array3[2] = val37;
		array3[3] = lotterBallView;
		SimpleValueTargetProvider val54 = new SimpleValueTargetProvider(array3, (object)typeof(BindingExtension).GetRuntimeProperty("Source"), (INameScope[])(object)new NameScope[5] { val38, val38, val38, val38, val38 }, (object)lotterBallView);
		object obj6 = (object)val54;
		val53.Add(typeFromHandle5, (object)val54);
		val53.Add(typeof(IReferenceProvider), obj6);
		val53.Add(typeof(IRootObjectProvider), obj6);
		object source2 = ((IMarkupExtension)val22).ProvideValue((IServiceProvider)val53);
		val23.Source = source2;
		val23.Path = "ShowSingleOrDouble";
		XamlServiceProvider val55 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val56 = new XmlNamespaceResolver();
		val56.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val56.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val56.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model");
		val55.Add(typeFromHandle6, (object)new XamlTypeResolver((IXmlNamespaceResolver)val56, typeof(LotterBallView).Assembly));
		BindingBase val57 = ((IMarkupExtension<BindingBase>)(object)val23).ProvideValue((IServiceProvider)val55);
		((BindableObject)val24).SetBinding(VisualElement.IsVisibleProperty, val57);
		((BindableObject)val24).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.Center);
		((BindableObject)val24).SetValue(Label.FontSizeProperty, (object)12.0);
		((BindableObject)val24).SetValue(Label.TextColorProperty, (object)Colors.Gray);
		((Layout)val37).Children.Add((IView)(object)val24);
		val25.Path = "MergeBigOrSamll";
		val25.TypedBinding = (TypedBindingBase)(object)new TypedBinding<I_Ball, CategoryEnum>((Func<I_Ball, (CategoryEnum, bool)>)((I_Ball P_0) => (P_0 != null) ? (P_0.MergeBigOrSamll, true) : default((CategoryEnum, bool))), (Action<I_Ball, CategoryEnum>)((I_Ball P_0, CategoryEnum P_1) =>
		{
			if (P_0 != null)
			{
				P_0.MergeBigOrSamll = P_1;
			}
		}), new Tuple<Func<I_Ball, object>, string>[1]
		{
			new Tuple<Func<I_Ball, object>, string>((I_Ball P_0) => P_0, "MergeBigOrSamll")
		});
		((BindingBase)val25.TypedBinding).Mode = val25.Mode;
		val25.TypedBinding.Converter = val25.Converter;
		val25.TypedBinding.ConverterParameter = val25.ConverterParameter;
		((BindingBase)val25.TypedBinding).StringFormat = val25.StringFormat;
		val25.TypedBinding.Source = val25.Source;
		val25.TypedBinding.UpdateSourceEventName = val25.UpdateSourceEventName;
		((BindingBase)val25.TypedBinding).FallbackValue = val25.FallbackValue;
		((BindingBase)val25.TypedBinding).TargetNullValue = val25.TargetNullValue;
		BindingBase typedBinding6 = (BindingBase)(object)val25.TypedBinding;
		((BindableObject)val28).SetBinding(Label.TextProperty, typedBinding6);
		val26.Name = "me";
		XamlServiceProvider val58 = new XamlServiceProvider();
		Type? typeFromHandle7 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 4];
		array4[0] = val27;
		array4[1] = val28;
		array4[2] = val37;
		array4[3] = lotterBallView;
		SimpleValueTargetProvider val59 = new SimpleValueTargetProvider(array4, (object)typeof(BindingExtension).GetRuntimeProperty("Source"), (INameScope[])(object)new NameScope[5] { val38, val38, val38, val38, val38 }, (object)lotterBallView);
		object obj7 = (object)val59;
		val58.Add(typeFromHandle7, (object)val59);
		val58.Add(typeof(IReferenceProvider), obj7);
		val58.Add(typeof(IRootObjectProvider), obj7);
		object source3 = ((IMarkupExtension)val26).ProvideValue((IServiceProvider)val58);
		val27.Source = source3;
		val27.Path = "ShowMergeBigOrSmall";
		XamlServiceProvider val60 = new XamlServiceProvider();
		Type? typeFromHandle8 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val61 = new XmlNamespaceResolver();
		val61.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val61.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val61.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model");
		val60.Add(typeFromHandle8, (object)new XamlTypeResolver((IXmlNamespaceResolver)val61, typeof(LotterBallView).Assembly));
		BindingBase val62 = ((IMarkupExtension<BindingBase>)(object)val27).ProvideValue((IServiceProvider)val60);
		((BindableObject)val28).SetBinding(VisualElement.IsVisibleProperty, val62);
		((BindableObject)val28).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.Center);
		((BindableObject)val28).SetValue(Label.FontSizeProperty, (object)12.0);
		((BindableObject)val28).SetValue(Label.TextColorProperty, (object)Colors.Gray);
		((Layout)val37).Children.Add((IView)(object)val28);
		val29.Path = "MergeSingleOrDouble";
		val29.TypedBinding = (TypedBindingBase)(object)new TypedBinding<I_Ball, CategoryEnum>((Func<I_Ball, (CategoryEnum, bool)>)((I_Ball P_0) => (P_0 != null) ? (P_0.MergeSingleOrDouble, true) : default((CategoryEnum, bool))), (Action<I_Ball, CategoryEnum>)((I_Ball P_0, CategoryEnum P_1) =>
		{
			if (P_0 != null)
			{
				P_0.MergeSingleOrDouble = P_1;
			}
		}), new Tuple<Func<I_Ball, object>, string>[1]
		{
			new Tuple<Func<I_Ball, object>, string>((I_Ball P_0) => P_0, "MergeSingleOrDouble")
		});
		((BindingBase)val29.TypedBinding).Mode = val29.Mode;
		val29.TypedBinding.Converter = val29.Converter;
		val29.TypedBinding.ConverterParameter = val29.ConverterParameter;
		((BindingBase)val29.TypedBinding).StringFormat = val29.StringFormat;
		val29.TypedBinding.Source = val29.Source;
		val29.TypedBinding.UpdateSourceEventName = val29.UpdateSourceEventName;
		((BindingBase)val29.TypedBinding).FallbackValue = val29.FallbackValue;
		((BindingBase)val29.TypedBinding).TargetNullValue = val29.TargetNullValue;
		BindingBase typedBinding7 = (BindingBase)(object)val29.TypedBinding;
		((BindableObject)val32).SetBinding(Label.TextProperty, typedBinding7);
		val30.Name = "me";
		XamlServiceProvider val63 = new XamlServiceProvider();
		Type? typeFromHandle9 = typeof(IProvideValueTarget);
		object[] array5 = new object[0 + 4];
		array5[0] = val31;
		array5[1] = val32;
		array5[2] = val37;
		array5[3] = lotterBallView;
		SimpleValueTargetProvider val64 = new SimpleValueTargetProvider(array5, (object)typeof(BindingExtension).GetRuntimeProperty("Source"), (INameScope[])(object)new NameScope[5] { val38, val38, val38, val38, val38 }, (object)lotterBallView);
		object obj8 = (object)val64;
		val63.Add(typeFromHandle9, (object)val64);
		val63.Add(typeof(IReferenceProvider), obj8);
		val63.Add(typeof(IRootObjectProvider), obj8);
		object source4 = ((IMarkupExtension)val30).ProvideValue((IServiceProvider)val63);
		val31.Source = source4;
		val31.Path = "ShowMergeSingleOrDouble";
		XamlServiceProvider val65 = new XamlServiceProvider();
		Type? typeFromHandle10 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val66 = new XmlNamespaceResolver();
		val66.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val66.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val66.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model");
		val65.Add(typeFromHandle10, (object)new XamlTypeResolver((IXmlNamespaceResolver)val66, typeof(LotterBallView).Assembly));
		BindingBase val67 = ((IMarkupExtension<BindingBase>)(object)val31).ProvideValue((IServiceProvider)val65);
		((BindableObject)val32).SetBinding(VisualElement.IsVisibleProperty, val67);
		((BindableObject)val32).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.Center);
		((BindableObject)val32).SetValue(Label.FontSizeProperty, (object)12.0);
		((BindableObject)val32).SetValue(Label.TextColorProperty, (object)Colors.Gray);
		((Layout)val37).Children.Add((IView)(object)val32);
		val33.Path = "TailBigOrSamll";
		val33.TypedBinding = (TypedBindingBase)(object)new TypedBinding<I_Ball, CategoryEnum>((Func<I_Ball, (CategoryEnum, bool)>)((I_Ball P_0) => (P_0 != null) ? (P_0.TailBigOrSamll, true) : default((CategoryEnum, bool))), (Action<I_Ball, CategoryEnum>)((I_Ball P_0, CategoryEnum P_1) =>
		{
			if (P_0 != null)
			{
				P_0.TailBigOrSamll = P_1;
			}
		}), new Tuple<Func<I_Ball, object>, string>[1]
		{
			new Tuple<Func<I_Ball, object>, string>((I_Ball P_0) => P_0, "TailBigOrSamll")
		});
		((BindingBase)val33.TypedBinding).Mode = val33.Mode;
		val33.TypedBinding.Converter = val33.Converter;
		val33.TypedBinding.ConverterParameter = val33.ConverterParameter;
		((BindingBase)val33.TypedBinding).StringFormat = val33.StringFormat;
		val33.TypedBinding.Source = val33.Source;
		val33.TypedBinding.UpdateSourceEventName = val33.UpdateSourceEventName;
		((BindingBase)val33.TypedBinding).FallbackValue = val33.FallbackValue;
		((BindingBase)val33.TypedBinding).TargetNullValue = val33.TargetNullValue;
		BindingBase typedBinding8 = (BindingBase)(object)val33.TypedBinding;
		((BindableObject)val36).SetBinding(Label.TextProperty, typedBinding8);
		val34.Name = "me";
		XamlServiceProvider val68 = new XamlServiceProvider();
		Type? typeFromHandle11 = typeof(IProvideValueTarget);
		object[] array6 = new object[0 + 4];
		array6[0] = val35;
		array6[1] = val36;
		array6[2] = val37;
		array6[3] = lotterBallView;
		SimpleValueTargetProvider val69 = new SimpleValueTargetProvider(array6, (object)typeof(BindingExtension).GetRuntimeProperty("Source"), (INameScope[])(object)new NameScope[5] { val38, val38, val38, val38, val38 }, (object)lotterBallView);
		object obj9 = (object)val69;
		val68.Add(typeFromHandle11, (object)val69);
		val68.Add(typeof(IReferenceProvider), obj9);
		val68.Add(typeof(IRootObjectProvider), obj9);
		object source5 = ((IMarkupExtension)val34).ProvideValue((IServiceProvider)val68);
		val35.Source = source5;
		val35.Path = "ShowTailBigOrSmall";
		XamlServiceProvider val70 = new XamlServiceProvider();
		Type? typeFromHandle12 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val71 = new XmlNamespaceResolver();
		val71.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val71.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val71.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model");
		val70.Add(typeFromHandle12, (object)new XamlTypeResolver((IXmlNamespaceResolver)val71, typeof(LotterBallView).Assembly));
		BindingBase val72 = ((IMarkupExtension<BindingBase>)(object)val35).ProvideValue((IServiceProvider)val70);
		((BindableObject)val36).SetBinding(VisualElement.IsVisibleProperty, val72);
		((BindableObject)val36).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.Center);
		((BindableObject)val36).SetValue(Label.FontSizeProperty, (object)12.0);
		((BindableObject)val36).SetValue(Label.TextColorProperty, (object)Colors.Gray);
		((Layout)val37).Children.Add((IView)(object)val36);
		((BindableObject)lotterBallView).SetValue(ContentView.ContentProperty, (object)val37);
	}
}
