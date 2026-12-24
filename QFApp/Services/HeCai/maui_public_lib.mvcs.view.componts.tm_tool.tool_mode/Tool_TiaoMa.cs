using System;
using System.CodeDom.Compiler;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Input;
using System.Xml;
using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;
using CommunityToolkit.Maui.Layouts;
using Microsoft.Maui;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.ApplicationModel.DataTransfer;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;
using Microsoft.Maui.Graphics;
using Syncfusion.Maui.Toolkit;
using Syncfusion.Maui.Toolkit.Buttons;
using QFApp.Services.HeCai.mvcs.controller.tm_tool;
using QFApp.Services.HeCai.mvcs.model;
using QFApp.Services.HeCai.mvcs.model.enums.tm_tool;
using QFApp.Services.HeCai.mvcs.model.tm_tool;

namespace QFApp.Services.HeCai.mvcs.view.componts.tm_tool.tool_mode;

[XamlFilePath("mvcs\\view\\componts\\tm_tool\\tool_mode\\Tool_TiaoMa.xaml")]
public class Tool_TiaoMa : ContentView, I_ToolMode
{
	[CompilerGenerated]
	internal sealed class _003CInitializeComponent_003E_anonXamlCDataTemplate_9
	{
		[CompilerGenerated]
		internal sealed class _003CLoadDataTemplate_003E_anonXamlCDataTemplate_10
		{
			[CompilerGenerated]
			internal sealed class _003CLoadDataTemplate_003E_anonXamlCDataTemplate_11
			{
				internal object?[]? parentValues;

				internal Tool_TiaoMa? root;

				internal NameScope? _scope0;

				internal NameScope? _scope1;

				internal NameScope? _scope2;

				internal NameScope? _scope3;

				internal NameScope? _scope4;

				internal NameScope? _scope5;

				internal NameScope? _scope6;

				internal NameScope? _scope7;

				internal NameScope? _scope8;

				internal NameScope? _scope9;

				internal NameScope? _scope10;

				internal NameScope? _scope11;

				internal NameScope? _scope12;

				internal NameScope? _scope13;

				internal NameScope? _scope14;

				internal NameScope? _scope15;

				internal NameScope? _scope16;

				internal NameScope? _scope17;

				internal NameScope? _scope18;

				internal NameScope? _scope19;

				internal NameScope? _scope20;

				internal NameScope? _scope21;

				internal NameScope? _scope22;

				internal NameScope? _scope23;

				internal NameScope? _scope24;

				internal NameScope? _scope25;

				internal NameScope? _scope26;

				internal NameScope? _scope27;

				internal NameScope? _scope28;

				internal NameScope? _scope29;

				internal NameScope? _scope30;

				internal NameScope? _scope31;

				internal NameScope? _scope32;

				internal NameScope? _scope33;

				internal NameScope? _scope34;

				internal NameScope? _scope35;

				internal NameScope? _scope36;

				internal NameScope? _scope37;

				internal NameScope? _scope38;

				internal NameScope? _scope39;

				internal NameScope? _scope40;

				internal NameScope? _scope41;

				internal NameScope? _scope42;

				internal NameScope? _scope43;

				internal NameScope? _scope44;

				internal NameScope? _scope45;

				internal NameScope? _scope46;

				internal NameScope? _scope47;

				internal NameScope? _scope48;

				internal NameScope? _scope49;

				internal NameScope? _scope50;

				internal NameScope? _scope51;

				internal NameScope? _scope52;

				internal NameScope? _scope53;

				internal NameScope? _scope54;

				internal NameScope? _scope55;

				internal NameScope? _scope56;

				internal NameScope? _scope57;

				internal NameScope? _scope58;

				internal NameScope? _scope59;

				internal NameScope? _scope60;

				internal NameScope? _scope61;

				internal NameScope? _scope62;

				internal NameScope? _scope63;

				internal NameScope? _scope64;

				internal NameScope? _scope65;

				internal NameScope? _scope66;

				internal NameScope? _scope67;

				internal NameScope? _scope68;

				internal NameScope? _scope69;

				internal NameScope? _scope70;

				internal NameScope? _scope71;

				internal NameScope? _scope72;

				internal NameScope? _scope73;

				internal NameScope? _scope74;

				internal NameScope? _scope75;

				internal NameScope? _scope76;

				internal NameScope? _scope77;

				internal NameScope? _scope78;

				internal NameScope? _scope79;

				internal NameScope? _scope80;

				internal NameScope? _scope81;

				internal NameScope? _scope82;

				internal NameScope? _scope83;

				internal NameScope? _scope84;

				internal NameScope? _scope85;

				internal NameScope? _scope86;

				internal NameScope? _scope87;

				internal NameScope? _scope88;

				internal NameScope? _scope89;

				internal NameScope? _scope90;

				internal NameScope? _scope91;

				internal NameScope? _scope92;

				internal NameScope? _scope93;

				internal NameScope? _scope94;

				internal NameScope? _scope95;

				internal NameScope? _scope96;

				internal NameScope? _scope97;

				internal NameScope? _scope98;

				internal NameScope? _scope99;

				internal NameScope? _scope100;

				internal NameScope? _scope101;

				internal NameScope? _scope102;

				internal NameScope? _scope103;

				internal NameScope? _scope104;

				internal NameScope? _scope105;

				internal NameScope? _scope106;

				internal NameScope? _scope107;

				internal NameScope? _scope108;

				internal NameScope? _scope109;

				internal NameScope? _scope110;

				internal NameScope? _scope111;

				internal NameScope? _scope112;

				internal NameScope? _scope113;

				internal NameScope? _scope114;

				internal NameScope? _scope115;

				internal NameScope? _scope116;

				internal NameScope? _scope117;

				internal NameScope? _scope118;

				internal NameScope? _scope119;

				internal NameScope? _scope120;

				internal NameScope? _scope121;

				internal NameScope? _scope122;

				internal NameScope? _scope123;

				internal NameScope? _scope124;

				internal NameScope? _scope125;

				internal NameScope? _scope126;

				internal NameScope? _scope127;

				internal NameScope? _scope128;

				internal NameScope? _scope129;

				internal NameScope? _scope130;

				internal NameScope? _scope131;

				internal NameScope? _scope132;

				internal NameScope? _scope133;

				internal NameScope? _scope134;

				internal NameScope? _scope135;

				internal NameScope? _scope136;

				internal NameScope? _scope137;

				internal NameScope? _scope138;

				internal NameScope? _scope139;

				internal NameScope? _scope140;

				internal NameScope? _scope141;

				internal NameScope? _scope142;

				internal NameScope? _scope143;

				internal NameScope? _scope144;

				internal NameScope? _scope145;

				internal NameScope? _scope146;

				internal NameScope? _scope147;

				internal NameScope? _scope148;

				internal NameScope? _scope149;

				internal NameScope? _scope150;

				internal NameScope? _scope151;

				internal NameScope? _scope152;

				internal NameScope? _scope153;

				internal NameScope? _scope154;

				internal NameScope? _scope155;

				internal NameScope? _scope156;

				internal NameScope? _scope157;

				internal NameScope? _scope158;

				internal NameScope? _scope159;

				internal NameScope? _scope160;

				internal NameScope? _scope161;

				internal NameScope? _scope162;

				internal NameScope? _scope163;

				internal object? LoadDataTemplate()
				{
					//IL_051d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0524: Expected Obj, but got Unknown
					//IL_052b: Unknown result type (might be due to invalid IL or missing references)
					//IL_0532: Expected Obj, but got Unknown
					//IL_053d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0542: Unknown result type (might be due to invalid IL or missing references)
					//IL_054d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0552: Unknown result type (might be due to invalid IL or missing references)
					//IL_0562: Unknown result type (might be due to invalid IL or missing references)
					//IL_0572: Unknown result type (might be due to invalid IL or missing references)
					//IL_0582: Unknown result type (might be due to invalid IL or missing references)
					//IL_0592: Unknown result type (might be due to invalid IL or missing references)
					//IL_05a2: Unknown result type (might be due to invalid IL or missing references)
					//IL_05b2: Unknown result type (might be due to invalid IL or missing references)
					//IL_05c2: Unknown result type (might be due to invalid IL or missing references)
					//IL_05e6: Expected Obj, but got Unknown
					//IL_05e1: Unknown result type (might be due to invalid IL or missing references)
					//IL_05eb: Expected Obj, but got Unknown
					//IL_05f0: Expected Obj, but got Unknown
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
					BindingExtension val165 = new BindingExtension();
					CategoryView_TiaoMa categoryView_TiaoMa = new CategoryView_TiaoMa();
					NameScope val166 = new NameScope();
					NameScope.SetNameScope((BindableObject)(object)categoryView_TiaoMa, (INameScope)(object)val166);
					XamlServiceProvider val167 = new XamlServiceProvider();
					Type? typeFromHandle = typeof(IXamlTypeResolver);
					XmlNamespaceResolver val168 = new XmlNamespaceResolver();
					val168.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
					val168.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
					val168.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
					val168.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
					val168.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
					val168.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
					val168.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
					val168.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
					val167.Add(typeFromHandle, (object)new XamlTypeResolver((IXmlNamespaceResolver)val168, typeof(_003CLoadDataTemplate_003E_anonXamlCDataTemplate_11).Assembly));
					BindingBase val169 = ((IMarkupExtension<BindingBase>)(object)val165).ProvideValue((IServiceProvider)val167);
					((BindableObject)categoryView_TiaoMa).SetBinding(BindableObject.BindingContextProperty, val169);
					return categoryView_TiaoMa;
				}
			}

			internal object?[]? parentValues;

			internal Tool_TiaoMa? root;

			internal NameScope? _scope0;

			internal NameScope? _scope1;

			internal NameScope? _scope2;

			internal NameScope? _scope3;

			internal NameScope? _scope4;

			internal NameScope? _scope5;

			internal NameScope? _scope6;

			internal NameScope? _scope7;

			internal NameScope? _scope8;

			internal NameScope? _scope9;

			internal NameScope? _scope10;

			internal NameScope? _scope11;

			internal NameScope? _scope12;

			internal NameScope? _scope13;

			internal NameScope? _scope14;

			internal NameScope? _scope15;

			internal NameScope? _scope16;

			internal NameScope? _scope17;

			internal NameScope? _scope18;

			internal NameScope? _scope19;

			internal NameScope? _scope20;

			internal NameScope? _scope21;

			internal NameScope? _scope22;

			internal NameScope? _scope23;

			internal NameScope? _scope24;

			internal NameScope? _scope25;

			internal NameScope? _scope26;

			internal NameScope? _scope27;

			internal NameScope? _scope28;

			internal NameScope? _scope29;

			internal NameScope? _scope30;

			internal NameScope? _scope31;

			internal NameScope? _scope32;

			internal NameScope? _scope33;

			internal NameScope? _scope34;

			internal NameScope? _scope35;

			internal NameScope? _scope36;

			internal NameScope? _scope37;

			internal NameScope? _scope38;

			internal NameScope? _scope39;

			internal NameScope? _scope40;

			internal NameScope? _scope41;

			internal NameScope? _scope42;

			internal NameScope? _scope43;

			internal NameScope? _scope44;

			internal NameScope? _scope45;

			internal NameScope? _scope46;

			internal NameScope? _scope47;

			internal NameScope? _scope48;

			internal NameScope? _scope49;

			internal NameScope? _scope50;

			internal NameScope? _scope51;

			internal NameScope? _scope52;

			internal NameScope? _scope53;

			internal NameScope? _scope54;

			internal NameScope? _scope55;

			internal NameScope? _scope56;

			internal NameScope? _scope57;

			internal NameScope? _scope58;

			internal NameScope? _scope59;

			internal NameScope? _scope60;

			internal NameScope? _scope61;

			internal NameScope? _scope62;

			internal NameScope? _scope63;

			internal NameScope? _scope64;

			internal NameScope? _scope65;

			internal NameScope? _scope66;

			internal NameScope? _scope67;

			internal NameScope? _scope68;

			internal NameScope? _scope69;

			internal NameScope? _scope70;

			internal NameScope? _scope71;

			internal NameScope? _scope72;

			internal NameScope? _scope73;

			internal NameScope? _scope74;

			internal NameScope? _scope75;

			internal NameScope? _scope76;

			internal NameScope? _scope77;

			internal NameScope? _scope78;

			internal NameScope? _scope79;

			internal NameScope? _scope80;

			internal NameScope? _scope81;

			internal NameScope? _scope82;

			internal NameScope? _scope83;

			internal NameScope? _scope84;

			internal NameScope? _scope85;

			internal NameScope? _scope86;

			internal NameScope? _scope87;

			internal NameScope? _scope88;

			internal NameScope? _scope89;

			internal NameScope? _scope90;

			internal NameScope? _scope91;

			internal NameScope? _scope92;

			internal NameScope? _scope93;

			internal NameScope? _scope94;

			internal NameScope? _scope95;

			internal NameScope? _scope96;

			internal NameScope? _scope97;

			internal NameScope? _scope98;

			internal NameScope? _scope99;

			internal NameScope? _scope100;

			internal NameScope? _scope101;

			internal NameScope? _scope102;

			internal NameScope? _scope103;

			internal NameScope? _scope104;

			internal NameScope? _scope105;

			internal NameScope? _scope106;

			internal NameScope? _scope107;

			internal NameScope? _scope108;

			internal NameScope? _scope109;

			internal NameScope? _scope110;

			internal NameScope? _scope111;

			internal NameScope? _scope112;

			internal NameScope? _scope113;

			internal NameScope? _scope114;

			internal NameScope? _scope115;

			internal NameScope? _scope116;

			internal NameScope? _scope117;

			internal NameScope? _scope118;

			internal NameScope? _scope119;

			internal NameScope? _scope120;

			internal NameScope? _scope121;

			internal NameScope? _scope122;

			internal NameScope? _scope123;

			internal NameScope? _scope124;

			internal NameScope? _scope125;

			internal NameScope? _scope126;

			internal NameScope? _scope127;

			internal NameScope? _scope128;

			internal NameScope? _scope129;

			internal NameScope? _scope130;

			internal NameScope? _scope131;

			internal NameScope? _scope132;

			internal NameScope? _scope133;

			internal NameScope? _scope134;

			internal NameScope? _scope135;

			internal NameScope? _scope136;

			internal NameScope? _scope137;

			internal NameScope? _scope138;

			internal NameScope? _scope139;

			internal NameScope? _scope140;

			internal NameScope? _scope141;

			internal NameScope? _scope142;

			internal NameScope? _scope143;

			internal NameScope? _scope144;

			internal NameScope? _scope145;

			internal NameScope? _scope146;

			internal NameScope? _scope147;

			internal NameScope? _scope148;

			internal NameScope? _scope149;

			internal NameScope? _scope150;

			internal NameScope? _scope151;

			internal NameScope? _scope152;

			internal NameScope? _scope153;

