using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Xml;
using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;
using Microsoft.Maui.Graphics;
using QFApp.Services.HeCai.mvcs.model.enums.tm_tool;
using QFApp.Services.HeCai.mvcs.model.tm_tool;

namespace QFApp.Services.HeCai.mvcs.view.componts.tm_tool;

[XamlFilePath("mvcs\\view\\componts\\tm_tool\\PickerToolMode.xaml")]
public class PickerToolMode : ContentView
{
	public static readonly BindableProperty ToolModeSelectedIndexProperty = BindableProperty.Create("ToolModeSelectedIndex", typeof(int), typeof(PickerToolMode), (object)(-1), (BindingMode)1);

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ContentView me;

	public int ToolModeSelectedIndex
	{
		get
		{
			return (int)GetValue(ToolModeSelectedIndexProperty);
		}
		set
		{
			SetValue(ToolModeSelectedIndexProperty, (object)value);
		}
	}

	public SelectedInfo<ToolModeEnum>[] ToolModeList { get; } = new SelectedInfo<ToolModeEnum>[3]
	{
		new SelectedInfo<ToolModeEnum>
		{
			Label = "挑码模式",
			Value = ToolModeEnum.挑码
		},
		new SelectedInfo<ToolModeEnum>
		{
			Label = "统计器模式",
			Value = ToolModeEnum.统计器
		},
		new SelectedInfo<ToolModeEnum>
		{
			Label = "筛选模式",
			Value = ToolModeEnum.筛选
		}
	};

	public PickerToolMode()
	{
		InitializeComponent();
	}

	private void Picker_SelectedIndexChanged(object sender, EventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		int selectedIndex = ((Picker)sender).SelectedIndex;
		if (selectedIndex != -1)
		{
			SettingOption.Instance.ToolMode = ToolModeList[selectedIndex].Value;
		}
	}

