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
using QFApp.Services.HeCai.mvcs.controller.tm_tool;
using QFApp.Services.HeCai.mvcs.model.enums.tm_tool;
using QFApp.Services.HeCai.mvcs.model.tm_tool;

namespace QFApp.Services.HeCai.mvcs.view.componts.tm_tool;

[XamlFilePath("mvcs\\view\\componts\\tm_tool\\CategoryView_SaiXuan.xaml")]
public class CategoryView_SaiXuan : ContentView
{
	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ContentView me;

	public CategoryView_SaiXuan()
	{
		InitializeComponent();
	}

	private void TapGestureRecognizer_Tapped(object sender, TappedEventArgs e)
	{
		if (e.Parameter is CategorySelectedInfo categorySelectedInfo)
		{
			categorySelectedInfo.Selected = !categorySelectedInfo.Selected;
			TiaoMaModeController.Instance.ComputeBalls();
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
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Expected Obj, but got Unknown
		//IL_01c0: Expected Obj, but got Unknown
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Expected Obj, but got Unknown
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Expected Obj, but got Unknown
		//IL_0207: Expected Obj, but got Unknown
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_0303: Unknown result type (might be due to invalid IL or missing references)
		//IL_0308: Unknown result type (might be due to invalid IL or missing references)
		//IL_032d: Unknown result type (might be due to invalid IL or missing references)
		//IL_033c: Expected Obj, but got Unknown
		//IL_0355: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_045c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0461: Unknown result type (might be due to invalid IL or missing references)
		//IL_046c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0471: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d1: Expected Obj, but got Unknown
		//IL_04d6: Expected Obj, but got Unknown
		//IL_04d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0509: Unknown result type (might be due to invalid IL or missing references)
		//IL_0513: Expected Obj, but got Unknown
		//IL_050e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0518: Expected Obj, but got Unknown
		//IL_051d: Expected Obj, but got Unknown
		//IL_0580: Unknown result type (might be due to invalid IL or missing references)
		//IL_067e: Unknown result type (might be due to invalid IL or missing references)
		//IL_073b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0740: Unknown result type (might be due to invalid IL or missing references)
		//IL_074b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0750: Unknown result type (might be due to invalid IL or missing references)
		//IL_0760: Unknown result type (might be due to invalid IL or missing references)
		//IL_0770: Unknown result type (might be due to invalid IL or missing references)
		//IL_0780: Unknown result type (might be due to invalid IL or missing references)
		//IL_0790: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b4: Expected Obj, but got Unknown
		//IL_07af: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b9: Expected Obj, but got Unknown
		//IL_07be: Expected Obj, but got Unknown
		//IL_07e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_07fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0855: Unknown result type (might be due to invalid IL or missing references)
		//IL_085a: Unknown result type (might be due to invalid IL or missing references)
		//IL_085d: Expected Obj, but got Unknown
		//IL_0862: Expected Obj, but got Unknown
		//IL_0862: Unknown result type (might be due to invalid IL or missing references)
		//IL_0874: Unknown result type (might be due to invalid IL or missing references)
		//IL_0886: Unknown result type (might be due to invalid IL or missing references)
		//IL_0895: Unknown result type (might be due to invalid IL or missing references)
		//IL_089f: Expected Obj, but got Unknown
		//IL_089a: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a4: Expected Obj, but got Unknown
		//IL_08a9: Expected Obj, but got Unknown
		//IL_08cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_08dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0943: Unknown result type (might be due to invalid IL or missing references)
		//IL_0948: Unknown result type (might be due to invalid IL or missing references)
		//IL_094b: Expected Obj, but got Unknown
		//IL_0950: Expected Obj, but got Unknown
		//IL_0950: Unknown result type (might be due to invalid IL or missing references)
		//IL_0962: Unknown result type (might be due to invalid IL or missing references)
		//IL_0974: Unknown result type (might be due to invalid IL or missing references)
		//IL_0983: Unknown result type (might be due to invalid IL or missing references)
		//IL_098d: Expected Obj, but got Unknown
		//IL_0988: Unknown result type (might be due to invalid IL or missing references)
		//IL_0992: Expected Obj, but got Unknown
		//IL_0997: Expected Obj, but got Unknown
		//IL_09ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ba9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bb9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bbe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bce: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bde: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bfe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c22: Expected Obj, but got Unknown
		//IL_0c1d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c27: Expected Obj, but got Unknown
		//IL_0c2c: Expected Obj, but got Unknown
		//IL_0ca2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d7b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d91: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0db1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dbc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dc1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e23: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e28: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e2b: Expected Obj, but got Unknown
		//IL_0e30: Expected Obj, but got Unknown
		//IL_0e30: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e42: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e54: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e63: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e6d: Expected Obj, but got Unknown
		//IL_0e68: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e72: Expected Obj, but got Unknown
		//IL_0e77: Expected Obj, but got Unknown
		//IL_0ee8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fe6: Unknown result type (might be due to invalid IL or missing references)
		//IL_10a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_10a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_10b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_10b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_10c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_10d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_10e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_10f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_111c: Expected Obj, but got Unknown
		//IL_1117: Unknown result type (might be due to invalid IL or missing references)
		//IL_1121: Expected Obj, but got Unknown
		//IL_1126: Expected Obj, but got Unknown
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
		ToolModeEnum toolModeEnum = ToolModeEnum.筛选;
		BindingExtension val18 = new BindingExtension();
		BindingExtension val19 = new BindingExtension();
		SettingOption instance3 = SettingOption.Instance;
		object obj3 = null;
		BindingExtension val20 = new BindingExtension();
		MultiBinding val21 = new MultiBinding();
		Label val22 = new Label();
		Border val23 = new Border();
		CategoryView_SaiXuan categoryView_SaiXuan;
		NameScope val24 = (NameScope)(((object)NameScope.GetNameScope((BindableObject)(object)(categoryView_SaiXuan = this))) ?? ((object)new NameScope()));
		NameScope.SetNameScope((BindableObject)(object)categoryView_SaiXuan, (INameScope)(object)val24);
		((INameScope)val24).RegisterName("me", (object)categoryView_SaiXuan);
		if (((Element)categoryView_SaiXuan).StyleId == null)
		{
			((Element)categoryView_SaiXuan).StyleId = "me";
		}
		((Element)val23).transientNamescope = (INameScope)(object)val24;
		((Element)val4).transientNamescope = (INameScope)(object)val24;
		((Element)val22).transientNamescope = (INameScope)(object)val24;
		me = (ContentView)(object)categoryView_SaiXuan;
		((BindableObject)categoryView_SaiXuan).SetValue(VisualElement.HeightRequestProperty, (object)34.0);
		val.Key = "MyCategoryBorderStrokeThickness";
		StaticResourceExtension val25 = new StaticResourceExtension
		{
			Key = "MyCategoryBorderStrokeThickness"
		};
		XamlServiceProvider val26 = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array2;
		int num;
		object[] array = (array2 = new object[(num = 0) + 3]);
		array[0] = val2;
		array[1] = val23;
		array[2] = categoryView_SaiXuan;
		SimpleValueTargetProvider val27 = new SimpleValueTargetProvider(array, (object)typeof(BindingExtension).GetRuntimeProperty("Converter"), (INameScope[])(object)new NameScope[4] { val24, val24, val24, val24 }, (object)categoryView_SaiXuan);
		object obj4 = (object)val27;
		val26.Add(typeFromHandle, (object)val27);
		val26.Add(typeof(IReferenceProvider), obj4);
		val26.Add(typeof(IRootObjectProvider), obj4);
		val26.Add(typeof(IXmlLineInfoProvider), (object)new XmlLineInfoProvider((IXmlLineInfo)new XmlLineInfo(13, 13)));
		object converter = val25.ProvideValue((IServiceProvider)val26);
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
		((BindableObject)val23).SetBinding(Border.StrokeThicknessProperty, typedBinding);
		((BindableObject)val23).SetValue(Border.StrokeShapeProperty, (object)new RoundRectangle
		{
			CornerRadius = new CornerRadius(5.0, 5.0, 5.0, 5.0)
		});
		((BindableObject)val23).SetValue(View.MarginProperty, (object)new Thickness(1.0, 2.0));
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
		((View)val23).GestureRecognizers.Add((IGestureRecognizer)(object)val4);
		val5.Key = "MyCategoryBorderStrokeColorMultiConverter";
		StaticResourceExtension val28 = new StaticResourceExtension
		{
			Key = "MyCategoryBorderStrokeColorMultiConverter"
		};
		XamlServiceProvider val29 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IProvideValueTarget);
		object[] array4;
		int num2;
		object[] array3 = (array4 = new object[(num2 = 0) + 3]);
		array3[0] = val9;
		array3[1] = val23;
		array3[2] = categoryView_SaiXuan;
		SimpleValueTargetProvider val30 = new SimpleValueTargetProvider(array3, (object)typeof(MultiBinding).GetRuntimeProperty("Converter"), (INameScope[])(object)new NameScope[4] { val24, val24, val24, val24 }, (object)categoryView_SaiXuan);
		object obj5 = (object)val30;
		val29.Add(typeFromHandle2, (object)val30);
		val29.Add(typeof(IReferenceProvider), obj5);
		val29.Add(typeof(IRootObjectProvider), obj5);
		val29.Add(typeof(IXmlLineInfoProvider), (object)new XmlLineInfoProvider((IXmlLineInfo)new XmlLineInfo(19, 27)));
		object converter2 = val28.ProvideValue((IServiceProvider)val29);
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
		XamlServiceProvider val31 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val32 = new XmlNamespaceResolver();
		val32.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val32.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val32.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val32.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
		val32.Add("tmToolEnums", "clr-namespace:QFApp.Services.HeCai.mvcs.model.enums.tm_tool");
		val31.Add(typeFromHandle3, (object)new XamlTypeResolver((IXmlNamespaceResolver)val32, typeof(CategoryView_SaiXuan).Assembly));
		BindingBase item = ((IMarkupExtension<BindingBase>)(object)val8).ProvideValue((IServiceProvider)val31);
		val9.Bindings.Add(item);
		((BindableObject)val23).SetBinding(Border.StrokeProperty, (BindingBase)(object)val9);
		val10.Key = "MyCategoryBorderStrokeColorMultiConverter";
		StaticResourceExtension val33 = new StaticResourceExtension
		{
			Key = "MyCategoryBorderStrokeColorMultiConverter"
		};
		XamlServiceProvider val34 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IProvideValueTarget);
		object[] array6;
		int num3;
		object[] array5 = (array6 = new object[(num3 = 0) + 3]);
		array5[0] = val15;
		array5[1] = val23;
		array5[2] = categoryView_SaiXuan;
		SimpleValueTargetProvider val35 = new SimpleValueTargetProvider(array5, (object)typeof(MultiBinding).GetRuntimeProperty("Converter"), (INameScope[])(object)new NameScope[4] { val24, val24, val24, val24 }, (object)categoryView_SaiXuan);
		object obj6 = (object)val35;
		val34.Add(typeFromHandle4, (object)val35);
		val34.Add(typeof(IReferenceProvider), obj6);
		val34.Add(typeof(IRootObjectProvider), obj6);
		val34.Add(typeof(IXmlLineInfoProvider), (object)new XmlLineInfoProvider((IXmlLineInfo)new XmlLineInfo(26, 27)));
		object converter3 = val33.ProvideValue((IServiceProvider)val34);
		val15.Converter = (IMultiValueConverter)converter3;
		val12.Path = "Selected";
		val11.Key = "InvertedBoolConverter";
		StaticResourceExtension val36 = new StaticResourceExtension
		{
			Key = "InvertedBoolConverter"
		};
		XamlServiceProvider val37 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IProvideValueTarget);
		object[] array8;
		int num4;
		object[] array7 = (array8 = new object[(num4 = 0) + 4]);
		array7[0] = val12;
		array7[1] = val15;
		array7[2] = val23;
		array7[3] = categoryView_SaiXuan;
		SimpleValueTargetProvider val38 = new SimpleValueTargetProvider(array7, (object)typeof(BindingExtension).GetRuntimeProperty("Converter"), (INameScope[])(object)new NameScope[5] { val24, val24, val24, val24, val24 }, (object)categoryView_SaiXuan);
		object obj7 = (object)val38;
		val37.Add(typeFromHandle5, (object)val38);
		val37.Add(typeof(IReferenceProvider), obj7);
		val37.Add(typeof(IRootObjectProvider), obj7);
		val37.Add(typeof(IXmlLineInfoProvider), (object)new XmlLineInfoProvider((IXmlLineInfo)new XmlLineInfo(27, 42)));
		object converter4 = val36.ProvideValue((IServiceProvider)val37);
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
		XamlServiceProvider val39 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val40 = new XmlNamespaceResolver();
		val40.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val40.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val40.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val40.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
		val40.Add("tmToolEnums", "clr-namespace:QFApp.Services.HeCai.mvcs.model.enums.tm_tool");
		val39.Add(typeFromHandle6, (object)new XamlTypeResolver((IXmlNamespaceResolver)val40, typeof(CategoryView_SaiXuan).Assembly));
		BindingBase item2 = ((IMarkupExtension<BindingBase>)(object)val14).ProvideValue((IServiceProvider)val39);
		val15.Bindings.Add(item2);
		((BindableObject)val23).SetBinding(VisualElement.BackgroundProperty, (BindingBase)(object)val15);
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
		StaticResourceExtension val41 = new StaticResourceExtension
		{
			Key = "MyCategoryLabelColorMultiConverter"
		};
		XamlServiceProvider val42 = new XamlServiceProvider();
		Type? typeFromHandle7 = typeof(IProvideValueTarget);
		object[] array10;
		int num5;
		object[] array9 = (array10 = new object[(num5 = 0) + 4]);
		array9[0] = val21;
		array9[1] = val22;
		array9[2] = val23;
		array9[3] = categoryView_SaiXuan;
		SimpleValueTargetProvider val43 = new SimpleValueTargetProvider(array9, (object)typeof(MultiBinding).GetRuntimeProperty("Converter"), (INameScope[])(object)new NameScope[5] { val24, val24, val24, val24, val24 }, (object)categoryView_SaiXuan);
		object obj8 = (object)val43;
		val42.Add(typeFromHandle7, (object)val43);
		val42.Add(typeof(IReferenceProvider), obj8);
		val42.Add(typeof(IRootObjectProvider), obj8);
		val42.Add(typeof(IXmlLineInfoProvider), (object)new XmlLineInfoProvider((IXmlLineInfo)new XmlLineInfo(35, 31)));
		object converter5 = val41.ProvideValue((IServiceProvider)val42);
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
		XamlServiceProvider val44 = new XamlServiceProvider();
		Type? typeFromHandle8 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val45 = new XmlNamespaceResolver();
		val45.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val45.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val45.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val45.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
		val45.Add("tmToolEnums", "clr-namespace:QFApp.Services.HeCai.mvcs.model.enums.tm_tool");
		val44.Add(typeFromHandle8, (object)new XamlTypeResolver((IXmlNamespaceResolver)val45, typeof(CategoryView_SaiXuan).Assembly));
		BindingBase item3 = ((IMarkupExtension<BindingBase>)(object)val20).ProvideValue((IServiceProvider)val44);
		val21.Bindings.Add(item3);
		((BindableObject)val22).SetBinding(Label.TextColorProperty, (BindingBase)(object)val21);
		((BindableObject)val23).SetValue(Border.ContentProperty, (object)val22);
		((BindableObject)categoryView_SaiXuan).SetValue(ContentView.ContentProperty, (object)val23);
	}
}
