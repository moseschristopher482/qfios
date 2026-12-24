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

[XamlFilePath("mvcs\\view\\componts\\tm_tool\\PickerToolNumMode.xaml")]
public class PickerToolNumMode : ContentView
{
	public static readonly BindableProperty SelectedIndexProperty = BindableProperty.Create("SelectedIndex", typeof(int), typeof(PickerToolNumMode), (object)(-1), (BindingMode)1);

	public static readonly BindableProperty SelectedLabelProperty = BindableProperty.Create("SelectedLabel", typeof(string), typeof(PickerToolNumMode), (object)string.Empty, (BindingMode)1);

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ContentView me;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Picker picker;

	public int SelectedIndex
	{
		get
		{
			return (int)GetValue(SelectedIndexProperty);
		}
		set
		{
			SetValue(SelectedIndexProperty, (object)value);
		}
	}

	public string SelectedLabel
	{
		get
		{
			return (string)GetValue(SelectedLabelProperty);
		}
		set
		{
			SetValue(SelectedLabelProperty, (object)value);
		}
	}

	public SelectedInfo<ToolNumModeEnum>[] ModeList { get; } = new SelectedInfo<ToolNumModeEnum>[2]
	{
		new SelectedInfo<ToolNumModeEnum>
		{
			Label = "49码",
			Value = ToolNumModeEnum._49码
		},
		new SelectedInfo<ToolNumModeEnum>
		{
			Label = "61码",
			Value = ToolNumModeEnum._61码
		}
	};

	public PickerToolNumMode()
	{
		InitializeComponent();
	}