	private void Instance_PropertyChanged(object? sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "ToolMode")
		{
			reloadIndex();
		}
	}

	private void reloadIndex()
	{
		for (int i = 0; i < ToolModeList.Length; i++)
		{
			if (ToolModeList[i].Value == SettingOption.Instance.ToolMode)
			{
				ToolModeSelectedIndex = i;
				break;
			}
		}
	}

	private void me_Loaded(object sender, EventArgs e)
	{
		reloadIndex();
		((ObservableObject)SettingOption.Instance).PropertyChanged += Instance_PropertyChanged;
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
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Expected Obj, but got Unknown
		//IL_0222: Expected Obj, but got Unknown
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Expected Obj, but got Unknown
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_02aa: Expected Obj, but got Unknown
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Expected Obj, but got Unknown
		//IL_02b4: Expected Obj, but got Unknown
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0319: Expected Obj, but got Unknown
		//IL_0314: Unknown result type (might be due to invalid IL or missing references)
		//IL_031e: Expected Obj, but got Unknown
		//IL_0323: Expected Obj, but got Unknown
		//IL_033c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0341: Unknown result type (might be due to invalid IL or missing references)
		//IL_039d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a5: Expected Obj, but got Unknown
		//IL_03aa: Expected Obj, but got Unknown
		//IL_03aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d3: Expected Obj, but got Unknown
		//IL_03ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0401: Unknown result type (might be due to invalid IL or missing references)
		//IL_0411: Unknown result type (might be due to invalid IL or missing references)
		//IL_0435: Expected Obj, but got Unknown
		//IL_0430: Unknown result type (might be due to invalid IL or missing references)
		//IL_043a: Expected Obj, but got Unknown
		//IL_043f: Expected Obj, but got Unknown
		Label val = new Label();
		ReferenceExtension val2 = new ReferenceExtension();
		BindingExtension val3 = new BindingExtension();
		BindingExtension val4 = new BindingExtension();
		ReferenceExtension val5 = new ReferenceExtension();
		BindingExtension val6 = new BindingExtension();
		Picker val7 = new Picker();
		HorizontalStackLayout val8 = new HorizontalStackLayout();
		PickerToolMode pickerToolMode;
		NameScope val9 = (NameScope)(((object)NameScope.GetNameScope((BindableObject)(object)(pickerToolMode = this))) ?? ((object)new NameScope()));
		NameScope.SetNameScope((BindableObject)(object)pickerToolMode, (INameScope)(object)val9);
		((INameScope)val9).RegisterName("me", (object)pickerToolMode);
		if (((Element)pickerToolMode).StyleId == null)
		{
			((Element)pickerToolMode).StyleId = "me";
		}
		((Element)val8).transientNamescope = (INameScope)(object)val9;
		((Element)val).transientNamescope = (INameScope)(object)val9;
		((Element)val7).transientNamescope = (INameScope)(object)val9;
		me = (ContentView)(object)pickerToolMode;
		((VisualElement)pickerToolMode).Loaded += pickerToolMode.me_Loaded;
		((BindableObject)val8).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.Center);
		((BindableObject)val).SetValue(Label.TextProperty, (object)"工具 » ");
		((BindableObject)val).SetValue(Label.FontSizeProperty, (object)14.0);
		((BindableObject)val).SetValue(Label.TextColorProperty, (object)Colors.White);
		((BindableObject)val).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
		((BindableObject)val).SetValue(Label.VerticalTextAlignmentProperty, (object)(TextAlignment)1);
		((Layout)val8).Children.Add((IView)(object)val);
		((BindableObject)val7).SetValue(Picker.TextColorProperty, (object)Colors.White);
		((BindableObject)val7).SetValue(Picker.FontSizeProperty, (object)14.0);
		((BindableObject)val7).SetValue(Picker.FontAttributesProperty, (object)(FontAttributes)1);
		((BindableObject)val7).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
		((BindableObject)val7).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.Start);
		((BindableObject)val7).SetValue(Picker.HorizontalTextAlignmentProperty, (object)(TextAlignment)0);
		val2.Name = "me";
		XamlServiceProvider val10 = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 4];
		array[0] = val3;
		array[1] = val7;
		array[2] = val8;
		array[3] = pickerToolMode;
		SimpleValueTargetProvider val11 = new SimpleValueTargetProvider(array, (object)typeof(BindingExtension).GetRuntimeProperty("Source"), (INameScope[])(object)new NameScope[5] { val9, val9, val9, val9, val9 }, (object)pickerToolMode);
		object obj = (object)val11;
		val10.Add(typeFromHandle, (object)val11);
		val10.Add(typeof(IReferenceProvider), obj);
		val10.Add(typeof(IRootObjectProvider), obj);
		object source = ((IMarkupExtension)val2).ProvideValue((IServiceProvider)val10);
		val3.Source = source;
		val3.Path = "ToolModeList";
		XamlServiceProvider val12 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val13 = new XmlNamespaceResolver();
		val13.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val13.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val12.Add(typeFromHandle2, (object)new XamlTypeResolver((IXmlNamespaceResolver)val13, typeof(PickerToolMode).Assembly));
		BindingBase val14 = ((IMarkupExtension<BindingBase>)(object)val3).ProvideValue((IServiceProvider)val12);
		((BindableObject)val7).SetBinding(Picker.ItemsSourceProperty, val14);
		val4.Path = "Label";
		XamlServiceProvider val15 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val16 = new XmlNamespaceResolver();
		val16.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val16.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val15.Add(typeFromHandle3, (object)new XamlTypeResolver((IXmlNamespaceResolver)val16, typeof(PickerToolMode).Assembly));
		BindingBase itemDisplayBinding = ((IMarkupExtension<BindingBase>)(object)val4).ProvideValue((IServiceProvider)val15);
		val7.ItemDisplayBinding = itemDisplayBinding;
		val5.Name = "me";
		XamlServiceProvider val17 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 4];
		array2[0] = val6;
		array2[1] = val7;
		array2[2] = val8;
		array2[3] = pickerToolMode;
		SimpleValueTargetProvider val18 = new SimpleValueTargetProvider(array2, (object)typeof(BindingExtension).GetRuntimeProperty("Source"), (INameScope[])(object)new NameScope[5] { val9, val9, val9, val9, val9 }, (object)pickerToolMode);
		object obj2 = (object)val18;
		val17.Add(typeFromHandle4, (object)val18);
		val17.Add(typeof(IReferenceProvider), obj2);
		val17.Add(typeof(IRootObjectProvider), obj2);
		object source2 = ((IMarkupExtension)val5).ProvideValue((IServiceProvider)val17);
		val6.Source = source2;
		val6.Path = "ToolModeSelectedIndex";
		XamlServiceProvider val19 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val20 = new XmlNamespaceResolver();
		val20.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val20.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val19.Add(typeFromHandle5, (object)new XamlTypeResolver((IXmlNamespaceResolver)val20, typeof(PickerToolMode).Assembly));
		BindingBase val21 = ((IMarkupExtension<BindingBase>)(object)val6).ProvideValue((IServiceProvider)val19);
		((BindableObject)val7).SetBinding(Picker.SelectedIndexProperty, val21);
		val7.SelectedIndexChanged += pickerToolMode.Picker_SelectedIndexChanged;
		((Layout)val8).Children.Add((IView)(object)val7);
		((BindableObject)pickerToolMode).SetValue(ContentView.ContentProperty, (object)val8);
	}
}
