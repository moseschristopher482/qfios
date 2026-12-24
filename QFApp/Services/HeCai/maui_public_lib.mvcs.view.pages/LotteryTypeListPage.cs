using System;
using System.CodeDom.Compiler;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Xml;
using CommunityToolkit.Maui.Converters;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Layouts;
using Syncfusion.Maui.Toolkit;
using Syncfusion.Maui.Toolkit.Shimmer;
using QFApp.Services.HeCai.mvcs.model;
using QFApp.Services.HeCai.mvcs.service;
using QFApp.Services.HeCai.mvcs.view.componts;
using QFApp.Services.HeCai.utils;

namespace QFApp.Services.HeCai.mvcs.view.pages;

[XamlFilePath("mvcs\\view\\pages\\LotteryTypeListPage.xaml")]
public class LotteryTypeListPage : ContentPage
{
	[CompilerGenerated]
	internal sealed class _003CInitializeComponent_003E_anonXamlCDataTemplate_20
	{
		[CompilerGenerated]
		internal sealed class _003CLoadDataTemplate_003E_anonXamlCDataTemplate_21
		{
			internal object[] parentValues;

			internal LotteryTypeListPage root;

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

			internal NameScope _scope133;

			internal NameScope _scope134;

			internal NameScope _scope135;

			internal NameScope _scope136;

			internal NameScope _scope137;

			internal NameScope _scope138;

			internal NameScope _scope139;

			internal NameScope _scope140;

			internal NameScope _scope141;

			internal NameScope _scope142;

			internal NameScope _scope143;

			internal NameScope _scope144;

			internal NameScope _scope145;

			internal NameScope _scope146;

			internal NameScope _scope147;

			internal NameScope _scope148;

			internal NameScope _scope149;

			internal NameScope _scope150;

			internal NameScope _scope151;

			internal NameScope _scope152;

			internal NameScope _scope153;

			internal NameScope _scope154;

			internal NameScope _scope155;

			internal NameScope _scope156;

			internal NameScope _scope157;

			internal NameScope _scope158;

			internal NameScope _scope159;

			internal NameScope _scope160;

			internal NameScope _scope161;

			internal NameScope _scope162;

			internal NameScope _scope163;

			internal NameScope _scope164;

			internal NameScope _scope165;

			internal NameScope _scope166;

			internal NameScope _scope167;

			internal NameScope _scope168;

			internal object LoadDataTemplate()
			{
				//IL_0545: Unknown result type (might be due to invalid IL or missing references)
				//IL_054c: Expected Obj, but got Unknown
				//IL_0553: Unknown result type (might be due to invalid IL or missing references)
				//IL_055a: Expected Obj, but got Unknown
				//IL_0571: Unknown result type (might be due to invalid IL or missing references)
				//IL_0576: Unknown result type (might be due to invalid IL or missing references)
				//IL_0581: Unknown result type (might be due to invalid IL or missing references)
				//IL_0586: Unknown result type (might be due to invalid IL or missing references)
				//IL_0596: Unknown result type (might be due to invalid IL or missing references)
				//IL_05a6: Unknown result type (might be due to invalid IL or missing references)
				//IL_05b6: Unknown result type (might be due to invalid IL or missing references)
				//IL_05c6: Unknown result type (might be due to invalid IL or missing references)
				//IL_05d6: Unknown result type (might be due to invalid IL or missing references)
				//IL_05fa: Expected Obj, but got Unknown
				//IL_05f5: Unknown result type (might be due to invalid IL or missing references)
				//IL_05ff: Expected Obj, but got Unknown
				//IL_0604: Expected Obj, but got Unknown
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
				NameScope val134 = _scope133;
				NameScope val135 = _scope134;
				NameScope val136 = _scope135;
				NameScope val137 = _scope136;
				NameScope val138 = _scope137;
				NameScope val139 = _scope138;
				NameScope val140 = _scope139;
				NameScope val141 = _scope140;
				NameScope val142 = _scope141;
				NameScope val143 = _scope142;
				NameScope val144 = _scope143;
				NameScope val145 = _scope144;
				NameScope val146 = _scope145;
				NameScope val147 = _scope146;
				NameScope val148 = _scope147;
				NameScope val149 = _scope148;
				NameScope val150 = _scope149;
				NameScope val151 = _scope150;
				NameScope val152 = _scope151;
				NameScope val153 = _scope152;
				NameScope val154 = _scope153;
				NameScope val155 = _scope154;
				NameScope val156 = _scope155;
				NameScope val157 = _scope156;
				NameScope val158 = _scope157;
				NameScope val159 = _scope158;
				NameScope val160 = _scope159;
				NameScope val161 = _scope160;
				NameScope val162 = _scope161;
				NameScope val163 = _scope162;
				NameScope val164 = _scope163;
				NameScope val165 = _scope164;
				NameScope val166 = _scope165;
				NameScope val167 = _scope166;
				NameScope val168 = _scope167;
				NameScope val169 = _scope168;
				BindingExtension val170 = new BindingExtension();
				LotterBallView lotterBallView = new LotterBallView();
				NameScope val171 = new NameScope();
				NameScope.SetNameScope((BindableObject)(object)lotterBallView, (INameScope)(object)val171);
				val170.Path = ".";
				XamlServiceProvider val172 = new XamlServiceProvider();
				Type? typeFromHandle = typeof(IXamlTypeResolver);
				XmlNamespaceResolver val173 = new XmlNamespaceResolver();
				val173.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
				val173.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
				val173.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
				val173.Add("shimmer", "clr-namespace:Syncfusion.Maui.Toolkit.Shimmer;assembly=Syncfusion.Maui.Toolkit");
				val173.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
				val173.Add("ffimageloading", "clr-namespace:FFImageLoading.Maui;assembly=FFImageLoading.Maui");
				val172.Add(typeFromHandle, (object)new XamlTypeResolver((IXmlNamespaceResolver)val173, typeof(_003CLoadDataTemplate_003E_anonXamlCDataTemplate_21).Assembly));
				BindingBase val174 = ((IMarkupExtension<BindingBase>)(object)val170).ProvideValue((IServiceProvider)val172);
				((BindableObject)lotterBallView).SetBinding(BindableObject.BindingContextProperty, val174);
				((BindableObject)lotterBallView).SetValue(VisualElement.WidthRequestProperty, (object)40.0);
				return lotterBallView;
			}
		}

		internal object[] parentValues;

		internal LotteryTypeListPage root;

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

