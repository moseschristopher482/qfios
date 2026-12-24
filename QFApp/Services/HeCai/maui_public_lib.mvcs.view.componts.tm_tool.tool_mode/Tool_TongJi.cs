using System;
using System.CodeDom.Compiler;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Input;
using Microsoft.Maui.Graphics;
using System.Xml;
using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;
using CommunityToolkit.Maui.Layouts;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;
using QFApp.Services.HeCai.mvcs.controller.tm_tool;
using QFApp.Services.HeCai.mvcs.model;
using QFApp.Services.HeCai.mvcs.model.enums.tm_tool;
using QFApp.Services.HeCai.mvcs.model.tm_tool;

namespace QFApp.Services.HeCai.mvcs.view.componts.tm_tool.tool_mode;

[XamlFilePath("mvcs\\view\\componts\\tm_tool\\tool_mode\\Tool_TongJi.xaml")]
public class Tool_TongJi : ContentView, I_ToolMode
{
	[CompilerGenerated]
	internal sealed class _003CInitializeComponent_003E_anonXamlCDataTemplate_12
	{
		[CompilerGenerated]
		internal sealed class _003CLoadDataTemplate_003E_anonXamlCDataTemplate_13
		{
			[CompilerGenerated]
			internal sealed class _003CLoadDataTemplate_003E_anonXamlCDataTemplate_14
			{
				internal object[] parentValues;

				internal Tool_TongJi root;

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

				internal NameScope _scope15;

				internal NameScope _scope16;

				internal NameScope _scope17;

				internal NameScope _scope18;

				internal NameScope _scope19;

				internal NameScope _scope20;

				internal NameScope _scope21;

				internal NameScope _scope22;

				internal NameScope _scope23;

				internal NameScope _scope24;

				internal NameScope _scope25;

				internal NameScope _scope26;

				internal NameScope _scope27;

				internal NameScope _scope28;

				internal NameScope _scope29;

				internal NameScope _scope30;

				internal NameScope _scope31;

				internal NameScope _scope32;

				internal NameScope _scope33;

				internal NameScope _scope34;

				internal NameScope _scope35;

				internal NameScope _scope36;

				internal NameScope _scope37;

				internal NameScope _scope38;

				internal NameScope _scope39;

				internal NameScope _scope40;

				internal NameScope _scope41;

				internal NameScope _scope42;

				internal NameScope _scope43;

				internal NameScope _scope44;

				internal object LoadDataTemplate()
				{
					//IL_0165: Unknown result type (might be due to invalid IL or missing references)
					//IL_016c: Expected Obj, but got Unknown
					//IL_0173: Unknown result type (might be due to invalid IL or missing references)
					//IL_017a: Expected Obj, but got Unknown
					//IL_0185: Unknown result type (might be due to invalid IL or missing references)
					//IL_018a: Unknown result type (might be due to invalid IL or missing references)
					//IL_0195: Unknown result type (might be due to invalid IL or missing references)
					//IL_019a: Unknown result type (might be due to invalid IL or missing references)
					//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
					//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
					//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
					//IL_01da: Unknown result type (might be due to invalid IL or missing references)
					//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
					//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
					//IL_021e: Expected Obj, but got Unknown
					//IL_0219: Unknown result type (might be due to invalid IL or missing references)
					//IL_0223: Expected Obj, but got Unknown
					//IL_0228: Expected Obj, but got Unknown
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
					NameScope val16 = _scope15;
					NameScope val17 = _scope16;
					NameScope val18 = _scope17;
					NameScope val19 = _scope18;
					NameScope val20 = _scope19;
					NameScope val21 = _scope20;
					NameScope val22 = _scope21;
					NameScope val23 = _scope22;
					NameScope val24 = _scope23;
					NameScope val25 = _scope24;
					NameScope val26 = _scope25;
					NameScope val27 = _scope26;
					NameScope val28 = _scope27;
					NameScope val29 = _scope28;
					NameScope val30 = _scope29;
					NameScope val31 = _scope30;
					NameScope val32 = _scope31;
					NameScope val33 = _scope32;
					NameScope val34 = _scope33;
					NameScope val35 = _scope34;
					NameScope val36 = _scope35;
					NameScope val37 = _scope36;
					NameScope val38 = _scope37;
					NameScope val39 = _scope38;
					NameScope val40 = _scope39;
					NameScope val41 = _scope40;
					NameScope val42 = _scope41;
					NameScope val43 = _scope42;
					NameScope val44 = _scope43;
					NameScope val45 = _scope44;
					BindingExtension val46 = new BindingExtension();
					CategoryView_TongJi categoryView_TongJi = new CategoryView_TongJi();
					NameScope val47 = new NameScope();
					NameScope.SetNameScope((BindableObject)(object)categoryView_TongJi, (INameScope)(object)val47);
					XamlServiceProvider val48 = new XamlServiceProvider();
					Type? typeFromHandle = typeof(IXamlTypeResolver);
					XmlNamespaceResolver val49 = new XmlNamespaceResolver();
					val49.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
					val49.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
					val49.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
					val49.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
					val49.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
					val49.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
					val49.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
					val48.Add(typeFromHandle, (object)new XamlTypeResolver((IXmlNamespaceResolver)val49, typeof(_003CLoadDataTemplate_003E_anonXamlCDataTemplate_14).Assembly));
					BindingBase val50 = ((IMarkupExtension<BindingBase>)(object)val46).ProvideValue((IServiceProvider)val48);
					((BindableObject)categoryView_TongJi).SetBinding(BindableObject.BindingContextProperty, val50);
					return categoryView_TongJi;
				}
			}

			internal object[] parentValues;

			internal Tool_TongJi root;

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

			internal NameScope _scope15;

			internal NameScope _scope16;

			internal NameScope _scope17;

			internal NameScope _scope18;

			internal NameScope _scope19;

			internal NameScope _scope20;

			internal NameScope _scope21;

			internal NameScope _scope22;

			internal NameScope _scope23;

			internal NameScope _scope24;

			internal NameScope _scope25;

			internal NameScope _scope26;

			internal NameScope _scope27;

			internal NameScope _scope28;

			internal NameScope _scope29;

			internal NameScope _scope30;

			internal NameScope _scope31;

			internal NameScope _scope32;

			internal NameScope _scope33;

			internal NameScope _scope34;