	private void Picker_SelectedIndexChanged(object sender, EventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		int selectedIndex = ((Picker)sender).SelectedIndex;
		if (selectedIndex != -1)
		{
			SettingOption.Instance.NumMode = ModeList[selectedIndex].Value;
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
		for (int i = 0; i < ModeList.Length; i++)
		{
			if (ModeList[i].Value == SettingOption.Instance.NumMode)
			{
				SelectedIndex = i;
				SelectedLabel = ModeList[i].Label;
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
	[MemberNotNull("picker")]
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
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Expected Obj, but got Unknown
		//IL_014c: Expected Obj, but got Unknown
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Expected Obj, but got Unknown
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_030c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0311: Unknown result type (might be due to invalid IL or missing references)
		//IL_0314: Expected Obj, but got Unknown
		//IL_0319: Expected Obj, but got Unknown
		//IL_0319: Unknown result type (might be due to invalid IL or missing references)
		//IL_032b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0342: Expected Obj, but got Unknown
		//IL_0358: Unknown result type (might be due to invalid IL or missing references)
		//IL_035d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0368: Unknown result type (might be due to invalid IL or missing references)
		//IL_036d: Unknown result type (might be due to invalid IL or missing references)
		//IL_037d: Unknown result type (might be due to invalid IL or missing references)
		//IL_038d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b1: Expected Obj, but got Unknown
		//IL_03ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b6: Expected Obj, but got Unknown
		//IL_03bb: Expected Obj, but got Unknown
		//IL_03d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03de: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_040e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0432: Expected Obj, but got Unknown
		//IL_042d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0437: Expected Obj, but got Unknown
		//IL_043c: Expected Obj, but got Unknown
		//IL_0455: Unknown result type (might be due to invalid IL or missing references)
		//IL_045a: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04be: Expected Obj, but got Unknown
		//IL_04c3: Expected Obj, but got Unknown
		//IL_04c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ec: Expected Obj, but got Unknown
		//IL_0505: Unknown result type (might be due to invalid IL or missing references)
		//IL_050a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0515: Unknown result type (might be due to invalid IL or missing references)
		//IL_051a: Unknown result type (might be due to invalid IL or missing references)
		//IL_052a: Unknown result type (might be due to invalid IL or missing references)
		//IL_053a: Unknown result type (might be due to invalid IL or missing references)
		//IL_055e: Expected Obj, but got Unknown
		//IL_0559: Unknown result type (might be due to invalid IL or missing references)
		//IL_0563: Expected Obj, but got Unknown
		//IL_0568: Expected Obj, but got Unknown
		ReferenceExtension val = new ReferenceExtension();
		Label val2 = new Label();
		ReferenceExtension val3 = new ReferenceExtension();
		BindingExtension val4 = new BindingExtension();
		BindingExtension val5 = new BindingExtension();
		ReferenceExtension val6 = new ReferenceExtension();
		BindingExtension val7 = new BindingExtension();
		Picker val8 = new Picker();
		HorizontalStackLayout val9 = new HorizontalStackLayout();
		PickerToolNumMode pickerToolNumMode;
		NameScope val10 = (NameScope)(((object)NameScope.GetNameScope((BindableObject)(object)(pickerToolNumMode = this))) ?? ((object)new NameScope()));
		NameScope.SetNameScope((BindableObject)(object)pickerToolNumMode, (INameScope)(object)val10);
		((INameScope)val10).RegisterName("me", (object)pickerToolNumMode);
		if (((Element)pickerToolNumMode).StyleId == null)
		{
			((Element)pickerToolNumMode).StyleId = "me";
		}
		((Element)val9).transientNamescope = (INameScope)(object)val10;
		((Element)val2).transientNamescope = (INameScope)(object)val10;
		((Element)val8).transientNamescope = (INameScope)(object)val10;
		((INameScope)val10).RegisterName("picker", (object)val8);
		if (((Element)val8).StyleId == null)
		{
			((Element)val8).StyleId = "picker";
		}
		me = (ContentView)(object)pickerToolNumMode;
		picker = val8;
		((VisualElement)pickerToolNumMode).Loaded += pickerToolNumMode.me_Loaded;
		((BindableObject)val9).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.Center);
		val.Name = "me";
		XamlServiceProvider val11 = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 2];
		array[0] = val9;
		array[1] = pickerToolNumMode;
		SimpleValueTargetProvider val12 = new SimpleValueTargetProvider(array, (object)BindableObject.BindingContextProperty, (INameScope[])(object)new NameScope[3] { val10, val10, val10 }, (object)pickerToolNumMode);
		object obj = (object)val12;
		val11.Add(typeFromHandle, (object)val12);
		val11.Add(typeof(IReferenceProvider), obj);
		val11.Add(typeof(IRootObjectProvider), obj);
		object obj2 = ((IMarkupExtension)val).ProvideValue((IServiceProvider)val11);
		((BindableObject)val9).SetValue(BindableObject.BindingContextProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? obj2 : obj2);
		((BindableObject)val2).SetValue(Label.TextProperty, (object)"球数 » ");
		((BindableObject)val2).SetValue(Label.FontSizeProperty, (object)12.0);
		((BindableObject)val2).SetValue(Label.TextColorProperty, (object)Colors.White);
		((BindableObject)val2).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
		((BindableObject)val2).SetValue(Label.VerticalTextAlignmentProperty, (object)(TextAlignment)1);
		((Layout)val9).Children.Add((IView)(object)val2);
		((BindableObject)val8).SetValue(Picker.TextColorProperty, (object)Colors.White);
		((BindableObject)val8).SetValue(Picker.FontSizeProperty, (object)12.0);
		((BindableObject)val8).SetValue(Picker.FontAttributesProperty, (object)(FontAttributes)0);
		((BindableObject)val8).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
		((BindableObject)val8).SetValue(Picker.VerticalTextAlignmentProperty, (object)(TextAlignment)1);
		((BindableObject)val8).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.Start);
		((BindableObject)val8).SetValue(Picker.HorizontalTextAlignmentProperty, (object)(TextAlignment)0);
		val3.Name = "me";
		XamlServiceProvider val13 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 4];
		array2[0] = val4;
		array2[1] = val8;
		array2[2] = val9;
		array2[3] = pickerToolNumMode;
		SimpleValueTargetProvider val14 = new SimpleValueTargetProvider(array2, (object)typeof(BindingExtension).GetRuntimeProperty("Source"), (INameScope[])(object)new NameScope[5] { val10, val10, val10, val10, val10 }, (object)pickerToolNumMode);
		object obj3 = (object)val14;
		val13.Add(typeFromHandle2, (object)val14);
		val13.Add(typeof(IReferenceProvider), obj3);
		val13.Add(typeof(IRootObjectProvider), obj3);
		object source = ((IMarkupExtension)val3).ProvideValue((IServiceProvider)val13);
		val4.Source = source;
		val4.Path = "ModeList";
		XamlServiceProvider val15 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val16 = new XmlNamespaceResolver();
		val16.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val16.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val16.Add("picker", "clr-namespace:Syncfusion.Maui.Toolkit.Picker;assembly=Syncfusion.Maui.Toolkit");
		val15.Add(typeFromHandle3, (object)new XamlTypeResolver((IXmlNamespaceResolver)val16, typeof(PickerToolNumMode).Assembly));
		BindingBase val17 = ((IMarkupExtension<BindingBase>)(object)val4).ProvideValue((IServiceProvider)val15);
		((BindableObject)val8).SetBinding(Picker.ItemsSourceProperty, val17);
		val5.Path = "Label";
		XamlServiceProvider val18 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val19 = new XmlNamespaceResolver();
		val19.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val19.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val19.Add("picker", "clr-namespace:Syncfusion.Maui.Toolkit.Picker;assembly=Syncfusion.Maui.Toolkit");
		val18.Add(typeFromHandle4, (object)new XamlTypeResolver((IXmlNamespaceResolver)val19, typeof(PickerToolNumMode).Assembly));
		BindingBase itemDisplayBinding = ((IMarkupExtension<BindingBase>)(object)val5).ProvideValue((IServiceProvider)val18);
		val8.ItemDisplayBinding = itemDisplayBinding;
		val6.Name = "me";
		XamlServiceProvider val20 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 4];
		array3[0] = val7;
		array3[1] = val8;
		array3[2] = val9;
		array3[3] = pickerToolNumMode;
		SimpleValueTargetProvider val21 = new SimpleValueTargetProvider(array3, (object)typeof(BindingExtension).GetRuntimeProperty("Source"), (INameScope[])(object)new NameScope[5] { val10, val10, val10, val10, val10 }, (object)pickerToolNumMode);
		object obj4 = (object)val21;
		val20.Add(typeFromHandle5, (object)val21);
		val20.Add(typeof(IReferenceProvider), obj4);
		val20.Add(typeof(IRootObjectProvider), obj4);
		object source2 = ((IMarkupExtension)val6).ProvideValue((IServiceProvider)val20);
		val7.Source = source2;
		val7.Path = "SelectedIndex";
		XamlServiceProvider val22 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val23 = new XmlNamespaceResolver();
		val23.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val23.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val23.Add("picker", "clr-namespace:Syncfusion.Maui.Toolkit.Picker;assembly=Syncfusion.Maui.Toolkit");
		val22.Add(typeFromHandle6, (object)new XamlTypeResolver((IXmlNamespaceResolver)val23, typeof(PickerToolNumMode).Assembly));
		BindingBase val24 = ((IMarkupExtension<BindingBase>)(object)val7).ProvideValue((IServiceProvider)val22);
		((BindableObject)val8).SetBinding(Picker.SelectedIndexProperty, val24);
		val8.SelectedIndexChanged += pickerToolNumMode.Picker_SelectedIndexChanged;
		((Layout)val9).Children.Add((IView)(object)val8);
		((BindableObject)pickerToolNumMode).SetValue(ContentView.ContentProperty, (object)val9);
	}
}
