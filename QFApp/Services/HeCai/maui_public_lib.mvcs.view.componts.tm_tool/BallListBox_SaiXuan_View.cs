using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Xml;
using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;
using QFApp.Services.HeCai.mvcs.controller.tm_tool;
using QFApp.Services.HeCai.mvcs.model.enums.tm_tool;
using QFApp.Services.HeCai.mvcs.model.tm_tool;

namespace QFApp.Services.HeCai.mvcs.view.componts.tm_tool;

[XamlFilePath("mvcs\\view\\componts\\tm_tool\\BallListBox_SaiXuan_View.xaml")]
public class BallListBox_SaiXuan_View : ContentView
{
	[CompilerGenerated]
	internal sealed class _003CInitializeComponent_003E_anonXamlCDataTemplate_3
	{
		internal object[] parentValues;

		internal BallListBox_SaiXuan_View root;

		internal NameScope _scope0;

		internal NameScope _scope1;

		internal NameScope _scope2;

		internal NameScope _scope3;

		internal NameScope _scope4;

		internal NameScope _scope5;

		internal NameScope _scope6;

		internal NameScope _scope7;

		internal NameScope _scope8;

		internal NameScope _scope9;

		internal NameScope _scope10;

		internal NameScope _scope11;

		internal NameScope _scope12;

		internal NameScope _scope13;

		internal NameScope _scope14;