			internal object LoadDataTemplate()
			{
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
				//IL_013f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0146: Expected Obj, but got Unknown
				//IL_015d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0162: Unknown result type (might be due to invalid IL or missing references)
				//IL_016d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0172: Unknown result type (might be due to invalid IL or missing references)
				//IL_0182: Unknown result type (might be due to invalid IL or missing references)
				//IL_0192: Unknown result type (might be due to invalid IL or missing references)
				//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
				//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
				//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
				//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
				//IL_01f6: Expected Obj, but got Unknown
				//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
				//IL_01fb: Expected Obj, but got Unknown
				//IL_0200: Expected Obj, but got Unknown
				//IL_021e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0223: Unknown result type (might be due to invalid IL or missing references)
				//IL_022e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0233: Unknown result type (might be due to invalid IL or missing references)
				//IL_0243: Unknown result type (might be due to invalid IL or missing references)
				//IL_0253: Unknown result type (might be due to invalid IL or missing references)
				//IL_0263: Unknown result type (might be due to invalid IL or missing references)
				//IL_0273: Unknown result type (might be due to invalid IL or missing references)
				//IL_0283: Unknown result type (might be due to invalid IL or missing references)
				//IL_0293: Unknown result type (might be due to invalid IL or missing references)
				//IL_02b7: Expected Obj, but got Unknown
				//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
				//IL_02bc: Expected Obj, but got Unknown
				//IL_02c1: Expected Obj, but got Unknown
				//IL_02df: Unknown result type (might be due to invalid IL or missing references)
				//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
				//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
				//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
				//IL_0304: Unknown result type (might be due to invalid IL or missing references)
				//IL_0314: Unknown result type (might be due to invalid IL or missing references)
				//IL_0324: Unknown result type (might be due to invalid IL or missing references)
				//IL_0334: Unknown result type (might be due to invalid IL or missing references)
				//IL_0344: Unknown result type (might be due to invalid IL or missing references)
				//IL_0354: Unknown result type (might be due to invalid IL or missing references)
				//IL_0378: Expected Obj, but got Unknown
				//IL_0373: Unknown result type (might be due to invalid IL or missing references)
				//IL_037d: Expected Obj, but got Unknown
				//IL_0382: Expected Obj, but got Unknown
				//IL_03a0: Unknown result type (might be due to invalid IL or missing references)
				//IL_03a5: Unknown result type (might be due to invalid IL or missing references)
				//IL_03b0: Unknown result type (might be due to invalid IL or missing references)
				//IL_03b5: Unknown result type (might be due to invalid IL or missing references)
				//IL_03c5: Unknown result type (might be due to invalid IL or missing references)
				//IL_03d5: Unknown result type (might be due to invalid IL or missing references)
				//IL_03e5: Unknown result type (might be due to invalid IL or missing references)
				//IL_03f5: Unknown result type (might be due to invalid IL or missing references)
				//IL_0405: Unknown result type (might be due to invalid IL or missing references)
				//IL_0415: Unknown result type (might be due to invalid IL or missing references)
				//IL_0439: Expected Obj, but got Unknown
				//IL_0434: Unknown result type (might be due to invalid IL or missing references)
				//IL_043e: Expected Obj, but got Unknown
				//IL_0443: Expected Obj, but got Unknown
				NameScope val = this._scope0;
				NameScope val2 = this._scope1;
				NameScope val3 = this._scope2;
				NameScope val4 = this._scope3;
				NameScope val5 = this._scope4;
				NameScope val6 = this._scope5;
				NameScope val7 = this._scope6;
				NameScope val8 = this._scope7;
				NameScope val9 = this._scope8;
				NameScope val10 = this._scope9;
				NameScope val11 = this._scope10;
				NameScope val12 = this._scope11;
				NameScope val13 = this._scope12;
				NameScope val14 = this._scope13;
				NameScope val15 = this._scope14;
				NameScope val16 = this._scope15;
				NameScope val17 = this._scope16;
				NameScope val18 = this._scope17;
				NameScope val19 = this._scope18;
				NameScope val20 = this._scope19;
				NameScope val21 = this._scope20;
				NameScope val22 = this._scope21;
				NameScope val23 = this._scope22;
				NameScope val24 = this._scope23;
				NameScope val25 = this._scope24;
				NameScope val26 = this._scope25;
				NameScope val27 = this._scope26;
				NameScope val28 = this._scope27;
				NameScope val29 = this._scope28;
				NameScope val30 = this._scope29;
				NameScope val31 = this._scope30;
				NameScope val32 = this._scope31;
				NameScope val33 = this._scope32;
				NameScope val34 = this._scope33;
				NameScope val35 = this._scope34;
				BindingExtension val36 = new BindingExtension();
				BindingExtension val37 = new BindingExtension();
				BindingExtension val38 = new BindingExtension();
				BindingExtension val39 = new BindingExtension();
				DataTemplate val40 = new DataTemplate();
				UniformItemsLayout val41 = new UniformItemsLayout();
				NameScope val42 = new NameScope();
				NameScope.SetNameScope((BindableObject)(object)val41, (INameScope)(object)val42);
				val36.Path = "Show";
				XamlServiceProvider val43 = new XamlServiceProvider();
				Type? typeFromHandle = typeof(IXamlTypeResolver);
				XmlNamespaceResolver val44 = new XmlNamespaceResolver();
				val44.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
				val44.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
				val44.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
				val44.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
				val44.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
				val44.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
				val44.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
				val43.Add(typeFromHandle, (object)new XamlTypeResolver((IXmlNamespaceResolver)val44, typeof(_003CLoadDataTemplate_003E_anonXamlCDataTemplate_13).Assembly));
				BindingBase val45 = ((IMarkupExtension<BindingBase>)(object)val36).ProvideValue((IServiceProvider)val43);
				((BindableObject)val41).SetBinding(VisualElement.IsVisibleProperty, val45);
				val37.Path = "MaxColumns";
				XamlServiceProvider val46 = new XamlServiceProvider();
				Type? typeFromHandle2 = typeof(IXamlTypeResolver);
				XmlNamespaceResolver val47 = new XmlNamespaceResolver();
				val47.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
				val47.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
				val47.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
				val47.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
				val47.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
				val47.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
				val47.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
				val46.Add(typeFromHandle2, (object)new XamlTypeResolver((IXmlNamespaceResolver)val47, typeof(_003CLoadDataTemplate_003E_anonXamlCDataTemplate_13).Assembly));
				BindingBase val48 = ((IMarkupExtension<BindingBase>)(object)val37).ProvideValue((IServiceProvider)val46);
				((BindableObject)val41).SetBinding(UniformItemsLayout.MaxColumnsProperty, val48);
				val38.Path = "Column";
				XamlServiceProvider val49 = new XamlServiceProvider();
				Type? typeFromHandle3 = typeof(IXamlTypeResolver);
				XmlNamespaceResolver val50 = new XmlNamespaceResolver();
				val50.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
				val50.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
				val50.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
				val50.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
				val50.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
				val50.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
				val50.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
				val49.Add(typeFromHandle3, (object)new XamlTypeResolver((IXmlNamespaceResolver)val50, typeof(_003CLoadDataTemplate_003E_anonXamlCDataTemplate_13).Assembly));
				BindingBase val51 = ((IMarkupExtension<BindingBase>)(object)val38).ProvideValue((IServiceProvider)val49);
				((BindableObject)val41).SetBinding(Grid.ColumnProperty, val51);
				val39.Path = "Categorys";
				XamlServiceProvider val52 = new XamlServiceProvider();
				Type? typeFromHandle4 = typeof(IXamlTypeResolver);
				XmlNamespaceResolver val53 = new XmlNamespaceResolver();
				val53.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
				val53.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
				val53.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
				val53.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
				val53.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
				val53.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
				val53.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
				val52.Add(typeFromHandle4, (object)new XamlTypeResolver((IXmlNamespaceResolver)val53, typeof(_003CLoadDataTemplate_003E_anonXamlCDataTemplate_13).Assembly));
				BindingBase val54 = ((IMarkupExtension<BindingBase>)(object)val39).ProvideValue((IServiceProvider)val52);
				((BindableObject)val41).SetBinding(BindableLayout.ItemsSourceProperty, val54);
				NameScope _scope0 = val;
				NameScope _scope1 = val2;
				NameScope _scope2 = val3;
				NameScope _scope3 = val4;
				NameScope _scope4 = val5;
				NameScope _scope5 = val6;
				NameScope _scope6 = val7;
				NameScope _scope7 = val8;
				NameScope _scope8 = val9;
				NameScope _scope9 = val10;
				NameScope _scope10 = val11;
				NameScope _scope11 = val12;
				NameScope _scope12 = val13;
				NameScope _scope13 = val14;
				NameScope _scope14 = val15;
				NameScope _scope15 = val16;
				NameScope _scope16 = val17;
				NameScope _scope17 = val18;
				NameScope _scope18 = val19;
				NameScope _scope19 = val20;
				NameScope _scope20 = val21;
				NameScope _scope21 = val22;
				NameScope _scope22 = val23;
				NameScope _scope23 = val24;
				NameScope _scope24 = val25;
				NameScope _scope25 = val26;
				NameScope _scope26 = val27;
				NameScope _scope27 = val28;
				NameScope _scope28 = val29;
				NameScope _scope29 = val30;
				NameScope _scope30 = val31;
				NameScope _scope31 = val32;
				NameScope _scope32 = val33;
				NameScope _scope33 = val34;
				NameScope _scope34 = val35;
				NameScope _scope35 = val42;
				NameScope _scope36 = val42;
				NameScope _scope37 = val42;
				NameScope _scope38 = val42;
				NameScope _scope39 = val42;
				NameScope _scope40 = val42;
				NameScope _scope41 = val42;
				NameScope _scope42 = val42;
				NameScope _scope43 = val42;
				NameScope _scope44 = val42;
				int length;
				object[] array = new object[(length = this.parentValues.Length) + 2];
				Array.Copy(this.parentValues, 0, array, 2, length);
				array[0] = val40;
				array[1] = val41;
				object[] parentValues = array;
				Tool_TongJi root = this.root;
				((ElementTemplate)val40).LoadTemplate = () =>
				{
					//IL_0165: Unknown result type (might be due to invalid IL or missing references)
					//IL_016c: Expected Obj, but got Unknown
					//IL_0173: Unknown result type (might be due to invalid IL or missing references)
					//IL_017a: Expected Obj, but got Unknown
					//IL_0185: Unknown result type (might be due to invalid IL or missing references)
					//IL_018a: Unknown result type (might be due to invalid IL or missing references)
					//IL_0195: Unknown result type (might be due to invalid IL or missing references)
					//IL_019a: Unknown result type (might be due to invalid IL or missing references)
					//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
					//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
					//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
					//IL_01da: Unknown result type (might be due to invalid IL or missing references)
					//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
					//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
					//IL_021e: Expected Obj, but got Unknown
					//IL_0219: Unknown result type (might be due to invalid IL or missing references)
					//IL_0223: Expected Obj, but got Unknown
					//IL_0228: Expected Obj, but got Unknown
					NameScope val55 = _scope0;
					NameScope val56 = _scope1;
					NameScope val57 = _scope2;
					NameScope val58 = _scope3;
					NameScope val59 = _scope4;
					NameScope val60 = _scope5;
					NameScope val61 = _scope6;
					NameScope val62 = _scope7;
					NameScope val63 = _scope8;
					NameScope val64 = _scope9;
					NameScope val65 = _scope10;
					NameScope val66 = _scope11;
					NameScope val67 = _scope12;
					NameScope val68 = _scope13;
					NameScope val69 = _scope14;
					NameScope val70 = _scope15;
					NameScope val71 = _scope16;
					NameScope val72 = _scope17;
					NameScope val73 = _scope18;
					NameScope val74 = _scope19;
					NameScope val75 = _scope20;
					NameScope val76 = _scope21;
					NameScope val77 = _scope22;
					NameScope val78 = _scope23;
					NameScope val79 = _scope24;
					NameScope val80 = _scope25;
					NameScope val81 = _scope26;
					NameScope val82 = _scope27;
					NameScope val83 = _scope28;
					NameScope val84 = _scope29;
					NameScope val85 = _scope30;
					NameScope val86 = _scope31;
					NameScope val87 = _scope32;
					NameScope val88 = _scope33;
					NameScope val89 = _scope34;
					NameScope val90 = _scope35;
					NameScope val91 = _scope36;
					NameScope val92 = _scope37;
					NameScope val93 = _scope38;
					NameScope val94 = _scope39;
					NameScope val95 = _scope40;
					NameScope val96 = _scope41;
					NameScope val97 = _scope42;
					NameScope val98 = _scope43;
					NameScope val99 = _scope44;
					BindingExtension val100 = new BindingExtension();
					CategoryView_TongJi categoryView_TongJi = new CategoryView_TongJi();
					NameScope val101 = new NameScope();
					NameScope.SetNameScope((BindableObject)(object)categoryView_TongJi, (INameScope)(object)val101);
					XamlServiceProvider val102 = new XamlServiceProvider();
					Type? typeFromHandle5 = typeof(IXamlTypeResolver);
					XmlNamespaceResolver val103 = new XmlNamespaceResolver();
					val103.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
					val103.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
					val103.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
					val103.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
					val103.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
					val103.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
					val103.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
					val102.Add(typeFromHandle5, (object)new XamlTypeResolver((IXmlNamespaceResolver)val103, typeof(_003CLoadDataTemplate_003E_anonXamlCDataTemplate_14).Assembly));
					BindingBase val104 = ((IMarkupExtension<BindingBase>)(object)val100).ProvideValue((IServiceProvider)val102);
					((BindableObject)categoryView_TongJi).SetBinding(BindableObject.BindingContextProperty, val104);
					return categoryView_TongJi;
				};
				((BindableObject)val41).SetValue(BindableLayout.ItemTemplateProperty, (object)val40);
				return val41;
			}
		}