			internal object? LoadDataTemplate()
			{
				//IL_04cd: Unknown result type (might be due to invalid IL or missing references)
				//IL_04d4: Expected Obj, but got Unknown
				//IL_04d4: Unknown result type (might be due to invalid IL or missing references)
				//IL_04db: Expected Obj, but got Unknown
				//IL_04db: Unknown result type (might be due to invalid IL or missing references)
				//IL_04e2: Expected Obj, but got Unknown
				//IL_04e2: Unknown result type (might be due to invalid IL or missing references)
				//IL_04e9: Expected Obj, but got Unknown
				//IL_04e9: Unknown result type (might be due to invalid IL or missing references)
				//IL_04f0: Expected Obj, but got Unknown
				//IL_04f0: Unknown result type (might be due to invalid IL or missing references)
				//IL_04f7: Expected Obj, but got Unknown
				//IL_04f7: Unknown result type (might be due to invalid IL or missing references)
				//IL_04fe: Expected Obj, but got Unknown
				//IL_0515: Unknown result type (might be due to invalid IL or missing references)
				//IL_051a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0525: Unknown result type (might be due to invalid IL or missing references)
				//IL_052a: Unknown result type (might be due to invalid IL or missing references)
				//IL_053a: Unknown result type (might be due to invalid IL or missing references)
				//IL_054a: Unknown result type (might be due to invalid IL or missing references)
				//IL_055a: Unknown result type (might be due to invalid IL or missing references)
				//IL_056a: Unknown result type (might be due to invalid IL or missing references)
				//IL_057a: Unknown result type (might be due to invalid IL or missing references)
				//IL_058a: Unknown result type (might be due to invalid IL or missing references)
				//IL_059a: Unknown result type (might be due to invalid IL or missing references)
				//IL_05be: Expected Obj, but got Unknown
				//IL_05b9: Unknown result type (might be due to invalid IL or missing references)
				//IL_05c3: Expected Obj, but got Unknown
				//IL_05c8: Expected Obj, but got Unknown
				//IL_05e6: Unknown result type (might be due to invalid IL or missing references)
				//IL_05eb: Unknown result type (might be due to invalid IL or missing references)
				//IL_05f6: Unknown result type (might be due to invalid IL or missing references)
				//IL_05fb: Unknown result type (might be due to invalid IL or missing references)
				//IL_060b: Unknown result type (might be due to invalid IL or missing references)
				//IL_061b: Unknown result type (might be due to invalid IL or missing references)
				//IL_062b: Unknown result type (might be due to invalid IL or missing references)
				//IL_063b: Unknown result type (might be due to invalid IL or missing references)
				//IL_064b: Unknown result type (might be due to invalid IL or missing references)
				//IL_065b: Unknown result type (might be due to invalid IL or missing references)
				//IL_066b: Unknown result type (might be due to invalid IL or missing references)
				//IL_068f: Expected Obj, but got Unknown
				//IL_068a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0694: Expected Obj, but got Unknown
				//IL_0699: Expected Obj, but got Unknown
				//IL_06b7: Unknown result type (might be due to invalid IL or missing references)
				//IL_06bc: Unknown result type (might be due to invalid IL or missing references)
				//IL_06c7: Unknown result type (might be due to invalid IL or missing references)
				//IL_06cc: Unknown result type (might be due to invalid IL or missing references)
				//IL_06dc: Unknown result type (might be due to invalid IL or missing references)
				//IL_06ec: Unknown result type (might be due to invalid IL or missing references)
				//IL_06fc: Unknown result type (might be due to invalid IL or missing references)
				//IL_070c: Unknown result type (might be due to invalid IL or missing references)
				//IL_071c: Unknown result type (might be due to invalid IL or missing references)
				//IL_072c: Unknown result type (might be due to invalid IL or missing references)
				//IL_073c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0760: Expected Obj, but got Unknown
				//IL_075b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0765: Expected Obj, but got Unknown
				//IL_076a: Expected Obj, but got Unknown
				//IL_0788: Unknown result type (might be due to invalid IL or missing references)
				//IL_078d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0798: Unknown result type (might be due to invalid IL or missing references)
				//IL_079d: Unknown result type (might be due to invalid IL or missing references)
				//IL_07ad: Unknown result type (might be due to invalid IL or missing references)
				//IL_07bd: Unknown result type (might be due to invalid IL or missing references)
				//IL_07cd: Unknown result type (might be due to invalid IL or missing references)
				//IL_07dd: Unknown result type (might be due to invalid IL or missing references)
				//IL_07ed: Unknown result type (might be due to invalid IL or missing references)
				//IL_07fd: Unknown result type (might be due to invalid IL or missing references)
				//IL_080d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0831: Expected Obj, but got Unknown
				//IL_082c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0836: Expected Obj, but got Unknown
				//IL_083b: Expected Obj, but got Unknown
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
				NameScope val86 = this._scope85;
				NameScope val87 = this._scope86;
				NameScope val88 = this._scope87;
				NameScope val89 = this._scope88;
				NameScope val90 = this._scope89;
				NameScope val91 = this._scope90;
				NameScope val92 = this._scope91;
				NameScope val93 = this._scope92;
				NameScope val94 = this._scope93;
				NameScope val95 = this._scope94;
				NameScope val96 = this._scope95;
				NameScope val97 = this._scope96;
				NameScope val98 = this._scope97;
				NameScope val99 = this._scope98;
				NameScope val100 = this._scope99;
				NameScope val101 = this._scope100;
				NameScope val102 = this._scope101;
				NameScope val103 = this._scope102;
				NameScope val104 = this._scope103;
				NameScope val105 = this._scope104;
				NameScope val106 = this._scope105;
				NameScope val107 = this._scope106;
				NameScope val108 = this._scope107;
				NameScope val109 = this._scope108;
				NameScope val110 = this._scope109;
				NameScope val111 = this._scope110;
				NameScope val112 = this._scope111;
				NameScope val113 = this._scope112;
				NameScope val114 = this._scope113;
				NameScope val115 = this._scope114;
				NameScope val116 = this._scope115;
				NameScope val117 = this._scope116;
				NameScope val118 = this._scope117;
				NameScope val119 = this._scope118;
				NameScope val120 = this._scope119;
				NameScope val121 = this._scope120;
				NameScope val122 = this._scope121;
				NameScope val123 = this._scope122;
				NameScope val124 = this._scope123;
				NameScope val125 = this._scope124;
				NameScope val126 = this._scope125;
				NameScope val127 = this._scope126;
				NameScope val128 = this._scope127;
				NameScope val129 = this._scope128;
				NameScope val130 = this._scope129;
				NameScope val131 = this._scope130;
				NameScope val132 = this._scope131;
				NameScope val133 = this._scope132;
				NameScope val134 = this._scope133;
				NameScope val135 = this._scope134;
				NameScope val136 = this._scope135;
				NameScope val137 = this._scope136;
				NameScope val138 = this._scope137;
				NameScope val139 = this._scope138;
				NameScope val140 = this._scope139;
				NameScope val141 = this._scope140;
				NameScope val142 = this._scope141;
				NameScope val143 = this._scope142;
				NameScope val144 = this._scope143;
				NameScope val145 = this._scope144;
				NameScope val146 = this._scope145;
				NameScope val147 = this._scope146;
				NameScope val148 = this._scope147;
				NameScope val149 = this._scope148;
				NameScope val150 = this._scope149;
				NameScope val151 = this._scope150;
				NameScope val152 = this._scope151;
				NameScope val153 = this._scope152;
				NameScope val154 = this._scope153;
				BindingExtension val155 = new BindingExtension();
				BindingExtension val156 = new BindingExtension();
				BindingExtension val157 = new BindingExtension();
				BindingExtension val158 = new BindingExtension();
				DataTemplate val159 = new DataTemplate();
				UniformItemsLayout val160 = new UniformItemsLayout();
				NameScope val161 = new NameScope();
				NameScope.SetNameScope((BindableObject)(object)val160, (INameScope)(object)val161);
				val155.Path = "Show";
				XamlServiceProvider val162 = new XamlServiceProvider();
				Type? typeFromHandle = typeof(IXamlTypeResolver);
				XmlNamespaceResolver val163 = new XmlNamespaceResolver();
				val163.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
				val163.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
				val163.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
				val163.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
				val163.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
				val163.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
				val163.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
				val163.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
				val162.Add(typeFromHandle, (object)new XamlTypeResolver((IXmlNamespaceResolver)val163, typeof(_003CLoadDataTemplate_003E_anonXamlCDataTemplate_10).Assembly));
				BindingBase val164 = ((IMarkupExtension<BindingBase>)(object)val155).ProvideValue((IServiceProvider)val162);
				((BindableObject)val160).SetBinding(VisualElement.IsVisibleProperty, val164);
				val156.Path = "MaxColumns";
				XamlServiceProvider val165 = new XamlServiceProvider();
				Type? typeFromHandle2 = typeof(IXamlTypeResolver);
				XmlNamespaceResolver val166 = new XmlNamespaceResolver();
				val166.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
				val166.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
				val166.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
				val166.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
				val166.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
				val166.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
				val166.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
				val166.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
				val165.Add(typeFromHandle2, (object)new XamlTypeResolver((IXmlNamespaceResolver)val166, typeof(_003CLoadDataTemplate_003E_anonXamlCDataTemplate_10).Assembly));
				BindingBase val167 = ((IMarkupExtension<BindingBase>)(object)val156).ProvideValue((IServiceProvider)val165);
				((BindableObject)val160).SetBinding(UniformItemsLayout.MaxColumnsProperty, val167);
				val157.Path = "Column";
				XamlServiceProvider val168 = new XamlServiceProvider();
				Type? typeFromHandle3 = typeof(IXamlTypeResolver);
				XmlNamespaceResolver val169 = new XmlNamespaceResolver();
				val169.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
				val169.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
				val169.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
				val169.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
				val169.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
				val169.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
				val169.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
				val169.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
				val168.Add(typeFromHandle3, (object)new XamlTypeResolver((IXmlNamespaceResolver)val169, typeof(_003CLoadDataTemplate_003E_anonXamlCDataTemplate_10).Assembly));
				BindingBase val170 = ((IMarkupExtension<BindingBase>)(object)val157).ProvideValue((IServiceProvider)val168);
				((BindableObject)val160).SetBinding(Grid.ColumnProperty, val170);
				val158.Path = "Categorys";
				XamlServiceProvider val171 = new XamlServiceProvider();
				Type? typeFromHandle4 = typeof(IXamlTypeResolver);
				XmlNamespaceResolver val172 = new XmlNamespaceResolver();
				val172.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
				val172.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
				val172.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
				val172.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
				val172.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
				val172.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
				val172.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
				val172.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
				val171.Add(typeFromHandle4, (object)new XamlTypeResolver((IXmlNamespaceResolver)val172, typeof(_003CLoadDataTemplate_003E_anonXamlCDataTemplate_10).Assembly));
				BindingBase val173 = ((IMarkupExtension<BindingBase>)(object)val158).ProvideValue((IServiceProvider)val171);
				((BindableObject)val160).SetBinding(BindableLayout.ItemsSourceProperty, val173);
				NameScope? _scope0 = val;
				NameScope? _scope1 = val2;
				NameScope? _scope2 = val3;
				NameScope? _scope3 = val4;
				NameScope? _scope4 = val5;
				NameScope? _scope5 = val6;
				NameScope? _scope6 = val7;
				NameScope? _scope7 = val8;
				NameScope? _scope8 = val9;
				NameScope? _scope9 = val10;
				NameScope? _scope10 = val11;
				NameScope? _scope11 = val12;
				NameScope? _scope12 = val13;
				NameScope? _scope13 = val14;
				NameScope? _scope14 = val15;
				NameScope? _scope15 = val16;
				NameScope? _scope16 = val17;
				NameScope? _scope17 = val18;
				NameScope? _scope18 = val19;
				NameScope? _scope19 = val20;
				NameScope? _scope20 = val21;
				NameScope? _scope21 = val22;
				NameScope? _scope22 = val23;
				NameScope? _scope23 = val24;
				NameScope? _scope24 = val25;
				NameScope? _scope25 = val26;
				NameScope? _scope26 = val27;
				NameScope? _scope27 = val28;
				NameScope? _scope28 = val29;
				NameScope? _scope29 = val30;
				NameScope? _scope30 = val31;
				NameScope? _scope31 = val32;
				NameScope? _scope32 = val33;
				NameScope? _scope33 = val34;
				NameScope? _scope34 = val35;
				NameScope? _scope35 = val36;
				NameScope? _scope36 = val37;
				NameScope? _scope37 = val38;
				NameScope? _scope38 = val39;
				NameScope? _scope39 = val40;
				NameScope? _scope40 = val41;
				NameScope? _scope41 = val42;
				NameScope? _scope42 = val43;
				NameScope? _scope43 = val44;
				NameScope? _scope44 = val45;
				NameScope? _scope45 = val46;
				NameScope? _scope46 = val47;
				NameScope? _scope47 = val48;
				NameScope? _scope48 = val49;
				NameScope? _scope49 = val50;
				NameScope? _scope50 = val51;
				NameScope? _scope51 = val52;
				NameScope? _scope52 = val53;
				NameScope? _scope53 = val54;
				NameScope? _scope54 = val55;
				NameScope? _scope55 = val56;
				NameScope? _scope56 = val57;
				NameScope? _scope57 = val58;
				NameScope? _scope58 = val59;
				NameScope? _scope59 = val60;
				NameScope? _scope60 = val61;
				NameScope? _scope61 = val62;
				NameScope? _scope62 = val63;
				NameScope? _scope63 = val64;
				NameScope? _scope64 = val65;
				NameScope? _scope65 = val66;
				NameScope? _scope66 = val67;
				NameScope? _scope67 = val68;
				NameScope? _scope68 = val69;
				NameScope? _scope69 = val70;
				NameScope? _scope70 = val71;
				NameScope? _scope71 = val72;
				NameScope? _scope72 = val73;
				NameScope? _scope73 = val74;
				NameScope? _scope74 = val75;
				NameScope? _scope75 = val76;
				NameScope? _scope76 = val77;
				NameScope? _scope77 = val78;
				NameScope? _scope78 = val79;
				NameScope? _scope79 = val80;
				NameScope? _scope80 = val81;
				NameScope? _scope81 = val82;
				NameScope? _scope82 = val83;
				NameScope? _scope83 = val84;
				NameScope? _scope84 = val85;
				NameScope? _scope85 = val86;
				NameScope? _scope86 = val87;
				NameScope? _scope87 = val88;
				NameScope? _scope88 = val89;
				NameScope? _scope89 = val90;
				NameScope? _scope90 = val91;
				NameScope? _scope91 = val92;
				NameScope? _scope92 = val93;
				NameScope? _scope93 = val94;
				NameScope? _scope94 = val95;
				NameScope? _scope95 = val96;
				NameScope? _scope96 = val97;
				NameScope? _scope97 = val98;
				NameScope? _scope98 = val99;
				NameScope? _scope99 = val100;
				NameScope? _scope100 = val101;
				NameScope? _scope101 = val102;
				NameScope? _scope102 = val103;
				NameScope? _scope103 = val104;
				NameScope? _scope104 = val105;
				NameScope? _scope105 = val106;
				NameScope? _scope106 = val107;
				NameScope? _scope107 = val108;
				NameScope? _scope108 = val109;
				NameScope? _scope109 = val110;
				NameScope? _scope110 = val111;
				NameScope? _scope111 = val112;
				NameScope? _scope112 = val113;
				NameScope? _scope113 = val114;
				NameScope? _scope114 = val115;
				NameScope? _scope115 = val116;
				NameScope? _scope116 = val117;
				NameScope? _scope117 = val118;
				NameScope? _scope118 = val119;
				NameScope? _scope119 = val120;
				NameScope? _scope120 = val121;
				NameScope? _scope121 = val122;
				NameScope? _scope122 = val123;
				NameScope? _scope123 = val124;
				NameScope? _scope124 = val125;
				NameScope? _scope125 = val126;
				NameScope? _scope126 = val127;
				NameScope? _scope127 = val128;
				NameScope? _scope128 = val129;
				NameScope? _scope129 = val130;
				NameScope? _scope130 = val131;
				NameScope? _scope131 = val132;
				NameScope? _scope132 = val133;
				NameScope? _scope133 = val134;
				NameScope? _scope134 = val135;
				NameScope? _scope135 = val136;
				NameScope? _scope136 = val137;
				NameScope? _scope137 = val138;
				NameScope? _scope138 = val139;
				NameScope? _scope139 = val140;
				NameScope? _scope140 = val141;
				NameScope? _scope141 = val142;
				NameScope? _scope142 = val143;
				NameScope? _scope143 = val144;
				NameScope? _scope144 = val145;
				NameScope? _scope145 = val146;
				NameScope? _scope146 = val147;
				NameScope? _scope147 = val148;
				NameScope? _scope148 = val149;
				NameScope? _scope149 = val150;
				NameScope? _scope150 = val151;
				NameScope? _scope151 = val152;
				NameScope? _scope152 = val153;
				NameScope? _scope153 = val154;
				NameScope? _scope154 = val161;
				NameScope? _scope155 = val161;
				NameScope? _scope156 = val161;
				NameScope? _scope157 = val161;
				NameScope? _scope158 = val161;
				NameScope? _scope159 = val161;
				NameScope? _scope160 = val161;
				NameScope? _scope161 = val161;
				NameScope? _scope162 = val161;
				NameScope? _scope163 = val161;
				int length;
				object[] array = new object[(length = this.parentValues.Length) + 2];
				Array.Copy(this.parentValues, 0, array, 2, length);
				array[0] = val159;
				array[1] = val160;
				object?[]? parentValues = array;
				Tool_TiaoMa? root = this.root;
				((ElementTemplate)val159).LoadTemplate = () =>
				{
					//IL_051d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0524: Expected Obj, but got Unknown
					//IL_052b: Unknown result type (might be due to invalid IL or missing references)
					//IL_0532: Expected Obj, but got Unknown
					//IL_053d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0542: Unknown result type (might be due to invalid IL or missing references)
					//IL_054d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0552: Unknown result type (might be due to invalid IL or missing references)
					//IL_0562: Unknown result type (might be due to invalid IL or missing references)
					//IL_0572: Unknown result type (might be due to invalid IL or missing references)
					//IL_0582: Unknown result type (might be due to invalid IL or missing references)
					//IL_0592: Unknown result type (might be due to invalid IL or missing references)
					//IL_05a2: Unknown result type (might be due to invalid IL or missing references)
					//IL_05b2: Unknown result type (might be due to invalid IL or missing references)
					//IL_05c2: Unknown result type (might be due to invalid IL or missing references)
					//IL_05e6: Expected Obj, but got Unknown
					//IL_05e1: Unknown result type (might be due to invalid IL or missing references)
					//IL_05eb: Expected Obj, but got Unknown
					//IL_05f0: Expected Obj, but got Unknown
					NameScope val174 = _scope0;
					NameScope val175 = _scope1;
					NameScope val176 = _scope2;
					NameScope val177 = _scope3;
					NameScope val178 = _scope4;
					NameScope val179 = _scope5;
					NameScope val180 = _scope6;
					NameScope val181 = _scope7;
					NameScope val182 = _scope8;
					NameScope val183 = _scope9;
					NameScope val184 = _scope10;
					NameScope val185 = _scope11;
					NameScope val186 = _scope12;
					NameScope val187 = _scope13;
					NameScope val188 = _scope14;
					NameScope val189 = _scope15;
					NameScope val190 = _scope16;
					NameScope val191 = _scope17;
					NameScope val192 = _scope18;
					NameScope val193 = _scope19;
					NameScope val194 = _scope20;
					NameScope val195 = _scope21;
					NameScope val196 = _scope22;
					NameScope val197 = _scope23;
					NameScope val198 = _scope24;
					NameScope val199 = _scope25;
					NameScope val200 = _scope26;
					NameScope val201 = _scope27;
					NameScope val202 = _scope28;
					NameScope val203 = _scope29;
					NameScope val204 = _scope30;
					NameScope val205 = _scope31;
					NameScope val206 = _scope32;
					NameScope val207 = _scope33;
					NameScope val208 = _scope34;
					NameScope val209 = _scope35;
					NameScope val210 = _scope36;
					NameScope val211 = _scope37;
					NameScope val212 = _scope38;
					NameScope val213 = _scope39;
					NameScope val214 = _scope40;
					NameScope val215 = _scope41;
					NameScope val216 = _scope42;
					NameScope val217 = _scope43;
					NameScope val218 = _scope44;
					NameScope val219 = _scope45;
					NameScope val220 = _scope46;
					NameScope val221 = _scope47;
					NameScope val222 = _scope48;
					NameScope val223 = _scope49;
					NameScope val224 = _scope50;
					NameScope val225 = _scope51;
					NameScope val226 = _scope52;
					NameScope val227 = _scope53;
					NameScope val228 = _scope54;
					NameScope val229 = _scope55;
					NameScope val230 = _scope56;
					NameScope val231 = _scope57;
					NameScope val232 = _scope58;
					NameScope val233 = _scope59;
					NameScope val234 = _scope60;
					NameScope val235 = _scope61;
					NameScope val236 = _scope62;
					NameScope val237 = _scope63;
					NameScope val238 = _scope64;
					NameScope val239 = _scope65;
					NameScope val240 = _scope66;
					NameScope val241 = _scope67;
					NameScope val242 = _scope68;
					NameScope val243 = _scope69;
					NameScope val244 = _scope70;
					NameScope val245 = _scope71;
					NameScope val246 = _scope72;
					NameScope val247 = _scope73;
					NameScope val248 = _scope74;
					NameScope val249 = _scope75;
					NameScope val250 = _scope76;
					NameScope val251 = _scope77;
					NameScope val252 = _scope78;
					NameScope val253 = _scope79;
					NameScope val254 = _scope80;
					NameScope val255 = _scope81;
					NameScope val256 = _scope82;
					NameScope val257 = _scope83;
					NameScope val258 = _scope84;
					NameScope val259 = _scope85;
					NameScope val260 = _scope86;
					NameScope val261 = _scope87;
					NameScope val262 = _scope88;
					NameScope val263 = _scope89;
					NameScope val264 = _scope90;
					NameScope val265 = _scope91;
					NameScope val266 = _scope92;
					NameScope val267 = _scope93;
					NameScope val268 = _scope94;
					NameScope val269 = _scope95;
					NameScope val270 = _scope96;
					NameScope val271 = _scope97;
					NameScope val272 = _scope98;
					NameScope val273 = _scope99;
					NameScope val274 = _scope100;
					NameScope val275 = _scope101;
					NameScope val276 = _scope102;
					NameScope val277 = _scope103;
					NameScope val278 = _scope104;
					NameScope val279 = _scope105;
					NameScope val280 = _scope106;
					NameScope val281 = _scope107;
					NameScope val282 = _scope108;
					NameScope val283 = _scope109;
					NameScope val284 = _scope110;
					NameScope val285 = _scope111;
					NameScope val286 = _scope112;
					NameScope val287 = _scope113;
					NameScope val288 = _scope114;
					NameScope val289 = _scope115;
					NameScope val290 = _scope116;
					NameScope val291 = _scope117;
					NameScope val292 = _scope118;
					NameScope val293 = _scope119;
					NameScope val294 = _scope120;
					NameScope val295 = _scope121;
					NameScope val296 = _scope122;
					NameScope val297 = _scope123;
					NameScope val298 = _scope124;
					NameScope val299 = _scope125;
					NameScope val300 = _scope126;
					NameScope val301 = _scope127;
					NameScope val302 = _scope128;
					NameScope val303 = _scope129;
					NameScope val304 = _scope130;
					NameScope val305 = _scope131;
					NameScope val306 = _scope132;
					NameScope val307 = _scope133;
					NameScope val308 = _scope134;
					NameScope val309 = _scope135;
					NameScope val310 = _scope136;
					NameScope val311 = _scope137;
					NameScope val312 = _scope138;
					NameScope val313 = _scope139;
					NameScope val314 = _scope140;
					NameScope val315 = _scope141;
					NameScope val316 = _scope142;
					NameScope val317 = _scope143;
					NameScope val318 = _scope144;
					NameScope val319 = _scope145;
					NameScope val320 = _scope146;
					NameScope val321 = _scope147;
					NameScope val322 = _scope148;
					NameScope val323 = _scope149;
					NameScope val324 = _scope150;
					NameScope val325 = _scope151;
					NameScope val326 = _scope152;
					NameScope val327 = _scope153;
					NameScope val328 = _scope154;
					NameScope val329 = _scope155;
					NameScope val330 = _scope156;
					NameScope val331 = _scope157;
					NameScope val332 = _scope158;
					NameScope val333 = _scope159;
					NameScope val334 = _scope160;
					NameScope val335 = _scope161;
					NameScope val336 = _scope162;
					NameScope val337 = _scope163;
					BindingExtension val338 = new BindingExtension();
					CategoryView_TiaoMa categoryView_TiaoMa = new CategoryView_TiaoMa();
					NameScope val339 = new NameScope();
					NameScope.SetNameScope((BindableObject)(object)categoryView_TiaoMa, (INameScope)(object)val339);
					XamlServiceProvider val340 = new XamlServiceProvider();
					Type? typeFromHandle5 = typeof(IXamlTypeResolver);
					XmlNamespaceResolver val341 = new XmlNamespaceResolver();
					val341.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
					val341.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
					val341.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
					val341.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
					val341.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
					val341.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
					val341.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
					val341.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
					val340.Add(typeFromHandle5, (object)new XamlTypeResolver((IXmlNamespaceResolver)val341, typeof(_003CLoadDataTemplate_003E_anonXamlCDataTemplate_11).Assembly));
					BindingBase val342 = ((IMarkupExtension<BindingBase>)(object)val338).ProvideValue((IServiceProvider)val340);
					((BindableObject)categoryView_TiaoMa).SetBinding(BindableObject.BindingContextProperty, val342);
					return categoryView_TiaoMa;
				};
				((BindableObject)val160).SetValue(BindableLayout.ItemTemplateProperty, (object)val159);
				return val160;
			}
		}

		internal object?[]? parentValues;

		internal Tool_TiaoMa? root;

		internal NameScope? _scope0;

		internal NameScope? _scope1;

		internal NameScope? _scope2;

		internal NameScope? _scope3;

		internal NameScope? _scope4;

		internal NameScope? _scope5;

		internal NameScope? _scope6;

		internal NameScope? _scope7;

		internal NameScope? _scope8;

		internal NameScope? _scope9;

		internal NameScope? _scope10;

		internal NameScope? _scope11;

		internal NameScope? _scope12;

		internal NameScope? _scope13;

		internal NameScope? _scope14;

		internal NameScope? _scope15;

		internal NameScope? _scope16;

		internal NameScope? _scope17;

		internal NameScope? _scope18;

		internal NameScope? _scope19;

		internal NameScope? _scope20;

		internal NameScope? _scope21;

		internal NameScope? _scope22;

		internal NameScope? _scope23;

		internal NameScope? _scope24;

		internal NameScope? _scope25;

		internal NameScope? _scope26;

		internal NameScope? _scope27;

		internal NameScope? _scope28;

		internal NameScope? _scope29;

		internal NameScope? _scope30;

		internal NameScope? _scope31;

		internal NameScope? _scope32;

		internal NameScope? _scope33;

		internal NameScope? _scope34;

		internal NameScope? _scope35;

		internal NameScope? _scope36;

		internal NameScope? _scope37;

		internal NameScope? _scope38;

		internal NameScope? _scope39;

		internal NameScope? _scope40;

		internal NameScope? _scope41;

		internal NameScope? _scope42;

		internal NameScope? _scope43;

		internal NameScope? _scope44;

		internal NameScope? _scope45;

		internal NameScope? _scope46;

		internal NameScope? _scope47;

		internal NameScope? _scope48;

		internal NameScope? _scope49;

		internal NameScope? _scope50;

		internal NameScope? _scope51;

		internal NameScope? _scope52;

		internal NameScope? _scope53;

		internal NameScope? _scope54;

		internal NameScope? _scope55;

		internal NameScope? _scope56;

		internal NameScope? _scope57;

		internal NameScope? _scope58;

		internal NameScope? _scope59;

		internal NameScope? _scope60;

		internal NameScope? _scope61;

		internal NameScope? _scope62;

		internal NameScope? _scope63;

		internal NameScope? _scope64;

		internal NameScope? _scope65;

		internal NameScope? _scope66;

		internal NameScope? _scope67;

		internal NameScope? _scope68;

		internal NameScope? _scope69;

		internal NameScope? _scope70;

		internal NameScope? _scope71;

		internal NameScope? _scope72;

		internal NameScope? _scope73;

		internal NameScope? _scope74;

		internal NameScope? _scope75;

		internal NameScope? _scope76;

		internal NameScope? _scope77;

		internal NameScope? _scope78;

		internal NameScope? _scope79;

		internal NameScope? _scope80;

		internal NameScope? _scope81;

		internal NameScope? _scope82;

		internal NameScope? _scope83;

		internal NameScope? _scope84;

		internal NameScope? _scope85;

		internal NameScope? _scope86;

		internal NameScope? _scope87;

		internal NameScope? _scope88;

		internal NameScope? _scope89;

		internal NameScope? _scope90;

		internal NameScope? _scope91;

		internal NameScope? _scope92;

		internal NameScope? _scope93;

		internal NameScope? _scope94;

		internal NameScope? _scope95;

		internal NameScope? _scope96;

		internal NameScope? _scope97;

		internal NameScope? _scope98;

		internal NameScope? _scope99;

		internal NameScope? _scope100;

		internal NameScope? _scope101;

		internal NameScope? _scope102;

		internal NameScope? _scope103;

		internal NameScope? _scope104;

		internal NameScope? _scope105;

		internal NameScope? _scope106;

		internal NameScope? _scope107;

		internal NameScope? _scope108;

		internal NameScope? _scope109;

		internal NameScope? _scope110;

		internal NameScope? _scope111;

