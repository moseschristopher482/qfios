using System;
using System.CodeDom.Compiler;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Xml;
using CommunityToolkit.Maui.Layouts;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;
using QFApp.Services.HeCai.mvcs.model.tm_tool;

namespace QFApp.Services.HeCai.mvcs.view.componts.tm_tool;

[XamlFilePath("mvcs\\view\\componts\\tm_tool\\TopZodiacButtonGroup_SaiXuan_View.xaml")]
public class TopZodiacButtonGroup_SaiXuan_View : ContentView
{
	[CompilerGenerated]
	internal sealed class _003CInitializeComponent_003E_anonXamlCDataTemplate_15
	{
		internal object[] parentValues;

		internal TopZodiacButtonGroup_SaiXuan_View root;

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

		internal object LoadDataTemplate()
		{
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Expected Obj, but got Unknown
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Expected Obj, but got Unknown
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Expected Obj, but got Unknown
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Expected Obj, but got Unknown
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Expected Obj, but got Unknown
			//IL_010f: Expected Obj, but got Unknown
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Expected Obj, but got Unknown
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_0173: Expected Obj, but got Unknown
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0178: Expected Obj, but got Unknown
			//IL_017d: Expected Obj, but got Unknown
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
			BindingExtension val14 = new BindingExtension();
			OnIdiomExtension val15 = new OnIdiomExtension();
			ZodiacView_SaiXuan zodiacView_SaiXuan = new ZodiacView_SaiXuan();
			NameScope val16 = new NameScope();
			NameScope.SetNameScope((BindableObject)(object)zodiacView_SaiXuan, (INameScope)(object)val16);
			XamlServiceProvider val17 = new XamlServiceProvider();
			Type? typeFromHandle = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val18 = new XmlNamespaceResolver();
			val18.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val18.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val18.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			val18.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
			val18.Add("tmToolComponts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
			val17.Add(typeFromHandle, (object)new XamlTypeResolver((IXmlNamespaceResolver)val18, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_15).Assembly));
			BindingBase val19 = ((IMarkupExtension<BindingBase>)(object)val14).ProvideValue((IServiceProvider)val17);
			((BindableObject)zodiacView_SaiXuan).SetBinding(ZodiacView_SaiXuan.ZodiacModelProperty, val19);
			val15.Default = "50";
			val15.Phone = "30";
			XamlServiceProvider val20 = new XamlServiceProvider();
			val20.Add(typeof(IProvideValueTarget), (object)new ValueTargetProvider((object)zodiacView_SaiXuan, (object)VisualElement.HeightRequestProperty));
			val20.Add(typeof(IXmlLineInfoProvider), (object)new XmlLineInfoProvider((IXmlLineInfo)new XmlLineInfo(13, 79)));
			object obj = ((IMarkupExtension)val15).ProvideValue((IServiceProvider)val20);
			((BindableObject)zodiacView_SaiXuan).SetValue(VisualElement.HeightRequestProperty, (obj == null || !typeof(BindingBase).IsAssignableFrom(obj.GetType())) ? ((object)(double)obj) : obj);
			return zodiacView_SaiXuan;
		}
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private UniformItemsLayout zodiacBox;