		internal object LoadDataTemplate()
		{
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Expected Obj, but got Unknown
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Expected Obj, but got Unknown
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Expected Obj, but got Unknown
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Expected Obj, but got Unknown
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Expected Obj, but got Unknown
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Expected Obj, but got Unknown
			//IL_0132: Expected Obj, but got Unknown
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_0195: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c9: Expected Obj, but got Unknown
			//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ce: Expected Obj, but got Unknown
			//IL_01d3: Expected Obj, but got Unknown
			//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_020a: Unknown result type (might be due to invalid IL or missing references)
			//IL_021a: Unknown result type (might be due to invalid IL or missing references)
			//IL_022a: Unknown result type (might be due to invalid IL or missing references)
			//IL_023a: Unknown result type (might be due to invalid IL or missing references)
			//IL_025e: Expected Obj, but got Unknown
			//IL_0259: Unknown result type (might be due to invalid IL or missing references)
			//IL_0263: Expected Obj, but got Unknown
			//IL_0268: Expected Obj, but got Unknown
			NameScope val = _scope0;
			NameScope val2 = _scope1;
			NameScope val3 = _scope2;
			NameScope val4 = _scope3;
			NameScope val5 = _scope4;
			NameScope val6 = _scope5;
			NameScope val7 = _scope6;
			NameScope val8 = _scope7;
			NameScope val9 = _scope8;
			NameScope val10 = _scope9;
			NameScope val11 = _scope10;
			NameScope val12 = _scope11;
			NameScope val13 = _scope12;
			NameScope val14 = _scope13;
			NameScope val15 = _scope14;
			BindingExtension val16 = new BindingExtension();
			BindingExtension val17 = new BindingExtension();
			BindingExtension val18 = new BindingExtension();
			Ball_SaiXuan_View ball_SaiXuan_View = new Ball_SaiXuan_View();
			NameScope val19 = new NameScope();
			NameScope.SetNameScope((BindableObject)(object)ball_SaiXuan_View, (INameScope)(object)val19);
			val16.Path = "Col";
			XamlServiceProvider val20 = new XamlServiceProvider();
			Type? typeFromHandle = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val21 = new XmlNamespaceResolver();
			val21.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val21.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val21.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
			val21.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			val21.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
			val20.Add(typeFromHandle, (object)new XamlTypeResolver((IXmlNamespaceResolver)val21, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_3).Assembly));
			BindingBase val22 = ((IMarkupExtension<BindingBase>)(object)val16).ProvideValue((IServiceProvider)val20);
			((BindableObject)ball_SaiXuan_View).SetBinding(Grid.ColumnProperty, val22);
			val17.Path = "Row";
			XamlServiceProvider val23 = new XamlServiceProvider();
			Type? typeFromHandle2 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val24 = new XmlNamespaceResolver();
			val24.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val24.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val24.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
			val24.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			val24.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
			val23.Add(typeFromHandle2, (object)new XamlTypeResolver((IXmlNamespaceResolver)val24, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_3).Assembly));
			BindingBase val25 = ((IMarkupExtension<BindingBase>)(object)val17).ProvideValue((IServiceProvider)val23);
			((BindableObject)ball_SaiXuan_View).SetBinding(Grid.RowProperty, val25);
			XamlServiceProvider val26 = new XamlServiceProvider();
			Type? typeFromHandle3 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val27 = new XmlNamespaceResolver();
			val27.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val27.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val27.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
			val27.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			val27.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
			val26.Add(typeFromHandle3, (object)new XamlTypeResolver((IXmlNamespaceResolver)val27, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_3).Assembly));
			BindingBase val28 = ((IMarkupExtension<BindingBase>)(object)val18).ProvideValue((IServiceProvider)val26);
			((BindableObject)ball_SaiXuan_View).SetBinding(Ball_SaiXuan_View.BallModelProperty, val28);
			return ball_SaiXuan_View;
		}
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ContentView me;

	public RowDefinitionCollection RowDefinitions { get; } = new RowDefinitionCollection();

	public BallListBox_SaiXuan_View()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		InitializeComponent();
	}

	private void me_Loaded(object sender, EventArgs e)
	{
		resetRows();
		((ObservableObject)SettingOption.Instance).PropertyChanged += Instance_PropertyChanged;
	}

	private void me_Unloaded(object sender, EventArgs e)
	{
		((ObservableObject)SettingOption.Instance).PropertyChanged -= Instance_PropertyChanged;
	}

	private void Instance_PropertyChanged(object? sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "NumMode")
		{
			resetRows();
		}
	}

	private void resetRows()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected Obj, but got Unknown
		((DefinitionCollection<RowDefinition>)(object)RowDefinitions).Clear();
		int num = 49;
		switch (SettingOption.Instance.NumMode)
		{
		case ToolNumModeEnum._49码:
			num = 49;
			break;
		case ToolNumModeEnum._61码:
			num = 61;
			break;
		}
		int num2 = (int)Math.Ceiling((double)num / 7.0);
		for (int i = 0; i < num2; i++)
		{
			((DefinitionCollection<RowDefinition>)(object)RowDefinitions).Add(new RowDefinition
			{
				Height = GridLength.Star
			});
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
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected Obj, but got Unknown
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected Obj, but got Unknown
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected Obj, but got Unknown
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Expected Obj, but got Unknown
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Expected Obj, but got Unknown
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Expected Obj, but got Unknown
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Expected Obj, but got Unknown
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Expected Obj, but got Unknown
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Expected Obj, but got Unknown
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Expected Obj, but got Unknown
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Expected Obj, but got Unknown
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Expected Obj, but got Unknown
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Expected Obj, but got Unknown
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Expected Obj, but got Unknown
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Expected Obj, but got Unknown
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Expected Obj, but got Unknown
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Expected Obj, but got Unknown
		//IL_01c7: Expected Obj, but got Unknown
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Expected Obj, but got Unknown
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Expected Obj, but got Unknown
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Expected Obj, but got Unknown
		//IL_0289: Expected Obj, but got Unknown
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0301: Unknown result type (might be due to invalid IL or missing references)
		//IL_0325: Expected Obj, but got Unknown
		//IL_0320: Unknown result type (might be due to invalid IL or missing references)
		//IL_032a: Expected Obj, but got Unknown
		//IL_032f: Expected Obj, but got Unknown
		ReferenceExtension val = new ReferenceExtension();
		BindingExtension val2 = new BindingExtension();
		BallManager instance = BallManager.Instance;
		BindingExtension val3 = new BindingExtension();
		DataTemplate val4 = new DataTemplate();
		Grid val5 = new Grid();
		BallListBox_SaiXuan_View ballListBox_SaiXuan_View;
		NameScope val6 = (NameScope)(((object)NameScope.GetNameScope((BindableObject)(object)(ballListBox_SaiXuan_View = this))) ?? ((object)new NameScope()));
		NameScope.SetNameScope((BindableObject)(object)ballListBox_SaiXuan_View, (INameScope)(object)val6);
		((INameScope)val6).RegisterName("me", (object)ballListBox_SaiXuan_View);
		if (((Element)ballListBox_SaiXuan_View).StyleId == null)
		{
			((Element)ballListBox_SaiXuan_View).StyleId = "me";
		}
		((Element)val5).transientNamescope = (INameScope)(object)val6;
		me = (ContentView)(object)ballListBox_SaiXuan_View;
		((VisualElement)ballListBox_SaiXuan_View).Loaded += ballListBox_SaiXuan_View.me_Loaded;
		((VisualElement)ballListBox_SaiXuan_View).Unloaded += ballListBox_SaiXuan_View.me_Unloaded;
		((BindableObject)val5).SetValue(Grid.ColumnDefinitionsProperty, (object)new ColumnDefinitionCollection(new ColumnDefinition[12]
		{
			new ColumnDefinition(GridLength.Star),
			new ColumnDefinition(GridLength.Star),
			new ColumnDefinition(GridLength.Star),
			new ColumnDefinition(GridLength.Star),
			new ColumnDefinition(GridLength.Star),
			new ColumnDefinition(GridLength.Star),
			new ColumnDefinition(GridLength.Star),
			new ColumnDefinition(GridLength.Star),
			new ColumnDefinition(GridLength.Star),
			new ColumnDefinition(GridLength.Star),
			new ColumnDefinition(GridLength.Star),
			new ColumnDefinition(GridLength.Star)
		}));
		val.Name = "me";
		XamlServiceProvider val7 = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 3];
		array[0] = val2;
		array[1] = val5;
		array[2] = ballListBox_SaiXuan_View;
		SimpleValueTargetProvider val8 = new SimpleValueTargetProvider(array, (object)typeof(BindingExtension).GetRuntimeProperty("Source"), (INameScope[])(object)new NameScope[4] { val6, val6, val6, val6 }, (object)ballListBox_SaiXuan_View);
		object obj = (object)val8;
		val7.Add(typeFromHandle, (object)val8);
		val7.Add(typeof(IReferenceProvider), obj);
		val7.Add(typeof(IRootObjectProvider), obj);
		object source = ((IMarkupExtension)val).ProvideValue((IServiceProvider)val7);
		val2.Source = source;
		val2.Path = "RowDefinitions";
		XamlServiceProvider val9 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val10 = new XmlNamespaceResolver();
		val10.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val10.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val10.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
		val10.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val10.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
		val9.Add(typeFromHandle2, (object)new XamlTypeResolver((IXmlNamespaceResolver)val10, typeof(BallListBox_SaiXuan_View).Assembly));
		BindingBase val11 = ((IMarkupExtension<BindingBase>)(object)val2).ProvideValue((IServiceProvider)val9);
		((BindableObject)val5).SetBinding(Grid.RowDefinitionsProperty, val11);
		val3.Source = instance;
		val3.Path = "BallList";
		XamlServiceProvider val12 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val13 = new XmlNamespaceResolver();
		val13.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val13.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val13.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
		val13.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val13.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
		val12.Add(typeFromHandle3, (object)new XamlTypeResolver((IXmlNamespaceResolver)val13, typeof(BallListBox_SaiXuan_View).Assembly));
		BindingBase val14 = ((IMarkupExtension<BindingBase>)(object)val3).ProvideValue((IServiceProvider)val12);
		((BindableObject)val5).SetBinding(BindableLayout.ItemsSourceProperty, val14);
		NameScope _scope0 = val6;
		NameScope _scope1 = val6;
		NameScope _scope2 = val6;
		NameScope _scope3 = val6;
		NameScope _scope4 = val6;
		NameScope _scope5 = val6;
		NameScope _scope6 = val6;
		NameScope _scope7 = val6;
		NameScope _scope8 = val6;
		NameScope _scope9 = val6;
		NameScope _scope10 = val6;
		NameScope _scope11 = val6;
		NameScope _scope12 = val6;
		NameScope _scope13 = val6;
		NameScope _scope14 = val6;
		object[] array2 = new object[0 + 3];
		array2[0] = val4;
		array2[1] = val5;
		array2[2] = ballListBox_SaiXuan_View;
		object[] parentValues = array2;
		BallListBox_SaiXuan_View root = ballListBox_SaiXuan_View;
		((ElementTemplate)val4).LoadTemplate = () =>
		{
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Expected Obj, but got Unknown
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Expected Obj, but got Unknown
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Expected Obj, but got Unknown
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Expected Obj, but got Unknown
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Expected Obj, but got Unknown
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Expected Obj, but got Unknown
			//IL_0132: Expected Obj, but got Unknown
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_0195: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c9: Expected Obj, but got Unknown
			//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ce: Expected Obj, but got Unknown
			//IL_01d3: Expected Obj, but got Unknown
			//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_020a: Unknown result type (might be due to invalid IL or missing references)
			//IL_021a: Unknown result type (might be due to invalid IL or missing references)
			//IL_022a: Unknown result type (might be due to invalid IL or missing references)
			//IL_023a: Unknown result type (might be due to invalid IL or missing references)
			//IL_025e: Expected Obj, but got Unknown
			//IL_0259: Unknown result type (might be due to invalid IL or missing references)
			//IL_0263: Expected Obj, but got Unknown
			//IL_0268: Expected Obj, but got Unknown
			NameScope val15 = _scope0;
			NameScope val16 = _scope1;
			NameScope val17 = _scope2;
			NameScope val18 = _scope3;
			NameScope val19 = _scope4;
			NameScope val20 = _scope5;
			NameScope val21 = _scope6;
			NameScope val22 = _scope7;
			NameScope val23 = _scope8;
			NameScope val24 = _scope9;
			NameScope val25 = _scope10;
			NameScope val26 = _scope11;
			NameScope val27 = _scope12;
			NameScope val28 = _scope13;
			NameScope val29 = _scope14;
			BindingExtension val30 = new BindingExtension();
			BindingExtension val31 = new BindingExtension();
			BindingExtension val32 = new BindingExtension();
			Ball_SaiXuan_View ball_SaiXuan_View = new Ball_SaiXuan_View();
			NameScope val33 = new NameScope();
			NameScope.SetNameScope((BindableObject)(object)ball_SaiXuan_View, (INameScope)(object)val33);
			val30.Path = "Col";
			XamlServiceProvider val34 = new XamlServiceProvider();
			Type? typeFromHandle4 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val35 = new XmlNamespaceResolver();
			val35.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val35.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val35.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
			val35.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			val35.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
			val34.Add(typeFromHandle4, (object)new XamlTypeResolver((IXmlNamespaceResolver)val35, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_3).Assembly));
			BindingBase val36 = ((IMarkupExtension<BindingBase>)(object)val30).ProvideValue((IServiceProvider)val34);
			((BindableObject)ball_SaiXuan_View).SetBinding(Grid.ColumnProperty, val36);
			val31.Path = "Row";
			XamlServiceProvider val37 = new XamlServiceProvider();
			Type? typeFromHandle5 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val38 = new XmlNamespaceResolver();
			val38.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val38.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val38.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
			val38.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			val38.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
			val37.Add(typeFromHandle5, (object)new XamlTypeResolver((IXmlNamespaceResolver)val38, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_3).Assembly));
			BindingBase val39 = ((IMarkupExtension<BindingBase>)(object)val31).ProvideValue((IServiceProvider)val37);
			((BindableObject)ball_SaiXuan_View).SetBinding(Grid.RowProperty, val39);
			XamlServiceProvider val40 = new XamlServiceProvider();
			Type? typeFromHandle6 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val41 = new XmlNamespaceResolver();
			val41.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val41.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val41.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
			val41.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			val41.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
			val40.Add(typeFromHandle6, (object)new XamlTypeResolver((IXmlNamespaceResolver)val41, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_3).Assembly));
			BindingBase val42 = ((IMarkupExtension<BindingBase>)(object)val32).ProvideValue((IServiceProvider)val40);
			((BindableObject)ball_SaiXuan_View).SetBinding(Ball_SaiXuan_View.BallModelProperty, val42);
			return ball_SaiXuan_View;
		};
		((BindableObject)val5).SetValue(BindableLayout.ItemTemplateProperty, (object)val4);
		((BindableObject)ballListBox_SaiXuan_View).SetValue(ContentView.ContentProperty, (object)val5);
	}
}
