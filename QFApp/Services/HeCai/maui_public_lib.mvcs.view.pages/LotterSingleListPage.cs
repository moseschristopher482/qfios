using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Xml;
using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;
using Microsoft.Maui.Graphics;
using Syncfusion.Maui.Toolkit;
using Syncfusion.Maui.Toolkit.Shimmer;
using QFApp.Services.HeCai.mvcs.model;
using QFApp.Services.HeCai.mvcs.service;
using QFApp.Services.HeCai.mvcs.view.componts;
using QFApp.Services.HeCai.utils;

namespace QFApp.Services.HeCai.mvcs.view.pages;

[XamlFilePath("mvcs\\view\\pages\\LotterSingleListPage.xaml")]
public class LotterSingleListPage : ContentPage, IQueryAttributable
{
	[CompilerGenerated]
	internal sealed class _003CInitializeComponent_003E_anonXamlCDataTemplate_18
	{
		[CompilerGenerated]
		internal sealed class _003CLoadDataTemplate_003E_anonXamlCDataTemplate_19
		{
			internal object[] parentValues;

			internal LotterSingleListPage root;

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

			internal NameScope _scope53;

			internal NameScope _scope54;

			internal NameScope _scope55;

			internal NameScope _scope56;

			internal NameScope _scope57;

			internal NameScope _scope58;

			internal NameScope _scope59;

			internal NameScope _scope60;

			internal NameScope _scope61;

			internal NameScope _scope62;

			internal NameScope _scope63;

			internal NameScope _scope64;

			internal NameScope _scope65;

			internal NameScope _scope66;

			internal NameScope _scope67;

			internal NameScope _scope68;

			internal NameScope _scope69;

			internal NameScope _scope70;

			internal NameScope _scope71;

			internal NameScope _scope72;

			internal NameScope _scope73;

			internal NameScope _scope74;

			internal NameScope _scope75;

			internal NameScope _scope76;

			internal NameScope _scope77;

			internal NameScope _scope78;

			internal NameScope _scope79;

			internal NameScope _scope80;

			internal NameScope _scope81;

			internal NameScope _scope82;

			internal NameScope _scope83;

			internal NameScope _scope84;

			internal NameScope _scope85;

			internal NameScope _scope86;

			internal NameScope _scope87;

			internal NameScope _scope88;

			internal NameScope _scope89;

			internal NameScope _scope90;

			internal NameScope _scope91;

			internal NameScope _scope92;

			internal NameScope _scope93;

			internal NameScope _scope94;

			internal NameScope _scope95;

			internal NameScope _scope96;

			internal NameScope _scope97;

			internal NameScope _scope98;

			internal NameScope _scope99;

			internal NameScope _scope100;

			internal NameScope _scope101;

			internal NameScope _scope102;

			internal NameScope _scope103;

			internal NameScope _scope104;

			internal NameScope _scope105;

			internal NameScope _scope106;

			internal NameScope _scope107;

			internal NameScope _scope108;

			internal NameScope _scope109;

			internal NameScope _scope110;

			internal NameScope _scope111;

			internal NameScope _scope112;

			internal NameScope _scope113;

			internal NameScope _scope114;

			internal NameScope _scope115;

			internal NameScope _scope116;

			internal NameScope _scope117;

			internal NameScope _scope118;

			internal NameScope _scope119;

			internal NameScope _scope120;

			internal NameScope _scope121;

			internal NameScope _scope122;

			internal NameScope _scope123;

			internal NameScope _scope124;

			internal NameScope _scope125;

			internal NameScope _scope126;

			internal NameScope _scope127;

			internal NameScope _scope128;

			internal NameScope _scope129;

			internal NameScope _scope130;

			internal NameScope _scope131;

			internal NameScope _scope132;

			internal object LoadDataTemplate()
			{
				//IL_0425: Unknown result type (might be due to invalid IL or missing references)
				//IL_042c: Expected Obj, but got Unknown
				//IL_042c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0433: Expected Obj, but got Unknown
				//IL_0433: Unknown result type (might be due to invalid IL or missing references)
				//IL_043a: Expected Obj, but got Unknown
				//IL_043a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0441: Expected Obj, but got Unknown
				//IL_0441: Unknown result type (might be due to invalid IL or missing references)
				//IL_0448: Expected Obj, but got Unknown
				//IL_044f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0456: Expected Obj, but got Unknown
				//IL_046d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0472: Unknown result type (might be due to invalid IL or missing references)
				//IL_047d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0482: Unknown result type (might be due to invalid IL or missing references)
				//IL_0492: Unknown result type (might be due to invalid IL or missing references)
				//IL_04a2: Unknown result type (might be due to invalid IL or missing references)
				//IL_04b2: Unknown result type (might be due to invalid IL or missing references)
				//IL_04c2: Unknown result type (might be due to invalid IL or missing references)
				//IL_04d2: Unknown result type (might be due to invalid IL or missing references)
				//IL_04e2: Unknown result type (might be due to invalid IL or missing references)
				//IL_04f2: Unknown result type (might be due to invalid IL or missing references)
				//IL_0502: Unknown result type (might be due to invalid IL or missing references)
				//IL_0512: Unknown result type (might be due to invalid IL or missing references)
				//IL_0536: Expected Obj, but got Unknown
				//IL_0531: Unknown result type (might be due to invalid IL or missing references)
				//IL_053b: Expected Obj, but got Unknown
				//IL_0540: Expected Obj, but got Unknown
				//IL_055e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0563: Unknown result type (might be due to invalid IL or missing references)
				//IL_061c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0621: Unknown result type (might be due to invalid IL or missing references)
				//IL_0624: Expected Obj, but got Unknown
				//IL_0629: Expected Obj, but got Unknown
				//IL_0629: Unknown result type (might be due to invalid IL or missing references)
				//IL_063b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0652: Expected Obj, but got Unknown
				//IL_066b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0670: Unknown result type (might be due to invalid IL or missing references)
				//IL_067b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0680: Unknown result type (might be due to invalid IL or missing references)
				//IL_0690: Unknown result type (might be due to invalid IL or missing references)
				//IL_06a0: Unknown result type (might be due to invalid IL or missing references)
				//IL_06b0: Unknown result type (might be due to invalid IL or missing references)
				//IL_06c0: Unknown result type (might be due to invalid IL or missing references)
				//IL_06d0: Unknown result type (might be due to invalid IL or missing references)
				//IL_06e0: Unknown result type (might be due to invalid IL or missing references)
				//IL_06f0: Unknown result type (might be due to invalid IL or missing references)
				//IL_0700: Unknown result type (might be due to invalid IL or missing references)
				//IL_0710: Unknown result type (might be due to invalid IL or missing references)
				//IL_0734: Expected Obj, but got Unknown
				//IL_072f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0739: Expected Obj, but got Unknown
				//IL_073e: Expected Obj, but got Unknown
				//IL_075c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0761: Unknown result type (might be due to invalid IL or missing references)
				//IL_081a: Unknown result type (might be due to invalid IL or missing references)
				//IL_081f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0822: Expected Obj, but got Unknown
				//IL_0827: Expected Obj, but got Unknown
				//IL_0827: Unknown result type (might be due to invalid IL or missing references)
				//IL_0839: Unknown result type (might be due to invalid IL or missing references)
				//IL_0850: Expected Obj, but got Unknown
				//IL_0869: Unknown result type (might be due to invalid IL or missing references)
				//IL_086e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0879: Unknown result type (might be due to invalid IL or missing references)
				//IL_087e: Unknown result type (might be due to invalid IL or missing references)
				//IL_088e: Unknown result type (might be due to invalid IL or missing references)
				//IL_089e: Unknown result type (might be due to invalid IL or missing references)
				//IL_08ae: Unknown result type (might be due to invalid IL or missing references)
				//IL_08be: Unknown result type (might be due to invalid IL or missing references)
				//IL_08ce: Unknown result type (might be due to invalid IL or missing references)
				//IL_08de: Unknown result type (might be due to invalid IL or missing references)
				//IL_08ee: Unknown result type (might be due to invalid IL or missing references)
				//IL_08fe: Unknown result type (might be due to invalid IL or missing references)
				//IL_090e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0932: Expected Obj, but got Unknown
				//IL_092d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0937: Expected Obj, but got Unknown
				//IL_093c: Expected Obj, but got Unknown
				//IL_096d: Unknown result type (might be due to invalid IL or missing references)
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
				NameScope val54 = _scope53;
				NameScope val55 = _scope54;
				NameScope val56 = _scope55;
				NameScope val57 = _scope56;
				NameScope val58 = _scope57;
				NameScope val59 = _scope58;
				NameScope val60 = _scope59;
				NameScope val61 = _scope60;
				NameScope val62 = _scope61;
				NameScope val63 = _scope62;
				NameScope val64 = _scope63;
				NameScope val65 = _scope64;
				NameScope val66 = _scope65;
				NameScope val67 = _scope66;
				NameScope val68 = _scope67;
				NameScope val69 = _scope68;
				NameScope val70 = _scope69;
				NameScope val71 = _scope70;
				NameScope val72 = _scope71;
				NameScope val73 = _scope72;
				NameScope val74 = _scope73;
				NameScope val75 = _scope74;
				NameScope val76 = _scope75;
				NameScope val77 = _scope76;
				NameScope val78 = _scope77;
				NameScope val79 = _scope78;
				NameScope val80 = _scope79;
				NameScope val81 = _scope80;
				NameScope val82 = _scope81;
				NameScope val83 = _scope82;
				NameScope val84 = _scope83;
				NameScope val85 = _scope84;
				NameScope val86 = _scope85;
				NameScope val87 = _scope86;
				NameScope val88 = _scope87;
				NameScope val89 = _scope88;
				NameScope val90 = _scope89;
				NameScope val91 = _scope90;
				NameScope val92 = _scope91;
				NameScope val93 = _scope92;
				NameScope val94 = _scope93;
				NameScope val95 = _scope94;
				NameScope val96 = _scope95;
				NameScope val97 = _scope96;
				NameScope val98 = _scope97;
				NameScope val99 = _scope98;
				NameScope val100 = _scope99;
				NameScope val101 = _scope100;
				NameScope val102 = _scope101;
				NameScope val103 = _scope102;
				NameScope val104 = _scope103;
				NameScope val105 = _scope104;
				NameScope val106 = _scope105;
				NameScope val107 = _scope106;
				NameScope val108 = _scope107;
				NameScope val109 = _scope108;
				NameScope val110 = _scope109;
				NameScope val111 = _scope110;
				NameScope val112 = _scope111;
				NameScope val113 = _scope112;
				NameScope val114 = _scope113;
				NameScope val115 = _scope114;
				NameScope val116 = _scope115;
				NameScope val117 = _scope116;
				NameScope val118 = _scope117;
				NameScope val119 = _scope118;
				NameScope val120 = _scope119;
				NameScope val121 = _scope120;
				NameScope val122 = _scope121;
				NameScope val123 = _scope122;
				NameScope val124 = _scope123;
				NameScope val125 = _scope124;
				NameScope val126 = _scope125;
				NameScope val127 = _scope126;
				NameScope val128 = _scope127;
				NameScope val129 = _scope128;
				NameScope val130 = _scope129;
				NameScope val131 = _scope130;
				NameScope val132 = _scope131;
				NameScope val133 = _scope132;
				BindingExtension val134 = new BindingExtension();
				ReferenceExtension val135 = new ReferenceExtension();
				BindingExtension val136 = new BindingExtension();
				ReferenceExtension val137 = new ReferenceExtension();
				BindingExtension val138 = new BindingExtension();
				LotterBallView lotterBallView = new LotterBallView();
				NameScope val139 = new NameScope();
				NameScope.SetNameScope((BindableObject)(object)lotterBallView, (INameScope)(object)val139);
				val134.Path = ".";
				XamlServiceProvider val140 = new XamlServiceProvider();
				Type? typeFromHandle = typeof(IXamlTypeResolver);
				XmlNamespaceResolver val141 = new XmlNamespaceResolver();
				val141.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
				val141.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
				val141.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
				val141.Add("shimmer", "clr-namespace:Syncfusion.Maui.Toolkit.Shimmer;assembly=Syncfusion.Maui.Toolkit");
				val141.Add("service", "clr-namespace:QFApp.Services.HeCai.mvcs.service");
				val141.Add("picker", "clr-namespace:Syncfusion.Maui.Toolkit.Picker;assembly=Syncfusion.Maui.Toolkit");
				val141.Add("buttons", "clr-namespace:Syncfusion.Maui.Buttons;assembly=Syncfusion.Maui.Buttons");
				val141.Add("bottomSheet", "clr-namespace:Syncfusion.Maui.Toolkit.BottomSheet;assembly=Syncfusion.Maui.Toolkit");
				val141.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
				val141.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
				val140.Add(typeFromHandle, (object)new XamlTypeResolver((IXmlNamespaceResolver)val141, typeof(_003CLoadDataTemplate_003E_anonXamlCDataTemplate_19).Assembly));
				BindingBase val142 = ((IMarkupExtension<BindingBase>)(object)val134).ProvideValue((IServiceProvider)val140);
				((BindableObject)lotterBallView).SetBinding(BindableObject.BindingContextProperty, val142);
				val135.Name = "me";
				XamlServiceProvider val143 = new XamlServiceProvider();
				Type? typeFromHandle2 = typeof(IProvideValueTarget);
				int length;
				object[] array = new object[(length = parentValues.Length) + 2];
				Array.Copy(parentValues, 0, array, 2, length);
				array[0] = val136;
				array[1] = lotterBallView;
				SimpleValueTargetProvider val144 = new SimpleValueTargetProvider(array, (object)typeof(BindingExtension).GetRuntimeProperty("Source"), (INameScope[])(object)new NameScope[17]
				{
					val139, val139, val139, val122, val118, val115, val93, val87, val86, val70,
					val61, val53, val41, val37, val10, val9, val
				}, (object)root);
				object obj = (object)val144;
				val143.Add(typeFromHandle2, (object)val144);
				val143.Add(typeof(IReferenceProvider), obj);
				val143.Add(typeof(IRootObjectProvider), obj);
				object source = ((IMarkupExtension)val135).ProvideValue((IServiceProvider)val143);
				val136.Source = source;
				val136.Path = "ShowBigOrSmall";
				XamlServiceProvider val145 = new XamlServiceProvider();
				Type? typeFromHandle3 = typeof(IXamlTypeResolver);
				XmlNamespaceResolver val146 = new XmlNamespaceResolver();
				val146.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
				val146.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
				val146.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
				val146.Add("shimmer", "clr-namespace:Syncfusion.Maui.Toolkit.Shimmer;assembly=Syncfusion.Maui.Toolkit");
				val146.Add("service", "clr-namespace:QFApp.Services.HeCai.mvcs.service");
				val146.Add("picker", "clr-namespace:Syncfusion.Maui.Toolkit.Picker;assembly=Syncfusion.Maui.Toolkit");
				val146.Add("buttons", "clr-namespace:Syncfusion.Maui.Buttons;assembly=Syncfusion.Maui.Buttons");
				val146.Add("bottomSheet", "clr-namespace:Syncfusion.Maui.Toolkit.BottomSheet;assembly=Syncfusion.Maui.Toolkit");
				val146.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
				val146.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
				val145.Add(typeFromHandle3, (object)new XamlTypeResolver((IXmlNamespaceResolver)val146, typeof(_003CLoadDataTemplate_003E_anonXamlCDataTemplate_19).Assembly));
				BindingBase val147 = ((IMarkupExtension<BindingBase>)(object)val136).ProvideValue((IServiceProvider)val145);
				((BindableObject)lotterBallView).SetBinding(LotterBallView.ShowBigOrSmallProperty, val147);
				val137.Name = "me";
				XamlServiceProvider val148 = new XamlServiceProvider();
				Type? typeFromHandle4 = typeof(IProvideValueTarget);
				int length2;
				object[] array2 = new object[(length2 = parentValues.Length) + 2];
				Array.Copy(parentValues, 0, array2, 2, length2);
				array2[0] = val138;
				array2[1] = lotterBallView;
				SimpleValueTargetProvider val149 = new SimpleValueTargetProvider(array2, (object)typeof(BindingExtension).GetRuntimeProperty("Source"), (INameScope[])(object)new NameScope[17]
				{
					val139, val139, val139, val122, val118, val115, val93, val87, val86, val70,
					val61, val53, val41, val37, val10, val9, val
				}, (object)root);
				object obj2 = (object)val149;
				val148.Add(typeFromHandle4, (object)val149);
				val148.Add(typeof(IReferenceProvider), obj2);
				val148.Add(typeof(IRootObjectProvider), obj2);
				object source2 = ((IMarkupExtension)val137).ProvideValue((IServiceProvider)val148);
				val138.Source = source2;
				val138.Path = "ShowSingleOrDouble";
				XamlServiceProvider val150 = new XamlServiceProvider();
				Type? typeFromHandle5 = typeof(IXamlTypeResolver);
				XmlNamespaceResolver val151 = new XmlNamespaceResolver();
				val151.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
				val151.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
				val151.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
				val151.Add("shimmer", "clr-namespace:Syncfusion.Maui.Toolkit.Shimmer;assembly=Syncfusion.Maui.Toolkit");
				val151.Add("service", "clr-namespace:QFApp.Services.HeCai.mvcs.service");
				val151.Add("picker", "clr-namespace:Syncfusion.Maui.Toolkit.Picker;assembly=Syncfusion.Maui.Toolkit");
				val151.Add("buttons", "clr-namespace:Syncfusion.Maui.Buttons;assembly=Syncfusion.Maui.Buttons");
				val151.Add("bottomSheet", "clr-namespace:Syncfusion.Maui.Toolkit.BottomSheet;assembly=Syncfusion.Maui.Toolkit");
				val151.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
				val151.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
				val150.Add(typeFromHandle5, (object)new XamlTypeResolver((IXmlNamespaceResolver)val151, typeof(_003CLoadDataTemplate_003E_anonXamlCDataTemplate_19).Assembly));
				BindingBase val152 = ((IMarkupExtension<BindingBase>)(object)val138).ProvideValue((IServiceProvider)val150);
				((BindableObject)lotterBallView).SetBinding(LotterBallView.ShowSingleOrDoubleProperty, val152);
				((BindableObject)lotterBallView).SetValue(VisualElement.WidthRequestProperty, (object)40.0);
				((BindableObject)lotterBallView).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
				return lotterBallView;
			}
		}