	public TopZodiacButtonGroup_SaiXuan_View()
	{
		InitializeComponent();
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("zodiacBox")]
	private void InitializeComponent()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected Obj, but got Unknown
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected Obj, but got Unknown
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected Obj, but got Unknown
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Expected Obj, but got Unknown
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Expected Obj, but got Unknown
		//IL_012d: Expected Obj, but got Unknown
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Expected Obj, but got Unknown
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Expected Obj, but got Unknown
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Expected Obj, but got Unknown
		//IL_0198: Expected Obj, but got Unknown
		MyGlobalData instance = MyGlobalData.Instance;
		BindingExtension val = new BindingExtension();
		OnIdiomExtension val2 = new OnIdiomExtension();
		DataTemplate val3 = new DataTemplate();
		UniformItemsLayout val4 = new UniformItemsLayout();
		TopZodiacButtonGroup_SaiXuan_View topZodiacButtonGroup_SaiXuan_View;
		NameScope val5 = (NameScope)(((object)NameScope.GetNameScope((BindableObject)(object)(topZodiacButtonGroup_SaiXuan_View = this))) ?? ((object)new NameScope()));
		NameScope.SetNameScope((BindableObject)(object)topZodiacButtonGroup_SaiXuan_View, (INameScope)(object)val5);
		((Element)val4).transientNamescope = (INameScope)(object)val5;
		((INameScope)val5).RegisterName("zodiacBox", (object)val4);
		if (((Element)val4).StyleId == null)
		{
			((Element)val4).StyleId = "zodiacBox";
		}
		zodiacBox = val4;
		((BindableObject)val4).SetValue(UniformItemsLayout.MaxRowsProperty, (object)1);
		((BindableObject)val4).SetValue(UniformItemsLayout.MaxColumnsProperty, (object)12);
		val.Source = instance;
		val.Path = "ZodiacCategoryList";
		XamlServiceProvider val6 = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val7 = new XmlNamespaceResolver();
		val7.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val7.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val7.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val7.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
		val7.Add("tmToolComponts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
		val6.Add(typeFromHandle, (object)new XamlTypeResolver((IXmlNamespaceResolver)val7, typeof(TopZodiacButtonGroup_SaiXuan_View).Assembly));
		BindingBase val8 = ((IMarkupExtension<BindingBase>)(object)val).ProvideValue((IServiceProvider)val6);
		((BindableObject)val4).SetBinding(BindableLayout.ItemsSourceProperty, val8);
		val2.Default = "50";
		val2.Phone = "30";
		XamlServiceProvider val9 = new XamlServiceProvider();
		val9.Add(typeof(IProvideValueTarget), (object)new ValueTargetProvider((object)val4, (object)VisualElement.HeightRequestProperty));
		val9.Add(typeof(IXmlLineInfoProvider), (object)new XmlLineInfoProvider((IXmlLineInfo)new XmlLineInfo(10, 33)));
		object obj = ((IMarkupExtension)val2).ProvideValue((IServiceProvider)val9);
		((BindableObject)val4).SetValue(VisualElement.HeightRequestProperty, (obj == null || !typeof(BindingBase).IsAssignableFrom(obj.GetType())) ? ((object)(double)obj) : obj);
		NameScope _scope0 = val5;
		NameScope _scope1 = val5;
		NameScope _scope2 = val5;
		NameScope _scope3 = val5;
		NameScope _scope4 = val5;
		NameScope _scope5 = val5;
		NameScope _scope6 = val5;
		NameScope _scope7 = val5;
		NameScope _scope8 = val5;
		NameScope _scope9 = val5;
		NameScope _scope10 = val5;
		NameScope _scope11 = val5;
		NameScope _scope12 = val5;
		object[] array = new object[0 + 3];
		array[0] = val3;
		array[1] = val4;
		array[2] = topZodiacButtonGroup_SaiXuan_View;
		object[] parentValues = array;
		TopZodiacButtonGroup_SaiXuan_View root = topZodiacButtonGroup_SaiXuan_View;
		((ElementTemplate)val3).LoadTemplate = () =>
		{
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Expected Obj, but got Unknown
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Expected Obj, but got Unknown
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Expected Obj, but got Unknown
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Expected Obj, but got Unknown
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Expected Obj, but got Unknown
			//IL_010f: Expected Obj, but got Unknown
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Expected Obj, but got Unknown
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_0173: Expected Obj, but got Unknown
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0178: Expected Obj, but got Unknown
			//IL_017d: Expected Obj, but got Unknown
			NameScope val10 = _scope0;
			NameScope val11 = _scope1;
			NameScope val12 = _scope2;
			NameScope val13 = _scope3;
			NameScope val14 = _scope4;
			NameScope val15 = _scope5;
			NameScope val16 = _scope6;
			NameScope val17 = _scope7;
			NameScope val18 = _scope8;
			NameScope val19 = _scope9;
			NameScope val20 = _scope10;
			NameScope val21 = _scope11;
			NameScope val22 = _scope12;
			BindingExtension val23 = new BindingExtension();
			OnIdiomExtension val24 = new OnIdiomExtension();
			ZodiacView_SaiXuan zodiacView_SaiXuan = new ZodiacView_SaiXuan();
			NameScope val25 = new NameScope();
			NameScope.SetNameScope((BindableObject)(object)zodiacView_SaiXuan, (INameScope)(object)val25);
			XamlServiceProvider val26 = new XamlServiceProvider();
			Type? typeFromHandle2 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val27 = new XmlNamespaceResolver();
			val27.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val27.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val27.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			val27.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
			val27.Add("tmToolComponts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
			val26.Add(typeFromHandle2, (object)new XamlTypeResolver((IXmlNamespaceResolver)val27, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_15).Assembly));
			BindingBase val28 = ((IMarkupExtension<BindingBase>)(object)val23).ProvideValue((IServiceProvider)val26);
			((BindableObject)zodiacView_SaiXuan).SetBinding(ZodiacView_SaiXuan.ZodiacModelProperty, val28);
			val24.Default = "50";
			val24.Phone = "30";
			XamlServiceProvider val29 = new XamlServiceProvider();
			val29.Add(typeof(IProvideValueTarget), (object)new ValueTargetProvider((object)zodiacView_SaiXuan, (object)VisualElement.HeightRequestProperty));
			val29.Add(typeof(IXmlLineInfoProvider), (object)new XmlLineInfoProvider((IXmlLineInfo)new XmlLineInfo(13, 79)));
			object obj2 = ((IMarkupExtension)val24).ProvideValue((IServiceProvider)val29);
			((BindableObject)zodiacView_SaiXuan).SetValue(VisualElement.HeightRequestProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? ((object)(double)obj2) : obj2);
			return zodiacView_SaiXuan;
		};
		((BindableObject)val4).SetValue(BindableLayout.ItemTemplateProperty, (object)val3);
		((BindableObject)topZodiacButtonGroup_SaiXuan_View).SetValue(ContentView.ContentProperty, (object)val4);
	}
}