		internal object LoadDataTemplate()
		{
			//IL_0205: Unknown result type (might be due to invalid IL or missing references)
			//IL_020c: Expected Obj, but got Unknown
			//IL_020c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0213: Expected Obj, but got Unknown
			//IL_0213: Unknown result type (might be due to invalid IL or missing references)
			//IL_021a: Expected Obj, but got Unknown
			//IL_021a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0221: Expected Obj, but got Unknown
			//IL_0221: Unknown result type (might be due to invalid IL or missing references)
			//IL_0228: Expected Obj, but got Unknown
			//IL_0228: Unknown result type (might be due to invalid IL or missing references)
			//IL_022f: Expected Obj, but got Unknown
			//IL_022f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0236: Expected Obj, but got Unknown
			//IL_0236: Unknown result type (might be due to invalid IL or missing references)
			//IL_023d: Expected Obj, but got Unknown
			//IL_023d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0244: Expected Obj, but got Unknown
			//IL_0244: Unknown result type (might be due to invalid IL or missing references)
			//IL_024b: Expected Obj, but got Unknown
			//IL_024b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0252: Expected Obj, but got Unknown
			//IL_0252: Unknown result type (might be due to invalid IL or missing references)
			//IL_0259: Expected Obj, but got Unknown
			//IL_0259: Unknown result type (might be due to invalid IL or missing references)
			//IL_0260: Expected Obj, but got Unknown
			//IL_0260: Unknown result type (might be due to invalid IL or missing references)
			//IL_0267: Expected Obj, but got Unknown
			//IL_0267: Unknown result type (might be due to invalid IL or missing references)
			//IL_026e: Expected Obj, but got Unknown
			//IL_026e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0275: Expected Obj, but got Unknown
			//IL_027c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0283: Expected Obj, but got Unknown
			//IL_0283: Unknown result type (might be due to invalid IL or missing references)
			//IL_028a: Expected Obj, but got Unknown
			//IL_028a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0291: Expected Obj, but got Unknown
			//IL_0291: Unknown result type (might be due to invalid IL or missing references)
			//IL_0298: Expected Obj, but got Unknown
			//IL_0298: Unknown result type (might be due to invalid IL or missing references)
			//IL_029f: Expected Obj, but got Unknown
			//IL_029f: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a6: Expected Obj, but got Unknown
			//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ad: Expected Obj, but got Unknown
			//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b4: Expected Obj, but got Unknown
			//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bb: Expected Obj, but got Unknown
			//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c2: Expected Obj, but got Unknown
			//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c9: Expected Obj, but got Unknown
			//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d0: Expected Obj, but got Unknown
			//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d7: Expected Obj, but got Unknown
			//IL_03a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_03bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f3: Expected Obj, but got Unknown
			//IL_040e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0418: Expected Obj, but got Unknown
			//IL_0413: Unknown result type (might be due to invalid IL or missing references)
			//IL_041d: Expected Obj, but got Unknown
			//IL_0447: Unknown result type (might be due to invalid IL or missing references)
			//IL_0464: Unknown result type (might be due to invalid IL or missing references)
			//IL_0469: Unknown result type (might be due to invalid IL or missing references)
			//IL_0474: Unknown result type (might be due to invalid IL or missing references)
			//IL_0479: Unknown result type (might be due to invalid IL or missing references)
			//IL_0489: Unknown result type (might be due to invalid IL or missing references)
			//IL_0499: Unknown result type (might be due to invalid IL or missing references)
			//IL_04a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_04b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_04c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ed: Expected Obj, but got Unknown
			//IL_04e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_04f2: Expected Obj, but got Unknown
			//IL_04f7: Expected Obj, but got Unknown
			//IL_0539: Unknown result type (might be due to invalid IL or missing references)
			//IL_0573: Unknown result type (might be due to invalid IL or missing references)
			//IL_0597: Unknown result type (might be due to invalid IL or missing references)
			//IL_05e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_061e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0628: Expected Obj, but got Unknown
			//IL_065b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0692: Unknown result type (might be due to invalid IL or missing references)
			//IL_0697: Unknown result type (might be due to invalid IL or missing references)
			//IL_06a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_06a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_06b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_06c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_06d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_06e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_06f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_071b: Expected Obj, but got Unknown
			//IL_0716: Unknown result type (might be due to invalid IL or missing references)
			//IL_0720: Expected Obj, but got Unknown
			//IL_0725: Expected Obj, but got Unknown
			//IL_0779: Unknown result type (might be due to invalid IL or missing references)
			//IL_07a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_07ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_07f4: Expected Obj, but got Unknown
			//IL_0827: Unknown result type (might be due to invalid IL or missing references)
			//IL_08a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_08fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_08ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_090a: Unknown result type (might be due to invalid IL or missing references)
			//IL_090f: Unknown result type (might be due to invalid IL or missing references)
			//IL_091f: Unknown result type (might be due to invalid IL or missing references)
			//IL_092f: Unknown result type (might be due to invalid IL or missing references)
			//IL_093f: Unknown result type (might be due to invalid IL or missing references)
			//IL_094f: Unknown result type (might be due to invalid IL or missing references)
			//IL_095f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0983: Expected Obj, but got Unknown
			//IL_097e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0988: Expected Obj, but got Unknown
			//IL_098d: Expected Obj, but got Unknown
			//IL_09ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a08: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a25: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a2a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a35: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a3a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a4a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a5a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a6a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a7a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a8a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0aae: Expected Obj, but got Unknown
			//IL_0aa9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0ab3: Expected Obj, but got Unknown
			//IL_0ab8: Expected Obj, but got Unknown
			//IL_0acf: Unknown result type (might be due to invalid IL or missing references)
			//IL_1101: Unknown result type (might be due to invalid IL or missing references)
			//IL_113b: Unknown result type (might be due to invalid IL or missing references)
			//IL_1166: Unknown result type (might be due to invalid IL or missing references)
			//IL_116b: Unknown result type (might be due to invalid IL or missing references)
			//IL_1176: Unknown result type (might be due to invalid IL or missing references)
			//IL_117b: Unknown result type (might be due to invalid IL or missing references)
			//IL_118b: Unknown result type (might be due to invalid IL or missing references)
			//IL_119b: Unknown result type (might be due to invalid IL or missing references)
			//IL_11ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_11bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_11cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_11ef: Expected Obj, but got Unknown
			//IL_11ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_11f4: Expected Obj, but got Unknown
			//IL_11f9: Expected Obj, but got Unknown
			//IL_1246: Unknown result type (might be due to invalid IL or missing references)
			//IL_1264: Unknown result type (might be due to invalid IL or missing references)
			//IL_1269: Unknown result type (might be due to invalid IL or missing references)
			//IL_126f: Expected Obj, but got Unknown
			//IL_1271: Unknown result type (might be due to invalid IL or missing references)
			//IL_1276: Unknown result type (might be due to invalid IL or missing references)
			//IL_127c: Expected Obj, but got Unknown
			//IL_127c: Unknown result type (might be due to invalid IL or missing references)
			//IL_1286: Expected Obj, but got Unknown
			//IL_12b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_12ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_12f6: Expected Obj, but got Unknown
			//IL_1329: Unknown result type (might be due to invalid IL or missing references)
			//IL_1360: Unknown result type (might be due to invalid IL or missing references)
			//IL_1365: Unknown result type (might be due to invalid IL or missing references)
			//IL_1370: Unknown result type (might be due to invalid IL or missing references)
			//IL_1375: Unknown result type (might be due to invalid IL or missing references)
			//IL_1385: Unknown result type (might be due to invalid IL or missing references)
			//IL_1395: Unknown result type (might be due to invalid IL or missing references)
			//IL_13a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_13b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_13c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_13e9: Expected Obj, but got Unknown
			//IL_13e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_13ee: Expected Obj, but got Unknown
			//IL_13f3: Expected Obj, but got Unknown
			//IL_141c: Unknown result type (might be due to invalid IL or missing references)
			//IL_146f: Unknown result type (might be due to invalid IL or missing references)
			//IL_14b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_14c2: Expected Obj, but got Unknown
			//IL_14f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_154c: Unknown result type (might be due to invalid IL or missing references)
			//IL_1551: Unknown result type (might be due to invalid IL or missing references)
			//IL_155c: Unknown result type (might be due to invalid IL or missing references)
			//IL_1561: Unknown result type (might be due to invalid IL or missing references)
			//IL_1571: Unknown result type (might be due to invalid IL or missing references)
			//IL_1581: Unknown result type (might be due to invalid IL or missing references)
			//IL_1591: Unknown result type (might be due to invalid IL or missing references)
			//IL_15a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_15b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_15d5: Expected Obj, but got Unknown
			//IL_15d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_15da: Expected Obj, but got Unknown
			//IL_15df: Expected Obj, but got Unknown
			//IL_161a: Unknown result type (might be due to invalid IL or missing references)
			//IL_165e: Unknown result type (might be due to invalid IL or missing references)
			//IL_1668: Expected Obj, but got Unknown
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
			BindingExtension val66 = new BindingExtension();
			Label val67 = new Label();
			Label val68 = new Label();
			BindingExtension val69 = new BindingExtension();
			Label val70 = new Label();
			Label val71 = new Label();
			HorizontalStackLayout val72 = new HorizontalStackLayout();
			BindingExtension val73 = new BindingExtension();
			TapGestureRecognizer val74 = new TapGestureRecognizer();
			Label val75 = new Label();
			FlexLayout val76 = new FlexLayout();
			BindingExtension val77 = new BindingExtension();
			DataTemplate val78 = new DataTemplate();
			HorizontalStackLayout val79 = new HorizontalStackLayout();
			Label val80 = new Label();
			BindingExtension val81 = new BindingExtension();
			LotterBallView lotterBallView = new LotterBallView();
			HorizontalStackLayout val82 = new HorizontalStackLayout();
			Label val83 = new Label();
			BindingExtension val84 = new BindingExtension();
			Label val85 = new Label();
			Label val86 = new Label();
			HorizontalStackLayout val87 = new HorizontalStackLayout();
			BindingExtension val88 = new BindingExtension();
			Label val89 = new Label();
			Grid val90 = new Grid();
			VerticalStackLayout val91 = new VerticalStackLayout();
			Border val92 = new Border();
			Grid val93 = new Grid();
			NameScope val94 = new NameScope();
			NameScope.SetNameScope((BindableObject)(object)val93, (INameScope)(object)val94);
			((Element)val92).transientNamescope = (INameScope)(object)val94;
			((Element)val91).transientNamescope = (INameScope)(object)val94;
			((Element)val67).transientNamescope = (INameScope)(object)val94;
			((Element)val76).transientNamescope = (INameScope)(object)val94;
			((Element)val72).transientNamescope = (INameScope)(object)val94;
			((Element)val68).transientNamescope = (INameScope)(object)val94;
			((Element)val70).transientNamescope = (INameScope)(object)val94;
			((Element)val71).transientNamescope = (INameScope)(object)val94;
			((Element)val75).transientNamescope = (INameScope)(object)val94;
			((Element)val74).transientNamescope = (INameScope)(object)val94;
			((Element)val82).transientNamescope = (INameScope)(object)val94;
			((Element)val79).transientNamescope = (INameScope)(object)val94;
			((Element)val80).transientNamescope = (INameScope)(object)val94;
			((Element)lotterBallView).transientNamescope = (INameScope)(object)val94;
			((Element)val90).transientNamescope = (INameScope)(object)val94;
			((Element)val87).transientNamescope = (INameScope)(object)val94;
			((Element)val83).transientNamescope = (INameScope)(object)val94;
			((Element)val85).transientNamescope = (INameScope)(object)val94;
			((Element)val86).transientNamescope = (INameScope)(object)val94;
			((Element)val89).transientNamescope = (INameScope)(object)val94;
			((BindableObject)val92).SetValue(View.MarginProperty, (object)new Thickness(10.0));
			((BindableObject)val92).SetValue(Border.StrokeShapeProperty, (object)new RoundRectangle
			{
				CornerRadius = new CornerRadius(5.0, 5.0, 5.0, 5.0)
			});
			((BindableObject)val92).SetValue(VisualElement.BackgroundProperty, (object)new SolidColorBrush(new Color(230f / 255f, 178f / 255f, 132f / 255f, 127f / 255f)));
			((BindableObject)val92).SetValue(Border.StrokeThicknessProperty, (object)0.0);
			((BindableObject)val92).SetValue(Border.PaddingProperty, (object)new Thickness(10.0));
			val66.Path = "LotteryTypeName";
			XamlServiceProvider val95 = new XamlServiceProvider();
			Type? typeFromHandle = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val96 = new XmlNamespaceResolver();
			val96.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val96.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val96.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
			val96.Add("shimmer", "clr-namespace:Syncfusion.Maui.Toolkit.Shimmer;assembly=Syncfusion.Maui.Toolkit");
			val96.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			val96.Add("ffimageloading", "clr-namespace:FFImageLoading.Maui;assembly=FFImageLoading.Maui");
			val95.Add(typeFromHandle, (object)new XamlTypeResolver((IXmlNamespaceResolver)val96, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_20).Assembly));
			BindingBase val97 = ((IMarkupExtension<BindingBase>)(object)val66).ProvideValue((IServiceProvider)val95);
			((BindableObject)val67).SetBinding(Label.TextProperty, val97);
			((BindableObject)val67).SetValue(Label.TextColorProperty, (object)Colors.DarkBlue);
			((BindableObject)val67).SetValue(Label.FontSizeProperty, (object)20.0);
			((BindableObject)val67).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.Center);
			((BindableObject)val67).SetValue(View.MarginProperty, (object)new Thickness(0.0, 15.0, 0.0, 0.0));
			((Layout)val91).Children.Add((IView)(object)val67);
			((BindableObject)val76).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.Center);
			((BindableObject)val76).SetValue(FlexLayout.JustifyContentProperty, (object)(FlexJustify)6);
			((BindableObject)val76).SetValue(View.MarginProperty, (object)new Thickness(0.0, 5.0, 0.0, 0.0));
			((BindableObject)val68).SetValue(Label.TextProperty, (object)"第");
			((BindableObject)val68).SetValue(Label.TextColorProperty, (object)new Color(83f / 255f, 83f / 255f, 83f / 255f, 1f));
			((BindableObject)val68).SetValue(Label.FontSizeProperty, (object)12.0);
			((BindableObject)val68).SetValue(Label.FontAttributesProperty, (object)(FontAttributes)1);
			((BindableObject)val68).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
			((Layout)val72).Children.Add((IView)(object)val68);
			val69.StringFormat = "{0:D3}";
			val69.Path = "Period";
			XamlServiceProvider val98 = new XamlServiceProvider();
			Type? typeFromHandle2 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val99 = new XmlNamespaceResolver();
			val99.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val99.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val99.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
			val99.Add("shimmer", "clr-namespace:Syncfusion.Maui.Toolkit.Shimmer;assembly=Syncfusion.Maui.Toolkit");
			val99.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			val99.Add("ffimageloading", "clr-namespace:FFImageLoading.Maui;assembly=FFImageLoading.Maui");
			val98.Add(typeFromHandle2, (object)new XamlTypeResolver((IXmlNamespaceResolver)val99, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_20).Assembly));
			BindingBase val100 = ((IMarkupExtension<BindingBase>)(object)val69).ProvideValue((IServiceProvider)val98);
			((BindableObject)val70).SetBinding(Label.TextProperty, val100);
			((BindableObject)val70).SetValue(Label.TextColorProperty, (object)Colors.DarkGreen);
			((BindableObject)val70).SetValue(Label.FontSizeProperty, (object)12.0);
			((BindableObject)val70).SetValue(Label.FontAttributesProperty, (object)(FontAttributes)1);
			((BindableObject)val70).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
			((BindableObject)val70).SetValue(View.MarginProperty, (object)new Thickness(2.0, 0.0));
			((Layout)val72).Children.Add((IView)(object)val70);
			((BindableObject)val71).SetValue(Label.TextProperty, (object)"期最新开奖结果");
			((BindableObject)val71).SetValue(Label.TextColorProperty, (object)new Color(83f / 255f, 83f / 255f, 83f / 255f, 1f));
			((BindableObject)val71).SetValue(Label.FontSizeProperty, (object)12.0);
			((BindableObject)val71).SetValue(Label.FontAttributesProperty, (object)(FontAttributes)1);
			((BindableObject)val71).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
			((Layout)val72).Children.Add((IView)(object)val71);
			((Layout)val76).Children.Add((IView)(object)val72);
			((BindableObject)val75).SetValue(Label.TextProperty, (object)"历史记录 » ");
			((BindableObject)val75).SetValue(Grid.ColumnProperty, (object)2);
			((BindableObject)val75).SetValue(Label.PaddingProperty, (object)new Thickness(10.0, 0.0, 0.0, 0.0));
			((BindableObject)val75).SetValue(Label.FontSizeProperty, (object)12.0);
			((BindableObject)val75).SetValue(Label.FontAttributesProperty, (object)(FontAttributes)1);
			((BindableObject)val75).SetValue(Label.TextColorProperty, (object)Colors.DarkGreen);
			val73.Path = "RouterLotterySinglePageCommand";
			XamlServiceProvider val101 = new XamlServiceProvider();
			Type? typeFromHandle3 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val102 = new XmlNamespaceResolver();
			val102.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val102.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val102.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
			val102.Add("shimmer", "clr-namespace:Syncfusion.Maui.Toolkit.Shimmer;assembly=Syncfusion.Maui.Toolkit");
			val102.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			val102.Add("ffimageloading", "clr-namespace:FFImageLoading.Maui;assembly=FFImageLoading.Maui");
			val101.Add(typeFromHandle3, (object)new XamlTypeResolver((IXmlNamespaceResolver)val102, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_20).Assembly));
			BindingBase val103 = ((IMarkupExtension<BindingBase>)(object)val73).ProvideValue((IServiceProvider)val101);
			((BindableObject)val74).SetBinding(TapGestureRecognizer.CommandProperty, val103);
			((View)val75).GestureRecognizers.Add((IGestureRecognizer)(object)val74);
			((Layout)val76).Children.Add((IView)(object)val75);
			((Layout)val91).Children.Add((IView)(object)val76);
			((BindableObject)val82).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.Center);
			((BindableObject)val82).SetValue(View.MarginProperty, (object)new Thickness(0.0, 10.0, 0.0, 10.0));
			val77.Path = "SixBalls";
			XamlServiceProvider val104 = new XamlServiceProvider();
			Type? typeFromHandle4 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val105 = new XmlNamespaceResolver();
			val105.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val105.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val105.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
			val105.Add("shimmer", "clr-namespace:Syncfusion.Maui.Toolkit.Shimmer;assembly=Syncfusion.Maui.Toolkit");
			val105.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			val105.Add("ffimageloading", "clr-namespace:FFImageLoading.Maui;assembly=FFImageLoading.Maui");
			val104.Add(typeFromHandle4, (object)new XamlTypeResolver((IXmlNamespaceResolver)val105, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_20).Assembly));
			BindingBase val106 = ((IMarkupExtension<BindingBase>)(object)val77).ProvideValue((IServiceProvider)val104);
			((BindableObject)val79).SetBinding(BindableLayout.ItemsSourceProperty, val106);
			((BindableObject)val79).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.Center);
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
			NameScope _scope65 = val94;
			NameScope _scope66 = val94;
			NameScope _scope67 = val94;
			NameScope _scope68 = val94;
			NameScope _scope69 = val94;
			NameScope _scope70 = val94;
			NameScope _scope71 = val94;
			NameScope _scope72 = val94;
			NameScope _scope73 = val94;
			NameScope _scope74 = val94;
			NameScope _scope75 = val94;
			NameScope _scope76 = val94;
			NameScope _scope77 = val94;
			NameScope _scope78 = val94;
			NameScope _scope79 = val94;
			NameScope _scope80 = val94;
			NameScope _scope81 = val94;
			NameScope _scope82 = val94;
			NameScope _scope83 = val94;
			NameScope _scope84 = val94;
			NameScope _scope85 = val94;
			NameScope _scope86 = val94;
			NameScope _scope87 = val94;
			NameScope _scope88 = val94;
			NameScope _scope89 = val94;
			NameScope _scope90 = val94;
			NameScope _scope91 = val94;
			NameScope _scope92 = val94;
			NameScope _scope93 = val94;
			NameScope _scope94 = val94;
			NameScope _scope95 = val94;
			NameScope _scope96 = val94;
			NameScope _scope97 = val94;
			NameScope _scope98 = val94;
			NameScope _scope99 = val94;
			NameScope _scope100 = val94;
			NameScope _scope101 = val94;
			NameScope _scope102 = val94;
			NameScope _scope103 = val94;
			NameScope _scope104 = val94;
			NameScope _scope105 = val94;
			NameScope _scope106 = val94;
			NameScope _scope107 = val94;
			NameScope _scope108 = val94;
			NameScope _scope109 = val94;
			NameScope _scope110 = val94;
			NameScope _scope111 = val94;
			NameScope _scope112 = val94;
			NameScope _scope113 = val94;
			NameScope _scope114 = val94;
			NameScope _scope115 = val94;
			NameScope _scope116 = val94;
			NameScope _scope117 = val94;
			NameScope _scope118 = val94;
			NameScope _scope119 = val94;
			NameScope _scope120 = val94;
			NameScope _scope121 = val94;
			NameScope _scope122 = val94;
			NameScope _scope123 = val94;
			NameScope _scope124 = val94;
			NameScope _scope125 = val94;
			NameScope _scope126 = val94;
			NameScope _scope127 = val94;
			NameScope _scope128 = val94;
			NameScope _scope129 = val94;
			NameScope _scope130 = val94;
			NameScope _scope131 = val94;
			NameScope _scope132 = val94;
			NameScope _scope133 = val94;
			NameScope _scope134 = val94;
			NameScope _scope135 = val94;
			NameScope _scope136 = val94;
			NameScope _scope137 = val94;
			NameScope _scope138 = val94;
			NameScope _scope139 = val94;
			NameScope _scope140 = val94;
			NameScope _scope141 = val94;
			NameScope _scope142 = val94;
			NameScope _scope143 = val94;
			NameScope _scope144 = val94;
			NameScope _scope145 = val94;
			NameScope _scope146 = val94;
			NameScope _scope147 = val94;
			NameScope _scope148 = val94;
			NameScope _scope149 = val94;
			NameScope _scope150 = val94;
			NameScope _scope151 = val94;
			NameScope _scope152 = val94;
			NameScope _scope153 = val94;
			NameScope _scope154 = val94;
			NameScope _scope155 = val94;
			NameScope _scope156 = val94;
			NameScope _scope157 = val94;
			NameScope _scope158 = val94;
			NameScope _scope159 = val94;
			NameScope _scope160 = val94;
			NameScope _scope161 = val94;
			NameScope _scope162 = val94;
			NameScope _scope163 = val94;
			NameScope _scope164 = val94;
			NameScope _scope165 = val94;
			NameScope _scope166 = val94;
			NameScope _scope167 = val94;
			NameScope _scope168 = val94;
			int length;
			object[] array = new object[(length = this.parentValues.Length) + 6];
			Array.Copy(this.parentValues, 0, array, 6, length);
			array[0] = val78;
			array[1] = val79;
			array[2] = val82;
			array[3] = val91;
			array[4] = val92;
			array[5] = val93;
			object[] parentValues = array;
			LotteryTypeListPage root = this.root;
			((ElementTemplate)val78).LoadTemplate = () =>
			{
				//IL_0545: Unknown result type (might be due to invalid IL or missing references)
				//IL_054c: Expected Obj, but got Unknown
				//IL_0553: Unknown result type (might be due to invalid IL or missing references)
				//IL_055a: Expected Obj, but got Unknown
				//IL_0571: Unknown result type (might be due to invalid IL or missing references)
				//IL_0576: Unknown result type (might be due to invalid IL or missing references)
				//IL_0581: Unknown result type (might be due to invalid IL or missing references)
				//IL_0586: Unknown result type (might be due to invalid IL or missing references)
				//IL_0596: Unknown result type (might be due to invalid IL or missing references)
				//IL_05a6: Unknown result type (might be due to invalid IL or missing references)
				//IL_05b6: Unknown result type (might be due to invalid IL or missing references)
				//IL_05c6: Unknown result type (might be due to invalid IL or missing references)
				//IL_05d6: Unknown result type (might be due to invalid IL or missing references)
				//IL_05fa: Expected Obj, but got Unknown
				//IL_05f5: Unknown result type (might be due to invalid IL or missing references)
				//IL_05ff: Expected Obj, but got Unknown
				//IL_0604: Expected Obj, but got Unknown
				NameScope val116 = _scope0;
				NameScope val117 = _scope1;
				NameScope val118 = _scope2;
				NameScope val119 = _scope3;
				NameScope val120 = _scope4;
				NameScope val121 = _scope5;
				NameScope val122 = _scope6;
				NameScope val123 = _scope7;
				NameScope val124 = _scope8;
				NameScope val125 = _scope9;
				NameScope val126 = _scope10;
				NameScope val127 = _scope11;
				NameScope val128 = _scope12;
				NameScope val129 = _scope13;
				NameScope val130 = _scope14;
				NameScope val131 = _scope15;
				NameScope val132 = _scope16;
				NameScope val133 = _scope17;
				NameScope val134 = _scope18;
				NameScope val135 = _scope19;
				NameScope val136 = _scope20;
				NameScope val137 = _scope21;
				NameScope val138 = _scope22;
				NameScope val139 = _scope23;
				NameScope val140 = _scope24;
				NameScope val141 = _scope25;
				NameScope val142 = _scope26;
				NameScope val143 = _scope27;
				NameScope val144 = _scope28;
				NameScope val145 = _scope29;
				NameScope val146 = _scope30;
				NameScope val147 = _scope31;
				NameScope val148 = _scope32;
				NameScope val149 = _scope33;
				NameScope val150 = _scope34;
				NameScope val151 = _scope35;
				NameScope val152 = _scope36;
				NameScope val153 = _scope37;
				NameScope val154 = _scope38;
				NameScope val155 = _scope39;
				NameScope val156 = _scope40;
				NameScope val157 = _scope41;
				NameScope val158 = _scope42;
				NameScope val159 = _scope43;
				NameScope val160 = _scope44;
				NameScope val161 = _scope45;
				NameScope val162 = _scope46;
				NameScope val163 = _scope47;
				NameScope val164 = _scope48;
				NameScope val165 = _scope49;
				NameScope val166 = _scope50;
				NameScope val167 = _scope51;
				NameScope val168 = _scope52;
				NameScope val169 = _scope53;
				NameScope val170 = _scope54;
				NameScope val171 = _scope55;
				NameScope val172 = _scope56;
				NameScope val173 = _scope57;
				NameScope val174 = _scope58;
				NameScope val175 = _scope59;
				NameScope val176 = _scope60;
				NameScope val177 = _scope61;
				NameScope val178 = _scope62;
				NameScope val179 = _scope63;
				NameScope val180 = _scope64;
				NameScope val181 = _scope65;
				NameScope val182 = _scope66;
				NameScope val183 = _scope67;
				NameScope val184 = _scope68;
				NameScope val185 = _scope69;
				NameScope val186 = _scope70;
				NameScope val187 = _scope71;
				NameScope val188 = _scope72;
				NameScope val189 = _scope73;
				NameScope val190 = _scope74;
				NameScope val191 = _scope75;
				NameScope val192 = _scope76;
				NameScope val193 = _scope77;
				NameScope val194 = _scope78;
				NameScope val195 = _scope79;
				NameScope val196 = _scope80;
				NameScope val197 = _scope81;
				NameScope val198 = _scope82;
				NameScope val199 = _scope83;
				NameScope val200 = _scope84;
				NameScope val201 = _scope85;
				NameScope val202 = _scope86;
				NameScope val203 = _scope87;
				NameScope val204 = _scope88;
				NameScope val205 = _scope89;
				NameScope val206 = _scope90;
				NameScope val207 = _scope91;
				NameScope val208 = _scope92;
				NameScope val209 = _scope93;
				NameScope val210 = _scope94;
				NameScope val211 = _scope95;
				NameScope val212 = _scope96;
				NameScope val213 = _scope97;
				NameScope val214 = _scope98;
				NameScope val215 = _scope99;
				NameScope val216 = _scope100;
				NameScope val217 = _scope101;
				NameScope val218 = _scope102;
				NameScope val219 = _scope103;
				NameScope val220 = _scope104;
				NameScope val221 = _scope105;
				NameScope val222 = _scope106;
				NameScope val223 = _scope107;
				NameScope val224 = _scope108;
				NameScope val225 = _scope109;
				NameScope val226 = _scope110;
				NameScope val227 = _scope111;
				NameScope val228 = _scope112;
				NameScope val229 = _scope113;
				NameScope val230 = _scope114;
				NameScope val231 = _scope115;
				NameScope val232 = _scope116;
				NameScope val233 = _scope117;
				NameScope val234 = _scope118;
				NameScope val235 = _scope119;
				NameScope val236 = _scope120;
				NameScope val237 = _scope121;
				NameScope val238 = _scope122;
				NameScope val239 = _scope123;
				NameScope val240 = _scope124;
				NameScope val241 = _scope125;
				NameScope val242 = _scope126;
				NameScope val243 = _scope127;
				NameScope val244 = _scope128;
				NameScope val245 = _scope129;
				NameScope val246 = _scope130;
				NameScope val247 = _scope131;
				NameScope val248 = _scope132;
				NameScope val249 = _scope133;
				NameScope val250 = _scope134;
				NameScope val251 = _scope135;
				NameScope val252 = _scope136;
				NameScope val253 = _scope137;
				NameScope val254 = _scope138;
				NameScope val255 = _scope139;
				NameScope val256 = _scope140;
				NameScope val257 = _scope141;
				NameScope val258 = _scope142;
				NameScope val259 = _scope143;
				NameScope val260 = _scope144;
				NameScope val261 = _scope145;
				NameScope val262 = _scope146;
				NameScope val263 = _scope147;
				NameScope val264 = _scope148;
				NameScope val265 = _scope149;
				NameScope val266 = _scope150;
				NameScope val267 = _scope151;
				NameScope val268 = _scope152;
				NameScope val269 = _scope153;
				NameScope val270 = _scope154;
				NameScope val271 = _scope155;
				NameScope val272 = _scope156;
				NameScope val273 = _scope157;
				NameScope val274 = _scope158;
				NameScope val275 = _scope159;
				NameScope val276 = _scope160;
				NameScope val277 = _scope161;
				NameScope val278 = _scope162;
				NameScope val279 = _scope163;
				NameScope val280 = _scope164;
				NameScope val281 = _scope165;
				NameScope val282 = _scope166;
				NameScope val283 = _scope167;
				NameScope val284 = _scope168;
				BindingExtension val285 = new BindingExtension();
				LotterBallView lotterBallView2 = new LotterBallView();
				NameScope val286 = new NameScope();
				NameScope.SetNameScope((BindableObject)(object)lotterBallView2, (INameScope)(object)val286);
				val285.Path = ".";
				XamlServiceProvider val287 = new XamlServiceProvider();
				Type? typeFromHandle8 = typeof(IXamlTypeResolver);
				XmlNamespaceResolver val288 = new XmlNamespaceResolver();
				val288.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
				val288.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
				val288.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
				val288.Add("shimmer", "clr-namespace:Syncfusion.Maui.Toolkit.Shimmer;assembly=Syncfusion.Maui.Toolkit");
				val288.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
				val288.Add("ffimageloading", "clr-namespace:FFImageLoading.Maui;assembly=FFImageLoading.Maui");
				val287.Add(typeFromHandle8, (object)new XamlTypeResolver((IXmlNamespaceResolver)val288, typeof(_003CLoadDataTemplate_003E_anonXamlCDataTemplate_21).Assembly));
				BindingBase val289 = ((IMarkupExtension<BindingBase>)(object)val285).ProvideValue((IServiceProvider)val287);
				((BindableObject)lotterBallView2).SetBinding(BindableObject.BindingContextProperty, val289);
				((BindableObject)lotterBallView2).SetValue(VisualElement.WidthRequestProperty, (object)40.0);
				return lotterBallView2;
			};
			((BindableObject)val79).SetValue(BindableLayout.ItemTemplateProperty, (object)val78);
			((Layout)val82).Children.Add((IView)(object)val79);
			((BindableObject)val80).SetValue(Label.TextProperty, (object)"+");
			((BindableObject)val80).SetValue(Label.FontSizeProperty, (object)20.0);
			((BindableObject)val80).SetValue(Label.TextColorProperty, (object)Colors.Gray);
			((BindableObject)val80).SetValue(Label.FontAttributesProperty, (object)(FontAttributes)1);
			((BindableObject)val80).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
			((BindableObject)val80).SetValue(View.MarginProperty, (object)new Thickness(4.0, 0.0, 4.0, 10.0));
			((Layout)val82).Children.Add((IView)(object)val80);
			val81.Path = "SpeBall";
			XamlServiceProvider val107 = new XamlServiceProvider();
			Type? typeFromHandle5 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val108 = new XmlNamespaceResolver();
			val108.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val108.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val108.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
			val108.Add("shimmer", "clr-namespace:Syncfusion.Maui.Toolkit.Shimmer;assembly=Syncfusion.Maui.Toolkit");
			val108.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			val108.Add("ffimageloading", "clr-namespace:FFImageLoading.Maui;assembly=FFImageLoading.Maui");
			val107.Add(typeFromHandle5, (object)new XamlTypeResolver((IXmlNamespaceResolver)val108, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_20).Assembly));
			BindingBase val109 = ((IMarkupExtension<BindingBase>)(object)val81).ProvideValue((IServiceProvider)val107);
			((BindableObject)lotterBallView).SetBinding(BindableObject.BindingContextProperty, val109);
			((BindableObject)lotterBallView).SetValue(VisualElement.WidthRequestProperty, (object)40.0);
			((Layout)val82).Children.Add((IView)(object)lotterBallView);
			((Layout)val91).Children.Add((IView)(object)val82);
			((BindableObject)val90).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.Center);
			((BindableObject)val90).SetValue(Grid.ColumnDefinitionsProperty, (object)new ColumnDefinitionCollection(new ColumnDefinition[2]
			{
				new ColumnDefinition(GridLength.Auto),
				new ColumnDefinition(GridLength.Star)
			}));
			((BindableObject)val90).SetValue(View.MarginProperty, (object)new Thickness(0.0, 15.0, 0.0, 10.0));
			((BindableObject)val83).SetValue(Label.TextProperty, (object)"第");
			((BindableObject)val83).SetValue(Label.TextColorProperty, (object)new Color(83f / 255f, 83f / 255f, 83f / 255f, 1f));
			((BindableObject)val83).SetValue(Label.FontSizeProperty, (object)12.0);
			((BindableObject)val83).SetValue(Label.FontAttributesProperty, (object)(FontAttributes)1);
			((BindableObject)val83).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
			((Layout)val87).Children.Add((IView)(object)val83);
			val84.StringFormat = "{0:D3}";
			val84.Path = "NextPeriod";
			XamlServiceProvider val110 = new XamlServiceProvider();
			Type? typeFromHandle6 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val111 = new XmlNamespaceResolver();
			val111.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val111.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val111.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
			val111.Add("shimmer", "clr-namespace:Syncfusion.Maui.Toolkit.Shimmer;assembly=Syncfusion.Maui.Toolkit");
			val111.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			val111.Add("ffimageloading", "clr-namespace:FFImageLoading.Maui;assembly=FFImageLoading.Maui");
			val110.Add(typeFromHandle6, (object)new XamlTypeResolver((IXmlNamespaceResolver)val111, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_20).Assembly));
			BindingBase val112 = ((IMarkupExtension<BindingBase>)(object)val84).ProvideValue((IServiceProvider)val110);
			((BindableObject)val85).SetBinding(Label.TextProperty, val112);
			((BindableObject)val85).SetValue(View.MarginProperty, (object)new Thickness(2.0, 0.0));
			((BindableObject)val85).SetValue(Label.TextColorProperty, (object)Colors.DarkRed);
			((BindableObject)val85).SetValue(Label.FontSizeProperty, (object)12.0);
			((BindableObject)val85).SetValue(Label.FontAttributesProperty, (object)(FontAttributes)1);
			((BindableObject)val85).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
			((Layout)val87).Children.Add((IView)(object)val85);
			((BindableObject)val86).SetValue(Label.TextProperty, (object)"期");
			((BindableObject)val86).SetValue(Label.TextColorProperty, (object)new Color(83f / 255f, 83f / 255f, 83f / 255f, 1f));
			((BindableObject)val86).SetValue(Label.FontSizeProperty, (object)12.0);
			((BindableObject)val86).SetValue(Label.FontAttributesProperty, (object)(FontAttributes)1);
			((BindableObject)val86).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
			((Layout)val87).Children.Add((IView)(object)val86);
			((Layout)val90).Children.Add((IView)(object)val87);
			((BindableObject)val89).SetValue(Grid.ColumnProperty, (object)1);
			val88.StringFormat = "{0:yyyy年MM月dd日 dddd HH点mm分}";
			val88.Path = "NextLotteryTime";
			XamlServiceProvider val113 = new XamlServiceProvider();
			Type? typeFromHandle7 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val114 = new XmlNamespaceResolver();
			val114.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val114.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val114.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
			val114.Add("shimmer", "clr-namespace:Syncfusion.Maui.Toolkit.Shimmer;assembly=Syncfusion.Maui.Toolkit");
			val114.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			val114.Add("ffimageloading", "clr-namespace:FFImageLoading.Maui;assembly=FFImageLoading.Maui");
			val113.Add(typeFromHandle7, (object)new XamlTypeResolver((IXmlNamespaceResolver)val114, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_20).Assembly));
			BindingBase val115 = ((IMarkupExtension<BindingBase>)(object)val88).ProvideValue((IServiceProvider)val113);
			((BindableObject)val89).SetBinding(Label.TextProperty, val115);
			((BindableObject)val89).SetValue(Label.PaddingProperty, (object)new Thickness(10.0, 0.0, 0.0, 0.0));
			((BindableObject)val89).SetValue(Label.FontSizeProperty, (object)12.0);
			((BindableObject)val89).SetValue(Label.TextColorProperty, (object)new Color(137f / 255f, 8f / 255f, 8f / 255f, 1f));
			((Layout)val90).Children.Add((IView)(object)val89);
			((Layout)val91).Children.Add((IView)(object)val90);
			((BindableObject)val92).SetValue(Border.ContentProperty, (object)val91);
			((Layout)val93).Children.Add((IView)(object)val92);
			return val93;
		}
	}

	public static readonly BindableProperty LoadingProperty = BindableProperty.Create("Loading", typeof(bool), typeof(LotteryTypeListPage), (object)false, (BindingMode)1);

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ContentPage me;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? reloadCommand;

	public AppAdService.AppAdItem AdItem { get; } = new AppAdService.AppAdItem();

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

	public ObservableCollection<LotteryItemModel> Items { get; } = new ObservableCollection<LotteryItemModel>();

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand ReloadCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			RelayCommand obj = reloadCommand;
			if (obj == null)
			{
				RelayCommand val = new RelayCommand((Action)Reload);
				RelayCommand val2 = val;
				reloadCommand = val;
				obj = val2;
			}
			return (IRelayCommand)(object)obj;
		}
	}

	public LotteryTypeListPage()
	{
		InitializeComponent();
	}

	public void Reload()
	{
		Loading = true;
		Task.Run(async () =>
		{
			await Task.Delay(1000);
			Body<ObservableCollection<LotteryItemModel>> result = await SingleServiceInstance<LotterResultService>.Instance.GetFirstPeriod(LotteryTypeEnum.NONE);
			if (result.code == 0)
			{
				MainThreadStaticClass.InvokeOnMainThread(() =>
				{
					Items.Clear();
					for (int i = 0; i < result.result.Count; i++)
					{
						Items.Add(result.result[i]);
					}
				});
			}
			MainThreadStaticClass.InvokeOnMainThread(() =>
			{
				Loading = false;
			});
		});
	}

	private void getAd()
	{
		Task.Run(async () =>
		{
			await Task.Delay(1000);
			Body<AppAdService.AppAdItem> result = await SingleServiceInstance<AppAdService>.Instance.GetRandInfo(new AppAdService.GetRandForm());
			if (result.code == 0)
			{
				MainThreadStaticClass.InvokeOnMainThread(() =>
				{
					AdItem.CopyOther(result.result);
				});
			}
		});
	}

	private void me_Loaded(object sender, EventArgs e)
	{
		Reload();
		getAd();
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("me")]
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
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Expected Obj, but got Unknown
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Expected Obj, but got Unknown
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Expected Obj, but got Unknown
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Expected Obj, but got Unknown
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Expected Obj, but got Unknown
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Expected Obj, but got Unknown
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Expected Obj, but got Unknown
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Expected Obj, but got Unknown
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Expected Obj, but got Unknown
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0276: Expected Obj, but got Unknown
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0303: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Expected Obj, but got Unknown
		//IL_030b: Expected Obj, but got Unknown
		//IL_030b: Unknown result type (might be due to invalid IL or missing references)
		//IL_031d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0334: Expected Obj, but got Unknown
		//IL_034a: Unknown result type (might be due to invalid IL or missing references)
		//IL_034f: Unknown result type (might be due to invalid IL or missing references)
		//IL_035a: Unknown result type (might be due to invalid IL or missing references)
		//IL_035f: Unknown result type (might be due to invalid IL or missing references)
		//IL_036f: Unknown result type (might be due to invalid IL or missing references)
		//IL_037f: Unknown result type (might be due to invalid IL or missing references)
		//IL_038f: Unknown result type (might be due to invalid IL or missing references)
		//IL_039f: Unknown result type (might be due to invalid IL or missing references)
		//IL_03af: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d3: Expected Obj, but got Unknown
		//IL_03ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d8: Expected Obj, but got Unknown
		//IL_03dd: Expected Obj, but got Unknown
		//IL_03f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0464: Unknown result type (might be due to invalid IL or missing references)
		//IL_0469: Unknown result type (might be due to invalid IL or missing references)
		//IL_046c: Expected Obj, but got Unknown
		//IL_0471: Expected Obj, but got Unknown
		//IL_0471: Unknown result type (might be due to invalid IL or missing references)
		//IL_0483: Unknown result type (might be due to invalid IL or missing references)
		//IL_049a: Expected Obj, but got Unknown
		//IL_04b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0508: Unknown result type (might be due to invalid IL or missing references)
		//IL_0518: Unknown result type (might be due to invalid IL or missing references)
		//IL_053c: Expected Obj, but got Unknown
		//IL_0537: Unknown result type (might be due to invalid IL or missing references)
		//IL_0541: Expected Obj, but got Unknown
		//IL_0546: Expected Obj, but got Unknown
		//IL_055d: Unknown result type (might be due to invalid IL or missing references)
		//IL_059e: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0613: Unknown result type (might be due to invalid IL or missing references)
		//IL_0618: Unknown result type (might be due to invalid IL or missing references)
		//IL_061b: Expected Obj, but got Unknown
		//IL_0620: Expected Obj, but got Unknown
		//IL_0620: Unknown result type (might be due to invalid IL or missing references)
		//IL_0632: Unknown result type (might be due to invalid IL or missing references)
		//IL_0649: Expected Obj, but got Unknown
		//IL_0662: Unknown result type (might be due to invalid IL or missing references)
		//IL_0667: Unknown result type (might be due to invalid IL or missing references)
		//IL_0672: Unknown result type (might be due to invalid IL or missing references)
		//IL_0677: Unknown result type (might be due to invalid IL or missing references)
		//IL_0687: Unknown result type (might be due to invalid IL or missing references)
		//IL_0697: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06eb: Expected Obj, but got Unknown
		//IL_06e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f0: Expected Obj, but got Unknown
		//IL_06f5: Expected Obj, but got Unknown
		//IL_0713: Unknown result type (might be due to invalid IL or missing references)
		//IL_0718: Unknown result type (might be due to invalid IL or missing references)
		//IL_0792: Unknown result type (might be due to invalid IL or missing references)
		//IL_0797: Unknown result type (might be due to invalid IL or missing references)
		//IL_079a: Expected Obj, but got Unknown
		//IL_079f: Expected Obj, but got Unknown
		//IL_079f: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c8: Expected Obj, but got Unknown
		//IL_07e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0806: Unknown result type (might be due to invalid IL or missing references)
		//IL_0816: Unknown result type (might be due to invalid IL or missing references)
		//IL_0826: Unknown result type (might be due to invalid IL or missing references)
		//IL_0836: Unknown result type (might be due to invalid IL or missing references)
		//IL_0846: Unknown result type (might be due to invalid IL or missing references)
		//IL_086a: Expected Obj, but got Unknown
		//IL_0865: Unknown result type (might be due to invalid IL or missing references)
		//IL_086f: Expected Obj, but got Unknown
		//IL_0874: Expected Obj, but got Unknown
		//IL_08d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b92: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b97: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bfd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c02: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c05: Expected Obj, but got Unknown
		//IL_0c0a: Expected Obj, but got Unknown
		//IL_0c0a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c1c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c33: Expected Obj, but got Unknown
		//IL_0c4c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c51: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c5c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c61: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c71: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c81: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c91: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ca1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cb1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cd5: Expected Obj, but got Unknown
		//IL_0cd0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cda: Expected Obj, but got Unknown
		//IL_0cdf: Expected Obj, but got Unknown
		//IL_0d10: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d15: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d20: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d25: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d35: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d45: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d55: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d65: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d75: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d99: Expected Obj, but got Unknown
		//IL_0d94: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d9e: Expected Obj, but got Unknown
		//IL_0da3: Expected Obj, but got Unknown
		//IL_0dde: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e27: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e2c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e37: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e3c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e4c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e5c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e6c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e7c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e8c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eb0: Expected Obj, but got Unknown
		//IL_0eab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eb5: Expected Obj, but got Unknown
		//IL_0eba: Expected Obj, but got Unknown
		//IL_0f17: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f1c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f27: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f2c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f3c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f4c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f5c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f6c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f7c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fa0: Expected Obj, but got Unknown
		//IL_0f9b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fa5: Expected Obj, but got Unknown
		//IL_0faa: Expected Obj, but got Unknown
		StatusBarView statusBarView = new StatusBarView();
		ReferenceExtension val = new ReferenceExtension();
		BindingExtension val2 = new BindingExtension();
		ReferenceExtension val3 = new ReferenceExtension();
		BindingExtension val4 = new BindingExtension();
		ReferenceExtension val5 = new ReferenceExtension();
		BindingExtension val6 = new BindingExtension();
		ReferenceExtension val7 = new ReferenceExtension();
		BindingExtension val8 = new BindingExtension();
		DataTemplate val9 = new DataTemplate();
		CollectionView val10 = new CollectionView();
		SfShimmer val11 = new SfShimmer();
		RefreshView val12 = new RefreshView();
		ReferenceExtension val13 = new ReferenceExtension();
		BindingExtension val14 = new BindingExtension();
		IsStringNotNullOrWhiteSpaceConverter val15 = new IsStringNotNullOrWhiteSpaceConverter();
		BindingExtension val16 = new BindingExtension();
		BindingExtension val17 = new BindingExtension();
		UriImageSource val18 = new UriImageSource();
		BindingExtension val19 = new BindingExtension();
		TapGestureRecognizer val20 = new TapGestureRecognizer();
		Image val21 = new Image();
		Grid val22 = new Grid();
		Grid val23 = new Grid();
		NavigationBarView navigationBarView = new NavigationBarView();
		Grid val24 = new Grid();
		LotteryTypeListPage lotteryTypeListPage;
		NameScope val25 = (NameScope)(((object)NameScope.GetNameScope((BindableObject)(object)(lotteryTypeListPage = this))) ?? ((object)new NameScope()));
		NameScope.SetNameScope((BindableObject)(object)lotteryTypeListPage, (INameScope)(object)val25);
		((INameScope)val25).RegisterName("me", (object)lotteryTypeListPage);
		if (((Element)lotteryTypeListPage).StyleId == null)
		{
			((Element)lotteryTypeListPage).StyleId = "me";
		}
		((Element)val24).transientNamescope = (INameScope)(object)val25;
		((Element)statusBarView).transientNamescope = (INameScope)(object)val25;
		((Element)val23).transientNamescope = (INameScope)(object)val25;
		((Element)val12).transientNamescope = (INameScope)(object)val25;
		((Element)val11).transientNamescope = (INameScope)(object)val25;
		((Element)val10).transientNamescope = (INameScope)(object)val25;
		((Element)val22).transientNamescope = (INameScope)(object)val25;
		((Element)val21).transientNamescope = (INameScope)(object)val25;
		((Element)val18).transientNamescope = (INameScope)(object)val25;
		((Element)val20).transientNamescope = (INameScope)(object)val25;
		((Element)navigationBarView).transientNamescope = (INameScope)(object)val25;
		me = (ContentPage)(object)lotteryTypeListPage;
		((BindableObject)lotteryTypeListPage).SetValue(Shell.NavBarIsVisibleProperty, (object)false);
		((BindableObject)lotteryTypeListPage).SetValue(Page.TitleProperty, (object)"");
		((VisualElement)lotteryTypeListPage).Loaded += lotteryTypeListPage.me_Loaded;
		((BindableObject)val24).SetValue(Grid.RowDefinitionsProperty, (object)new RowDefinitionCollection(new RowDefinition[3]
		{
			new RowDefinition(GridLength.Auto),
			new RowDefinition(GridLength.Star),
			new RowDefinition(GridLength.Auto)
		}));
		((BindableObject)val24).SetValue(VisualElement.MaximumWidthRequestProperty, (object)800.0);
		((BindableObject)statusBarView).SetValue(StatusBarView.TitleProperty, (object)"开奖结果");
		((BindableObject)statusBarView).SetValue(VisualElement.BackgroundProperty, (object)new SolidColorBrush(new Color(230f / 255f, 178f / 255f, 132f / 255f, 1f)));
		((Layout)val24).Children.Add((IView)(object)statusBarView);
		((BindableObject)val23).SetValue(Grid.RowProperty, (object)1);
		((BindableObject)val23).SetValue(Grid.RowDefinitionsProperty, (object)new RowDefinitionCollection(new RowDefinition[2]
		{
			new RowDefinition(GridLength.Star),
			new RowDefinition(GridLength.Auto)
		}));
		((BindableObject)val12).SetValue(Grid.RowProperty, (object)0);
		val.Name = "me";
		XamlServiceProvider val26 = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 5];
		array[0] = val2;
		array[1] = val12;
		array[2] = val23;
		array[3] = val24;
		array[4] = lotteryTypeListPage;
		SimpleValueTargetProvider val27 = new SimpleValueTargetProvider(array, (object)typeof(BindingExtension).GetRuntimeProperty("Source"), (INameScope[])(object)new NameScope[6] { val25, val25, val25, val25, val25, val25 }, (object)lotteryTypeListPage);
		object obj = (object)val27;
		val26.Add(typeFromHandle, (object)val27);
		val26.Add(typeof(IReferenceProvider), obj);
		val26.Add(typeof(IRootObjectProvider), obj);
		object source = ((IMarkupExtension)val).ProvideValue((IServiceProvider)val26);
		val2.Source = source;
		val2.Path = "ReloadCommand";
		XamlServiceProvider val28 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val29 = new XmlNamespaceResolver();
		val29.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val29.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val29.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
		val29.Add("shimmer", "clr-namespace:Syncfusion.Maui.Toolkit.Shimmer;assembly=Syncfusion.Maui.Toolkit");
		val29.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val29.Add("ffimageloading", "clr-namespace:FFImageLoading.Maui;assembly=FFImageLoading.Maui");
		val28.Add(typeFromHandle2, (object)new XamlTypeResolver((IXmlNamespaceResolver)val29, typeof(LotteryTypeListPage).Assembly));
		BindingBase val30 = ((IMarkupExtension<BindingBase>)(object)val2).ProvideValue((IServiceProvider)val28);
		((BindableObject)val12).SetBinding(RefreshView.CommandProperty, val30);
		val3.Name = "me";
		XamlServiceProvider val31 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 5];
		array2[0] = val4;
		array2[1] = val12;
		array2[2] = val23;
		array2[3] = val24;
		array2[4] = lotteryTypeListPage;
		SimpleValueTargetProvider val32 = new SimpleValueTargetProvider(array2, (object)typeof(BindingExtension).GetRuntimeProperty("Source"), (INameScope[])(object)new NameScope[6] { val25, val25, val25, val25, val25, val25 }, (object)lotteryTypeListPage);
		object obj2 = (object)val32;
		val31.Add(typeFromHandle3, (object)val32);
		val31.Add(typeof(IReferenceProvider), obj2);
		val31.Add(typeof(IRootObjectProvider), obj2);
		object source2 = ((IMarkupExtension)val3).ProvideValue((IServiceProvider)val31);
		val4.Source = source2;
		val4.Path = "Loading";
		XamlServiceProvider val33 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val34 = new XmlNamespaceResolver();
		val34.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val34.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val34.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
		val34.Add("shimmer", "clr-namespace:Syncfusion.Maui.Toolkit.Shimmer;assembly=Syncfusion.Maui.Toolkit");
		val34.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val34.Add("ffimageloading", "clr-namespace:FFImageLoading.Maui;assembly=FFImageLoading.Maui");
		val33.Add(typeFromHandle4, (object)new XamlTypeResolver((IXmlNamespaceResolver)val34, typeof(LotteryTypeListPage).Assembly));
		BindingBase val35 = ((IMarkupExtension<BindingBase>)(object)val4).ProvideValue((IServiceProvider)val33);
		((BindableObject)val12).SetBinding(RefreshView.IsRefreshingProperty, val35);
		((BindableObject)val11).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Fill);
		((BindableObject)val11).SetValue(SfShimmer.RepeatCountProperty, (object)4);
		((BindableObject)val11).SetValue(SfShimmer.TypeProperty, (object)(ShimmerType)6);
		val5.Name = "me";
		XamlServiceProvider val36 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 6];
		array3[0] = val6;
		array3[1] = val11;
		array3[2] = val12;
		array3[3] = val23;
		array3[4] = val24;
		array3[5] = lotteryTypeListPage;
		SimpleValueTargetProvider val37 = new SimpleValueTargetProvider(array3, (object)typeof(BindingExtension).GetRuntimeProperty("Source"), (INameScope[])(object)new NameScope[7] { val25, val25, val25, val25, val25, val25, val25 }, (object)lotteryTypeListPage);
		object obj3 = (object)val37;
		val36.Add(typeFromHandle5, (object)val37);
		val36.Add(typeof(IReferenceProvider), obj3);
		val36.Add(typeof(IRootObjectProvider), obj3);
		object source3 = ((IMarkupExtension)val5).ProvideValue((IServiceProvider)val36);
		val6.Source = source3;
		val6.Path = "Loading";
		XamlServiceProvider val38 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val39 = new XmlNamespaceResolver();
		val39.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val39.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val39.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
		val39.Add("shimmer", "clr-namespace:Syncfusion.Maui.Toolkit.Shimmer;assembly=Syncfusion.Maui.Toolkit");
		val39.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val39.Add("ffimageloading", "clr-namespace:FFImageLoading.Maui;assembly=FFImageLoading.Maui");
		val38.Add(typeFromHandle6, (object)new XamlTypeResolver((IXmlNamespaceResolver)val39, typeof(LotteryTypeListPage).Assembly));
		BindingBase val40 = ((IMarkupExtension<BindingBase>)(object)val6).ProvideValue((IServiceProvider)val38);
		((BindableObject)val11).SetBinding(SfShimmer.IsActiveProperty, val40);
		val7.Name = "me";
		XamlServiceProvider val41 = new XamlServiceProvider();
		Type? typeFromHandle7 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 7];
		array4[0] = val8;
		array4[1] = val10;
		array4[2] = val11;
		array4[3] = val12;
		array4[4] = val23;
		array4[5] = val24;
		array4[6] = lotteryTypeListPage;
		SimpleValueTargetProvider val42 = new SimpleValueTargetProvider(array4, (object)typeof(BindingExtension).GetRuntimeProperty("Source"), (INameScope[])(object)new NameScope[8] { val25, val25, val25, val25, val25, val25, val25, val25 }, (object)lotteryTypeListPage);
		object obj4 = (object)val42;
		val41.Add(typeFromHandle7, (object)val42);
		val41.Add(typeof(IReferenceProvider), obj4);
		val41.Add(typeof(IRootObjectProvider), obj4);
		object source4 = ((IMarkupExtension)val7).ProvideValue((IServiceProvider)val41);
		val8.Source = source4;
		val8.Path = "Items";
		XamlServiceProvider val43 = new XamlServiceProvider();
		Type? typeFromHandle8 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val44 = new XmlNamespaceResolver();
		val44.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val44.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val44.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
		val44.Add("shimmer", "clr-namespace:Syncfusion.Maui.Toolkit.Shimmer;assembly=Syncfusion.Maui.Toolkit");
		val44.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val44.Add("ffimageloading", "clr-namespace:FFImageLoading.Maui;assembly=FFImageLoading.Maui");
		val43.Add(typeFromHandle8, (object)new XamlTypeResolver((IXmlNamespaceResolver)val44, typeof(LotteryTypeListPage).Assembly));
		BindingBase val45 = ((IMarkupExtension<BindingBase>)(object)val8).ProvideValue((IServiceProvider)val43);
		((BindableObject)val10).SetBinding(ItemsView.ItemsSourceProperty, val45);
		((BindableObject)val10).SetValue(SelectableItemsView.SelectionModeProperty, (object)(SelectionMode)0);
		((BindableObject)val10).SetValue(ItemsView.VerticalScrollBarVisibilityProperty, (object)(ScrollBarVisibility)2);
		((BindableObject)val10).SetValue(View.MarginProperty, (object)new Thickness(0.0, 5.0, 0.0, 10.0));
		NameScope _scope0 = val25;
		NameScope _scope1 = val25;
		NameScope _scope2 = val25;
		NameScope _scope3 = val25;
		NameScope _scope4 = val25;
		NameScope _scope5 = val25;
		NameScope _scope6 = val25;
		NameScope _scope7 = val25;
		NameScope _scope8 = val25;
		NameScope _scope9 = val25;
		NameScope _scope10 = val25;
		NameScope _scope11 = val25;
		NameScope _scope12 = val25;
		NameScope _scope13 = val25;
		NameScope _scope14 = val25;
		NameScope _scope15 = val25;
		NameScope _scope16 = val25;
		NameScope _scope17 = val25;
		NameScope _scope18 = val25;
		NameScope _scope19 = val25;
		NameScope _scope20 = val25;
		NameScope _scope21 = val25;
		NameScope _scope22 = val25;
		NameScope _scope23 = val25;
		NameScope _scope24 = val25;
		NameScope _scope25 = val25;
		NameScope _scope26 = val25;
		NameScope _scope27 = val25;
		NameScope _scope28 = val25;
		NameScope _scope29 = val25;
		NameScope _scope30 = val25;
		NameScope _scope31 = val25;
		NameScope _scope32 = val25;
		NameScope _scope33 = val25;
		NameScope _scope34 = val25;
		NameScope _scope35 = val25;
		NameScope _scope36 = val25;
		NameScope _scope37 = val25;
		NameScope _scope38 = val25;
		NameScope _scope39 = val25;
		NameScope _scope40 = val25;
		NameScope _scope41 = val25;
		NameScope _scope42 = val25;
		NameScope _scope43 = val25;
		NameScope _scope44 = val25;
		NameScope _scope45 = val25;
		NameScope _scope46 = val25;
		NameScope _scope47 = val25;
		NameScope _scope48 = val25;
		NameScope _scope49 = val25;
		NameScope _scope50 = val25;
		NameScope _scope51 = val25;
		NameScope _scope52 = val25;
		NameScope _scope53 = val25;
		NameScope _scope54 = val25;
		NameScope _scope55 = val25;
		NameScope _scope56 = val25;
		NameScope _scope57 = val25;
		NameScope _scope58 = val25;
		NameScope _scope59 = val25;
		NameScope _scope60 = val25;
		NameScope _scope61 = val25;
		NameScope _scope62 = val25;
		NameScope _scope63 = val25;
		NameScope _scope64 = val25;
		object[] array5 = new object[0 + 7];
		array5[0] = val9;
		array5[1] = val10;
		array5[2] = val11;
		array5[3] = val12;
		array5[4] = val23;
		array5[5] = val24;
		array5[6] = lotteryTypeListPage;
		object[] parentValues = array5;
		LotteryTypeListPage root = lotteryTypeListPage;
		((ElementTemplate)val9).LoadTemplate = () =>
		{
			//IL_0205: Unknown result type (might be due to invalid IL or missing references)
			//IL_020c: Expected Obj, but got Unknown
			//IL_020c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0213: Expected Obj, but got Unknown
			//IL_0213: Unknown result type (might be due to invalid IL or missing references)
			//IL_021a: Expected Obj, but got Unknown
			//IL_021a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0221: Expected Obj, but got Unknown
			//IL_0221: Unknown result type (might be due to invalid IL or missing references)
			//IL_0228: Expected Obj, but got Unknown
			//IL_0228: Unknown result type (might be due to invalid IL or missing references)
			//IL_022f: Expected Obj, but got Unknown
			//IL_022f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0236: Expected Obj, but got Unknown
			//IL_0236: Unknown result type (might be due to invalid IL or missing references)
			//IL_023d: Expected Obj, but got Unknown
			//IL_023d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0244: Expected Obj, but got Unknown
			//IL_0244: Unknown result type (might be due to invalid IL or missing references)
			//IL_024b: Expected Obj, but got Unknown
			//IL_024b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0252: Expected Obj, but got Unknown
			//IL_0252: Unknown result type (might be due to invalid IL or missing references)
			//IL_0259: Expected Obj, but got Unknown
			//IL_0259: Unknown result type (might be due to invalid IL or missing references)
			//IL_0260: Expected Obj, but got Unknown
			//IL_0260: Unknown result type (might be due to invalid IL or missing references)
			//IL_0267: Expected Obj, but got Unknown
			//IL_0267: Unknown result type (might be due to invalid IL or missing references)
			//IL_026e: Expected Obj, but got Unknown
			//IL_026e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0275: Expected Obj, but got Unknown
			//IL_027c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0283: Expected Obj, but got Unknown
			//IL_0283: Unknown result type (might be due to invalid IL or missing references)
			//IL_028a: Expected Obj, but got Unknown
			//IL_028a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0291: Expected Obj, but got Unknown
			//IL_0291: Unknown result type (might be due to invalid IL or missing references)
			//IL_0298: Expected Obj, but got Unknown
			//IL_0298: Unknown result type (might be due to invalid IL or missing references)
			//IL_029f: Expected Obj, but got Unknown
			//IL_029f: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a6: Expected Obj, but got Unknown
			//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ad: Expected Obj, but got Unknown
			//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b4: Expected Obj, but got Unknown
			//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bb: Expected Obj, but got Unknown
			//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c2: Expected Obj, but got Unknown
			//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c9: Expected Obj, but got Unknown
			//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d0: Expected Obj, but got Unknown
			//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d7: Expected Obj, but got Unknown
			//IL_03a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_03bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f3: Expected Obj, but got Unknown
			//IL_040e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0418: Expected Obj, but got Unknown
			//IL_0413: Unknown result type (might be due to invalid IL or missing references)
			//IL_041d: Expected Obj, but got Unknown
			//IL_0447: Unknown result type (might be due to invalid IL or missing references)
			//IL_0464: Unknown result type (might be due to invalid IL or missing references)
			//IL_0469: Unknown result type (might be due to invalid IL or missing references)
			//IL_0474: Unknown result type (might be due to invalid IL or missing references)
			//IL_0479: Unknown result type (might be due to invalid IL or missing references)
			//IL_0489: Unknown result type (might be due to invalid IL or missing references)
			//IL_0499: Unknown result type (might be due to invalid IL or missing references)
			//IL_04a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_04b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_04c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ed: Expected Obj, but got Unknown
			//IL_04e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_04f2: Expected Obj, but got Unknown
			//IL_04f7: Expected Obj, but got Unknown
			//IL_0539: Unknown result type (might be due to invalid IL or missing references)
			//IL_0573: Unknown result type (might be due to invalid IL or missing references)
			//IL_0597: Unknown result type (might be due to invalid IL or missing references)
			//IL_05e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_061e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0628: Expected Obj, but got Unknown
			//IL_065b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0692: Unknown result type (might be due to invalid IL or missing references)
			//IL_0697: Unknown result type (might be due to invalid IL or missing references)
			//IL_06a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_06a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_06b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_06c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_06d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_06e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_06f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_071b: Expected Obj, but got Unknown
			//IL_0716: Unknown result type (might be due to invalid IL or missing references)
			//IL_0720: Expected Obj, but got Unknown
			//IL_0725: Expected Obj, but got Unknown
			//IL_0779: Unknown result type (might be due to invalid IL or missing references)
			//IL_07a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_07ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_07f4: Expected Obj, but got Unknown
			//IL_0827: Unknown result type (might be due to invalid IL or missing references)
			//IL_08a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_08fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_08ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_090a: Unknown result type (might be due to invalid IL or missing references)
			//IL_090f: Unknown result type (might be due to invalid IL or missing references)
			//IL_091f: Unknown result type (might be due to invalid IL or missing references)
			//IL_092f: Unknown result type (might be due to invalid IL or missing references)
			//IL_093f: Unknown result type (might be due to invalid IL or missing references)
			//IL_094f: Unknown result type (might be due to invalid IL or missing references)
			//IL_095f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0983: Expected Obj, but got Unknown
			//IL_097e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0988: Expected Obj, but got Unknown
			//IL_098d: Expected Obj, but got Unknown
			//IL_09ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a08: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a25: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a2a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a35: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a3a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a4a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a5a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a6a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a7a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a8a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0aae: Expected Obj, but got Unknown
			//IL_0aa9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0ab3: Expected Obj, but got Unknown
			//IL_0ab8: Expected Obj, but got Unknown
			//IL_0acf: Unknown result type (might be due to invalid IL or missing references)
			//IL_1101: Unknown result type (might be due to invalid IL or missing references)
			//IL_113b: Unknown result type (might be due to invalid IL or missing references)
			//IL_1166: Unknown result type (might be due to invalid IL or missing references)
			//IL_116b: Unknown result type (might be due to invalid IL or missing references)
			//IL_1176: Unknown result type (might be due to invalid IL or missing references)
			//IL_117b: Unknown result type (might be due to invalid IL or missing references)
			//IL_118b: Unknown result type (might be due to invalid IL or missing references)
			//IL_119b: Unknown result type (might be due to invalid IL or missing references)
			//IL_11ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_11bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_11cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_11ef: Expected Obj, but got Unknown
			//IL_11ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_11f4: Expected Obj, but got Unknown
			//IL_11f9: Expected Obj, but got Unknown
			//IL_1246: Unknown result type (might be due to invalid IL or missing references)
			//IL_1264: Unknown result type (might be due to invalid IL or missing references)
			//IL_1269: Unknown result type (might be due to invalid IL or missing references)
			//IL_126f: Expected Obj, but got Unknown
			//IL_1271: Unknown result type (might be due to invalid IL or missing references)
			//IL_1276: Unknown result type (might be due to invalid IL or missing references)
			//IL_127c: Expected Obj, but got Unknown
			//IL_127c: Unknown result type (might be due to invalid IL or missing references)
			//IL_1286: Expected Obj, but got Unknown
			//IL_12b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_12ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_12f6: Expected Obj, but got Unknown
			//IL_1329: Unknown result type (might be due to invalid IL or missing references)
			//IL_1360: Unknown result type (might be due to invalid IL or missing references)
			//IL_1365: Unknown result type (might be due to invalid IL or missing references)
			//IL_1370: Unknown result type (might be due to invalid IL or missing references)
			//IL_1375: Unknown result type (might be due to invalid IL or missing references)
			//IL_1385: Unknown result type (might be due to invalid IL or missing references)
			//IL_1395: Unknown result type (might be due to invalid IL or missing references)
			//IL_13a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_13b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_13c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_13e9: Expected Obj, but got Unknown
			//IL_13e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_13ee: Expected Obj, but got Unknown
			//IL_13f3: Expected Obj, but got Unknown
			//IL_141c: Unknown result type (might be due to invalid IL or missing references)
			//IL_146f: Unknown result type (might be due to invalid IL or missing references)
			//IL_14b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_14c2: Expected Obj, but got Unknown
			//IL_14f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_154c: Unknown result type (might be due to invalid IL or missing references)
			//IL_1551: Unknown result type (might be due to invalid IL or missing references)
			//IL_155c: Unknown result type (might be due to invalid IL or missing references)
			//IL_1561: Unknown result type (might be due to invalid IL or missing references)
			//IL_1571: Unknown result type (might be due to invalid IL or missing references)
			//IL_1581: Unknown result type (might be due to invalid IL or missing references)
			//IL_1591: Unknown result type (might be due to invalid IL or missing references)
			//IL_15a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_15b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_15d5: Expected Obj, but got Unknown
			//IL_15d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_15da: Expected Obj, but got Unknown
			//IL_15df: Expected Obj, but got Unknown
			//IL_161a: Unknown result type (might be due to invalid IL or missing references)
			//IL_165e: Unknown result type (might be due to invalid IL or missing references)
			//IL_1668: Expected Obj, but got Unknown
			NameScope val60 = _scope0;
			NameScope val61 = _scope1;
			NameScope val62 = _scope2;
			NameScope val63 = _scope3;
			NameScope val64 = _scope4;
			NameScope val65 = _scope5;
			NameScope val66 = _scope6;
			NameScope val67 = _scope7;
			NameScope val68 = _scope8;
			NameScope val69 = _scope9;
			NameScope val70 = _scope10;
			NameScope val71 = _scope11;
			NameScope val72 = _scope12;
			NameScope val73 = _scope13;
			NameScope val74 = _scope14;
			NameScope val75 = _scope15;
			NameScope val76 = _scope16;
			NameScope val77 = _scope17;
			NameScope val78 = _scope18;
			NameScope val79 = _scope19;
			NameScope val80 = _scope20;
			NameScope val81 = _scope21;
			NameScope val82 = _scope22;
			NameScope val83 = _scope23;
			NameScope val84 = _scope24;
			NameScope val85 = _scope25;
			NameScope val86 = _scope26;
			NameScope val87 = _scope27;
			NameScope val88 = _scope28;
			NameScope val89 = _scope29;
			NameScope val90 = _scope30;
			NameScope val91 = _scope31;
			NameScope val92 = _scope32;
			NameScope val93 = _scope33;
			NameScope val94 = _scope34;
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
			BindingExtension val125 = new BindingExtension();
			Label val126 = new Label();
			Label val127 = new Label();
			BindingExtension val128 = new BindingExtension();
			Label val129 = new Label();
			Label val130 = new Label();
			HorizontalStackLayout val131 = new HorizontalStackLayout();
			BindingExtension val132 = new BindingExtension();
			TapGestureRecognizer val133 = new TapGestureRecognizer();
			Label val134 = new Label();
			FlexLayout val135 = new FlexLayout();
			BindingExtension val136 = new BindingExtension();
			DataTemplate val137 = new DataTemplate();
			HorizontalStackLayout val138 = new HorizontalStackLayout();
			Label val139 = new Label();
			BindingExtension val140 = new BindingExtension();
			LotterBallView lotterBallView = new LotterBallView();
			HorizontalStackLayout val141 = new HorizontalStackLayout();
			Label val142 = new Label();
			BindingExtension val143 = new BindingExtension();
			Label val144 = new Label();
			Label val145 = new Label();
			HorizontalStackLayout val146 = new HorizontalStackLayout();
			BindingExtension val147 = new BindingExtension();
			Label val148 = new Label();
			Grid val149 = new Grid();
			VerticalStackLayout val150 = new VerticalStackLayout();
			Border val151 = new Border();
			Grid val152 = new Grid();
			NameScope val153 = new NameScope();
			NameScope.SetNameScope((BindableObject)(object)val152, (INameScope)(object)val153);
			((Element)val151).transientNamescope = (INameScope)(object)val153;
			((Element)val150).transientNamescope = (INameScope)(object)val153;
			((Element)val126).transientNamescope = (INameScope)(object)val153;
			((Element)val135).transientNamescope = (INameScope)(object)val153;
			((Element)val131).transientNamescope = (INameScope)(object)val153;
			((Element)val127).transientNamescope = (INameScope)(object)val153;
			((Element)val129).transientNamescope = (INameScope)(object)val153;
			((Element)val130).transientNamescope = (INameScope)(object)val153;
			((Element)val134).transientNamescope = (INameScope)(object)val153;
			((Element)val133).transientNamescope = (INameScope)(object)val153;
			((Element)val141).transientNamescope = (INameScope)(object)val153;
			((Element)val138).transientNamescope = (INameScope)(object)val153;
			((Element)val139).transientNamescope = (INameScope)(object)val153;
			((Element)lotterBallView).transientNamescope = (INameScope)(object)val153;
			((Element)val149).transientNamescope = (INameScope)(object)val153;
			((Element)val146).transientNamescope = (INameScope)(object)val153;
			((Element)val142).transientNamescope = (INameScope)(object)val153;
			((Element)val144).transientNamescope = (INameScope)(object)val153;
			((Element)val145).transientNamescope = (INameScope)(object)val153;
			((Element)val148).transientNamescope = (INameScope)(object)val153;
			((BindableObject)val151).SetValue(View.MarginProperty, (object)new Thickness(10.0));
			((BindableObject)val151).SetValue(Border.StrokeShapeProperty, (object)new RoundRectangle
			{
				CornerRadius = new CornerRadius(5.0, 5.0, 5.0, 5.0)
			});
			((BindableObject)val151).SetValue(VisualElement.BackgroundProperty, (object)new SolidColorBrush(new Color(230f / 255f, 178f / 255f, 132f / 255f, 127f / 255f)));
			((BindableObject)val151).SetValue(Border.StrokeThicknessProperty, (object)0.0);
			((BindableObject)val151).SetValue(Border.PaddingProperty, (object)new Thickness(10.0));
			val125.Path = "LotteryTypeName";
			XamlServiceProvider val154 = new XamlServiceProvider();
			Type? typeFromHandle14 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val155 = new XmlNamespaceResolver();
			val155.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val155.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val155.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
			val155.Add("shimmer", "clr-namespace:Syncfusion.Maui.Toolkit.Shimmer;assembly=Syncfusion.Maui.Toolkit");
			val155.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			val155.Add("ffimageloading", "clr-namespace:FFImageLoading.Maui;assembly=FFImageLoading.Maui");
			val154.Add(typeFromHandle14, (object)new XamlTypeResolver((IXmlNamespaceResolver)val155, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_20).Assembly));
			BindingBase val156 = ((IMarkupExtension<BindingBase>)(object)val125).ProvideValue((IServiceProvider)val154);
			((BindableObject)val126).SetBinding(Label.TextProperty, val156);
			((BindableObject)val126).SetValue(Label.TextColorProperty, (object)Colors.DarkBlue);
			((BindableObject)val126).SetValue(Label.FontSizeProperty, (object)20.0);
			((BindableObject)val126).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.Center);
			((BindableObject)val126).SetValue(View.MarginProperty, (object)new Thickness(0.0, 15.0, 0.0, 0.0));
			((Layout)val150).Children.Add((IView)(object)val126);
			((BindableObject)val135).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.Center);
			((BindableObject)val135).SetValue(FlexLayout.JustifyContentProperty, (object)(FlexJustify)6);
			((BindableObject)val135).SetValue(View.MarginProperty, (object)new Thickness(0.0, 5.0, 0.0, 0.0));
			((BindableObject)val127).SetValue(Label.TextProperty, (object)"第");
			((BindableObject)val127).SetValue(Label.TextColorProperty, (object)new Color(83f / 255f, 83f / 255f, 83f / 255f, 1f));
			((BindableObject)val127).SetValue(Label.FontSizeProperty, (object)12.0);
			((BindableObject)val127).SetValue(Label.FontAttributesProperty, (object)(FontAttributes)1);
			((BindableObject)val127).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
			((Layout)val131).Children.Add((IView)(object)val127);
			val128.StringFormat = "{0:D3}";
			val128.Path = "Period";
			XamlServiceProvider val157 = new XamlServiceProvider();
			Type? typeFromHandle15 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val158 = new XmlNamespaceResolver();
			val158.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val158.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val158.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
			val158.Add("shimmer", "clr-namespace:Syncfusion.Maui.Toolkit.Shimmer;assembly=Syncfusion.Maui.Toolkit");
			val158.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			val158.Add("ffimageloading", "clr-namespace:FFImageLoading.Maui;assembly=FFImageLoading.Maui");
			val157.Add(typeFromHandle15, (object)new XamlTypeResolver((IXmlNamespaceResolver)val158, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_20).Assembly));
			BindingBase val159 = ((IMarkupExtension<BindingBase>)(object)val128).ProvideValue((IServiceProvider)val157);
			((BindableObject)val129).SetBinding(Label.TextProperty, val159);
			((BindableObject)val129).SetValue(Label.TextColorProperty, (object)Colors.DarkGreen);
			((BindableObject)val129).SetValue(Label.FontSizeProperty, (object)12.0);
			((BindableObject)val129).SetValue(Label.FontAttributesProperty, (object)(FontAttributes)1);
			((BindableObject)val129).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
			((BindableObject)val129).SetValue(View.MarginProperty, (object)new Thickness(2.0, 0.0));
			((Layout)val131).Children.Add((IView)(object)val129);
			((BindableObject)val130).SetValue(Label.TextProperty, (object)"期最新开奖结果");
			((BindableObject)val130).SetValue(Label.TextColorProperty, (object)new Color(83f / 255f, 83f / 255f, 83f / 255f, 1f));
			((BindableObject)val130).SetValue(Label.FontSizeProperty, (object)12.0);
			((BindableObject)val130).SetValue(Label.FontAttributesProperty, (object)(FontAttributes)1);
			((BindableObject)val130).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
			((Layout)val131).Children.Add((IView)(object)val130);
			((Layout)val135).Children.Add((IView)(object)val131);
			((BindableObject)val134).SetValue(Label.TextProperty, (object)"历史记录 » ");
			((BindableObject)val134).SetValue(Grid.ColumnProperty, (object)2);
			((BindableObject)val134).SetValue(Label.PaddingProperty, (object)new Thickness(10.0, 0.0, 0.0, 0.0));
			((BindableObject)val134).SetValue(Label.FontSizeProperty, (object)12.0);
			((BindableObject)val134).SetValue(Label.FontAttributesProperty, (object)(FontAttributes)1);
			((BindableObject)val134).SetValue(Label.TextColorProperty, (object)Colors.DarkGreen);
			val132.Path = "RouterLotterySinglePageCommand";
			XamlServiceProvider val160 = new XamlServiceProvider();
			Type? typeFromHandle16 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val161 = new XmlNamespaceResolver();
			val161.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val161.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val161.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
			val161.Add("shimmer", "clr-namespace:Syncfusion.Maui.Toolkit.Shimmer;assembly=Syncfusion.Maui.Toolkit");
			val161.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			val161.Add("ffimageloading", "clr-namespace:FFImageLoading.Maui;assembly=FFImageLoading.Maui");
			val160.Add(typeFromHandle16, (object)new XamlTypeResolver((IXmlNamespaceResolver)val161, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_20).Assembly));
			BindingBase val162 = ((IMarkupExtension<BindingBase>)(object)val132).ProvideValue((IServiceProvider)val160);
			((BindableObject)val133).SetBinding(TapGestureRecognizer.CommandProperty, val162);
			((View)val134).GestureRecognizers.Add((IGestureRecognizer)(object)val133);
			((Layout)val135).Children.Add((IView)(object)val134);
			((Layout)val150).Children.Add((IView)(object)val135);
			((BindableObject)val141).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.Center);
			((BindableObject)val141).SetValue(View.MarginProperty, (object)new Thickness(0.0, 10.0, 0.0, 10.0));
			val136.Path = "SixBalls";
			XamlServiceProvider val163 = new XamlServiceProvider();
			Type? typeFromHandle17 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val164 = new XmlNamespaceResolver();
			val164.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val164.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val164.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
			val164.Add("shimmer", "clr-namespace:Syncfusion.Maui.Toolkit.Shimmer;assembly=Syncfusion.Maui.Toolkit");
			val164.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			val164.Add("ffimageloading", "clr-namespace:FFImageLoading.Maui;assembly=FFImageLoading.Maui");
			val163.Add(typeFromHandle17, (object)new XamlTypeResolver((IXmlNamespaceResolver)val164, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_20).Assembly));
			BindingBase val165 = ((IMarkupExtension<BindingBase>)(object)val136).ProvideValue((IServiceProvider)val163);
			((BindableObject)val138).SetBinding(BindableLayout.ItemsSourceProperty, val165);
			((BindableObject)val138).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.Center);
			NameScope _scope65 = val60;
			NameScope _scope66 = val61;
			NameScope _scope67 = val62;
			NameScope _scope68 = val63;
			NameScope _scope69 = val64;
			NameScope _scope70 = val65;
			NameScope _scope71 = val66;
			NameScope _scope72 = val67;
			NameScope _scope73 = val68;
			NameScope _scope74 = val69;
			NameScope _scope75 = val70;
			NameScope _scope76 = val71;
			NameScope _scope77 = val72;
			NameScope _scope78 = val73;
			NameScope _scope79 = val74;
			NameScope _scope80 = val75;
			NameScope _scope81 = val76;
			NameScope _scope82 = val77;
			NameScope _scope83 = val78;
			NameScope _scope84 = val79;
			NameScope _scope85 = val80;
			NameScope _scope86 = val81;
			NameScope _scope87 = val82;
			NameScope _scope88 = val83;
			NameScope _scope89 = val84;
			NameScope _scope90 = val85;
			NameScope _scope91 = val86;
			NameScope _scope92 = val87;
			NameScope _scope93 = val88;
			NameScope _scope94 = val89;
			NameScope _scope95 = val90;
			NameScope _scope96 = val91;
			NameScope _scope97 = val92;
			NameScope _scope98 = val93;
			NameScope _scope99 = val94;
			NameScope _scope100 = val95;
			NameScope _scope101 = val96;
			NameScope _scope102 = val97;
			NameScope _scope103 = val98;
			NameScope _scope104 = val99;
			NameScope _scope105 = val100;
			NameScope _scope106 = val101;
			NameScope _scope107 = val102;
			NameScope _scope108 = val103;
			NameScope _scope109 = val104;
			NameScope _scope110 = val105;
			NameScope _scope111 = val106;
			NameScope _scope112 = val107;
			NameScope _scope113 = val108;
			NameScope _scope114 = val109;
			NameScope _scope115 = val110;
			NameScope _scope116 = val111;
			NameScope _scope117 = val112;
			NameScope _scope118 = val113;
			NameScope _scope119 = val114;
			NameScope _scope120 = val115;
			NameScope _scope121 = val116;
			NameScope _scope122 = val117;
			NameScope _scope123 = val118;
			NameScope _scope124 = val119;
			NameScope _scope125 = val120;
			NameScope _scope126 = val121;
			NameScope _scope127 = val122;
			NameScope _scope128 = val123;
			NameScope _scope129 = val124;
			NameScope _scope130 = val153;
			NameScope _scope131 = val153;
			NameScope _scope132 = val153;
			NameScope _scope133 = val153;
			NameScope _scope134 = val153;
			NameScope _scope135 = val153;
			NameScope _scope136 = val153;
			NameScope _scope137 = val153;
			NameScope _scope138 = val153;
			NameScope _scope139 = val153;
			NameScope _scope140 = val153;
			NameScope _scope141 = val153;
			NameScope _scope142 = val153;
			NameScope _scope143 = val153;
			NameScope _scope144 = val153;
			NameScope _scope145 = val153;
			NameScope _scope146 = val153;
			NameScope _scope147 = val153;
			NameScope _scope148 = val153;
			NameScope _scope149 = val153;
			NameScope _scope150 = val153;
			NameScope _scope151 = val153;
			NameScope _scope152 = val153;
			NameScope _scope153 = val153;
			NameScope _scope154 = val153;
			NameScope _scope155 = val153;
			NameScope _scope156 = val153;
			NameScope _scope157 = val153;
			NameScope _scope158 = val153;
			NameScope _scope159 = val153;
			NameScope _scope160 = val153;
			NameScope _scope161 = val153;
			NameScope _scope162 = val153;
			NameScope _scope163 = val153;
			NameScope _scope164 = val153;
			NameScope _scope165 = val153;
			NameScope _scope166 = val153;
			NameScope _scope167 = val153;
			NameScope _scope168 = val153;
			NameScope _scope169 = val153;
			NameScope _scope170 = val153;
			NameScope _scope171 = val153;
			NameScope _scope172 = val153;
			NameScope _scope173 = val153;
			NameScope _scope174 = val153;
			NameScope _scope175 = val153;
			NameScope _scope176 = val153;
			NameScope _scope177 = val153;
			NameScope _scope178 = val153;
			NameScope _scope179 = val153;
			NameScope _scope180 = val153;
			NameScope _scope181 = val153;
			NameScope _scope182 = val153;
			NameScope _scope183 = val153;
			NameScope _scope184 = val153;
			NameScope _scope185 = val153;
			NameScope _scope186 = val153;
			NameScope _scope187 = val153;
			NameScope _scope188 = val153;
			NameScope _scope189 = val153;
			NameScope _scope190 = val153;
			NameScope _scope191 = val153;
			NameScope _scope192 = val153;
			NameScope _scope193 = val153;
			NameScope _scope194 = val153;
			NameScope _scope195 = val153;
			NameScope _scope196 = val153;
			NameScope _scope197 = val153;
			NameScope _scope198 = val153;
			NameScope _scope199 = val153;
			NameScope _scope200 = val153;
			NameScope _scope201 = val153;
			NameScope _scope202 = val153;
			NameScope _scope203 = val153;
			NameScope _scope204 = val153;
			NameScope _scope205 = val153;
			NameScope _scope206 = val153;
			NameScope _scope207 = val153;
			NameScope _scope208 = val153;
			NameScope _scope209 = val153;
			NameScope _scope210 = val153;
			NameScope _scope211 = val153;
			NameScope _scope212 = val153;
			NameScope _scope213 = val153;
			NameScope _scope214 = val153;
			NameScope _scope215 = val153;
			NameScope _scope216 = val153;
			NameScope _scope217 = val153;
			NameScope _scope218 = val153;
			NameScope _scope219 = val153;
			NameScope _scope220 = val153;
			NameScope _scope221 = val153;
			NameScope _scope222 = val153;
			NameScope _scope223 = val153;
			NameScope _scope224 = val153;
			NameScope _scope225 = val153;
			NameScope _scope226 = val153;
			NameScope _scope227 = val153;
			NameScope _scope228 = val153;
			NameScope _scope229 = val153;
			NameScope _scope230 = val153;
			NameScope _scope231 = val153;
			NameScope _scope232 = val153;
			NameScope _scope233 = val153;
			int length;
			object[] array7 = new object[(length = parentValues.Length) + 6];
			Array.Copy(parentValues, 0, array7, 6, length);
			array7[0] = val137;
			array7[1] = val138;
			array7[2] = val141;
			array7[3] = val150;
			array7[4] = val151;
			array7[5] = val152;
			object[] parentValues2 = array7;
			LotteryTypeListPage root2 = root;
			((ElementTemplate)val137).LoadTemplate = () =>
			{
				//IL_0545: Unknown result type (might be due to invalid IL or missing references)
				//IL_054c: Expected Obj, but got Unknown
				//IL_0553: Unknown result type (might be due to invalid IL or missing references)
				//IL_055a: Expected Obj, but got Unknown
				//IL_0571: Unknown result type (might be due to invalid IL or missing references)
				//IL_0576: Unknown result type (might be due to invalid IL or missing references)
				//IL_0581: Unknown result type (might be due to invalid IL or missing references)
				//IL_0586: Unknown result type (might be due to invalid IL or missing references)
				//IL_0596: Unknown result type (might be due to invalid IL or missing references)
				//IL_05a6: Unknown result type (might be due to invalid IL or missing references)
				//IL_05b6: Unknown result type (might be due to invalid IL or missing references)
				//IL_05c6: Unknown result type (might be due to invalid IL or missing references)
				//IL_05d6: Unknown result type (might be due to invalid IL or missing references)
				//IL_05fa: Expected Obj, but got Unknown
				//IL_05f5: Unknown result type (might be due to invalid IL or missing references)
				//IL_05ff: Expected Obj, but got Unknown
				//IL_0604: Expected Obj, but got Unknown
				NameScope val175 = _scope65;
				NameScope val176 = _scope66;
				NameScope val177 = _scope67;
				NameScope val178 = _scope68;
				NameScope val179 = _scope69;
				NameScope val180 = _scope70;
				NameScope val181 = _scope71;
				NameScope val182 = _scope72;
				NameScope val183 = _scope73;
				NameScope val184 = _scope74;
				NameScope val185 = _scope75;
				NameScope val186 = _scope76;
				NameScope val187 = _scope77;
				NameScope val188 = _scope78;
				NameScope val189 = _scope79;
				NameScope val190 = _scope80;
				NameScope val191 = _scope81;
				NameScope val192 = _scope82;
				NameScope val193 = _scope83;
				NameScope val194 = _scope84;
				NameScope val195 = _scope85;
				NameScope val196 = _scope86;
				NameScope val197 = _scope87;
				NameScope val198 = _scope88;
				NameScope val199 = _scope89;
				NameScope val200 = _scope90;
				NameScope val201 = _scope91;
				NameScope val202 = _scope92;
				NameScope val203 = _scope93;
				NameScope val204 = _scope94;
				NameScope val205 = _scope95;
				NameScope val206 = _scope96;
				NameScope val207 = _scope97;
				NameScope val208 = _scope98;
				NameScope val209 = _scope99;
				NameScope val210 = _scope100;
				NameScope val211 = _scope101;
				NameScope val212 = _scope102;
				NameScope val213 = _scope103;
				NameScope val214 = _scope104;
				NameScope val215 = _scope105;
				NameScope val216 = _scope106;
				NameScope val217 = _scope107;
				NameScope val218 = _scope108;
				NameScope val219 = _scope109;
				NameScope val220 = _scope110;
				NameScope val221 = _scope111;
				NameScope val222 = _scope112;
				NameScope val223 = _scope113;
				NameScope val224 = _scope114;
				NameScope val225 = _scope115;
				NameScope val226 = _scope116;
				NameScope val227 = _scope117;
				NameScope val228 = _scope118;
				NameScope val229 = _scope119;
				NameScope val230 = _scope120;
				NameScope val231 = _scope121;
				NameScope val232 = _scope122;
				NameScope val233 = _scope123;
				NameScope val234 = _scope124;
				NameScope val235 = _scope125;
				NameScope val236 = _scope126;
				NameScope val237 = _scope127;
				NameScope val238 = _scope128;
				NameScope val239 = _scope129;
				NameScope val240 = _scope130;
				NameScope val241 = _scope131;
				NameScope val242 = _scope132;
				NameScope val243 = _scope133;
				NameScope val244 = _scope134;
				NameScope val245 = _scope135;
				NameScope val246 = _scope136;
				NameScope val247 = _scope137;
				NameScope val248 = _scope138;
				NameScope val249 = _scope139;
				NameScope val250 = _scope140;
				NameScope val251 = _scope141;
				NameScope val252 = _scope142;
				NameScope val253 = _scope143;
				NameScope val254 = _scope144;
				NameScope val255 = _scope145;
				NameScope val256 = _scope146;
				NameScope val257 = _scope147;
				NameScope val258 = _scope148;
				NameScope val259 = _scope149;
				NameScope val260 = _scope150;
				NameScope val261 = _scope151;
				NameScope val262 = _scope152;
				NameScope val263 = _scope153;
				NameScope val264 = _scope154;
				NameScope val265 = _scope155;
				NameScope val266 = _scope156;
				NameScope val267 = _scope157;
				NameScope val268 = _scope158;
				NameScope val269 = _scope159;
				NameScope val270 = _scope160;
				NameScope val271 = _scope161;
				NameScope val272 = _scope162;
				NameScope val273 = _scope163;
				NameScope val274 = _scope164;
				NameScope val275 = _scope165;
				NameScope val276 = _scope166;
				NameScope val277 = _scope167;
				NameScope val278 = _scope168;
				NameScope val279 = _scope169;
				NameScope val280 = _scope170;
				NameScope val281 = _scope171;
				NameScope val282 = _scope172;
				NameScope val283 = _scope173;
				NameScope val284 = _scope174;
				NameScope val285 = _scope175;
				NameScope val286 = _scope176;
				NameScope val287 = _scope177;
				NameScope val288 = _scope178;
				NameScope val289 = _scope179;
				NameScope val290 = _scope180;
				NameScope val291 = _scope181;
				NameScope val292 = _scope182;
				NameScope val293 = _scope183;
				NameScope val294 = _scope184;
				NameScope val295 = _scope185;
				NameScope val296 = _scope186;
				NameScope val297 = _scope187;
				NameScope val298 = _scope188;
				NameScope val299 = _scope189;
				NameScope val300 = _scope190;
				NameScope val301 = _scope191;
				NameScope val302 = _scope192;
				NameScope val303 = _scope193;
				NameScope val304 = _scope194;
				NameScope val305 = _scope195;
				NameScope val306 = _scope196;
				NameScope val307 = _scope197;
				NameScope val308 = _scope198;
				NameScope val309 = _scope199;
				NameScope val310 = _scope200;
				NameScope val311 = _scope201;
				NameScope val312 = _scope202;
				NameScope val313 = _scope203;
				NameScope val314 = _scope204;
				NameScope val315 = _scope205;
				NameScope val316 = _scope206;
				NameScope val317 = _scope207;
				NameScope val318 = _scope208;
				NameScope val319 = _scope209;
				NameScope val320 = _scope210;
				NameScope val321 = _scope211;
				NameScope val322 = _scope212;
				NameScope val323 = _scope213;
				NameScope val324 = _scope214;
				NameScope val325 = _scope215;
				NameScope val326 = _scope216;
				NameScope val327 = _scope217;
				NameScope val328 = _scope218;
				NameScope val329 = _scope219;
				NameScope val330 = _scope220;
				NameScope val331 = _scope221;
				NameScope val332 = _scope222;
				NameScope val333 = _scope223;
				NameScope val334 = _scope224;
				NameScope val335 = _scope225;
				NameScope val336 = _scope226;
				NameScope val337 = _scope227;
				NameScope val338 = _scope228;
				NameScope val339 = _scope229;
				NameScope val340 = _scope230;
				NameScope val341 = _scope231;
				NameScope val342 = _scope232;
				NameScope val343 = _scope233;
				BindingExtension val344 = new BindingExtension();
				LotterBallView lotterBallView2 = new LotterBallView();
				NameScope val345 = new NameScope();
				NameScope.SetNameScope((BindableObject)(object)lotterBallView2, (INameScope)(object)val345);
				val344.Path = ".";
				XamlServiceProvider val346 = new XamlServiceProvider();
				Type? typeFromHandle21 = typeof(IXamlTypeResolver);
				XmlNamespaceResolver val347 = new XmlNamespaceResolver();
				val347.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
				val347.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
				val347.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
				val347.Add("shimmer", "clr-namespace:Syncfusion.Maui.Toolkit.Shimmer;assembly=Syncfusion.Maui.Toolkit");
				val347.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
				val347.Add("ffimageloading", "clr-namespace:FFImageLoading.Maui;assembly=FFImageLoading.Maui");
				val346.Add(typeFromHandle21, (object)new XamlTypeResolver((IXmlNamespaceResolver)val347, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_20._003CLoadDataTemplate_003E_anonXamlCDataTemplate_21).Assembly));
				BindingBase val348 = ((IMarkupExtension<BindingBase>)(object)val344).ProvideValue((IServiceProvider)val346);
				((BindableObject)lotterBallView2).SetBinding(BindableObject.BindingContextProperty, val348);
				((BindableObject)lotterBallView2).SetValue(VisualElement.WidthRequestProperty, (object)40.0);
				return lotterBallView2;
			};
			((BindableObject)val138).SetValue(BindableLayout.ItemTemplateProperty, (object)val137);
			((Layout)val141).Children.Add((IView)(object)val138);
			((BindableObject)val139).SetValue(Label.TextProperty, (object)"+");
			((BindableObject)val139).SetValue(Label.FontSizeProperty, (object)20.0);
			((BindableObject)val139).SetValue(Label.TextColorProperty, (object)Colors.Gray);
			((BindableObject)val139).SetValue(Label.FontAttributesProperty, (object)(FontAttributes)1);
			((BindableObject)val139).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
			((BindableObject)val139).SetValue(View.MarginProperty, (object)new Thickness(4.0, 0.0, 4.0, 10.0));
			((Layout)val141).Children.Add((IView)(object)val139);
			val140.Path = "SpeBall";
			XamlServiceProvider val166 = new XamlServiceProvider();
			Type? typeFromHandle18 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val167 = new XmlNamespaceResolver();
			val167.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val167.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val167.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
			val167.Add("shimmer", "clr-namespace:Syncfusion.Maui.Toolkit.Shimmer;assembly=Syncfusion.Maui.Toolkit");
			val167.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			val167.Add("ffimageloading", "clr-namespace:FFImageLoading.Maui;assembly=FFImageLoading.Maui");
			val166.Add(typeFromHandle18, (object)new XamlTypeResolver((IXmlNamespaceResolver)val167, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_20).Assembly));
			BindingBase val168 = ((IMarkupExtension<BindingBase>)(object)val140).ProvideValue((IServiceProvider)val166);
			((BindableObject)lotterBallView).SetBinding(BindableObject.BindingContextProperty, val168);
			((BindableObject)lotterBallView).SetValue(VisualElement.WidthRequestProperty, (object)40.0);
			((Layout)val141).Children.Add((IView)(object)lotterBallView);
			((Layout)val150).Children.Add((IView)(object)val141);
			((BindableObject)val149).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.Center);
			((BindableObject)val149).SetValue(Grid.ColumnDefinitionsProperty, (object)new ColumnDefinitionCollection(new ColumnDefinition[2]
			{
				new ColumnDefinition(GridLength.Auto),
				new ColumnDefinition(GridLength.Star)
			}));
			((BindableObject)val149).SetValue(View.MarginProperty, (object)new Thickness(0.0, 15.0, 0.0, 10.0));
			((BindableObject)val142).SetValue(Label.TextProperty, (object)"第");
			((BindableObject)val142).SetValue(Label.TextColorProperty, (object)new Color(83f / 255f, 83f / 255f, 83f / 255f, 1f));
			((BindableObject)val142).SetValue(Label.FontSizeProperty, (object)12.0);
			((BindableObject)val142).SetValue(Label.FontAttributesProperty, (object)(FontAttributes)1);
			((BindableObject)val142).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
			((Layout)val146).Children.Add((IView)(object)val142);
			val143.StringFormat = "{0:D3}";
			val143.Path = "NextPeriod";
			XamlServiceProvider val169 = new XamlServiceProvider();
			Type? typeFromHandle19 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val170 = new XmlNamespaceResolver();
			val170.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val170.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val170.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
			val170.Add("shimmer", "clr-namespace:Syncfusion.Maui.Toolkit.Shimmer;assembly=Syncfusion.Maui.Toolkit");
			val170.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			val170.Add("ffimageloading", "clr-namespace:FFImageLoading.Maui;assembly=FFImageLoading.Maui");
			val169.Add(typeFromHandle19, (object)new XamlTypeResolver((IXmlNamespaceResolver)val170, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_20).Assembly));
			BindingBase val171 = ((IMarkupExtension<BindingBase>)(object)val143).ProvideValue((IServiceProvider)val169);
			((BindableObject)val144).SetBinding(Label.TextProperty, val171);
			((BindableObject)val144).SetValue(View.MarginProperty, (object)new Thickness(2.0, 0.0));
			((BindableObject)val144).SetValue(Label.TextColorProperty, (object)Colors.DarkRed);
			((BindableObject)val144).SetValue(Label.FontSizeProperty, (object)12.0);
			((BindableObject)val144).SetValue(Label.FontAttributesProperty, (object)(FontAttributes)1);
			((BindableObject)val144).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
			((Layout)val146).Children.Add((IView)(object)val144);
			((BindableObject)val145).SetValue(Label.TextProperty, (object)"期");
			((BindableObject)val145).SetValue(Label.TextColorProperty, (object)new Color(83f / 255f, 83f / 255f, 83f / 255f, 1f));
			((BindableObject)val145).SetValue(Label.FontSizeProperty, (object)12.0);
			((BindableObject)val145).SetValue(Label.FontAttributesProperty, (object)(FontAttributes)1);
			((BindableObject)val145).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
			((Layout)val146).Children.Add((IView)(object)val145);
			((Layout)val149).Children.Add((IView)(object)val146);
			((BindableObject)val148).SetValue(Grid.ColumnProperty, (object)1);
			val147.StringFormat = "{0:yyyy年MM月dd日 dddd HH点mm分}";
			val147.Path = "NextLotteryTime";
			XamlServiceProvider val172 = new XamlServiceProvider();
			Type? typeFromHandle20 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val173 = new XmlNamespaceResolver();
			val173.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val173.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val173.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
			val173.Add("shimmer", "clr-namespace:Syncfusion.Maui.Toolkit.Shimmer;assembly=Syncfusion.Maui.Toolkit");
			val173.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			val173.Add("ffimageloading", "clr-namespace:FFImageLoading.Maui;assembly=FFImageLoading.Maui");
			val172.Add(typeFromHandle20, (object)new XamlTypeResolver((IXmlNamespaceResolver)val173, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_20).Assembly));
			BindingBase val174 = ((IMarkupExtension<BindingBase>)(object)val147).ProvideValue((IServiceProvider)val172);
			((BindableObject)val148).SetBinding(Label.TextProperty, val174);
			((BindableObject)val148).SetValue(Label.PaddingProperty, (object)new Thickness(10.0, 0.0, 0.0, 0.0));
			((BindableObject)val148).SetValue(Label.FontSizeProperty, (object)12.0);
			((BindableObject)val148).SetValue(Label.TextColorProperty, (object)new Color(137f / 255f, 8f / 255f, 8f / 255f, 1f));
			((Layout)val149).Children.Add((IView)(object)val148);
			((Layout)val150).Children.Add((IView)(object)val149);
			((BindableObject)val151).SetValue(Border.ContentProperty, (object)val150);
			((Layout)val152).Children.Add((IView)(object)val151);
			return val152;
		};
		((BindableObject)val10).SetValue(ItemsView.ItemTemplateProperty, (object)val9);
		((BindableObject)val11).SetValue(SfContentView.ContentProperty, (object)val10);
		((BindableObject)val12).SetValue(ContentView.ContentProperty, (object)val11);
		((Layout)val23).Children.Add((IView)(object)val12);
		((BindableObject)val22).SetValue(Grid.RowProperty, (object)1);
		val13.Name = "me";
		XamlServiceProvider val46 = new XamlServiceProvider();
		Type? typeFromHandle9 = typeof(IProvideValueTarget);
		object[] array6 = new object[0 + 5];
		array6[0] = val14;
		array6[1] = val22;
		array6[2] = val23;
		array6[3] = val24;
		array6[4] = lotteryTypeListPage;
		SimpleValueTargetProvider val47 = new SimpleValueTargetProvider(array6, (object)typeof(BindingExtension).GetRuntimeProperty("Source"), (INameScope[])(object)new NameScope[6] { val25, val25, val25, val25, val25, val25 }, (object)lotteryTypeListPage);
		object obj5 = (object)val47;
		val46.Add(typeFromHandle9, (object)val47);
		val46.Add(typeof(IReferenceProvider), obj5);
		val46.Add(typeof(IRootObjectProvider), obj5);
		object source5 = ((IMarkupExtension)val13).ProvideValue((IServiceProvider)val46);
		val14.Source = source5;
		val14.Path = "AdItem";
		XamlServiceProvider val48 = new XamlServiceProvider();
		Type? typeFromHandle10 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val49 = new XmlNamespaceResolver();
		val49.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val49.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val49.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
		val49.Add("shimmer", "clr-namespace:Syncfusion.Maui.Toolkit.Shimmer;assembly=Syncfusion.Maui.Toolkit");
		val49.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val49.Add("ffimageloading", "clr-namespace:FFImageLoading.Maui;assembly=FFImageLoading.Maui");
		val48.Add(typeFromHandle10, (object)new XamlTypeResolver((IXmlNamespaceResolver)val49, typeof(LotteryTypeListPage).Assembly));
		BindingBase val50 = ((IMarkupExtension<BindingBase>)(object)val14).ProvideValue((IServiceProvider)val48);
		((BindableObject)val22).SetBinding(BindableObject.BindingContextProperty, val50);
		ICommunityToolkitValueConverter converter = ((IMarkupExtension<ICommunityToolkitValueConverter>)(object)val15).ProvideValue((IServiceProvider)null);
		val16.Converter = (IValueConverter)(object)converter;
		val16.Path = "Img";
		XamlServiceProvider val51 = new XamlServiceProvider();
		Type? typeFromHandle11 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val52 = new XmlNamespaceResolver();
		val52.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val52.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val52.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
		val52.Add("shimmer", "clr-namespace:Syncfusion.Maui.Toolkit.Shimmer;assembly=Syncfusion.Maui.Toolkit");
		val52.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val52.Add("ffimageloading", "clr-namespace:FFImageLoading.Maui;assembly=FFImageLoading.Maui");
		val51.Add(typeFromHandle11, (object)new XamlTypeResolver((IXmlNamespaceResolver)val52, typeof(LotteryTypeListPage).Assembly));
		BindingBase val53 = ((IMarkupExtension<BindingBase>)(object)val16).ProvideValue((IServiceProvider)val51);
		((BindableObject)val22).SetBinding(VisualElement.IsVisibleProperty, val53);
		((BindableObject)val22).SetValue(View.MarginProperty, (object)new Thickness(0.0, 5.0, 0.0, 0.0));
		((BindableObject)val21).SetValue(Image.AspectProperty, (object)(Aspect)1);
		((BindableObject)val21).SetValue(VisualElement.HeightRequestProperty, (object)60.0);
		val17.Path = "Img";
		XamlServiceProvider val54 = new XamlServiceProvider();
		Type? typeFromHandle12 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val55 = new XmlNamespaceResolver();
		val55.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val55.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val55.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
		val55.Add("shimmer", "clr-namespace:Syncfusion.Maui.Toolkit.Shimmer;assembly=Syncfusion.Maui.Toolkit");
		val55.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val55.Add("ffimageloading", "clr-namespace:FFImageLoading.Maui;assembly=FFImageLoading.Maui");
		val54.Add(typeFromHandle12, (object)new XamlTypeResolver((IXmlNamespaceResolver)val55, typeof(LotteryTypeListPage).Assembly));
		BindingBase val56 = ((IMarkupExtension<BindingBase>)(object)val17).ProvideValue((IServiceProvider)val54);
		((BindableObject)val18).SetBinding(UriImageSource.UriProperty, val56);
		((BindableObject)val18).SetValue(UriImageSource.CacheValidityProperty, (object)new TimeSpan(864000000000L));
		((BindableObject)val18).SetValue(UriImageSource.CachingEnabledProperty, (object)true);
		((BindableObject)val21).SetValue(Image.SourceProperty, (object)val18);
		val19.Path = "JumpCommand";
		XamlServiceProvider val57 = new XamlServiceProvider();
		Type? typeFromHandle13 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val58 = new XmlNamespaceResolver();
		val58.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val58.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val58.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
		val58.Add("shimmer", "clr-namespace:Syncfusion.Maui.Toolkit.Shimmer;assembly=Syncfusion.Maui.Toolkit");
		val58.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val58.Add("ffimageloading", "clr-namespace:FFImageLoading.Maui;assembly=FFImageLoading.Maui");
		val57.Add(typeFromHandle13, (object)new XamlTypeResolver((IXmlNamespaceResolver)val58, typeof(LotteryTypeListPage).Assembly));
		BindingBase val59 = ((IMarkupExtension<BindingBase>)(object)val19).ProvideValue((IServiceProvider)val57);
		((BindableObject)val20).SetBinding(TapGestureRecognizer.CommandProperty, val59);
		((View)val21).GestureRecognizers.Add((IGestureRecognizer)(object)val20);
		((Layout)val22).Children.Add((IView)(object)val21);
		((Layout)val23).Children.Add((IView)(object)val22);
		((Layout)val24).Children.Add((IView)(object)val23);
		((BindableObject)navigationBarView).SetValue(Grid.RowProperty, (object)2);
		((Layout)val24).Children.Add((IView)(object)navigationBarView);
		((BindableObject)lotteryTypeListPage).SetValue(ContentPage.ContentProperty, (object)val24);
	}
}