		internal object[] parentValues;

		internal LotterSingleListPage root;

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

		internal NameScope _scope53;

		internal NameScope _scope54;

		internal NameScope _scope55;

		internal NameScope _scope56;

		internal NameScope _scope57;

		internal NameScope _scope58;

		internal NameScope _scope59;

		internal NameScope _scope60;

		internal NameScope _scope61;

		internal NameScope _scope62;

		internal NameScope _scope63;

		internal NameScope _scope64;

		internal NameScope _scope65;

		internal NameScope _scope66;

		internal NameScope _scope67;

		internal NameScope _scope68;

		internal NameScope _scope69;

		internal NameScope _scope70;

		internal NameScope _scope71;

		internal NameScope _scope72;

		internal NameScope _scope73;

		internal NameScope _scope74;

		internal NameScope _scope75;

		internal NameScope _scope76;

		internal NameScope _scope77;

		internal NameScope _scope78;

		internal NameScope _scope79;

		internal NameScope _scope80;

		internal NameScope _scope81;

		internal NameScope _scope82;

		internal NameScope _scope83;

		internal NameScope _scope84;

		internal object LoadDataTemplate()
		{
			//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ac: Expected Obj, but got Unknown
			//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b3: Expected Obj, but got Unknown
			//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ba: Expected Obj, but got Unknown
			//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c1: Expected Obj, but got Unknown
			//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c8: Expected Obj, but got Unknown
			//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cf: Expected Obj, but got Unknown
			//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d6: Expected Obj, but got Unknown
			//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02dd: Expected Obj, but got Unknown
			//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e4: Expected Obj, but got Unknown
			//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02eb: Expected Obj, but got Unknown
			//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f9: Expected Obj, but got Unknown
			//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0300: Expected Obj, but got Unknown
			//IL_0300: Unknown result type (might be due to invalid IL or missing references)
			//IL_0307: Expected Obj, but got Unknown
			//IL_0307: Unknown result type (might be due to invalid IL or missing references)
			//IL_030e: Expected Obj, but got Unknown
			//IL_030e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0315: Expected Obj, but got Unknown
			//IL_037f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0395: Unknown result type (might be due to invalid IL or missing references)
			//IL_039a: Unknown result type (might be due to invalid IL or missing references)
			//IL_03bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ce: Expected Obj, but got Unknown
			//IL_03e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f3: Expected Obj, but got Unknown
			//IL_03ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f8: Expected Obj, but got Unknown
			//IL_0422: Unknown result type (might be due to invalid IL or missing references)
			//IL_0438: Unknown result type (might be due to invalid IL or missing references)
			//IL_0456: Unknown result type (might be due to invalid IL or missing references)
			//IL_045b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0461: Expected Obj, but got Unknown
			//IL_0463: Unknown result type (might be due to invalid IL or missing references)
			//IL_0468: Unknown result type (might be due to invalid IL or missing references)
			//IL_046e: Expected Obj, but got Unknown
			//IL_046e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0478: Expected Obj, but got Unknown
			//IL_04a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_04cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_04d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_04dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_04e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_04f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0501: Unknown result type (might be due to invalid IL or missing references)
			//IL_0511: Unknown result type (might be due to invalid IL or missing references)
			//IL_0521: Unknown result type (might be due to invalid IL or missing references)
			//IL_0531: Unknown result type (might be due to invalid IL or missing references)
			//IL_0541: Unknown result type (might be due to invalid IL or missing references)
			//IL_0551: Unknown result type (might be due to invalid IL or missing references)
			//IL_0561: Unknown result type (might be due to invalid IL or missing references)
			//IL_0571: Unknown result type (might be due to invalid IL or missing references)
			//IL_0595: Expected Obj, but got Unknown
			//IL_0590: Unknown result type (might be due to invalid IL or missing references)
			//IL_059a: Expected Obj, but got Unknown
			//IL_059f: Expected Obj, but got Unknown
			//IL_05ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_05d4: Expected Obj, but got Unknown
			//IL_0607: Unknown result type (might be due to invalid IL or missing references)
			//IL_0650: Unknown result type (might be due to invalid IL or missing references)
			//IL_0655: Unknown result type (might be due to invalid IL or missing references)
			//IL_0660: Unknown result type (might be due to invalid IL or missing references)
			//IL_0665: Unknown result type (might be due to invalid IL or missing references)
			//IL_0675: Unknown result type (might be due to invalid IL or missing references)
			//IL_0685: Unknown result type (might be due to invalid IL or missing references)
			//IL_0695: Unknown result type (might be due to invalid IL or missing references)
			//IL_06a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_06b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_06c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_06d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_06e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_06f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0719: Expected Obj, but got Unknown
			//IL_0714: Unknown result type (might be due to invalid IL or missing references)
			//IL_071e: Expected Obj, but got Unknown
			//IL_0723: Expected Obj, but got Unknown
			//IL_074e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0758: Expected Obj, but got Unknown
			//IL_079d: Unknown result type (might be due to invalid IL or missing references)
			//IL_07b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_07e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_081f: Unknown result type (might be due to invalid IL or missing references)
			//IL_083c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0841: Unknown result type (might be due to invalid IL or missing references)
			//IL_084c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0851: Unknown result type (might be due to invalid IL or missing references)
			//IL_0861: Unknown result type (might be due to invalid IL or missing references)
			//IL_0871: Unknown result type (might be due to invalid IL or missing references)
			//IL_0881: Unknown result type (might be due to invalid IL or missing references)
			//IL_0891: Unknown result type (might be due to invalid IL or missing references)
			//IL_08a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_08b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_08c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_08d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_08e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0905: Expected Obj, but got Unknown
			//IL_0900: Unknown result type (might be due to invalid IL or missing references)
			//IL_090a: Expected Obj, but got Unknown
			//IL_090f: Expected Obj, but got Unknown
			//IL_0926: Unknown result type (might be due to invalid IL or missing references)
			//IL_0e29: Unknown result type (might be due to invalid IL or missing references)
			//IL_0e33: Expected Obj, but got Unknown
			//IL_0e4c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0e86: Unknown result type (might be due to invalid IL or missing references)
			//IL_0eb1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0eb6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0ec1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0ec6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0ed6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0ee6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0ef6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0f06: Unknown result type (might be due to invalid IL or missing references)
			//IL_0f16: Unknown result type (might be due to invalid IL or missing references)
			//IL_0f26: Unknown result type (might be due to invalid IL or missing references)
			//IL_0f36: Unknown result type (might be due to invalid IL or missing references)
			//IL_0f46: Unknown result type (might be due to invalid IL or missing references)
			//IL_0f56: Unknown result type (might be due to invalid IL or missing references)
			//IL_0f7a: Expected Obj, but got Unknown
			//IL_0f75: Unknown result type (might be due to invalid IL or missing references)
			//IL_0f7f: Expected Obj, but got Unknown
			//IL_0f84: Expected Obj, but got Unknown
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
			NameScope val36 = this._scope35;
			NameScope val37 = this._scope36;
			NameScope val38 = this._scope37;
			NameScope val39 = this._scope38;
			NameScope val40 = this._scope39;
			NameScope val41 = this._scope40;
			NameScope val42 = this._scope41;
			NameScope val43 = this._scope42;
			NameScope val44 = this._scope43;
			NameScope val45 = this._scope44;
			NameScope val46 = this._scope45;
			NameScope val47 = this._scope46;
			NameScope val48 = this._scope47;
			NameScope val49 = this._scope48;
			NameScope val50 = this._scope49;
			NameScope val51 = this._scope50;
			NameScope val52 = this._scope51;
			NameScope val53 = this._scope52;
			NameScope val54 = this._scope53;
			NameScope val55 = this._scope54;
			NameScope val56 = this._scope55;
			NameScope val57 = this._scope56;
			NameScope val58 = this._scope57;
			NameScope val59 = this._scope58;
			NameScope val60 = this._scope59;
			NameScope val61 = this._scope60;
			NameScope val62 = this._scope61;
			NameScope val63 = this._scope62;
			NameScope val64 = this._scope63;
			NameScope val65 = this._scope64;
			NameScope val66 = this._scope65;
			NameScope val67 = this._scope66;
			NameScope val68 = this._scope67;
			NameScope val69 = this._scope68;
			NameScope val70 = this._scope69;
			NameScope val71 = this._scope70;
			NameScope val72 = this._scope71;
			NameScope val73 = this._scope72;
			NameScope val74 = this._scope73;
			NameScope val75 = this._scope74;
			NameScope val76 = this._scope75;
			NameScope val77 = this._scope76;
			NameScope val78 = this._scope77;
			NameScope val79 = this._scope78;
			NameScope val80 = this._scope79;
			NameScope val81 = this._scope80;
			NameScope val82 = this._scope81;
			NameScope val83 = this._scope82;
			NameScope val84 = this._scope83;
			NameScope val85 = this._scope84;
			BindingExtension val86 = new BindingExtension();
			Label val87 = new Label();
			BindingExtension val88 = new BindingExtension();
			Label val89 = new Label();
			Grid val90 = new Grid();
			BindingExtension val91 = new BindingExtension();
			DataTemplate val92 = new DataTemplate();
			HorizontalStackLayout val93 = new HorizontalStackLayout();
			Label val94 = new Label();
			BindingExtension val95 = new BindingExtension();
			LotterBallView lotterBallView = new LotterBallView();
			HorizontalStackLayout val96 = new HorizontalStackLayout();
			VerticalStackLayout val97 = new VerticalStackLayout();
			Border val98 = new Border();
			Grid val99 = new Grid();
			NameScope val100 = new NameScope();
			NameScope.SetNameScope((BindableObject)(object)val99, (INameScope)(object)val100);
			((Element)val98).transientNamescope = (INameScope)(object)val100;
			((Element)val97).transientNamescope = (INameScope)(object)val100;
			((Element)val90).transientNamescope = (INameScope)(object)val100;
			((Element)val87).transientNamescope = (INameScope)(object)val100;
			((Element)val89).transientNamescope = (INameScope)(object)val100;
			((Element)val96).transientNamescope = (INameScope)(object)val100;
			((Element)val93).transientNamescope = (INameScope)(object)val100;
			((Element)val94).transientNamescope = (INameScope)(object)val100;
			((Element)lotterBallView).transientNamescope = (INameScope)(object)val100;
			((BindableObject)val98).SetValue(View.MarginProperty, (object)new Thickness(4.0));
			((BindableObject)val98).SetValue(Border.StrokeShapeProperty, (object)new RoundRectangle
			{
				CornerRadius = new CornerRadius(5.0, 5.0, 5.0, 5.0)
			});
			((BindableObject)val98).SetValue(VisualElement.BackgroundProperty, (object)new SolidColorBrush(new Color(230f / 255f, 178f / 255f, 132f / 255f, 127f / 255f)));
			((BindableObject)val98).SetValue(Border.StrokeThicknessProperty, (object)0.0);
			((BindableObject)val98).SetValue(Border.PaddingProperty, (object)new Thickness(10.0));
			((BindableObject)val90).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.Start);
			((BindableObject)val90).SetValue(Grid.ColumnDefinitionsProperty, (object)new ColumnDefinitionCollection(new ColumnDefinition[2]
			{
				new ColumnDefinition(GridLength.Auto),
				new ColumnDefinition(GridLength.Star)
			}));
			((BindableObject)val90).SetValue(View.MarginProperty, (object)new Thickness(0.0, 0.0, 0.0, 0.0));
			val86.StringFormat = "{0:D3}期";
			val86.Path = "Period";
			XamlServiceProvider val101 = new XamlServiceProvider();
			Type? typeFromHandle = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val102 = new XmlNamespaceResolver();
			val102.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val102.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val102.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
			val102.Add("shimmer", "clr-namespace:Syncfusion.Maui.Toolkit.Shimmer;assembly=Syncfusion.Maui.Toolkit");
			val102.Add("service", "clr-namespace:QFApp.Services.HeCai.mvcs.service");
			val102.Add("picker", "clr-namespace:Syncfusion.Maui.Toolkit.Picker;assembly=Syncfusion.Maui.Toolkit");
			val102.Add("buttons", "clr-namespace:Syncfusion.Maui.Buttons;assembly=Syncfusion.Maui.Buttons");
			val102.Add("bottomSheet", "clr-namespace:Syncfusion.Maui.Toolkit.BottomSheet;assembly=Syncfusion.Maui.Toolkit");
			val102.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			val102.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
			val101.Add(typeFromHandle, (object)new XamlTypeResolver((IXmlNamespaceResolver)val102, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_18).Assembly));
			BindingBase val103 = ((IMarkupExtension<BindingBase>)(object)val86).ProvideValue((IServiceProvider)val101);
			((BindableObject)val87).SetBinding(Label.TextProperty, val103);
			((BindableObject)val87).SetValue(Label.TextColorProperty, (object)new Color(83f / 255f, 83f / 255f, 83f / 255f, 1f));
			((BindableObject)val87).SetValue(Label.FontSizeProperty, (object)12.0);
			((BindableObject)val87).SetValue(Label.FontAttributesProperty, (object)(FontAttributes)1);
			((BindableObject)val87).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
			((Layout)val90).Children.Add((IView)(object)val87);
			((BindableObject)val89).SetValue(Grid.ColumnProperty, (object)1);
			val88.StringFormat = "{0:yyyy年MM月dd日}";
			val88.Path = "LotteryTime";
			XamlServiceProvider val104 = new XamlServiceProvider();
			Type? typeFromHandle2 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val105 = new XmlNamespaceResolver();
			val105.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val105.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val105.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
			val105.Add("shimmer", "clr-namespace:Syncfusion.Maui.Toolkit.Shimmer;assembly=Syncfusion.Maui.Toolkit");
			val105.Add("service", "clr-namespace:QFApp.Services.HeCai.mvcs.service");
			val105.Add("picker", "clr-namespace:Syncfusion.Maui.Toolkit.Picker;assembly=Syncfusion.Maui.Toolkit");
			val105.Add("buttons", "clr-namespace:Syncfusion.Maui.Buttons;assembly=Syncfusion.Maui.Buttons");
			val105.Add("bottomSheet", "clr-namespace:Syncfusion.Maui.Toolkit.BottomSheet;assembly=Syncfusion.Maui.Toolkit");
			val105.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			val105.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
			val104.Add(typeFromHandle2, (object)new XamlTypeResolver((IXmlNamespaceResolver)val105, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_18).Assembly));
			BindingBase val106 = ((IMarkupExtension<BindingBase>)(object)val88).ProvideValue((IServiceProvider)val104);
			((BindableObject)val89).SetBinding(Label.TextProperty, val106);
			((BindableObject)val89).SetValue(Label.TextColorProperty, (object)new Color(1f / 3f, 89f / 255f, 94f / 255f, 1f));
			((BindableObject)val89).SetValue(Label.FontSizeProperty, (object)12.0);
			((BindableObject)val89).SetValue(View.MarginProperty, (object)new Thickness(5.0, 0.0, 0.0, 0.0));
			((BindableObject)val89).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
			((Layout)val90).Children.Add((IView)(object)val89);
			((Layout)val97).Children.Add((IView)(object)val90);
			((BindableObject)val96).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.Center);
			((BindableObject)val96).SetValue(View.MarginProperty, (object)new Thickness(0.0, 5.0, 0.0, 0.0));
			val91.Path = "SixBalls";
			XamlServiceProvider val107 = new XamlServiceProvider();
			Type? typeFromHandle3 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val108 = new XmlNamespaceResolver();
			val108.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val108.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val108.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
			val108.Add("shimmer", "clr-namespace:Syncfusion.Maui.Toolkit.Shimmer;assembly=Syncfusion.Maui.Toolkit");
			val108.Add("service", "clr-namespace:QFApp.Services.HeCai.mvcs.service");
			val108.Add("picker", "clr-namespace:Syncfusion.Maui.Toolkit.Picker;assembly=Syncfusion.Maui.Toolkit");
			val108.Add("buttons", "clr-namespace:Syncfusion.Maui.Buttons;assembly=Syncfusion.Maui.Buttons");
			val108.Add("bottomSheet", "clr-namespace:Syncfusion.Maui.Toolkit.BottomSheet;assembly=Syncfusion.Maui.Toolkit");
			val108.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			val108.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
			val107.Add(typeFromHandle3, (object)new XamlTypeResolver((IXmlNamespaceResolver)val108, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_18).Assembly));
			BindingBase val109 = ((IMarkupExtension<BindingBase>)(object)val91).ProvideValue((IServiceProvider)val107);
			((BindableObject)val93).SetBinding(BindableLayout.ItemsSourceProperty, val109);
			((BindableObject)val93).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.Center);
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
			NameScope _scope35 = val36;
			NameScope _scope36 = val37;
			NameScope _scope37 = val38;
			NameScope _scope38 = val39;
			NameScope _scope39 = val40;
			NameScope _scope40 = val41;
			NameScope _scope41 = val42;
			NameScope _scope42 = val43;
			NameScope _scope43 = val44;
			NameScope _scope44 = val45;
			NameScope _scope45 = val46;
			NameScope _scope46 = val47;
			NameScope _scope47 = val48;
			NameScope _scope48 = val49;
			NameScope _scope49 = val50;
			NameScope _scope50 = val51;
			NameScope _scope51 = val52;
			NameScope _scope52 = val53;
			NameScope _scope53 = val54;
			NameScope _scope54 = val55;
			NameScope _scope55 = val56;
			NameScope _scope56 = val57;
			NameScope _scope57 = val58;
			NameScope _scope58 = val59;
			NameScope _scope59 = val60;
			NameScope _scope60 = val61;
			NameScope _scope61 = val62;
			NameScope _scope62 = val63;
			NameScope _scope63 = val64;
			NameScope _scope64 = val65;
			NameScope _scope65 = val66;
			NameScope _scope66 = val67;
			NameScope _scope67 = val68;
			NameScope _scope68 = val69;
			NameScope _scope69 = val70;
			NameScope _scope70 = val71;
			NameScope _scope71 = val72;
			NameScope _scope72 = val73;
			NameScope _scope73 = val74;
			NameScope _scope74 = val75;
			NameScope _scope75 = val76;
			NameScope _scope76 = val77;
			NameScope _scope77 = val78;
			NameScope _scope78 = val79;
			NameScope _scope79 = val80;
			NameScope _scope80 = val81;
			NameScope _scope81 = val82;
			NameScope _scope82 = val83;
			NameScope _scope83 = val84;
			NameScope _scope84 = val85;
			NameScope _scope85 = val100;
			NameScope _scope86 = val100;
			NameScope _scope87 = val100;
			NameScope _scope88 = val100;
			NameScope _scope89 = val100;
			NameScope _scope90 = val100;
			NameScope _scope91 = val100;
			NameScope _scope92 = val100;
			NameScope _scope93 = val100;
			NameScope _scope94 = val100;
			NameScope _scope95 = val100;
			NameScope _scope96 = val100;
			NameScope _scope97 = val100;
			NameScope _scope98 = val100;
			NameScope _scope99 = val100;
			NameScope _scope100 = val100;
			NameScope _scope101 = val100;
			NameScope _scope102 = val100;
			NameScope _scope103 = val100;
			NameScope _scope104 = val100;
			NameScope _scope105 = val100;
			NameScope _scope106 = val100;
			NameScope _scope107 = val100;
			NameScope _scope108 = val100;
			NameScope _scope109 = val100;
			NameScope _scope110 = val100;
			NameScope _scope111 = val100;
			NameScope _scope112 = val100;
			NameScope _scope113 = val100;
			NameScope _scope114 = val100;
			NameScope _scope115 = val100;
			NameScope _scope116 = val100;
			NameScope _scope117 = val100;
			NameScope _scope118 = val100;
			NameScope _scope119 = val100;
			NameScope _scope120 = val100;
			NameScope _scope121 = val100;
			NameScope _scope122 = val100;
			NameScope _scope123 = val100;
			NameScope _scope124 = val100;
			NameScope _scope125 = val100;
			NameScope _scope126 = val100;
			NameScope _scope127 = val100;
			NameScope _scope128 = val100;
			NameScope _scope129 = val100;
			NameScope _scope130 = val100;
			NameScope _scope131 = val100;
			NameScope _scope132 = val100;
			int length;
			object[] array = new object[(length = this.parentValues.Length) + 6];
			Array.Copy(this.parentValues, 0, array, 6, length);
			array[0] = val92;
			array[1] = val93;
			array[2] = val96;
			array[3] = val97;
			array[4] = val98;
			array[5] = val99;
			object[] parentValues = array;
			LotterSingleListPage root = this.root;
			((ElementTemplate)val92).LoadTemplate = () =>
			{
				//IL_0425: Unknown result type (might be due to invalid IL or missing references)
				//IL_042c: Expected Obj, but got Unknown
				//IL_042c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0433: Expected Obj, but got Unknown
				//IL_0433: Unknown result type (might be due to invalid IL or missing references)
				//IL_043a: Expected Obj, but got Unknown
				//IL_043a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0441: Expected Obj, but got Unknown
				//IL_0441: Unknown result type (might be due to invalid IL or missing references)
				//IL_0448: Expected Obj, but got Unknown
				//IL_044f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0456: Expected Obj, but got Unknown
				//IL_046d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0472: Unknown result type (might be due to invalid IL or missing references)
				//IL_047d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0482: Unknown result type (might be due to invalid IL or missing references)
				//IL_0492: Unknown result type (might be due to invalid IL or missing references)
				//IL_04a2: Unknown result type (might be due to invalid IL or missing references)
				//IL_04b2: Unknown result type (might be due to invalid IL or missing references)
				//IL_04c2: Unknown result type (might be due to invalid IL or missing references)
				//IL_04d2: Unknown result type (might be due to invalid IL or missing references)
				//IL_04e2: Unknown result type (might be due to invalid IL or missing references)
				//IL_04f2: Unknown result type (might be due to invalid IL or missing references)
				//IL_0502: Unknown result type (might be due to invalid IL or missing references)
				//IL_0512: Unknown result type (might be due to invalid IL or missing references)
				//IL_0536: Expected Obj, but got Unknown
				//IL_0531: Unknown result type (might be due to invalid IL or missing references)
				//IL_053b: Expected Obj, but got Unknown
				//IL_0540: Expected Obj, but got Unknown
				//IL_055e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0563: Unknown result type (might be due to invalid IL or missing references)
				//IL_061c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0621: Unknown result type (might be due to invalid IL or missing references)
				//IL_0624: Expected Obj, but got Unknown
				//IL_0629: Expected Obj, but got Unknown
				//IL_0629: Unknown result type (might be due to invalid IL or missing references)
				//IL_063b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0652: Expected Obj, but got Unknown
				//IL_066b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0670: Unknown result type (might be due to invalid IL or missing references)
				//IL_067b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0680: Unknown result type (might be due to invalid IL or missing references)
				//IL_0690: Unknown result type (might be due to invalid IL or missing references)
				//IL_06a0: Unknown result type (might be due to invalid IL or missing references)
				//IL_06b0: Unknown result type (might be due to invalid IL or missing references)
				//IL_06c0: Unknown result type (might be due to invalid IL or missing references)
				//IL_06d0: Unknown result type (might be due to invalid IL or missing references)
				//IL_06e0: Unknown result type (might be due to invalid IL or missing references)
				//IL_06f0: Unknown result type (might be due to invalid IL or missing references)
				//IL_0700: Unknown result type (might be due to invalid IL or missing references)
				//IL_0710: Unknown result type (might be due to invalid IL or missing references)
				//IL_0734: Expected Obj, but got Unknown
				//IL_072f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0739: Expected Obj, but got Unknown
				//IL_073e: Expected Obj, but got Unknown
				//IL_075c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0761: Unknown result type (might be due to invalid IL or missing references)
				//IL_081a: Unknown result type (might be due to invalid IL or missing references)
				//IL_081f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0822: Expected Obj, but got Unknown
				//IL_0827: Expected Obj, but got Unknown
				//IL_0827: Unknown result type (might be due to invalid IL or missing references)
				//IL_0839: Unknown result type (might be due to invalid IL or missing references)
				//IL_0850: Expected Obj, but got Unknown
				//IL_0869: Unknown result type (might be due to invalid IL or missing references)
				//IL_086e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0879: Unknown result type (might be due to invalid IL or missing references)
				//IL_087e: Unknown result type (might be due to invalid IL or missing references)
				//IL_088e: Unknown result type (might be due to invalid IL or missing references)
				//IL_089e: Unknown result type (might be due to invalid IL or missing references)
				//IL_08ae: Unknown result type (might be due to invalid IL or missing references)
				//IL_08be: Unknown result type (might be due to invalid IL or missing references)
				//IL_08ce: Unknown result type (might be due to invalid IL or missing references)
				//IL_08de: Unknown result type (might be due to invalid IL or missing references)
				//IL_08ee: Unknown result type (might be due to invalid IL or missing references)
				//IL_08fe: Unknown result type (might be due to invalid IL or missing references)
				//IL_090e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0932: Expected Obj, but got Unknown
				//IL_092d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0937: Expected Obj, but got Unknown
				//IL_093c: Expected Obj, but got Unknown
				//IL_096d: Unknown result type (might be due to invalid IL or missing references)
				NameScope val113 = _scope0;
				NameScope val114 = _scope1;
				NameScope val115 = _scope2;
				NameScope val116 = _scope3;
				NameScope val117 = _scope4;
				NameScope val118 = _scope5;
				NameScope val119 = _scope6;
				NameScope val120 = _scope7;
				NameScope val121 = _scope8;
				NameScope val122 = _scope9;
				NameScope val123 = _scope10;
				NameScope val124 = _scope11;
				NameScope val125 = _scope12;
				NameScope val126 = _scope13;
				NameScope val127 = _scope14;
				NameScope val128 = _scope15;
				NameScope val129 = _scope16;
				NameScope val130 = _scope17;
				NameScope val131 = _scope18;
				NameScope val132 = _scope19;
				NameScope val133 = _scope20;
				NameScope val134 = _scope21;
				NameScope val135 = _scope22;
				NameScope val136 = _scope23;
				NameScope val137 = _scope24;
				NameScope val138 = _scope25;
				NameScope val139 = _scope26;
				NameScope val140 = _scope27;
				NameScope val141 = _scope28;
				NameScope val142 = _scope29;
				NameScope val143 = _scope30;
				NameScope val144 = _scope31;
				NameScope val145 = _scope32;
				NameScope val146 = _scope33;
				NameScope val147 = _scope34;
				NameScope val148 = _scope35;
				NameScope val149 = _scope36;
				NameScope val150 = _scope37;
				NameScope val151 = _scope38;
				NameScope val152 = _scope39;
				NameScope val153 = _scope40;
				NameScope val154 = _scope41;
				NameScope val155 = _scope42;
				NameScope val156 = _scope43;
				NameScope val157 = _scope44;
				NameScope val158 = _scope45;
				NameScope val159 = _scope46;
				NameScope val160 = _scope47;
				NameScope val161 = _scope48;
				NameScope val162 = _scope49;
				NameScope val163 = _scope50;
				NameScope val164 = _scope51;
				NameScope val165 = _scope52;
				NameScope val166 = _scope53;
				NameScope val167 = _scope54;
				NameScope val168 = _scope55;
				NameScope val169 = _scope56;
				NameScope val170 = _scope57;
				NameScope val171 = _scope58;
				NameScope val172 = _scope59;
				NameScope val173 = _scope60;
				NameScope val174 = _scope61;
				NameScope val175 = _scope62;
				NameScope val176 = _scope63;
				NameScope val177 = _scope64;
				NameScope val178 = _scope65;
				NameScope val179 = _scope66;
				NameScope val180 = _scope67;
				NameScope val181 = _scope68;
				NameScope val182 = _scope69;
				NameScope val183 = _scope70;
				NameScope val184 = _scope71;
				NameScope val185 = _scope72;
				NameScope val186 = _scope73;
				NameScope val187 = _scope74;
				NameScope val188 = _scope75;
				NameScope val189 = _scope76;
				NameScope val190 = _scope77;
				NameScope val191 = _scope78;
				NameScope val192 = _scope79;
				NameScope val193 = _scope80;
				NameScope val194 = _scope81;
				NameScope val195 = _scope82;
				NameScope val196 = _scope83;
				NameScope val197 = _scope84;
				NameScope val198 = _scope85;
				NameScope val199 = _scope86;
				NameScope val200 = _scope87;
				NameScope val201 = _scope88;
				NameScope val202 = _scope89;
				NameScope val203 = _scope90;
				NameScope val204 = _scope91;
				NameScope val205 = _scope92;
				NameScope val206 = _scope93;
				NameScope val207 = _scope94;
				NameScope val208 = _scope95;
				NameScope val209 = _scope96;
				NameScope val210 = _scope97;
				NameScope val211 = _scope98;
				NameScope val212 = _scope99;
				NameScope val213 = _scope100;
				NameScope val214 = _scope101;
				NameScope val215 = _scope102;
				NameScope val216 = _scope103;
				NameScope val217 = _scope104;
				NameScope val218 = _scope105;
				NameScope val219 = _scope106;
				NameScope val220 = _scope107;
				NameScope val221 = _scope108;
				NameScope val222 = _scope109;
				NameScope val223 = _scope110;
				NameScope val224 = _scope111;
				NameScope val225 = _scope112;
				NameScope val226 = _scope113;
				NameScope val227 = _scope114;
				NameScope val228 = _scope115;
				NameScope val229 = _scope116;
				NameScope val230 = _scope117;
				NameScope val231 = _scope118;
				NameScope val232 = _scope119;
				NameScope val233 = _scope120;
				NameScope val234 = _scope121;
				NameScope val235 = _scope122;
				NameScope val236 = _scope123;
				NameScope val237 = _scope124;
				NameScope val238 = _scope125;
				NameScope val239 = _scope126;
				NameScope val240 = _scope127;
				NameScope val241 = _scope128;
				NameScope val242 = _scope129;
				NameScope val243 = _scope130;
				NameScope val244 = _scope131;
				NameScope val245 = _scope132;
				BindingExtension val246 = new BindingExtension();
				ReferenceExtension val247 = new ReferenceExtension();
				BindingExtension val248 = new BindingExtension();
				ReferenceExtension val249 = new ReferenceExtension();
				BindingExtension val250 = new BindingExtension();
				LotterBallView lotterBallView2 = new LotterBallView();
				NameScope val251 = new NameScope();
				NameScope.SetNameScope((BindableObject)(object)lotterBallView2, (INameScope)(object)val251);
				val246.Path = ".";
				XamlServiceProvider val252 = new XamlServiceProvider();
				Type? typeFromHandle5 = typeof(IXamlTypeResolver);
				XmlNamespaceResolver val253 = new XmlNamespaceResolver();
				val253.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
				val253.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
				val253.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
				val253.Add("shimmer", "clr-namespace:Syncfusion.Maui.Toolkit.Shimmer;assembly=Syncfusion.Maui.Toolkit");
				val253.Add("service", "clr-namespace:QFApp.Services.HeCai.mvcs.service");
				val253.Add("picker", "clr-namespace:Syncfusion.Maui.Toolkit.Picker;assembly=Syncfusion.Maui.Toolkit");
				val253.Add("buttons", "clr-namespace:Syncfusion.Maui.Buttons;assembly=Syncfusion.Maui.Buttons");
				val253.Add("bottomSheet", "clr-namespace:Syncfusion.Maui.Toolkit.BottomSheet;assembly=Syncfusion.Maui.Toolkit");
				val253.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
				val253.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
				val252.Add(typeFromHandle5, (object)new XamlTypeResolver((IXmlNamespaceResolver)val253, typeof(_003CLoadDataTemplate_003E_anonXamlCDataTemplate_19).Assembly));
				BindingBase val254 = ((IMarkupExtension<BindingBase>)(object)val246).ProvideValue((IServiceProvider)val252);
				((BindableObject)lotterBallView2).SetBinding(BindableObject.BindingContextProperty, val254);
				val247.Name = "me";
				XamlServiceProvider val255 = new XamlServiceProvider();
				Type? typeFromHandle6 = typeof(IProvideValueTarget);
				int length2;
				object[] array2 = new object[(length2 = parentValues.Length) + 2];
				Array.Copy(parentValues, 0, array2, 2, length2);
				array2[0] = val248;
				array2[1] = lotterBallView2;
				SimpleValueTargetProvider val256 = new SimpleValueTargetProvider(array2, (object)typeof(BindingExtension).GetRuntimeProperty("Source"), (INameScope[])(object)new NameScope[17]
				{
					val251, val251, val251, val234, val230, val227, val205, val199, val198, val182,
					val173, val165, val153, val149, val122, val121, val113
				}, (object)root);
				object obj = (object)val256;
				val255.Add(typeFromHandle6, (object)val256);
				val255.Add(typeof(IReferenceProvider), obj);
				val255.Add(typeof(IRootObjectProvider), obj);
				object source = ((IMarkupExtension)val247).ProvideValue((IServiceProvider)val255);
				val248.Source = source;
				val248.Path = "ShowBigOrSmall";
				XamlServiceProvider val257 = new XamlServiceProvider();
				Type? typeFromHandle7 = typeof(IXamlTypeResolver);
				XmlNamespaceResolver val258 = new XmlNamespaceResolver();
				val258.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
				val258.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
				val258.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
				val258.Add("shimmer", "clr-namespace:Syncfusion.Maui.Toolkit.Shimmer;assembly=Syncfusion.Maui.Toolkit");
				val258.Add("service", "clr-namespace:QFApp.Services.HeCai.mvcs.service");
				val258.Add("picker", "clr-namespace:Syncfusion.Maui.Toolkit.Picker;assembly=Syncfusion.Maui.Toolkit");
				val258.Add("buttons", "clr-namespace:Syncfusion.Maui.Buttons;assembly=Syncfusion.Maui.Buttons");
				val258.Add("bottomSheet", "clr-namespace:Syncfusion.Maui.Toolkit.BottomSheet;assembly=Syncfusion.Maui.Toolkit");
				val258.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
				val258.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
				val257.Add(typeFromHandle7, (object)new XamlTypeResolver((IXmlNamespaceResolver)val258, typeof(_003CLoadDataTemplate_003E_anonXamlCDataTemplate_19).Assembly));
				BindingBase val259 = ((IMarkupExtension<BindingBase>)(object)val248).ProvideValue((IServiceProvider)val257);
				((BindableObject)lotterBallView2).SetBinding(LotterBallView.ShowBigOrSmallProperty, val259);
				val249.Name = "me";
				XamlServiceProvider val260 = new XamlServiceProvider();
				Type? typeFromHandle8 = typeof(IProvideValueTarget);
				int length3;
				object[] array3 = new object[(length3 = parentValues.Length) + 2];
				Array.Copy(parentValues, 0, array3, 2, length3);
				array3[0] = val250;
				array3[1] = lotterBallView2;
				SimpleValueTargetProvider val261 = new SimpleValueTargetProvider(array3, (object)typeof(BindingExtension).GetRuntimeProperty("Source"), (INameScope[])(object)new NameScope[17]
				{
					val251, val251, val251, val234, val230, val227, val205, val199, val198, val182,
					val173, val165, val153, val149, val122, val121, val113
				}, (object)root);
				object obj2 = (object)val261;
				val260.Add(typeFromHandle8, (object)val261);
				val260.Add(typeof(IReferenceProvider), obj2);
				val260.Add(typeof(IRootObjectProvider), obj2);
				object source2 = ((IMarkupExtension)val249).ProvideValue((IServiceProvider)val260);
				val250.Source = source2;
				val250.Path = "ShowSingleOrDouble";
				XamlServiceProvider val262 = new XamlServiceProvider();
				Type? typeFromHandle9 = typeof(IXamlTypeResolver);
				XmlNamespaceResolver val263 = new XmlNamespaceResolver();
				val263.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
				val263.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
				val263.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
				val263.Add("shimmer", "clr-namespace:Syncfusion.Maui.Toolkit.Shimmer;assembly=Syncfusion.Maui.Toolkit");
				val263.Add("service", "clr-namespace:QFApp.Services.HeCai.mvcs.service");
				val263.Add("picker", "clr-namespace:Syncfusion.Maui.Toolkit.Picker;assembly=Syncfusion.Maui.Toolkit");
				val263.Add("buttons", "clr-namespace:Syncfusion.Maui.Buttons;assembly=Syncfusion.Maui.Buttons");
				val263.Add("bottomSheet", "clr-namespace:Syncfusion.Maui.Toolkit.BottomSheet;assembly=Syncfusion.Maui.Toolkit");
				val263.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
				val263.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
				val262.Add(typeFromHandle9, (object)new XamlTypeResolver((IXmlNamespaceResolver)val263, typeof(_003CLoadDataTemplate_003E_anonXamlCDataTemplate_19).Assembly));
				BindingBase val264 = ((IMarkupExtension<BindingBase>)(object)val250).ProvideValue((IServiceProvider)val262);
				((BindableObject)lotterBallView2).SetBinding(LotterBallView.ShowSingleOrDoubleProperty, val264);
				((BindableObject)lotterBallView2).SetValue(VisualElement.WidthRequestProperty, (object)40.0);
				((BindableObject)lotterBallView2).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
				return lotterBallView2;
			};
			((BindableObject)val93).SetValue(BindableLayout.ItemTemplateProperty, (object)val92);
			((Layout)val96).Children.Add((IView)(object)val93);
			((BindableObject)val94).SetValue(Label.TextProperty, (object)"+");
			((BindableObject)val94).SetValue(Label.FontSizeProperty, (object)20.0);
			((BindableObject)val94).SetValue(Label.TextColorProperty, (object)new Color(83f / 255f, 83f / 255f, 83f / 255f, 1f));
			((BindableObject)val94).SetValue(Label.FontAttributesProperty, (object)(FontAttributes)1);
			((BindableObject)val94).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
			((BindableObject)val94).SetValue(View.MarginProperty, (object)new Thickness(4.0, 0.0, 4.0, 10.0));
			((Layout)val96).Children.Add((IView)(object)val94);
			val95.Path = "SpeBall";
			XamlServiceProvider val110 = new XamlServiceProvider();
			Type? typeFromHandle4 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val111 = new XmlNamespaceResolver();
			val111.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val111.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val111.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
			val111.Add("shimmer", "clr-namespace:Syncfusion.Maui.Toolkit.Shimmer;assembly=Syncfusion.Maui.Toolkit");
			val111.Add("service", "clr-namespace:QFApp.Services.HeCai.mvcs.service");
			val111.Add("picker", "clr-namespace:Syncfusion.Maui.Toolkit.Picker;assembly=Syncfusion.Maui.Toolkit");
			val111.Add("buttons", "clr-namespace:Syncfusion.Maui.Buttons;assembly=Syncfusion.Maui.Buttons");
			val111.Add("bottomSheet", "clr-namespace:Syncfusion.Maui.Toolkit.BottomSheet;assembly=Syncfusion.Maui.Toolkit");
			val111.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			val111.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
			val110.Add(typeFromHandle4, (object)new XamlTypeResolver((IXmlNamespaceResolver)val111, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_18).Assembly));
			BindingBase val112 = ((IMarkupExtension<BindingBase>)(object)val95).ProvideValue((IServiceProvider)val110);
			((BindableObject)lotterBallView).SetBinding(BindableObject.BindingContextProperty, val112);
			((BindableObject)lotterBallView).SetValue(VisualElement.WidthRequestProperty, (object)40.0);
			((Layout)val96).Children.Add((IView)(object)lotterBallView);
			((Layout)val97).Children.Add((IView)(object)val96);
			((BindableObject)val98).SetValue(Border.ContentProperty, (object)val97);
			((Layout)val99).Children.Add((IView)(object)val98);
			return val99;
		}
	}

	public static readonly BindableProperty LotteryTypeNameProperty = BindableProperty.Create("LotteryTypeName", typeof(string), typeof(LotterSingleListPage), (object)"", (BindingMode)1);

	public static readonly BindableProperty LoadingProperty = BindableProperty.Create("Loading", typeof(bool), typeof(LotterSingleListPage), (object)false, (BindingMode)1);

	public static readonly BindableProperty MoreLoadingProperty = BindableProperty.Create("MoreLoading", typeof(bool), typeof(LotterSingleListPage), (object)false, (BindingMode)1);

	public static readonly BindableProperty YearIndexProperty = BindableProperty.Create("YearIndex", typeof(int), typeof(LotterSingleListPage), (object)(-1), (BindingMode)1);

	public static readonly BindableProperty YearsProperty = BindableProperty.Create("Years", typeof(ObservableCollection<string>), typeof(LotterSingleListPage), (object)new ObservableCollection<string>(), (BindingMode)1);

	public static readonly BindableProperty ShowBigOrSmallProperty = BindableProperty.Create("ShowBigOrSmall", typeof(bool), typeof(LotterSingleListPage), (object)false, (BindingMode)1);

	public static readonly BindableProperty ShowSingleOrDoubleProperty = BindableProperty.Create("ShowSingleOrDouble", typeof(bool), typeof(LotterSingleListPage), (object)false, (BindingMode)1);

	public static readonly BindableProperty ShowMergeBigOrSmallProperty = BindableProperty.Create("ShowMergeSingleOrDouble", typeof(bool), typeof(LotterSingleListPage), (object)false, (BindingMode)1);

	public static readonly BindableProperty ShowMergeSingleOrDoubleProperty = BindableProperty.Create("ShowMergeSingleOrDouble", typeof(bool), typeof(LotterSingleListPage), (object)false, (BindingMode)1);

	public static readonly BindableProperty ShowTailBigOrSmallProperty = BindableProperty.Create("ShowTailBigOrSmall", typeof(bool), typeof(LotterSingleListPage), (object)false, (BindingMode)1);

	private LotteryTypeEnum _lotteryType;

	private uint page = 1u;

	private uint pageSize = 50u;

	private bool __loading;

	private DateTime lastLoadTime = DateTime.Now.AddMinutes(-1.0);

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ContentPage me;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private StatusBarView statusBar;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? _popFilterCommand;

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

	public bool MoreLoading
	{
		get
		{
			return (bool)GetValue(MoreLoadingProperty);
		}
		set
		{
			SetValue(MoreLoadingProperty, (object)value);
		}
	}

	public int YearIndex
	{
		get
		{
			return (int)GetValue(YearIndexProperty);
		}
		set
		{
			SetValue(YearIndexProperty, (object)value);
			Items.Clear();
			page = 1u;
			Reload(needLoading: true, needDur: true);
		}
	}

	public ObservableCollection<string> Years
	{
		get
		{
			return (ObservableCollection<string>)GetValue(YearsProperty);
		}
		set
		{
			SetValue(YearsProperty, (object)value);
		}
	}

	public ObservableCollection<LotteryItemModel> Items { get; } = new ObservableCollection<LotteryItemModel>();

	public string LotteryTypeName
	{
		get
		{
			return (string)GetValue(LotteryTypeNameProperty);
		}
		set
		{
			SetValue(LotteryTypeNameProperty, (object)value);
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
				Items.Clear();
				page = 1u;
				Reload();
			}));
		}
	}

	public ICommand RemainingItemsThresholdReachedCommand
	{
		get
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected Obj, but got Unknown
			return (ICommand)new Command((Action)(() =>
			{
				if (!__loading)
				{
					Reload(needLoading: false);
				}
			}));
		}
	}

	public LotteryTypeEnum LotteryType
	{
		get
		{
			return _lotteryType;
		}
		set
		{
			if (_lotteryType != value)
			{
				_lotteryType = value;
				resetLotteryTypeName();
				RefreshCommand?.Execute(null);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand popFilterCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			RelayCommand obj = _popFilterCommand;
			if (obj == null)
			{
				RelayCommand val = new RelayCommand((Action)popFilter);
				RelayCommand val2 = val;
				_popFilterCommand = val;
				obj = val2;
			}
			return (IRelayCommand)(object)obj;
		}
	}

	private void popFilter()
	{
	}

	public LotterSingleListPage()
	{
		InitializeComponent();
	}

	private void resetLotteryTypeName()
	{
		switch (LotteryType)
		{
		case LotteryTypeEnum.港彩:
			LotteryTypeName = "香港六合彩";
			break;
		case LotteryTypeEnum.新澳彩:
			LotteryTypeName = "新澳门六合彩";
			break;
		case LotteryTypeEnum.澳彩:
			LotteryTypeName = "澳门六合彩";
			break;
		case LotteryTypeEnum.澳门六一彩:
			LotteryTypeName = "澳门六一彩";
			break;
		}
	}

	private async void handlerBackLastPage(object sender, TappedEventArgs e)
	{
		await HeCaiNav.BackAsync();
	}

	private void addItems(List<LotteryItemModel> items)
	{
		for (int i = 0; i < items.Count; i++)
		{
			LotteryItemModel item = items[i];
			if (!Items.Any((LotteryItemModel n) => n.Uuid == item.Uuid))
			{
				Items.Add(item);
			}
		}
	}

	public void Reload(bool needLoading = true, bool needDur = false)
	{
		DateTime now = DateTime.Now;
		if ((now - lastLoadTime).TotalMilliseconds < 500.0 || __loading)
		{
			return;
		}
		lastLoadTime = now;
		__loading = true;
		LotterResultService.GetLotterySinglePageListForm form = new LotterResultService.GetLotterySinglePageListForm
		{
			lotteryType = LotteryType,
			Page = page,
			PageSize = pageSize
		};
		if (YearIndex != -1 && Years.Count > YearIndex && YearIndex > 0)
		{
			form.year = Years[YearIndex];
		}
		else
		{
			form.startYear = DateTime.Now.AddYears(-1).Year.ToString();
			form.endYear = DateTime.Now.Year.ToString();
		}
		if (needLoading)
		{
			Loading = true;
		}
		MoreLoading = true;
		Task.Run(async () =>
		{
			if (needDur)
			{
				await Task.Delay(1000);
			}
			Body<PageResult<LotteryItemModel>> result = await SingleServiceInstance<LotterResultService>.Instance.GetPageList(form);
			if (result.code == 0)
			{
				MainThreadStaticClass.InvokeOnMainThread(() =>
				{
					addItems(result.result.Items);
				});
				if (result.result.CanNextPage)
				{
					page = result.result.Page + 1;
				}
			}
			else
			{
				MainThreadStaticClass.InvokeOnMainThread(() =>
				{
					((IAlert)Toast.Make("加载失败", (ToastDuration)0, 14.0)).Show(default(CancellationToken));
				});
			}
			__loading = false;
			MainThreadStaticClass.InvokeOnMainThread(() =>
			{
				Loading = false;
				MoreLoading = false;
			});
		});
	}

	private void me_Loaded(object sender, EventArgs e)
	{
	}

	public void ApplyQueryAttributes(IDictionary<string, object> query)
	{
		if (query.ContainsKey("LotteryType") && Enum.TryParse<LotteryTypeEnum>(query["LotteryType"].ToString(), out var result))
		{
			LotteryType = result;
		}
		query.Clear();
	}

	private void CollectionView_RemainingItemsThresholdReached(object sender, EventArgs e)
	{
		RemainingItemsThresholdReachedCommand.Execute(null);
	}

	private void me_Appearing(object sender, EventArgs e)
	{
		int year = DateTime.Now.Year;
		int num = 2010;
		ObservableCollection<string> observableCollection = new ObservableCollection<string> { DateTime.Now.AddYears(-1).Year + "-" + DateTime.Now.Year };
		for (int num2 = year; num2 > num; num2--)
		{
			observableCollection.Add(num2.ToString());
		}
		Years = observableCollection;
		YearIndex = 0;
	}

	private void me_Disappearing(object sender, EventArgs e)
	{
		Items.Clear();
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("me")]
	[MemberNotNull("statusBar")]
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
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Expected Obj, but got Unknown
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Expected Obj, but got Unknown
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Expected Obj, but got Unknown
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Expected Obj, but got Unknown
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b4: Expected Obj, but got Unknown
		//IL_02b9: Expected Obj, but got Unknown
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e2: Expected Obj, but got Unknown
		//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0308: Unknown result type (might be due to invalid IL or missing references)
		//IL_030d: Unknown result type (might be due to invalid IL or missing references)
		//IL_031d: Unknown result type (might be due to invalid IL or missing references)
		//IL_032d: Unknown result type (might be due to invalid IL or missing references)
		//IL_033d: Unknown result type (might be due to invalid IL or missing references)
		//IL_034d: Unknown result type (might be due to invalid IL or missing references)
		//IL_035d: Unknown result type (might be due to invalid IL or missing references)
		//IL_036d: Unknown result type (might be due to invalid IL or missing references)
		//IL_037d: Unknown result type (might be due to invalid IL or missing references)
		//IL_038d: Unknown result type (might be due to invalid IL or missing references)
		//IL_039d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c1: Expected Obj, but got Unknown
		//IL_03bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c6: Expected Obj, but got Unknown
		//IL_03cb: Expected Obj, but got Unknown
		//IL_03f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0400: Expected Obj, but got Unknown
		//IL_03fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0405: Expected Obj, but got Unknown
		//IL_040c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0422: Unknown result type (might be due to invalid IL or missing references)
		//IL_045c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0477: Unknown result type (might be due to invalid IL or missing references)
		//IL_047c: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fd: Expected Obj, but got Unknown
		//IL_0502: Expected Obj, but got Unknown
		//IL_0502: Unknown result type (might be due to invalid IL or missing references)
		//IL_0514: Unknown result type (might be due to invalid IL or missing references)
		//IL_052b: Expected Obj, but got Unknown
		//IL_0541: Unknown result type (might be due to invalid IL or missing references)
		//IL_0546: Unknown result type (might be due to invalid IL or missing references)
		//IL_0551: Unknown result type (might be due to invalid IL or missing references)
		//IL_0556: Unknown result type (might be due to invalid IL or missing references)
		//IL_0566: Unknown result type (might be due to invalid IL or missing references)
		//IL_0576: Unknown result type (might be due to invalid IL or missing references)
		//IL_0586: Unknown result type (might be due to invalid IL or missing references)
		//IL_0596: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_060a: Expected Obj, but got Unknown
		//IL_0605: Unknown result type (might be due to invalid IL or missing references)
		//IL_060f: Expected Obj, but got Unknown
		//IL_0614: Expected Obj, but got Unknown
		//IL_0666: Unknown result type (might be due to invalid IL or missing references)
		//IL_066b: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ed: Expected Obj, but got Unknown
		//IL_06f2: Expected Obj, but got Unknown
		//IL_06f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0704: Unknown result type (might be due to invalid IL or missing references)
		//IL_071b: Expected Obj, but got Unknown
		//IL_0734: Unknown result type (might be due to invalid IL or missing references)
		//IL_0739: Unknown result type (might be due to invalid IL or missing references)
		//IL_0744: Unknown result type (might be due to invalid IL or missing references)
		//IL_0749: Unknown result type (might be due to invalid IL or missing references)
		//IL_0759: Unknown result type (might be due to invalid IL or missing references)
		//IL_0769: Unknown result type (might be due to invalid IL or missing references)
		//IL_0779: Unknown result type (might be due to invalid IL or missing references)
		//IL_0789: Unknown result type (might be due to invalid IL or missing references)
		//IL_0799: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_07fd: Expected Obj, but got Unknown
		//IL_07f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0802: Expected Obj, but got Unknown
		//IL_0807: Expected Obj, but got Unknown
		//IL_081e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0858: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_08bd: Expected Obj, but got Unknown
		//IL_08bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ca: Expected Obj, but got Unknown
		//IL_08ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d4: Expected Obj, but got Unknown
		//IL_0905: Unknown result type (might be due to invalid IL or missing references)
		//IL_090a: Unknown result type (might be due to invalid IL or missing references)
		//IL_097a: Unknown result type (might be due to invalid IL or missing references)
		//IL_097f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0982: Expected Obj, but got Unknown
		//IL_0987: Expected Obj, but got Unknown
		//IL_0987: Unknown result type (might be due to invalid IL or missing references)
		//IL_0999: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b0: Expected Obj, but got Unknown
		//IL_09c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_09de: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_09fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a0e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a1e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a2e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a3e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a4e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a5e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a6e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a92: Expected Obj, but got Unknown
		//IL_0a8d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a97: Expected Obj, but got Unknown
		//IL_0a9c: Expected Obj, but got Unknown
		//IL_0aba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0abf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b2f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b34: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b37: Expected Obj, but got Unknown
		//IL_0b3c: Expected Obj, but got Unknown
		//IL_0b3c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b4e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b65: Expected Obj, but got Unknown
		//IL_0b7e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b83: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b8e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b93: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ba3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bb3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bc3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bd3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bf3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c03: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c13: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c23: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c47: Expected Obj, but got Unknown
		//IL_0c42: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c4c: Expected Obj, but got Unknown
		//IL_0c51: Expected Obj, but got Unknown
		//IL_0ca6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cbc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cfd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d02: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d7c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d81: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d84: Expected Obj, but got Unknown
		//IL_0d89: Expected Obj, but got Unknown
		//IL_0d89: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d9b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0db2: Expected Obj, but got Unknown
		//IL_0dcb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dd0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ddb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0de0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0df0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e00: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e10: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e20: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e30: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e40: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e50: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e60: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e70: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e94: Expected Obj, but got Unknown
		//IL_0e8f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e99: Expected Obj, but got Unknown
		//IL_0e9e: Expected Obj, but got Unknown
		//IL_0ebc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ec1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f46: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f4b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f4e: Expected Obj, but got Unknown
		//IL_0f53: Expected Obj, but got Unknown
		//IL_0f53: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f65: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f7c: Expected Obj, but got Unknown
		//IL_0f95: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f9a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fa5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0faa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fda: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ffa: Unknown result type (might be due to invalid IL or missing references)
		//IL_100a: Unknown result type (might be due to invalid IL or missing references)
		//IL_101a: Unknown result type (might be due to invalid IL or missing references)
		//IL_102a: Unknown result type (might be due to invalid IL or missing references)
		//IL_103a: Unknown result type (might be due to invalid IL or missing references)
		//IL_105e: Expected Obj, but got Unknown
		//IL_1059: Unknown result type (might be due to invalid IL or missing references)
		//IL_1063: Expected Obj, but got Unknown
		//IL_1068: Expected Obj, but got Unknown
		//IL_1428: Unknown result type (might be due to invalid IL or missing references)
		//IL_142d: Unknown result type (might be due to invalid IL or missing references)
		//IL_149d: Unknown result type (might be due to invalid IL or missing references)
		//IL_14a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_14a5: Expected Obj, but got Unknown
		//IL_14aa: Expected Obj, but got Unknown
		//IL_14aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_14bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_14d3: Expected Obj, but got Unknown
		//IL_14ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_14f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_14fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_1501: Unknown result type (might be due to invalid IL or missing references)
		//IL_1511: Unknown result type (might be due to invalid IL or missing references)
		//IL_1521: Unknown result type (might be due to invalid IL or missing references)
		//IL_1531: Unknown result type (might be due to invalid IL or missing references)
		//IL_1541: Unknown result type (might be due to invalid IL or missing references)
		//IL_1551: Unknown result type (might be due to invalid IL or missing references)
		//IL_1561: Unknown result type (might be due to invalid IL or missing references)
		//IL_1571: Unknown result type (might be due to invalid IL or missing references)
		//IL_1581: Unknown result type (might be due to invalid IL or missing references)
		//IL_1591: Unknown result type (might be due to invalid IL or missing references)
		//IL_15b5: Expected Obj, but got Unknown
		//IL_15b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_15ba: Expected Obj, but got Unknown
		//IL_15bf: Expected Obj, but got Unknown
		//IL_1625: Unknown result type (might be due to invalid IL or missing references)
		ReferenceExtension val = new ReferenceExtension();
		BindingExtension val2 = new BindingExtension();
		ReferenceExtension val3 = new ReferenceExtension();
		BindingExtension val4 = new BindingExtension();
		ReferenceExtension val5 = new ReferenceExtension();
		BindingExtension val6 = new BindingExtension();
		Picker val7 = new Picker();
		HorizontalStackLayout val8 = new HorizontalStackLayout();
		StatusBarView statusBarView = new StatusBarView();
		ReferenceExtension val9 = new ReferenceExtension();
		BindingExtension val10 = new BindingExtension();
		ReferenceExtension val11 = new ReferenceExtension();
		BindingExtension val12 = new BindingExtension();
		ReferenceExtension val13 = new ReferenceExtension();
		BindingExtension val14 = new BindingExtension();
		ReferenceExtension val15 = new ReferenceExtension();
		BindingExtension val16 = new BindingExtension();
		DataTemplate val17 = new DataTemplate();
		CollectionView val18 = new CollectionView();
		SfShimmer val19 = new SfShimmer();
		RefreshView val20 = new RefreshView();
		ReferenceExtension val21 = new ReferenceExtension();
		BindingExtension val22 = new BindingExtension();
		Label val23 = new Label();
		Grid val24 = new Grid();
		NavigationBarView navigationBarView = new NavigationBarView();
		Grid val25 = new Grid();
		Grid val26 = new Grid();
		LotterSingleListPage lotterSingleListPage;
		NameScope val27 = (NameScope)(((object)NameScope.GetNameScope((BindableObject)(object)(lotterSingleListPage = this))) ?? ((object)new NameScope()));
		NameScope.SetNameScope((BindableObject)(object)lotterSingleListPage, (INameScope)(object)val27);
		((INameScope)val27).RegisterName("me", (object)lotterSingleListPage);
		if (((Element)lotterSingleListPage).StyleId == null)
		{
			((Element)lotterSingleListPage).StyleId = "me";
		}
		((Element)val26).transientNamescope = (INameScope)(object)val27;
		((Element)val25).transientNamescope = (INameScope)(object)val27;
		((Element)statusBarView).transientNamescope = (INameScope)(object)val27;
		((INameScope)val27).RegisterName("statusBar", (object)statusBarView);
		if (((Element)statusBarView).StyleId == null)
		{
			((Element)statusBarView).StyleId = "statusBar";
		}
		((Element)val8).transientNamescope = (INameScope)(object)val27;
		((Element)val7).transientNamescope = (INameScope)(object)val27;
		((Element)val24).transientNamescope = (INameScope)(object)val27;
		((Element)val20).transientNamescope = (INameScope)(object)val27;
		((Element)val19).transientNamescope = (INameScope)(object)val27;
		((Element)val18).transientNamescope = (INameScope)(object)val27;
		((Element)val23).transientNamescope = (INameScope)(object)val27;
		((Element)navigationBarView).transientNamescope = (INameScope)(object)val27;
		me = (ContentPage)(object)lotterSingleListPage;
		statusBar = statusBarView;
		((BindableObject)lotterSingleListPage).SetValue(Shell.NavBarIsVisibleProperty, (object)false);
		((BindableObject)lotterSingleListPage).SetValue(Page.TitleProperty, (object)" ");
		((VisualElement)lotterSingleListPage).Loaded += lotterSingleListPage.me_Loaded;
		((Page)lotterSingleListPage).Appearing += lotterSingleListPage.me_Appearing;
		((Page)lotterSingleListPage).Disappearing += lotterSingleListPage.me_Disappearing;
		((BindableObject)val25).SetValue(Grid.RowDefinitionsProperty, (object)new RowDefinitionCollection(new RowDefinition[3]
		{
			new RowDefinition(GridLength.Auto),
			new RowDefinition(GridLength.Star),
			new RowDefinition(GridLength.Auto)
		}));
		val.Name = "me";
		XamlServiceProvider val28 = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 5];
		array[0] = val2;
		array[1] = statusBarView;
		array[2] = val25;
		array[3] = val26;
		array[4] = lotterSingleListPage;
		SimpleValueTargetProvider val29 = new SimpleValueTargetProvider(array, (object)typeof(BindingExtension).GetRuntimeProperty("Source"), (INameScope[])(object)new NameScope[6] { val27, val27, val27, val27, val27, val27 }, (object)lotterSingleListPage);
		object obj = (object)val29;
		val28.Add(typeFromHandle, (object)val29);
		val28.Add(typeof(IReferenceProvider), obj);
		val28.Add(typeof(IRootObjectProvider), obj);
		object source = ((IMarkupExtension)val).ProvideValue((IServiceProvider)val28);
		val2.Source = source;
		val2.Path = "LotteryTypeName";
		XamlServiceProvider val30 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val31 = new XmlNamespaceResolver();
		val31.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val31.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val31.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
		val31.Add("shimmer", "clr-namespace:Syncfusion.Maui.Toolkit.Shimmer;assembly=Syncfusion.Maui.Toolkit");
		val31.Add("service", "clr-namespace:QFApp.Services.HeCai.mvcs.service");
		val31.Add("picker", "clr-namespace:Syncfusion.Maui.Toolkit.Picker;assembly=Syncfusion.Maui.Toolkit");
		val31.Add("buttons", "clr-namespace:Syncfusion.Maui.Buttons;assembly=Syncfusion.Maui.Buttons");
		val31.Add("bottomSheet", "clr-namespace:Syncfusion.Maui.Toolkit.BottomSheet;assembly=Syncfusion.Maui.Toolkit");
		val31.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val31.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
		val30.Add(typeFromHandle2, (object)new XamlTypeResolver((IXmlNamespaceResolver)val31, typeof(LotterSingleListPage).Assembly));
		BindingBase val32 = ((IMarkupExtension<BindingBase>)(object)val2).ProvideValue((IServiceProvider)val30);
		((BindableObject)statusBarView).SetBinding(StatusBarView.TitleProperty, val32);
		((BindableObject)statusBarView).SetValue(VisualElement.BackgroundProperty, (object)new SolidColorBrush(new Color(230f / 255f, 178f / 255f, 132f / 255f, 1f)));
		((BindableObject)val8).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.End);
		((BindableObject)val8).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
		((BindableObject)val8).SetValue(Microsoft.Maui.Controls.Layout.PaddingProperty, (object)new Thickness(0.0, 0.0, 20.0, 0.0));
		val3.Name = "me";
		XamlServiceProvider val33 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 7];
		array2[0] = val4;
		array2[1] = val7;
		array2[2] = val8;
		array2[3] = statusBarView;
		array2[4] = val25;
		array2[5] = val26;
		array2[6] = lotterSingleListPage;
		SimpleValueTargetProvider val34 = new SimpleValueTargetProvider(array2, (object)typeof(BindingExtension).GetRuntimeProperty("Source"), (INameScope[])(object)new NameScope[8] { val27, val27, val27, val27, val27, val27, val27, val27 }, (object)lotterSingleListPage);
		object obj2 = (object)val34;
		val33.Add(typeFromHandle3, (object)val34);
		val33.Add(typeof(IReferenceProvider), obj2);
		val33.Add(typeof(IRootObjectProvider), obj2);
		object source2 = ((IMarkupExtension)val3).ProvideValue((IServiceProvider)val33);
		val4.Source = source2;
		val4.Path = "Years";
		XamlServiceProvider val35 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val36 = new XmlNamespaceResolver();
		val36.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val36.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val36.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
		val36.Add("shimmer", "clr-namespace:Syncfusion.Maui.Toolkit.Shimmer;assembly=Syncfusion.Maui.Toolkit");
		val36.Add("service", "clr-namespace:QFApp.Services.HeCai.mvcs.service");
		val36.Add("picker", "clr-namespace:Syncfusion.Maui.Toolkit.Picker;assembly=Syncfusion.Maui.Toolkit");
		val36.Add("buttons", "clr-namespace:Syncfusion.Maui.Buttons;assembly=Syncfusion.Maui.Buttons");
		val36.Add("bottomSheet", "clr-namespace:Syncfusion.Maui.Toolkit.BottomSheet;assembly=Syncfusion.Maui.Toolkit");
		val36.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val36.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
		val35.Add(typeFromHandle4, (object)new XamlTypeResolver((IXmlNamespaceResolver)val36, typeof(LotterSingleListPage).Assembly));
		BindingBase val37 = ((IMarkupExtension<BindingBase>)(object)val4).ProvideValue((IServiceProvider)val35);
		((BindableObject)val7).SetBinding(Picker.ItemsSourceProperty, val37);
		((BindableObject)val7).SetValue(Picker.TextColorProperty, (object)Colors.Black);
		((BindableObject)val7).SetValue(VisualElement.BackgroundProperty, (object)Brush.Transparent);
		((BindableObject)val7).SetValue(Picker.FontAttributesProperty, (object)(FontAttributes)1);
		val5.Name = "me";
		XamlServiceProvider val38 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 7];
		array3[0] = val6;
		array3[1] = val7;
		array3[2] = val8;
		array3[3] = statusBarView;
		array3[4] = val25;
		array3[5] = val26;
		array3[6] = lotterSingleListPage;
		SimpleValueTargetProvider val39 = new SimpleValueTargetProvider(array3, (object)typeof(BindingExtension).GetRuntimeProperty("Source"), (INameScope[])(object)new NameScope[8] { val27, val27, val27, val27, val27, val27, val27, val27 }, (object)lotterSingleListPage);
		object obj3 = (object)val39;
		val38.Add(typeFromHandle5, (object)val39);
		val38.Add(typeof(IReferenceProvider), obj3);
		val38.Add(typeof(IRootObjectProvider), obj3);
		object source3 = ((IMarkupExtension)val5).ProvideValue((IServiceProvider)val38);
		val6.Source = source3;
		val6.Path = "YearIndex";
		XamlServiceProvider val40 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val41 = new XmlNamespaceResolver();
		val41.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val41.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val41.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
		val41.Add("shimmer", "clr-namespace:Syncfusion.Maui.Toolkit.Shimmer;assembly=Syncfusion.Maui.Toolkit");
		val41.Add("service", "clr-namespace:QFApp.Services.HeCai.mvcs.service");
		val41.Add("picker", "clr-namespace:Syncfusion.Maui.Toolkit.Picker;assembly=Syncfusion.Maui.Toolkit");
		val41.Add("buttons", "clr-namespace:Syncfusion.Maui.Buttons;assembly=Syncfusion.Maui.Buttons");
		val41.Add("bottomSheet", "clr-namespace:Syncfusion.Maui.Toolkit.BottomSheet;assembly=Syncfusion.Maui.Toolkit");
		val41.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val41.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
		val40.Add(typeFromHandle6, (object)new XamlTypeResolver((IXmlNamespaceResolver)val41, typeof(LotterSingleListPage).Assembly));
		BindingBase val42 = ((IMarkupExtension<BindingBase>)(object)val6).ProvideValue((IServiceProvider)val40);
		((BindableObject)val7).SetBinding(Picker.SelectedIndexProperty, val42);
		((BindableObject)val7).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.End);
		((BindableObject)val7).SetValue(View.MarginProperty, (object)new Thickness(0.0, 0.0, 20.0, 0.0));
		((Layout)val8).Children.Add((IView)(object)val7);
		((BindableObject)statusBarView).SetValue(StatusBarView.SlotRightContentProperty, (object)val8);
		((Layout)val25).Children.Add((IView)(object)statusBarView);
		((BindableObject)val24).SetValue(Grid.RowProperty, (object)1);
		((BindableObject)val24).SetValue(Grid.RowDefinitionsProperty, (object)new RowDefinitionCollection(new RowDefinition[2]
		{
			new RowDefinition(GridLength.Star),
			new RowDefinition(GridLength.Auto)
		}));
		((BindableObject)val24).SetValue(VisualElement.BackgroundProperty, (object)Brush.White);
		((BindableObject)val20).SetValue(Grid.RowProperty, (object)0);
		val9.Name = "me";
		XamlServiceProvider val43 = new XamlServiceProvider();
		Type? typeFromHandle7 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 6];
		array4[0] = val10;
		array4[1] = val20;
		array4[2] = val24;
		array4[3] = val25;
		array4[4] = val26;
		array4[5] = lotterSingleListPage;
		SimpleValueTargetProvider val44 = new SimpleValueTargetProvider(array4, (object)typeof(BindingExtension).GetRuntimeProperty("Source"), (INameScope[])(object)new NameScope[7] { val27, val27, val27, val27, val27, val27, val27 }, (object)lotterSingleListPage);
		object obj4 = (object)val44;
		val43.Add(typeFromHandle7, (object)val44);
		val43.Add(typeof(IReferenceProvider), obj4);
		val43.Add(typeof(IRootObjectProvider), obj4);
		object source4 = ((IMarkupExtension)val9).ProvideValue((IServiceProvider)val43);
		val10.Source = source4;
		val10.Path = "RefreshCommand";
		XamlServiceProvider val45 = new XamlServiceProvider();
		Type? typeFromHandle8 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val46 = new XmlNamespaceResolver();
		val46.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val46.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val46.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
		val46.Add("shimmer", "clr-namespace:Syncfusion.Maui.Toolkit.Shimmer;assembly=Syncfusion.Maui.Toolkit");
		val46.Add("service", "clr-namespace:QFApp.Services.HeCai.mvcs.service");
		val46.Add("picker", "clr-namespace:Syncfusion.Maui.Toolkit.Picker;assembly=Syncfusion.Maui.Toolkit");
		val46.Add("buttons", "clr-namespace:Syncfusion.Maui.Buttons;assembly=Syncfusion.Maui.Buttons");
		val46.Add("bottomSheet", "clr-namespace:Syncfusion.Maui.Toolkit.BottomSheet;assembly=Syncfusion.Maui.Toolkit");
		val46.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val46.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
		val45.Add(typeFromHandle8, (object)new XamlTypeResolver((IXmlNamespaceResolver)val46, typeof(LotterSingleListPage).Assembly));
		BindingBase val47 = ((IMarkupExtension<BindingBase>)(object)val10).ProvideValue((IServiceProvider)val45);
		((BindableObject)val20).SetBinding(RefreshView.CommandProperty, val47);
		val11.Name = "me";
		XamlServiceProvider val48 = new XamlServiceProvider();
		Type? typeFromHandle9 = typeof(IProvideValueTarget);
		object[] array5 = new object[0 + 6];
		array5[0] = val12;
		array5[1] = val20;
		array5[2] = val24;
		array5[3] = val25;
		array5[4] = val26;
		array5[5] = lotterSingleListPage;
		SimpleValueTargetProvider val49 = new SimpleValueTargetProvider(array5, (object)typeof(BindingExtension).GetRuntimeProperty("Source"), (INameScope[])(object)new NameScope[7] { val27, val27, val27, val27, val27, val27, val27 }, (object)lotterSingleListPage);
		object obj5 = (object)val49;
		val48.Add(typeFromHandle9, (object)val49);
		val48.Add(typeof(IReferenceProvider), obj5);
		val48.Add(typeof(IRootObjectProvider), obj5);
		object source5 = ((IMarkupExtension)val11).ProvideValue((IServiceProvider)val48);
		val12.Source = source5;
		val12.Path = "Loading";
		XamlServiceProvider val50 = new XamlServiceProvider();
		Type? typeFromHandle10 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val51 = new XmlNamespaceResolver();
		val51.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val51.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val51.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
		val51.Add("shimmer", "clr-namespace:Syncfusion.Maui.Toolkit.Shimmer;assembly=Syncfusion.Maui.Toolkit");
		val51.Add("service", "clr-namespace:QFApp.Services.HeCai.mvcs.service");
		val51.Add("picker", "clr-namespace:Syncfusion.Maui.Toolkit.Picker;assembly=Syncfusion.Maui.Toolkit");
		val51.Add("buttons", "clr-namespace:Syncfusion.Maui.Buttons;assembly=Syncfusion.Maui.Buttons");
		val51.Add("bottomSheet", "clr-namespace:Syncfusion.Maui.Toolkit.BottomSheet;assembly=Syncfusion.Maui.Toolkit");
		val51.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val51.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
		val50.Add(typeFromHandle10, (object)new XamlTypeResolver((IXmlNamespaceResolver)val51, typeof(LotterSingleListPage).Assembly));
		BindingBase val52 = ((IMarkupExtension<BindingBase>)(object)val12).ProvideValue((IServiceProvider)val50);
		((BindableObject)val20).SetBinding(RefreshView.IsRefreshingProperty, val52);
		((BindableObject)val20).SetValue(VisualElement.MaximumWidthRequestProperty, (object)800.0);
		((BindableObject)val20).SetValue(View.MarginProperty, (object)new Thickness(0.0, 0.0, 0.0, 10.0));
		((BindableObject)val19).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Fill);
		((BindableObject)val19).SetValue(SfShimmer.RepeatCountProperty, (object)8);
		((BindableObject)val19).SetValue(SfShimmer.TypeProperty, (object)(ShimmerType)6);
		val13.Name = "me";
		XamlServiceProvider val53 = new XamlServiceProvider();
		Type? typeFromHandle11 = typeof(IProvideValueTarget);
		object[] array6 = new object[0 + 7];
		array6[0] = val14;
		array6[1] = val19;
		array6[2] = val20;
		array6[3] = val24;
		array6[4] = val25;
		array6[5] = val26;
		array6[6] = lotterSingleListPage;
		SimpleValueTargetProvider val54 = new SimpleValueTargetProvider(array6, (object)typeof(BindingExtension).GetRuntimeProperty("Source"), (INameScope[])(object)new NameScope[8] { val27, val27, val27, val27, val27, val27, val27, val27 }, (object)lotterSingleListPage);
		object obj6 = (object)val54;
		val53.Add(typeFromHandle11, (object)val54);
		val53.Add(typeof(IReferenceProvider), obj6);
		val53.Add(typeof(IRootObjectProvider), obj6);
		object source6 = ((IMarkupExtension)val13).ProvideValue((IServiceProvider)val53);
		val14.Source = source6;
		val14.Path = "Loading";
		XamlServiceProvider val55 = new XamlServiceProvider();
		Type? typeFromHandle12 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val56 = new XmlNamespaceResolver();
		val56.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val56.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val56.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
		val56.Add("shimmer", "clr-namespace:Syncfusion.Maui.Toolkit.Shimmer;assembly=Syncfusion.Maui.Toolkit");
		val56.Add("service", "clr-namespace:QFApp.Services.HeCai.mvcs.service");
		val56.Add("picker", "clr-namespace:Syncfusion.Maui.Toolkit.Picker;assembly=Syncfusion.Maui.Toolkit");
		val56.Add("buttons", "clr-namespace:Syncfusion.Maui.Buttons;assembly=Syncfusion.Maui.Buttons");
		val56.Add("bottomSheet", "clr-namespace:Syncfusion.Maui.Toolkit.BottomSheet;assembly=Syncfusion.Maui.Toolkit");
		val56.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val56.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
		val55.Add(typeFromHandle12, (object)new XamlTypeResolver((IXmlNamespaceResolver)val56, typeof(LotterSingleListPage).Assembly));
		BindingBase val57 = ((IMarkupExtension<BindingBase>)(object)val14).ProvideValue((IServiceProvider)val55);
		((BindableObject)val19).SetBinding(SfShimmer.IsActiveProperty, val57);
		val15.Name = "me";
		XamlServiceProvider val58 = new XamlServiceProvider();
		Type? typeFromHandle13 = typeof(IProvideValueTarget);
		object[] array7 = new object[0 + 8];
		array7[0] = val16;
		array7[1] = val18;
		array7[2] = val19;
		array7[3] = val20;
		array7[4] = val24;
		array7[5] = val25;
		array7[6] = val26;
		array7[7] = lotterSingleListPage;
		SimpleValueTargetProvider val59 = new SimpleValueTargetProvider(array7, (object)typeof(BindingExtension).GetRuntimeProperty("Source"), (INameScope[])(object)new NameScope[9] { val27, val27, val27, val27, val27, val27, val27, val27, val27 }, (object)lotterSingleListPage);
		object obj7 = (object)val59;
		val58.Add(typeFromHandle13, (object)val59);
		val58.Add(typeof(IReferenceProvider), obj7);
		val58.Add(typeof(IRootObjectProvider), obj7);
		object source7 = ((IMarkupExtension)val15).ProvideValue((IServiceProvider)val58);
		val16.Source = source7;
		val16.Path = "Items";
		XamlServiceProvider val60 = new XamlServiceProvider();
		Type? typeFromHandle14 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val61 = new XmlNamespaceResolver();
		val61.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val61.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val61.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
		val61.Add("shimmer", "clr-namespace:Syncfusion.Maui.Toolkit.Shimmer;assembly=Syncfusion.Maui.Toolkit");
		val61.Add("service", "clr-namespace:QFApp.Services.HeCai.mvcs.service");
		val61.Add("picker", "clr-namespace:Syncfusion.Maui.Toolkit.Picker;assembly=Syncfusion.Maui.Toolkit");
		val61.Add("buttons", "clr-namespace:Syncfusion.Maui.Buttons;assembly=Syncfusion.Maui.Buttons");
		val61.Add("bottomSheet", "clr-namespace:Syncfusion.Maui.Toolkit.BottomSheet;assembly=Syncfusion.Maui.Toolkit");
		val61.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val61.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
		val60.Add(typeFromHandle14, (object)new XamlTypeResolver((IXmlNamespaceResolver)val61, typeof(LotterSingleListPage).Assembly));
		BindingBase val62 = ((IMarkupExtension<BindingBase>)(object)val16).ProvideValue((IServiceProvider)val60);
		((BindableObject)val18).SetBinding(ItemsView.ItemsSourceProperty, val62);
		((BindableObject)val18).SetValue(ItemsView.RemainingItemsThresholdProperty, (object)1);
		((ItemsView)val18).RemainingItemsThresholdReached += lotterSingleListPage.CollectionView_RemainingItemsThresholdReached;
		((BindableObject)val18).SetValue(SelectableItemsView.SelectionModeProperty, (object)(SelectionMode)0);
		((BindableObject)val18).SetValue(ItemsView.VerticalScrollBarVisibilityProperty, (object)(ScrollBarVisibility)2);
		NameScope _scope0 = val27;
		NameScope _scope1 = val27;
		NameScope _scope2 = val27;
		NameScope _scope3 = val27;
		NameScope _scope4 = val27;
		NameScope _scope5 = val27;
		NameScope _scope6 = val27;
		NameScope _scope7 = val27;
		NameScope _scope8 = val27;
		NameScope _scope9 = val27;
		NameScope _scope10 = val27;
		NameScope _scope11 = val27;
		NameScope _scope12 = val27;
		NameScope _scope13 = val27;
		NameScope _scope14 = val27;
		NameScope _scope15 = val27;
		NameScope _scope16 = val27;
		NameScope _scope17 = val27;
		NameScope _scope18 = val27;
		NameScope _scope19 = val27;
		NameScope _scope20 = val27;
		NameScope _scope21 = val27;
		NameScope _scope22 = val27;
		NameScope _scope23 = val27;
		NameScope _scope24 = val27;
		NameScope _scope25 = val27;
		NameScope _scope26 = val27;
		NameScope _scope27 = val27;
		NameScope _scope28 = val27;
		NameScope _scope29 = val27;
		NameScope _scope30 = val27;
		NameScope _scope31 = val27;
		NameScope _scope32 = val27;
		NameScope _scope33 = val27;
		NameScope _scope34 = val27;
		NameScope _scope35 = val27;
		NameScope _scope36 = val27;
		NameScope _scope37 = val27;
		NameScope _scope38 = val27;
		NameScope _scope39 = val27;
		NameScope _scope40 = val27;
		NameScope _scope41 = val27;
		NameScope _scope42 = val27;
		NameScope _scope43 = val27;
		NameScope _scope44 = val27;
		NameScope _scope45 = val27;
		NameScope _scope46 = val27;
		NameScope _scope47 = val27;
		NameScope _scope48 = val27;
		NameScope _scope49 = val27;
		NameScope _scope50 = val27;
		NameScope _scope51 = val27;
		NameScope _scope52 = val27;
		NameScope _scope53 = val27;
		NameScope _scope54 = val27;
		NameScope _scope55 = val27;
		NameScope _scope56 = val27;
		NameScope _scope57 = val27;
		NameScope _scope58 = val27;
		NameScope _scope59 = val27;
		NameScope _scope60 = val27;
		NameScope _scope61 = val27;
		NameScope _scope62 = val27;
		NameScope _scope63 = val27;
		NameScope _scope64 = val27;
		NameScope _scope65 = val27;
		NameScope _scope66 = val27;
		NameScope _scope67 = val27;
		NameScope _scope68 = val27;
		NameScope _scope69 = val27;
		NameScope _scope70 = val27;
		NameScope _scope71 = val27;
		NameScope _scope72 = val27;
		NameScope _scope73 = val27;
		NameScope _scope74 = val27;
		NameScope _scope75 = val27;
		NameScope _scope76 = val27;
		NameScope _scope77 = val27;
		NameScope _scope78 = val27;
		NameScope _scope79 = val27;
		NameScope _scope80 = val27;
		NameScope _scope81 = val27;
		NameScope _scope82 = val27;
		NameScope _scope83 = val27;
		NameScope _scope84 = val27;
		object[] array8 = new object[0 + 8];
		array8[0] = val17;
		array8[1] = val18;
		array8[2] = val19;
		array8[3] = val20;
		array8[4] = val24;
		array8[5] = val25;
		array8[6] = val26;
		array8[7] = lotterSingleListPage;
		object[] parentValues = array8;
		LotterSingleListPage root = lotterSingleListPage;
		((ElementTemplate)val17).LoadTemplate = () =>
		{
			//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ac: Expected Obj, but got Unknown
			//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b3: Expected Obj, but got Unknown
			//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ba: Expected Obj, but got Unknown
			//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c1: Expected Obj, but got Unknown
			//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c8: Expected Obj, but got Unknown
			//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cf: Expected Obj, but got Unknown
			//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d6: Expected Obj, but got Unknown
			//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02dd: Expected Obj, but got Unknown
			//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e4: Expected Obj, but got Unknown
			//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02eb: Expected Obj, but got Unknown
			//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f9: Expected Obj, but got Unknown
			//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0300: Expected Obj, but got Unknown
			//IL_0300: Unknown result type (might be due to invalid IL or missing references)
			//IL_0307: Expected Obj, but got Unknown
			//IL_0307: Unknown result type (might be due to invalid IL or missing references)
			//IL_030e: Expected Obj, but got Unknown
			//IL_030e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0315: Expected Obj, but got Unknown
			//IL_037f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0395: Unknown result type (might be due to invalid IL or missing references)
			//IL_039a: Unknown result type (might be due to invalid IL or missing references)
			//IL_03bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ce: Expected Obj, but got Unknown
			//IL_03e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f3: Expected Obj, but got Unknown
			//IL_03ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f8: Expected Obj, but got Unknown
			//IL_0422: Unknown result type (might be due to invalid IL or missing references)
			//IL_0438: Unknown result type (might be due to invalid IL or missing references)
			//IL_0456: Unknown result type (might be due to invalid IL or missing references)
			//IL_045b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0461: Expected Obj, but got Unknown
			//IL_0463: Unknown result type (might be due to invalid IL or missing references)
			//IL_0468: Unknown result type (might be due to invalid IL or missing references)
			//IL_046e: Expected Obj, but got Unknown
			//IL_046e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0478: Expected Obj, but got Unknown
			//IL_04a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_04cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_04d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_04dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_04e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_04f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0501: Unknown result type (might be due to invalid IL or missing references)
			//IL_0511: Unknown result type (might be due to invalid IL or missing references)
			//IL_0521: Unknown result type (might be due to invalid IL or missing references)
			//IL_0531: Unknown result type (might be due to invalid IL or missing references)
			//IL_0541: Unknown result type (might be due to invalid IL or missing references)
			//IL_0551: Unknown result type (might be due to invalid IL or missing references)
			//IL_0561: Unknown result type (might be due to invalid IL or missing references)
			//IL_0571: Unknown result type (might be due to invalid IL or missing references)
			//IL_0595: Expected Obj, but got Unknown
			//IL_0590: Unknown result type (might be due to invalid IL or missing references)
			//IL_059a: Expected Obj, but got Unknown
			//IL_059f: Expected Obj, but got Unknown
			//IL_05ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_05d4: Expected Obj, but got Unknown
			//IL_0607: Unknown result type (might be due to invalid IL or missing references)
			//IL_0650: Unknown result type (might be due to invalid IL or missing references)
			//IL_0655: Unknown result type (might be due to invalid IL or missing references)
			//IL_0660: Unknown result type (might be due to invalid IL or missing references)
			//IL_0665: Unknown result type (might be due to invalid IL or missing references)
			//IL_0675: Unknown result type (might be due to invalid IL or missing references)
			//IL_0685: Unknown result type (might be due to invalid IL or missing references)
			//IL_0695: Unknown result type (might be due to invalid IL or missing references)
			//IL_06a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_06b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_06c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_06d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_06e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_06f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0719: Expected Obj, but got Unknown
			//IL_0714: Unknown result type (might be due to invalid IL or missing references)
			//IL_071e: Expected Obj, but got Unknown
			//IL_0723: Expected Obj, but got Unknown
			//IL_074e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0758: Expected Obj, but got Unknown
			//IL_079d: Unknown result type (might be due to invalid IL or missing references)
			//IL_07b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_07e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_081f: Unknown result type (might be due to invalid IL or missing references)
			//IL_083c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0841: Unknown result type (might be due to invalid IL or missing references)
			//IL_084c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0851: Unknown result type (might be due to invalid IL or missing references)
			//IL_0861: Unknown result type (might be due to invalid IL or missing references)
			//IL_0871: Unknown result type (might be due to invalid IL or missing references)
			//IL_0881: Unknown result type (might be due to invalid IL or missing references)
			//IL_0891: Unknown result type (might be due to invalid IL or missing references)
			//IL_08a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_08b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_08c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_08d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_08e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0905: Expected Obj, but got Unknown
			//IL_0900: Unknown result type (might be due to invalid IL or missing references)
			//IL_090a: Expected Obj, but got Unknown
			//IL_090f: Expected Obj, but got Unknown
			//IL_0926: Unknown result type (might be due to invalid IL or missing references)
			//IL_0e29: Unknown result type (might be due to invalid IL or missing references)
			//IL_0e33: Expected Obj, but got Unknown
			//IL_0e4c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0e86: Unknown result type (might be due to invalid IL or missing references)
			//IL_0eb1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0eb6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0ec1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0ec6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0ed6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0ee6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0ef6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0f06: Unknown result type (might be due to invalid IL or missing references)
			//IL_0f16: Unknown result type (might be due to invalid IL or missing references)
			//IL_0f26: Unknown result type (might be due to invalid IL or missing references)
			//IL_0f36: Unknown result type (might be due to invalid IL or missing references)
			//IL_0f46: Unknown result type (might be due to invalid IL or missing references)
			//IL_0f56: Unknown result type (might be due to invalid IL or missing references)
			//IL_0f7a: Expected Obj, but got Unknown
			//IL_0f75: Unknown result type (might be due to invalid IL or missing references)
			//IL_0f7f: Expected Obj, but got Unknown
			//IL_0f84: Expected Obj, but got Unknown
			NameScope val68 = _scope0;
			NameScope val69 = _scope1;
			NameScope val70 = _scope2;
			NameScope val71 = _scope3;
			NameScope val72 = _scope4;
			NameScope val73 = _scope5;
			NameScope val74 = _scope6;
			NameScope val75 = _scope7;
			NameScope val76 = _scope8;
			NameScope val77 = _scope9;
			NameScope val78 = _scope10;
			NameScope val79 = _scope11;
			NameScope val80 = _scope12;
			NameScope val81 = _scope13;
			NameScope val82 = _scope14;
			NameScope val83 = _scope15;
			NameScope val84 = _scope16;
			NameScope val85 = _scope17;
			NameScope val86 = _scope18;
			NameScope val87 = _scope19;
			NameScope val88 = _scope20;
			NameScope val89 = _scope21;
			NameScope val90 = _scope22;
			NameScope val91 = _scope23;
			NameScope val92 = _scope24;
			NameScope val93 = _scope25;
			NameScope val94 = _scope26;
			NameScope val95 = _scope27;
			NameScope val96 = _scope28;
			NameScope val97 = _scope29;
			NameScope val98 = _scope30;
			NameScope val99 = _scope31;
			NameScope val100 = _scope32;
			NameScope val101 = _scope33;
			NameScope val102 = _scope34;
			NameScope val103 = _scope35;
			NameScope val104 = _scope36;
			NameScope val105 = _scope37;
			NameScope val106 = _scope38;
			NameScope val107 = _scope39;
			NameScope val108 = _scope40;
			NameScope val109 = _scope41;
			NameScope val110 = _scope42;
			NameScope val111 = _scope43;
			NameScope val112 = _scope44;
			NameScope val113 = _scope45;
			NameScope val114 = _scope46;
			NameScope val115 = _scope47;
			NameScope val116 = _scope48;
			NameScope val117 = _scope49;
			NameScope val118 = _scope50;
			NameScope val119 = _scope51;
			NameScope val120 = _scope52;
			NameScope val121 = _scope53;
			NameScope val122 = _scope54;
			NameScope val123 = _scope55;
			NameScope val124 = _scope56;
			NameScope val125 = _scope57;
			NameScope val126 = _scope58;
			NameScope val127 = _scope59;
			NameScope val128 = _scope60;
			NameScope val129 = _scope61;
			NameScope val130 = _scope62;
			NameScope val131 = _scope63;
			NameScope val132 = _scope64;
			NameScope val133 = _scope65;
			NameScope val134 = _scope66;
			NameScope val135 = _scope67;
			NameScope val136 = _scope68;
			NameScope val137 = _scope69;
			NameScope val138 = _scope70;
			NameScope val139 = _scope71;
			NameScope val140 = _scope72;
			NameScope val141 = _scope73;
			NameScope val142 = _scope74;
			NameScope val143 = _scope75;
			NameScope val144 = _scope76;
			NameScope val145 = _scope77;
			NameScope val146 = _scope78;
			NameScope val147 = _scope79;
			NameScope val148 = _scope80;
			NameScope val149 = _scope81;
			NameScope val150 = _scope82;
			NameScope val151 = _scope83;
			NameScope val152 = _scope84;
			BindingExtension val153 = new BindingExtension();
			Label val154 = new Label();
			BindingExtension val155 = new BindingExtension();
			Label val156 = new Label();
			Grid val157 = new Grid();
			BindingExtension val158 = new BindingExtension();
			DataTemplate val159 = new DataTemplate();
			HorizontalStackLayout val160 = new HorizontalStackLayout();
			Label val161 = new Label();
			BindingExtension val162 = new BindingExtension();
			LotterBallView lotterBallView = new LotterBallView();
			HorizontalStackLayout val163 = new HorizontalStackLayout();
			VerticalStackLayout val164 = new VerticalStackLayout();
			Border val165 = new Border();
			Grid val166 = new Grid();
			NameScope val167 = new NameScope();
			NameScope.SetNameScope((BindableObject)(object)val166, (INameScope)(object)val167);
			((Element)val165).transientNamescope = (INameScope)(object)val167;
			((Element)val164).transientNamescope = (INameScope)(object)val167;
			((Element)val157).transientNamescope = (INameScope)(object)val167;
			((Element)val154).transientNamescope = (INameScope)(object)val167;
			((Element)val156).transientNamescope = (INameScope)(object)val167;
			((Element)val163).transientNamescope = (INameScope)(object)val167;
			((Element)val160).transientNamescope = (INameScope)(object)val167;
			((Element)val161).transientNamescope = (INameScope)(object)val167;
			((Element)lotterBallView).transientNamescope = (INameScope)(object)val167;
			((BindableObject)val165).SetValue(View.MarginProperty, (object)new Thickness(4.0));
			((BindableObject)val165).SetValue(Border.StrokeShapeProperty, (object)new RoundRectangle
			{
				CornerRadius = new CornerRadius(5.0, 5.0, 5.0, 5.0)
			});
			((BindableObject)val165).SetValue(VisualElement.BackgroundProperty, (object)new SolidColorBrush(new Color(230f / 255f, 178f / 255f, 132f / 255f, 127f / 255f)));
			((BindableObject)val165).SetValue(Border.StrokeThicknessProperty, (object)0.0);
			((BindableObject)val165).SetValue(Border.PaddingProperty, (object)new Thickness(10.0));
			((BindableObject)val157).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.Start);
			((BindableObject)val157).SetValue(Grid.ColumnDefinitionsProperty, (object)new ColumnDefinitionCollection(new ColumnDefinition[2]
			{
				new ColumnDefinition(GridLength.Auto),
				new ColumnDefinition(GridLength.Star)
			}));
			((BindableObject)val157).SetValue(View.MarginProperty, (object)new Thickness(0.0, 0.0, 0.0, 0.0));
			val153.StringFormat = "{0:D3}期";
			val153.Path = "Period";
			XamlServiceProvider val168 = new XamlServiceProvider();
			Type? typeFromHandle17 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val169 = new XmlNamespaceResolver();
			val169.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val169.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val169.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
			val169.Add("shimmer", "clr-namespace:Syncfusion.Maui.Toolkit.Shimmer;assembly=Syncfusion.Maui.Toolkit");
			val169.Add("service", "clr-namespace:QFApp.Services.HeCai.mvcs.service");
			val169.Add("picker", "clr-namespace:Syncfusion.Maui.Toolkit.Picker;assembly=Syncfusion.Maui.Toolkit");
			val169.Add("buttons", "clr-namespace:Syncfusion.Maui.Buttons;assembly=Syncfusion.Maui.Buttons");
			val169.Add("bottomSheet", "clr-namespace:Syncfusion.Maui.Toolkit.BottomSheet;assembly=Syncfusion.Maui.Toolkit");
			val169.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			val169.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
			val168.Add(typeFromHandle17, (object)new XamlTypeResolver((IXmlNamespaceResolver)val169, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_18).Assembly));
			BindingBase val170 = ((IMarkupExtension<BindingBase>)(object)val153).ProvideValue((IServiceProvider)val168);
			((BindableObject)val154).SetBinding(Label.TextProperty, val170);
			((BindableObject)val154).SetValue(Label.TextColorProperty, (object)new Color(83f / 255f, 83f / 255f, 83f / 255f, 1f));
			((BindableObject)val154).SetValue(Label.FontSizeProperty, (object)12.0);
			((BindableObject)val154).SetValue(Label.FontAttributesProperty, (object)(FontAttributes)1);
			((BindableObject)val154).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
			((Layout)val157).Children.Add((IView)(object)val154);
			((BindableObject)val156).SetValue(Grid.ColumnProperty, (object)1);
			val155.StringFormat = "{0:yyyy年MM月dd日}";
			val155.Path = "LotteryTime";
			XamlServiceProvider val171 = new XamlServiceProvider();
			Type? typeFromHandle18 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val172 = new XmlNamespaceResolver();
			val172.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val172.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val172.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
			val172.Add("shimmer", "clr-namespace:Syncfusion.Maui.Toolkit.Shimmer;assembly=Syncfusion.Maui.Toolkit");
			val172.Add("service", "clr-namespace:QFApp.Services.HeCai.mvcs.service");
			val172.Add("picker", "clr-namespace:Syncfusion.Maui.Toolkit.Picker;assembly=Syncfusion.Maui.Toolkit");
			val172.Add("buttons", "clr-namespace:Syncfusion.Maui.Buttons;assembly=Syncfusion.Maui.Buttons");
			val172.Add("bottomSheet", "clr-namespace:Syncfusion.Maui.Toolkit.BottomSheet;assembly=Syncfusion.Maui.Toolkit");
			val172.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			val172.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
			val171.Add(typeFromHandle18, (object)new XamlTypeResolver((IXmlNamespaceResolver)val172, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_18).Assembly));
			BindingBase val173 = ((IMarkupExtension<BindingBase>)(object)val155).ProvideValue((IServiceProvider)val171);
			((BindableObject)val156).SetBinding(Label.TextProperty, val173);
			((BindableObject)val156).SetValue(Label.TextColorProperty, (object)new Color(1f / 3f, 89f / 255f, 94f / 255f, 1f));
			((BindableObject)val156).SetValue(Label.FontSizeProperty, (object)12.0);
			((BindableObject)val156).SetValue(View.MarginProperty, (object)new Thickness(5.0, 0.0, 0.0, 0.0));
			((BindableObject)val156).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
			((Layout)val157).Children.Add((IView)(object)val156);
			((Layout)val164).Children.Add((IView)(object)val157);
			((BindableObject)val163).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.Center);
			((BindableObject)val163).SetValue(View.MarginProperty, (object)new Thickness(0.0, 5.0, 0.0, 0.0));
			val158.Path = "SixBalls";
			XamlServiceProvider val174 = new XamlServiceProvider();
			Type? typeFromHandle19 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val175 = new XmlNamespaceResolver();
			val175.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val175.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val175.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
			val175.Add("shimmer", "clr-namespace:Syncfusion.Maui.Toolkit.Shimmer;assembly=Syncfusion.Maui.Toolkit");
			val175.Add("service", "clr-namespace:QFApp.Services.HeCai.mvcs.service");
			val175.Add("picker", "clr-namespace:Syncfusion.Maui.Toolkit.Picker;assembly=Syncfusion.Maui.Toolkit");
			val175.Add("buttons", "clr-namespace:Syncfusion.Maui.Buttons;assembly=Syncfusion.Maui.Buttons");
			val175.Add("bottomSheet", "clr-namespace:Syncfusion.Maui.Toolkit.BottomSheet;assembly=Syncfusion.Maui.Toolkit");
			val175.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			val175.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
			val174.Add(typeFromHandle19, (object)new XamlTypeResolver((IXmlNamespaceResolver)val175, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_18).Assembly));
			BindingBase val176 = ((IMarkupExtension<BindingBase>)(object)val158).ProvideValue((IServiceProvider)val174);
			((BindableObject)val160).SetBinding(BindableLayout.ItemsSourceProperty, val176);
			((BindableObject)val160).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.Center);
			NameScope _scope85 = val68;
			NameScope _scope86 = val69;
			NameScope _scope87 = val70;
			NameScope _scope88 = val71;
			NameScope _scope89 = val72;
			NameScope _scope90 = val73;
			NameScope _scope91 = val74;
			NameScope _scope92 = val75;
			NameScope _scope93 = val76;
			NameScope _scope94 = val77;
			NameScope _scope95 = val78;
			NameScope _scope96 = val79;
			NameScope _scope97 = val80;
			NameScope _scope98 = val81;
			NameScope _scope99 = val82;
			NameScope _scope100 = val83;
			NameScope _scope101 = val84;
			NameScope _scope102 = val85;
			NameScope _scope103 = val86;
			NameScope _scope104 = val87;
			NameScope _scope105 = val88;
			NameScope _scope106 = val89;
			NameScope _scope107 = val90;
			NameScope _scope108 = val91;
			NameScope _scope109 = val92;
			NameScope _scope110 = val93;
			NameScope _scope111 = val94;
			NameScope _scope112 = val95;
			NameScope _scope113 = val96;
			NameScope _scope114 = val97;
			NameScope _scope115 = val98;
			NameScope _scope116 = val99;
			NameScope _scope117 = val100;
			NameScope _scope118 = val101;
			NameScope _scope119 = val102;
			NameScope _scope120 = val103;
			NameScope _scope121 = val104;
			NameScope _scope122 = val105;
			NameScope _scope123 = val106;
			NameScope _scope124 = val107;
			NameScope _scope125 = val108;
			NameScope _scope126 = val109;
			NameScope _scope127 = val110;
			NameScope _scope128 = val111;
			NameScope _scope129 = val112;
			NameScope _scope130 = val113;
			NameScope _scope131 = val114;
			NameScope _scope132 = val115;
			NameScope _scope133 = val116;
			NameScope _scope134 = val117;
			NameScope _scope135 = val118;
			NameScope _scope136 = val119;
			NameScope _scope137 = val120;
			NameScope _scope138 = val121;
			NameScope _scope139 = val122;
			NameScope _scope140 = val123;
			NameScope _scope141 = val124;
			NameScope _scope142 = val125;
			NameScope _scope143 = val126;
			NameScope _scope144 = val127;
			NameScope _scope145 = val128;
			NameScope _scope146 = val129;
			NameScope _scope147 = val130;
			NameScope _scope148 = val131;
			NameScope _scope149 = val132;
			NameScope _scope150 = val133;
			NameScope _scope151 = val134;
			NameScope _scope152 = val135;
			NameScope _scope153 = val136;
			NameScope _scope154 = val137;
			NameScope _scope155 = val138;
			NameScope _scope156 = val139;
			NameScope _scope157 = val140;
			NameScope _scope158 = val141;
			NameScope _scope159 = val142;
			NameScope _scope160 = val143;
			NameScope _scope161 = val144;
			NameScope _scope162 = val145;
			NameScope _scope163 = val146;
			NameScope _scope164 = val147;
			NameScope _scope165 = val148;
			NameScope _scope166 = val149;
			NameScope _scope167 = val150;
			NameScope _scope168 = val151;
			NameScope _scope169 = val152;
			NameScope _scope170 = val167;
			NameScope _scope171 = val167;
			NameScope _scope172 = val167;
			NameScope _scope173 = val167;
			NameScope _scope174 = val167;
			NameScope _scope175 = val167;
			NameScope _scope176 = val167;
			NameScope _scope177 = val167;
			NameScope _scope178 = val167;
			NameScope _scope179 = val167;
			NameScope _scope180 = val167;
			NameScope _scope181 = val167;
			NameScope _scope182 = val167;
			NameScope _scope183 = val167;
			NameScope _scope184 = val167;
			NameScope _scope185 = val167;
			NameScope _scope186 = val167;
			NameScope _scope187 = val167;
			NameScope _scope188 = val167;
			NameScope _scope189 = val167;
			NameScope _scope190 = val167;
			NameScope _scope191 = val167;
			NameScope _scope192 = val167;
			NameScope _scope193 = val167;
			NameScope _scope194 = val167;
			NameScope _scope195 = val167;
			NameScope _scope196 = val167;
			NameScope _scope197 = val167;
			NameScope _scope198 = val167;
			NameScope _scope199 = val167;
			NameScope _scope200 = val167;
			NameScope _scope201 = val167;
			NameScope _scope202 = val167;
			NameScope _scope203 = val167;
			NameScope _scope204 = val167;
			NameScope _scope205 = val167;
			NameScope _scope206 = val167;
			NameScope _scope207 = val167;
			NameScope _scope208 = val167;
			NameScope _scope209 = val167;
			NameScope _scope210 = val167;
			NameScope _scope211 = val167;
			NameScope _scope212 = val167;
			NameScope _scope213 = val167;
			NameScope _scope214 = val167;
			NameScope _scope215 = val167;
			NameScope _scope216 = val167;
			NameScope _scope217 = val167;
			int length;
			object[] array10 = new object[(length = parentValues.Length) + 6];
			Array.Copy(parentValues, 0, array10, 6, length);
			array10[0] = val159;
			array10[1] = val160;
			array10[2] = val163;
			array10[3] = val164;
			array10[4] = val165;
			array10[5] = val166;
			object[] parentValues2 = array10;
			LotterSingleListPage root2 = root;
			((ElementTemplate)val159).LoadTemplate = () =>
			{
				//IL_0425: Unknown result type (might be due to invalid IL or missing references)
				//IL_042c: Expected Obj, but got Unknown
				//IL_042c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0433: Expected Obj, but got Unknown
				//IL_0433: Unknown result type (might be due to invalid IL or missing references)
				//IL_043a: Expected Obj, but got Unknown
				//IL_043a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0441: Expected Obj, but got Unknown
				//IL_0441: Unknown result type (might be due to invalid IL or missing references)
				//IL_0448: Expected Obj, but got Unknown
				//IL_044f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0456: Expected Obj, but got Unknown
				//IL_046d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0472: Unknown result type (might be due to invalid IL or missing references)
				//IL_047d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0482: Unknown result type (might be due to invalid IL or missing references)
				//IL_0492: Unknown result type (might be due to invalid IL or missing references)
				//IL_04a2: Unknown result type (might be due to invalid IL or missing references)
				//IL_04b2: Unknown result type (might be due to invalid IL or missing references)
				//IL_04c2: Unknown result type (might be due to invalid IL or missing references)
				//IL_04d2: Unknown result type (might be due to invalid IL or missing references)
				//IL_04e2: Unknown result type (might be due to invalid IL or missing references)
				//IL_04f2: Unknown result type (might be due to invalid IL or missing references)
				//IL_0502: Unknown result type (might be due to invalid IL or missing references)
				//IL_0512: Unknown result type (might be due to invalid IL or missing references)
				//IL_0536: Expected Obj, but got Unknown
				//IL_0531: Unknown result type (might be due to invalid IL or missing references)
				//IL_053b: Expected Obj, but got Unknown
				//IL_0540: Expected Obj, but got Unknown
				//IL_055e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0563: Unknown result type (might be due to invalid IL or missing references)
				//IL_061c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0621: Unknown result type (might be due to invalid IL or missing references)
				//IL_0624: Expected Obj, but got Unknown
				//IL_0629: Expected Obj, but got Unknown
				//IL_0629: Unknown result type (might be due to invalid IL or missing references)
				//IL_063b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0652: Expected Obj, but got Unknown
				//IL_066b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0670: Unknown result type (might be due to invalid IL or missing references)
				//IL_067b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0680: Unknown result type (might be due to invalid IL or missing references)
				//IL_0690: Unknown result type (might be due to invalid IL or missing references)
				//IL_06a0: Unknown result type (might be due to invalid IL or missing references)
				//IL_06b0: Unknown result type (might be due to invalid IL or missing references)
				//IL_06c0: Unknown result type (might be due to invalid IL or missing references)
				//IL_06d0: Unknown result type (might be due to invalid IL or missing references)
				//IL_06e0: Unknown result type (might be due to invalid IL or missing references)
				//IL_06f0: Unknown result type (might be due to invalid IL or missing references)
				//IL_0700: Unknown result type (might be due to invalid IL or missing references)
				//IL_0710: Unknown result type (might be due to invalid IL or missing references)
				//IL_0734: Expected Obj, but got Unknown
				//IL_072f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0739: Expected Obj, but got Unknown
				//IL_073e: Expected Obj, but got Unknown
				//IL_075c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0761: Unknown result type (might be due to invalid IL or missing references)
				//IL_081a: Unknown result type (might be due to invalid IL or missing references)
				//IL_081f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0822: Expected Obj, but got Unknown
				//IL_0827: Expected Obj, but got Unknown
				//IL_0827: Unknown result type (might be due to invalid IL or missing references)
				//IL_0839: Unknown result type (might be due to invalid IL or missing references)
				//IL_0850: Expected Obj, but got Unknown
				//IL_0869: Unknown result type (might be due to invalid IL or missing references)
				//IL_086e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0879: Unknown result type (might be due to invalid IL or missing references)
				//IL_087e: Unknown result type (might be due to invalid IL or missing references)
				//IL_088e: Unknown result type (might be due to invalid IL or missing references)
				//IL_089e: Unknown result type (might be due to invalid IL or missing references)
				//IL_08ae: Unknown result type (might be due to invalid IL or missing references)
				//IL_08be: Unknown result type (might be due to invalid IL or missing references)
				//IL_08ce: Unknown result type (might be due to invalid IL or missing references)
				//IL_08de: Unknown result type (might be due to invalid IL or missing references)
				//IL_08ee: Unknown result type (might be due to invalid IL or missing references)
				//IL_08fe: Unknown result type (might be due to invalid IL or missing references)
				//IL_090e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0932: Expected Obj, but got Unknown
				//IL_092d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0937: Expected Obj, but got Unknown
				//IL_093c: Expected Obj, but got Unknown
				//IL_096d: Unknown result type (might be due to invalid IL or missing references)
				NameScope val180 = _scope85;
				NameScope val181 = _scope86;
				NameScope val182 = _scope87;
				NameScope val183 = _scope88;
				NameScope val184 = _scope89;
				NameScope val185 = _scope90;
				NameScope val186 = _scope91;
				NameScope val187 = _scope92;
				NameScope val188 = _scope93;
				NameScope val189 = _scope94;
				NameScope val190 = _scope95;
				NameScope val191 = _scope96;
				NameScope val192 = _scope97;
				NameScope val193 = _scope98;
				NameScope val194 = _scope99;
				NameScope val195 = _scope100;
				NameScope val196 = _scope101;
				NameScope val197 = _scope102;
				NameScope val198 = _scope103;
				NameScope val199 = _scope104;
				NameScope val200 = _scope105;
				NameScope val201 = _scope106;
				NameScope val202 = _scope107;
				NameScope val203 = _scope108;
				NameScope val204 = _scope109;
				NameScope val205 = _scope110;
				NameScope val206 = _scope111;
				NameScope val207 = _scope112;
				NameScope val208 = _scope113;
				NameScope val209 = _scope114;
				NameScope val210 = _scope115;
				NameScope val211 = _scope116;
				NameScope val212 = _scope117;
				NameScope val213 = _scope118;
				NameScope val214 = _scope119;
				NameScope val215 = _scope120;
				NameScope val216 = _scope121;
				NameScope val217 = _scope122;
				NameScope val218 = _scope123;
				NameScope val219 = _scope124;
				NameScope val220 = _scope125;
				NameScope val221 = _scope126;
				NameScope val222 = _scope127;
				NameScope val223 = _scope128;
				NameScope val224 = _scope129;
				NameScope val225 = _scope130;
				NameScope val226 = _scope131;
				NameScope val227 = _scope132;
				NameScope val228 = _scope133;
				NameScope val229 = _scope134;
				NameScope val230 = _scope135;
				NameScope val231 = _scope136;
				NameScope val232 = _scope137;
				NameScope val233 = _scope138;
				NameScope val234 = _scope139;
				NameScope val235 = _scope140;
				NameScope val236 = _scope141;
				NameScope val237 = _scope142;
				NameScope val238 = _scope143;
				NameScope val239 = _scope144;
				NameScope val240 = _scope145;
				NameScope val241 = _scope146;
				NameScope val242 = _scope147;
				NameScope val243 = _scope148;
				NameScope val244 = _scope149;
				NameScope val245 = _scope150;
				NameScope val246 = _scope151;
				NameScope val247 = _scope152;
				NameScope val248 = _scope153;
				NameScope val249 = _scope154;
				NameScope val250 = _scope155;
				NameScope val251 = _scope156;
				NameScope val252 = _scope157;
				NameScope val253 = _scope158;
				NameScope val254 = _scope159;
				NameScope val255 = _scope160;
				NameScope val256 = _scope161;
				NameScope val257 = _scope162;
				NameScope val258 = _scope163;
				NameScope val259 = _scope164;
				NameScope val260 = _scope165;
				NameScope val261 = _scope166;
				NameScope val262 = _scope167;
				NameScope val263 = _scope168;
				NameScope val264 = _scope169;
				NameScope val265 = _scope170;
				NameScope val266 = _scope171;
				NameScope val267 = _scope172;
				NameScope val268 = _scope173;
				NameScope val269 = _scope174;
				NameScope val270 = _scope175;
				NameScope val271 = _scope176;
				NameScope val272 = _scope177;
				NameScope val273 = _scope178;
				NameScope val274 = _scope179;
				NameScope val275 = _scope180;
				NameScope val276 = _scope181;
				NameScope val277 = _scope182;
				NameScope val278 = _scope183;
				NameScope val279 = _scope184;
				NameScope val280 = _scope185;
				NameScope val281 = _scope186;
				NameScope val282 = _scope187;
				NameScope val283 = _scope188;
				NameScope val284 = _scope189;
				NameScope val285 = _scope190;
				NameScope val286 = _scope191;
				NameScope val287 = _scope192;
				NameScope val288 = _scope193;
				NameScope val289 = _scope194;
				NameScope val290 = _scope195;
				NameScope val291 = _scope196;
				NameScope val292 = _scope197;
				NameScope val293 = _scope198;
				NameScope val294 = _scope199;
				NameScope val295 = _scope200;
				NameScope val296 = _scope201;
				NameScope val297 = _scope202;
				NameScope val298 = _scope203;
				NameScope val299 = _scope204;
				NameScope val300 = _scope205;
				NameScope val301 = _scope206;
				NameScope val302 = _scope207;
				NameScope val303 = _scope208;
				NameScope val304 = _scope209;
				NameScope val305 = _scope210;
				NameScope val306 = _scope211;
				NameScope val307 = _scope212;
				NameScope val308 = _scope213;
				NameScope val309 = _scope214;
				NameScope val310 = _scope215;
				NameScope val311 = _scope216;
				NameScope val312 = _scope217;
				BindingExtension val313 = new BindingExtension();
				ReferenceExtension val314 = new ReferenceExtension();
				BindingExtension val315 = new BindingExtension();
				ReferenceExtension val316 = new ReferenceExtension();
				BindingExtension val317 = new BindingExtension();
				LotterBallView lotterBallView2 = new LotterBallView();
				NameScope val318 = new NameScope();
				NameScope.SetNameScope((BindableObject)(object)lotterBallView2, (INameScope)(object)val318);
				val313.Path = ".";
				XamlServiceProvider val319 = new XamlServiceProvider();
				Type? typeFromHandle21 = typeof(IXamlTypeResolver);
				XmlNamespaceResolver val320 = new XmlNamespaceResolver();
				val320.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
				val320.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
				val320.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
				val320.Add("shimmer", "clr-namespace:Syncfusion.Maui.Toolkit.Shimmer;assembly=Syncfusion.Maui.Toolkit");
				val320.Add("service", "clr-namespace:QFApp.Services.HeCai.mvcs.service");
				val320.Add("picker", "clr-namespace:Syncfusion.Maui.Toolkit.Picker;assembly=Syncfusion.Maui.Toolkit");
				val320.Add("buttons", "clr-namespace:Syncfusion.Maui.Buttons;assembly=Syncfusion.Maui.Buttons");
				val320.Add("bottomSheet", "clr-namespace:Syncfusion.Maui.Toolkit.BottomSheet;assembly=Syncfusion.Maui.Toolkit");
				val320.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
				val320.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
				val319.Add(typeFromHandle21, (object)new XamlTypeResolver((IXmlNamespaceResolver)val320, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_18._003CLoadDataTemplate_003E_anonXamlCDataTemplate_19).Assembly));
				BindingBase val321 = ((IMarkupExtension<BindingBase>)(object)val313).ProvideValue((IServiceProvider)val319);
				((BindableObject)lotterBallView2).SetBinding(BindableObject.BindingContextProperty, val321);
				val314.Name = "me";
				XamlServiceProvider val322 = new XamlServiceProvider();
				Type? typeFromHandle22 = typeof(IProvideValueTarget);
				int length2;
				object[] array11 = new object[(length2 = parentValues2.Length) + 2];
				Array.Copy(parentValues2, 0, array11, 2, length2);
				array11[0] = val315;
				array11[1] = lotterBallView2;
				SimpleValueTargetProvider val323 = new SimpleValueTargetProvider(array11, (object)typeof(BindingExtension).GetRuntimeProperty("Source"), (INameScope[])(object)new NameScope[17]
				{
					val318, val318, val318, val301, val297, val294, val272, val266, val265, val249,
					val240, val232, val220, val216, val189, val188, val180
				}, (object)root2);
				object obj9 = (object)val323;
				val322.Add(typeFromHandle22, (object)val323);
				val322.Add(typeof(IReferenceProvider), obj9);
				val322.Add(typeof(IRootObjectProvider), obj9);
				object source9 = ((IMarkupExtension)val314).ProvideValue((IServiceProvider)val322);
				val315.Source = source9;
				val315.Path = "ShowBigOrSmall";
				XamlServiceProvider val324 = new XamlServiceProvider();
				Type? typeFromHandle23 = typeof(IXamlTypeResolver);
				XmlNamespaceResolver val325 = new XmlNamespaceResolver();
				val325.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
				val325.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
				val325.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
				val325.Add("shimmer", "clr-namespace:Syncfusion.Maui.Toolkit.Shimmer;assembly=Syncfusion.Maui.Toolkit");
				val325.Add("service", "clr-namespace:QFApp.Services.HeCai.mvcs.service");
				val325.Add("picker", "clr-namespace:Syncfusion.Maui.Toolkit.Picker;assembly=Syncfusion.Maui.Toolkit");
				val325.Add("buttons", "clr-namespace:Syncfusion.Maui.Buttons;assembly=Syncfusion.Maui.Buttons");
				val325.Add("bottomSheet", "clr-namespace:Syncfusion.Maui.Toolkit.BottomSheet;assembly=Syncfusion.Maui.Toolkit");
				val325.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
				val325.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
				val324.Add(typeFromHandle23, (object)new XamlTypeResolver((IXmlNamespaceResolver)val325, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_18._003CLoadDataTemplate_003E_anonXamlCDataTemplate_19).Assembly));
				BindingBase val326 = ((IMarkupExtension<BindingBase>)(object)val315).ProvideValue((IServiceProvider)val324);
				((BindableObject)lotterBallView2).SetBinding(LotterBallView.ShowBigOrSmallProperty, val326);
				val316.Name = "me";
				XamlServiceProvider val327 = new XamlServiceProvider();
				Type? typeFromHandle24 = typeof(IProvideValueTarget);
				int length3;
				object[] array12 = new object[(length3 = parentValues2.Length) + 2];
				Array.Copy(parentValues2, 0, array12, 2, length3);
				array12[0] = val317;
				array12[1] = lotterBallView2;
				SimpleValueTargetProvider val328 = new SimpleValueTargetProvider(array12, (object)typeof(BindingExtension).GetRuntimeProperty("Source"), (INameScope[])(object)new NameScope[17]
				{
					val318, val318, val318, val301, val297, val294, val272, val266, val265, val249,
					val240, val232, val220, val216, val189, val188, val180
				}, (object)root2);
				object obj10 = (object)val328;
				val327.Add(typeFromHandle24, (object)val328);
				val327.Add(typeof(IReferenceProvider), obj10);
				val327.Add(typeof(IRootObjectProvider), obj10);
				object source10 = ((IMarkupExtension)val316).ProvideValue((IServiceProvider)val327);
				val317.Source = source10;
				val317.Path = "ShowSingleOrDouble";
				XamlServiceProvider val329 = new XamlServiceProvider();
				Type? typeFromHandle25 = typeof(IXamlTypeResolver);
				XmlNamespaceResolver val330 = new XmlNamespaceResolver();
				val330.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
				val330.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
				val330.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
				val330.Add("shimmer", "clr-namespace:Syncfusion.Maui.Toolkit.Shimmer;assembly=Syncfusion.Maui.Toolkit");
				val330.Add("service", "clr-namespace:QFApp.Services.HeCai.mvcs.service");
				val330.Add("picker", "clr-namespace:Syncfusion.Maui.Toolkit.Picker;assembly=Syncfusion.Maui.Toolkit");
				val330.Add("buttons", "clr-namespace:Syncfusion.Maui.Buttons;assembly=Syncfusion.Maui.Buttons");
				val330.Add("bottomSheet", "clr-namespace:Syncfusion.Maui.Toolkit.BottomSheet;assembly=Syncfusion.Maui.Toolkit");
				val330.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
				val330.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
				val329.Add(typeFromHandle25, (object)new XamlTypeResolver((IXmlNamespaceResolver)val330, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_18._003CLoadDataTemplate_003E_anonXamlCDataTemplate_19).Assembly));
				BindingBase val331 = ((IMarkupExtension<BindingBase>)(object)val317).ProvideValue((IServiceProvider)val329);
				((BindableObject)lotterBallView2).SetBinding(LotterBallView.ShowSingleOrDoubleProperty, val331);
				((BindableObject)lotterBallView2).SetValue(VisualElement.WidthRequestProperty, (object)40.0);
				((BindableObject)lotterBallView2).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
				return lotterBallView2;
			};
			((BindableObject)val160).SetValue(BindableLayout.ItemTemplateProperty, (object)val159);
			((Layout)val163).Children.Add((IView)(object)val160);
			((BindableObject)val161).SetValue(Label.TextProperty, (object)"+");
			((BindableObject)val161).SetValue(Label.FontSizeProperty, (object)20.0);
			((BindableObject)val161).SetValue(Label.TextColorProperty, (object)new Color(83f / 255f, 83f / 255f, 83f / 255f, 1f));
			((BindableObject)val161).SetValue(Label.FontAttributesProperty, (object)(FontAttributes)1);
			((BindableObject)val161).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
			((BindableObject)val161).SetValue(View.MarginProperty, (object)new Thickness(4.0, 0.0, 4.0, 10.0));
			((Layout)val163).Children.Add((IView)(object)val161);
			val162.Path = "SpeBall";
			XamlServiceProvider val177 = new XamlServiceProvider();
			Type? typeFromHandle20 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val178 = new XmlNamespaceResolver();
			val178.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val178.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val178.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
			val178.Add("shimmer", "clr-namespace:Syncfusion.Maui.Toolkit.Shimmer;assembly=Syncfusion.Maui.Toolkit");
			val178.Add("service", "clr-namespace:QFApp.Services.HeCai.mvcs.service");
			val178.Add("picker", "clr-namespace:Syncfusion.Maui.Toolkit.Picker;assembly=Syncfusion.Maui.Toolkit");
			val178.Add("buttons", "clr-namespace:Syncfusion.Maui.Buttons;assembly=Syncfusion.Maui.Buttons");
			val178.Add("bottomSheet", "clr-namespace:Syncfusion.Maui.Toolkit.BottomSheet;assembly=Syncfusion.Maui.Toolkit");
			val178.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			val178.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
			val177.Add(typeFromHandle20, (object)new XamlTypeResolver((IXmlNamespaceResolver)val178, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_18).Assembly));
			BindingBase val179 = ((IMarkupExtension<BindingBase>)(object)val162).ProvideValue((IServiceProvider)val177);
			((BindableObject)lotterBallView).SetBinding(BindableObject.BindingContextProperty, val179);
			((BindableObject)lotterBallView).SetValue(VisualElement.WidthRequestProperty, (object)40.0);
			((Layout)val163).Children.Add((IView)(object)lotterBallView);
			((Layout)val164).Children.Add((IView)(object)val163);
			((BindableObject)val165).SetValue(Border.ContentProperty, (object)val164);
			((Layout)val166).Children.Add((IView)(object)val165);
			return val166;
		};
		((BindableObject)val18).SetValue(ItemsView.ItemTemplateProperty, (object)val17);
		((BindableObject)val19).SetValue(SfContentView.ContentProperty, (object)val18);
		((BindableObject)val20).SetValue(ContentView.ContentProperty, (object)val19);
		((Layout)val24).Children.Add((IView)(object)val20);
		((BindableObject)val23).SetValue(Grid.RowProperty, (object)1);
		((BindableObject)val23).SetValue(Label.TextProperty, (object)"-正在加载更多数据-");
		val21.Name = "me";
		XamlServiceProvider val63 = new XamlServiceProvider();
		Type? typeFromHandle15 = typeof(IProvideValueTarget);
		object[] array9 = new object[0 + 6];
		array9[0] = val22;
		array9[1] = val23;
		array9[2] = val24;
		array9[3] = val25;
		array9[4] = val26;
		array9[5] = lotterSingleListPage;
		SimpleValueTargetProvider val64 = new SimpleValueTargetProvider(array9, (object)typeof(BindingExtension).GetRuntimeProperty("Source"), (INameScope[])(object)new NameScope[7] { val27, val27, val27, val27, val27, val27, val27 }, (object)lotterSingleListPage);
		object obj8 = (object)val64;
		val63.Add(typeFromHandle15, (object)val64);
		val63.Add(typeof(IReferenceProvider), obj8);
		val63.Add(typeof(IRootObjectProvider), obj8);
		object source8 = ((IMarkupExtension)val21).ProvideValue((IServiceProvider)val63);
		val22.Source = source8;
		val22.Path = "MoreLoading";
		XamlServiceProvider val65 = new XamlServiceProvider();
		Type? typeFromHandle16 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val66 = new XmlNamespaceResolver();
		val66.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val66.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val66.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
		val66.Add("shimmer", "clr-namespace:Syncfusion.Maui.Toolkit.Shimmer;assembly=Syncfusion.Maui.Toolkit");
		val66.Add("service", "clr-namespace:QFApp.Services.HeCai.mvcs.service");
		val66.Add("picker", "clr-namespace:Syncfusion.Maui.Toolkit.Picker;assembly=Syncfusion.Maui.Toolkit");
		val66.Add("buttons", "clr-namespace:Syncfusion.Maui.Buttons;assembly=Syncfusion.Maui.Buttons");
		val66.Add("bottomSheet", "clr-namespace:Syncfusion.Maui.Toolkit.BottomSheet;assembly=Syncfusion.Maui.Toolkit");
		val66.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val66.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
		val65.Add(typeFromHandle16, (object)new XamlTypeResolver((IXmlNamespaceResolver)val66, typeof(LotterSingleListPage).Assembly));
		BindingBase val67 = ((IMarkupExtension<BindingBase>)(object)val22).ProvideValue((IServiceProvider)val65);
		((BindableObject)val23).SetBinding(VisualElement.IsVisibleProperty, val67);
		((BindableObject)val23).SetValue(Label.FontSizeProperty, (object)10.0);
		((BindableObject)val23).SetValue(Label.TextColorProperty, (object)Colors.Gray);
		((BindableObject)val23).SetValue(View.MarginProperty, (object)new Thickness(0.0, 0.0, 0.0, 4.0));
		((BindableObject)val23).SetValue(VisualElement.HeightRequestProperty, (object)16.0);
		((BindableObject)val23).SetValue(Label.HorizontalTextAlignmentProperty, (object)(TextAlignment)1);
		((BindableObject)val23).SetValue(Label.VerticalTextAlignmentProperty, (object)(TextAlignment)1);
		((Layout)val24).Children.Add((IView)(object)val23);
		((Layout)val25).Children.Add((IView)(object)val24);
		((BindableObject)navigationBarView).SetValue(Grid.RowProperty, (object)2);
		((Layout)val25).Children.Add((IView)(object)navigationBarView);
		((Layout)val26).Children.Add((IView)(object)val25);
		((BindableObject)lotterSingleListPage).SetValue(ContentPage.ContentProperty, (object)val26);
	}
}
