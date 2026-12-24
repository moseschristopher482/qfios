using System;
using System.CodeDom.Compiler;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Xml;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;
using Microsoft.Maui.Graphics;
using QFApp.Services.HeCai.mvcs.model.enums.tm_tool;
using QFApp.Services.HeCai.mvcs.model.tm_tool;

namespace QFApp.Services.HeCai.mvcs.view.componts.tm_tool;

[XamlFilePath("mvcs\\view\\componts\\tm_tool\\CategoryView_TongJi.xaml")]
public class CategoryView_TongJi : ContentView
{
	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ContentView me;

	public CategoryView_TongJi()
	{
		InitializeComponent();
	}

	private void TapGestureRecognizer_Tapped(object sender, TappedEventArgs e)
	{
		if (e.Parameter is CategorySelectedInfo categorySelectedInfo)
		{
			categorySelectedInfo.Selected = true;
			MyGlobalData.Instance.AddValueToInputData(categorySelectedInfo.Label + " ");
			categorySelectedInfo.SelectedNum++;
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
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected Obj, but got Unknown
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected Obj, but got Unknown
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected Obj, but got Unknown
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected Obj, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected Obj, but got Unknown
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected Obj, but got Unknown
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Expected Obj, but got Unknown
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected Obj, but got Unknown
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Expected Obj, but got Unknown
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Expected Obj, but got Unknown
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Expected Obj, but got Unknown
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Expected Obj, but got Unknown
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Expected Obj, but got Unknown
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Expected Obj, but got Unknown
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Expected Obj, but got Unknown
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Expected Obj, but got Unknown
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Expected Obj, but got Unknown
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Expected Obj, but got Unknown
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Expected Obj, but got Unknown
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Expected Obj, but got Unknown
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Expected Obj, but got Unknown
		//IL_01ee: Expected Obj, but got Unknown
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Expected Obj, but got Unknown
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Expected Obj, but got Unknown
		//IL_0235: Expected Obj, but got Unknown
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		//IL_0331: Unknown result type (might be due to invalid IL or missing references)
		//IL_0336: Unknown result type (might be due to invalid IL or missing references)
		//IL_035b: Unknown result type (might be due to invalid IL or missing references)
		//IL_036a: Expected Obj, but got Unknown
		//IL_0383: Unknown result type (might be due to invalid IL or missing references)
		//IL_03db: Unknown result type (might be due to invalid IL or missing references)
		//IL_048a: Unknown result type (might be due to invalid IL or missing references)
		//IL_048f: Unknown result type (might be due to invalid IL or missing references)
		//IL_049a: Unknown result type (might be due to invalid IL or missing references)
		//IL_049f: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ff: Expected Obj, but got Unknown
		//IL_0504: Expected Obj, but got Unknown
		//IL_0504: Unknown result type (might be due to invalid IL or missing references)
		//IL_0516: Unknown result type (might be due to invalid IL or missing references)
		//IL_0528: Unknown result type (might be due to invalid IL or missing references)
		//IL_0537: Unknown result type (might be due to invalid IL or missing references)
		//IL_0541: Expected Obj, but got Unknown
		//IL_053c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0546: Expected Obj, but got Unknown
		//IL_054b: Expected Obj, but got Unknown
		//IL_05ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0769: Unknown result type (might be due to invalid IL or missing references)
		//IL_076e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0779: Unknown result type (might be due to invalid IL or missing references)
		//IL_077e: Unknown result type (might be due to invalid IL or missing references)
		//IL_078e: Unknown result type (might be due to invalid IL or missing references)
		//IL_079e: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_07be: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e2: Expected Obj, but got Unknown
		//IL_07dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e7: Expected Obj, but got Unknown
		//IL_07ec: Expected Obj, but got Unknown
		//IL_0816: Unknown result type (might be due to invalid IL or missing references)
		//IL_081b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0826: Unknown result type (might be due to invalid IL or missing references)
		//IL_082b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0883: Unknown result type (might be due to invalid IL or missing references)
		//IL_0888: Unknown result type (might be due to invalid IL or missing references)
		//IL_088b: Expected Obj, but got Unknown
		//IL_0890: Expected Obj, but got Unknown
		//IL_0890: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_08cd: Expected Obj, but got Unknown
		//IL_08c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d2: Expected Obj, but got Unknown
		//IL_08d7: Expected Obj, but got Unknown
		//IL_08fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_090a: Unknown result type (might be due to invalid IL or missing references)
		//IL_090f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0971: Unknown result type (might be due to invalid IL or missing references)
		//IL_0976: Unknown result type (might be due to invalid IL or missing references)
		//IL_0979: Expected Obj, but got Unknown
		//IL_097e: Expected Obj, but got Unknown
		//IL_097e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0990: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_09bb: Expected Obj, but got Unknown
		//IL_09b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c0: Expected Obj, but got Unknown
		//IL_09c5: Expected Obj, but got Unknown
		//IL_0a1c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b1a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bd7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bdc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bfc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c0c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c1c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c2c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c50: Expected Obj, but got Unknown
		//IL_0c4b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c55: Expected Obj, but got Unknown
		//IL_0c5a: Expected Obj, but got Unknown
		//IL_0c7f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ce6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dbf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dd5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0df0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0df5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e00: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e05: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e71: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e76: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e79: Expected Obj, but got Unknown
		//IL_0e7e: Expected Obj, but got Unknown
		//IL_0e7e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e90: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ea2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eb1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ebb: Expected Obj, but got Unknown
		//IL_0eb6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ec0: Expected Obj, but got Unknown
		//IL_0ec5: Expected Obj, but got Unknown
		//IL_0f36: Unknown result type (might be due to invalid IL or missing references)
		//IL_1034: Unknown result type (might be due to invalid IL or missing references)
		//IL_10f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_10f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1101: Unknown result type (might be due to invalid IL or missing references)
		//IL_1106: Unknown result type (might be due to invalid IL or missing references)
		//IL_1116: Unknown result type (might be due to invalid IL or missing references)
		//IL_1126: Unknown result type (might be due to invalid IL or missing references)
		//IL_1136: Unknown result type (might be due to invalid IL or missing references)
		//IL_1146: Unknown result type (might be due to invalid IL or missing references)
		//IL_116a: Expected Obj, but got Unknown
		//IL_1165: Unknown result type (might be due to invalid IL or missing references)
		//IL_116f: Expected Obj, but got Unknown
		//IL_1174: Expected Obj, but got Unknown
		//IL_1204: Unknown result type (might be due to invalid IL or missing references)
		//IL_1302: Unknown result type (might be due to invalid IL or missing references)
		//IL_13da: Unknown result type (might be due to invalid IL or missing references)
		//IL_13f0: Unknown result type (might be due to invalid IL or missing references)
		StaticResourceExtension val = new StaticResourceExtension();
		BindingExtension val2 = new BindingExtension();
		BindingExtension val3 = new BindingExtension();
		TapGestureRecognizer val4 = new TapGestureRecognizer();
		StaticResourceExtension val5 = new StaticResourceExtension();
		BindingExtension val6 = new BindingExtension();
		BindingExtension val7 = new BindingExtension();
		SettingOption instance = SettingOption.Instance;
		object obj = null;
		BindingExtension val8 = new BindingExtension();
		MultiBinding val9 = new MultiBinding();
		StaticResourceExtension val10 = new StaticResourceExtension();
		StaticResourceExtension val11 = new StaticResourceExtension();
		BindingExtension val12 = new BindingExtension();
		BindingExtension val13 = new BindingExtension();
		SettingOption instance2 = SettingOption.Instance;
		object obj2 = null;
		BindingExtension val14 = new BindingExtension();
		MultiBinding val15 = new MultiBinding();
		BindingExtension val16 = new BindingExtension();
		StaticResourceExtension val17 = new StaticResourceExtension();
		ToolModeEnum toolModeEnum = ToolModeEnum.统计器;
		BindingExtension val18 = new BindingExtension();
		BindingExtension val19 = new BindingExtension();
		SettingOption instance3 = SettingOption.Instance;
		object obj3 = null;
		BindingExtension val20 = new BindingExtension();
		MultiBinding val21 = new MultiBinding();
		Label val22 = new Label();
		BindingExtension val23 = new BindingExtension();
		BindingExtension val24 = new BindingExtension();
		Label val25 = new Label();
		HorizontalStackLayout val26 = new HorizontalStackLayout();
		Border val27 = new Border();
		CategoryView_TongJi categoryView_TongJi;
		NameScope val28 = (NameScope)(((object)NameScope.GetNameScope((BindableObject)(object)(categoryView_TongJi = this))) ?? ((object)new NameScope()));
		NameScope.SetNameScope((BindableObject)(object)categoryView_TongJi, (INameScope)(object)val28);
		((INameScope)val28).RegisterName("me", (object)categoryView_TongJi);
		if (((Element)categoryView_TongJi).StyleId == null)
		{
			((Element)categoryView_TongJi).StyleId = "me";
		}
		((Element)val27).transientNamescope = (INameScope)(object)val28;
		((Element)val4).transientNamescope = (INameScope)(object)val28;
		((Element)val26).transientNamescope = (INameScope)(object)val28;
		((Element)val22).transientNamescope = (INameScope)(object)val28;
		((Element)val25).transientNamescope = (INameScope)(object)val28;
		me = (ContentView)(object)categoryView_TongJi;
		((BindableObject)categoryView_TongJi).SetValue(VisualElement.HeightRequestProperty, (object)34.0);
		val.Key = "MyCategoryBorderStrokeThickness";
		StaticResourceExtension val29 = new StaticResourceExtension
		{
			Key = "MyCategoryBorderStrokeThickness"
		};
		XamlServiceProvider val30 = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array2;
		int num;
		object[] array = (array2 = new object[(num = 0) + 3]);
		array[0] = val2;
		array[1] = val27;
		array[2] = categoryView_TongJi;
		SimpleValueTargetProvider val31 = new SimpleValueTargetProvider(array, (object)typeof(BindingExtension).GetRuntimeProperty("Converter"), (INameScope[])(object)new NameScope[4] { val28, val28, val28, val28 }, (object)categoryView_TongJi);
		object obj4 = (object)val31;
		val30.Add(typeFromHandle, (object)val31);
		val30.Add(typeof(IReferenceProvider), obj4);
		val30.Add(typeof(IRootObjectProvider), obj4);
		val30.Add(typeof(IXmlLineInfoProvider), (object)new XmlLineInfoProvider((IXmlLineInfo)new XmlLineInfo(13, 13)));
		object converter = val29.ProvideValue((IServiceProvider)val30);
		val2.Converter = (IValueConverter)converter;
		val2.Path = "Selected";
		val2.TypedBinding = (TypedBindingBase)(object)new TypedBinding<CategorySelectedInfo, bool>((Func<CategorySelectedInfo, (bool, bool)>)((CategorySelectedInfo P_0) => (P_0 != null) ? (P_0.Selected, true) : default((bool, bool))), (Action<CategorySelectedInfo, bool>)((CategorySelectedInfo P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.Selected = P_1;
			}
		}), new Tuple<Func<CategorySelectedInfo, object>, string>[1]
		{
			new Tuple<Func<CategorySelectedInfo, object>, string>((CategorySelectedInfo P_0) => P_0, "Selected")
		});
		((BindingBase)val2.TypedBinding).Mode = val2.Mode;
		val2.TypedBinding.Converter = val2.Converter;
		val2.TypedBinding.ConverterParameter = val2.ConverterParameter;
		((BindingBase)val2.TypedBinding).StringFormat = val2.StringFormat;
		val2.TypedBinding.Source = val2.Source;
		val2.TypedBinding.UpdateSourceEventName = val2.UpdateSourceEventName;
		((BindingBase)val2.TypedBinding).FallbackValue = val2.FallbackValue;
		((BindingBase)val2.TypedBinding).TargetNullValue = val2.TargetNullValue;
		BindingBase typedBinding = (BindingBase)(object)val2.TypedBinding;
		((BindableObject)val27).SetBinding(Border.StrokeThicknessProperty, typedBinding);
		((BindableObject)val27).SetValue(Border.StrokeShapeProperty, (object)new RoundRectangle
		{
			CornerRadius = new CornerRadius(5.0, 5.0, 5.0, 5.0)
		});
		((BindableObject)val27).SetValue(View.MarginProperty, (object)new Thickness(1.0, 2.0));
		val3.Path = "ComputeCommand";
		val3.TypedBinding = (TypedBindingBase)(object)new TypedBinding<CategorySelectedInfo, IRelayCommand>((Func<CategorySelectedInfo, (IRelayCommand, bool)>)((CategorySelectedInfo P_0) => (P_0 != null) ? (P_0.ComputeCommand, true) : default((IRelayCommand, bool))), (Action<CategorySelectedInfo, IRelayCommand>)null, new Tuple<Func<CategorySelectedInfo, object>, string>[1]
		{
			new Tuple<Func<CategorySelectedInfo, object>, string>((CategorySelectedInfo P_0) => P_0, "ComputeCommand")
		});
		((BindingBase)val3.TypedBinding).Mode = val3.Mode;
		val3.TypedBinding.Converter = val3.Converter;
		val3.TypedBinding.ConverterParameter = val3.ConverterParameter;
		((BindingBase)val3.TypedBinding).StringFormat = val3.StringFormat;
		val3.TypedBinding.Source = val3.Source;
		val3.TypedBinding.UpdateSourceEventName = val3.UpdateSourceEventName;
		((BindingBase)val3.TypedBinding).FallbackValue = val3.FallbackValue;
		((BindingBase)val3.TypedBinding).TargetNullValue = val3.TargetNullValue;
		BindingBase typedBinding2 = (BindingBase)(object)val3.TypedBinding;
		((BindableObject)val4).SetBinding(TapGestureRecognizer.CommandProperty, typedBinding2);
		((View)val27).GestureRecognizers.Add((IGestureRecognizer)(object)val4);
		val5.Key = "MyCategoryBorderStrokeColorMultiConverter";
		StaticResourceExtension val32 = new StaticResourceExtension
		{
			Key = "MyCategoryBorderStrokeColorMultiConverter"
		};
		XamlServiceProvider val33 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IProvideValueTarget);
		object[] array4;
		int num2;
		object[] array3 = (array4 = new object[(num2 = 0) + 3]);
		array3[0] = val9;
		array3[1] = val27;
		array3[2] = categoryView_TongJi;
		SimpleValueTargetProvider val34 = new SimpleValueTargetProvider(array3, (object)typeof(MultiBinding).GetRuntimeProperty("Converter"), (INameScope[])(object)new NameScope[4] { val28, val28, val28, val28 }, (object)categoryView_TongJi);
		object obj5 = (object)val34;
		val33.Add(typeFromHandle2, (object)val34);
		val33.Add(typeof(IReferenceProvider), obj5);
		val33.Add(typeof(IRootObjectProvider), obj5);
		val33.Add(typeof(IXmlLineInfoProvider), (object)new XmlLineInfoProvider((IXmlLineInfo)new XmlLineInfo(18, 27)));
		object converter2 = val32.ProvideValue((IServiceProvider)val33);
		val9.Converter = (IMultiValueConverter)converter2;
		val6.Path = "Selected";
		val6.TypedBinding = (TypedBindingBase)(object)new TypedBinding<CategorySelectedInfo, bool>((Func<CategorySelectedInfo, (bool, bool)>)((CategorySelectedInfo P_0) => (P_0 != null) ? (P_0.Selected, true) : default((bool, bool))), (Action<CategorySelectedInfo, bool>)((CategorySelectedInfo P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.Selected = P_1;
			}
		}), new Tuple<Func<CategorySelectedInfo, object>, string>[1]
		{
			new Tuple<Func<CategorySelectedInfo, object>, string>((CategorySelectedInfo P_0) => P_0, "Selected")
		});
		((BindingBase)val6.TypedBinding).Mode = val6.Mode;
		val6.TypedBinding.Converter = val6.Converter;
		val6.TypedBinding.ConverterParameter = val6.ConverterParameter;
		((BindingBase)val6.TypedBinding).StringFormat = val6.StringFormat;
		val6.TypedBinding.Source = val6.Source;
		val6.TypedBinding.UpdateSourceEventName = val6.UpdateSourceEventName;
		((BindingBase)val6.TypedBinding).FallbackValue = val6.FallbackValue;
		((BindingBase)val6.TypedBinding).TargetNullValue = val6.TargetNullValue;
		BindingBase typedBinding3 = (BindingBase)(object)val6.TypedBinding;
		val9.Bindings.Add(typedBinding3);
		val7.Path = "Color";
		val7.TypedBinding = (TypedBindingBase)(object)new TypedBinding<CategorySelectedInfo, Color>((Func<CategorySelectedInfo, (Color, bool)>)((CategorySelectedInfo P_0) => (P_0 != null) ? (P_0.Color, true) : default((Color, bool))), (Action<CategorySelectedInfo, Color>)((CategorySelectedInfo P_0, Color P_1) =>
		{
			if (P_0 != null)
			{
				P_0.Color = P_1;
			}
		}), new Tuple<Func<CategorySelectedInfo, object>, string>[1]
		{
			new Tuple<Func<CategorySelectedInfo, object>, string>((CategorySelectedInfo P_0) => P_0, "Color")
		});
		((BindingBase)val7.TypedBinding).Mode = val7.Mode;
		val7.TypedBinding.Converter = val7.Converter;
		val7.TypedBinding.ConverterParameter = val7.ConverterParameter;
		((BindingBase)val7.TypedBinding).StringFormat = val7.StringFormat;
		val7.TypedBinding.Source = val7.Source;
		val7.TypedBinding.UpdateSourceEventName = val7.UpdateSourceEventName;
		((BindingBase)val7.TypedBinding).FallbackValue = val7.FallbackValue;
		((BindingBase)val7.TypedBinding).TargetNullValue = val7.TargetNullValue;
		BindingBase typedBinding4 = (BindingBase)(object)val7.TypedBinding;
		val9.Bindings.Add(typedBinding4);
		val8.Path = "AppTheme";
		val8.Source = instance;
		XamlServiceProvider val35 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val36 = new XmlNamespaceResolver();
		val36.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val36.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val36.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val36.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
		val36.Add("tmToolEnums", "clr-namespace:QFApp.Services.HeCai.mvcs.model.enums.tm_tool");
		val35.Add(typeFromHandle3, (object)new XamlTypeResolver((IXmlNamespaceResolver)val36, typeof(CategoryView_TongJi).Assembly));
		BindingBase item = ((IMarkupExtension<BindingBase>)(object)val8).ProvideValue((IServiceProvider)val35);
		val9.Bindings.Add(item);
		((BindableObject)val27).SetBinding(Border.StrokeProperty, (BindingBase)(object)val9);
		val10.Key = "MyCategoryBorderStrokeColorMultiConverter";
		StaticResourceExtension val37 = new StaticResourceExtension
		{
			Key = "MyCategoryBorderStrokeColorMultiConverter"
		};
		XamlServiceProvider val38 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IProvideValueTarget);
		object[] array6;
		int num3;
		object[] array5 = (array6 = new object[(num3 = 0) + 3]);
		array5[0] = val15;
		array5[1] = val27;
		array5[2] = categoryView_TongJi;
		SimpleValueTargetProvider val39 = new SimpleValueTargetProvider(array5, (object)typeof(MultiBinding).GetRuntimeProperty("Converter"), (INameScope[])(object)new NameScope[4] { val28, val28, val28, val28 }, (object)categoryView_TongJi);
		object obj6 = (object)val39;
		val38.Add(typeFromHandle4, (object)val39);
		val38.Add(typeof(IReferenceProvider), obj6);
		val38.Add(typeof(IRootObjectProvider), obj6);
		val38.Add(typeof(IXmlLineInfoProvider), (object)new XmlLineInfoProvider((IXmlLineInfo)new XmlLineInfo(25, 27)));
		object converter3 = val37.ProvideValue((IServiceProvider)val38);
		val15.Converter = (IMultiValueConverter)converter3;
		val12.Path = "Selected";
		val11.Key = "InvertedBoolConverter";
		StaticResourceExtension val40 = new StaticResourceExtension
		{
			Key = "InvertedBoolConverter"
		};
		XamlServiceProvider val41 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IProvideValueTarget);
		object[] array8;
		int num4;
		object[] array7 = (array8 = new object[(num4 = 0) + 4]);
		array7[0] = val12;
		array7[1] = val15;
		array7[2] = val27;
		array7[3] = categoryView_TongJi;
		SimpleValueTargetProvider val42 = new SimpleValueTargetProvider(array7, (object)typeof(BindingExtension).GetRuntimeProperty("Converter"), (INameScope[])(object)new NameScope[5] { val28, val28, val28, val28, val28 }, (object)categoryView_TongJi);
		object obj7 = (object)val42;
		val41.Add(typeFromHandle5, (object)val42);
		val41.Add(typeof(IReferenceProvider), obj7);
		val41.Add(typeof(IRootObjectProvider), obj7);
		val41.Add(typeof(IXmlLineInfoProvider), (object)new XmlLineInfoProvider((IXmlLineInfo)new XmlLineInfo(26, 42)));
		object converter4 = val40.ProvideValue((IServiceProvider)val41);
		val12.Converter = (IValueConverter)converter4;
		val12.TypedBinding = (TypedBindingBase)(object)new TypedBinding<CategorySelectedInfo, bool>((Func<CategorySelectedInfo, (bool, bool)>)((CategorySelectedInfo P_0) => (P_0 != null) ? (P_0.Selected, true) : default((bool, bool))), (Action<CategorySelectedInfo, bool>)((CategorySelectedInfo P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.Selected = P_1;
			}
		}), new Tuple<Func<CategorySelectedInfo, object>, string>[1]
		{
			new Tuple<Func<CategorySelectedInfo, object>, string>((CategorySelectedInfo P_0) => P_0, "Selected")
		});
		((BindingBase)val12.TypedBinding).Mode = val12.Mode;
		val12.TypedBinding.Converter = val12.Converter;
		val12.TypedBinding.ConverterParameter = val12.ConverterParameter;
		((BindingBase)val12.TypedBinding).StringFormat = val12.StringFormat;
		val12.TypedBinding.Source = val12.Source;
		val12.TypedBinding.UpdateSourceEventName = val12.UpdateSourceEventName;
		((BindingBase)val12.TypedBinding).FallbackValue = val12.FallbackValue;
		((BindingBase)val12.TypedBinding).TargetNullValue = val12.TargetNullValue;
		BindingBase typedBinding5 = (BindingBase)(object)val12.TypedBinding;
		val15.Bindings.Add(typedBinding5);
		val13.Path = "Color";
		val13.TypedBinding = (TypedBindingBase)(object)new TypedBinding<CategorySelectedInfo, Color>((Func<CategorySelectedInfo, (Color, bool)>)((CategorySelectedInfo P_0) => (P_0 != null) ? (P_0.Color, true) : default((Color, bool))), (Action<CategorySelectedInfo, Color>)((CategorySelectedInfo P_0, Color P_1) =>
		{
			if (P_0 != null)
			{
				P_0.Color = P_1;
			}
		}), new Tuple<Func<CategorySelectedInfo, object>, string>[1]
		{
			new Tuple<Func<CategorySelectedInfo, object>, string>((CategorySelectedInfo P_0) => P_0, "Color")
		});
		((BindingBase)val13.TypedBinding).Mode = val13.Mode;
		val13.TypedBinding.Converter = val13.Converter;
		val13.TypedBinding.ConverterParameter = val13.ConverterParameter;
		((BindingBase)val13.TypedBinding).StringFormat = val13.StringFormat;
		val13.TypedBinding.Source = val13.Source;
		val13.TypedBinding.UpdateSourceEventName = val13.UpdateSourceEventName;
		((BindingBase)val13.TypedBinding).FallbackValue = val13.FallbackValue;
		((BindingBase)val13.TypedBinding).TargetNullValue = val13.TargetNullValue;
		BindingBase typedBinding6 = (BindingBase)(object)val13.TypedBinding;
		val15.Bindings.Add(typedBinding6);
		val14.Path = "AppTheme";
		val14.Source = instance2;
		XamlServiceProvider val43 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val44 = new XmlNamespaceResolver();
		val44.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val44.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val44.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val44.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
		val44.Add("tmToolEnums", "clr-namespace:QFApp.Services.HeCai.mvcs.model.enums.tm_tool");
		val43.Add(typeFromHandle6, (object)new XamlTypeResolver((IXmlNamespaceResolver)val44, typeof(CategoryView_TongJi).Assembly));
		BindingBase item2 = ((IMarkupExtension<BindingBase>)(object)val14).ProvideValue((IServiceProvider)val43);
		val15.Bindings.Add(item2);
		((BindableObject)val27).SetBinding(VisualElement.BackgroundProperty, (BindingBase)(object)val15);
		((BindableObject)val26).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.Center);
		val16.Path = "Label";
		val16.TypedBinding = (TypedBindingBase)(object)new TypedBinding<CategorySelectedInfo, string>((Func<CategorySelectedInfo, (string, bool)>)((CategorySelectedInfo P_0) => (P_0 != null) ? (P_0.Label, true) : default((string, bool))), (Action<CategorySelectedInfo, string>)((CategorySelectedInfo P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.Label = P_1;
			}
		}), new Tuple<Func<CategorySelectedInfo, object>, string>[1]
		{
			new Tuple<Func<CategorySelectedInfo, object>, string>((CategorySelectedInfo P_0) => P_0, "Label")
		});
		((BindingBase)val16.TypedBinding).Mode = val16.Mode;
		val16.TypedBinding.Converter = val16.Converter;
		val16.TypedBinding.ConverterParameter = val16.ConverterParameter;
		((BindingBase)val16.TypedBinding).StringFormat = val16.StringFormat;
		val16.TypedBinding.Source = val16.Source;
		val16.TypedBinding.UpdateSourceEventName = val16.UpdateSourceEventName;
		((BindingBase)val16.TypedBinding).FallbackValue = val16.FallbackValue;
		((BindingBase)val16.TypedBinding).TargetNullValue = val16.TargetNullValue;
		BindingBase typedBinding7 = (BindingBase)(object)val16.TypedBinding;
		((BindableObject)val22).SetBinding(Label.TextProperty, typedBinding7);
		((BindableObject)val22).SetValue(Label.FontSizeProperty, (object)12.0);
		((BindableObject)val22).SetValue(Label.FontAttributesProperty, (object)(FontAttributes)1);
		((BindableObject)val22).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.Center);
		((BindableObject)val22).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
		val17.Key = "MyCategoryLabelColorMultiConverter";
		StaticResourceExtension val45 = new StaticResourceExtension
		{
			Key = "MyCategoryLabelColorMultiConverter"
		};
		XamlServiceProvider val46 = new XamlServiceProvider();
		Type? typeFromHandle7 = typeof(IProvideValueTarget);
		object[] array10;
		int num5;
		object[] array9 = (array10 = new object[(num5 = 0) + 5]);
		array9[0] = val21;
		array9[1] = val22;
		array9[2] = val26;
		array9[3] = val27;
		array9[4] = categoryView_TongJi;
		SimpleValueTargetProvider val47 = new SimpleValueTargetProvider(array9, (object)typeof(MultiBinding).GetRuntimeProperty("Converter"), (INameScope[])(object)new NameScope[6] { val28, val28, val28, val28, val28, val28 }, (object)categoryView_TongJi);
		object obj8 = (object)val47;
		val46.Add(typeFromHandle7, (object)val47);
		val46.Add(typeof(IReferenceProvider), obj8);
		val46.Add(typeof(IRootObjectProvider), obj8);
		val46.Add(typeof(IXmlLineInfoProvider), (object)new XmlLineInfoProvider((IXmlLineInfo)new XmlLineInfo(34, 35)));
		object converter5 = val45.ProvideValue((IServiceProvider)val46);
		val21.Converter = (IMultiValueConverter)converter5;
		val21.ConverterParameter = toolModeEnum;
		val18.Path = "Selected";
		val18.TypedBinding = (TypedBindingBase)(object)new TypedBinding<CategorySelectedInfo, bool>((Func<CategorySelectedInfo, (bool, bool)>)((CategorySelectedInfo P_0) => (P_0 != null) ? (P_0.Selected, true) : default((bool, bool))), (Action<CategorySelectedInfo, bool>)((CategorySelectedInfo P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.Selected = P_1;
			}
		}), new Tuple<Func<CategorySelectedInfo, object>, string>[1]
		{
			new Tuple<Func<CategorySelectedInfo, object>, string>((CategorySelectedInfo P_0) => P_0, "Selected")
		});
		((BindingBase)val18.TypedBinding).Mode = val18.Mode;
		val18.TypedBinding.Converter = val18.Converter;
		val18.TypedBinding.ConverterParameter = val18.ConverterParameter;
		((BindingBase)val18.TypedBinding).StringFormat = val18.StringFormat;
		val18.TypedBinding.Source = val18.Source;
		val18.TypedBinding.UpdateSourceEventName = val18.UpdateSourceEventName;
		((BindingBase)val18.TypedBinding).FallbackValue = val18.FallbackValue;
		((BindingBase)val18.TypedBinding).TargetNullValue = val18.TargetNullValue;
		BindingBase typedBinding8 = (BindingBase)(object)val18.TypedBinding;
		val21.Bindings.Add(typedBinding8);
		val19.Path = "Color";
		val19.TypedBinding = (TypedBindingBase)(object)new TypedBinding<CategorySelectedInfo, Color>((Func<CategorySelectedInfo, (Color, bool)>)((CategorySelectedInfo P_0) => (P_0 != null) ? (P_0.Color, true) : default((Color, bool))), (Action<CategorySelectedInfo, Color>)((CategorySelectedInfo P_0, Color P_1) =>
		{
			if (P_0 != null)
			{
				P_0.Color = P_1;
			}
		}), new Tuple<Func<CategorySelectedInfo, object>, string>[1]
		{
			new Tuple<Func<CategorySelectedInfo, object>, string>((CategorySelectedInfo P_0) => P_0, "Color")
		});
		((BindingBase)val19.TypedBinding).Mode = val19.Mode;
		val19.TypedBinding.Converter = val19.Converter;
		val19.TypedBinding.ConverterParameter = val19.ConverterParameter;
		((BindingBase)val19.TypedBinding).StringFormat = val19.StringFormat;
		val19.TypedBinding.Source = val19.Source;
		val19.TypedBinding.UpdateSourceEventName = val19.UpdateSourceEventName;
		((BindingBase)val19.TypedBinding).FallbackValue = val19.FallbackValue;
		((BindingBase)val19.TypedBinding).TargetNullValue = val19.TargetNullValue;
		BindingBase typedBinding9 = (BindingBase)(object)val19.TypedBinding;
		val21.Bindings.Add(typedBinding9);
		val20.Path = "AppTheme";
		val20.Source = instance3;
		XamlServiceProvider val48 = new XamlServiceProvider();
		Type? typeFromHandle8 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val49 = new XmlNamespaceResolver();
		val49.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val49.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val49.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val49.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
		val49.Add("tmToolEnums", "clr-namespace:QFApp.Services.HeCai.mvcs.model.enums.tm_tool");
		val48.Add(typeFromHandle8, (object)new XamlTypeResolver((IXmlNamespaceResolver)val49, typeof(CategoryView_TongJi).Assembly));
		BindingBase item3 = ((IMarkupExtension<BindingBase>)(object)val20).ProvideValue((IServiceProvider)val48);
		val21.Bindings.Add(item3);
		((BindableObject)val22).SetBinding(Label.TextColorProperty, (BindingBase)(object)val21);
		((Layout)val26).Children.Add((IView)(object)val22);
		val23.StringFormat = "({0})";
		val23.Path = "SelectedNum";
		val23.TypedBinding = (TypedBindingBase)(object)new TypedBinding<CategorySelectedInfo, int>((Func<CategorySelectedInfo, (int, bool)>)((CategorySelectedInfo P_0) => (P_0 != null) ? (P_0.SelectedNum, true) : default((int, bool))), (Action<CategorySelectedInfo, int>)((CategorySelectedInfo P_0, int P_1) =>
		{
			if (P_0 != null)
			{
				P_0.SelectedNum = P_1;
			}
		}), new Tuple<Func<CategorySelectedInfo, object>, string>[1]
		{
			new Tuple<Func<CategorySelectedInfo, object>, string>((CategorySelectedInfo P_0) => P_0, "SelectedNum")
		});
		((BindingBase)val23.TypedBinding).Mode = val23.Mode;
		val23.TypedBinding.Converter = val23.Converter;
		val23.TypedBinding.ConverterParameter = val23.ConverterParameter;
		((BindingBase)val23.TypedBinding).StringFormat = val23.StringFormat;
		val23.TypedBinding.Source = val23.Source;
		val23.TypedBinding.UpdateSourceEventName = val23.UpdateSourceEventName;
		((BindingBase)val23.TypedBinding).FallbackValue = val23.FallbackValue;
		((BindingBase)val23.TypedBinding).TargetNullValue = val23.TargetNullValue;
		BindingBase typedBinding10 = (BindingBase)(object)val23.TypedBinding;
		((BindableObject)val25).SetBinding(Label.TextProperty, typedBinding10);
		val24.Path = "Selected";
		val24.TypedBinding = (TypedBindingBase)(object)new TypedBinding<CategorySelectedInfo, bool>((Func<CategorySelectedInfo, (bool, bool)>)((CategorySelectedInfo P_0) => (P_0 != null) ? (P_0.Selected, true) : default((bool, bool))), (Action<CategorySelectedInfo, bool>)((CategorySelectedInfo P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.Selected = P_1;
			}
		}), new Tuple<Func<CategorySelectedInfo, object>, string>[1]
		{
			new Tuple<Func<CategorySelectedInfo, object>, string>((CategorySelectedInfo P_0) => P_0, "Selected")
		});
		((BindingBase)val24.TypedBinding).Mode = val24.Mode;
		val24.TypedBinding.Converter = val24.Converter;
		val24.TypedBinding.ConverterParameter = val24.ConverterParameter;
		((BindingBase)val24.TypedBinding).StringFormat = val24.StringFormat;
		val24.TypedBinding.Source = val24.Source;
		val24.TypedBinding.UpdateSourceEventName = val24.UpdateSourceEventName;
		((BindingBase)val24.TypedBinding).FallbackValue = val24.FallbackValue;
		((BindingBase)val24.TypedBinding).TargetNullValue = val24.TargetNullValue;
		BindingBase typedBinding11 = (BindingBase)(object)val24.TypedBinding;
		((BindableObject)val25).SetBinding(VisualElement.IsVisibleProperty, typedBinding11);
		((BindableObject)val25).SetValue(Label.FontSizeProperty, (object)8.0);
		((BindableObject)val25).SetValue(Label.TextColorProperty, (object)Colors.White);
		((BindableObject)val25).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.Center);
		((BindableObject)val25).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
		((Layout)val26).Children.Add((IView)(object)val25);
		((BindableObject)val27).SetValue(Border.ContentProperty, (object)val26);
		((BindableObject)categoryView_TongJi).SetValue(ContentView.ContentProperty, (object)val27);
	}
}