		internal object[] parentValues;

		internal Tool_TongJi root;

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

		internal NameScope _scope15;

		internal NameScope _scope16;

		internal NameScope _scope17;

		internal NameScope _scope18;

		internal NameScope _scope19;

		internal NameScope _scope20;

		internal NameScope _scope21;

		internal NameScope _scope22;

		internal NameScope _scope23;

		internal NameScope _scope24;

		internal NameScope _scope25;

		internal NameScope _scope26;

		internal NameScope _scope27;

		internal NameScope _scope28;

		internal object LoadDataTemplate()
		{
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Expected Obj, but got Unknown
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Expected Obj, but got Unknown
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Expected Obj, but got Unknown
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Expected Obj, but got Unknown
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Expected Obj, but got Unknown
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			//IL_0194: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b8: Expected Obj, but got Unknown
			//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bd: Expected Obj, but got Unknown
			//IL_01c2: Expected Obj, but got Unknown
			//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0205: Unknown result type (might be due to invalid IL or missing references)
			//IL_0215: Unknown result type (might be due to invalid IL or missing references)
			//IL_0225: Unknown result type (might be due to invalid IL or missing references)
			//IL_0235: Unknown result type (might be due to invalid IL or missing references)
			//IL_0245: Unknown result type (might be due to invalid IL or missing references)
			//IL_0255: Unknown result type (might be due to invalid IL or missing references)
			//IL_0279: Expected Obj, but got Unknown
			//IL_0274: Unknown result type (might be due to invalid IL or missing references)
			//IL_027e: Expected Obj, but got Unknown
			//IL_0283: Expected Obj, but got Unknown
			NameScope val = this._scope0;
			NameScope val2 = this._scope1;
			NameScope val3 = this._scope2;
			NameScope val4 = this._scope3;
			NameScope val5 = this._scope4;
			NameScope val6 = this._scope5;
			NameScope val7 = this._scope6;
			NameScope val8 = this._scope7;
			NameScope val9 = this._scope8;
			NameScope val10 = this._scope9;
			NameScope val11 = this._scope10;
			NameScope val12 = this._scope11;
			NameScope val13 = this._scope12;
			NameScope val14 = this._scope13;
			NameScope val15 = this._scope14;
			NameScope val16 = this._scope15;
			NameScope val17 = this._scope16;
			NameScope val18 = this._scope17;
			NameScope val19 = this._scope18;
			NameScope val20 = this._scope19;
			NameScope val21 = this._scope20;
			NameScope val22 = this._scope21;
			NameScope val23 = this._scope22;
			NameScope val24 = this._scope23;
			NameScope val25 = this._scope24;
			NameScope val26 = this._scope25;
			NameScope val27 = this._scope26;
			NameScope val28 = this._scope27;
			NameScope val29 = this._scope28;
			BindingExtension val30 = new BindingExtension();
			BindingExtension val31 = new BindingExtension();
			DataTemplate val32 = new DataTemplate();
			Grid val33 = new Grid();
			NameScope val34 = new NameScope();
			NameScope.SetNameScope((BindableObject)(object)val33, (INameScope)(object)val34);
			val30.Path = "ColumnDefinitions";
			XamlServiceProvider val35 = new XamlServiceProvider();
			Type? typeFromHandle = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val36 = new XmlNamespaceResolver();
			val36.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val36.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val36.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
			val36.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			val36.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
			val36.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
			val36.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
			val35.Add(typeFromHandle, (object)new XamlTypeResolver((IXmlNamespaceResolver)val36, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_12).Assembly));
			BindingBase val37 = ((IMarkupExtension<BindingBase>)(object)val30).ProvideValue((IServiceProvider)val35);
			((BindableObject)val33).SetBinding(Grid.ColumnDefinitionsProperty, val37);
			val31.Path = "CategorySelectedInfos";
			XamlServiceProvider val38 = new XamlServiceProvider();
			Type? typeFromHandle2 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val39 = new XmlNamespaceResolver();
			val39.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val39.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val39.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
			val39.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			val39.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
			val39.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
			val39.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
			val38.Add(typeFromHandle2, (object)new XamlTypeResolver((IXmlNamespaceResolver)val39, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_12).Assembly));
			BindingBase val40 = ((IMarkupExtension<BindingBase>)(object)val31).ProvideValue((IServiceProvider)val38);
			((BindableObject)val33).SetBinding(BindableLayout.ItemsSourceProperty, val40);
			NameScope _scope0 = val;
			NameScope _scope1 = val2;
			NameScope _scope2 = val3;
			NameScope _scope3 = val4;
			NameScope _scope4 = val5;
			NameScope _scope5 = val6;
			NameScope _scope6 = val7;
			NameScope _scope7 = val8;
			NameScope _scope8 = val9;
			NameScope _scope9 = val10;
			NameScope _scope10 = val11;
			NameScope _scope11 = val12;
			NameScope _scope12 = val13;
			NameScope _scope13 = val14;
			NameScope _scope14 = val15;
			NameScope _scope15 = val16;
			NameScope _scope16 = val17;
			NameScope _scope17 = val18;
			NameScope _scope18 = val19;
			NameScope _scope19 = val20;
			NameScope _scope20 = val21;
			NameScope _scope21 = val22;
			NameScope _scope22 = val23;
			NameScope _scope23 = val24;
			NameScope _scope24 = val25;
			NameScope _scope25 = val26;
			NameScope _scope26 = val27;
			NameScope _scope27 = val28;
			NameScope _scope28 = val29;
			NameScope _scope29 = val34;
			NameScope _scope30 = val34;
			NameScope _scope31 = val34;
			NameScope _scope32 = val34;
			NameScope _scope33 = val34;
			NameScope _scope34 = val34;
			int length;
			object[] array = new object[(length = this.parentValues.Length) + 2];
			Array.Copy(this.parentValues, 0, array, 2, length);
			array[0] = val32;
			array[1] = val33;
			object[] parentValues = array;
			Tool_TongJi root = this.root;
			((ElementTemplate)val32).LoadTemplate = () =>
			{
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
				//IL_013f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0146: Expected Obj, but got Unknown
				//IL_015d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0162: Unknown result type (might be due to invalid IL or missing references)
				//IL_016d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0172: Unknown result type (might be due to invalid IL or missing references)
				//IL_0182: Unknown result type (might be due to invalid IL or missing references)
				//IL_0192: Unknown result type (might be due to invalid IL or missing references)
				//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
				//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
				//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
				//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
				//IL_01f6: Expected Obj, but got Unknown
				//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
				//IL_01fb: Expected Obj, but got Unknown
				//IL_0200: Expected Obj, but got Unknown
				//IL_021e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0223: Unknown result type (might be due to invalid IL or missing references)
				//IL_022e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0233: Unknown result type (might be due to invalid IL or missing references)
				//IL_0243: Unknown result type (might be due to invalid IL or missing references)
				//IL_0253: Unknown result type (might be due to invalid IL or missing references)
				//IL_0263: Unknown result type (might be due to invalid IL or missing references)
				//IL_0273: Unknown result type (might be due to invalid IL or missing references)
				//IL_0283: Unknown result type (might be due to invalid IL or missing references)
				//IL_0293: Unknown result type (might be due to invalid IL or missing references)
				//IL_02b7: Expected Obj, but got Unknown
				//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
				//IL_02bc: Expected Obj, but got Unknown
				//IL_02c1: Expected Obj, but got Unknown
				//IL_02df: Unknown result type (might be due to invalid IL or missing references)
				//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
				//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
				//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
				//IL_0304: Unknown result type (might be due to invalid IL or missing references)
				//IL_0314: Unknown result type (might be due to invalid IL or missing references)
				//IL_0324: Unknown result type (might be due to invalid IL or missing references)
				//IL_0334: Unknown result type (might be due to invalid IL or missing references)
				//IL_0344: Unknown result type (might be due to invalid IL or missing references)
				//IL_0354: Unknown result type (might be due to invalid IL or missing references)
				//IL_0378: Expected Obj, but got Unknown
				//IL_0373: Unknown result type (might be due to invalid IL or missing references)
				//IL_037d: Expected Obj, but got Unknown
				//IL_0382: Expected Obj, but got Unknown
				//IL_03a0: Unknown result type (might be due to invalid IL or missing references)
				//IL_03a5: Unknown result type (might be due to invalid IL or missing references)
				//IL_03b0: Unknown result type (might be due to invalid IL or missing references)
				//IL_03b5: Unknown result type (might be due to invalid IL or missing references)
				//IL_03c5: Unknown result type (might be due to invalid IL or missing references)
				//IL_03d5: Unknown result type (might be due to invalid IL or missing references)
				//IL_03e5: Unknown result type (might be due to invalid IL or missing references)
				//IL_03f5: Unknown result type (might be due to invalid IL or missing references)
				//IL_0405: Unknown result type (might be due to invalid IL or missing references)
				//IL_0415: Unknown result type (might be due to invalid IL or missing references)
				//IL_0439: Expected Obj, but got Unknown
				//IL_0434: Unknown result type (might be due to invalid IL or missing references)
				//IL_043e: Expected Obj, but got Unknown
				//IL_0443: Expected Obj, but got Unknown
				NameScope val41 = _scope0;
				NameScope val42 = _scope1;
				NameScope val43 = _scope2;
				NameScope val44 = _scope3;
				NameScope val45 = _scope4;
				NameScope val46 = _scope5;
				NameScope val47 = _scope6;
				NameScope val48 = _scope7;
				NameScope val49 = _scope8;
				NameScope val50 = _scope9;
				NameScope val51 = _scope10;
				NameScope val52 = _scope11;
				NameScope val53 = _scope12;
				NameScope val54 = _scope13;
				NameScope val55 = _scope14;
				NameScope val56 = _scope15;
				NameScope val57 = _scope16;
				NameScope val58 = _scope17;
				NameScope val59 = _scope18;
				NameScope val60 = _scope19;
				NameScope val61 = _scope20;
				NameScope val62 = _scope21;
				NameScope val63 = _scope22;
				NameScope val64 = _scope23;
				NameScope val65 = _scope24;
				NameScope val66 = _scope25;
				NameScope val67 = _scope26;
				NameScope val68 = _scope27;
				NameScope val69 = _scope28;
				NameScope val70 = _scope29;
				NameScope val71 = _scope30;
				NameScope val72 = _scope31;
				NameScope val73 = _scope32;
				NameScope val74 = _scope33;
				NameScope val75 = _scope34;
				BindingExtension val76 = new BindingExtension();
				BindingExtension val77 = new BindingExtension();
				BindingExtension val78 = new BindingExtension();
				BindingExtension val79 = new BindingExtension();
				DataTemplate val80 = new DataTemplate();
				UniformItemsLayout val81 = new UniformItemsLayout();
				NameScope val82 = new NameScope();
				NameScope.SetNameScope((BindableObject)(object)val81, (INameScope)(object)val82);
				val76.Path = "Show";
				XamlServiceProvider val83 = new XamlServiceProvider();
				Type? typeFromHandle3 = typeof(IXamlTypeResolver);
				XmlNamespaceResolver val84 = new XmlNamespaceResolver();
				val84.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
				val84.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
				val84.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
				val84.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
				val84.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
				val84.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
				val84.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
				val83.Add(typeFromHandle3, (object)new XamlTypeResolver((IXmlNamespaceResolver)val84, typeof(_003CLoadDataTemplate_003E_anonXamlCDataTemplate_13).Assembly));
				BindingBase val85 = ((IMarkupExtension<BindingBase>)(object)val76).ProvideValue((IServiceProvider)val83);
				((BindableObject)val81).SetBinding(VisualElement.IsVisibleProperty, val85);
				val77.Path = "MaxColumns";
				XamlServiceProvider val86 = new XamlServiceProvider();
				Type? typeFromHandle4 = typeof(IXamlTypeResolver);
				XmlNamespaceResolver val87 = new XmlNamespaceResolver();
				val87.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
				val87.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
				val87.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
				val87.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
				val87.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
				val87.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
				val87.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
				val86.Add(typeFromHandle4, (object)new XamlTypeResolver((IXmlNamespaceResolver)val87, typeof(_003CLoadDataTemplate_003E_anonXamlCDataTemplate_13).Assembly));
				BindingBase val88 = ((IMarkupExtension<BindingBase>)(object)val77).ProvideValue((IServiceProvider)val86);
				((BindableObject)val81).SetBinding(UniformItemsLayout.MaxColumnsProperty, val88);
				val78.Path = "Column";
				XamlServiceProvider val89 = new XamlServiceProvider();
				Type? typeFromHandle5 = typeof(IXamlTypeResolver);
				XmlNamespaceResolver val90 = new XmlNamespaceResolver();
				val90.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
				val90.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
				val90.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
				val90.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
				val90.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
				val90.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
				val90.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
				val89.Add(typeFromHandle5, (object)new XamlTypeResolver((IXmlNamespaceResolver)val90, typeof(_003CLoadDataTemplate_003E_anonXamlCDataTemplate_13).Assembly));
				BindingBase val91 = ((IMarkupExtension<BindingBase>)(object)val78).ProvideValue((IServiceProvider)val89);
				((BindableObject)val81).SetBinding(Grid.ColumnProperty, val91);
				val79.Path = "Categorys";
				XamlServiceProvider val92 = new XamlServiceProvider();
				Type? typeFromHandle6 = typeof(IXamlTypeResolver);
				XmlNamespaceResolver val93 = new XmlNamespaceResolver();
				val93.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
				val93.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
				val93.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
				val93.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
				val93.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
				val93.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
				val93.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
				val92.Add(typeFromHandle6, (object)new XamlTypeResolver((IXmlNamespaceResolver)val93, typeof(_003CLoadDataTemplate_003E_anonXamlCDataTemplate_13).Assembly));
				BindingBase val94 = ((IMarkupExtension<BindingBase>)(object)val79).ProvideValue((IServiceProvider)val92);
				((BindableObject)val81).SetBinding(BindableLayout.ItemsSourceProperty, val94);
				NameScope _scope35 = val41;
				NameScope _scope36 = val42;
				NameScope _scope37 = val43;
				NameScope _scope38 = val44;
				NameScope _scope39 = val45;
				NameScope _scope40 = val46;
				NameScope _scope41 = val47;
				NameScope _scope42 = val48;
				NameScope _scope43 = val49;
				NameScope _scope44 = val50;
				NameScope _scope45 = val51;
				NameScope _scope46 = val52;
				NameScope _scope47 = val53;
				NameScope _scope48 = val54;
				NameScope _scope49 = val55;
				NameScope _scope50 = val56;
				NameScope _scope51 = val57;
				NameScope _scope52 = val58;
				NameScope _scope53 = val59;
				NameScope _scope54 = val60;
				NameScope _scope55 = val61;
				NameScope _scope56 = val62;
				NameScope _scope57 = val63;
				NameScope _scope58 = val64;
				NameScope _scope59 = val65;
				NameScope _scope60 = val66;
				NameScope _scope61 = val67;
				NameScope _scope62 = val68;
				NameScope _scope63 = val69;
				NameScope _scope64 = val70;
				NameScope _scope65 = val71;
				NameScope _scope66 = val72;
				NameScope _scope67 = val73;
				NameScope _scope68 = val74;
				NameScope _scope69 = val75;
				NameScope _scope70 = val82;
				NameScope _scope71 = val82;
				NameScope _scope72 = val82;
				NameScope _scope73 = val82;
				NameScope _scope74 = val82;
				NameScope _scope75 = val82;
				NameScope _scope76 = val82;
				NameScope _scope77 = val82;
				NameScope _scope78 = val82;
				NameScope _scope79 = val82;
				int length2;
				object[] array2 = new object[(length2 = parentValues.Length) + 2];
				Array.Copy(parentValues, 0, array2, 2, length2);
				array2[0] = val80;
				array2[1] = val81;
				object[] parentValues2 = array2;
				Tool_TongJi root2 = root;
				((ElementTemplate)val80).LoadTemplate = () =>
				{
					//IL_0165: Unknown result type (might be due to invalid IL or missing references)
					//IL_016c: Expected Obj, but got Unknown
					//IL_0173: Unknown result type (might be due to invalid IL or missing references)
					//IL_017a: Expected Obj, but got Unknown
					//IL_0185: Unknown result type (might be due to invalid IL or missing references)
					//IL_018a: Unknown result type (might be due to invalid IL or missing references)
					//IL_0195: Unknown result type (might be due to invalid IL or missing references)
					//IL_019a: Unknown result type (might be due to invalid IL or missing references)
					//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
					//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
					//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
					//IL_01da: Unknown result type (might be due to invalid IL or missing references)
					//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
					//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
					//IL_021e: Expected Obj, but got Unknown
					//IL_0219: Unknown result type (might be due to invalid IL or missing references)
					//IL_0223: Expected Obj, but got Unknown
					//IL_0228: Expected Obj, but got Unknown
					NameScope val95 = _scope35;
					NameScope val96 = _scope36;
					NameScope val97 = _scope37;
					NameScope val98 = _scope38;
					NameScope val99 = _scope39;
					NameScope val100 = _scope40;
					NameScope val101 = _scope41;
					NameScope val102 = _scope42;
					NameScope val103 = _scope43;
					NameScope val104 = _scope44;
					NameScope val105 = _scope45;
					NameScope val106 = _scope46;
					NameScope val107 = _scope47;
					NameScope val108 = _scope48;
					NameScope val109 = _scope49;
					NameScope val110 = _scope50;
					NameScope val111 = _scope51;
					NameScope val112 = _scope52;
					NameScope val113 = _scope53;
					NameScope val114 = _scope54;
					NameScope val115 = _scope55;
					NameScope val116 = _scope56;
					NameScope val117 = _scope57;
					NameScope val118 = _scope58;
					NameScope val119 = _scope59;
					NameScope val120 = _scope60;
					NameScope val121 = _scope61;
					NameScope val122 = _scope62;
					NameScope val123 = _scope63;
					NameScope val124 = _scope64;
					NameScope val125 = _scope65;
					NameScope val126 = _scope66;
					NameScope val127 = _scope67;
					NameScope val128 = _scope68;
					NameScope val129 = _scope69;
					NameScope val130 = _scope70;
					NameScope val131 = _scope71;
					NameScope val132 = _scope72;
					NameScope val133 = _scope73;
					NameScope val134 = _scope74;
					NameScope val135 = _scope75;
					NameScope val136 = _scope76;
					NameScope val137 = _scope77;
					NameScope val138 = _scope78;
					NameScope val139 = _scope79;
					BindingExtension val140 = new BindingExtension();
					CategoryView_TongJi categoryView_TongJi = new CategoryView_TongJi();
					NameScope val141 = new NameScope();
					NameScope.SetNameScope((BindableObject)(object)categoryView_TongJi, (INameScope)(object)val141);
					XamlServiceProvider val142 = new XamlServiceProvider();
					Type? typeFromHandle7 = typeof(IXamlTypeResolver);
					XmlNamespaceResolver val143 = new XmlNamespaceResolver();
					val143.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
					val143.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
					val143.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
					val143.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
					val143.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
					val143.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
					val143.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
					val142.Add(typeFromHandle7, (object)new XamlTypeResolver((IXmlNamespaceResolver)val143, typeof(_003CLoadDataTemplate_003E_anonXamlCDataTemplate_13._003CLoadDataTemplate_003E_anonXamlCDataTemplate_14).Assembly));
					BindingBase val144 = ((IMarkupExtension<BindingBase>)(object)val140).ProvideValue((IServiceProvider)val142);
					((BindableObject)categoryView_TongJi).SetBinding(BindableObject.BindingContextProperty, val144);
					return categoryView_TongJi;
				};
				((BindableObject)val81).SetValue(BindableLayout.ItemTemplateProperty, (object)val80);
				return val81;
			};
			((BindableObject)val33).SetValue(BindableLayout.ItemTemplateProperty, (object)val32);
			return val33;
		}
	}

	public static readonly BindableProperty ShowBtnNumsProperty = BindableProperty.Create("ShowBtnNums", typeof(bool), typeof(Tool_TongJi), (object)false, (BindingMode)1);

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ContentView me;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ModeStatisticationView mModeStatisticationView;

	public bool ShowBtnNums
	{
		get
		{
			return (bool)GetValue(ShowBtnNumsProperty);
		}
		set
		{
			SetValue(ShowBtnNumsProperty, (object)value);
		}
	}

	public ICommand? ResetCommand
	{
		get
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected Obj, but got Unknown
			return (ICommand?)new Command((Action)(() =>
			{
				ReloadFroToolMode();
			}));
		}
	}

	public ICommand? SaveToTiaoMaMemoCommand
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Expected Obj, but got Unknown
			return (ICommand?)new Command((Action)(async () =>
			{
				string input = BallManager.Instance.CreateBallToCopyString();
				NoteBookModel.Instance.Add(input);
				NoteBookModel.Instance.Save();
				await ((IAlert)Toast.Make("保存挑码结果成功!", (ToastDuration)0, 14.0)).Show(default(CancellationToken));
			}));
		}
	}

	public Tool_TongJi()
	{
		InitializeComponent();
		try { BackgroundColor = Color.FromArgb("#F3F5F7"); } catch { }
	}

	public void ReloadFroToolMode()
	{
		ToolModeEnum toolMode = ToolModeEnum.统计器;
		MyGlobalData.Instance.ResetForToolMode(toolMode);
		BallManager.Instance.ResetForToolMode(toolMode);
	}

	private bool _catListFixed;
	
	/// <summary>分类/号码区偶尔一片空白：CollectionView 在 iOS 布局里可能不渲染，换成 BindableLayout 列表，稳定显示。</summary>
	private void EnsureCategoryScroll()
	{
		if (_catListFixed) return;
		try
		{
			Grid root = Content as Grid;
			if (root == null) return;
			CollectionView cv = null;
			foreach (IView ch in root.Children) { CollectionView c = ch as CollectionView; if (c != null) { cv = c; break; } }
			if (cv == null) return;
			object src = cv.ItemsSource;
			DataTemplate tpl = cv.ItemTemplate;
			ScrollView sv = new ScrollView { VerticalScrollBarVisibility = ScrollBarVisibility.Default };
			VerticalStackLayout vs = new VerticalStackLayout { Spacing = 4 };
			if (src != null) BindableLayout.SetItemsSource(vs, src as System.Collections.IEnumerable);
			if (tpl != null) BindableLayout.SetItemTemplate(vs, tpl);
			sv.Content = vs;
			int row = Grid.GetRow(cv);
			root.Children.Remove(cv);
			Grid.SetRow(sv, row);
			sv.Margin = new Thickness(5);
			root.Children.Add(sv);
			_catListFixed = true;
			BackgroundColor = Color.FromArgb("#F3F5F7");
		}
		catch { }
	}
	
	private void me_Loaded(object sender, EventArgs e)
	{
		try { BackgroundColor = Color.FromArgb("#F3F5F7"); } catch { }
		EnsureCategoryScroll();
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("me")]
	[MemberNotNull("mModeStatisticationView")]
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
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected Obj, but got Unknown
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected Obj, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected Obj, but got Unknown
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Expected Obj, but got Unknown
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Expected Obj, but got Unknown
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Expected Obj, but got Unknown
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Expected Obj, but got Unknown
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Expected Obj, but got Unknown
		//IL_018f: Expected Obj, but got Unknown
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Expected Obj, but got Unknown
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Expected Obj, but got Unknown
		//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ad: Expected Obj, but got Unknown
		//IL_02b2: Expected Obj, but got Unknown
		//IL_0305: Unknown result type (might be due to invalid IL or missing references)
		//IL_0334: Unknown result type (might be due to invalid IL or missing references)
		//IL_0339: Unknown result type (might be due to invalid IL or missing references)
		//IL_0344: Unknown result type (might be due to invalid IL or missing references)
		//IL_0349: Unknown result type (might be due to invalid IL or missing references)
		//IL_0359: Unknown result type (might be due to invalid IL or missing references)
		//IL_0369: Unknown result type (might be due to invalid IL or missing references)
		//IL_0379: Unknown result type (might be due to invalid IL or missing references)
		//IL_0389: Unknown result type (might be due to invalid IL or missing references)
		//IL_0399: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cd: Expected Obj, but got Unknown
		//IL_03c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d2: Expected Obj, but got Unknown
		//IL_03d7: Expected Obj, but got Unknown
		//IL_0417: Unknown result type (might be due to invalid IL or missing references)
		//IL_0451: Unknown result type (might be due to invalid IL or missing references)
		//IL_0477: Unknown result type (might be due to invalid IL or missing references)
		//IL_047c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0487: Unknown result type (might be due to invalid IL or missing references)
		//IL_048c: Unknown result type (might be due to invalid IL or missing references)
		//IL_049c: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0510: Expected Obj, but got Unknown
		//IL_050b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0515: Expected Obj, but got Unknown
		//IL_051a: Expected Obj, but got Unknown
		ReferenceExtension val = new ReferenceExtension();
		BindingExtension val2 = new BindingExtension();
		ModeStatisticationView modeStatisticationView = new ModeStatisticationView();
		Grid val3 = new Grid();
		BindingExtension val4 = new BindingExtension();
		BallListBox_TongJi_View ballListBox_TongJi_View = new BallListBox_TongJi_View();
		TmToolSetting instance = TmToolSetting.Instance;
		BindingExtension val5 = new BindingExtension();
		DataTemplate val6 = new DataTemplate();
		CollectionView val7 = new CollectionView();
		Grid val8 = new Grid();
		Tool_TongJi tool_TongJi;
		NameScope val9 = (NameScope)(((object)NameScope.GetNameScope((BindableObject)(object)(tool_TongJi = this))) ?? ((object)new NameScope()));
		NameScope.SetNameScope((BindableObject)(object)tool_TongJi, (INameScope)(object)val9);
		((INameScope)val9).RegisterName("me", (object)tool_TongJi);
		if (((Element)tool_TongJi).StyleId == null)
		{
			((Element)tool_TongJi).StyleId = "me";
		}
		((Element)val8).transientNamescope = (INameScope)(object)val9;
		((Element)val3).transientNamescope = (INameScope)(object)val9;
		((Element)modeStatisticationView).transientNamescope = (INameScope)(object)val9;
		((INameScope)val9).RegisterName("mModeStatisticationView", (object)modeStatisticationView);
		if (((Element)modeStatisticationView).StyleId == null)
		{
			((Element)modeStatisticationView).StyleId = "mModeStatisticationView";
		}
		((Element)ballListBox_TongJi_View).transientNamescope = (INameScope)(object)val9;
		((Element)val7).transientNamescope = (INameScope)(object)val9;
		me = (ContentView)(object)tool_TongJi;
		mModeStatisticationView = modeStatisticationView;
		((VisualElement)tool_TongJi).Loaded += tool_TongJi.me_Loaded;
		((BindableObject)val8).SetValue(Grid.RowDefinitionsProperty, (object)new RowDefinitionCollection(new RowDefinition[3]
		{
			new RowDefinition(GridLength.Auto),
			new RowDefinition(GridLength.Auto),
			new RowDefinition(GridLength.Star)
		}));
		val.Name = "me";
		XamlServiceProvider val10 = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 2];
		array[0] = val8;
		array[1] = tool_TongJi;
		SimpleValueTargetProvider val11 = new SimpleValueTargetProvider(array, (object)BindableObject.BindingContextProperty, (INameScope[])(object)new NameScope[3] { val9, val9, val9 }, (object)tool_TongJi);
		object obj = (object)val11;
		val10.Add(typeFromHandle, (object)val11);
		val10.Add(typeof(IReferenceProvider), obj);
		val10.Add(typeof(IRootObjectProvider), obj);
		object obj2 = ((IMarkupExtension)val).ProvideValue((IServiceProvider)val10);
		((BindableObject)val8).SetValue(BindableObject.BindingContextProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? obj2 : obj2);
		((BindableObject)val3).SetValue(VisualElement.HeightRequestProperty, (object)220.0);
		val2.Path = "ShowBtnNums";
		XamlServiceProvider val12 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val13 = new XmlNamespaceResolver();
		val13.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val13.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val13.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
		val13.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val13.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
		val13.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
		val13.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
		val12.Add(typeFromHandle2, (object)new XamlTypeResolver((IXmlNamespaceResolver)val13, typeof(Tool_TongJi).Assembly));
		BindingBase val14 = ((IMarkupExtension<BindingBase>)(object)val2).ProvideValue((IServiceProvider)val12);
		((BindableObject)modeStatisticationView).SetBinding(ModeStatisticationView.ShowBtnNumsProperty, val14);
		((Layout)val3).Children.Add((IView)(object)modeStatisticationView);
		((Layout)val8).Children.Add((IView)(object)val3);
		((BindableObject)ballListBox_TongJi_View).SetValue(View.MarginProperty, (object)new Thickness(10.0, 0.0, 10.0, 0.0));
		((BindableObject)ballListBox_TongJi_View).SetValue(Grid.RowProperty, (object)1);
		val4.Path = "ShowBtnNums";
		XamlServiceProvider val15 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val16 = new XmlNamespaceResolver();
		val16.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val16.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val16.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
		val16.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val16.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
		val16.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
		val16.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
		val15.Add(typeFromHandle3, (object)new XamlTypeResolver((IXmlNamespaceResolver)val16, typeof(Tool_TongJi).Assembly));
		BindingBase val17 = ((IMarkupExtension<BindingBase>)(object)val4).ProvideValue((IServiceProvider)val15);
		((BindableObject)ballListBox_TongJi_View).SetBinding(VisualElement.IsVisibleProperty, val17);
		((Layout)val8).Children.Add((IView)(object)ballListBox_TongJi_View);
		((BindableObject)val7).SetValue(Grid.RowProperty, (object)2);
		((BindableObject)val7).SetValue(View.MarginProperty, (object)new Thickness(5.0));
		((BindableObject)val7).SetValue(ItemsView.VerticalScrollBarVisibilityProperty, (object)(ScrollBarVisibility)2);
		((BindableObject)val7).SetValue(SelectableItemsView.SelectionModeProperty, (object)(SelectionMode)0);
		((BindableObject)val7).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.Fill);
		val5.Source = instance;
		val5.Path = "CategoryLayoutGroupItemsForTongJi";
		XamlServiceProvider val18 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val19 = new XmlNamespaceResolver();
		val19.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val19.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val19.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
		val19.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val19.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
		val19.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
		val19.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
		val18.Add(typeFromHandle4, (object)new XamlTypeResolver((IXmlNamespaceResolver)val19, typeof(Tool_TongJi).Assembly));
		BindingBase val20 = ((IMarkupExtension<BindingBase>)(object)val5).ProvideValue((IServiceProvider)val18);
		((BindableObject)val7).SetBinding(ItemsView.ItemsSourceProperty, val20);
		NameScope _scope0 = val9;
		NameScope _scope1 = val9;
		NameScope _scope2 = val9;
		NameScope _scope3 = val9;
		NameScope _scope4 = val9;
		NameScope _scope5 = val9;
		NameScope _scope6 = val9;
		NameScope _scope7 = val9;
		NameScope _scope8 = val9;
		NameScope _scope9 = val9;
		NameScope _scope10 = val9;
		NameScope _scope11 = val9;
		NameScope _scope12 = val9;
		NameScope _scope13 = val9;
		NameScope _scope14 = val9;
		NameScope _scope15 = val9;
		NameScope _scope16 = val9;
		NameScope _scope17 = val9;
		NameScope _scope18 = val9;
		NameScope _scope19 = val9;
		NameScope _scope20 = val9;
		NameScope _scope21 = val9;
		NameScope _scope22 = val9;
		NameScope _scope23 = val9;
		NameScope _scope24 = val9;
		NameScope _scope25 = val9;
		NameScope _scope26 = val9;
		NameScope _scope27 = val9;
		NameScope _scope28 = val9;
		object[] array2 = new object[0 + 4];
		array2[0] = val6;
		array2[1] = val7;
		array2[2] = val8;
		array2[3] = tool_TongJi;
		object[] parentValues = array2;
		Tool_TongJi root = tool_TongJi;
		((ElementTemplate)val6).LoadTemplate = () =>
		{
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Expected Obj, but got Unknown
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Expected Obj, but got Unknown
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Expected Obj, but got Unknown
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Expected Obj, but got Unknown
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Expected Obj, but got Unknown
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			//IL_0194: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b8: Expected Obj, but got Unknown
			//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bd: Expected Obj, but got Unknown
			//IL_01c2: Expected Obj, but got Unknown
			//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0205: Unknown result type (might be due to invalid IL or missing references)
			//IL_0215: Unknown result type (might be due to invalid IL or missing references)
			//IL_0225: Unknown result type (might be due to invalid IL or missing references)
			//IL_0235: Unknown result type (might be due to invalid IL or missing references)
			//IL_0245: Unknown result type (might be due to invalid IL or missing references)
			//IL_0255: Unknown result type (might be due to invalid IL or missing references)
			//IL_0279: Expected Obj, but got Unknown
			//IL_0274: Unknown result type (might be due to invalid IL or missing references)
			//IL_027e: Expected Obj, but got Unknown
			//IL_0283: Expected Obj, but got Unknown
			NameScope val21 = _scope0;
			NameScope val22 = _scope1;
			NameScope val23 = _scope2;
			NameScope val24 = _scope3;
			NameScope val25 = _scope4;
			NameScope val26 = _scope5;
			NameScope val27 = _scope6;
			NameScope val28 = _scope7;
			NameScope val29 = _scope8;
			NameScope val30 = _scope9;
			NameScope val31 = _scope10;
			NameScope val32 = _scope11;
			NameScope val33 = _scope12;
			NameScope val34 = _scope13;
			NameScope val35 = _scope14;
			NameScope val36 = _scope15;
			NameScope val37 = _scope16;
			NameScope val38 = _scope17;
			NameScope val39 = _scope18;
			NameScope val40 = _scope19;
			NameScope val41 = _scope20;
			NameScope val42 = _scope21;
			NameScope val43 = _scope22;
			NameScope val44 = _scope23;
			NameScope val45 = _scope24;
			NameScope val46 = _scope25;
			NameScope val47 = _scope26;
			NameScope val48 = _scope27;
			NameScope val49 = _scope28;
			BindingExtension val50 = new BindingExtension();
			BindingExtension val51 = new BindingExtension();
			DataTemplate val52 = new DataTemplate();
			Grid val53 = new Grid();
			NameScope val54 = new NameScope();
			NameScope.SetNameScope((BindableObject)(object)val53, (INameScope)(object)val54);
			val50.Path = "ColumnDefinitions";
			XamlServiceProvider val55 = new XamlServiceProvider();
			Type? typeFromHandle5 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val56 = new XmlNamespaceResolver();
			val56.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val56.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val56.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
			val56.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			val56.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
			val56.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
			val56.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
			val55.Add(typeFromHandle5, (object)new XamlTypeResolver((IXmlNamespaceResolver)val56, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_12).Assembly));
			BindingBase val57 = ((IMarkupExtension<BindingBase>)(object)val50).ProvideValue((IServiceProvider)val55);
			((BindableObject)val53).SetBinding(Grid.ColumnDefinitionsProperty, val57);
			val51.Path = "CategorySelectedInfos";
			XamlServiceProvider val58 = new XamlServiceProvider();
			Type? typeFromHandle6 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val59 = new XmlNamespaceResolver();
			val59.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val59.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val59.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
			val59.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			val59.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
			val59.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
			val59.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
			val58.Add(typeFromHandle6, (object)new XamlTypeResolver((IXmlNamespaceResolver)val59, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_12).Assembly));
			BindingBase val60 = ((IMarkupExtension<BindingBase>)(object)val51).ProvideValue((IServiceProvider)val58);
			((BindableObject)val53).SetBinding(BindableLayout.ItemsSourceProperty, val60);
			NameScope _scope29 = val21;
			NameScope _scope30 = val22;
			NameScope _scope31 = val23;
			NameScope _scope32 = val24;
			NameScope _scope33 = val25;
			NameScope _scope34 = val26;
			NameScope _scope35 = val27;
			NameScope _scope36 = val28;
			NameScope _scope37 = val29;
			NameScope _scope38 = val30;
			NameScope _scope39 = val31;
			NameScope _scope40 = val32;
			NameScope _scope41 = val33;
			NameScope _scope42 = val34;
			NameScope _scope43 = val35;
			NameScope _scope44 = val36;
			NameScope _scope45 = val37;
			NameScope _scope46 = val38;
			NameScope _scope47 = val39;
			NameScope _scope48 = val40;
			NameScope _scope49 = val41;
			NameScope _scope50 = val42;
			NameScope _scope51 = val43;
			NameScope _scope52 = val44;
			NameScope _scope53 = val45;
			NameScope _scope54 = val46;
			NameScope _scope55 = val47;
			NameScope _scope56 = val48;
			NameScope _scope57 = val49;
			NameScope _scope58 = val54;
			NameScope _scope59 = val54;
			NameScope _scope60 = val54;
			NameScope _scope61 = val54;
			NameScope _scope62 = val54;
			NameScope _scope63 = val54;
			int length;
			object[] array3 = new object[(length = parentValues.Length) + 2];
			Array.Copy(parentValues, 0, array3, 2, length);
			array3[0] = val52;
			array3[1] = val53;
			object[] parentValues2 = array3;
			Tool_TongJi root2 = root;
			((ElementTemplate)val52).LoadTemplate = () =>
			{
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
				//IL_013f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0146: Expected Obj, but got Unknown
				//IL_015d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0162: Unknown result type (might be due to invalid IL or missing references)
				//IL_016d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0172: Unknown result type (might be due to invalid IL or missing references)
				//IL_0182: Unknown result type (might be due to invalid IL or missing references)
				//IL_0192: Unknown result type (might be due to invalid IL or missing references)
				//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
				//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
				//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
				//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
				//IL_01f6: Expected Obj, but got Unknown
				//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
				//IL_01fb: Expected Obj, but got Unknown
				//IL_0200: Expected Obj, but got Unknown
				//IL_021e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0223: Unknown result type (might be due to invalid IL or missing references)
				//IL_022e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0233: Unknown result type (might be due to invalid IL or missing references)
				//IL_0243: Unknown result type (might be due to invalid IL or missing references)
				//IL_0253: Unknown result type (might be due to invalid IL or missing references)
				//IL_0263: Unknown result type (might be due to invalid IL or missing references)
				//IL_0273: Unknown result type (might be due to invalid IL or missing references)
				//IL_0283: Unknown result type (might be due to invalid IL or missing references)
				//IL_0293: Unknown result type (might be due to invalid IL or missing references)
				//IL_02b7: Expected Obj, but got Unknown
				//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
				//IL_02bc: Expected Obj, but got Unknown
				//IL_02c1: Expected Obj, but got Unknown
				//IL_02df: Unknown result type (might be due to invalid IL or missing references)
				//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
				//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
				//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
				//IL_0304: Unknown result type (might be due to invalid IL or missing references)
				//IL_0314: Unknown result type (might be due to invalid IL or missing references)
				//IL_0324: Unknown result type (might be due to invalid IL or missing references)
				//IL_0334: Unknown result type (might be due to invalid IL or missing references)
				//IL_0344: Unknown result type (might be due to invalid IL or missing references)
				//IL_0354: Unknown result type (might be due to invalid IL or missing references)
				//IL_0378: Expected Obj, but got Unknown
				//IL_0373: Unknown result type (might be due to invalid IL or missing references)
				//IL_037d: Expected Obj, but got Unknown
				//IL_0382: Expected Obj, but got Unknown
				//IL_03a0: Unknown result type (might be due to invalid IL or missing references)
				//IL_03a5: Unknown result type (might be due to invalid IL or missing references)
				//IL_03b0: Unknown result type (might be due to invalid IL or missing references)
				//IL_03b5: Unknown result type (might be due to invalid IL or missing references)
				//IL_03c5: Unknown result type (might be due to invalid IL or missing references)
				//IL_03d5: Unknown result type (might be due to invalid IL or missing references)
				//IL_03e5: Unknown result type (might be due to invalid IL or missing references)
				//IL_03f5: Unknown result type (might be due to invalid IL or missing references)
				//IL_0405: Unknown result type (might be due to invalid IL or missing references)
				//IL_0415: Unknown result type (might be due to invalid IL or missing references)
				//IL_0439: Expected Obj, but got Unknown
				//IL_0434: Unknown result type (might be due to invalid IL or missing references)
				//IL_043e: Expected Obj, but got Unknown
				//IL_0443: Expected Obj, but got Unknown
				NameScope val61 = _scope29;
				NameScope val62 = _scope30;
				NameScope val63 = _scope31;
				NameScope val64 = _scope32;
				NameScope val65 = _scope33;
				NameScope val66 = _scope34;
				NameScope val67 = _scope35;
				NameScope val68 = _scope36;
				NameScope val69 = _scope37;
				NameScope val70 = _scope38;
				NameScope val71 = _scope39;
				NameScope val72 = _scope40;
				NameScope val73 = _scope41;
				NameScope val74 = _scope42;
				NameScope val75 = _scope43;
				NameScope val76 = _scope44;
				NameScope val77 = _scope45;
				NameScope val78 = _scope46;
				NameScope val79 = _scope47;
				NameScope val80 = _scope48;
				NameScope val81 = _scope49;
				NameScope val82 = _scope50;
				NameScope val83 = _scope51;
				NameScope val84 = _scope52;
				NameScope val85 = _scope53;
				NameScope val86 = _scope54;
				NameScope val87 = _scope55;
				NameScope val88 = _scope56;
				NameScope val89 = _scope57;
				NameScope val90 = _scope58;
				NameScope val91 = _scope59;
				NameScope val92 = _scope60;
				NameScope val93 = _scope61;
				NameScope val94 = _scope62;
				NameScope val95 = _scope63;
				BindingExtension val96 = new BindingExtension();
				BindingExtension val97 = new BindingExtension();
				BindingExtension val98 = new BindingExtension();
				BindingExtension val99 = new BindingExtension();
				DataTemplate val100 = new DataTemplate();
				UniformItemsLayout val101 = new UniformItemsLayout();
				NameScope val102 = new NameScope();
				NameScope.SetNameScope((BindableObject)(object)val101, (INameScope)(object)val102);
				val96.Path = "Show";
				XamlServiceProvider val103 = new XamlServiceProvider();
				Type? typeFromHandle7 = typeof(IXamlTypeResolver);
				XmlNamespaceResolver val104 = new XmlNamespaceResolver();
				val104.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
				val104.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
				val104.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
				val104.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
				val104.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
				val104.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
				val104.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
				val103.Add(typeFromHandle7, (object)new XamlTypeResolver((IXmlNamespaceResolver)val104, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_12._003CLoadDataTemplate_003E_anonXamlCDataTemplate_13).Assembly));
				BindingBase val105 = ((IMarkupExtension<BindingBase>)(object)val96).ProvideValue((IServiceProvider)val103);
				((BindableObject)val101).SetBinding(VisualElement.IsVisibleProperty, val105);
				val97.Path = "MaxColumns";
				XamlServiceProvider val106 = new XamlServiceProvider();
				Type? typeFromHandle8 = typeof(IXamlTypeResolver);
				XmlNamespaceResolver val107 = new XmlNamespaceResolver();
				val107.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
				val107.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
				val107.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
				val107.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
				val107.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
				val107.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
				val107.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
				val106.Add(typeFromHandle8, (object)new XamlTypeResolver((IXmlNamespaceResolver)val107, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_12._003CLoadDataTemplate_003E_anonXamlCDataTemplate_13).Assembly));
				BindingBase val108 = ((IMarkupExtension<BindingBase>)(object)val97).ProvideValue((IServiceProvider)val106);
				((BindableObject)val101).SetBinding(UniformItemsLayout.MaxColumnsProperty, val108);
				val98.Path = "Column";
				XamlServiceProvider val109 = new XamlServiceProvider();
				Type? typeFromHandle9 = typeof(IXamlTypeResolver);
				XmlNamespaceResolver val110 = new XmlNamespaceResolver();
				val110.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
				val110.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
				val110.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
				val110.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
				val110.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
				val110.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
				val110.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
				val109.Add(typeFromHandle9, (object)new XamlTypeResolver((IXmlNamespaceResolver)val110, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_12._003CLoadDataTemplate_003E_anonXamlCDataTemplate_13).Assembly));
				BindingBase val111 = ((IMarkupExtension<BindingBase>)(object)val98).ProvideValue((IServiceProvider)val109);
				((BindableObject)val101).SetBinding(Grid.ColumnProperty, val111);
				val99.Path = "Categorys";
				XamlServiceProvider val112 = new XamlServiceProvider();
				Type? typeFromHandle10 = typeof(IXamlTypeResolver);
				XmlNamespaceResolver val113 = new XmlNamespaceResolver();
				val113.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
				val113.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
				val113.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
				val113.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
				val113.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
				val113.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
				val113.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
				val112.Add(typeFromHandle10, (object)new XamlTypeResolver((IXmlNamespaceResolver)val113, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_12._003CLoadDataTemplate_003E_anonXamlCDataTemplate_13).Assembly));
				BindingBase val114 = ((IMarkupExtension<BindingBase>)(object)val99).ProvideValue((IServiceProvider)val112);
				((BindableObject)val101).SetBinding(BindableLayout.ItemsSourceProperty, val114);
				NameScope _scope64 = val61;
				NameScope _scope65 = val62;
				NameScope _scope66 = val63;
				NameScope _scope67 = val64;
				NameScope _scope68 = val65;
				NameScope _scope69 = val66;
				NameScope _scope70 = val67;
				NameScope _scope71 = val68;
				NameScope _scope72 = val69;
				NameScope _scope73 = val70;
				NameScope _scope74 = val71;
				NameScope _scope75 = val72;
				NameScope _scope76 = val73;
				NameScope _scope77 = val74;
				NameScope _scope78 = val75;
				NameScope _scope79 = val76;
				NameScope _scope80 = val77;
				NameScope _scope81 = val78;
				NameScope _scope82 = val79;
				NameScope _scope83 = val80;
				NameScope _scope84 = val81;
				NameScope _scope85 = val82;
				NameScope _scope86 = val83;
				NameScope _scope87 = val84;
				NameScope _scope88 = val85;
				NameScope _scope89 = val86;
				NameScope _scope90 = val87;
				NameScope _scope91 = val88;
				NameScope _scope92 = val89;
				NameScope _scope93 = val90;
				NameScope _scope94 = val91;
				NameScope _scope95 = val92;
				NameScope _scope96 = val93;
				NameScope _scope97 = val94;
				NameScope _scope98 = val95;
				NameScope _scope99 = val102;
				NameScope _scope100 = val102;
				NameScope _scope101 = val102;
				NameScope _scope102 = val102;
				NameScope _scope103 = val102;
				NameScope _scope104 = val102;
				NameScope _scope105 = val102;
				NameScope _scope106 = val102;
				NameScope _scope107 = val102;
				NameScope _scope108 = val102;
				int length2;
				object[] array4 = new object[(length2 = parentValues2.Length) + 2];
				Array.Copy(parentValues2, 0, array4, 2, length2);
				array4[0] = val100;
				array4[1] = val101;
				object[] parentValues3 = array4;
				Tool_TongJi root3 = root2;
				((ElementTemplate)val100).LoadTemplate = () =>
				{
					//IL_0165: Unknown result type (might be due to invalid IL or missing references)
					//IL_016c: Expected Obj, but got Unknown
					//IL_0173: Unknown result type (might be due to invalid IL or missing references)
					//IL_017a: Expected Obj, but got Unknown
					//IL_0185: Unknown result type (might be due to invalid IL or missing references)
					//IL_018a: Unknown result type (might be due to invalid IL or missing references)
					//IL_0195: Unknown result type (might be due to invalid IL or missing references)
					//IL_019a: Unknown result type (might be due to invalid IL or missing references)
					//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
					//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
					//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
					//IL_01da: Unknown result type (might be due to invalid IL or missing references)
					//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
					//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
					//IL_021e: Expected Obj, but got Unknown
					//IL_0219: Unknown result type (might be due to invalid IL or missing references)
					//IL_0223: Expected Obj, but got Unknown
					//IL_0228: Expected Obj, but got Unknown
					NameScope val115 = _scope64;
					NameScope val116 = _scope65;
					NameScope val117 = _scope66;
					NameScope val118 = _scope67;
					NameScope val119 = _scope68;
					NameScope val120 = _scope69;
					NameScope val121 = _scope70;
					NameScope val122 = _scope71;
					NameScope val123 = _scope72;
					NameScope val124 = _scope73;
					NameScope val125 = _scope74;
					NameScope val126 = _scope75;
					NameScope val127 = _scope76;
					NameScope val128 = _scope77;
					NameScope val129 = _scope78;
					NameScope val130 = _scope79;
					NameScope val131 = _scope80;
					NameScope val132 = _scope81;
					NameScope val133 = _scope82;
					NameScope val134 = _scope83;
					NameScope val135 = _scope84;
					NameScope val136 = _scope85;
					NameScope val137 = _scope86;
					NameScope val138 = _scope87;
					NameScope val139 = _scope88;
					NameScope val140 = _scope89;
					NameScope val141 = _scope90;
					NameScope val142 = _scope91;
					NameScope val143 = _scope92;
					NameScope val144 = _scope93;
					NameScope val145 = _scope94;
					NameScope val146 = _scope95;
					NameScope val147 = _scope96;
					NameScope val148 = _scope97;
					NameScope val149 = _scope98;
					NameScope val150 = _scope99;
					NameScope val151 = _scope100;
					NameScope val152 = _scope101;
					NameScope val153 = _scope102;
					NameScope val154 = _scope103;
					NameScope val155 = _scope104;
					NameScope val156 = _scope105;
					NameScope val157 = _scope106;
					NameScope val158 = _scope107;
					NameScope val159 = _scope108;
					BindingExtension val160 = new BindingExtension();
					CategoryView_TongJi categoryView_TongJi = new CategoryView_TongJi();
					NameScope val161 = new NameScope();
					NameScope.SetNameScope((BindableObject)(object)categoryView_TongJi, (INameScope)(object)val161);
					XamlServiceProvider val162 = new XamlServiceProvider();
					Type? typeFromHandle11 = typeof(IXamlTypeResolver);
					XmlNamespaceResolver val163 = new XmlNamespaceResolver();
					val163.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
					val163.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
					val163.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
					val163.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
					val163.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
					val163.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
					val163.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
					val162.Add(typeFromHandle11, (object)new XamlTypeResolver((IXmlNamespaceResolver)val163, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_12._003CLoadDataTemplate_003E_anonXamlCDataTemplate_13._003CLoadDataTemplate_003E_anonXamlCDataTemplate_14).Assembly));
					BindingBase val164 = ((IMarkupExtension<BindingBase>)(object)val160).ProvideValue((IServiceProvider)val162);
					((BindableObject)categoryView_TongJi).SetBinding(BindableObject.BindingContextProperty, val164);
					return categoryView_TongJi;
				};
				((BindableObject)val101).SetValue(BindableLayout.ItemTemplateProperty, (object)val100);
				return val101;
			};
			((BindableObject)val53).SetValue(BindableLayout.ItemTemplateProperty, (object)val52);
			return val53;
		};
		((BindableObject)val7).SetValue(ItemsView.ItemTemplateProperty, (object)val6);
		((Layout)val8).Children.Add((IView)(object)val7);
		((BindableObject)tool_TongJi).SetValue(ContentView.ContentProperty, (object)val8);
	}
}
