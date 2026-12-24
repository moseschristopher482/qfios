using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using System.Xml;
using Microsoft.Maui;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;
using Microsoft.Maui.Graphics;
using QFApp.Services.HeCai.MiniJSON;
using QFApp.Services.HeCai.mvcs.controller;
using QFApp.Services.HeCai.mvcs.controller.tm_tool;
using QFApp.Services.HeCai.mvcs.model;
using QFApp.Services.HeCai.mvcs.model.tm_tool;
using QFApp.Services.HeCai.utils;

using QFApp.Services.HeCai;
namespace QFApp.Pages.HeCai;

[XamlFilePath("mvcs\\view\\pages\\MemoTiaomaPage.xaml")]
public class MemoTiaomaPage : ContentPage
{
	[CompilerGenerated]
	internal sealed class _003CInitializeComponent_003E_anonXamlCDataTemplate_0
	{
		internal object[] parentValues;

		internal MemoTiaomaPage root;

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

		internal NameScope _scope45;

		internal NameScope _scope46;

		internal NameScope _scope47;

		internal NameScope _scope48;

		internal NameScope _scope49;

		internal NameScope _scope50;

		internal NameScope _scope51;

		internal NameScope _scope52;

		internal object LoadDataTemplate()
		{
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ac: Expected Obj, but got Unknown
			//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b3: Expected Obj, but got Unknown
			//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ba: Expected Obj, but got Unknown
			//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c1: Expected Obj, but got Unknown
			//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c8: Expected Obj, but got Unknown
			//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cf: Expected Obj, but got Unknown
			//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d6: Expected Obj, but got Unknown
			//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dd: Expected Obj, but got Unknown
			//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e4: Expected Obj, but got Unknown
			//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01eb: Expected Obj, but got Unknown
			//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f2: Expected Obj, but got Unknown
			//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f9: Expected Obj, but got Unknown
			//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0200: Expected Obj, but got Unknown
			//IL_0200: Unknown result type (might be due to invalid IL or missing references)
			//IL_0207: Expected Obj, but got Unknown
			//IL_0207: Unknown result type (might be due to invalid IL or missing references)
			//IL_020e: Expected Obj, but got Unknown
			//IL_020e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0215: Expected Obj, but got Unknown
			//IL_0215: Unknown result type (might be due to invalid IL or missing references)
			//IL_021c: Expected Obj, but got Unknown
			//IL_021c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0223: Expected Obj, but got Unknown
			//IL_0223: Unknown result type (might be due to invalid IL or missing references)
			//IL_022a: Expected Obj, but got Unknown
			//IL_022a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0231: Expected Obj, but got Unknown
			//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_0303: Unknown result type (might be due to invalid IL or missing references)
			//IL_030d: Expected Obj, but got Unknown
			//IL_031d: Unknown result type (might be due to invalid IL or missing references)
			//IL_035a: Unknown result type (might be due to invalid IL or missing references)
			//IL_035f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0365: Expected Obj, but got Unknown
			//IL_0367: Unknown result type (might be due to invalid IL or missing references)
			//IL_036c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0372: Expected Obj, but got Unknown
			//IL_0372: Unknown result type (might be due to invalid IL or missing references)
			//IL_037c: Expected Obj, but got Unknown
			//IL_038a: Unknown result type (might be due to invalid IL or missing references)
			//IL_038f: Unknown result type (might be due to invalid IL or missing references)
			//IL_039a: Unknown result type (might be due to invalid IL or missing references)
			//IL_039f: Unknown result type (might be due to invalid IL or missing references)
			//IL_03af: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d3: Expected Obj, but got Unknown
			//IL_03ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d8: Expected Obj, but got Unknown
			//IL_03dd: Expected Obj, but got Unknown
			//IL_0405: Unknown result type (might be due to invalid IL or missing references)
			//IL_041b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0455: Unknown result type (might be due to invalid IL or missing references)
			//IL_048c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0491: Unknown result type (might be due to invalid IL or missing references)
			//IL_049c: Unknown result type (might be due to invalid IL or missing references)
			//IL_04a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_04b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_04d5: Expected Obj, but got Unknown
			//IL_04d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_04da: Expected Obj, but got Unknown
			//IL_04df: Expected Obj, but got Unknown
			//IL_0524: Unknown result type (might be due to invalid IL or missing references)
			//IL_052e: Expected Obj, but got Unknown
			//IL_0535: Unknown result type (might be due to invalid IL or missing references)
			//IL_054b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0585: Unknown result type (might be due to invalid IL or missing references)
			//IL_0617: Unknown result type (might be due to invalid IL or missing references)
			//IL_0651: Unknown result type (might be due to invalid IL or missing references)
			//IL_066e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0673: Unknown result type (might be due to invalid IL or missing references)
			//IL_0728: Unknown result type (might be due to invalid IL or missing references)
			//IL_072d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0730: Expected Obj, but got Unknown
			//IL_0735: Expected Obj, but got Unknown
			//IL_0735: Unknown result type (might be due to invalid IL or missing references)
			//IL_0747: Unknown result type (might be due to invalid IL or missing references)
			//IL_075e: Expected Obj, but got Unknown
			//IL_0777: Unknown result type (might be due to invalid IL or missing references)
			//IL_077c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0787: Unknown result type (might be due to invalid IL or missing references)
			//IL_078c: Unknown result type (might be due to invalid IL or missing references)
			//IL_079c: Unknown result type (might be due to invalid IL or missing references)
			//IL_07c0: Expected Obj, but got Unknown
			//IL_07bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_07c5: Expected Obj, but got Unknown
			//IL_07ca: Expected Obj, but got Unknown
			//IL_07e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_07ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_07f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_07fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_080d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0831: Expected Obj, but got Unknown
			//IL_082c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0836: Expected Obj, but got Unknown
			//IL_083b: Expected Obj, but got Unknown
			//IL_08bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_08f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0913: Unknown result type (might be due to invalid IL or missing references)
			//IL_0918: Unknown result type (might be due to invalid IL or missing references)
			//IL_09cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_09d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_09d5: Expected Obj, but got Unknown
			//IL_09da: Expected Obj, but got Unknown
			//IL_09da: Unknown result type (might be due to invalid IL or missing references)
			//IL_09ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a03: Expected Obj, but got Unknown
			//IL_0a1c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a21: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a2c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a31: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a41: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a65: Expected Obj, but got Unknown
			//IL_0a60: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a6a: Expected Obj, but got Unknown
			//IL_0a6f: Expected Obj, but got Unknown
			//IL_0a8d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a92: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a9d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0aa2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0ab2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0ad6: Expected Obj, but got Unknown
			//IL_0ad1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0adb: Expected Obj, but got Unknown
			//IL_0ae0: Expected Obj, but got Unknown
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
			NameScope val46 = _scope45;
			NameScope val47 = _scope46;
			NameScope val48 = _scope47;
			NameScope val49 = _scope48;
			NameScope val50 = _scope49;
			NameScope val51 = _scope50;
			NameScope val52 = _scope51;
			NameScope val53 = _scope52;
			BoxView val54 = new BoxView();
			BindingExtension val55 = new BindingExtension();
			Label val56 = new Label();
			BindingExtension val57 = new BindingExtension();
			Label val58 = new Label();
			Grid val59 = new Grid();
			ReferenceExtension val60 = new ReferenceExtension();
			BindingExtension val61 = new BindingExtension();
			BindingExtension val62 = new BindingExtension();
			TapGestureRecognizer val63 = new TapGestureRecognizer();
			Button val64 = new Button();
			ReferenceExtension val65 = new ReferenceExtension();
			BindingExtension val66 = new BindingExtension();
			BindingExtension val67 = new BindingExtension();
			TapGestureRecognizer val68 = new TapGestureRecognizer();
			Button val69 = new Button();
			VerticalStackLayout val70 = new VerticalStackLayout();
			Grid val71 = new Grid();
			Grid val72 = new Grid();
			NameScope val73 = new NameScope();
			NameScope.SetNameScope((BindableObject)(object)val72, (INameScope)(object)val73);
			((Element)val54).transientNamescope = (INameScope)(object)val73;
			((Element)val71).transientNamescope = (INameScope)(object)val73;
			((Element)val59).transientNamescope = (INameScope)(object)val73;
			((Element)val56).transientNamescope = (INameScope)(object)val73;
			((Element)val58).transientNamescope = (INameScope)(object)val73;
			((Element)val70).transientNamescope = (INameScope)(object)val73;
			((Element)val64).transientNamescope = (INameScope)(object)val73;
			((Element)val63).transientNamescope = (INameScope)(object)val73;
			((Element)val69).transientNamescope = (INameScope)(object)val73;
			((Element)val68).transientNamescope = (INameScope)(object)val73;
			((BindableObject)val72).SetValue(View.MarginProperty, (object)new Thickness(20.0, 10.0, 20.0, 0.0));
			((BindableObject)val72).SetValue(VisualElement.MaximumWidthRequestProperty, (object)800.0);
			((BindableObject)val54).SetValue(BoxView.ColorProperty, (object)new Color(128f / 255f, 128f / 255f, 128f / 255f, 76f / 255f));
			((BindableObject)val54).SetValue(BoxView.CornerRadiusProperty, (object)new CornerRadius(5.0));
			((BindableObject)val54).SetValue(VisualElement.BackgroundColorProperty, (object)Colors.Transparent);
			((Layout)val72).Children.Add((IView)(object)val54);
			((BindableObject)val71).SetValue(Grid.ColumnDefinitionsProperty, (object)new ColumnDefinitionCollection(new ColumnDefinition[2]
			{
				new ColumnDefinition(GridLength.Star),
				new ColumnDefinition(GridLength.Auto)
			}));
			val55.Path = "Title";
			XamlServiceProvider val74 = new XamlServiceProvider();
			Type? typeFromHandle = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val75 = new XmlNamespaceResolver();
			val75.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val75.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val74.Add(typeFromHandle, (object)new XamlTypeResolver((IXmlNamespaceResolver)val75, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_0).Assembly));
			BindingBase val76 = ((IMarkupExtension<BindingBase>)(object)val55).ProvideValue((IServiceProvider)val74);
			((BindableObject)val56).SetBinding(Label.TextProperty, val76);
			((BindableObject)val56).SetValue(Label.TextColorProperty, (object)Colors.LightSlateGray);
			((BindableObject)val56).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.Start);
			((BindableObject)val56).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
			((BindableObject)val56).SetValue(View.MarginProperty, (object)new Thickness(10.0, 0.0, 0.0, 10.0));
			((Layout)val59).Children.Add((IView)(object)val56);
			val57.StringFormat = "{0:yy月M月d日H:mm:ss}";
			val57.Path = "CreatedAt";
			XamlServiceProvider val77 = new XamlServiceProvider();
			Type? typeFromHandle2 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val78 = new XmlNamespaceResolver();
			val78.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val78.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val77.Add(typeFromHandle2, (object)new XamlTypeResolver((IXmlNamespaceResolver)val78, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_0).Assembly));
			BindingBase val79 = ((IMarkupExtension<BindingBase>)(object)val57).ProvideValue((IServiceProvider)val77);
			((BindableObject)val58).SetBinding(Label.TextProperty, val79);
			((BindableObject)val58).SetValue(Label.FontSizeProperty, (object)8.0);
			((BindableObject)val58).SetValue(Label.TextColorProperty, (object)new Color(139f / 255f, 0f, 0f, 0.8f));
			((BindableObject)val58).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.End);
			((BindableObject)val58).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.End);
			((BindableObject)val58).SetValue(View.MarginProperty, (object)new Thickness(0.0, 0.0, 10.0, 2.0));
			((Layout)val59).Children.Add((IView)(object)val58);
			((Layout)val71).Children.Add((IView)(object)val59);
			((BindableObject)val70).SetValue(Grid.ColumnProperty, (object)1);
			((BindableObject)val64).SetValue(Button.TextProperty, (object)"选择");
			((BindableObject)val64).SetValue(Button.CornerRadiusProperty, (object)0);
			((BindableObject)val64).SetValue(VisualElement.BackgroundProperty, (object)Brush.Green);
			((BindableObject)val64).SetValue(Button.TextColorProperty, (object)Colors.White);
			((BindableObject)val64).SetValue(View.MarginProperty, (object)new Thickness(2.0));
			((BindableObject)val64).SetValue(Button.PaddingProperty, (object)new Thickness(5.0, 0.0, 5.0, 0.0));
			val60.Name = "me";
			XamlServiceProvider val80 = new XamlServiceProvider();
			Type? typeFromHandle3 = typeof(IProvideValueTarget);
			int length;
			object[] array = new object[(length = parentValues.Length) + 6];
			Array.Copy(parentValues, 0, array, 6, length);
			array[0] = val61;
			array[1] = val63;
			array[2] = val64;
			array[3] = val70;
			array[4] = val71;
			array[5] = val72;
			SimpleValueTargetProvider val81 = new SimpleValueTargetProvider(array, (object)typeof(BindingExtension).GetRuntimeProperty("Source"), (INameScope[])(object)new NameScope[13]
			{
				val73, val73, val73, val73, val73, val73, val73, val53, val48, val47,
				val37, val7, val
			}, (object)root);
			object obj = (object)val81;
			val80.Add(typeFromHandle3, (object)val81);
			val80.Add(typeof(IReferenceProvider), obj);
			val80.Add(typeof(IRootObjectProvider), obj);
			object source = ((IMarkupExtension)val60).ProvideValue((IServiceProvider)val80);
			val61.Source = source;
			val61.Path = "SelectCommand";
			XamlServiceProvider val82 = new XamlServiceProvider();
			Type? typeFromHandle4 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val83 = new XmlNamespaceResolver();
			val83.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val83.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val82.Add(typeFromHandle4, (object)new XamlTypeResolver((IXmlNamespaceResolver)val83, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_0).Assembly));
			BindingBase val84 = ((IMarkupExtension<BindingBase>)(object)val61).ProvideValue((IServiceProvider)val82);
			((BindableObject)val63).SetBinding(TapGestureRecognizer.CommandProperty, val84);
			val62.Path = ".";
			XamlServiceProvider val85 = new XamlServiceProvider();
			Type? typeFromHandle5 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val86 = new XmlNamespaceResolver();
			val86.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val86.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val85.Add(typeFromHandle5, (object)new XamlTypeResolver((IXmlNamespaceResolver)val86, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_0).Assembly));
			BindingBase val87 = ((IMarkupExtension<BindingBase>)(object)val62).ProvideValue((IServiceProvider)val85);
			((BindableObject)val63).SetBinding(TapGestureRecognizer.CommandParameterProperty, val87);
			((View)val64).GestureRecognizers.Add((IGestureRecognizer)(object)val63);
			((Layout)val70).Children.Add((IView)(object)val64);
			((BindableObject)val69).SetValue(Button.TextProperty, (object)"删除");
			((BindableObject)val69).SetValue(Button.CornerRadiusProperty, (object)0);
			((BindableObject)val69).SetValue(VisualElement.BackgroundProperty, (object)Brush.DarkRed);
			((BindableObject)val69).SetValue(Button.TextColorProperty, (object)Colors.White);
			((BindableObject)val69).SetValue(View.MarginProperty, (object)new Thickness(2.0));
			((BindableObject)val69).SetValue(Button.PaddingProperty, (object)new Thickness(5.0, 0.0, 5.0, 0.0));
			val65.Name = "me";
			XamlServiceProvider val88 = new XamlServiceProvider();
			Type? typeFromHandle6 = typeof(IProvideValueTarget);
			int length2;
			object[] array2 = new object[(length2 = parentValues.Length) + 6];
			Array.Copy(parentValues, 0, array2, 6, length2);
			array2[0] = val66;
			array2[1] = val68;
			array2[2] = val69;
			array2[3] = val70;
			array2[4] = val71;
			array2[5] = val72;
			SimpleValueTargetProvider val89 = new SimpleValueTargetProvider(array2, (object)typeof(BindingExtension).GetRuntimeProperty("Source"), (INameScope[])(object)new NameScope[13]
			{
				val73, val73, val73, val73, val73, val73, val73, val53, val48, val47,
				val37, val7, val
			}, (object)root);
			object obj2 = (object)val89;
			val88.Add(typeFromHandle6, (object)val89);
			val88.Add(typeof(IReferenceProvider), obj2);
			val88.Add(typeof(IRootObjectProvider), obj2);
			object source2 = ((IMarkupExtension)val65).ProvideValue((IServiceProvider)val88);
			val66.Source = source2;
			val66.Path = "DelCommand";
			XamlServiceProvider val90 = new XamlServiceProvider();
			Type? typeFromHandle7 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val91 = new XmlNamespaceResolver();
			val91.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val91.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val90.Add(typeFromHandle7, (object)new XamlTypeResolver((IXmlNamespaceResolver)val91, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_0).Assembly));
			BindingBase val92 = ((IMarkupExtension<BindingBase>)(object)val66).ProvideValue((IServiceProvider)val90);
			((BindableObject)val68).SetBinding(TapGestureRecognizer.CommandProperty, val92);
			val67.Path = ".";
			XamlServiceProvider val93 = new XamlServiceProvider();
			Type? typeFromHandle8 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val94 = new XmlNamespaceResolver();
			val94.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val94.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val93.Add(typeFromHandle8, (object)new XamlTypeResolver((IXmlNamespaceResolver)val94, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_0).Assembly));
			BindingBase val95 = ((IMarkupExtension<BindingBase>)(object)val67).ProvideValue((IServiceProvider)val93);
			((BindableObject)val68).SetBinding(TapGestureRecognizer.CommandParameterProperty, val95);
			((View)val69).GestureRecognizers.Add((IGestureRecognizer)(object)val68);
			((Layout)val70).Children.Add((IView)(object)val69);
			((Layout)val71).Children.Add((IView)(object)val70);
			((Layout)val72).Children.Add((IView)(object)val71);
			return val72;
		}
	}

	public static readonly BindableProperty ItemsProperty = BindableProperty.Create("Items", typeof(ObservableCollection<TiaoMaGroupOptionItem>), typeof(MemoTiaomaPage), (object)new ObservableCollection<TiaoMaGroupOptionItem>(), (BindingMode)1);

	public static readonly BindableProperty LoadingProperty = BindableProperty.Create("Loading", typeof(bool), typeof(MemoTiaomaPage), (object)false, (BindingMode)1);

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ContentPage me;

	public bool Loading
	{
		get
		{
			return (bool)GetValue(LoadingProperty);
		}
		set
		{
			SetValue(LoadingProperty, (object)value);
		}
	}

	public ObservableCollection<TiaoMaGroupOptionItem> Items
	{
		get
		{
			return (ObservableCollection<TiaoMaGroupOptionItem>)GetValue(ItemsProperty);
		}
		set
		{
			SetValue(ItemsProperty, (object)value);
		}
	}

	public ICommand? RefreshCommand
	{
		get
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected Obj, but got Unknown
			return (ICommand?)new Command((Action)(() =>
			{
				Reload();
			}));
		}
	}

	public ICommand? DelCommand
	{
		get
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected Obj, but got Unknown
			return (ICommand?)new Command((Action<object>)((object paramster) =>
			{
				Del((TiaoMaGroupOptionItem)((paramster is TiaoMaGroupOptionItem) ? paramster : null));
			}));
		}
	}

	public ICommand? SelectCommand
	{
		get
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected Obj, but got Unknown
			return (ICommand?)new Command((Action<object>)((object paramster) =>
			{
				Select((TiaoMaGroupOptionItem)((paramster is TiaoMaGroupOptionItem) ? paramster : null));
			}));
		}
	}

	public MemoTiaomaPage()
	{
		InitializeComponent();
	}

	private async void handlerBackLastPage(object sender, TappedEventArgs e)
	{
		await HeCaiNav.BackAsync();
	}

	public async void Select(TiaoMaGroupOptionItem item)
	{
		TiaoMaGroupOptionItem val = await SingleInstance<__SQLiteControllerBase<TiaoMaGroupOptionItem>>.Instance.GetItemFromIdAsync(((DbBaseViewModel)item).Id);
		if (val != null)
		{
			try
			{
				string content = val.Content;
				if (!string.IsNullOrEmpty(content))
				{
					Dictionary<string, object> dictionary = Json.Deserialize(content) as Dictionary<string, object>;
					if (dictionary.ContainsKey("balls"))
					{
						BallManager.Instance.ResetBallFromMemo(dictionary["balls"] as List<object>);
						MyGlobalData.Instance.ResetZodiacCategoryFromMemo(dictionary["zodiacs"] as List<object>);
						MyGlobalData.Instance.ResetOtherCategoryFromMemo(dictionary["categorys"] as List<object>);
						TiaoMaModeController.Instance.ComputeBalls();
					}
				}
			}
			catch (Exception)
			{
			}
		}
		await HeCaiNav.BackAsync();
	}

	public async void Del(TiaoMaGroupOptionItem item)
	{
		await SingleInstance<__SQLiteControllerBase<TiaoMaGroupOptionItem>>.Instance.DeleteItemAsync(item);
		Reload();
	}

	public async void Reload()
	{
		Loading = true;
		ObservableCollection<TiaoMaGroupOptionItem> _items = new ObservableCollection<TiaoMaGroupOptionItem>();
		try
		{
			List<TiaoMaGroupOptionItem> list = await SingleInstance<__SQLiteControllerBase<TiaoMaGroupOptionItem>>.Instance.GetListAsync();
			for (int i = 0; i < list.Count; i++)
			{
				_items.Add(list[i]);
			}
		}
		catch (Exception)
		{
		}
		if (MainThread.IsMainThread)
		{
			Loading = false;
			Items = _items;
			return;
		}
		MainThread.BeginInvokeOnMainThread((Action)(() =>
		{
			Loading = false;
			Items = _items;
		}));
	}

	private async void ContentPage_Loaded(object sender, EventArgs e)
	{
		Reload();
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
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Expected Obj, but got Unknown
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Expected Obj, but got Unknown
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Expected Obj, but got Unknown
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Expected Obj, but got Unknown
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Expected Obj, but got Unknown
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_0349: Unknown result type (might be due to invalid IL or missing references)
		//IL_03db: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_043c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0441: Unknown result type (might be due to invalid IL or missing references)
		//IL_0444: Expected Obj, but got Unknown
		//IL_0449: Expected Obj, but got Unknown
		//IL_0449: Unknown result type (might be due to invalid IL or missing references)
		//IL_045b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0472: Expected Obj, but got Unknown
		//IL_048b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0490: Unknown result type (might be due to invalid IL or missing references)
		//IL_049b: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d4: Expected Obj, but got Unknown
		//IL_04cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d9: Expected Obj, but got Unknown
		//IL_04de: Expected Obj, but got Unknown
		//IL_04fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0501: Unknown result type (might be due to invalid IL or missing references)
		//IL_055d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0562: Unknown result type (might be due to invalid IL or missing references)
		//IL_0565: Expected Obj, but got Unknown
		//IL_056a: Expected Obj, but got Unknown
		//IL_056a: Unknown result type (might be due to invalid IL or missing references)
		//IL_057c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0593: Expected Obj, but got Unknown
		//IL_05ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f5: Expected Obj, but got Unknown
		//IL_05f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fa: Expected Obj, but got Unknown
		//IL_05ff: Expected Obj, but got Unknown
		//IL_061d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0622: Unknown result type (might be due to invalid IL or missing references)
		//IL_0692: Unknown result type (might be due to invalid IL or missing references)
		//IL_0697: Unknown result type (might be due to invalid IL or missing references)
		//IL_069a: Expected Obj, but got Unknown
		//IL_069f: Expected Obj, but got Unknown
		//IL_069f: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c8: Expected Obj, but got Unknown
		//IL_06e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0706: Unknown result type (might be due to invalid IL or missing references)
		//IL_072a: Expected Obj, but got Unknown
		//IL_0725: Unknown result type (might be due to invalid IL or missing references)
		//IL_072f: Expected Obj, but got Unknown
		//IL_0734: Expected Obj, but got Unknown
		Label val = new Label();
		TapGestureRecognizer val2 = new TapGestureRecognizer();
		Image val3 = new Image();
		Label val4 = new Label();
		HorizontalStackLayout val5 = new HorizontalStackLayout();
		Grid val6 = new Grid();
		ReferenceExtension val7 = new ReferenceExtension();
		BindingExtension val8 = new BindingExtension();
		ReferenceExtension val9 = new ReferenceExtension();
		BindingExtension val10 = new BindingExtension();
		ReferenceExtension val11 = new ReferenceExtension();
		BindingExtension val12 = new BindingExtension();
		DataTemplate val13 = new DataTemplate();
		VerticalStackLayout val14 = new VerticalStackLayout();
		ScrollView val15 = new ScrollView();
		RefreshView val16 = new RefreshView();
		Grid val17 = new Grid();
		MemoTiaomaPage memoTiaomaPage;
		NameScope val18 = (NameScope)(((object)NameScope.GetNameScope((BindableObject)(object)(memoTiaomaPage = this))) ?? ((object)new NameScope()));
		NameScope.SetNameScope((BindableObject)(object)memoTiaomaPage, (INameScope)(object)val18);
		((INameScope)val18).RegisterName("me", (object)memoTiaomaPage);
		if (((Element)memoTiaomaPage).StyleId == null)
		{
			((Element)memoTiaomaPage).StyleId = "me";
		}
		((Element)val17).transientNamescope = (INameScope)(object)val18;
		((Element)val6).transientNamescope = (INameScope)(object)val18;
		((Element)val).transientNamescope = (INameScope)(object)val18;
		((Element)val5).transientNamescope = (INameScope)(object)val18;
		((Element)val2).transientNamescope = (INameScope)(object)val18;
		((Element)val3).transientNamescope = (INameScope)(object)val18;
		((Element)val4).transientNamescope = (INameScope)(object)val18;
		((Element)val16).transientNamescope = (INameScope)(object)val18;
		((Element)val15).transientNamescope = (INameScope)(object)val18;
		((Element)val14).transientNamescope = (INameScope)(object)val18;
		me = (ContentPage)(object)memoTiaomaPage;
		((BindableObject)memoTiaomaPage).SetValue(Shell.NavBarIsVisibleProperty, (object)false);
		((BindableObject)memoTiaomaPage).SetValue(Page.TitleProperty, (object)"MemoTiaomaPage");
		((VisualElement)memoTiaomaPage).Loaded += memoTiaomaPage.ContentPage_Loaded;
		((BindableObject)val17).SetValue(Grid.RowDefinitionsProperty, (object)new RowDefinitionCollection(new RowDefinition[2]
		{
			new RowDefinition(GridLength.Auto),
			new RowDefinition(GridLength.Star)
		}));
		((BindableObject)val17).SetValue(VisualElement.BackgroundProperty, (object)Brush.White);
		((BindableObject)val6).SetValue(Microsoft.Maui.Controls.Layout.PaddingProperty, (object)new Thickness(0.0, 10.0, 0.0, 10.0));
		((BindableObject)val6).SetValue(VisualElement.BackgroundProperty, (object)new SolidColorBrush(new Color(232f / 255f, 232f / 255f, 232f / 255f, 1f)));
		((BindableObject)val).SetValue(Label.TextProperty, (object)"挑码备忘录");
		((BindableObject)val).SetValue(Label.TextColorProperty, (object)Colors.Black);
		((BindableObject)val).SetValue(Label.FontSizeProperty, (object)20.0);
		((BindableObject)val).SetValue(Label.FontAttributesProperty, (object)(FontAttributes)1);
		((BindableObject)val).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
		((BindableObject)val).SetValue(Label.VerticalTextAlignmentProperty, (object)(TextAlignment)1);
		((BindableObject)val).SetValue(Label.HorizontalTextAlignmentProperty, (object)(TextAlignment)1);
		((Layout)val6).Children.Add((IView)(object)val);
		((BindableObject)val5).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.Start);
		((BindableObject)val5).SetValue(VisualElement.OpacityProperty, (object)0.7);
		val2.Tapped += memoTiaomaPage.handlerBackLastPage;
		((View)val5).GestureRecognizers.Add((IGestureRecognizer)(object)val2);
		((BindableObject)val3).SetValue(Image.SourceProperty, (object)ImageSource.FromFile("arrow_back.png"));
		((BindableObject)val3).SetValue(VisualElement.WidthRequestProperty, (object)25.0);
		((BindableObject)val3).SetValue(VisualElement.HeightRequestProperty, (object)25.0);
		((BindableObject)val3).SetValue(Image.AspectProperty, (object)(Aspect)0);
		((Layout)val5).Children.Add((IView)(object)val3);
		((BindableObject)val4).SetValue(Label.TextProperty, (object)"返回");
		((BindableObject)val4).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
		((BindableObject)val4).SetValue(Label.VerticalTextAlignmentProperty, (object)(TextAlignment)1);
		((BindableObject)val4).SetValue(Label.TextColorProperty, (object)Colors.Black);
		((BindableObject)val4).SetValue(Label.FontSizeProperty, (object)20.0);
		((Layout)val5).Children.Add((IView)(object)val4);
		((Layout)val6).Children.Add((IView)(object)val5);
		((Layout)val17).Children.Add((IView)(object)val6);
		((BindableObject)val16).SetValue(Grid.RowProperty, (object)1);
		val7.Name = "me";
		XamlServiceProvider val19 = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 4];
		array[0] = val8;
		array[1] = val16;
		array[2] = val17;
		array[3] = memoTiaomaPage;
		SimpleValueTargetProvider val20 = new SimpleValueTargetProvider(array, (object)typeof(BindingExtension).GetRuntimeProperty("Source"), (INameScope[])(object)new NameScope[5] { val18, val18, val18, val18, val18 }, (object)memoTiaomaPage);
		object obj = (object)val20;
		val19.Add(typeFromHandle, (object)val20);
		val19.Add(typeof(IReferenceProvider), obj);
		val19.Add(typeof(IRootObjectProvider), obj);
		object source = ((IMarkupExtension)val7).ProvideValue((IServiceProvider)val19);
		val8.Source = source;
		val8.Path = "Loading";
		XamlServiceProvider val21 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val22 = new XmlNamespaceResolver();
		val22.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val22.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val21.Add(typeFromHandle2, (object)new XamlTypeResolver((IXmlNamespaceResolver)val22, typeof(MemoTiaomaPage).Assembly));
		BindingBase val23 = ((IMarkupExtension<BindingBase>)(object)val8).ProvideValue((IServiceProvider)val21);
		((BindableObject)val16).SetBinding(RefreshView.IsRefreshingProperty, val23);
		val9.Name = "me";
		XamlServiceProvider val24 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 4];
		array2[0] = val10;
		array2[1] = val16;
		array2[2] = val17;
		array2[3] = memoTiaomaPage;
		SimpleValueTargetProvider val25 = new SimpleValueTargetProvider(array2, (object)typeof(BindingExtension).GetRuntimeProperty("Source"), (INameScope[])(object)new NameScope[5] { val18, val18, val18, val18, val18 }, (object)memoTiaomaPage);
		object obj2 = (object)val25;
		val24.Add(typeFromHandle3, (object)val25);
		val24.Add(typeof(IReferenceProvider), obj2);
		val24.Add(typeof(IRootObjectProvider), obj2);
		object source2 = ((IMarkupExtension)val9).ProvideValue((IServiceProvider)val24);
		val10.Source = source2;
		val10.Path = "RefreshCommand";
		XamlServiceProvider val26 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val27 = new XmlNamespaceResolver();
		val27.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val27.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val26.Add(typeFromHandle4, (object)new XamlTypeResolver((IXmlNamespaceResolver)val27, typeof(MemoTiaomaPage).Assembly));
		BindingBase val28 = ((IMarkupExtension<BindingBase>)(object)val10).ProvideValue((IServiceProvider)val26);
		((BindableObject)val16).SetBinding(RefreshView.CommandProperty, val28);
		val11.Name = "me";
		XamlServiceProvider val29 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 6];
		array3[0] = val12;
		array3[1] = val14;
		array3[2] = val15;
		array3[3] = val16;
		array3[4] = val17;
		array3[5] = memoTiaomaPage;
		SimpleValueTargetProvider val30 = new SimpleValueTargetProvider(array3, (object)typeof(BindingExtension).GetRuntimeProperty("Source"), (INameScope[])(object)new NameScope[7] { val18, val18, val18, val18, val18, val18, val18 }, (object)memoTiaomaPage);
		object obj3 = (object)val30;
		val29.Add(typeFromHandle5, (object)val30);
		val29.Add(typeof(IReferenceProvider), obj3);
		val29.Add(typeof(IRootObjectProvider), obj3);
		object source3 = ((IMarkupExtension)val11).ProvideValue((IServiceProvider)val29);
		val12.Source = source3;
		val12.Path = "Items";
		XamlServiceProvider val31 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val32 = new XmlNamespaceResolver();
		val32.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val32.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val31.Add(typeFromHandle6, (object)new XamlTypeResolver((IXmlNamespaceResolver)val32, typeof(MemoTiaomaPage).Assembly));
		BindingBase val33 = ((IMarkupExtension<BindingBase>)(object)val12).ProvideValue((IServiceProvider)val31);
		((BindableObject)val14).SetBinding(BindableLayout.ItemsSourceProperty, val33);
		NameScope _scope0 = val18;
		NameScope _scope1 = val18;
		NameScope _scope2 = val18;
		NameScope _scope3 = val18;
		NameScope _scope4 = val18;
		NameScope _scope5 = val18;
		NameScope _scope6 = val18;
		NameScope _scope7 = val18;
		NameScope _scope8 = val18;
		NameScope _scope9 = val18;
		NameScope _scope10 = val18;
		NameScope _scope11 = val18;
		NameScope _scope12 = val18;
		NameScope _scope13 = val18;
		NameScope _scope14 = val18;
		NameScope _scope15 = val18;
		NameScope _scope16 = val18;
		NameScope _scope17 = val18;
		NameScope _scope18 = val18;
		NameScope _scope19 = val18;
		NameScope _scope20 = val18;
		NameScope _scope21 = val18;
		NameScope _scope22 = val18;
		NameScope _scope23 = val18;
		NameScope _scope24 = val18;
		NameScope _scope25 = val18;
		NameScope _scope26 = val18;
		NameScope _scope27 = val18;
		NameScope _scope28 = val18;
		NameScope _scope29 = val18;
		NameScope _scope30 = val18;
		NameScope _scope31 = val18;
		NameScope _scope32 = val18;
		NameScope _scope33 = val18;
		NameScope _scope34 = val18;
		NameScope _scope35 = val18;
		NameScope _scope36 = val18;
		NameScope _scope37 = val18;
		NameScope _scope38 = val18;
		NameScope _scope39 = val18;
		NameScope _scope40 = val18;
		NameScope _scope41 = val18;
		NameScope _scope42 = val18;
		NameScope _scope43 = val18;
		NameScope _scope44 = val18;
		NameScope _scope45 = val18;
		NameScope _scope46 = val18;
		NameScope _scope47 = val18;
		NameScope _scope48 = val18;
		NameScope _scope49 = val18;
		NameScope _scope50 = val18;
		NameScope _scope51 = val18;
		NameScope _scope52 = val18;
		object[] array4 = new object[0 + 6];
		array4[0] = val13;
		array4[1] = val14;
		array4[2] = val15;
		array4[3] = val16;
		array4[4] = val17;
		array4[5] = memoTiaomaPage;
		object[] parentValues = array4;
		MemoTiaomaPage root = memoTiaomaPage;
		((ElementTemplate)val13).LoadTemplate = () =>
		{
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ac: Expected Obj, but got Unknown
			//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b3: Expected Obj, but got Unknown
			//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ba: Expected Obj, but got Unknown
			//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c1: Expected Obj, but got Unknown
			//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c8: Expected Obj, but got Unknown
			//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cf: Expected Obj, but got Unknown
			//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d6: Expected Obj, but got Unknown
			//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dd: Expected Obj, but got Unknown
			//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e4: Expected Obj, but got Unknown
			//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01eb: Expected Obj, but got Unknown
			//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f2: Expected Obj, but got Unknown
			//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f9: Expected Obj, but got Unknown
			//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0200: Expected Obj, but got Unknown
			//IL_0200: Unknown result type (might be due to invalid IL or missing references)
			//IL_0207: Expected Obj, but got Unknown
			//IL_0207: Unknown result type (might be due to invalid IL or missing references)
			//IL_020e: Expected Obj, but got Unknown
			//IL_020e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0215: Expected Obj, but got Unknown
			//IL_0215: Unknown result type (might be due to invalid IL or missing references)
			//IL_021c: Expected Obj, but got Unknown
			//IL_021c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0223: Expected Obj, but got Unknown
			//IL_0223: Unknown result type (might be due to invalid IL or missing references)
			//IL_022a: Expected Obj, but got Unknown
			//IL_022a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0231: Expected Obj, but got Unknown
			//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_0303: Unknown result type (might be due to invalid IL or missing references)
			//IL_030d: Expected Obj, but got Unknown
			//IL_031d: Unknown result type (might be due to invalid IL or missing references)
			//IL_035a: Unknown result type (might be due to invalid IL or missing references)
			//IL_035f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0365: Expected Obj, but got Unknown
			//IL_0367: Unknown result type (might be due to invalid IL or missing references)
			//IL_036c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0372: Expected Obj, but got Unknown
			//IL_0372: Unknown result type (might be due to invalid IL or missing references)
			//IL_037c: Expected Obj, but got Unknown
			//IL_038a: Unknown result type (might be due to invalid IL or missing references)
			//IL_038f: Unknown result type (might be due to invalid IL or missing references)
			//IL_039a: Unknown result type (might be due to invalid IL or missing references)
			//IL_039f: Unknown result type (might be due to invalid IL or missing references)
			//IL_03af: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d3: Expected Obj, but got Unknown
			//IL_03ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d8: Expected Obj, but got Unknown
			//IL_03dd: Expected Obj, but got Unknown
			//IL_0405: Unknown result type (might be due to invalid IL or missing references)
			//IL_041b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0455: Unknown result type (might be due to invalid IL or missing references)
			//IL_048c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0491: Unknown result type (might be due to invalid IL or missing references)
			//IL_049c: Unknown result type (might be due to invalid IL or missing references)
			//IL_04a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_04b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_04d5: Expected Obj, but got Unknown
			//IL_04d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_04da: Expected Obj, but got Unknown
			//IL_04df: Expected Obj, but got Unknown
			//IL_0524: Unknown result type (might be due to invalid IL or missing references)
			//IL_052e: Expected Obj, but got Unknown
			//IL_0535: Unknown result type (might be due to invalid IL or missing references)
			//IL_054b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0585: Unknown result type (might be due to invalid IL or missing references)
			//IL_0617: Unknown result type (might be due to invalid IL or missing references)
			//IL_0651: Unknown result type (might be due to invalid IL or missing references)
			//IL_066e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0673: Unknown result type (might be due to invalid IL or missing references)
			//IL_0728: Unknown result type (might be due to invalid IL or missing references)
			//IL_072d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0730: Expected Obj, but got Unknown
			//IL_0735: Expected Obj, but got Unknown
			//IL_0735: Unknown result type (might be due to invalid IL or missing references)
			//IL_0747: Unknown result type (might be due to invalid IL or missing references)
			//IL_075e: Expected Obj, but got Unknown
			//IL_0777: Unknown result type (might be due to invalid IL or missing references)
			//IL_077c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0787: Unknown result type (might be due to invalid IL or missing references)
			//IL_078c: Unknown result type (might be due to invalid IL or missing references)
			//IL_079c: Unknown result type (might be due to invalid IL or missing references)
			//IL_07c0: Expected Obj, but got Unknown
			//IL_07bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_07c5: Expected Obj, but got Unknown
			//IL_07ca: Expected Obj, but got Unknown
			//IL_07e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_07ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_07f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_07fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_080d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0831: Expected Obj, but got Unknown
			//IL_082c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0836: Expected Obj, but got Unknown
			//IL_083b: Expected Obj, but got Unknown
			//IL_08bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_08f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0913: Unknown result type (might be due to invalid IL or missing references)
			//IL_0918: Unknown result type (might be due to invalid IL or missing references)
			//IL_09cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_09d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_09d5: Expected Obj, but got Unknown
			//IL_09da: Expected Obj, but got Unknown
			//IL_09da: Unknown result type (might be due to invalid IL or missing references)
			//IL_09ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a03: Expected Obj, but got Unknown
			//IL_0a1c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a21: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a2c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a31: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a41: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a65: Expected Obj, but got Unknown
			//IL_0a60: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a6a: Expected Obj, but got Unknown
			//IL_0a6f: Expected Obj, but got Unknown
			//IL_0a8d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a92: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a9d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0aa2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0ab2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0ad6: Expected Obj, but got Unknown
			//IL_0ad1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0adb: Expected Obj, but got Unknown
			//IL_0ae0: Expected Obj, but got Unknown
			NameScope val34 = _scope0;
			NameScope val35 = _scope1;
			NameScope val36 = _scope2;
			NameScope val37 = _scope3;
			NameScope val38 = _scope4;
			NameScope val39 = _scope5;
			NameScope val40 = _scope6;
			NameScope val41 = _scope7;
			NameScope val42 = _scope8;
			NameScope val43 = _scope9;
			NameScope val44 = _scope10;
			NameScope val45 = _scope11;
			NameScope val46 = _scope12;
			NameScope val47 = _scope13;
			NameScope val48 = _scope14;
			NameScope val49 = _scope15;
			NameScope val50 = _scope16;
			NameScope val51 = _scope17;
			NameScope val52 = _scope18;
			NameScope val53 = _scope19;
			NameScope val54 = _scope20;
			NameScope val55 = _scope21;
			NameScope val56 = _scope22;
			NameScope val57 = _scope23;
			NameScope val58 = _scope24;
			NameScope val59 = _scope25;
			NameScope val60 = _scope26;
			NameScope val61 = _scope27;
			NameScope val62 = _scope28;
			NameScope val63 = _scope29;
			NameScope val64 = _scope30;
			NameScope val65 = _scope31;
			NameScope val66 = _scope32;
			NameScope val67 = _scope33;
			NameScope val68 = _scope34;
			NameScope val69 = _scope35;
			NameScope val70 = _scope36;
			NameScope val71 = _scope37;
			NameScope val72 = _scope38;
			NameScope val73 = _scope39;
			NameScope val74 = _scope40;
			NameScope val75 = _scope41;
			NameScope val76 = _scope42;
			NameScope val77 = _scope43;
			NameScope val78 = _scope44;
			NameScope val79 = _scope45;
			NameScope val80 = _scope46;
			NameScope val81 = _scope47;
			NameScope val82 = _scope48;
			NameScope val83 = _scope49;
			NameScope val84 = _scope50;
			NameScope val85 = _scope51;
			NameScope val86 = _scope52;
			BoxView val87 = new BoxView();
			BindingExtension val88 = new BindingExtension();
			Label val89 = new Label();
			BindingExtension val90 = new BindingExtension();
			Label val91 = new Label();
			Grid val92 = new Grid();
			ReferenceExtension val93 = new ReferenceExtension();
			BindingExtension val94 = new BindingExtension();
			BindingExtension val95 = new BindingExtension();
			TapGestureRecognizer val96 = new TapGestureRecognizer();
			Button val97 = new Button();
			ReferenceExtension val98 = new ReferenceExtension();
			BindingExtension val99 = new BindingExtension();
			BindingExtension val100 = new BindingExtension();
			TapGestureRecognizer val101 = new TapGestureRecognizer();
			Button val102 = new Button();
			VerticalStackLayout val103 = new VerticalStackLayout();
			Grid val104 = new Grid();
			Grid val105 = new Grid();
			NameScope val106 = new NameScope();
			NameScope.SetNameScope((BindableObject)(object)val105, (INameScope)(object)val106);
			((Element)val87).transientNamescope = (INameScope)(object)val106;
			((Element)val104).transientNamescope = (INameScope)(object)val106;
			((Element)val92).transientNamescope = (INameScope)(object)val106;
			((Element)val89).transientNamescope = (INameScope)(object)val106;
			((Element)val91).transientNamescope = (INameScope)(object)val106;
			((Element)val103).transientNamescope = (INameScope)(object)val106;
			((Element)val97).transientNamescope = (INameScope)(object)val106;
			((Element)val96).transientNamescope = (INameScope)(object)val106;
			((Element)val102).transientNamescope = (INameScope)(object)val106;
			((Element)val101).transientNamescope = (INameScope)(object)val106;
			((BindableObject)val105).SetValue(View.MarginProperty, (object)new Thickness(20.0, 10.0, 20.0, 0.0));
			((BindableObject)val105).SetValue(VisualElement.MaximumWidthRequestProperty, (object)800.0);
			((BindableObject)val87).SetValue(BoxView.ColorProperty, (object)new Color(128f / 255f, 128f / 255f, 128f / 255f, 76f / 255f));
			((BindableObject)val87).SetValue(BoxView.CornerRadiusProperty, (object)new CornerRadius(5.0));
			((BindableObject)val87).SetValue(VisualElement.BackgroundColorProperty, (object)Colors.Transparent);
			((Layout)val105).Children.Add((IView)(object)val87);
			((BindableObject)val104).SetValue(Grid.ColumnDefinitionsProperty, (object)new ColumnDefinitionCollection(new ColumnDefinition[2]
			{
				new ColumnDefinition(GridLength.Star),
				new ColumnDefinition(GridLength.Auto)
			}));
			val88.Path = "Title";
			XamlServiceProvider val107 = new XamlServiceProvider();
			Type? typeFromHandle7 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val108 = new XmlNamespaceResolver();
			val108.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val108.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val107.Add(typeFromHandle7, (object)new XamlTypeResolver((IXmlNamespaceResolver)val108, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_0).Assembly));
			BindingBase val109 = ((IMarkupExtension<BindingBase>)(object)val88).ProvideValue((IServiceProvider)val107);
			((BindableObject)val89).SetBinding(Label.TextProperty, val109);
			((BindableObject)val89).SetValue(Label.TextColorProperty, (object)Colors.LightSlateGray);
			((BindableObject)val89).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.Start);
			((BindableObject)val89).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
			((BindableObject)val89).SetValue(View.MarginProperty, (object)new Thickness(10.0, 0.0, 0.0, 10.0));
			((Layout)val92).Children.Add((IView)(object)val89);
			val90.StringFormat = "{0:yy月M月d日H:mm:ss}";
			val90.Path = "CreatedAt";
			XamlServiceProvider val110 = new XamlServiceProvider();
			Type? typeFromHandle8 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val111 = new XmlNamespaceResolver();
			val111.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val111.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val110.Add(typeFromHandle8, (object)new XamlTypeResolver((IXmlNamespaceResolver)val111, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_0).Assembly));
			BindingBase val112 = ((IMarkupExtension<BindingBase>)(object)val90).ProvideValue((IServiceProvider)val110);
			((BindableObject)val91).SetBinding(Label.TextProperty, val112);
			((BindableObject)val91).SetValue(Label.FontSizeProperty, (object)8.0);
			((BindableObject)val91).SetValue(Label.TextColorProperty, (object)new Color(139f / 255f, 0f, 0f, 0.8f));
			((BindableObject)val91).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.End);
			((BindableObject)val91).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.End);
			((BindableObject)val91).SetValue(View.MarginProperty, (object)new Thickness(0.0, 0.0, 10.0, 2.0));
			((Layout)val92).Children.Add((IView)(object)val91);
			((Layout)val104).Children.Add((IView)(object)val92);
			((BindableObject)val103).SetValue(Grid.ColumnProperty, (object)1);
			((BindableObject)val97).SetValue(Button.TextProperty, (object)"选择");
			((BindableObject)val97).SetValue(Button.CornerRadiusProperty, (object)0);
			((BindableObject)val97).SetValue(VisualElement.BackgroundProperty, (object)Brush.Green);
			((BindableObject)val97).SetValue(Button.TextColorProperty, (object)Colors.White);
			((BindableObject)val97).SetValue(View.MarginProperty, (object)new Thickness(2.0));
			((BindableObject)val97).SetValue(Button.PaddingProperty, (object)new Thickness(5.0, 0.0, 5.0, 0.0));
			val93.Name = "me";
			XamlServiceProvider val113 = new XamlServiceProvider();
			Type? typeFromHandle9 = typeof(IProvideValueTarget);
			int length;
			object[] array5 = new object[(length = parentValues.Length) + 6];
			Array.Copy(parentValues, 0, array5, 6, length);
			array5[0] = val94;
			array5[1] = val96;
			array5[2] = val97;
			array5[3] = val103;
			array5[4] = val104;
			array5[5] = val105;
			SimpleValueTargetProvider val114 = new SimpleValueTargetProvider(array5, (object)typeof(BindingExtension).GetRuntimeProperty("Source"), (INameScope[])(object)new NameScope[13]
			{
				val106, val106, val106, val106, val106, val106, val106, val86, val81, val80,
				val70, val40, val34
			}, (object)root);
			object obj4 = (object)val114;
			val113.Add(typeFromHandle9, (object)val114);
			val113.Add(typeof(IReferenceProvider), obj4);
			val113.Add(typeof(IRootObjectProvider), obj4);
			object source4 = ((IMarkupExtension)val93).ProvideValue((IServiceProvider)val113);
			val94.Source = source4;
			val94.Path = "SelectCommand";
			XamlServiceProvider val115 = new XamlServiceProvider();
			Type? typeFromHandle10 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val116 = new XmlNamespaceResolver();
			val116.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val116.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val115.Add(typeFromHandle10, (object)new XamlTypeResolver((IXmlNamespaceResolver)val116, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_0).Assembly));
			BindingBase val117 = ((IMarkupExtension<BindingBase>)(object)val94).ProvideValue((IServiceProvider)val115);
			((BindableObject)val96).SetBinding(TapGestureRecognizer.CommandProperty, val117);
			val95.Path = ".";
			XamlServiceProvider val118 = new XamlServiceProvider();
			Type? typeFromHandle11 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val119 = new XmlNamespaceResolver();
			val119.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val119.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val118.Add(typeFromHandle11, (object)new XamlTypeResolver((IXmlNamespaceResolver)val119, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_0).Assembly));
			BindingBase val120 = ((IMarkupExtension<BindingBase>)(object)val95).ProvideValue((IServiceProvider)val118);
			((BindableObject)val96).SetBinding(TapGestureRecognizer.CommandParameterProperty, val120);
			((View)val97).GestureRecognizers.Add((IGestureRecognizer)(object)val96);
			((Layout)val103).Children.Add((IView)(object)val97);
			((BindableObject)val102).SetValue(Button.TextProperty, (object)"删除");
			((BindableObject)val102).SetValue(Button.CornerRadiusProperty, (object)0);
			((BindableObject)val102).SetValue(VisualElement.BackgroundProperty, (object)Brush.DarkRed);
			((BindableObject)val102).SetValue(Button.TextColorProperty, (object)Colors.White);
			((BindableObject)val102).SetValue(View.MarginProperty, (object)new Thickness(2.0));
			((BindableObject)val102).SetValue(Button.PaddingProperty, (object)new Thickness(5.0, 0.0, 5.0, 0.0));
			val98.Name = "me";
			XamlServiceProvider val121 = new XamlServiceProvider();
			Type? typeFromHandle12 = typeof(IProvideValueTarget);
			int length2;
			object[] array6 = new object[(length2 = parentValues.Length) + 6];
			Array.Copy(parentValues, 0, array6, 6, length2);
			array6[0] = val99;
			array6[1] = val101;
			array6[2] = val102;
			array6[3] = val103;
			array6[4] = val104;
			array6[5] = val105;
			SimpleValueTargetProvider val122 = new SimpleValueTargetProvider(array6, (object)typeof(BindingExtension).GetRuntimeProperty("Source"), (INameScope[])(object)new NameScope[13]
			{
				val106, val106, val106, val106, val106, val106, val106, val86, val81, val80,
				val70, val40, val34
			}, (object)root);
			object obj5 = (object)val122;
			val121.Add(typeFromHandle12, (object)val122);
			val121.Add(typeof(IReferenceProvider), obj5);
			val121.Add(typeof(IRootObjectProvider), obj5);
			object source5 = ((IMarkupExtension)val98).ProvideValue((IServiceProvider)val121);
			val99.Source = source5;
			val99.Path = "DelCommand";
			XamlServiceProvider val123 = new XamlServiceProvider();
			Type? typeFromHandle13 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val124 = new XmlNamespaceResolver();
			val124.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val124.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val123.Add(typeFromHandle13, (object)new XamlTypeResolver((IXmlNamespaceResolver)val124, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_0).Assembly));
			BindingBase val125 = ((IMarkupExtension<BindingBase>)(object)val99).ProvideValue((IServiceProvider)val123);
			((BindableObject)val101).SetBinding(TapGestureRecognizer.CommandProperty, val125);
			val100.Path = ".";
			XamlServiceProvider val126 = new XamlServiceProvider();
			Type? typeFromHandle14 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val127 = new XmlNamespaceResolver();
			val127.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val127.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val126.Add(typeFromHandle14, (object)new XamlTypeResolver((IXmlNamespaceResolver)val127, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_0).Assembly));
			BindingBase val128 = ((IMarkupExtension<BindingBase>)(object)val100).ProvideValue((IServiceProvider)val126);
			((BindableObject)val101).SetBinding(TapGestureRecognizer.CommandParameterProperty, val128);
			((View)val102).GestureRecognizers.Add((IGestureRecognizer)(object)val101);
			((Layout)val103).Children.Add((IView)(object)val102);
			((Layout)val104).Children.Add((IView)(object)val103);
			((Layout)val105).Children.Add((IView)(object)val104);
			return val105;
		};
		((BindableObject)val14).SetValue(BindableLayout.ItemTemplateProperty, (object)val13);
		val15.Content = (View)(object)val14;
		((BindableObject)val16).SetValue(ContentView.ContentProperty, (object)val15);
		((Layout)val17).Children.Add((IView)(object)val16);
		((BindableObject)memoTiaomaPage).SetValue(ContentPage.ContentProperty, (object)val17);
	}
}