		internal NameScope? _scope112;

		internal NameScope? _scope113;

		internal NameScope? _scope114;

		internal NameScope? _scope115;

		internal NameScope? _scope116;

		internal NameScope? _scope117;

		internal NameScope? _scope118;

		internal NameScope? _scope119;

		internal NameScope? _scope120;

		internal NameScope? _scope121;

		internal NameScope? _scope122;

		internal NameScope? _scope123;

		internal NameScope? _scope124;

		internal NameScope? _scope125;

		internal NameScope? _scope126;

		internal NameScope? _scope127;

		internal NameScope? _scope128;

		internal NameScope? _scope129;

		internal NameScope? _scope130;

		internal NameScope? _scope131;

		internal NameScope? _scope132;

		internal NameScope? _scope133;

		internal NameScope? _scope134;

		internal NameScope? _scope135;

		internal NameScope? _scope136;

		internal NameScope? _scope137;

		internal NameScope? _scope138;

		internal NameScope? _scope139;

		internal NameScope? _scope140;

		internal NameScope? _scope141;

		internal NameScope? _scope142;

		internal NameScope? _scope143;

		internal NameScope? _scope144;

		internal NameScope? _scope145;

		internal NameScope? _scope146;

		internal NameScope? _scope147;

		internal object? LoadDataTemplate()
		{
			//IL_049d: Unknown result type (might be due to invalid IL or missing references)
			//IL_04a4: Expected Obj, but got Unknown
			//IL_04a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ab: Expected Obj, but got Unknown
			//IL_04ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_04b2: Expected Obj, but got Unknown
			//IL_04b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_04b9: Expected Obj, but got Unknown
			//IL_04b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_04c0: Expected Obj, but got Unknown
			//IL_04d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_04dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_04e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_04fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_050c: Unknown result type (might be due to invalid IL or missing references)
			//IL_051c: Unknown result type (might be due to invalid IL or missing references)
			//IL_052c: Unknown result type (might be due to invalid IL or missing references)
			//IL_053c: Unknown result type (might be due to invalid IL or missing references)
			//IL_054c: Unknown result type (might be due to invalid IL or missing references)
			//IL_055c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0580: Expected Obj, but got Unknown
			//IL_057b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0585: Expected Obj, but got Unknown
			//IL_058a: Expected Obj, but got Unknown
			//IL_05a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_05ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_05b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_05bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_05cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_05dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_05ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_05fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_060d: Unknown result type (might be due to invalid IL or missing references)
			//IL_061d: Unknown result type (might be due to invalid IL or missing references)
			//IL_062d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0651: Expected Obj, but got Unknown
			//IL_064c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0656: Expected Obj, but got Unknown
			//IL_065b: Expected Obj, but got Unknown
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
			NameScope val86 = this._scope85;
			NameScope val87 = this._scope86;
			NameScope val88 = this._scope87;
			NameScope val89 = this._scope88;
			NameScope val90 = this._scope89;
			NameScope val91 = this._scope90;
			NameScope val92 = this._scope91;
			NameScope val93 = this._scope92;
			NameScope val94 = this._scope93;
			NameScope val95 = this._scope94;
			NameScope val96 = this._scope95;
			NameScope val97 = this._scope96;
			NameScope val98 = this._scope97;
			NameScope val99 = this._scope98;
			NameScope val100 = this._scope99;
			NameScope val101 = this._scope100;
			NameScope val102 = this._scope101;
			NameScope val103 = this._scope102;
			NameScope val104 = this._scope103;
			NameScope val105 = this._scope104;
			NameScope val106 = this._scope105;
			NameScope val107 = this._scope106;
			NameScope val108 = this._scope107;
			NameScope val109 = this._scope108;
			NameScope val110 = this._scope109;
			NameScope val111 = this._scope110;
			NameScope val112 = this._scope111;
			NameScope val113 = this._scope112;
			NameScope val114 = this._scope113;
			NameScope val115 = this._scope114;
			NameScope val116 = this._scope115;
			NameScope val117 = this._scope116;
			NameScope val118 = this._scope117;
			NameScope val119 = this._scope118;
			NameScope val120 = this._scope119;
			NameScope val121 = this._scope120;
			NameScope val122 = this._scope121;
			NameScope val123 = this._scope122;
			NameScope val124 = this._scope123;
			NameScope val125 = this._scope124;
			NameScope val126 = this._scope125;
			NameScope val127 = this._scope126;
			NameScope val128 = this._scope127;
			NameScope val129 = this._scope128;
			NameScope val130 = this._scope129;
			NameScope val131 = this._scope130;
			NameScope val132 = this._scope131;
			NameScope val133 = this._scope132;
			NameScope val134 = this._scope133;
			NameScope val135 = this._scope134;
			NameScope val136 = this._scope135;
			NameScope val137 = this._scope136;
			NameScope val138 = this._scope137;
			NameScope val139 = this._scope138;
			NameScope val140 = this._scope139;
			NameScope val141 = this._scope140;
			NameScope val142 = this._scope141;
			NameScope val143 = this._scope142;
			NameScope val144 = this._scope143;
			NameScope val145 = this._scope144;
			NameScope val146 = this._scope145;
			NameScope val147 = this._scope146;
			NameScope val148 = this._scope147;
			BindingExtension val149 = new BindingExtension();
			BindingExtension val150 = new BindingExtension();
			DataTemplate val151 = new DataTemplate();
			Grid val152 = new Grid();
			NameScope val153 = new NameScope();
			NameScope.SetNameScope((BindableObject)(object)val152, (INameScope)(object)val153);
			val149.Path = "ColumnDefinitions";
			XamlServiceProvider val154 = new XamlServiceProvider();
			Type? typeFromHandle = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val155 = new XmlNamespaceResolver();
			val155.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val155.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val155.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
			val155.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			val155.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
			val155.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
			val155.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
			val155.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
			val154.Add(typeFromHandle, (object)new XamlTypeResolver((IXmlNamespaceResolver)val155, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_9).Assembly));
			BindingBase val156 = ((IMarkupExtension<BindingBase>)(object)val149).ProvideValue((IServiceProvider)val154);
			((BindableObject)val152).SetBinding(Grid.ColumnDefinitionsProperty, val156);
			val150.Path = "CategorySelectedInfos";
			XamlServiceProvider val157 = new XamlServiceProvider();
			Type? typeFromHandle2 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val158 = new XmlNamespaceResolver();
			val158.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val158.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val158.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
			val158.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			val158.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
			val158.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
			val158.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
			val158.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
			val157.Add(typeFromHandle2, (object)new XamlTypeResolver((IXmlNamespaceResolver)val158, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_9).Assembly));
			BindingBase val159 = ((IMarkupExtension<BindingBase>)(object)val150).ProvideValue((IServiceProvider)val157);
			((BindableObject)val152).SetBinding(BindableLayout.ItemsSourceProperty, val159);
			NameScope? _scope0 = val;
			NameScope? _scope1 = val2;
			NameScope? _scope2 = val3;
			NameScope? _scope3 = val4;
			NameScope? _scope4 = val5;
			NameScope? _scope5 = val6;
			NameScope? _scope6 = val7;
			NameScope? _scope7 = val8;
			NameScope? _scope8 = val9;
			NameScope? _scope9 = val10;
			NameScope? _scope10 = val11;
			NameScope? _scope11 = val12;
			NameScope? _scope12 = val13;
			NameScope? _scope13 = val14;
			NameScope? _scope14 = val15;
			NameScope? _scope15 = val16;
			NameScope? _scope16 = val17;
			NameScope? _scope17 = val18;
			NameScope? _scope18 = val19;
			NameScope? _scope19 = val20;
			NameScope? _scope20 = val21;
			NameScope? _scope21 = val22;
			NameScope? _scope22 = val23;
			NameScope? _scope23 = val24;
			NameScope? _scope24 = val25;
			NameScope? _scope25 = val26;
			NameScope? _scope26 = val27;
			NameScope? _scope27 = val28;
			NameScope? _scope28 = val29;
			NameScope? _scope29 = val30;
			NameScope? _scope30 = val31;
			NameScope? _scope31 = val32;
			NameScope? _scope32 = val33;
			NameScope? _scope33 = val34;
			NameScope? _scope34 = val35;
			NameScope? _scope35 = val36;
			NameScope? _scope36 = val37;
			NameScope? _scope37 = val38;
			NameScope? _scope38 = val39;
			NameScope? _scope39 = val40;
			NameScope? _scope40 = val41;
			NameScope? _scope41 = val42;
			NameScope? _scope42 = val43;
			NameScope? _scope43 = val44;
			NameScope? _scope44 = val45;
			NameScope? _scope45 = val46;
			NameScope? _scope46 = val47;
			NameScope? _scope47 = val48;
			NameScope? _scope48 = val49;
			NameScope? _scope49 = val50;
			NameScope? _scope50 = val51;
			NameScope? _scope51 = val52;
			NameScope? _scope52 = val53;
			NameScope? _scope53 = val54;
			NameScope? _scope54 = val55;
			NameScope? _scope55 = val56;
			NameScope? _scope56 = val57;
			NameScope? _scope57 = val58;
			NameScope? _scope58 = val59;
			NameScope? _scope59 = val60;
			NameScope? _scope60 = val61;
			NameScope? _scope61 = val62;
			NameScope? _scope62 = val63;
			NameScope? _scope63 = val64;
			NameScope? _scope64 = val65;
			NameScope? _scope65 = val66;
			NameScope? _scope66 = val67;
			NameScope? _scope67 = val68;
			NameScope? _scope68 = val69;
			NameScope? _scope69 = val70;
			NameScope? _scope70 = val71;
			NameScope? _scope71 = val72;
			NameScope? _scope72 = val73;
			NameScope? _scope73 = val74;
			NameScope? _scope74 = val75;
			NameScope? _scope75 = val76;
			NameScope? _scope76 = val77;
			NameScope? _scope77 = val78;
			NameScope? _scope78 = val79;
			NameScope? _scope79 = val80;
			NameScope? _scope80 = val81;
			NameScope? _scope81 = val82;
			NameScope? _scope82 = val83;
			NameScope? _scope83 = val84;
			NameScope? _scope84 = val85;
			NameScope? _scope85 = val86;
			NameScope? _scope86 = val87;
			NameScope? _scope87 = val88;
			NameScope? _scope88 = val89;
			NameScope? _scope89 = val90;
			NameScope? _scope90 = val91;
			NameScope? _scope91 = val92;
			NameScope? _scope92 = val93;
			NameScope? _scope93 = val94;
			NameScope? _scope94 = val95;
			NameScope? _scope95 = val96;
			NameScope? _scope96 = val97;
			NameScope? _scope97 = val98;
			NameScope? _scope98 = val99;
			NameScope? _scope99 = val100;
			NameScope? _scope100 = val101;
			NameScope? _scope101 = val102;
			NameScope? _scope102 = val103;
			NameScope? _scope103 = val104;
			NameScope? _scope104 = val105;
			NameScope? _scope105 = val106;
			NameScope? _scope106 = val107;
			NameScope? _scope107 = val108;
			NameScope? _scope108 = val109;
			NameScope? _scope109 = val110;
			NameScope? _scope110 = val111;
			NameScope? _scope111 = val112;
			NameScope? _scope112 = val113;
			NameScope? _scope113 = val114;
			NameScope? _scope114 = val115;
			NameScope? _scope115 = val116;
			NameScope? _scope116 = val117;
			NameScope? _scope117 = val118;
			NameScope? _scope118 = val119;
			NameScope? _scope119 = val120;
			NameScope? _scope120 = val121;
			NameScope? _scope121 = val122;
			NameScope? _scope122 = val123;
			NameScope? _scope123 = val124;
			NameScope? _scope124 = val125;
			NameScope? _scope125 = val126;
			NameScope? _scope126 = val127;
			NameScope? _scope127 = val128;
			NameScope? _scope128 = val129;
			NameScope? _scope129 = val130;
			NameScope? _scope130 = val131;
			NameScope? _scope131 = val132;
			NameScope? _scope132 = val133;
			NameScope? _scope133 = val134;
			NameScope? _scope134 = val135;
			NameScope? _scope135 = val136;
			NameScope? _scope136 = val137;
			NameScope? _scope137 = val138;
			NameScope? _scope138 = val139;
			NameScope? _scope139 = val140;
			NameScope? _scope140 = val141;
			NameScope? _scope141 = val142;
			NameScope? _scope142 = val143;
			NameScope? _scope143 = val144;
			NameScope? _scope144 = val145;
			NameScope? _scope145 = val146;
			NameScope? _scope146 = val147;
			NameScope? _scope147 = val148;
			NameScope? _scope148 = val153;
			NameScope? _scope149 = val153;
			NameScope? _scope150 = val153;
			NameScope? _scope151 = val153;
			NameScope? _scope152 = val153;
			NameScope? _scope153 = val153;
			int length;
			object[] array = new object[(length = this.parentValues.Length) + 2];
			Array.Copy(this.parentValues, 0, array, 2, length);
			array[0] = val151;
			array[1] = val152;
			object?[]? parentValues = array;
			Tool_TiaoMa? root = this.root;
			((ElementTemplate)val151).LoadTemplate = () =>
			{
				//IL_04cd: Unknown result type (might be due to invalid IL or missing references)
				//IL_04d4: Expected Obj, but got Unknown
				//IL_04d4: Unknown result type (might be due to invalid IL or missing references)
				//IL_04db: Expected Obj, but got Unknown
				//IL_04db: Unknown result type (might be due to invalid IL or missing references)
				//IL_04e2: Expected Obj, but got Unknown
				//IL_04e2: Unknown result type (might be due to invalid IL or missing references)
				//IL_04e9: Expected Obj, but got Unknown
				//IL_04e9: Unknown result type (might be due to invalid IL or missing references)
				//IL_04f0: Expected Obj, but got Unknown
				//IL_04f0: Unknown result type (might be due to invalid IL or missing references)
				//IL_04f7: Expected Obj, but got Unknown
				//IL_04f7: Unknown result type (might be due to invalid IL or missing references)
				//IL_04fe: Expected Obj, but got Unknown
				//IL_0515: Unknown result type (might be due to invalid IL or missing references)
				//IL_051a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0525: Unknown result type (might be due to invalid IL or missing references)
				//IL_052a: Unknown result type (might be due to invalid IL or missing references)
				//IL_053a: Unknown result type (might be due to invalid IL or missing references)
				//IL_054a: Unknown result type (might be due to invalid IL or missing references)
				//IL_055a: Unknown result type (might be due to invalid IL or missing references)
				//IL_056a: Unknown result type (might be due to invalid IL or missing references)
				//IL_057a: Unknown result type (might be due to invalid IL or missing references)
				//IL_058a: Unknown result type (might be due to invalid IL or missing references)
				//IL_059a: Unknown result type (might be due to invalid IL or missing references)
				//IL_05be: Expected Obj, but got Unknown
				//IL_05b9: Unknown result type (might be due to invalid IL or missing references)
				//IL_05c3: Expected Obj, but got Unknown
				//IL_05c8: Expected Obj, but got Unknown
				//IL_05e6: Unknown result type (might be due to invalid IL or missing references)
				//IL_05eb: Unknown result type (might be due to invalid IL or missing references)
				//IL_05f6: Unknown result type (might be due to invalid IL or missing references)
				//IL_05fb: Unknown result type (might be due to invalid IL or missing references)
				//IL_060b: Unknown result type (might be due to invalid IL or missing references)
				//IL_061b: Unknown result type (might be due to invalid IL or missing references)
				//IL_062b: Unknown result type (might be due to invalid IL or missing references)
				//IL_063b: Unknown result type (might be due to invalid IL or missing references)
				//IL_064b: Unknown result type (might be due to invalid IL or missing references)
				//IL_065b: Unknown result type (might be due to invalid IL or missing references)
				//IL_066b: Unknown result type (might be due to invalid IL or missing references)
				//IL_068f: Expected Obj, but got Unknown
				//IL_068a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0694: Expected Obj, but got Unknown
				//IL_0699: Expected Obj, but got Unknown
				//IL_06b7: Unknown result type (might be due to invalid IL or missing references)
				//IL_06bc: Unknown result type (might be due to invalid IL or missing references)
				//IL_06c7: Unknown result type (might be due to invalid IL or missing references)
				//IL_06cc: Unknown result type (might be due to invalid IL or missing references)
				//IL_06dc: Unknown result type (might be due to invalid IL or missing references)
				//IL_06ec: Unknown result type (might be due to invalid IL or missing references)
				//IL_06fc: Unknown result type (might be due to invalid IL or missing references)
				//IL_070c: Unknown result type (might be due to invalid IL or missing references)
				//IL_071c: Unknown result type (might be due to invalid IL or missing references)
				//IL_072c: Unknown result type (might be due to invalid IL or missing references)
				//IL_073c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0760: Expected Obj, but got Unknown
				//IL_075b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0765: Expected Obj, but got Unknown
				//IL_076a: Expected Obj, but got Unknown
				//IL_0788: Unknown result type (might be due to invalid IL or missing references)
				//IL_078d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0798: Unknown result type (might be due to invalid IL or missing references)
				//IL_079d: Unknown result type (might be due to invalid IL or missing references)
				//IL_07ad: Unknown result type (might be due to invalid IL or missing references)
				//IL_07bd: Unknown result type (might be due to invalid IL or missing references)
				//IL_07cd: Unknown result type (might be due to invalid IL or missing references)
				//IL_07dd: Unknown result type (might be due to invalid IL or missing references)
				//IL_07ed: Unknown result type (might be due to invalid IL or missing references)
				//IL_07fd: Unknown result type (might be due to invalid IL or missing references)
				//IL_080d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0831: Expected Obj, but got Unknown
				//IL_082c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0836: Expected Obj, but got Unknown
				//IL_083b: Expected Obj, but got Unknown
				NameScope val160 = _scope0;
				NameScope val161 = _scope1;
				NameScope val162 = _scope2;
				NameScope val163 = _scope3;
				NameScope val164 = _scope4;
				NameScope val165 = _scope5;
				NameScope val166 = _scope6;
				NameScope val167 = _scope7;
				NameScope val168 = _scope8;
				NameScope val169 = _scope9;
				NameScope val170 = _scope10;
				NameScope val171 = _scope11;
				NameScope val172 = _scope12;
				NameScope val173 = _scope13;
				NameScope val174 = _scope14;
				NameScope val175 = _scope15;
				NameScope val176 = _scope16;
				NameScope val177 = _scope17;
				NameScope val178 = _scope18;
				NameScope val179 = _scope19;
				NameScope val180 = _scope20;
				NameScope val181 = _scope21;
				NameScope val182 = _scope22;
				NameScope val183 = _scope23;
				NameScope val184 = _scope24;
				NameScope val185 = _scope25;
				NameScope val186 = _scope26;
				NameScope val187 = _scope27;
				NameScope val188 = _scope28;
				NameScope val189 = _scope29;
				NameScope val190 = _scope30;
				NameScope val191 = _scope31;
				NameScope val192 = _scope32;
				NameScope val193 = _scope33;
				NameScope val194 = _scope34;
				NameScope val195 = _scope35;
				NameScope val196 = _scope36;
				NameScope val197 = _scope37;
				NameScope val198 = _scope38;
				NameScope val199 = _scope39;
				NameScope val200 = _scope40;
				NameScope val201 = _scope41;
				NameScope val202 = _scope42;
				NameScope val203 = _scope43;
				NameScope val204 = _scope44;
				NameScope val205 = _scope45;
				NameScope val206 = _scope46;
				NameScope val207 = _scope47;
				NameScope val208 = _scope48;
				NameScope val209 = _scope49;
				NameScope val210 = _scope50;
				NameScope val211 = _scope51;
				NameScope val212 = _scope52;
				NameScope val213 = _scope53;
				NameScope val214 = _scope54;
				NameScope val215 = _scope55;
				NameScope val216 = _scope56;
				NameScope val217 = _scope57;
				NameScope val218 = _scope58;
				NameScope val219 = _scope59;
				NameScope val220 = _scope60;
				NameScope val221 = _scope61;
				NameScope val222 = _scope62;
				NameScope val223 = _scope63;
				NameScope val224 = _scope64;
				NameScope val225 = _scope65;
				NameScope val226 = _scope66;
				NameScope val227 = _scope67;
				NameScope val228 = _scope68;
				NameScope val229 = _scope69;
				NameScope val230 = _scope70;
				NameScope val231 = _scope71;
				NameScope val232 = _scope72;
				NameScope val233 = _scope73;
				NameScope val234 = _scope74;
				NameScope val235 = _scope75;
				NameScope val236 = _scope76;
				NameScope val237 = _scope77;
				NameScope val238 = _scope78;
				NameScope val239 = _scope79;
				NameScope val240 = _scope80;
				NameScope val241 = _scope81;
				NameScope val242 = _scope82;
				NameScope val243 = _scope83;
				NameScope val244 = _scope84;
				NameScope val245 = _scope85;
				NameScope val246 = _scope86;
				NameScope val247 = _scope87;
				NameScope val248 = _scope88;
				NameScope val249 = _scope89;
				NameScope val250 = _scope90;
				NameScope val251 = _scope91;
				NameScope val252 = _scope92;
				NameScope val253 = _scope93;
				NameScope val254 = _scope94;
				NameScope val255 = _scope95;
				NameScope val256 = _scope96;
				NameScope val257 = _scope97;
				NameScope val258 = _scope98;
				NameScope val259 = _scope99;
				NameScope val260 = _scope100;
				NameScope val261 = _scope101;
				NameScope val262 = _scope102;
				NameScope val263 = _scope103;
				NameScope val264 = _scope104;
				NameScope val265 = _scope105;
				NameScope val266 = _scope106;
				NameScope val267 = _scope107;
				NameScope val268 = _scope108;
				NameScope val269 = _scope109;
				NameScope val270 = _scope110;
				NameScope val271 = _scope111;
				NameScope val272 = _scope112;
				NameScope val273 = _scope113;
				NameScope val274 = _scope114;
				NameScope val275 = _scope115;
				NameScope val276 = _scope116;
				NameScope val277 = _scope117;
				NameScope val278 = _scope118;
				NameScope val279 = _scope119;
				NameScope val280 = _scope120;
				NameScope val281 = _scope121;
				NameScope val282 = _scope122;
				NameScope val283 = _scope123;
				NameScope val284 = _scope124;
				NameScope val285 = _scope125;
				NameScope val286 = _scope126;
				NameScope val287 = _scope127;
				NameScope val288 = _scope128;
				NameScope val289 = _scope129;
				NameScope val290 = _scope130;
				NameScope val291 = _scope131;
				NameScope val292 = _scope132;
				NameScope val293 = _scope133;
				NameScope val294 = _scope134;
				NameScope val295 = _scope135;
				NameScope val296 = _scope136;
				NameScope val297 = _scope137;
				NameScope val298 = _scope138;
				NameScope val299 = _scope139;
				NameScope val300 = _scope140;
				NameScope val301 = _scope141;
				NameScope val302 = _scope142;
				NameScope val303 = _scope143;
				NameScope val304 = _scope144;
				NameScope val305 = _scope145;
				NameScope val306 = _scope146;
				NameScope val307 = _scope147;
				NameScope val308 = _scope148;
				NameScope val309 = _scope149;
				NameScope val310 = _scope150;
				NameScope val311 = _scope151;
				NameScope val312 = _scope152;
				NameScope val313 = _scope153;
				BindingExtension val314 = new BindingExtension();
				BindingExtension val315 = new BindingExtension();
				BindingExtension val316 = new BindingExtension();
				BindingExtension val317 = new BindingExtension();
				DataTemplate val318 = new DataTemplate();
				UniformItemsLayout val319 = new UniformItemsLayout();
				NameScope val320 = new NameScope();
				NameScope.SetNameScope((BindableObject)(object)val319, (INameScope)(object)val320);
				val314.Path = "Show";
				XamlServiceProvider val321 = new XamlServiceProvider();
				Type? typeFromHandle3 = typeof(IXamlTypeResolver);
				XmlNamespaceResolver val322 = new XmlNamespaceResolver();
				val322.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
				val322.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
				val322.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
				val322.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
				val322.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
				val322.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
				val322.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
				val322.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
				val321.Add(typeFromHandle3, (object)new XamlTypeResolver((IXmlNamespaceResolver)val322, typeof(_003CLoadDataTemplate_003E_anonXamlCDataTemplate_10).Assembly));
				BindingBase val323 = ((IMarkupExtension<BindingBase>)(object)val314).ProvideValue((IServiceProvider)val321);
				((BindableObject)val319).SetBinding(VisualElement.IsVisibleProperty, val323);
				val315.Path = "MaxColumns";
				XamlServiceProvider val324 = new XamlServiceProvider();
				Type? typeFromHandle4 = typeof(IXamlTypeResolver);
				XmlNamespaceResolver val325 = new XmlNamespaceResolver();
				val325.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
				val325.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
				val325.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
				val325.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
				val325.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
				val325.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
				val325.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
				val325.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
				val324.Add(typeFromHandle4, (object)new XamlTypeResolver((IXmlNamespaceResolver)val325, typeof(_003CLoadDataTemplate_003E_anonXamlCDataTemplate_10).Assembly));
				BindingBase val326 = ((IMarkupExtension<BindingBase>)(object)val315).ProvideValue((IServiceProvider)val324);
				((BindableObject)val319).SetBinding(UniformItemsLayout.MaxColumnsProperty, val326);
				val316.Path = "Column";
				XamlServiceProvider val327 = new XamlServiceProvider();
				Type? typeFromHandle5 = typeof(IXamlTypeResolver);
				XmlNamespaceResolver val328 = new XmlNamespaceResolver();
				val328.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
				val328.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
				val328.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
				val328.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
				val328.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
				val328.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
				val328.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
				val328.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
				val327.Add(typeFromHandle5, (object)new XamlTypeResolver((IXmlNamespaceResolver)val328, typeof(_003CLoadDataTemplate_003E_anonXamlCDataTemplate_10).Assembly));
				BindingBase val329 = ((IMarkupExtension<BindingBase>)(object)val316).ProvideValue((IServiceProvider)val327);
				((BindableObject)val319).SetBinding(Grid.ColumnProperty, val329);
				val317.Path = "Categorys";
				XamlServiceProvider val330 = new XamlServiceProvider();
				Type? typeFromHandle6 = typeof(IXamlTypeResolver);
				XmlNamespaceResolver val331 = new XmlNamespaceResolver();
				val331.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
				val331.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
				val331.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
				val331.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
				val331.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
				val331.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
				val331.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
				val331.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
				val330.Add(typeFromHandle6, (object)new XamlTypeResolver((IXmlNamespaceResolver)val331, typeof(_003CLoadDataTemplate_003E_anonXamlCDataTemplate_10).Assembly));
				BindingBase val332 = ((IMarkupExtension<BindingBase>)(object)val317).ProvideValue((IServiceProvider)val330);
				((BindableObject)val319).SetBinding(BindableLayout.ItemsSourceProperty, val332);
				NameScope? _scope154 = val160;
				NameScope? _scope155 = val161;
				NameScope? _scope156 = val162;
				NameScope? _scope157 = val163;
				NameScope? _scope158 = val164;
				NameScope? _scope159 = val165;
				NameScope? _scope160 = val166;
				NameScope? _scope161 = val167;
				NameScope? _scope162 = val168;
				NameScope? _scope163 = val169;
				NameScope? _scope164 = val170;
				NameScope? _scope165 = val171;
				NameScope? _scope166 = val172;
				NameScope? _scope167 = val173;
				NameScope? _scope168 = val174;
				NameScope? _scope169 = val175;
				NameScope? _scope170 = val176;
				NameScope? _scope171 = val177;
				NameScope? _scope172 = val178;
				NameScope? _scope173 = val179;
				NameScope? _scope174 = val180;
				NameScope? _scope175 = val181;
				NameScope? _scope176 = val182;
				NameScope? _scope177 = val183;
				NameScope? _scope178 = val184;
				NameScope? _scope179 = val185;
				NameScope? _scope180 = val186;
				NameScope? _scope181 = val187;
				NameScope? _scope182 = val188;
				NameScope? _scope183 = val189;
				NameScope? _scope184 = val190;
				NameScope? _scope185 = val191;
				NameScope? _scope186 = val192;
				NameScope? _scope187 = val193;
				NameScope? _scope188 = val194;
				NameScope? _scope189 = val195;
				NameScope? _scope190 = val196;
				NameScope? _scope191 = val197;
				NameScope? _scope192 = val198;
				NameScope? _scope193 = val199;
				NameScope? _scope194 = val200;
				NameScope? _scope195 = val201;
				NameScope? _scope196 = val202;
				NameScope? _scope197 = val203;
				NameScope? _scope198 = val204;
				NameScope? _scope199 = val205;
				NameScope? _scope200 = val206;
				NameScope? _scope201 = val207;
				NameScope? _scope202 = val208;
				NameScope? _scope203 = val209;
				NameScope? _scope204 = val210;
				NameScope? _scope205 = val211;
				NameScope? _scope206 = val212;
				NameScope? _scope207 = val213;
				NameScope? _scope208 = val214;
				NameScope? _scope209 = val215;
				NameScope? _scope210 = val216;
				NameScope? _scope211 = val217;
				NameScope? _scope212 = val218;
				NameScope? _scope213 = val219;
				NameScope? _scope214 = val220;
				NameScope? _scope215 = val221;
				NameScope? _scope216 = val222;
				NameScope? _scope217 = val223;
				NameScope? _scope218 = val224;
				NameScope? _scope219 = val225;
				NameScope? _scope220 = val226;
				NameScope? _scope221 = val227;
				NameScope? _scope222 = val228;
				NameScope? _scope223 = val229;
				NameScope? _scope224 = val230;
				NameScope? _scope225 = val231;
				NameScope? _scope226 = val232;
				NameScope? _scope227 = val233;
				NameScope? _scope228 = val234;
				NameScope? _scope229 = val235;
				NameScope? _scope230 = val236;
				NameScope? _scope231 = val237;
				NameScope? _scope232 = val238;
				NameScope? _scope233 = val239;
				NameScope? _scope234 = val240;
				NameScope? _scope235 = val241;
				NameScope? _scope236 = val242;
				NameScope? _scope237 = val243;
				NameScope? _scope238 = val244;
				NameScope? _scope239 = val245;
				NameScope? _scope240 = val246;
				NameScope? _scope241 = val247;
				NameScope? _scope242 = val248;
				NameScope? _scope243 = val249;
				NameScope? _scope244 = val250;
				NameScope? _scope245 = val251;
				NameScope? _scope246 = val252;
				NameScope? _scope247 = val253;
				NameScope? _scope248 = val254;
				NameScope? _scope249 = val255;
				NameScope? _scope250 = val256;
				NameScope? _scope251 = val257;
				NameScope? _scope252 = val258;
				NameScope? _scope253 = val259;
				NameScope? _scope254 = val260;
				NameScope? _scope255 = val261;
				NameScope? _scope256 = val262;
				NameScope? _scope257 = val263;
				NameScope? _scope258 = val264;
				NameScope? _scope259 = val265;
				NameScope? _scope260 = val266;
				NameScope? _scope261 = val267;
				NameScope? _scope262 = val268;
				NameScope? _scope263 = val269;
				NameScope? _scope264 = val270;
				NameScope? _scope265 = val271;
				NameScope? _scope266 = val272;
				NameScope? _scope267 = val273;
				NameScope? _scope268 = val274;
				NameScope? _scope269 = val275;
				NameScope? _scope270 = val276;
				NameScope? _scope271 = val277;
				NameScope? _scope272 = val278;
				NameScope? _scope273 = val279;
				NameScope? _scope274 = val280;
				NameScope? _scope275 = val281;
				NameScope? _scope276 = val282;
				NameScope? _scope277 = val283;
				NameScope? _scope278 = val284;
				NameScope? _scope279 = val285;
				NameScope? _scope280 = val286;
				NameScope? _scope281 = val287;
				NameScope? _scope282 = val288;
				NameScope? _scope283 = val289;
				NameScope? _scope284 = val290;
				NameScope? _scope285 = val291;
				NameScope? _scope286 = val292;
				NameScope? _scope287 = val293;
				NameScope? _scope288 = val294;
				NameScope? _scope289 = val295;
				NameScope? _scope290 = val296;
				NameScope? _scope291 = val297;
				NameScope? _scope292 = val298;
				NameScope? _scope293 = val299;
				NameScope? _scope294 = val300;
				NameScope? _scope295 = val301;
				NameScope? _scope296 = val302;
				NameScope? _scope297 = val303;
				NameScope? _scope298 = val304;
				NameScope? _scope299 = val305;
				NameScope? _scope300 = val306;
				NameScope? _scope301 = val307;
				NameScope? _scope302 = val308;
				NameScope? _scope303 = val309;
				NameScope? _scope304 = val310;
				NameScope? _scope305 = val311;
				NameScope? _scope306 = val312;
				NameScope? _scope307 = val313;
				NameScope? _scope308 = val320;
				NameScope? _scope309 = val320;
				NameScope? _scope310 = val320;
				NameScope? _scope311 = val320;
				NameScope? _scope312 = val320;
				NameScope? _scope313 = val320;
				NameScope? _scope314 = val320;
				NameScope? _scope315 = val320;
				NameScope? _scope316 = val320;
				NameScope? _scope317 = val320;
				int length2;
				object[] array2 = new object[(length2 = parentValues.Length) + 2];
				Array.Copy(parentValues, 0, array2, 2, length2);
				array2[0] = val318;
				array2[1] = val319;
				object?[]? parentValues2 = array2;
				Tool_TiaoMa? root2 = root;
				((ElementTemplate)val318).LoadTemplate = () =>
				{
					//IL_051d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0524: Expected Obj, but got Unknown
					//IL_052b: Unknown result type (might be due to invalid IL or missing references)
					//IL_0532: Expected Obj, but got Unknown
					//IL_053d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0542: Unknown result type (might be due to invalid IL or missing references)
					//IL_054d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0552: Unknown result type (might be due to invalid IL or missing references)
					//IL_0562: Unknown result type (might be due to invalid IL or missing references)
					//IL_0572: Unknown result type (might be due to invalid IL or missing references)
					//IL_0582: Unknown result type (might be due to invalid IL or missing references)
					//IL_0592: Unknown result type (might be due to invalid IL or missing references)
					//IL_05a2: Unknown result type (might be due to invalid IL or missing references)
					//IL_05b2: Unknown result type (might be due to invalid IL or missing references)
					//IL_05c2: Unknown result type (might be due to invalid IL or missing references)
					//IL_05e6: Expected Obj, but got Unknown
					//IL_05e1: Unknown result type (might be due to invalid IL or missing references)
					//IL_05eb: Expected Obj, but got Unknown
					//IL_05f0: Expected Obj, but got Unknown
					NameScope val333 = _scope154;
					NameScope val334 = _scope155;
					NameScope val335 = _scope156;
					NameScope val336 = _scope157;
					NameScope val337 = _scope158;
					NameScope val338 = _scope159;
					NameScope val339 = _scope160;
					NameScope val340 = _scope161;
					NameScope val341 = _scope162;
					NameScope val342 = _scope163;
					NameScope val343 = _scope164;
					NameScope val344 = _scope165;
					NameScope val345 = _scope166;
					NameScope val346 = _scope167;
					NameScope val347 = _scope168;
					NameScope val348 = _scope169;
					NameScope val349 = _scope170;
					NameScope val350 = _scope171;
					NameScope val351 = _scope172;
					NameScope val352 = _scope173;
					NameScope val353 = _scope174;
					NameScope val354 = _scope175;
					NameScope val355 = _scope176;
					NameScope val356 = _scope177;
					NameScope val357 = _scope178;
					NameScope val358 = _scope179;
					NameScope val359 = _scope180;
					NameScope val360 = _scope181;
					NameScope val361 = _scope182;
					NameScope val362 = _scope183;
					NameScope val363 = _scope184;
					NameScope val364 = _scope185;
					NameScope val365 = _scope186;
					NameScope val366 = _scope187;
					NameScope val367 = _scope188;
					NameScope val368 = _scope189;
					NameScope val369 = _scope190;
					NameScope val370 = _scope191;
					NameScope val371 = _scope192;
					NameScope val372 = _scope193;
					NameScope val373 = _scope194;
					NameScope val374 = _scope195;
					NameScope val375 = _scope196;
					NameScope val376 = _scope197;
					NameScope val377 = _scope198;
					NameScope val378 = _scope199;
					NameScope val379 = _scope200;
					NameScope val380 = _scope201;
					NameScope val381 = _scope202;
					NameScope val382 = _scope203;
					NameScope val383 = _scope204;
					NameScope val384 = _scope205;
					NameScope val385 = _scope206;
					NameScope val386 = _scope207;
					NameScope val387 = _scope208;
					NameScope val388 = _scope209;
					NameScope val389 = _scope210;
					NameScope val390 = _scope211;
					NameScope val391 = _scope212;
					NameScope val392 = _scope213;
					NameScope val393 = _scope214;
					NameScope val394 = _scope215;
					NameScope val395 = _scope216;
					NameScope val396 = _scope217;
					NameScope val397 = _scope218;
					NameScope val398 = _scope219;
					NameScope val399 = _scope220;
					NameScope val400 = _scope221;
					NameScope val401 = _scope222;
					NameScope val402 = _scope223;
					NameScope val403 = _scope224;
					NameScope val404 = _scope225;
					NameScope val405 = _scope226;
					NameScope val406 = _scope227;
					NameScope val407 = _scope228;
					NameScope val408 = _scope229;
					NameScope val409 = _scope230;
					NameScope val410 = _scope231;
					NameScope val411 = _scope232;
					NameScope val412 = _scope233;
					NameScope val413 = _scope234;
					NameScope val414 = _scope235;
					NameScope val415 = _scope236;
					NameScope val416 = _scope237;
					NameScope val417 = _scope238;
					NameScope val418 = _scope239;
					NameScope val419 = _scope240;
					NameScope val420 = _scope241;
					NameScope val421 = _scope242;
					NameScope val422 = _scope243;
					NameScope val423 = _scope244;
					NameScope val424 = _scope245;
					NameScope val425 = _scope246;
					NameScope val426 = _scope247;
					NameScope val427 = _scope248;
					NameScope val428 = _scope249;
					NameScope val429 = _scope250;
					NameScope val430 = _scope251;
					NameScope val431 = _scope252;
					NameScope val432 = _scope253;
					NameScope val433 = _scope254;
					NameScope val434 = _scope255;
					NameScope val435 = _scope256;
					NameScope val436 = _scope257;
					NameScope val437 = _scope258;
					NameScope val438 = _scope259;
					NameScope val439 = _scope260;
					NameScope val440 = _scope261;
					NameScope val441 = _scope262;
					NameScope val442 = _scope263;
					NameScope val443 = _scope264;
					NameScope val444 = _scope265;
					NameScope val445 = _scope266;
					NameScope val446 = _scope267;
					NameScope val447 = _scope268;
					NameScope val448 = _scope269;
					NameScope val449 = _scope270;
					NameScope val450 = _scope271;
					NameScope val451 = _scope272;
					NameScope val452 = _scope273;
					NameScope val453 = _scope274;
					NameScope val454 = _scope275;
					NameScope val455 = _scope276;
					NameScope val456 = _scope277;
					NameScope val457 = _scope278;
					NameScope val458 = _scope279;
					NameScope val459 = _scope280;
					NameScope val460 = _scope281;
					NameScope val461 = _scope282;
					NameScope val462 = _scope283;
					NameScope val463 = _scope284;
					NameScope val464 = _scope285;
					NameScope val465 = _scope286;
					NameScope val466 = _scope287;
					NameScope val467 = _scope288;
					NameScope val468 = _scope289;
					NameScope val469 = _scope290;
					NameScope val470 = _scope291;
					NameScope val471 = _scope292;
					NameScope val472 = _scope293;
					NameScope val473 = _scope294;
					NameScope val474 = _scope295;
					NameScope val475 = _scope296;
					NameScope val476 = _scope297;
					NameScope val477 = _scope298;
					NameScope val478 = _scope299;
					NameScope val479 = _scope300;
					NameScope val480 = _scope301;
					NameScope val481 = _scope302;
					NameScope val482 = _scope303;
					NameScope val483 = _scope304;
					NameScope val484 = _scope305;
					NameScope val485 = _scope306;
					NameScope val486 = _scope307;
					NameScope val487 = _scope308;
					NameScope val488 = _scope309;
					NameScope val489 = _scope310;
					NameScope val490 = _scope311;
					NameScope val491 = _scope312;
					NameScope val492 = _scope313;
					NameScope val493 = _scope314;
					NameScope val494 = _scope315;
					NameScope val495 = _scope316;
					NameScope val496 = _scope317;
					BindingExtension val497 = new BindingExtension();
					CategoryView_TiaoMa categoryView_TiaoMa = new CategoryView_TiaoMa();
					NameScope val498 = new NameScope();
					NameScope.SetNameScope((BindableObject)(object)categoryView_TiaoMa, (INameScope)(object)val498);
					XamlServiceProvider val499 = new XamlServiceProvider();
					Type? typeFromHandle7 = typeof(IXamlTypeResolver);
					XmlNamespaceResolver val500 = new XmlNamespaceResolver();
					val500.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
					val500.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
					val500.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
					val500.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
					val500.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
					val500.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
					val500.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
					val500.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
					val499.Add(typeFromHandle7, (object)new XamlTypeResolver((IXmlNamespaceResolver)val500, typeof(_003CLoadDataTemplate_003E_anonXamlCDataTemplate_10._003CLoadDataTemplate_003E_anonXamlCDataTemplate_11).Assembly));
					BindingBase val501 = ((IMarkupExtension<BindingBase>)(object)val497).ProvideValue((IServiceProvider)val499);
					((BindableObject)categoryView_TiaoMa).SetBinding(BindableObject.BindingContextProperty, val501);
					return categoryView_TiaoMa;
				};
				((BindableObject)val319).SetValue(BindableLayout.ItemTemplateProperty, (object)val318);
				return val319;
			};
			((BindableObject)val152).SetValue(BindableLayout.ItemTemplateProperty, (object)val151);
			return val152;
		}
	}

	public static readonly BindableProperty ShowMoreProperty = BindableProperty.Create("ShowMore", typeof(bool), typeof(Tool_TiaoMa), (object)false, (BindingMode)1);

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ContentView me;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private KillCodeModeControlView myKillCodeModeControlView;

	// 属性按钮组那个 CollectionView：给它算固定高度，避免被压成 0 高整块消失
	private CollectionView categoryListView;

	public bool ShowMore
	{
		get
		{
			return (bool)GetValue(ShowMoreProperty);
		}
		set
		{
			SetValue(ShowMoreProperty, (object)value);
		}
	}

	public ICommand? ShowOrHideKillCodeCommand
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Expected Obj, but got Unknown
			return (ICommand?)new Command((Action)(() =>
			{
				TiaoMaModeController.Instance.ShowKillCode = !TiaoMaModeController.Instance.ShowKillCode;
			}));
		}
	}

	public ICommand? ShowMoreCommand
	{
		get
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected Obj, but got Unknown
			return (ICommand?)new Command((Action)(() =>
			{
				ShowMore = !ShowMore;
			}));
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

	public ICommand? InverseCommand
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Expected Obj, but got Unknown
			return (ICommand?)new Command((Action)(() =>
			{
				TiaoMaModeController.Instance.InverseCategory();
			}));
		}
	}

	public ICommand? CopyBallsCommand
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Expected Obj, but got Unknown
			return (ICommand?)new Command((Action)(async () =>
			{
				try
				{
					string copyStr = BallManager.Instance.CreateBallToCopyString();
					if (MainThread.IsMainThread)
					{
						await Clipboard.Default.SetTextAsync(copyStr);
					}
					else
					{
						MainThread.BeginInvokeOnMainThread((Action)(async () =>
						{
							await Clipboard.Default.SetTextAsync(copyStr);
						}));
					}
					await ((IAlert)Toast.Make("复制成功", (ToastDuration)0, 14.0)).Show(default(CancellationToken));
				}
				catch (Exception ex)
				{
					await ((IAlert)Toast.Make("复制失败->" + ex.Message, (ToastDuration)0, 14.0)).Show(default(CancellationToken));
				}
			}));
		}
	}

	public Tool_TiaoMa()
	{
		InitializeComponent();
	}

	public void ReloadFroToolMode()
	{
		ToolModeEnum toolMode = ToolModeEnum.挑码;
		MyGlobalData.Instance.ResetForToolMode(toolMode);
		BallManager.Instance.ResetForToolMode(toolMode);
		TiaoMaModeController.Instance.TmSelecteMode = TiaoMaSelectModeEnum.正常;
	}

	private void me_Loaded(object sender, EventArgs e)
	{
		RefreshCategoryListHeight();
		((System.ComponentModel.INotifyPropertyChanged)SettingOption.Instance).PropertyChanged += ToolTiaoMa_PropertyChanged;
	}

	private void ToolTiaoMa_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "NumMode")
		{
			MainThread.BeginInvokeOnMainThread(RefreshCategoryListHeight);
		}
	}

	private void RefreshCategoryListHeight()
	{
		if (categoryListView != null)
		{
			categoryListView.HeightRequest = ComputeCategoryListHeight();
		}
	}

	/// <summary>
	/// 属性按钮组的高度：按分组数据算「每组的行数 × 单行高(31)」。
	/// 每组是若干子列（UniformItemsLayout），组高取子列里最多的行数。
	/// 这样属性区永远有确定高度，不会被页面压成 0。
	/// </summary>
	private double ComputeCategoryListHeight()
	{
		double rowHeight = 31.0;
		double total = 0.0;
		try
		{
			CategoryLayoutGroupItem[] groups = TmToolSetting.Instance.CategoryLayoutGroupItems;
			if (groups != null)
			{
				foreach (CategoryLayoutGroupItem group in groups)
				{
					if (group == null || group.CategorySelectedInfos == null)
					{
						continue;
					}
					int rows = 0;
					foreach (CategoryLayoutItem item in group.CategorySelectedInfos)
					{
						if (item == null || !item.Show)
						{
							continue;
						}
						int columns = item.MaxColumns < 1 ? 1 : item.MaxColumns;
						int count = item.Categorys == null ? 0 : item.Categorys.Count;
						int need = (count + columns - 1) / columns;
						if (need > rows)
						{
							rows = need;
						}
					}
					total += rows * rowHeight;
				}
			}
		}
		catch
		{
			total = 0.0;
		}
		if (total < rowHeight)
		{
			// 取不到数据时的保守兜底：挑码 49 码的 15 行
			total = 15.0 * rowHeight;
		}
		return total;
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("me")]
	[MemberNotNull("myKillCodeModeControlView")]
	private void InitializeComponent()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected Obj, but got Unknown
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected Obj, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected Obj, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected Obj, but got Unknown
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
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Expected Obj, but got Unknown
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Expected Obj, but got Unknown
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Expected Obj, but got Unknown
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Expected Obj, but got Unknown
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Expected Obj, but got Unknown
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Expected Obj, but got Unknown
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Expected Obj, but got Unknown
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Expected Obj, but got Unknown
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Expected Obj, but got Unknown
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Expected Obj, but got Unknown
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Expected Obj, but got Unknown
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Expected Obj, but got Unknown
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Expected Obj, but got Unknown
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_0279: Expected Obj, but got Unknown
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_0286: Expected Obj, but got Unknown
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_0290: Expected Obj, but got Unknown
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02da: Unknown result type (might be due to invalid IL or missing references)
		//IL_02df: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e2: Expected Obj, but got Unknown
		//IL_02e7: Expected Obj, but got Unknown
		//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0310: Expected Obj, but got Unknown
		//IL_0363: Unknown result type (might be due to invalid IL or missing references)
		//IL_0368: Unknown result type (might be due to invalid IL or missing references)
		//IL_036e: Expected Obj, but got Unknown
		//IL_0370: Unknown result type (might be due to invalid IL or missing references)
		//IL_0375: Unknown result type (might be due to invalid IL or missing references)
		//IL_037b: Expected Obj, but got Unknown
		//IL_037d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0382: Unknown result type (might be due to invalid IL or missing references)
		//IL_0388: Expected Obj, but got Unknown
		//IL_038a: Unknown result type (might be due to invalid IL or missing references)
		//IL_038f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0395: Expected Obj, but got Unknown
		//IL_0397: Unknown result type (might be due to invalid IL or missing references)
		//IL_039c: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a2: Expected Obj, but got Unknown
		//IL_03a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ac: Expected Obj, but got Unknown
		//IL_03e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_043f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0462: Unknown result type (might be due to invalid IL or missing references)
		//IL_0492: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_056f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0574: Unknown result type (might be due to invalid IL or missing references)
		//IL_057f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0584: Unknown result type (might be due to invalid IL or missing references)
		//IL_0594: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0618: Expected Obj, but got Unknown
		//IL_0613: Unknown result type (might be due to invalid IL or missing references)
		//IL_061d: Expected Obj, but got Unknown
		//IL_0622: Expected Obj, but got Unknown
		//IL_0756: Unknown result type (might be due to invalid IL or missing references)
		//IL_075b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0766: Unknown result type (might be due to invalid IL or missing references)
		//IL_076b: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f8: Expected Obj, but got Unknown
		//IL_07fd: Expected Obj, but got Unknown
		//IL_07fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_080f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0821: Unknown result type (might be due to invalid IL or missing references)
		//IL_0830: Unknown result type (might be due to invalid IL or missing references)
		//IL_083a: Expected Obj, but got Unknown
		//IL_0835: Unknown result type (might be due to invalid IL or missing references)
		//IL_083f: Expected Obj, but got Unknown
		//IL_0844: Expected Obj, but got Unknown
		//IL_0866: Unknown result type (might be due to invalid IL or missing references)
		//IL_086b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0876: Unknown result type (might be due to invalid IL or missing references)
		//IL_087b: Unknown result type (might be due to invalid IL or missing references)
		//IL_088b: Unknown result type (might be due to invalid IL or missing references)
		//IL_089b: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_08bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_08cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_08db: Unknown result type (might be due to invalid IL or missing references)
		//IL_08eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_090f: Expected Obj, but got Unknown
		//IL_090a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0914: Expected Obj, but got Unknown
		//IL_0919: Expected Obj, but got Unknown
		//IL_0930: Unknown result type (might be due to invalid IL or missing references)
		//IL_094f: Unknown result type (might be due to invalid IL or missing references)
		//IL_096c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0971: Unknown result type (might be due to invalid IL or missing references)
		//IL_097c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0981: Unknown result type (might be due to invalid IL or missing references)
		//IL_0991: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a15: Expected Obj, but got Unknown
		//IL_0a10: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a1a: Expected Obj, but got Unknown
		//IL_0a1f: Expected Obj, but got Unknown
		//IL_0ac6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b13: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b18: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b23: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b28: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b38: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b48: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b58: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b68: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b78: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b88: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b98: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bbc: Expected Obj, but got Unknown
		//IL_0bb7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bc1: Expected Obj, but got Unknown
		//IL_0bc6: Expected Obj, but got Unknown
		//IL_0c6d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c9d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cbf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ccf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cdf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d0f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d1f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d2f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d3f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d63: Expected Obj, but got Unknown
		//IL_0d5e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d68: Expected Obj, but got Unknown
		//IL_0d6d: Expected Obj, but got Unknown
		//IL_0da6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0db0: Expected Obj, but got Unknown
		//IL_0dab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0db5: Expected Obj, but got Unknown
		//IL_0e2d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e5d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e78: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e7d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e88: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e8d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f12: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f17: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f1a: Expected Obj, but got Unknown
		//IL_0f1f: Expected Obj, but got Unknown
		//IL_0f1f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f31: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f43: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f52: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f5c: Expected Obj, but got Unknown
		//IL_0f57: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f61: Expected Obj, but got Unknown
		//IL_0f66: Expected Obj, but got Unknown
		//IL_0f7f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f84: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f8f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f94: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fa4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fb4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fc4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fd4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fe4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ff4: Unknown result type (might be due to invalid IL or missing references)
		//IL_1004: Unknown result type (might be due to invalid IL or missing references)
		//IL_1028: Expected Obj, but got Unknown
		//IL_1023: Unknown result type (might be due to invalid IL or missing references)
		//IL_102d: Expected Obj, but got Unknown
		//IL_1032: Expected Obj, but got Unknown
		//IL_1050: Unknown result type (might be due to invalid IL or missing references)
		//IL_1055: Unknown result type (might be due to invalid IL or missing references)
		//IL_1060: Unknown result type (might be due to invalid IL or missing references)
		//IL_1065: Unknown result type (might be due to invalid IL or missing references)
		//IL_1075: Unknown result type (might be due to invalid IL or missing references)
		//IL_1085: Unknown result type (might be due to invalid IL or missing references)
		//IL_1095: Unknown result type (might be due to invalid IL or missing references)
		//IL_10a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_10b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_10c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_10d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_10f9: Expected Obj, but got Unknown
		//IL_10f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_10fe: Expected Obj, but got Unknown
		//IL_1103: Expected Obj, but got Unknown
		//IL_1164: Unknown result type (might be due to invalid IL or missing references)
		//IL_119e: Unknown result type (might be due to invalid IL or missing references)
		//IL_11bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_11c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_11cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_11d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_11e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_11f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1200: Unknown result type (might be due to invalid IL or missing references)
		//IL_1210: Unknown result type (might be due to invalid IL or missing references)
		//IL_1220: Unknown result type (might be due to invalid IL or missing references)
		//IL_1230: Unknown result type (might be due to invalid IL or missing references)
		//IL_1240: Unknown result type (might be due to invalid IL or missing references)
		//IL_1264: Expected Obj, but got Unknown
		//IL_125f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1269: Expected Obj, but got Unknown
		//IL_126e: Expected Obj, but got Unknown
		//IL_130f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1351: Unknown result type (might be due to invalid IL or missing references)
		//IL_136e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1373: Unknown result type (might be due to invalid IL or missing references)
		//IL_137e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1383: Unknown result type (might be due to invalid IL or missing references)
		//IL_1393: Unknown result type (might be due to invalid IL or missing references)
		//IL_13a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_13b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_13c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_13d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_13e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_13f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_1417: Expected Obj, but got Unknown
		//IL_1412: Unknown result type (might be due to invalid IL or missing references)
		//IL_141c: Expected Obj, but got Unknown
		//IL_1421: Expected Obj, but got Unknown
		//IL_14b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_14f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1515: Unknown result type (might be due to invalid IL or missing references)
		//IL_151a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1525: Unknown result type (might be due to invalid IL or missing references)
		//IL_152a: Unknown result type (might be due to invalid IL or missing references)
		//IL_153a: Unknown result type (might be due to invalid IL or missing references)
		//IL_154a: Unknown result type (might be due to invalid IL or missing references)
		//IL_155a: Unknown result type (might be due to invalid IL or missing references)
		//IL_156a: Unknown result type (might be due to invalid IL or missing references)
		//IL_157a: Unknown result type (might be due to invalid IL or missing references)
		//IL_158a: Unknown result type (might be due to invalid IL or missing references)
		//IL_159a: Unknown result type (might be due to invalid IL or missing references)
		//IL_15be: Expected Obj, but got Unknown
		//IL_15b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_15c3: Expected Obj, but got Unknown
		//IL_15c8: Expected Obj, but got Unknown
		//IL_162b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1630: Unknown result type (might be due to invalid IL or missing references)
		//IL_163b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1640: Unknown result type (might be due to invalid IL or missing references)
		//IL_1650: Unknown result type (might be due to invalid IL or missing references)
		//IL_1660: Unknown result type (might be due to invalid IL or missing references)
		//IL_1670: Unknown result type (might be due to invalid IL or missing references)
		//IL_1680: Unknown result type (might be due to invalid IL or missing references)
		//IL_1690: Unknown result type (might be due to invalid IL or missing references)
		//IL_16a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_16b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_16d4: Expected Obj, but got Unknown
		//IL_16cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_16d9: Expected Obj, but got Unknown
		//IL_16de: Expected Obj, but got Unknown
		//IL_16fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_1759: Unknown result type (might be due to invalid IL or missing references)
		//IL_1793: Unknown result type (might be due to invalid IL or missing references)
		//IL_17b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_17be: Unknown result type (might be due to invalid IL or missing references)
		//IL_17c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_17ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_17de: Unknown result type (might be due to invalid IL or missing references)
		//IL_17ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_17fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_180e: Unknown result type (might be due to invalid IL or missing references)
		//IL_181e: Unknown result type (might be due to invalid IL or missing references)
		//IL_182e: Unknown result type (might be due to invalid IL or missing references)
		//IL_183e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1862: Expected Obj, but got Unknown
		//IL_185d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1867: Expected Obj, but got Unknown
		//IL_186c: Expected Obj, but got Unknown
		ReferenceExtension val = new ReferenceExtension();
		TopZodiacButtonGroup_TiaoMa_View topZodiacButtonGroup_TiaoMa_View = new TopZodiacButtonGroup_TiaoMa_View();
		BallListBox_TiaoMa_View ballListBox_TiaoMa_View = new BallListBox_TiaoMa_View();
		Label val2 = new Label();
		BallManager instance = BallManager.Instance;
		BindingExtension val3 = new BindingExtension();
		Label val4 = new Label();
		HorizontalStackLayout val5 = new HorizontalStackLayout();
		StaticResourceExtension val6 = new StaticResourceExtension();
		TiaoMaModeController instance2 = TiaoMaModeController.Instance;
		BindingExtension val7 = new BindingExtension();
		BindingExtension val8 = new BindingExtension();
		SfButton val9 = new SfButton();
		BindingExtension val10 = new BindingExtension();
		SfButton val11 = new SfButton();
		BindingExtension val12 = new BindingExtension();
		SfButton val13 = new SfButton();
		StaticResourceExtension val14 = new StaticResourceExtension();
		BindingExtension val15 = new BindingExtension();
		BindingExtension val16 = new BindingExtension();
		SfButton val17 = new SfButton();
		HorizontalStackLayout val18 = new HorizontalStackLayout();
		HorizontalStackLayout val19 = new HorizontalStackLayout();
		Grid val20 = new Grid();
		BindingExtension val21 = new BindingExtension();
		BindingExtension val22 = new BindingExtension();
		SfButton val23 = new SfButton();
		BindingExtension val24 = new BindingExtension();
		SfButton val25 = new SfButton();
		HorizontalStackLayout val26 = new HorizontalStackLayout();
		Grid val27 = new Grid();
		TiaoMaModeController instance3 = TiaoMaModeController.Instance;
		BindingExtension val28 = new BindingExtension();
		KillCodeModeControlView killCodeModeControlView = new KillCodeModeControlView();
		Grid val29 = new Grid();
		Grid val30 = new Grid();
		TmToolSetting instance4 = TmToolSetting.Instance;
		BindingExtension val31 = new BindingExtension();
		DataTemplate val32 = new DataTemplate();
		CollectionView val33 = new CollectionView();
		Grid val34 = new Grid();
		Tool_TiaoMa tool_TiaoMa;
		NameScope val35 = (NameScope)(((object)NameScope.GetNameScope((BindableObject)(object)(tool_TiaoMa = this))) ?? ((object)new NameScope()));
		NameScope.SetNameScope((BindableObject)(object)tool_TiaoMa, (INameScope)(object)val35);
		((INameScope)val35).RegisterName("me", (object)tool_TiaoMa);
		if (((Element)tool_TiaoMa).StyleId == null)
		{
			((Element)tool_TiaoMa).StyleId = "me";
		}
		((Element)val34).transientNamescope = (INameScope)(object)val35;
		((Element)val30).transientNamescope = (INameScope)(object)val35;
		((Element)topZodiacButtonGroup_TiaoMa_View).transientNamescope = (INameScope)(object)val35;
		((Element)val20).transientNamescope = (INameScope)(object)val35;
		((Element)ballListBox_TiaoMa_View).transientNamescope = (INameScope)(object)val35;
		((Element)val19).transientNamescope = (INameScope)(object)val35;
		((Element)val5).transientNamescope = (INameScope)(object)val35;
		((Element)val2).transientNamescope = (INameScope)(object)val35;
		((Element)val4).transientNamescope = (INameScope)(object)val35;
		((Element)val18).transientNamescope = (INameScope)(object)val35;
		((Element)val9).transientNamescope = (INameScope)(object)val35;
		((Element)val11).transientNamescope = (INameScope)(object)val35;
		((Element)val13).transientNamescope = (INameScope)(object)val35;
		((Element)val17).transientNamescope = (INameScope)(object)val35;
		((Element)val27).transientNamescope = (INameScope)(object)val35;
		((Element)val26).transientNamescope = (INameScope)(object)val35;
		((Element)val23).transientNamescope = (INameScope)(object)val35;
		((Element)val25).transientNamescope = (INameScope)(object)val35;
		((Element)val29).transientNamescope = (INameScope)(object)val35;
		((Element)killCodeModeControlView).transientNamescope = (INameScope)(object)val35;
		((INameScope)val35).RegisterName("myKillCodeModeControlView", (object)killCodeModeControlView);
		if (((Element)killCodeModeControlView).StyleId == null)
		{
			((Element)killCodeModeControlView).StyleId = "myKillCodeModeControlView";
		}
		((Element)val33).transientNamescope = (INameScope)(object)val35;
		me = (ContentView)(object)tool_TiaoMa;
		myKillCodeModeControlView = killCodeModeControlView;
		((VisualElement)tool_TiaoMa).Loaded += tool_TiaoMa.me_Loaded;
		((BindableObject)val34).SetValue(Grid.RowDefinitionsProperty, (object)new RowDefinitionCollection(new RowDefinition[2]
		{
			new RowDefinition(GridLength.Auto),
			new RowDefinition(GridLength.Auto)
		}));
		val.Name = "me";
		XamlServiceProvider val36 = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 2];
		array[0] = val34;
		array[1] = tool_TiaoMa;
		SimpleValueTargetProvider val37 = new SimpleValueTargetProvider(array, (object)BindableObject.BindingContextProperty, (INameScope[])(object)new NameScope[3] { val35, val35, val35 }, (object)tool_TiaoMa);
		object obj = (object)val37;
		val36.Add(typeFromHandle, (object)val37);
		val36.Add(typeof(IReferenceProvider), obj);
		val36.Add(typeof(IRootObjectProvider), obj);
		object obj2 = ((IMarkupExtension)val).ProvideValue((IServiceProvider)val36);
		((BindableObject)val34).SetValue(BindableObject.BindingContextProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? obj2 : obj2);
		((BindableObject)val30).SetValue(Grid.RowProperty, (object)0);
		((BindableObject)val30).SetValue(Grid.RowDefinitionsProperty, (object)new RowDefinitionCollection(new RowDefinition[5]
		{
			new RowDefinition(GridLength.Auto),
			new RowDefinition(GridLength.Auto),
			new RowDefinition(GridLength.Auto),
			new RowDefinition(GridLength.Auto),
			new RowDefinition(GridLength.Auto)
		}));
		((BindableObject)topZodiacButtonGroup_TiaoMa_View).SetValue(Grid.RowProperty, (object)0);
		((BindableObject)topZodiacButtonGroup_TiaoMa_View).SetValue(View.MarginProperty, (object)new Thickness(10.0, 0.0, 10.0, 2.0));
		((Layout)val30).Children.Add((IView)(object)topZodiacButtonGroup_TiaoMa_View);
		((BindableObject)val20).SetValue(Grid.RowProperty, (object)1);
		((BindableObject)ballListBox_TiaoMa_View).SetValue(View.MarginProperty, (object)new Thickness(10.0, 0.0, 10.0, 0.0));
		((Layout)val20).Children.Add((IView)(object)ballListBox_TiaoMa_View);
		((BindableObject)val19).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.End);
		((BindableObject)val19).SetValue(StackBase.SpacingProperty, (object)10.0);
		((BindableObject)val19).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.End);
		((BindableObject)val19).SetValue(View.MarginProperty, (object)new Thickness(0.0, 0.0, 10.0, 0.0));
		((BindableObject)val5).SetValue(StackBase.SpacingProperty, (object)4.0);
		((BindableObject)val2).SetValue(Label.TextProperty, (object)"剩余");
		((BindableObject)val2).SetValue(Label.TextColorProperty, (object)Colors.White);
		((BindableObject)val2).SetValue(Label.FontSizeProperty, (object)12.0);
		((BindableObject)val2).SetValue(Label.VerticalTextAlignmentProperty, (object)(TextAlignment)1);
		((Layout)val5).Children.Add((IView)(object)val2);
		val3.Source = instance;
		val3.StringFormat = "{0}码";
		val3.Path = "SelectedBallNum";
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
		val39.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
		val38.Add(typeFromHandle2, (object)new XamlTypeResolver((IXmlNamespaceResolver)val39, typeof(Tool_TiaoMa).Assembly));
		BindingBase val40 = ((IMarkupExtension<BindingBase>)(object)val3).ProvideValue((IServiceProvider)val38);
		((BindableObject)val4).SetBinding(Label.TextProperty, val40);
		((BindableObject)val4).SetValue(Label.FontAttributesProperty, (object)(FontAttributes)1);
		((BindableObject)val4).SetValue(Label.TextColorProperty, (object)Colors.White);
		((BindableObject)val4).SetValue(Label.FontSizeProperty, (object)12.0);
		((BindableObject)val4).SetValue(Label.VerticalTextAlignmentProperty, (object)(TextAlignment)1);
		((Layout)val5).Children.Add((IView)(object)val4);
		((Layout)val19).Children.Add((IView)(object)val5);
		((BindableObject)val18).SetValue(StackBase.SpacingProperty, (object)6.0);
		((BindableObject)val9).SetValue(SfButton.BackgroundProperty, (object)Brush.PaleVioletRed);
		((BindableObject)val9).SetValue(ButtonBase.TextProperty, (object)"杀/出");
		((BindableObject)val9).SetValue(ButtonBase.FontSizeProperty, (object)12.0);
		((BindableObject)val9).SetValue(ButtonBase.FontAttributesProperty, (object)(FontAttributes)1);
		((BindableObject)val9).SetValue(SfButton.TextColorProperty, (object)Colors.White);
		((BindableObject)val9).SetValue(VisualElement.WidthRequestProperty, (object)50.0);
		((BindableObject)val9).SetValue(VisualElement.HeightRequestProperty, (object)25.0);
		val6.Key = "KillCodeAlphaValidConverter";
		StaticResourceExtension val41 = new StaticResourceExtension
		{
			Key = "KillCodeAlphaValidConverter"
		};
		XamlServiceProvider val42 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 8];
		array2[0] = val7;
		array2[1] = val9;
		array2[2] = val18;
		array2[3] = val19;
		array2[4] = val20;
		array2[5] = val30;
		array2[6] = val34;
		array2[7] = tool_TiaoMa;
		SimpleValueTargetProvider val43 = new SimpleValueTargetProvider(array2, (object)typeof(BindingExtension).GetRuntimeProperty("Converter"), (INameScope[])(object)new NameScope[9] { val35, val35, val35, val35, val35, val35, val35, val35, val35 }, (object)tool_TiaoMa);
		object obj3 = (object)val43;
		val42.Add(typeFromHandle3, (object)val43);
		val42.Add(typeof(IReferenceProvider), obj3);
		val42.Add(typeof(IRootObjectProvider), obj3);
		val42.Add(typeof(IXmlLineInfoProvider), (object)new XmlLineInfoProvider((IXmlLineInfo)new XmlLineInfo(34, 38)));
		object converter = val41.ProvideValue((IServiceProvider)val42);
		val7.Converter = (IValueConverter)converter;
		val7.Source = instance2;
		val7.Path = "ShowKillCode";
		XamlServiceProvider val44 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val45 = new XmlNamespaceResolver();
		val45.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val45.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val45.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
		val45.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val45.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
		val45.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
		val45.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
		val45.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
		val44.Add(typeFromHandle4, (object)new XamlTypeResolver((IXmlNamespaceResolver)val45, typeof(Tool_TiaoMa).Assembly));
		BindingBase val46 = ((IMarkupExtension<BindingBase>)(object)val7).ProvideValue((IServiceProvider)val44);
		((BindableObject)val9).SetBinding(VisualElement.OpacityProperty, val46);
		((BindableObject)val9).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
		((BindableObject)val9).SetValue(SfButton.CornerRadiusProperty, (object)new CornerRadius(2.0));
		val8.Path = "ShowOrHideKillCodeCommand";
		XamlServiceProvider val47 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val48 = new XmlNamespaceResolver();
		val48.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val48.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val48.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
		val48.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val48.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
		val48.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
		val48.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
		val48.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
		val47.Add(typeFromHandle5, (object)new XamlTypeResolver((IXmlNamespaceResolver)val48, typeof(Tool_TiaoMa).Assembly));
		BindingBase val49 = ((IMarkupExtension<BindingBase>)(object)val8).ProvideValue((IServiceProvider)val47);
		((BindableObject)val9).SetBinding(ButtonBase.CommandProperty, val49);
		((Layout)val18).Children.Add((IView)(object)val9);
		((BindableObject)val11).SetValue(SfButton.BackgroundProperty, (object)Brush.OliveDrab);
		((BindableObject)val11).SetValue(VisualElement.HeightRequestProperty, (object)25.0);
		((BindableObject)val11).SetValue(ButtonBase.TextProperty, (object)"复位");
		((BindableObject)val11).SetValue(ButtonBase.FontSizeProperty, (object)12.0);
		((BindableObject)val11).SetValue(VisualElement.WidthRequestProperty, (object)50.0);
		((BindableObject)val11).SetValue(ButtonBase.FontAttributesProperty, (object)(FontAttributes)1);
		((BindableObject)val11).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
		((BindableObject)val11).SetValue(SfButton.TextColorProperty, (object)Colors.White);
		((BindableObject)val11).SetValue(SfButton.CornerRadiusProperty, (object)new CornerRadius(2.0));
		val10.Path = "ResetCommand";
		XamlServiceProvider val50 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val51 = new XmlNamespaceResolver();
		val51.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val51.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val51.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
		val51.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val51.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
		val51.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
		val51.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
		val51.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
		val50.Add(typeFromHandle6, (object)new XamlTypeResolver((IXmlNamespaceResolver)val51, typeof(Tool_TiaoMa).Assembly));
		BindingBase val52 = ((IMarkupExtension<BindingBase>)(object)val10).ProvideValue((IServiceProvider)val50);
		((BindableObject)val11).SetBinding(ButtonBase.CommandProperty, val52);
		((Layout)val18).Children.Add((IView)(object)val11);
		((BindableObject)val13).SetValue(SfButton.BackgroundProperty, (object)Brush.MediumVioletRed);
		((BindableObject)val13).SetValue(VisualElement.HeightRequestProperty, (object)25.0);
		((BindableObject)val13).SetValue(ButtonBase.TextProperty, (object)"复制");
		((BindableObject)val13).SetValue(ButtonBase.FontSizeProperty, (object)12.0);
		((BindableObject)val13).SetValue(VisualElement.WidthRequestProperty, (object)50.0);
		((BindableObject)val13).SetValue(ButtonBase.FontAttributesProperty, (object)(FontAttributes)1);
		((BindableObject)val13).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
		((BindableObject)val13).SetValue(SfButton.TextColorProperty, (object)Colors.White);
		((BindableObject)val13).SetValue(SfButton.CornerRadiusProperty, (object)new CornerRadius(2.0));
		val12.Path = "CopyBallsCommand";
		XamlServiceProvider val53 = new XamlServiceProvider();
		Type? typeFromHandle7 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val54 = new XmlNamespaceResolver();
		val54.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val54.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val54.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
		val54.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val54.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
		val54.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
		val54.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
		val54.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
		val53.Add(typeFromHandle7, (object)new XamlTypeResolver((IXmlNamespaceResolver)val54, typeof(Tool_TiaoMa).Assembly));
		BindingBase val55 = ((IMarkupExtension<BindingBase>)(object)val12).ProvideValue((IServiceProvider)val53);
		((BindableObject)val13).SetBinding(ButtonBase.CommandProperty, val55);
		((Layout)val18).Children.Add((IView)(object)val13);
		((BindableObject)val17).SetValue(SfButton.BackgroundProperty, (object)new SolidColorBrush(new Color(157f / 255f, 133f / 255f, 28f / 255f, 0.8f)));
		((BindableObject)val17).SetValue(VisualElement.HeightRequestProperty, (object)25.0);
		((BindableObject)val17).SetValue(ButtonBase.TextProperty, (object)"更多");
		((BindableObject)val17).SetValue(ButtonBase.FontSizeProperty, (object)12.0);
		((BindableObject)val17).SetValue(VisualElement.WidthRequestProperty, (object)50.0);
		((BindableObject)val17).SetValue(ButtonBase.FontAttributesProperty, (object)(FontAttributes)1);
		((BindableObject)val17).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
		((BindableObject)val17).SetValue(SfButton.TextColorProperty, (object)Colors.White);
		((BindableObject)val17).SetValue(SfButton.CornerRadiusProperty, (object)new CornerRadius(2.0));
		val14.Key = "KillCodeAlphaValidConverter";
		StaticResourceExtension val56 = new StaticResourceExtension
		{
			Key = "KillCodeAlphaValidConverter"
		};
		XamlServiceProvider val57 = new XamlServiceProvider();
		Type? typeFromHandle8 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 8];
		array3[0] = val15;
		array3[1] = val17;
		array3[2] = val18;
		array3[3] = val19;
		array3[4] = val20;
		array3[5] = val30;
		array3[6] = val34;
		array3[7] = tool_TiaoMa;
		SimpleValueTargetProvider val58 = new SimpleValueTargetProvider(array3, (object)typeof(BindingExtension).GetRuntimeProperty("Converter"), (INameScope[])(object)new NameScope[9] { val35, val35, val35, val35, val35, val35, val35, val35, val35 }, (object)tool_TiaoMa);
		object obj4 = (object)val58;
		val57.Add(typeFromHandle8, (object)val58);
		val57.Add(typeof(IReferenceProvider), obj4);
		val57.Add(typeof(IRootObjectProvider), obj4);
		val57.Add(typeof(IXmlLineInfoProvider), (object)new XmlLineInfoProvider((IXmlLineInfo)new XmlLineInfo(49, 38)));
		object converter2 = val56.ProvideValue((IServiceProvider)val57);
		val15.Converter = (IValueConverter)converter2;
		val15.Path = "ShowMore";
		XamlServiceProvider val59 = new XamlServiceProvider();
		Type? typeFromHandle9 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val60 = new XmlNamespaceResolver();
		val60.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val60.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val60.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
		val60.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val60.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
		val60.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
		val60.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
		val60.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
		val59.Add(typeFromHandle9, (object)new XamlTypeResolver((IXmlNamespaceResolver)val60, typeof(Tool_TiaoMa).Assembly));
		BindingBase val61 = ((IMarkupExtension<BindingBase>)(object)val15).ProvideValue((IServiceProvider)val59);
		((BindableObject)val17).SetBinding(VisualElement.OpacityProperty, val61);
		val16.Path = "ShowMoreCommand";
		XamlServiceProvider val62 = new XamlServiceProvider();
		Type? typeFromHandle10 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val63 = new XmlNamespaceResolver();
		val63.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val63.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val63.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
		val63.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val63.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
		val63.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
		val63.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
		val63.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
		val62.Add(typeFromHandle10, (object)new XamlTypeResolver((IXmlNamespaceResolver)val63, typeof(Tool_TiaoMa).Assembly));
		BindingBase val64 = ((IMarkupExtension<BindingBase>)(object)val16).ProvideValue((IServiceProvider)val62);
		((BindableObject)val17).SetBinding(ButtonBase.CommandProperty, val64);
		((Layout)val18).Children.Add((IView)(object)val17);
		((Layout)val19).Children.Add((IView)(object)val18);
		((Layout)val30).Children.Add((IView)(object)val20);
		// 「剩余 N 码 / 杀出 / 复位 / 复制 / 更多」原来叠在球区右下角，
		// 球区高度不再吃满时会被压住，改成单独一行（Auto，25pt），保证始终可见。
		((BindableObject)val19).SetValue(Grid.RowProperty, (object)2);
		((BindableObject)val19).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
		((Layout)val30).Children.Add((IView)(object)val19);
		((BindableObject)val27).SetValue(Grid.RowProperty, (object)3);
		((BindableObject)val26).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.End);
		((BindableObject)val26).SetValue(Microsoft.Maui.Controls.Layout.PaddingProperty, (object)new Thickness(0.0, 2.0, 20.0, 0.0));
		val21.Path = "ShowMore";
		XamlServiceProvider val65 = new XamlServiceProvider();
		Type? typeFromHandle11 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val66 = new XmlNamespaceResolver();
		val66.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val66.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val66.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
		val66.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val66.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
		val66.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
		val66.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
		val66.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
		val65.Add(typeFromHandle11, (object)new XamlTypeResolver((IXmlNamespaceResolver)val66, typeof(Tool_TiaoMa).Assembly));
		BindingBase val67 = ((IMarkupExtension<BindingBase>)(object)val21).ProvideValue((IServiceProvider)val65);
		((BindableObject)val26).SetBinding(VisualElement.IsVisibleProperty, val67);
		((BindableObject)val26).SetValue(StackBase.SpacingProperty, (object)6.0);
		((BindableObject)val23).SetValue(SfButton.BackgroundProperty, (object)Brush.CadetBlue);
		((BindableObject)val23).SetValue(VisualElement.HeightRequestProperty, (object)25.0);
		((BindableObject)val23).SetValue(ButtonBase.TextProperty, (object)"+备忘");
		((BindableObject)val23).SetValue(ButtonBase.FontSizeProperty, (object)12.0);
		((BindableObject)val23).SetValue(VisualElement.WidthRequestProperty, (object)50.0);
		((BindableObject)val23).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
		((BindableObject)val23).SetValue(ButtonBase.FontAttributesProperty, (object)(FontAttributes)1);
		((BindableObject)val23).SetValue(SfButton.TextColorProperty, (object)Colors.White);
		((BindableObject)val23).SetValue(SfButton.CornerRadiusProperty, (object)new CornerRadius(2.0));
		val22.Path = "SaveToTiaoMaMemoCommand";
		XamlServiceProvider val68 = new XamlServiceProvider();
		Type? typeFromHandle12 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val69 = new XmlNamespaceResolver();
		val69.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val69.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val69.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
		val69.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val69.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
		val69.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
		val69.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
		val69.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
		val68.Add(typeFromHandle12, (object)new XamlTypeResolver((IXmlNamespaceResolver)val69, typeof(Tool_TiaoMa).Assembly));
		BindingBase val70 = ((IMarkupExtension<BindingBase>)(object)val22).ProvideValue((IServiceProvider)val68);
		((BindableObject)val23).SetBinding(ButtonBase.CommandProperty, val70);
		((Layout)val26).Children.Add((IView)(object)val23);
		((BindableObject)val25).SetValue(SfButton.BackgroundProperty, (object)Brush.ForestGreen);
		((BindableObject)val25).SetValue(VisualElement.HeightRequestProperty, (object)25.0);
		((BindableObject)val25).SetValue(ButtonBase.TextProperty, (object)"反选");
		((BindableObject)val25).SetValue(ButtonBase.FontSizeProperty, (object)12.0);
		((BindableObject)val25).SetValue(VisualElement.WidthRequestProperty, (object)50.0);
		((BindableObject)val25).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
		((BindableObject)val25).SetValue(ButtonBase.FontAttributesProperty, (object)(FontAttributes)1);
		((BindableObject)val25).SetValue(SfButton.TextColorProperty, (object)Colors.White);
		((BindableObject)val25).SetValue(SfButton.CornerRadiusProperty, (object)new CornerRadius(2.0));
		val24.Path = "InverseCommand";
		XamlServiceProvider val71 = new XamlServiceProvider();
		Type? typeFromHandle13 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val72 = new XmlNamespaceResolver();
		val72.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val72.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val72.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
		val72.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val72.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
		val72.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
		val72.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
		val72.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
		val71.Add(typeFromHandle13, (object)new XamlTypeResolver((IXmlNamespaceResolver)val72, typeof(Tool_TiaoMa).Assembly));
		BindingBase val73 = ((IMarkupExtension<BindingBase>)(object)val24).ProvideValue((IServiceProvider)val71);
		((BindableObject)val25).SetBinding(ButtonBase.CommandProperty, val73);
		((Layout)val26).Children.Add((IView)(object)val25);
		((Layout)val27).Children.Add((IView)(object)val26);
		((Layout)val30).Children.Add((IView)(object)val27);
		((BindableObject)val29).SetValue(Grid.RowProperty, (object)4);
		val28.Source = instance3;
		val28.Path = "ShowKillCode";
		XamlServiceProvider val74 = new XamlServiceProvider();
		Type? typeFromHandle14 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val75 = new XmlNamespaceResolver();
		val75.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val75.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val75.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
		val75.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val75.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
		val75.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
		val75.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
		val75.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
		val74.Add(typeFromHandle14, (object)new XamlTypeResolver((IXmlNamespaceResolver)val75, typeof(Tool_TiaoMa).Assembly));
		BindingBase val76 = ((IMarkupExtension<BindingBase>)(object)val28).ProvideValue((IServiceProvider)val74);
		((BindableObject)val29).SetBinding(VisualElement.IsVisibleProperty, val76);
		((BindableObject)killCodeModeControlView).SetValue(View.MarginProperty, (object)new Thickness(10.0));
		((Layout)val29).Children.Add((IView)(object)killCodeModeControlView);
		((Layout)val30).Children.Add((IView)(object)val29);
		((Layout)val34).Children.Add((IView)(object)val30);
		((BindableObject)val33).SetValue(Grid.RowProperty, (object)1);
		((BindableObject)val33).SetValue(View.MarginProperty, (object)new Thickness(2.0));
		((BindableObject)val33).SetValue(ItemsView.VerticalScrollBarVisibilityProperty, (object)(ScrollBarVisibility)2);
		((BindableObject)val33).SetValue(SelectableItemsView.SelectionModeProperty, (object)(SelectionMode)0);
		((BindableObject)val33).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.Fill);
		val31.Source = instance4;
		val31.Path = "CategoryLayoutGroupItems";
		XamlServiceProvider val77 = new XamlServiceProvider();
		Type? typeFromHandle15 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val78 = new XmlNamespaceResolver();
		val78.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val78.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val78.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
		val78.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val78.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
		val78.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
		val78.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
		val78.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
		val77.Add(typeFromHandle15, (object)new XamlTypeResolver((IXmlNamespaceResolver)val78, typeof(Tool_TiaoMa).Assembly));
		BindingBase val79 = ((IMarkupExtension<BindingBase>)(object)val31).ProvideValue((IServiceProvider)val77);
		((BindableObject)val33).SetBinding(ItemsView.ItemsSourceProperty, val79);
		// 属性按钮组原来靠 Star 行吃剩余空间，页面一压就容易算成 0 高（整块消失）。
		// 这里直接按「分组行数 × 行高」给它一个确定高度，任何时候都不会被压没。
		categoryListView = val33;
		((BindableObject)val33).SetValue(VisualElement.HeightRequestProperty, (object)tool_TiaoMa.ComputeCategoryListHeight());
		NameScope? _scope0 = val35;
		NameScope? _scope1 = val35;
		NameScope? _scope2 = val35;
		NameScope? _scope3 = val35;
		NameScope? _scope4 = val35;
		NameScope? _scope5 = val35;
		NameScope? _scope6 = val35;
		NameScope? _scope7 = val35;
		NameScope? _scope8 = val35;
		NameScope? _scope9 = val35;
		NameScope? _scope10 = val35;
		NameScope? _scope11 = val35;
		NameScope? _scope12 = val35;
		NameScope? _scope13 = val35;
		NameScope? _scope14 = val35;
		NameScope? _scope15 = val35;
		NameScope? _scope16 = val35;
		NameScope? _scope17 = val35;
		NameScope? _scope18 = val35;
		NameScope? _scope19 = val35;
		NameScope? _scope20 = val35;
		NameScope? _scope21 = val35;
		NameScope? _scope22 = val35;
		NameScope? _scope23 = val35;
		NameScope? _scope24 = val35;
		NameScope? _scope25 = val35;
		NameScope? _scope26 = val35;
		NameScope? _scope27 = val35;
		NameScope? _scope28 = val35;
		NameScope? _scope29 = val35;
		NameScope? _scope30 = val35;
		NameScope? _scope31 = val35;
		NameScope? _scope32 = val35;
		NameScope? _scope33 = val35;
		NameScope? _scope34 = val35;
		NameScope? _scope35 = val35;
		NameScope? _scope36 = val35;
		NameScope? _scope37 = val35;
		NameScope? _scope38 = val35;
		NameScope? _scope39 = val35;
		NameScope? _scope40 = val35;
		NameScope? _scope41 = val35;
		NameScope? _scope42 = val35;
		NameScope? _scope43 = val35;
		NameScope? _scope44 = val35;
		NameScope? _scope45 = val35;
		NameScope? _scope46 = val35;
		NameScope? _scope47 = val35;
		NameScope? _scope48 = val35;
		NameScope? _scope49 = val35;
		NameScope? _scope50 = val35;
		NameScope? _scope51 = val35;
		NameScope? _scope52 = val35;
		NameScope? _scope53 = val35;
		NameScope? _scope54 = val35;
		NameScope? _scope55 = val35;
		NameScope? _scope56 = val35;
		NameScope? _scope57 = val35;
		NameScope? _scope58 = val35;
		NameScope? _scope59 = val35;
		NameScope? _scope60 = val35;
		NameScope? _scope61 = val35;
		NameScope? _scope62 = val35;
		NameScope? _scope63 = val35;
		NameScope? _scope64 = val35;
		NameScope? _scope65 = val35;
		NameScope? _scope66 = val35;
		NameScope? _scope67 = val35;
		NameScope? _scope68 = val35;
		NameScope? _scope69 = val35;
		NameScope? _scope70 = val35;
		NameScope? _scope71 = val35;
		NameScope? _scope72 = val35;
		NameScope? _scope73 = val35;
		NameScope? _scope74 = val35;
		NameScope? _scope75 = val35;
		NameScope? _scope76 = val35;
		NameScope? _scope77 = val35;
		NameScope? _scope78 = val35;
		NameScope? _scope79 = val35;
		NameScope? _scope80 = val35;
		NameScope? _scope81 = val35;
		NameScope? _scope82 = val35;
		NameScope? _scope83 = val35;
		NameScope? _scope84 = val35;
		NameScope? _scope85 = val35;
		NameScope? _scope86 = val35;
		NameScope? _scope87 = val35;
		NameScope? _scope88 = val35;
		NameScope? _scope89 = val35;
		NameScope? _scope90 = val35;
		NameScope? _scope91 = val35;
		NameScope? _scope92 = val35;
		NameScope? _scope93 = val35;
		NameScope? _scope94 = val35;
		NameScope? _scope95 = val35;
		NameScope? _scope96 = val35;
		NameScope? _scope97 = val35;
		NameScope? _scope98 = val35;
		NameScope? _scope99 = val35;
		NameScope? _scope100 = val35;
		NameScope? _scope101 = val35;
		NameScope? _scope102 = val35;
		NameScope? _scope103 = val35;
		NameScope? _scope104 = val35;
		NameScope? _scope105 = val35;
		NameScope? _scope106 = val35;
		NameScope? _scope107 = val35;
		NameScope? _scope108 = val35;
		NameScope? _scope109 = val35;
		NameScope? _scope110 = val35;
		NameScope? _scope111 = val35;
		NameScope? _scope112 = val35;
		NameScope? _scope113 = val35;
		NameScope? _scope114 = val35;
		NameScope? _scope115 = val35;
		NameScope? _scope116 = val35;
		NameScope? _scope117 = val35;
		NameScope? _scope118 = val35;
		NameScope? _scope119 = val35;
		NameScope? _scope120 = val35;
		NameScope? _scope121 = val35;
		NameScope? _scope122 = val35;
		NameScope? _scope123 = val35;
		NameScope? _scope124 = val35;
		NameScope? _scope125 = val35;
		NameScope? _scope126 = val35;
		NameScope? _scope127 = val35;
		NameScope? _scope128 = val35;
		NameScope? _scope129 = val35;
		NameScope? _scope130 = val35;
		NameScope? _scope131 = val35;
		NameScope? _scope132 = val35;
		NameScope? _scope133 = val35;
		NameScope? _scope134 = val35;
		NameScope? _scope135 = val35;
		NameScope? _scope136 = val35;
		NameScope? _scope137 = val35;
		NameScope? _scope138 = val35;
		NameScope? _scope139 = val35;
		NameScope? _scope140 = val35;
		NameScope? _scope141 = val35;
		NameScope? _scope142 = val35;
		NameScope? _scope143 = val35;
		NameScope? _scope144 = val35;
		NameScope? _scope145 = val35;
		NameScope? _scope146 = val35;
		NameScope? _scope147 = val35;
		object[] array4 = new object[0 + 4];
		array4[0] = val32;
		array4[1] = val33;
		array4[2] = val34;
		array4[3] = tool_TiaoMa;
		object?[]? parentValues = array4;
		Tool_TiaoMa? root = tool_TiaoMa;
		((ElementTemplate)val32).LoadTemplate = () =>
		{
			//IL_049d: Unknown result type (might be due to invalid IL or missing references)
			//IL_04a4: Expected Obj, but got Unknown
			//IL_04a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ab: Expected Obj, but got Unknown
			//IL_04ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_04b2: Expected Obj, but got Unknown
			//IL_04b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_04b9: Expected Obj, but got Unknown
			//IL_04b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_04c0: Expected Obj, but got Unknown
			//IL_04d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_04dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_04e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_04fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_050c: Unknown result type (might be due to invalid IL or missing references)
			//IL_051c: Unknown result type (might be due to invalid IL or missing references)
			//IL_052c: Unknown result type (might be due to invalid IL or missing references)
			//IL_053c: Unknown result type (might be due to invalid IL or missing references)
			//IL_054c: Unknown result type (might be due to invalid IL or missing references)
			//IL_055c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0580: Expected Obj, but got Unknown
			//IL_057b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0585: Expected Obj, but got Unknown
			//IL_058a: Expected Obj, but got Unknown
			//IL_05a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_05ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_05b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_05bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_05cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_05dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_05ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_05fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_060d: Unknown result type (might be due to invalid IL or missing references)
			//IL_061d: Unknown result type (might be due to invalid IL or missing references)
			//IL_062d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0651: Expected Obj, but got Unknown
			//IL_064c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0656: Expected Obj, but got Unknown
			//IL_065b: Expected Obj, but got Unknown
			NameScope val80 = _scope0;
			NameScope val81 = _scope1;
			NameScope val82 = _scope2;
			NameScope val83 = _scope3;
			NameScope val84 = _scope4;
			NameScope val85 = _scope5;
			NameScope val86 = _scope6;
			NameScope val87 = _scope7;
			NameScope val88 = _scope8;
			NameScope val89 = _scope9;
			NameScope val90 = _scope10;
			NameScope val91 = _scope11;
			NameScope val92 = _scope12;
			NameScope val93 = _scope13;
			NameScope val94 = _scope14;
			NameScope val95 = _scope15;
			NameScope val96 = _scope16;
			NameScope val97 = _scope17;
			NameScope val98 = _scope18;
			NameScope val99 = _scope19;
			NameScope val100 = _scope20;
			NameScope val101 = _scope21;
			NameScope val102 = _scope22;
			NameScope val103 = _scope23;
			NameScope val104 = _scope24;
			NameScope val105 = _scope25;
			NameScope val106 = _scope26;
			NameScope val107 = _scope27;
			NameScope val108 = _scope28;
			NameScope val109 = _scope29;
			NameScope val110 = _scope30;
			NameScope val111 = _scope31;
			NameScope val112 = _scope32;
			NameScope val113 = _scope33;
			NameScope val114 = _scope34;
			NameScope val115 = _scope35;
			NameScope val116 = _scope36;
			NameScope val117 = _scope37;
			NameScope val118 = _scope38;
			NameScope val119 = _scope39;
			NameScope val120 = _scope40;
			NameScope val121 = _scope41;
			NameScope val122 = _scope42;
			NameScope val123 = _scope43;
			NameScope val124 = _scope44;
			NameScope val125 = _scope45;
			NameScope val126 = _scope46;
			NameScope val127 = _scope47;
			NameScope val128 = _scope48;
			NameScope val129 = _scope49;
			NameScope val130 = _scope50;
			NameScope val131 = _scope51;
			NameScope val132 = _scope52;
			NameScope val133 = _scope53;
			NameScope val134 = _scope54;
			NameScope val135 = _scope55;
			NameScope val136 = _scope56;
			NameScope val137 = _scope57;
			NameScope val138 = _scope58;
			NameScope val139 = _scope59;
			NameScope val140 = _scope60;
			NameScope val141 = _scope61;
			NameScope val142 = _scope62;
			NameScope val143 = _scope63;
			NameScope val144 = _scope64;
			NameScope val145 = _scope65;
			NameScope val146 = _scope66;
			NameScope val147 = _scope67;
			NameScope val148 = _scope68;
			NameScope val149 = _scope69;
			NameScope val150 = _scope70;
			NameScope val151 = _scope71;
			NameScope val152 = _scope72;
			NameScope val153 = _scope73;
			NameScope val154 = _scope74;
			NameScope val155 = _scope75;
			NameScope val156 = _scope76;
			NameScope val157 = _scope77;
			NameScope val158 = _scope78;
			NameScope val159 = _scope79;
			NameScope val160 = _scope80;
			NameScope val161 = _scope81;
			NameScope val162 = _scope82;
			NameScope val163 = _scope83;
			NameScope val164 = _scope84;
			NameScope val165 = _scope85;
			NameScope val166 = _scope86;
			NameScope val167 = _scope87;
			NameScope val168 = _scope88;
			NameScope val169 = _scope89;
			NameScope val170 = _scope90;
			NameScope val171 = _scope91;
			NameScope val172 = _scope92;
			NameScope val173 = _scope93;
			NameScope val174 = _scope94;
			NameScope val175 = _scope95;
			NameScope val176 = _scope96;
			NameScope val177 = _scope97;
			NameScope val178 = _scope98;
			NameScope val179 = _scope99;
			NameScope val180 = _scope100;
			NameScope val181 = _scope101;
			NameScope val182 = _scope102;
			NameScope val183 = _scope103;
			NameScope val184 = _scope104;
			NameScope val185 = _scope105;
			NameScope val186 = _scope106;
			NameScope val187 = _scope107;
			NameScope val188 = _scope108;
			NameScope val189 = _scope109;
			NameScope val190 = _scope110;
			NameScope val191 = _scope111;
			NameScope val192 = _scope112;
			NameScope val193 = _scope113;
			NameScope val194 = _scope114;
			NameScope val195 = _scope115;
			NameScope val196 = _scope116;
			NameScope val197 = _scope117;
			NameScope val198 = _scope118;
			NameScope val199 = _scope119;
			NameScope val200 = _scope120;
			NameScope val201 = _scope121;
			NameScope val202 = _scope122;
			NameScope val203 = _scope123;
			NameScope val204 = _scope124;
			NameScope val205 = _scope125;
			NameScope val206 = _scope126;
			NameScope val207 = _scope127;
			NameScope val208 = _scope128;
			NameScope val209 = _scope129;
			NameScope val210 = _scope130;
			NameScope val211 = _scope131;
			NameScope val212 = _scope132;
			NameScope val213 = _scope133;
			NameScope val214 = _scope134;
			NameScope val215 = _scope135;
			NameScope val216 = _scope136;
			NameScope val217 = _scope137;
			NameScope val218 = _scope138;
			NameScope val219 = _scope139;
			NameScope val220 = _scope140;
			NameScope val221 = _scope141;
			NameScope val222 = _scope142;
			NameScope val223 = _scope143;
			NameScope val224 = _scope144;
			NameScope val225 = _scope145;
			NameScope val226 = _scope146;
			NameScope val227 = _scope147;
			BindingExtension val228 = new BindingExtension();
			BindingExtension val229 = new BindingExtension();
			DataTemplate val230 = new DataTemplate();
			Grid val231 = new Grid();
			NameScope val232 = new NameScope();
			NameScope.SetNameScope((BindableObject)(object)val231, (INameScope)(object)val232);
			val228.Path = "ColumnDefinitions";
			XamlServiceProvider val233 = new XamlServiceProvider();
			Type? typeFromHandle16 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val234 = new XmlNamespaceResolver();
			val234.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val234.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val234.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
			val234.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			val234.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
			val234.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
			val234.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
			val234.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
			val233.Add(typeFromHandle16, (object)new XamlTypeResolver((IXmlNamespaceResolver)val234, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_9).Assembly));
			BindingBase val235 = ((IMarkupExtension<BindingBase>)(object)val228).ProvideValue((IServiceProvider)val233);
			((BindableObject)val231).SetBinding(Grid.ColumnDefinitionsProperty, val235);
			val229.Path = "CategorySelectedInfos";
			XamlServiceProvider val236 = new XamlServiceProvider();
			Type? typeFromHandle17 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val237 = new XmlNamespaceResolver();
			val237.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val237.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val237.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
			val237.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			val237.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
			val237.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
			val237.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
			val237.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
			val236.Add(typeFromHandle17, (object)new XamlTypeResolver((IXmlNamespaceResolver)val237, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_9).Assembly));
			BindingBase val238 = ((IMarkupExtension<BindingBase>)(object)val229).ProvideValue((IServiceProvider)val236);
			((BindableObject)val231).SetBinding(BindableLayout.ItemsSourceProperty, val238);
			NameScope? _scope148 = val80;
			NameScope? _scope149 = val81;
			NameScope? _scope150 = val82;
			NameScope? _scope151 = val83;
			NameScope? _scope152 = val84;
			NameScope? _scope153 = val85;
			NameScope? _scope154 = val86;
			NameScope? _scope155 = val87;
			NameScope? _scope156 = val88;
			NameScope? _scope157 = val89;
			NameScope? _scope158 = val90;
			NameScope? _scope159 = val91;
			NameScope? _scope160 = val92;
			NameScope? _scope161 = val93;
			NameScope? _scope162 = val94;
			NameScope? _scope163 = val95;
			NameScope? _scope164 = val96;
			NameScope? _scope165 = val97;
			NameScope? _scope166 = val98;
			NameScope? _scope167 = val99;
			NameScope? _scope168 = val100;
			NameScope? _scope169 = val101;
			NameScope? _scope170 = val102;
			NameScope? _scope171 = val103;
			NameScope? _scope172 = val104;
			NameScope? _scope173 = val105;
			NameScope? _scope174 = val106;
			NameScope? _scope175 = val107;
			NameScope? _scope176 = val108;
			NameScope? _scope177 = val109;
			NameScope? _scope178 = val110;
			NameScope? _scope179 = val111;
			NameScope? _scope180 = val112;
			NameScope? _scope181 = val113;
			NameScope? _scope182 = val114;
			NameScope? _scope183 = val115;
			NameScope? _scope184 = val116;
			NameScope? _scope185 = val117;
			NameScope? _scope186 = val118;
			NameScope? _scope187 = val119;
			NameScope? _scope188 = val120;
			NameScope? _scope189 = val121;
			NameScope? _scope190 = val122;
			NameScope? _scope191 = val123;
			NameScope? _scope192 = val124;
			NameScope? _scope193 = val125;
			NameScope? _scope194 = val126;
			NameScope? _scope195 = val127;
			NameScope? _scope196 = val128;
			NameScope? _scope197 = val129;
			NameScope? _scope198 = val130;
			NameScope? _scope199 = val131;
			NameScope? _scope200 = val132;
			NameScope? _scope201 = val133;
			NameScope? _scope202 = val134;
			NameScope? _scope203 = val135;
			NameScope? _scope204 = val136;
			NameScope? _scope205 = val137;
			NameScope? _scope206 = val138;
			NameScope? _scope207 = val139;
			NameScope? _scope208 = val140;
			NameScope? _scope209 = val141;
			NameScope? _scope210 = val142;
			NameScope? _scope211 = val143;
			NameScope? _scope212 = val144;
			NameScope? _scope213 = val145;
			NameScope? _scope214 = val146;
			NameScope? _scope215 = val147;
			NameScope? _scope216 = val148;
			NameScope? _scope217 = val149;
			NameScope? _scope218 = val150;
			NameScope? _scope219 = val151;
			NameScope? _scope220 = val152;
			NameScope? _scope221 = val153;
			NameScope? _scope222 = val154;
			NameScope? _scope223 = val155;
			NameScope? _scope224 = val156;
			NameScope? _scope225 = val157;
			NameScope? _scope226 = val158;
			NameScope? _scope227 = val159;
			NameScope? _scope228 = val160;
			NameScope? _scope229 = val161;
			NameScope? _scope230 = val162;
			NameScope? _scope231 = val163;
			NameScope? _scope232 = val164;
			NameScope? _scope233 = val165;
			NameScope? _scope234 = val166;
			NameScope? _scope235 = val167;
			NameScope? _scope236 = val168;
			NameScope? _scope237 = val169;
			NameScope? _scope238 = val170;
			NameScope? _scope239 = val171;
			NameScope? _scope240 = val172;
			NameScope? _scope241 = val173;
			NameScope? _scope242 = val174;
			NameScope? _scope243 = val175;
			NameScope? _scope244 = val176;
			NameScope? _scope245 = val177;
			NameScope? _scope246 = val178;
			NameScope? _scope247 = val179;
			NameScope? _scope248 = val180;
			NameScope? _scope249 = val181;
			NameScope? _scope250 = val182;
			NameScope? _scope251 = val183;
			NameScope? _scope252 = val184;
			NameScope? _scope253 = val185;
			NameScope? _scope254 = val186;
			NameScope? _scope255 = val187;
			NameScope? _scope256 = val188;
			NameScope? _scope257 = val189;
			NameScope? _scope258 = val190;
			NameScope? _scope259 = val191;
			NameScope? _scope260 = val192;
			NameScope? _scope261 = val193;
			NameScope? _scope262 = val194;
			NameScope? _scope263 = val195;
			NameScope? _scope264 = val196;
			NameScope? _scope265 = val197;
			NameScope? _scope266 = val198;
			NameScope? _scope267 = val199;
			NameScope? _scope268 = val200;
			NameScope? _scope269 = val201;
			NameScope? _scope270 = val202;
			NameScope? _scope271 = val203;
			NameScope? _scope272 = val204;
			NameScope? _scope273 = val205;
			NameScope? _scope274 = val206;
			NameScope? _scope275 = val207;
			NameScope? _scope276 = val208;
			NameScope? _scope277 = val209;
			NameScope? _scope278 = val210;
			NameScope? _scope279 = val211;
			NameScope? _scope280 = val212;
			NameScope? _scope281 = val213;
			NameScope? _scope282 = val214;
			NameScope? _scope283 = val215;
			NameScope? _scope284 = val216;
			NameScope? _scope285 = val217;
			NameScope? _scope286 = val218;
			NameScope? _scope287 = val219;
			NameScope? _scope288 = val220;
			NameScope? _scope289 = val221;
			NameScope? _scope290 = val222;
			NameScope? _scope291 = val223;
			NameScope? _scope292 = val224;
			NameScope? _scope293 = val225;
			NameScope? _scope294 = val226;
			NameScope? _scope295 = val227;
			NameScope? _scope296 = val232;
			NameScope? _scope297 = val232;
			NameScope? _scope298 = val232;
			NameScope? _scope299 = val232;
			NameScope? _scope300 = val232;
			NameScope? _scope301 = val232;
			int length;
			object[] array5 = new object[(length = parentValues.Length) + 2];
			Array.Copy(parentValues, 0, array5, 2, length);
			array5[0] = val230;
			array5[1] = val231;
			object?[]? parentValues2 = array5;
			Tool_TiaoMa? root2 = root;
			((ElementTemplate)val230).LoadTemplate = () =>
			{
				//IL_04cd: Unknown result type (might be due to invalid IL or missing references)
				//IL_04d4: Expected Obj, but got Unknown
				//IL_04d4: Unknown result type (might be due to invalid IL or missing references)
				//IL_04db: Expected Obj, but got Unknown
				//IL_04db: Unknown result type (might be due to invalid IL or missing references)
				//IL_04e2: Expected Obj, but got Unknown
				//IL_04e2: Unknown result type (might be due to invalid IL or missing references)
				//IL_04e9: Expected Obj, but got Unknown
				//IL_04e9: Unknown result type (might be due to invalid IL or missing references)
				//IL_04f0: Expected Obj, but got Unknown
				//IL_04f0: Unknown result type (might be due to invalid IL or missing references)
				//IL_04f7: Expected Obj, but got Unknown
				//IL_04f7: Unknown result type (might be due to invalid IL or missing references)
				//IL_04fe: Expected Obj, but got Unknown
				//IL_0515: Unknown result type (might be due to invalid IL or missing references)
				//IL_051a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0525: Unknown result type (might be due to invalid IL or missing references)
				//IL_052a: Unknown result type (might be due to invalid IL or missing references)
				//IL_053a: Unknown result type (might be due to invalid IL or missing references)
				//IL_054a: Unknown result type (might be due to invalid IL or missing references)
				//IL_055a: Unknown result type (might be due to invalid IL or missing references)
				//IL_056a: Unknown result type (might be due to invalid IL or missing references)
				//IL_057a: Unknown result type (might be due to invalid IL or missing references)
				//IL_058a: Unknown result type (might be due to invalid IL or missing references)
				//IL_059a: Unknown result type (might be due to invalid IL or missing references)
				//IL_05be: Expected Obj, but got Unknown
				//IL_05b9: Unknown result type (might be due to invalid IL or missing references)
				//IL_05c3: Expected Obj, but got Unknown
				//IL_05c8: Expected Obj, but got Unknown
				//IL_05e6: Unknown result type (might be due to invalid IL or missing references)
				//IL_05eb: Unknown result type (might be due to invalid IL or missing references)
				//IL_05f6: Unknown result type (might be due to invalid IL or missing references)
				//IL_05fb: Unknown result type (might be due to invalid IL or missing references)
				//IL_060b: Unknown result type (might be due to invalid IL or missing references)
				//IL_061b: Unknown result type (might be due to invalid IL or missing references)
				//IL_062b: Unknown result type (might be due to invalid IL or missing references)
				//IL_063b: Unknown result type (might be due to invalid IL or missing references)
				//IL_064b: Unknown result type (might be due to invalid IL or missing references)
				//IL_065b: Unknown result type (might be due to invalid IL or missing references)
				//IL_066b: Unknown result type (might be due to invalid IL or missing references)
				//IL_068f: Expected Obj, but got Unknown
				//IL_068a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0694: Expected Obj, but got Unknown
				//IL_0699: Expected Obj, but got Unknown
				//IL_06b7: Unknown result type (might be due to invalid IL or missing references)
				//IL_06bc: Unknown result type (might be due to invalid IL or missing references)
				//IL_06c7: Unknown result type (might be due to invalid IL or missing references)
				//IL_06cc: Unknown result type (might be due to invalid IL or missing references)
				//IL_06dc: Unknown result type (might be due to invalid IL or missing references)
				//IL_06ec: Unknown result type (might be due to invalid IL or missing references)
				//IL_06fc: Unknown result type (might be due to invalid IL or missing references)
				//IL_070c: Unknown result type (might be due to invalid IL or missing references)
				//IL_071c: Unknown result type (might be due to invalid IL or missing references)
				//IL_072c: Unknown result type (might be due to invalid IL or missing references)
				//IL_073c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0760: Expected Obj, but got Unknown
				//IL_075b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0765: Expected Obj, but got Unknown
				//IL_076a: Expected Obj, but got Unknown
				//IL_0788: Unknown result type (might be due to invalid IL or missing references)
				//IL_078d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0798: Unknown result type (might be due to invalid IL or missing references)
				//IL_079d: Unknown result type (might be due to invalid IL or missing references)
				//IL_07ad: Unknown result type (might be due to invalid IL or missing references)
				//IL_07bd: Unknown result type (might be due to invalid IL or missing references)
				//IL_07cd: Unknown result type (might be due to invalid IL or missing references)
				//IL_07dd: Unknown result type (might be due to invalid IL or missing references)
				//IL_07ed: Unknown result type (might be due to invalid IL or missing references)
				//IL_07fd: Unknown result type (might be due to invalid IL or missing references)
				//IL_080d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0831: Expected Obj, but got Unknown
				//IL_082c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0836: Expected Obj, but got Unknown
				//IL_083b: Expected Obj, but got Unknown
				NameScope val239 = _scope148;
				NameScope val240 = _scope149;
				NameScope val241 = _scope150;
				NameScope val242 = _scope151;
				NameScope val243 = _scope152;
				NameScope val244 = _scope153;
				NameScope val245 = _scope154;
				NameScope val246 = _scope155;
				NameScope val247 = _scope156;
				NameScope val248 = _scope157;
				NameScope val249 = _scope158;
				NameScope val250 = _scope159;
				NameScope val251 = _scope160;
				NameScope val252 = _scope161;
				NameScope val253 = _scope162;
				NameScope val254 = _scope163;
				NameScope val255 = _scope164;
				NameScope val256 = _scope165;
				NameScope val257 = _scope166;
				NameScope val258 = _scope167;
				NameScope val259 = _scope168;
				NameScope val260 = _scope169;
				NameScope val261 = _scope170;
				NameScope val262 = _scope171;
				NameScope val263 = _scope172;
				NameScope val264 = _scope173;
				NameScope val265 = _scope174;
				NameScope val266 = _scope175;
				NameScope val267 = _scope176;
				NameScope val268 = _scope177;
				NameScope val269 = _scope178;
				NameScope val270 = _scope179;
				NameScope val271 = _scope180;
				NameScope val272 = _scope181;
				NameScope val273 = _scope182;
				NameScope val274 = _scope183;
				NameScope val275 = _scope184;
				NameScope val276 = _scope185;
				NameScope val277 = _scope186;
				NameScope val278 = _scope187;
				NameScope val279 = _scope188;
				NameScope val280 = _scope189;
				NameScope val281 = _scope190;
				NameScope val282 = _scope191;
				NameScope val283 = _scope192;
				NameScope val284 = _scope193;
				NameScope val285 = _scope194;
				NameScope val286 = _scope195;
				NameScope val287 = _scope196;
				NameScope val288 = _scope197;
				NameScope val289 = _scope198;
				NameScope val290 = _scope199;
				NameScope val291 = _scope200;
				NameScope val292 = _scope201;
				NameScope val293 = _scope202;
				NameScope val294 = _scope203;
				NameScope val295 = _scope204;
				NameScope val296 = _scope205;
				NameScope val297 = _scope206;
				NameScope val298 = _scope207;
				NameScope val299 = _scope208;
				NameScope val300 = _scope209;
				NameScope val301 = _scope210;
				NameScope val302 = _scope211;
				NameScope val303 = _scope212;
				NameScope val304 = _scope213;
				NameScope val305 = _scope214;
				NameScope val306 = _scope215;
				NameScope val307 = _scope216;
				NameScope val308 = _scope217;
				NameScope val309 = _scope218;
				NameScope val310 = _scope219;
				NameScope val311 = _scope220;
				NameScope val312 = _scope221;
				NameScope val313 = _scope222;
				NameScope val314 = _scope223;
				NameScope val315 = _scope224;
				NameScope val316 = _scope225;
				NameScope val317 = _scope226;
				NameScope val318 = _scope227;
				NameScope val319 = _scope228;
				NameScope val320 = _scope229;
				NameScope val321 = _scope230;
				NameScope val322 = _scope231;
				NameScope val323 = _scope232;
				NameScope val324 = _scope233;
				NameScope val325 = _scope234;
				NameScope val326 = _scope235;
				NameScope val327 = _scope236;
				NameScope val328 = _scope237;
				NameScope val329 = _scope238;
				NameScope val330 = _scope239;
				NameScope val331 = _scope240;
				NameScope val332 = _scope241;
				NameScope val333 = _scope242;
				NameScope val334 = _scope243;
				NameScope val335 = _scope244;
				NameScope val336 = _scope245;
				NameScope val337 = _scope246;
				NameScope val338 = _scope247;
				NameScope val339 = _scope248;
				NameScope val340 = _scope249;
				NameScope val341 = _scope250;
				NameScope val342 = _scope251;
				NameScope val343 = _scope252;
				NameScope val344 = _scope253;
				NameScope val345 = _scope254;
				NameScope val346 = _scope255;
				NameScope val347 = _scope256;
				NameScope val348 = _scope257;
				NameScope val349 = _scope258;
				NameScope val350 = _scope259;
				NameScope val351 = _scope260;
				NameScope val352 = _scope261;
				NameScope val353 = _scope262;
				NameScope val354 = _scope263;
				NameScope val355 = _scope264;
				NameScope val356 = _scope265;
				NameScope val357 = _scope266;
				NameScope val358 = _scope267;
				NameScope val359 = _scope268;
				NameScope val360 = _scope269;
				NameScope val361 = _scope270;
				NameScope val362 = _scope271;
				NameScope val363 = _scope272;
				NameScope val364 = _scope273;
				NameScope val365 = _scope274;
				NameScope val366 = _scope275;
				NameScope val367 = _scope276;
				NameScope val368 = _scope277;
				NameScope val369 = _scope278;
				NameScope val370 = _scope279;
				NameScope val371 = _scope280;
				NameScope val372 = _scope281;
				NameScope val373 = _scope282;
				NameScope val374 = _scope283;
				NameScope val375 = _scope284;
				NameScope val376 = _scope285;
				NameScope val377 = _scope286;
				NameScope val378 = _scope287;
				NameScope val379 = _scope288;
				NameScope val380 = _scope289;
				NameScope val381 = _scope290;
				NameScope val382 = _scope291;
				NameScope val383 = _scope292;
				NameScope val384 = _scope293;
				NameScope val385 = _scope294;
				NameScope val386 = _scope295;
				NameScope val387 = _scope296;
				NameScope val388 = _scope297;
				NameScope val389 = _scope298;
				NameScope val390 = _scope299;
				NameScope val391 = _scope300;
				NameScope val392 = _scope301;
				BindingExtension val393 = new BindingExtension();
				BindingExtension val394 = new BindingExtension();
				BindingExtension val395 = new BindingExtension();
				BindingExtension val396 = new BindingExtension();
				DataTemplate val397 = new DataTemplate();
				UniformItemsLayout val398 = new UniformItemsLayout();
				NameScope val399 = new NameScope();
				NameScope.SetNameScope((BindableObject)(object)val398, (INameScope)(object)val399);
				val393.Path = "Show";
				XamlServiceProvider val400 = new XamlServiceProvider();
				Type? typeFromHandle18 = typeof(IXamlTypeResolver);
				XmlNamespaceResolver val401 = new XmlNamespaceResolver();
				val401.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
				val401.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
				val401.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
				val401.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
				val401.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
				val401.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
				val401.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
				val401.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
				val400.Add(typeFromHandle18, (object)new XamlTypeResolver((IXmlNamespaceResolver)val401, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_9._003CLoadDataTemplate_003E_anonXamlCDataTemplate_10).Assembly));
				BindingBase val402 = ((IMarkupExtension<BindingBase>)(object)val393).ProvideValue((IServiceProvider)val400);
				((BindableObject)val398).SetBinding(VisualElement.IsVisibleProperty, val402);
				val394.Path = "MaxColumns";
				XamlServiceProvider val403 = new XamlServiceProvider();
				Type? typeFromHandle19 = typeof(IXamlTypeResolver);
				XmlNamespaceResolver val404 = new XmlNamespaceResolver();
				val404.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
				val404.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
				val404.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
				val404.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
				val404.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
				val404.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
				val404.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
				val404.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
				val403.Add(typeFromHandle19, (object)new XamlTypeResolver((IXmlNamespaceResolver)val404, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_9._003CLoadDataTemplate_003E_anonXamlCDataTemplate_10).Assembly));
				BindingBase val405 = ((IMarkupExtension<BindingBase>)(object)val394).ProvideValue((IServiceProvider)val403);
				((BindableObject)val398).SetBinding(UniformItemsLayout.MaxColumnsProperty, val405);
				val395.Path = "Column";
				XamlServiceProvider val406 = new XamlServiceProvider();
				Type? typeFromHandle20 = typeof(IXamlTypeResolver);
				XmlNamespaceResolver val407 = new XmlNamespaceResolver();
				val407.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
				val407.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
				val407.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
				val407.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
				val407.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
				val407.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
				val407.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
				val407.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
				val406.Add(typeFromHandle20, (object)new XamlTypeResolver((IXmlNamespaceResolver)val407, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_9._003CLoadDataTemplate_003E_anonXamlCDataTemplate_10).Assembly));
				BindingBase val408 = ((IMarkupExtension<BindingBase>)(object)val395).ProvideValue((IServiceProvider)val406);
				((BindableObject)val398).SetBinding(Grid.ColumnProperty, val408);
				val396.Path = "Categorys";
				XamlServiceProvider val409 = new XamlServiceProvider();
				Type? typeFromHandle21 = typeof(IXamlTypeResolver);
				XmlNamespaceResolver val410 = new XmlNamespaceResolver();
				val410.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
				val410.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
				val410.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
				val410.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
				val410.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
				val410.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
				val410.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
				val410.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
				val409.Add(typeFromHandle21, (object)new XamlTypeResolver((IXmlNamespaceResolver)val410, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_9._003CLoadDataTemplate_003E_anonXamlCDataTemplate_10).Assembly));
				BindingBase val411 = ((IMarkupExtension<BindingBase>)(object)val396).ProvideValue((IServiceProvider)val409);
				((BindableObject)val398).SetBinding(BindableLayout.ItemsSourceProperty, val411);
				NameScope? _scope302 = val239;
				NameScope? _scope303 = val240;
				NameScope? _scope304 = val241;
				NameScope? _scope305 = val242;
				NameScope? _scope306 = val243;
				NameScope? _scope307 = val244;
				NameScope? _scope308 = val245;
				NameScope? _scope309 = val246;
				NameScope? _scope310 = val247;
				NameScope? _scope311 = val248;
				NameScope? _scope312 = val249;
				NameScope? _scope313 = val250;
				NameScope? _scope314 = val251;
				NameScope? _scope315 = val252;
				NameScope? _scope316 = val253;
				NameScope? _scope317 = val254;
				NameScope? _scope318 = val255;
				NameScope? _scope319 = val256;
				NameScope? _scope320 = val257;
				NameScope? _scope321 = val258;
				NameScope? _scope322 = val259;
				NameScope? _scope323 = val260;
				NameScope? _scope324 = val261;
				NameScope? _scope325 = val262;
				NameScope? _scope326 = val263;
				NameScope? _scope327 = val264;
				NameScope? _scope328 = val265;
				NameScope? _scope329 = val266;
				NameScope? _scope330 = val267;
				NameScope? _scope331 = val268;
				NameScope? _scope332 = val269;
				NameScope? _scope333 = val270;
				NameScope? _scope334 = val271;
				NameScope? _scope335 = val272;
				NameScope? _scope336 = val273;
				NameScope? _scope337 = val274;
				NameScope? _scope338 = val275;
				NameScope? _scope339 = val276;
				NameScope? _scope340 = val277;
				NameScope? _scope341 = val278;
				NameScope? _scope342 = val279;
				NameScope? _scope343 = val280;
				NameScope? _scope344 = val281;
				NameScope? _scope345 = val282;
				NameScope? _scope346 = val283;
				NameScope? _scope347 = val284;
				NameScope? _scope348 = val285;
				NameScope? _scope349 = val286;
				NameScope? _scope350 = val287;
				NameScope? _scope351 = val288;
				NameScope? _scope352 = val289;
				NameScope? _scope353 = val290;
				NameScope? _scope354 = val291;
				NameScope? _scope355 = val292;
				NameScope? _scope356 = val293;
				NameScope? _scope357 = val294;
				NameScope? _scope358 = val295;
				NameScope? _scope359 = val296;
				NameScope? _scope360 = val297;
				NameScope? _scope361 = val298;
				NameScope? _scope362 = val299;
				NameScope? _scope363 = val300;
				NameScope? _scope364 = val301;
				NameScope? _scope365 = val302;
				NameScope? _scope366 = val303;
				NameScope? _scope367 = val304;
				NameScope? _scope368 = val305;
				NameScope? _scope369 = val306;
				NameScope? _scope370 = val307;
				NameScope? _scope371 = val308;
				NameScope? _scope372 = val309;
				NameScope? _scope373 = val310;
				NameScope? _scope374 = val311;
				NameScope? _scope375 = val312;
				NameScope? _scope376 = val313;
				NameScope? _scope377 = val314;
				NameScope? _scope378 = val315;
				NameScope? _scope379 = val316;
				NameScope? _scope380 = val317;
				NameScope? _scope381 = val318;
				NameScope? _scope382 = val319;
				NameScope? _scope383 = val320;
				NameScope? _scope384 = val321;
				NameScope? _scope385 = val322;
				NameScope? _scope386 = val323;
				NameScope? _scope387 = val324;
				NameScope? _scope388 = val325;
				NameScope? _scope389 = val326;
				NameScope? _scope390 = val327;
				NameScope? _scope391 = val328;
				NameScope? _scope392 = val329;
				NameScope? _scope393 = val330;
				NameScope? _scope394 = val331;
				NameScope? _scope395 = val332;
				NameScope? _scope396 = val333;
				NameScope? _scope397 = val334;
				NameScope? _scope398 = val335;
				NameScope? _scope399 = val336;
				NameScope? _scope400 = val337;
				NameScope? _scope401 = val338;
				NameScope? _scope402 = val339;
				NameScope? _scope403 = val340;
				NameScope? _scope404 = val341;
				NameScope? _scope405 = val342;
				NameScope? _scope406 = val343;
				NameScope? _scope407 = val344;
				NameScope? _scope408 = val345;
				NameScope? _scope409 = val346;
				NameScope? _scope410 = val347;
				NameScope? _scope411 = val348;
				NameScope? _scope412 = val349;
				NameScope? _scope413 = val350;
				NameScope? _scope414 = val351;
				NameScope? _scope415 = val352;
				NameScope? _scope416 = val353;
				NameScope? _scope417 = val354;
				NameScope? _scope418 = val355;
				NameScope? _scope419 = val356;
				NameScope? _scope420 = val357;
				NameScope? _scope421 = val358;
				NameScope? _scope422 = val359;
				NameScope? _scope423 = val360;
				NameScope? _scope424 = val361;
				NameScope? _scope425 = val362;
				NameScope? _scope426 = val363;
				NameScope? _scope427 = val364;
				NameScope? _scope428 = val365;
				NameScope? _scope429 = val366;
				NameScope? _scope430 = val367;
				NameScope? _scope431 = val368;
				NameScope? _scope432 = val369;
				NameScope? _scope433 = val370;
				NameScope? _scope434 = val371;
				NameScope? _scope435 = val372;
				NameScope? _scope436 = val373;
				NameScope? _scope437 = val374;
				NameScope? _scope438 = val375;
				NameScope? _scope439 = val376;
				NameScope? _scope440 = val377;
				NameScope? _scope441 = val378;
				NameScope? _scope442 = val379;
				NameScope? _scope443 = val380;
				NameScope? _scope444 = val381;
				NameScope? _scope445 = val382;
				NameScope? _scope446 = val383;
				NameScope? _scope447 = val384;
				NameScope? _scope448 = val385;
				NameScope? _scope449 = val386;
				NameScope? _scope450 = val387;
				NameScope? _scope451 = val388;
				NameScope? _scope452 = val389;
				NameScope? _scope453 = val390;
				NameScope? _scope454 = val391;
				NameScope? _scope455 = val392;
				NameScope? _scope456 = val399;
				NameScope? _scope457 = val399;
				NameScope? _scope458 = val399;
				NameScope? _scope459 = val399;
				NameScope? _scope460 = val399;
				NameScope? _scope461 = val399;
				NameScope? _scope462 = val399;
				NameScope? _scope463 = val399;
				NameScope? _scope464 = val399;
				NameScope? _scope465 = val399;
				int length2;
				object[] array6 = new object[(length2 = parentValues2.Length) + 2];
				Array.Copy(parentValues2, 0, array6, 2, length2);
				array6[0] = val397;
				array6[1] = val398;
				object?[]? parentValues3 = array6;
				Tool_TiaoMa? root3 = root2;
				((ElementTemplate)val397).LoadTemplate = () =>
				{
					//IL_051d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0524: Expected Obj, but got Unknown
					//IL_052b: Unknown result type (might be due to invalid IL or missing references)
					//IL_0532: Expected Obj, but got Unknown
					//IL_053d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0542: Unknown result type (might be due to invalid IL or missing references)
					//IL_054d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0552: Unknown result type (might be due to invalid IL or missing references)
					//IL_0562: Unknown result type (might be due to invalid IL or missing references)
					//IL_0572: Unknown result type (might be due to invalid IL or missing references)
					//IL_0582: Unknown result type (might be due to invalid IL or missing references)
					//IL_0592: Unknown result type (might be due to invalid IL or missing references)
					//IL_05a2: Unknown result type (might be due to invalid IL or missing references)
					//IL_05b2: Unknown result type (might be due to invalid IL or missing references)
					//IL_05c2: Unknown result type (might be due to invalid IL or missing references)
					//IL_05e6: Expected Obj, but got Unknown
					//IL_05e1: Unknown result type (might be due to invalid IL or missing references)
					//IL_05eb: Expected Obj, but got Unknown
					//IL_05f0: Expected Obj, but got Unknown
					NameScope val412 = _scope302;
					NameScope val413 = _scope303;
					NameScope val414 = _scope304;
					NameScope val415 = _scope305;
					NameScope val416 = _scope306;
					NameScope val417 = _scope307;
					NameScope val418 = _scope308;
					NameScope val419 = _scope309;
					NameScope val420 = _scope310;
					NameScope val421 = _scope311;
					NameScope val422 = _scope312;
					NameScope val423 = _scope313;
					NameScope val424 = _scope314;
					NameScope val425 = _scope315;
					NameScope val426 = _scope316;
					NameScope val427 = _scope317;
					NameScope val428 = _scope318;
					NameScope val429 = _scope319;
					NameScope val430 = _scope320;
					NameScope val431 = _scope321;
					NameScope val432 = _scope322;
					NameScope val433 = _scope323;
					NameScope val434 = _scope324;
					NameScope val435 = _scope325;
					NameScope val436 = _scope326;
					NameScope val437 = _scope327;
					NameScope val438 = _scope328;
					NameScope val439 = _scope329;
					NameScope val440 = _scope330;
					NameScope val441 = _scope331;
					NameScope val442 = _scope332;
					NameScope val443 = _scope333;
					NameScope val444 = _scope334;
					NameScope val445 = _scope335;
					NameScope val446 = _scope336;
					NameScope val447 = _scope337;
					NameScope val448 = _scope338;
					NameScope val449 = _scope339;
					NameScope val450 = _scope340;
					NameScope val451 = _scope341;
					NameScope val452 = _scope342;
					NameScope val453 = _scope343;
					NameScope val454 = _scope344;
					NameScope val455 = _scope345;
					NameScope val456 = _scope346;
					NameScope val457 = _scope347;
					NameScope val458 = _scope348;
					NameScope val459 = _scope349;
					NameScope val460 = _scope350;
					NameScope val461 = _scope351;
					NameScope val462 = _scope352;
					NameScope val463 = _scope353;
					NameScope val464 = _scope354;
					NameScope val465 = _scope355;
					NameScope val466 = _scope356;
					NameScope val467 = _scope357;
					NameScope val468 = _scope358;
					NameScope val469 = _scope359;
					NameScope val470 = _scope360;
					NameScope val471 = _scope361;
					NameScope val472 = _scope362;
					NameScope val473 = _scope363;
					NameScope val474 = _scope364;
					NameScope val475 = _scope365;
					NameScope val476 = _scope366;
					NameScope val477 = _scope367;
					NameScope val478 = _scope368;
					NameScope val479 = _scope369;
					NameScope val480 = _scope370;
					NameScope val481 = _scope371;
					NameScope val482 = _scope372;
					NameScope val483 = _scope373;
					NameScope val484 = _scope374;
					NameScope val485 = _scope375;
					NameScope val486 = _scope376;
					NameScope val487 = _scope377;
					NameScope val488 = _scope378;
					NameScope val489 = _scope379;
					NameScope val490 = _scope380;
					NameScope val491 = _scope381;
					NameScope val492 = _scope382;
					NameScope val493 = _scope383;
					NameScope val494 = _scope384;
					NameScope val495 = _scope385;
					NameScope val496 = _scope386;
					NameScope val497 = _scope387;
					NameScope val498 = _scope388;
					NameScope val499 = _scope389;
					NameScope val500 = _scope390;
					NameScope val501 = _scope391;
					NameScope val502 = _scope392;
					NameScope val503 = _scope393;
					NameScope val504 = _scope394;
					NameScope val505 = _scope395;
					NameScope val506 = _scope396;
					NameScope val507 = _scope397;
					NameScope val508 = _scope398;
					NameScope val509 = _scope399;
					NameScope val510 = _scope400;
					NameScope val511 = _scope401;
					NameScope val512 = _scope402;
					NameScope val513 = _scope403;
					NameScope val514 = _scope404;
					NameScope val515 = _scope405;
					NameScope val516 = _scope406;
					NameScope val517 = _scope407;
					NameScope val518 = _scope408;
					NameScope val519 = _scope409;
					NameScope val520 = _scope410;
					NameScope val521 = _scope411;
					NameScope val522 = _scope412;
					NameScope val523 = _scope413;
					NameScope val524 = _scope414;
					NameScope val525 = _scope415;
					NameScope val526 = _scope416;
					NameScope val527 = _scope417;
					NameScope val528 = _scope418;
					NameScope val529 = _scope419;
					NameScope val530 = _scope420;
					NameScope val531 = _scope421;
					NameScope val532 = _scope422;
					NameScope val533 = _scope423;
					NameScope val534 = _scope424;
					NameScope val535 = _scope425;
					NameScope val536 = _scope426;
					NameScope val537 = _scope427;
					NameScope val538 = _scope428;
					NameScope val539 = _scope429;
					NameScope val540 = _scope430;
					NameScope val541 = _scope431;
					NameScope val542 = _scope432;
					NameScope val543 = _scope433;
					NameScope val544 = _scope434;
					NameScope val545 = _scope435;
					NameScope val546 = _scope436;
					NameScope val547 = _scope437;
					NameScope val548 = _scope438;
					NameScope val549 = _scope439;
					NameScope val550 = _scope440;
					NameScope val551 = _scope441;
					NameScope val552 = _scope442;
					NameScope val553 = _scope443;
					NameScope val554 = _scope444;
					NameScope val555 = _scope445;
					NameScope val556 = _scope446;
					NameScope val557 = _scope447;
					NameScope val558 = _scope448;
					NameScope val559 = _scope449;
					NameScope val560 = _scope450;
					NameScope val561 = _scope451;
					NameScope val562 = _scope452;
					NameScope val563 = _scope453;
					NameScope val564 = _scope454;
					NameScope val565 = _scope455;
					NameScope val566 = _scope456;
					NameScope val567 = _scope457;
					NameScope val568 = _scope458;
					NameScope val569 = _scope459;
					NameScope val570 = _scope460;
					NameScope val571 = _scope461;
					NameScope val572 = _scope462;
					NameScope val573 = _scope463;
					NameScope val574 = _scope464;
					NameScope val575 = _scope465;
					BindingExtension val576 = new BindingExtension();
					CategoryView_TiaoMa categoryView_TiaoMa = new CategoryView_TiaoMa();
					NameScope val577 = new NameScope();
					NameScope.SetNameScope((BindableObject)(object)categoryView_TiaoMa, (INameScope)(object)val577);
					XamlServiceProvider val578 = new XamlServiceProvider();
					Type? typeFromHandle22 = typeof(IXamlTypeResolver);
					XmlNamespaceResolver val579 = new XmlNamespaceResolver();
					val579.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
					val579.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
					val579.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
					val579.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
					val579.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
					val579.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
					val579.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
					val579.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
					val578.Add(typeFromHandle22, (object)new XamlTypeResolver((IXmlNamespaceResolver)val579, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_9._003CLoadDataTemplate_003E_anonXamlCDataTemplate_10._003CLoadDataTemplate_003E_anonXamlCDataTemplate_11).Assembly));
					BindingBase val580 = ((IMarkupExtension<BindingBase>)(object)val576).ProvideValue((IServiceProvider)val578);
					((BindableObject)categoryView_TiaoMa).SetBinding(BindableObject.BindingContextProperty, val580);
					return categoryView_TiaoMa;
				};
				((BindableObject)val398).SetValue(BindableLayout.ItemTemplateProperty, (object)val397);
				return val398;
			};
			((BindableObject)val231).SetValue(BindableLayout.ItemTemplateProperty, (object)val230);
			return val231;
		};
		((BindableObject)val33).SetValue(ItemsView.ItemTemplateProperty, (object)val32);
		((Layout)val34).Children.Add((IView)(object)val33);
		// 兜底：万一某台小屏上总高度还是超了，用 ScrollView 让它能滑动看到全部，
		// 而不是像之前那样把下半截裁掉/变成 0 高。
		ScrollView val33scroll = new ScrollView
		{
			Orientation = ScrollOrientation.Vertical,
			Content = val34
		};
		((BindableObject)tool_TiaoMa).SetValue(ContentView.ContentProperty, (object)val33scroll);
	}
}
