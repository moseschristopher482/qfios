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

[XamlFilePath("mvcs\\view\\componts\\tm_tool\\tool_mode\\Tool_SaiXuan.xaml")]
public class Tool_SaiXuan : ContentView, I_ToolMode
{
	[CompilerGenerated]
	internal sealed class _003CInitializeComponent_003E_anonXamlCDataTemplate_6
	{
		[CompilerGenerated]
		internal sealed class _003CLoadDataTemplate_003E_anonXamlCDataTemplate_7
		{
			[CompilerGenerated]
			internal sealed class _003CLoadDataTemplate_003E_anonXamlCDataTemplate_8
			{
				internal object?[]? parentValues;

				internal Tool_SaiXuan? root;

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

				internal object? LoadDataTemplate()
				{
					//IL_041d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0424: Expected Obj, but got Unknown
					//IL_042b: Unknown result type (might be due to invalid IL or missing references)
					//IL_0432: Expected Obj, but got Unknown
					//IL_043d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0442: Unknown result type (might be due to invalid IL or missing references)
					//IL_044d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0452: Unknown result type (might be due to invalid IL or missing references)
					//IL_0462: Unknown result type (might be due to invalid IL or missing references)
					//IL_0472: Unknown result type (might be due to invalid IL or missing references)
					//IL_0482: Unknown result type (might be due to invalid IL or missing references)
					//IL_0492: Unknown result type (might be due to invalid IL or missing references)
					//IL_04a2: Unknown result type (might be due to invalid IL or missing references)
					//IL_04b2: Unknown result type (might be due to invalid IL or missing references)
					//IL_04d6: Expected Obj, but got Unknown
					//IL_04d1: Unknown result type (might be due to invalid IL or missing references)
					//IL_04db: Expected Obj, but got Unknown
					//IL_04e0: Expected Obj, but got Unknown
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
					BindingExtension val133 = new BindingExtension();
					CategoryView_SaiXuan categoryView_SaiXuan = new CategoryView_SaiXuan();
					NameScope val134 = new NameScope();
					NameScope.SetNameScope((BindableObject)(object)categoryView_SaiXuan, (INameScope)(object)val134);
					XamlServiceProvider val135 = new XamlServiceProvider();
					Type? typeFromHandle = typeof(IXamlTypeResolver);
					XmlNamespaceResolver val136 = new XmlNamespaceResolver();
					val136.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
					val136.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
					val136.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
					val136.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
					val136.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
					val136.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
					val136.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
					val135.Add(typeFromHandle, (object)new XamlTypeResolver((IXmlNamespaceResolver)val136, typeof(_003CLoadDataTemplate_003E_anonXamlCDataTemplate_8).Assembly));
					BindingBase val137 = ((IMarkupExtension<BindingBase>)(object)val133).ProvideValue((IServiceProvider)val135);
					((BindableObject)categoryView_SaiXuan).SetBinding(BindableObject.BindingContextProperty, val137);
					return categoryView_SaiXuan;
				}
			}

			internal object?[]? parentValues;

			internal Tool_SaiXuan? root;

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

			internal object? LoadDataTemplate()
			{
				//IL_03cd: Unknown result type (might be due to invalid IL or missing references)
				//IL_03d4: Expected Obj, but got Unknown
				//IL_03d4: Unknown result type (might be due to invalid IL or missing references)
				//IL_03db: Expected Obj, but got Unknown
				//IL_03db: Unknown result type (might be due to invalid IL or missing references)
				//IL_03e2: Expected Obj, but got Unknown
				//IL_03e2: Unknown result type (might be due to invalid IL or missing references)
				//IL_03e9: Expected Obj, but got Unknown
				//IL_03e9: Unknown result type (might be due to invalid IL or missing references)
				//IL_03f0: Expected Obj, but got Unknown
				//IL_03f0: Unknown result type (might be due to invalid IL or missing references)
				//IL_03f7: Expected Obj, but got Unknown
				//IL_03f7: Unknown result type (might be due to invalid IL or missing references)
				//IL_03fe: Expected Obj, but got Unknown
				//IL_0415: Unknown result type (might be due to invalid IL or missing references)
				//IL_041a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0425: Unknown result type (might be due to invalid IL or missing references)
				//IL_042a: Unknown result type (might be due to invalid IL or missing references)
				//IL_043a: Unknown result type (might be due to invalid IL or missing references)
				//IL_044a: Unknown result type (might be due to invalid IL or missing references)
				//IL_045a: Unknown result type (might be due to invalid IL or missing references)
				//IL_046a: Unknown result type (might be due to invalid IL or missing references)
				//IL_047a: Unknown result type (might be due to invalid IL or missing references)
				//IL_048a: Unknown result type (might be due to invalid IL or missing references)
				//IL_04ae: Expected Obj, but got Unknown
				//IL_04a9: Unknown result type (might be due to invalid IL or missing references)
				//IL_04b3: Expected Obj, but got Unknown
				//IL_04b8: Expected Obj, but got Unknown
				//IL_04d6: Unknown result type (might be due to invalid IL or missing references)
				//IL_04db: Unknown result type (might be due to invalid IL or missing references)
				//IL_04e6: Unknown result type (might be due to invalid IL or missing references)
				//IL_04eb: Unknown result type (might be due to invalid IL or missing references)
				//IL_04fb: Unknown result type (might be due to invalid IL or missing references)
				//IL_050b: Unknown result type (might be due to invalid IL or missing references)
				//IL_051b: Unknown result type (might be due to invalid IL or missing references)
				//IL_052b: Unknown result type (might be due to invalid IL or missing references)
				//IL_053b: Unknown result type (might be due to invalid IL or missing references)
				//IL_054b: Unknown result type (might be due to invalid IL or missing references)
				//IL_056f: Expected Obj, but got Unknown
				//IL_056a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0574: Expected Obj, but got Unknown
				//IL_0579: Expected Obj, but got Unknown
				//IL_0597: Unknown result type (might be due to invalid IL or missing references)
				//IL_059c: Unknown result type (might be due to invalid IL or missing references)
				//IL_05a7: Unknown result type (might be due to invalid IL or missing references)
				//IL_05ac: Unknown result type (might be due to invalid IL or missing references)
				//IL_05bc: Unknown result type (might be due to invalid IL or missing references)
				//IL_05cc: Unknown result type (might be due to invalid IL or missing references)
				//IL_05dc: Unknown result type (might be due to invalid IL or missing references)
				//IL_05ec: Unknown result type (might be due to invalid IL or missing references)
				//IL_05fc: Unknown result type (might be due to invalid IL or missing references)
				//IL_060c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0630: Expected Obj, but got Unknown
				//IL_062b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0635: Expected Obj, but got Unknown
				//IL_063a: Expected Obj, but got Unknown
				//IL_0658: Unknown result type (might be due to invalid IL or missing references)
				//IL_065d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0668: Unknown result type (might be due to invalid IL or missing references)
				//IL_066d: Unknown result type (might be due to invalid IL or missing references)
				//IL_067d: Unknown result type (might be due to invalid IL or missing references)
				//IL_068d: Unknown result type (might be due to invalid IL or missing references)
				//IL_069d: Unknown result type (might be due to invalid IL or missing references)
				//IL_06ad: Unknown result type (might be due to invalid IL or missing references)
				//IL_06bd: Unknown result type (might be due to invalid IL or missing references)
				//IL_06cd: Unknown result type (might be due to invalid IL or missing references)
				//IL_06f1: Expected Obj, but got Unknown
				//IL_06ec: Unknown result type (might be due to invalid IL or missing references)
				//IL_06f6: Expected Obj, but got Unknown
				//IL_06fb: Expected Obj, but got Unknown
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
				BindingExtension val123 = new BindingExtension();
				BindingExtension val124 = new BindingExtension();
				BindingExtension val125 = new BindingExtension();
				BindingExtension val126 = new BindingExtension();
				DataTemplate val127 = new DataTemplate();
				UniformItemsLayout val128 = new UniformItemsLayout();
				NameScope val129 = new NameScope();
				NameScope.SetNameScope((BindableObject)(object)val128, (INameScope)(object)val129);
				val123.Path = "Show";
				XamlServiceProvider val130 = new XamlServiceProvider();
				Type? typeFromHandle = typeof(IXamlTypeResolver);
				XmlNamespaceResolver val131 = new XmlNamespaceResolver();
				val131.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
				val131.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
				val131.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
				val131.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
				val131.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
				val131.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
				val131.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
				val130.Add(typeFromHandle, (object)new XamlTypeResolver((IXmlNamespaceResolver)val131, typeof(_003CLoadDataTemplate_003E_anonXamlCDataTemplate_7).Assembly));
				BindingBase val132 = ((IMarkupExtension<BindingBase>)(object)val123).ProvideValue((IServiceProvider)val130);
				((BindableObject)val128).SetBinding(VisualElement.IsVisibleProperty, val132);
				val124.Path = "MaxColumns";
				XamlServiceProvider val133 = new XamlServiceProvider();
				Type? typeFromHandle2 = typeof(IXamlTypeResolver);
				XmlNamespaceResolver val134 = new XmlNamespaceResolver();
				val134.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
				val134.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
				val134.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
				val134.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
				val134.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
				val134.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
				val134.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
				val133.Add(typeFromHandle2, (object)new XamlTypeResolver((IXmlNamespaceResolver)val134, typeof(_003CLoadDataTemplate_003E_anonXamlCDataTemplate_7).Assembly));
				BindingBase val135 = ((IMarkupExtension<BindingBase>)(object)val124).ProvideValue((IServiceProvider)val133);
				((BindableObject)val128).SetBinding(UniformItemsLayout.MaxColumnsProperty, val135);
				val125.Path = "Column";
				XamlServiceProvider val136 = new XamlServiceProvider();
				Type? typeFromHandle3 = typeof(IXamlTypeResolver);
				XmlNamespaceResolver val137 = new XmlNamespaceResolver();
				val137.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
				val137.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
				val137.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
				val137.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
				val137.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
				val137.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
				val137.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
				val136.Add(typeFromHandle3, (object)new XamlTypeResolver((IXmlNamespaceResolver)val137, typeof(_003CLoadDataTemplate_003E_anonXamlCDataTemplate_7).Assembly));
				BindingBase val138 = ((IMarkupExtension<BindingBase>)(object)val125).ProvideValue((IServiceProvider)val136);
				((BindableObject)val128).SetBinding(Grid.ColumnProperty, val138);
				val126.Path = "Categorys";
				XamlServiceProvider val139 = new XamlServiceProvider();
				Type? typeFromHandle4 = typeof(IXamlTypeResolver);
				XmlNamespaceResolver val140 = new XmlNamespaceResolver();
				val140.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
				val140.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
				val140.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
				val140.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
				val140.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
				val140.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
				val140.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
				val139.Add(typeFromHandle4, (object)new XamlTypeResolver((IXmlNamespaceResolver)val140, typeof(_003CLoadDataTemplate_003E_anonXamlCDataTemplate_7).Assembly));
				BindingBase val141 = ((IMarkupExtension<BindingBase>)(object)val126).ProvideValue((IServiceProvider)val139);
				((BindableObject)val128).SetBinding(BindableLayout.ItemsSourceProperty, val141);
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
				NameScope? _scope122 = val129;
				NameScope? _scope123 = val129;
				NameScope? _scope124 = val129;
				NameScope? _scope125 = val129;
				NameScope? _scope126 = val129;
				NameScope? _scope127 = val129;
				NameScope? _scope128 = val129;
				NameScope? _scope129 = val129;
				NameScope? _scope130 = val129;
				NameScope? _scope131 = val129;
				int length;
				object[] array = new object[(length = this.parentValues.Length) + 2];
				Array.Copy(this.parentValues, 0, array, 2, length);
				array[0] = val127;
				array[1] = val128;
				object?[]? parentValues = array;
				Tool_SaiXuan? root = this.root;
				((ElementTemplate)val127).LoadTemplate = () =>
				{
					//IL_041d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0424: Expected Obj, but got Unknown
					//IL_042b: Unknown result type (might be due to invalid IL or missing references)
					//IL_0432: Expected Obj, but got Unknown
					//IL_043d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0442: Unknown result type (might be due to invalid IL or missing references)
					//IL_044d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0452: Unknown result type (might be due to invalid IL or missing references)
					//IL_0462: Unknown result type (might be due to invalid IL or missing references)
					//IL_0472: Unknown result type (might be due to invalid IL or missing references)
					//IL_0482: Unknown result type (might be due to invalid IL or missing references)
					//IL_0492: Unknown result type (might be due to invalid IL or missing references)
					//IL_04a2: Unknown result type (might be due to invalid IL or missing references)
					//IL_04b2: Unknown result type (might be due to invalid IL or missing references)
					//IL_04d6: Expected Obj, but got Unknown
					//IL_04d1: Unknown result type (might be due to invalid IL or missing references)
					//IL_04db: Expected Obj, but got Unknown
					//IL_04e0: Expected Obj, but got Unknown
					NameScope val142 = _scope0;
					NameScope val143 = _scope1;
					NameScope val144 = _scope2;
					NameScope val145 = _scope3;
					NameScope val146 = _scope4;
					NameScope val147 = _scope5;
					NameScope val148 = _scope6;
					NameScope val149 = _scope7;
					NameScope val150 = _scope8;
					NameScope val151 = _scope9;
					NameScope val152 = _scope10;
					NameScope val153 = _scope11;
					NameScope val154 = _scope12;
					NameScope val155 = _scope13;
					NameScope val156 = _scope14;
					NameScope val157 = _scope15;
					NameScope val158 = _scope16;
					NameScope val159 = _scope17;
					NameScope val160 = _scope18;
					NameScope val161 = _scope19;
					NameScope val162 = _scope20;
					NameScope val163 = _scope21;
					NameScope val164 = _scope22;
					NameScope val165 = _scope23;
					NameScope val166 = _scope24;
					NameScope val167 = _scope25;
					NameScope val168 = _scope26;
					NameScope val169 = _scope27;
					NameScope val170 = _scope28;
					NameScope val171 = _scope29;
					NameScope val172 = _scope30;
					NameScope val173 = _scope31;
					NameScope val174 = _scope32;
					NameScope val175 = _scope33;
					NameScope val176 = _scope34;
					NameScope val177 = _scope35;
					NameScope val178 = _scope36;
					NameScope val179 = _scope37;
					NameScope val180 = _scope38;
					NameScope val181 = _scope39;
					NameScope val182 = _scope40;
					NameScope val183 = _scope41;
					NameScope val184 = _scope42;
					NameScope val185 = _scope43;
					NameScope val186 = _scope44;
					NameScope val187 = _scope45;
					NameScope val188 = _scope46;
					NameScope val189 = _scope47;
					NameScope val190 = _scope48;
					NameScope val191 = _scope49;
					NameScope val192 = _scope50;
					NameScope val193 = _scope51;
					NameScope val194 = _scope52;
					NameScope val195 = _scope53;
					NameScope val196 = _scope54;
					NameScope val197 = _scope55;
					NameScope val198 = _scope56;
					NameScope val199 = _scope57;
					NameScope val200 = _scope58;
					NameScope val201 = _scope59;
					NameScope val202 = _scope60;
					NameScope val203 = _scope61;
					NameScope val204 = _scope62;
					NameScope val205 = _scope63;
					NameScope val206 = _scope64;
					NameScope val207 = _scope65;
					NameScope val208 = _scope66;
					NameScope val209 = _scope67;
					NameScope val210 = _scope68;
					NameScope val211 = _scope69;
					NameScope val212 = _scope70;
					NameScope val213 = _scope71;
					NameScope val214 = _scope72;
					NameScope val215 = _scope73;
					NameScope val216 = _scope74;
					NameScope val217 = _scope75;
					NameScope val218 = _scope76;
					NameScope val219 = _scope77;
					NameScope val220 = _scope78;
					NameScope val221 = _scope79;
					NameScope val222 = _scope80;
					NameScope val223 = _scope81;
					NameScope val224 = _scope82;
					NameScope val225 = _scope83;
					NameScope val226 = _scope84;
					NameScope val227 = _scope85;
					NameScope val228 = _scope86;
					NameScope val229 = _scope87;
					NameScope val230 = _scope88;
					NameScope val231 = _scope89;
					NameScope val232 = _scope90;
					NameScope val233 = _scope91;
					NameScope val234 = _scope92;
					NameScope val235 = _scope93;
					NameScope val236 = _scope94;
					NameScope val237 = _scope95;
					NameScope val238 = _scope96;
					NameScope val239 = _scope97;
					NameScope val240 = _scope98;
					NameScope val241 = _scope99;
					NameScope val242 = _scope100;
					NameScope val243 = _scope101;
					NameScope val244 = _scope102;
					NameScope val245 = _scope103;
					NameScope val246 = _scope104;
					NameScope val247 = _scope105;
					NameScope val248 = _scope106;
					NameScope val249 = _scope107;
					NameScope val250 = _scope108;
					NameScope val251 = _scope109;
					NameScope val252 = _scope110;
					NameScope val253 = _scope111;
					NameScope val254 = _scope112;
					NameScope val255 = _scope113;
					NameScope val256 = _scope114;
					NameScope val257 = _scope115;
					NameScope val258 = _scope116;
					NameScope val259 = _scope117;
					NameScope val260 = _scope118;
					NameScope val261 = _scope119;
					NameScope val262 = _scope120;
					NameScope val263 = _scope121;
					NameScope val264 = _scope122;
					NameScope val265 = _scope123;
					NameScope val266 = _scope124;
					NameScope val267 = _scope125;
					NameScope val268 = _scope126;
					NameScope val269 = _scope127;
					NameScope val270 = _scope128;
					NameScope val271 = _scope129;
					NameScope val272 = _scope130;
					NameScope val273 = _scope131;
					BindingExtension val274 = new BindingExtension();
					CategoryView_SaiXuan categoryView_SaiXuan = new CategoryView_SaiXuan();
					NameScope val275 = new NameScope();
					NameScope.SetNameScope((BindableObject)(object)categoryView_SaiXuan, (INameScope)(object)val275);
					XamlServiceProvider val276 = new XamlServiceProvider();
					Type? typeFromHandle5 = typeof(IXamlTypeResolver);
					XmlNamespaceResolver val277 = new XmlNamespaceResolver();
					val277.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
					val277.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
					val277.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
					val277.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
					val277.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
					val277.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
					val277.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
					val276.Add(typeFromHandle5, (object)new XamlTypeResolver((IXmlNamespaceResolver)val277, typeof(_003CLoadDataTemplate_003E_anonXamlCDataTemplate_8).Assembly));
					BindingBase val278 = ((IMarkupExtension<BindingBase>)(object)val274).ProvideValue((IServiceProvider)val276);
					((BindableObject)categoryView_SaiXuan).SetBinding(BindableObject.BindingContextProperty, val278);
					return categoryView_SaiXuan;
				};
				((BindableObject)val128).SetValue(BindableLayout.ItemTemplateProperty, (object)val127);
				return val128;
			}
		}

		internal object?[]? parentValues;

		internal Tool_SaiXuan? root;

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

		internal object? LoadDataTemplate()
		{
			//IL_039d: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a4: Expected Obj, but got Unknown
			//IL_03a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ab: Expected Obj, but got Unknown
			//IL_03ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b2: Expected Obj, but got Unknown
			//IL_03b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b9: Expected Obj, but got Unknown
			//IL_03b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c0: Expected Obj, but got Unknown
			//IL_03d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_03dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_03fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_040c: Unknown result type (might be due to invalid IL or missing references)
			//IL_041c: Unknown result type (might be due to invalid IL or missing references)
			//IL_042c: Unknown result type (might be due to invalid IL or missing references)
			//IL_043c: Unknown result type (might be due to invalid IL or missing references)
			//IL_044c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0470: Expected Obj, but got Unknown
			//IL_046b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0475: Expected Obj, but got Unknown
			//IL_047a: Expected Obj, but got Unknown
			//IL_0498: Unknown result type (might be due to invalid IL or missing references)
			//IL_049d: Unknown result type (might be due to invalid IL or missing references)
			//IL_04a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_04bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_04cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_04dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_04fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_050d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0531: Expected Obj, but got Unknown
			//IL_052c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0536: Expected Obj, but got Unknown
			//IL_053b: Expected Obj, but got Unknown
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
			BindingExtension val117 = new BindingExtension();
			BindingExtension val118 = new BindingExtension();
			DataTemplate val119 = new DataTemplate();
			Grid val120 = new Grid();
			NameScope val121 = new NameScope();
			NameScope.SetNameScope((BindableObject)(object)val120, (INameScope)(object)val121);
			val117.Path = "ColumnDefinitions";
			XamlServiceProvider val122 = new XamlServiceProvider();
			Type? typeFromHandle = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val123 = new XmlNamespaceResolver();
			val123.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val123.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val123.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
			val123.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			val123.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
			val123.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
			val123.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
			val122.Add(typeFromHandle, (object)new XamlTypeResolver((IXmlNamespaceResolver)val123, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_6).Assembly));
			BindingBase val124 = ((IMarkupExtension<BindingBase>)(object)val117).ProvideValue((IServiceProvider)val122);
			((BindableObject)val120).SetBinding(Grid.ColumnDefinitionsProperty, val124);
			val118.Path = "CategorySelectedInfos";
			XamlServiceProvider val125 = new XamlServiceProvider();
			Type? typeFromHandle2 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val126 = new XmlNamespaceResolver();
			val126.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val126.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val126.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
			val126.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			val126.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
			val126.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
			val126.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
			val125.Add(typeFromHandle2, (object)new XamlTypeResolver((IXmlNamespaceResolver)val126, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_6).Assembly));
			BindingBase val127 = ((IMarkupExtension<BindingBase>)(object)val118).ProvideValue((IServiceProvider)val125);
			((BindableObject)val120).SetBinding(BindableLayout.ItemsSourceProperty, val127);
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
			NameScope? _scope116 = val121;
			NameScope? _scope117 = val121;
			NameScope? _scope118 = val121;
			NameScope? _scope119 = val121;
			NameScope? _scope120 = val121;
			NameScope? _scope121 = val121;
			int length;
			object[] array = new object[(length = this.parentValues.Length) + 2];
			Array.Copy(this.parentValues, 0, array, 2, length);
			array[0] = val119;
			array[1] = val120;
			object?[]? parentValues = array;
			Tool_SaiXuan? root = this.root;
			((ElementTemplate)val119).LoadTemplate = () =>
			{
				//IL_03cd: Unknown result type (might be due to invalid IL or missing references)
				//IL_03d4: Expected Obj, but got Unknown
				//IL_03d4: Unknown result type (might be due to invalid IL or missing references)
				//IL_03db: Expected Obj, but got Unknown
				//IL_03db: Unknown result type (might be due to invalid IL or missing references)
				//IL_03e2: Expected Obj, but got Unknown
				//IL_03e2: Unknown result type (might be due to invalid IL or missing references)
				//IL_03e9: Expected Obj, but got Unknown
				//IL_03e9: Unknown result type (might be due to invalid IL or missing references)
				//IL_03f0: Expected Obj, but got Unknown
				//IL_03f0: Unknown result type (might be due to invalid IL or missing references)
				//IL_03f7: Expected Obj, but got Unknown
				//IL_03f7: Unknown result type (might be due to invalid IL or missing references)
				//IL_03fe: Expected Obj, but got Unknown
				//IL_0415: Unknown result type (might be due to invalid IL or missing references)
				//IL_041a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0425: Unknown result type (might be due to invalid IL or missing references)
				//IL_042a: Unknown result type (might be due to invalid IL or missing references)
				//IL_043a: Unknown result type (might be due to invalid IL or missing references)
				//IL_044a: Unknown result type (might be due to invalid IL or missing references)
				//IL_045a: Unknown result type (might be due to invalid IL or missing references)
				//IL_046a: Unknown result type (might be due to invalid IL or missing references)
				//IL_047a: Unknown result type (might be due to invalid IL or missing references)
				//IL_048a: Unknown result type (might be due to invalid IL or missing references)
				//IL_04ae: Expected Obj, but got Unknown
				//IL_04a9: Unknown result type (might be due to invalid IL or missing references)
				//IL_04b3: Expected Obj, but got Unknown
				//IL_04b8: Expected Obj, but got Unknown
				//IL_04d6: Unknown result type (might be due to invalid IL or missing references)
				//IL_04db: Unknown result type (might be due to invalid IL or missing references)
				//IL_04e6: Unknown result type (might be due to invalid IL or missing references)
				//IL_04eb: Unknown result type (might be due to invalid IL or missing references)
				//IL_04fb: Unknown result type (might be due to invalid IL or missing references)
				//IL_050b: Unknown result type (might be due to invalid IL or missing references)
				//IL_051b: Unknown result type (might be due to invalid IL or missing references)
				//IL_052b: Unknown result type (might be due to invalid IL or missing references)
				//IL_053b: Unknown result type (might be due to invalid IL or missing references)
				//IL_054b: Unknown result type (might be due to invalid IL or missing references)
				//IL_056f: Expected Obj, but got Unknown
				//IL_056a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0574: Expected Obj, but got Unknown
				//IL_0579: Expected Obj, but got Unknown
				//IL_0597: Unknown result type (might be due to invalid IL or missing references)
				//IL_059c: Unknown result type (might be due to invalid IL or missing references)
				//IL_05a7: Unknown result type (might be due to invalid IL or missing references)
				//IL_05ac: Unknown result type (might be due to invalid IL or missing references)
				//IL_05bc: Unknown result type (might be due to invalid IL or missing references)
				//IL_05cc: Unknown result type (might be due to invalid IL or missing references)
				//IL_05dc: Unknown result type (might be due to invalid IL or missing references)
				//IL_05ec: Unknown result type (might be due to invalid IL or missing references)
				//IL_05fc: Unknown result type (might be due to invalid IL or missing references)
				//IL_060c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0630: Expected Obj, but got Unknown
				//IL_062b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0635: Expected Obj, but got Unknown
				//IL_063a: Expected Obj, but got Unknown
				//IL_0658: Unknown result type (might be due to invalid IL or missing references)
				//IL_065d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0668: Unknown result type (might be due to invalid IL or missing references)
				//IL_066d: Unknown result type (might be due to invalid IL or missing references)
				//IL_067d: Unknown result type (might be due to invalid IL or missing references)
				//IL_068d: Unknown result type (might be due to invalid IL or missing references)
				//IL_069d: Unknown result type (might be due to invalid IL or missing references)
				//IL_06ad: Unknown result type (might be due to invalid IL or missing references)
				//IL_06bd: Unknown result type (might be due to invalid IL or missing references)
				//IL_06cd: Unknown result type (might be due to invalid IL or missing references)
				//IL_06f1: Expected Obj, but got Unknown
				//IL_06ec: Unknown result type (might be due to invalid IL or missing references)
				//IL_06f6: Expected Obj, but got Unknown
				//IL_06fb: Expected Obj, but got Unknown
				NameScope val128 = _scope0;
				NameScope val129 = _scope1;
				NameScope val130 = _scope2;
				NameScope val131 = _scope3;
				NameScope val132 = _scope4;
				NameScope val133 = _scope5;
				NameScope val134 = _scope6;
				NameScope val135 = _scope7;
				NameScope val136 = _scope8;
				NameScope val137 = _scope9;
				NameScope val138 = _scope10;
				NameScope val139 = _scope11;
				NameScope val140 = _scope12;
				NameScope val141 = _scope13;
				NameScope val142 = _scope14;
				NameScope val143 = _scope15;
				NameScope val144 = _scope16;
				NameScope val145 = _scope17;
				NameScope val146 = _scope18;
				NameScope val147 = _scope19;
				NameScope val148 = _scope20;
				NameScope val149 = _scope21;
				NameScope val150 = _scope22;
				NameScope val151 = _scope23;
				NameScope val152 = _scope24;
				NameScope val153 = _scope25;
				NameScope val154 = _scope26;
				NameScope val155 = _scope27;
				NameScope val156 = _scope28;
				NameScope val157 = _scope29;
				NameScope val158 = _scope30;
				NameScope val159 = _scope31;
				NameScope val160 = _scope32;
				NameScope val161 = _scope33;
				NameScope val162 = _scope34;
				NameScope val163 = _scope35;
				NameScope val164 = _scope36;
				NameScope val165 = _scope37;
				NameScope val166 = _scope38;
				NameScope val167 = _scope39;
				NameScope val168 = _scope40;
				NameScope val169 = _scope41;
				NameScope val170 = _scope42;
				NameScope val171 = _scope43;
				NameScope val172 = _scope44;
				NameScope val173 = _scope45;
				NameScope val174 = _scope46;
				NameScope val175 = _scope47;
				NameScope val176 = _scope48;
				NameScope val177 = _scope49;
				NameScope val178 = _scope50;
				NameScope val179 = _scope51;
				NameScope val180 = _scope52;
				NameScope val181 = _scope53;
				NameScope val182 = _scope54;
				NameScope val183 = _scope55;
				NameScope val184 = _scope56;
				NameScope val185 = _scope57;
				NameScope val186 = _scope58;
				NameScope val187 = _scope59;
				NameScope val188 = _scope60;
				NameScope val189 = _scope61;
				NameScope val190 = _scope62;
				NameScope val191 = _scope63;
				NameScope val192 = _scope64;
				NameScope val193 = _scope65;
				NameScope val194 = _scope66;
				NameScope val195 = _scope67;
				NameScope val196 = _scope68;
				NameScope val197 = _scope69;
				NameScope val198 = _scope70;
				NameScope val199 = _scope71;
				NameScope val200 = _scope72;
				NameScope val201 = _scope73;
				NameScope val202 = _scope74;
				NameScope val203 = _scope75;
				NameScope val204 = _scope76;
				NameScope val205 = _scope77;
				NameScope val206 = _scope78;
				NameScope val207 = _scope79;
				NameScope val208 = _scope80;
				NameScope val209 = _scope81;
				NameScope val210 = _scope82;
				NameScope val211 = _scope83;
				NameScope val212 = _scope84;
				NameScope val213 = _scope85;
				NameScope val214 = _scope86;
				NameScope val215 = _scope87;
				NameScope val216 = _scope88;
				NameScope val217 = _scope89;
				NameScope val218 = _scope90;
				NameScope val219 = _scope91;
				NameScope val220 = _scope92;
				NameScope val221 = _scope93;
				NameScope val222 = _scope94;
				NameScope val223 = _scope95;
				NameScope val224 = _scope96;
				NameScope val225 = _scope97;
				NameScope val226 = _scope98;
				NameScope val227 = _scope99;
				NameScope val228 = _scope100;
				NameScope val229 = _scope101;
				NameScope val230 = _scope102;
				NameScope val231 = _scope103;
				NameScope val232 = _scope104;
				NameScope val233 = _scope105;
				NameScope val234 = _scope106;
				NameScope val235 = _scope107;
				NameScope val236 = _scope108;
				NameScope val237 = _scope109;
				NameScope val238 = _scope110;
				NameScope val239 = _scope111;
				NameScope val240 = _scope112;
				NameScope val241 = _scope113;
				NameScope val242 = _scope114;
				NameScope val243 = _scope115;
				NameScope val244 = _scope116;
				NameScope val245 = _scope117;
				NameScope val246 = _scope118;
				NameScope val247 = _scope119;
				NameScope val248 = _scope120;
				NameScope val249 = _scope121;
				BindingExtension val250 = new BindingExtension();
				BindingExtension val251 = new BindingExtension();
				BindingExtension val252 = new BindingExtension();
				BindingExtension val253 = new BindingExtension();
				DataTemplate val254 = new DataTemplate();
				UniformItemsLayout val255 = new UniformItemsLayout();
				NameScope val256 = new NameScope();
				NameScope.SetNameScope((BindableObject)(object)val255, (INameScope)(object)val256);
				val250.Path = "Show";
				XamlServiceProvider val257 = new XamlServiceProvider();
				Type? typeFromHandle3 = typeof(IXamlTypeResolver);
				XmlNamespaceResolver val258 = new XmlNamespaceResolver();
				val258.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
				val258.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
				val258.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
				val258.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
				val258.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
				val258.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
				val258.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
				val257.Add(typeFromHandle3, (object)new XamlTypeResolver((IXmlNamespaceResolver)val258, typeof(_003CLoadDataTemplate_003E_anonXamlCDataTemplate_7).Assembly));
				BindingBase val259 = ((IMarkupExtension<BindingBase>)(object)val250).ProvideValue((IServiceProvider)val257);
				((BindableObject)val255).SetBinding(VisualElement.IsVisibleProperty, val259);
				val251.Path = "MaxColumns";
				XamlServiceProvider val260 = new XamlServiceProvider();
				Type? typeFromHandle4 = typeof(IXamlTypeResolver);
				XmlNamespaceResolver val261 = new XmlNamespaceResolver();
				val261.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
				val261.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
				val261.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
				val261.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
				val261.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
				val261.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
				val261.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
				val260.Add(typeFromHandle4, (object)new XamlTypeResolver((IXmlNamespaceResolver)val261, typeof(_003CLoadDataTemplate_003E_anonXamlCDataTemplate_7).Assembly));
				BindingBase val262 = ((IMarkupExtension<BindingBase>)(object)val251).ProvideValue((IServiceProvider)val260);
				((BindableObject)val255).SetBinding(UniformItemsLayout.MaxColumnsProperty, val262);
				val252.Path = "Column";
				XamlServiceProvider val263 = new XamlServiceProvider();
				Type? typeFromHandle5 = typeof(IXamlTypeResolver);
				XmlNamespaceResolver val264 = new XmlNamespaceResolver();
				val264.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
				val264.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
				val264.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
				val264.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
				val264.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
				val264.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
				val264.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
				val263.Add(typeFromHandle5, (object)new XamlTypeResolver((IXmlNamespaceResolver)val264, typeof(_003CLoadDataTemplate_003E_anonXamlCDataTemplate_7).Assembly));
				BindingBase val265 = ((IMarkupExtension<BindingBase>)(object)val252).ProvideValue((IServiceProvider)val263);
				((BindableObject)val255).SetBinding(Grid.ColumnProperty, val265);
				val253.Path = "Categorys";
				XamlServiceProvider val266 = new XamlServiceProvider();
				Type? typeFromHandle6 = typeof(IXamlTypeResolver);
				XmlNamespaceResolver val267 = new XmlNamespaceResolver();
				val267.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
				val267.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
				val267.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
				val267.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
				val267.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
				val267.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
				val267.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
				val266.Add(typeFromHandle6, (object)new XamlTypeResolver((IXmlNamespaceResolver)val267, typeof(_003CLoadDataTemplate_003E_anonXamlCDataTemplate_7).Assembly));
				BindingBase val268 = ((IMarkupExtension<BindingBase>)(object)val253).ProvideValue((IServiceProvider)val266);
				((BindableObject)val255).SetBinding(BindableLayout.ItemsSourceProperty, val268);
				NameScope? _scope122 = val128;
				NameScope? _scope123 = val129;
				NameScope? _scope124 = val130;
				NameScope? _scope125 = val131;
				NameScope? _scope126 = val132;
				NameScope? _scope127 = val133;
				NameScope? _scope128 = val134;
				NameScope? _scope129 = val135;
				NameScope? _scope130 = val136;
				NameScope? _scope131 = val137;
				NameScope? _scope132 = val138;
				NameScope? _scope133 = val139;
				NameScope? _scope134 = val140;
				NameScope? _scope135 = val141;
				NameScope? _scope136 = val142;
				NameScope? _scope137 = val143;
				NameScope? _scope138 = val144;
				NameScope? _scope139 = val145;
				NameScope? _scope140 = val146;
				NameScope? _scope141 = val147;
				NameScope? _scope142 = val148;
				NameScope? _scope143 = val149;
				NameScope? _scope144 = val150;
				NameScope? _scope145 = val151;
				NameScope? _scope146 = val152;
				NameScope? _scope147 = val153;
				NameScope? _scope148 = val154;
				NameScope? _scope149 = val155;
				NameScope? _scope150 = val156;
				NameScope? _scope151 = val157;
				NameScope? _scope152 = val158;
				NameScope? _scope153 = val159;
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
				NameScope? _scope244 = val256;
				NameScope? _scope245 = val256;
				NameScope? _scope246 = val256;
				NameScope? _scope247 = val256;
				NameScope? _scope248 = val256;
				NameScope? _scope249 = val256;
				NameScope? _scope250 = val256;
				NameScope? _scope251 = val256;
				NameScope? _scope252 = val256;
				NameScope? _scope253 = val256;
				int length2;
				object[] array2 = new object[(length2 = parentValues.Length) + 2];
				Array.Copy(parentValues, 0, array2, 2, length2);
				array2[0] = val254;
				array2[1] = val255;
				object?[]? parentValues2 = array2;
				Tool_SaiXuan? root2 = root;
				((ElementTemplate)val254).LoadTemplate = () =>
				{
					//IL_041d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0424: Expected Obj, but got Unknown
					//IL_042b: Unknown result type (might be due to invalid IL or missing references)
					//IL_0432: Expected Obj, but got Unknown
					//IL_043d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0442: Unknown result type (might be due to invalid IL or missing references)
					//IL_044d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0452: Unknown result type (might be due to invalid IL or missing references)
					//IL_0462: Unknown result type (might be due to invalid IL or missing references)
					//IL_0472: Unknown result type (might be due to invalid IL or missing references)
					//IL_0482: Unknown result type (might be due to invalid IL or missing references)
					//IL_0492: Unknown result type (might be due to invalid IL or missing references)
					//IL_04a2: Unknown result type (might be due to invalid IL or missing references)
					//IL_04b2: Unknown result type (might be due to invalid IL or missing references)
					//IL_04d6: Expected Obj, but got Unknown
					//IL_04d1: Unknown result type (might be due to invalid IL or missing references)
					//IL_04db: Expected Obj, but got Unknown
					//IL_04e0: Expected Obj, but got Unknown
					NameScope val269 = _scope122;
					NameScope val270 = _scope123;
					NameScope val271 = _scope124;
					NameScope val272 = _scope125;
					NameScope val273 = _scope126;
					NameScope val274 = _scope127;
					NameScope val275 = _scope128;
					NameScope val276 = _scope129;
					NameScope val277 = _scope130;
					NameScope val278 = _scope131;
					NameScope val279 = _scope132;
					NameScope val280 = _scope133;
					NameScope val281 = _scope134;
					NameScope val282 = _scope135;
					NameScope val283 = _scope136;
					NameScope val284 = _scope137;
					NameScope val285 = _scope138;
					NameScope val286 = _scope139;
					NameScope val287 = _scope140;
					NameScope val288 = _scope141;
					NameScope val289 = _scope142;
					NameScope val290 = _scope143;
					NameScope val291 = _scope144;
					NameScope val292 = _scope145;
					NameScope val293 = _scope146;
					NameScope val294 = _scope147;
					NameScope val295 = _scope148;
					NameScope val296 = _scope149;
					NameScope val297 = _scope150;
					NameScope val298 = _scope151;
					NameScope val299 = _scope152;
					NameScope val300 = _scope153;
					NameScope val301 = _scope154;
					NameScope val302 = _scope155;
					NameScope val303 = _scope156;
					NameScope val304 = _scope157;
					NameScope val305 = _scope158;
					NameScope val306 = _scope159;
					NameScope val307 = _scope160;
					NameScope val308 = _scope161;
					NameScope val309 = _scope162;
					NameScope val310 = _scope163;
					NameScope val311 = _scope164;
					NameScope val312 = _scope165;
					NameScope val313 = _scope166;
					NameScope val314 = _scope167;
					NameScope val315 = _scope168;
					NameScope val316 = _scope169;
					NameScope val317 = _scope170;
					NameScope val318 = _scope171;
					NameScope val319 = _scope172;
					NameScope val320 = _scope173;
					NameScope val321 = _scope174;
					NameScope val322 = _scope175;
					NameScope val323 = _scope176;
					NameScope val324 = _scope177;
					NameScope val325 = _scope178;
					NameScope val326 = _scope179;
					NameScope val327 = _scope180;
					NameScope val328 = _scope181;
					NameScope val329 = _scope182;
					NameScope val330 = _scope183;
					NameScope val331 = _scope184;
					NameScope val332 = _scope185;
					NameScope val333 = _scope186;
					NameScope val334 = _scope187;
					NameScope val335 = _scope188;
					NameScope val336 = _scope189;
					NameScope val337 = _scope190;
					NameScope val338 = _scope191;
					NameScope val339 = _scope192;
					NameScope val340 = _scope193;
					NameScope val341 = _scope194;
					NameScope val342 = _scope195;
					NameScope val343 = _scope196;
					NameScope val344 = _scope197;
					NameScope val345 = _scope198;
					NameScope val346 = _scope199;
					NameScope val347 = _scope200;
					NameScope val348 = _scope201;
					NameScope val349 = _scope202;
					NameScope val350 = _scope203;
					NameScope val351 = _scope204;
					NameScope val352 = _scope205;
					NameScope val353 = _scope206;
					NameScope val354 = _scope207;
					NameScope val355 = _scope208;
					NameScope val356 = _scope209;
					NameScope val357 = _scope210;
					NameScope val358 = _scope211;
					NameScope val359 = _scope212;
					NameScope val360 = _scope213;
					NameScope val361 = _scope214;
					NameScope val362 = _scope215;
					NameScope val363 = _scope216;
					NameScope val364 = _scope217;
					NameScope val365 = _scope218;
					NameScope val366 = _scope219;
					NameScope val367 = _scope220;
					NameScope val368 = _scope221;
					NameScope val369 = _scope222;
					NameScope val370 = _scope223;
					NameScope val371 = _scope224;
					NameScope val372 = _scope225;
					NameScope val373 = _scope226;
					NameScope val374 = _scope227;
					NameScope val375 = _scope228;
					NameScope val376 = _scope229;
					NameScope val377 = _scope230;
					NameScope val378 = _scope231;
					NameScope val379 = _scope232;
					NameScope val380 = _scope233;
					NameScope val381 = _scope234;
					NameScope val382 = _scope235;
					NameScope val383 = _scope236;
					NameScope val384 = _scope237;
					NameScope val385 = _scope238;
					NameScope val386 = _scope239;
					NameScope val387 = _scope240;
					NameScope val388 = _scope241;
					NameScope val389 = _scope242;
					NameScope val390 = _scope243;
					NameScope val391 = _scope244;
					NameScope val392 = _scope245;
					NameScope val393 = _scope246;
					NameScope val394 = _scope247;
					NameScope val395 = _scope248;
					NameScope val396 = _scope249;
					NameScope val397 = _scope250;
					NameScope val398 = _scope251;
					NameScope val399 = _scope252;
					NameScope val400 = _scope253;
					BindingExtension val401 = new BindingExtension();
					CategoryView_SaiXuan categoryView_SaiXuan = new CategoryView_SaiXuan();
					NameScope val402 = new NameScope();
					NameScope.SetNameScope((BindableObject)(object)categoryView_SaiXuan, (INameScope)(object)val402);
					XamlServiceProvider val403 = new XamlServiceProvider();
					Type? typeFromHandle7 = typeof(IXamlTypeResolver);
					XmlNamespaceResolver val404 = new XmlNamespaceResolver();
					val404.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
					val404.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
					val404.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
					val404.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
					val404.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
					val404.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
					val404.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
					val403.Add(typeFromHandle7, (object)new XamlTypeResolver((IXmlNamespaceResolver)val404, typeof(_003CLoadDataTemplate_003E_anonXamlCDataTemplate_7._003CLoadDataTemplate_003E_anonXamlCDataTemplate_8).Assembly));
					BindingBase val405 = ((IMarkupExtension<BindingBase>)(object)val401).ProvideValue((IServiceProvider)val403);
					((BindableObject)categoryView_SaiXuan).SetBinding(BindableObject.BindingContextProperty, val405);
					return categoryView_SaiXuan;
				};
				((BindableObject)val255).SetValue(BindableLayout.ItemTemplateProperty, (object)val254);
				return val255;
			};
			((BindableObject)val120).SetValue(BindableLayout.ItemTemplateProperty, (object)val119);
			return val120;
		}
	}

	public static readonly BindableProperty ShowMoreProperty = BindableProperty.Create("ShowMore", typeof(bool), typeof(Tool_SaiXuan), (object)false, (BindingMode)1);

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ContentView me;

	public CategoryLayoutGroupItem[] CategoryLayoutGroupItems { get; }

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

	public Tool_SaiXuan()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected Obj, but got Unknown
		//IL_002c: Expected Obj, but got Unknown
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected Obj, but got Unknown
		//IL_0042: Expected Obj, but got Unknown
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected Obj, but got Unknown
		//IL_0058: Expected Obj, but got Unknown
		//IL_005d: Expected Obj, but got Unknown
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Expected Obj, but got Unknown
		//IL_0101: Expected Obj, but got Unknown
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Expected Obj, but got Unknown
		//IL_0117: Expected Obj, but got Unknown
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Expected Obj, but got Unknown
		//IL_012d: Expected Obj, but got Unknown
		//IL_0132: Expected Obj, but got Unknown
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Expected Obj, but got Unknown
		//IL_01e0: Expected Obj, but got Unknown
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Expected Obj, but got Unknown
		//IL_0200: Expected Obj, but got Unknown
		//IL_0205: Expected Obj, but got Unknown
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Expected Obj, but got Unknown
		//IL_0283: Expected Obj, but got Unknown
		//IL_0288: Expected Obj, but got Unknown
		//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e0: Expected Obj, but got Unknown
		//IL_02e0: Expected Obj, but got Unknown
		//IL_02e5: Expected Obj, but got Unknown
		//IL_0322: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_0328: Unknown result type (might be due to invalid IL or missing references)
		//IL_032d: Unknown result type (might be due to invalid IL or missing references)
		//IL_032e: Unknown result type (might be due to invalid IL or missing references)
		//IL_033d: Expected Obj, but got Unknown
		//IL_033d: Expected Obj, but got Unknown
		//IL_0342: Expected Obj, but got Unknown
		//IL_037f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0384: Unknown result type (might be due to invalid IL or missing references)
		//IL_0385: Unknown result type (might be due to invalid IL or missing references)
		//IL_038a: Unknown result type (might be due to invalid IL or missing references)
		//IL_038b: Unknown result type (might be due to invalid IL or missing references)
		//IL_039a: Expected Obj, but got Unknown
		//IL_039a: Expected Obj, but got Unknown
		//IL_039f: Expected Obj, but got Unknown
		//IL_03dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f7: Expected Obj, but got Unknown
		//IL_03f7: Expected Obj, but got Unknown
		//IL_03fc: Expected Obj, but got Unknown
		//IL_0439: Unknown result type (might be due to invalid IL or missing references)
		//IL_043e: Unknown result type (might be due to invalid IL or missing references)
		//IL_043f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0444: Unknown result type (might be due to invalid IL or missing references)
		//IL_0445: Unknown result type (might be due to invalid IL or missing references)
		//IL_0454: Expected Obj, but got Unknown
		//IL_0454: Expected Obj, but got Unknown
		//IL_0459: Expected Obj, but got Unknown
		//IL_0497: Unknown result type (might be due to invalid IL or missing references)
		//IL_049c: Unknown result type (might be due to invalid IL or missing references)
		//IL_049d: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b2: Expected Obj, but got Unknown
		//IL_04b2: Expected Obj, but got Unknown
		//IL_04b7: Expected Obj, but got Unknown
		//IL_04f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0500: Unknown result type (might be due to invalid IL or missing references)
		//IL_0501: Unknown result type (might be due to invalid IL or missing references)
		//IL_0510: Expected Obj, but got Unknown
		//IL_0510: Expected Obj, but got Unknown
		//IL_0515: Expected Obj, but got Unknown
		//IL_0553: Unknown result type (might be due to invalid IL or missing references)
		//IL_0558: Unknown result type (might be due to invalid IL or missing references)
		//IL_0559: Unknown result type (might be due to invalid IL or missing references)
		//IL_055e: Unknown result type (might be due to invalid IL or missing references)
		//IL_055f: Unknown result type (might be due to invalid IL or missing references)
		//IL_056e: Expected Obj, but got Unknown
		//IL_056e: Expected Obj, but got Unknown
		//IL_0573: Expected Obj, but got Unknown
		CategoryLayoutGroupItem[] array = new CategoryLayoutGroupItem[12];
		CategoryLayoutGroupItem categoryLayoutGroupItem = new CategoryLayoutGroupItem();
		CategoryLayoutGroupItem categoryLayoutGroupItem2 = categoryLayoutGroupItem;
		ColumnDefinitionCollection val = new ColumnDefinitionCollection();
		((DefinitionCollection<ColumnDefinition>)val).Add(new ColumnDefinition
		{
			Width = GridLength.Star
		});
		((DefinitionCollection<ColumnDefinition>)val).Add(new ColumnDefinition
		{
			Width = GridLength.Star
		});
		((DefinitionCollection<ColumnDefinition>)val).Add(new ColumnDefinition
		{
			Width = GridLength.Star
		});
		categoryLayoutGroupItem2.ColumnDefinitions = val;
		categoryLayoutGroupItem.CategorySelectedInfos = new CategoryLayoutItem[3]
		{
			new CategoryLayoutItem
			{
				MaxColumns = 2,
				Column = 0,
				Categorys = MyGlobalData.Instance.BigOrLowCategoryList
			},
			new CategoryLayoutItem
			{
				MaxColumns = 2,
				Column = 1,
				Categorys = MyGlobalData.Instance.PoultryOrBeastCategoryList
			},
			new CategoryLayoutItem
			{
				MaxColumns = 2,
				Column = 2,
				Categorys = MyGlobalData.Instance.BigOrLowTailCategoryList
			}
		};
		array[0] = categoryLayoutGroupItem;
		categoryLayoutGroupItem = new CategoryLayoutGroupItem();
		CategoryLayoutGroupItem categoryLayoutGroupItem3 = categoryLayoutGroupItem;
		ColumnDefinitionCollection val2 = new ColumnDefinitionCollection();
		((DefinitionCollection<ColumnDefinition>)val2).Add(new ColumnDefinition
		{
			Width = GridLength.Star
		});
		((DefinitionCollection<ColumnDefinition>)val2).Add(new ColumnDefinition
		{
			Width = GridLength.Star
		});
		((DefinitionCollection<ColumnDefinition>)val2).Add(new ColumnDefinition
		{
			Width = GridLength.Star
		});
		categoryLayoutGroupItem3.ColumnDefinitions = val2;
		categoryLayoutGroupItem.CategorySelectedInfos = new CategoryLayoutItem[3]
		{
			new CategoryLayoutItem
			{
				MaxColumns = 2,
				Column = 0,
				Categorys = MyGlobalData.Instance.MergeBigOrLowCategoryList
			},
			new CategoryLayoutItem
			{
				MaxColumns = 2,
				Column = 1,
				Categorys = MyGlobalData.Instance.MergeSingleOrDoubleCategoryList
			},
			new CategoryLayoutItem
			{
				MaxColumns = 2,
				Column = 2,
				Categorys = MyGlobalData.Instance.SingleOrDoubleCategoryList
			}
		};
		array[1] = categoryLayoutGroupItem;
		categoryLayoutGroupItem = new CategoryLayoutGroupItem();
		CategoryLayoutGroupItem categoryLayoutGroupItem4 = categoryLayoutGroupItem;
		ColumnDefinitionCollection val3 = new ColumnDefinitionCollection();
		((DefinitionCollection<ColumnDefinition>)val3).Add(new ColumnDefinition
		{
			Width = new GridLength(6.0, (GridUnitType)1)
		});
		((DefinitionCollection<ColumnDefinition>)val3).Add(new ColumnDefinition
		{
			Width = new GridLength(4.0, (GridUnitType)1)
		});
		categoryLayoutGroupItem4.ColumnDefinitions = val3;
		categoryLayoutGroupItem.CategorySelectedInfos = new CategoryLayoutItem[2]
		{
			new CategoryLayoutItem
			{
				MaxColumns = 4,
				Column = 0,
				Categorys = MyGlobalData.Instance.HalfSingleOrDoubleCategoryList
			},
			new CategoryLayoutItem
			{
				MaxColumns = 3,
				Column = 1,
				Categorys = MyGlobalData.Instance.RgbCategoryList
			}
		};
		array[2] = categoryLayoutGroupItem;
		categoryLayoutGroupItem = new CategoryLayoutGroupItem();
		CategoryLayoutGroupItem categoryLayoutGroupItem5 = categoryLayoutGroupItem;
		ColumnDefinitionCollection val4 = new ColumnDefinitionCollection();
		((DefinitionCollection<ColumnDefinition>)val4).Add(new ColumnDefinition
		{
			Width = GridLength.Star
		});
		categoryLayoutGroupItem5.ColumnDefinitions = val4;
		categoryLayoutGroupItem.CategorySelectedInfos = new CategoryLayoutItem[1]
		{
			new CategoryLayoutItem
			{
				MaxColumns = 6,
				Column = 0,
				Categorys = MyGlobalData.Instance.HalfRgbCategoryList
			}
		};
		array[3] = categoryLayoutGroupItem;
		categoryLayoutGroupItem = new CategoryLayoutGroupItem();
		CategoryLayoutGroupItem categoryLayoutGroupItem6 = categoryLayoutGroupItem;
		ColumnDefinitionCollection val5 = new ColumnDefinitionCollection();
		((DefinitionCollection<ColumnDefinition>)val5).Add(new ColumnDefinition
		{
			Width = GridLength.Star
		});
		categoryLayoutGroupItem6.ColumnDefinitions = val5;
		categoryLayoutGroupItem.CategorySelectedInfos = new CategoryLayoutItem[1]
		{
			new CategoryLayoutItem
			{
				MaxColumns = 5,
				Column = 0,
				Categorys = MyGlobalData.Instance.HeadCategoryList
			}
		};
		array[4] = categoryLayoutGroupItem;
		categoryLayoutGroupItem = new CategoryLayoutGroupItem();
		CategoryLayoutGroupItem categoryLayoutGroupItem7 = categoryLayoutGroupItem;
		ColumnDefinitionCollection val6 = new ColumnDefinitionCollection();
		((DefinitionCollection<ColumnDefinition>)val6).Add(new ColumnDefinition
		{
			Width = GridLength.Star
		});
		categoryLayoutGroupItem7.ColumnDefinitions = val6;
		categoryLayoutGroupItem.CategorySelectedInfos = new CategoryLayoutItem[1]
		{
			new CategoryLayoutItem
			{
				MaxColumns = 5,
				Column = 0,
				Categorys = MyGlobalData.Instance.FiveElementCategoryList
			}
		};
		array[5] = categoryLayoutGroupItem;
		categoryLayoutGroupItem = new CategoryLayoutGroupItem();
		CategoryLayoutGroupItem categoryLayoutGroupItem8 = categoryLayoutGroupItem;
		ColumnDefinitionCollection val7 = new ColumnDefinitionCollection();
		((DefinitionCollection<ColumnDefinition>)val7).Add(new ColumnDefinition
		{
			Width = GridLength.Star
		});
		categoryLayoutGroupItem8.ColumnDefinitions = val7;
		categoryLayoutGroupItem.CategorySelectedInfos = new CategoryLayoutItem[1]
		{
			new CategoryLayoutItem
			{
				MaxColumns = 5,
				Column = 0,
				Categorys = MyGlobalData.Instance.TailCategoryList
			}
		};
		array[6] = categoryLayoutGroupItem;
		categoryLayoutGroupItem = new CategoryLayoutGroupItem();
		CategoryLayoutGroupItem categoryLayoutGroupItem9 = categoryLayoutGroupItem;
		ColumnDefinitionCollection val8 = new ColumnDefinitionCollection();
		((DefinitionCollection<ColumnDefinition>)val8).Add(new ColumnDefinition
		{
			Width = GridLength.Star
		});
		categoryLayoutGroupItem9.ColumnDefinitions = val8;
		categoryLayoutGroupItem.CategorySelectedInfos = new CategoryLayoutItem[1]
		{
			new CategoryLayoutItem
			{
				MaxColumns = 5,
				Column = 0,
				Categorys = MyGlobalData.Instance.HeadSingleOrDoubleCategoryList
			}
		};
		array[7] = categoryLayoutGroupItem;
		categoryLayoutGroupItem = new CategoryLayoutGroupItem();
		CategoryLayoutGroupItem categoryLayoutGroupItem10 = categoryLayoutGroupItem;
		ColumnDefinitionCollection val9 = new ColumnDefinitionCollection();
		((DefinitionCollection<ColumnDefinition>)val9).Add(new ColumnDefinition
		{
			Width = GridLength.Star
		});
		categoryLayoutGroupItem10.ColumnDefinitions = val9;
		categoryLayoutGroupItem.CategorySelectedInfos = new CategoryLayoutItem[1]
		{
			new CategoryLayoutItem
			{
				MaxColumns = 5,
				Column = 0,
				Categorys = MyGlobalData.Instance.MergeTailCategoryList
			}
		};
		array[8] = categoryLayoutGroupItem;
		categoryLayoutGroupItem = new CategoryLayoutGroupItem();
		CategoryLayoutGroupItem categoryLayoutGroupItem11 = categoryLayoutGroupItem;
		ColumnDefinitionCollection val10 = new ColumnDefinitionCollection();
		((DefinitionCollection<ColumnDefinition>)val10).Add(new ColumnDefinition
		{
			Width = GridLength.Star
		});
		categoryLayoutGroupItem11.ColumnDefinitions = val10;
		categoryLayoutGroupItem.CategorySelectedInfos = new CategoryLayoutItem[1]
		{
			new CategoryLayoutItem
			{
				MaxColumns = 7,
				Column = 0,
				Categorys = MyGlobalData.Instance.PartCategoryList
			}
		};
		array[9] = categoryLayoutGroupItem;
		categoryLayoutGroupItem = new CategoryLayoutGroupItem();
		CategoryLayoutGroupItem categoryLayoutGroupItem12 = categoryLayoutGroupItem;
		ColumnDefinitionCollection val11 = new ColumnDefinitionCollection();
		((DefinitionCollection<ColumnDefinition>)val11).Add(new ColumnDefinition
		{
			Width = GridLength.Star
		});
		categoryLayoutGroupItem12.ColumnDefinitions = val11;
		categoryLayoutGroupItem.CategorySelectedInfos = new CategoryLayoutItem[1]
		{
			new CategoryLayoutItem
			{
				MaxColumns = 5,
				Column = 0,
				Categorys = MyGlobalData.Instance.DoorCategoryList
			}
		};
		array[10] = categoryLayoutGroupItem;
		categoryLayoutGroupItem = new CategoryLayoutGroupItem();
		CategoryLayoutGroupItem categoryLayoutGroupItem13 = categoryLayoutGroupItem;
		ColumnDefinitionCollection val12 = new ColumnDefinitionCollection();
		((DefinitionCollection<ColumnDefinition>)val12).Add(new ColumnDefinition
		{
			Width = GridLength.Star
		});
		categoryLayoutGroupItem13.ColumnDefinitions = val12;
		categoryLayoutGroupItem.CategorySelectedInfos = new CategoryLayoutItem[1]
		{
			new CategoryLayoutItem
			{
				MaxColumns = 7,
				Column = 0,
				Categorys = MyGlobalData.Instance.MergeCategoryList
			}
		};
		array[11] = categoryLayoutGroupItem;
		CategoryLayoutGroupItems = array;
		InitializeComponent();
	}

	public void ReloadFroToolMode()
	{
		ToolModeEnum toolMode = ToolModeEnum.筛选;
		MyGlobalData.Instance.ResetForToolMode(toolMode);
		BallManager.Instance.ResetForToolMode(toolMode);
		TiaoMaModeController.Instance.TmSelecteMode = TiaoMaSelectModeEnum.正常;
	}

	private void me_Loaded(object sender, EventArgs e)
	{
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("me")]
	private void InitializeComponent()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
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
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Expected Obj, but got Unknown
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Expected Obj, but got Unknown
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Expected Obj, but got Unknown
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Expected Obj, but got Unknown
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Expected Obj, but got Unknown
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Expected Obj, but got Unknown
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Expected Obj, but got Unknown
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Expected Obj, but got Unknown
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Expected Obj, but got Unknown
		//IL_0242: Expected Obj, but got Unknown
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Expected Obj, but got Unknown
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c9: Expected Obj, but got Unknown
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d6: Expected Obj, but got Unknown
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e3: Expected Obj, but got Unknown
		//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ed: Expected Obj, but got Unknown
		//IL_0328: Unknown result type (might be due to invalid IL or missing references)
		//IL_0380: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_040d: Unknown result type (might be due to invalid IL or missing references)
		//IL_043e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0443: Unknown result type (might be due to invalid IL or missing references)
		//IL_044e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0453: Unknown result type (might be due to invalid IL or missing references)
		//IL_0463: Unknown result type (might be due to invalid IL or missing references)
		//IL_0473: Unknown result type (might be due to invalid IL or missing references)
		//IL_0483: Unknown result type (might be due to invalid IL or missing references)
		//IL_0493: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d7: Expected Obj, but got Unknown
		//IL_04d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04dc: Expected Obj, but got Unknown
		//IL_04e1: Expected Obj, but got Unknown
		//IL_05f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0621: Unknown result type (might be due to invalid IL or missing references)
		//IL_063e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0643: Unknown result type (might be due to invalid IL or missing references)
		//IL_064e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0653: Unknown result type (might be due to invalid IL or missing references)
		//IL_0663: Unknown result type (might be due to invalid IL or missing references)
		//IL_0673: Unknown result type (might be due to invalid IL or missing references)
		//IL_0683: Unknown result type (might be due to invalid IL or missing references)
		//IL_0693: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d7: Expected Obj, but got Unknown
		//IL_06d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06dc: Expected Obj, but got Unknown
		//IL_06e1: Expected Obj, but got Unknown
		//IL_0788: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_07da: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_07fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_080a: Unknown result type (might be due to invalid IL or missing references)
		//IL_081a: Unknown result type (might be due to invalid IL or missing references)
		//IL_082a: Unknown result type (might be due to invalid IL or missing references)
		//IL_083a: Unknown result type (might be due to invalid IL or missing references)
		//IL_084a: Unknown result type (might be due to invalid IL or missing references)
		//IL_086e: Expected Obj, but got Unknown
		//IL_0869: Unknown result type (might be due to invalid IL or missing references)
		//IL_0873: Expected Obj, but got Unknown
		//IL_0878: Expected Obj, but got Unknown
		//IL_08b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_08bb: Expected Obj, but got Unknown
		//IL_08b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c0: Expected Obj, but got Unknown
		//IL_0938: Unknown result type (might be due to invalid IL or missing references)
		//IL_0968: Unknown result type (might be due to invalid IL or missing references)
		//IL_0983: Unknown result type (might be due to invalid IL or missing references)
		//IL_0988: Unknown result type (might be due to invalid IL or missing references)
		//IL_0993: Unknown result type (might be due to invalid IL or missing references)
		//IL_0998: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a1d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a22: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a25: Expected Obj, but got Unknown
		//IL_0a2a: Expected Obj, but got Unknown
		//IL_0a2a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a3c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a4e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a5d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a67: Expected Obj, but got Unknown
		//IL_0a62: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a6c: Expected Obj, but got Unknown
		//IL_0a71: Expected Obj, but got Unknown
		//IL_0a8a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a8f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a9a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a9f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aaf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0abf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0acf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0adf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b23: Expected Obj, but got Unknown
		//IL_0b1e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b28: Expected Obj, but got Unknown
		//IL_0b2d: Expected Obj, but got Unknown
		//IL_0b4b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b50: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b5b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b60: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b70: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b80: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b90: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ba0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bb0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bc0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be4: Expected Obj, but got Unknown
		//IL_0bdf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be9: Expected Obj, but got Unknown
		//IL_0bee: Expected Obj, but got Unknown
		//IL_0c4f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c89: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ca6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cb6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cbb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ccb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cdb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ceb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cfb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d0b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d1b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d3f: Expected Obj, but got Unknown
		//IL_0d3a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d44: Expected Obj, but got Unknown
		//IL_0d49: Expected Obj, but got Unknown
		//IL_0dea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e2c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e49: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e4e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e59: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e5e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e6e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e7e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e8e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e9e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ebe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ee2: Expected Obj, but got Unknown
		//IL_0edd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ee7: Expected Obj, but got Unknown
		//IL_0eec: Expected Obj, but got Unknown
		//IL_0f81: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fc3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fe0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fe5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ff0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ff5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1005: Unknown result type (might be due to invalid IL or missing references)
		//IL_1015: Unknown result type (might be due to invalid IL or missing references)
		//IL_1025: Unknown result type (might be due to invalid IL or missing references)
		//IL_1035: Unknown result type (might be due to invalid IL or missing references)
		//IL_1045: Unknown result type (might be due to invalid IL or missing references)
		//IL_1055: Unknown result type (might be due to invalid IL or missing references)
		//IL_1079: Expected Obj, but got Unknown
		//IL_1074: Unknown result type (might be due to invalid IL or missing references)
		//IL_107e: Expected Obj, but got Unknown
		//IL_1083: Expected Obj, but got Unknown
		//IL_10ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_1127: Unknown result type (might be due to invalid IL or missing references)
		//IL_114d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1152: Unknown result type (might be due to invalid IL or missing references)
		//IL_115d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1162: Unknown result type (might be due to invalid IL or missing references)
		//IL_1172: Unknown result type (might be due to invalid IL or missing references)
		//IL_1182: Unknown result type (might be due to invalid IL or missing references)
		//IL_1192: Unknown result type (might be due to invalid IL or missing references)
		//IL_11a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_11b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_11c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_11e6: Expected Obj, but got Unknown
		//IL_11e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_11eb: Expected Obj, but got Unknown
		//IL_11f0: Expected Obj, but got Unknown
		ReferenceExtension val = new ReferenceExtension();
		TopZodiacButtonGroup_TiaoMa_View topZodiacButtonGroup_TiaoMa_View = new TopZodiacButtonGroup_TiaoMa_View();
		BallListBox_SaiXuan_View ballListBox_SaiXuan_View = new BallListBox_SaiXuan_View();
		BallManager instance = BallManager.Instance;
		BindingExtension val2 = new BindingExtension();
		Label val3 = new Label();
		BindingExtension val4 = new BindingExtension();
		SfButton val5 = new SfButton();
		BindingExtension val6 = new BindingExtension();
		SfButton val7 = new SfButton();
		StaticResourceExtension val8 = new StaticResourceExtension();
		BindingExtension val9 = new BindingExtension();
		BindingExtension val10 = new BindingExtension();
		SfButton val11 = new SfButton();
		HorizontalStackLayout val12 = new HorizontalStackLayout();
		HorizontalStackLayout val13 = new HorizontalStackLayout();
		Grid val14 = new Grid();
		BindingExtension val15 = new BindingExtension();
		BindingExtension val16 = new BindingExtension();
		SfButton val17 = new SfButton();
		BindingExtension val18 = new BindingExtension();
		SfButton val19 = new SfButton();
		HorizontalStackLayout val20 = new HorizontalStackLayout();
		Grid val21 = new Grid();
		Grid val22 = new Grid();
		TmToolSetting instance2 = TmToolSetting.Instance;
		BindingExtension val23 = new BindingExtension();
		DataTemplate val24 = new DataTemplate();
		CollectionView val25 = new CollectionView();
		Grid val26 = new Grid();
		Tool_SaiXuan tool_SaiXuan;
		NameScope val27 = (NameScope)(((object)NameScope.GetNameScope((BindableObject)(object)(tool_SaiXuan = this))) ?? ((object)new NameScope()));
		NameScope.SetNameScope((BindableObject)(object)tool_SaiXuan, (INameScope)(object)val27);
		((INameScope)val27).RegisterName("me", (object)tool_SaiXuan);
		if (((Element)tool_SaiXuan).StyleId == null)
		{
			((Element)tool_SaiXuan).StyleId = "me";
		}
		((Element)val26).transientNamescope = (INameScope)(object)val27;
		((Element)val22).transientNamescope = (INameScope)(object)val27;
		((Element)topZodiacButtonGroup_TiaoMa_View).transientNamescope = (INameScope)(object)val27;
		((Element)val14).transientNamescope = (INameScope)(object)val27;
		((Element)ballListBox_SaiXuan_View).transientNamescope = (INameScope)(object)val27;
		((Element)val13).transientNamescope = (INameScope)(object)val27;
		((Element)val3).transientNamescope = (INameScope)(object)val27;
		((Element)val12).transientNamescope = (INameScope)(object)val27;
		((Element)val5).transientNamescope = (INameScope)(object)val27;
		((Element)val7).transientNamescope = (INameScope)(object)val27;
		((Element)val11).transientNamescope = (INameScope)(object)val27;
		((Element)val21).transientNamescope = (INameScope)(object)val27;
		((Element)val20).transientNamescope = (INameScope)(object)val27;
		((Element)val17).transientNamescope = (INameScope)(object)val27;
		((Element)val19).transientNamescope = (INameScope)(object)val27;
		((Element)val25).transientNamescope = (INameScope)(object)val27;
		me = (ContentView)(object)tool_SaiXuan;
		((VisualElement)tool_SaiXuan).Loaded += tool_SaiXuan.me_Loaded;
		((BindableObject)val26).SetValue(Grid.RowDefinitionsProperty, (object)new RowDefinitionCollection(new RowDefinition[2]
		{
			new RowDefinition(GridLength.Auto),
			new RowDefinition(GridLength.Star)
		}));
		val.Name = "me";
		XamlServiceProvider val28 = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 2];
		array[0] = val26;
		array[1] = tool_SaiXuan;
		SimpleValueTargetProvider val29 = new SimpleValueTargetProvider(array, (object)BindableObject.BindingContextProperty, (INameScope[])(object)new NameScope[3] { val27, val27, val27 }, (object)tool_SaiXuan);
		object obj = (object)val29;
		val28.Add(typeFromHandle, (object)val29);
		val28.Add(typeof(IReferenceProvider), obj);
		val28.Add(typeof(IRootObjectProvider), obj);
		object obj2 = ((IMarkupExtension)val).ProvideValue((IServiceProvider)val28);
		((BindableObject)val26).SetValue(BindableObject.BindingContextProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? obj2 : obj2);
		((BindableObject)val22).SetValue(Grid.RowProperty, (object)0);
		((BindableObject)val22).SetValue(Grid.RowDefinitionsProperty, (object)new RowDefinitionCollection(new RowDefinition[3]
		{
			new RowDefinition(GridLength.Star),
			new RowDefinition(GridLength.Auto),
			new RowDefinition(GridLength.Auto)
		}));
		((BindableObject)topZodiacButtonGroup_TiaoMa_View).SetValue(Grid.RowProperty, (object)0);
		((BindableObject)topZodiacButtonGroup_TiaoMa_View).SetValue(View.MarginProperty, (object)new Thickness(10.0, 0.0, 10.0, 5.0));
		((Layout)val22).Children.Add((IView)(object)topZodiacButtonGroup_TiaoMa_View);
		((BindableObject)val14).SetValue(Grid.RowProperty, (object)1);
		((BindableObject)ballListBox_SaiXuan_View).SetValue(View.MarginProperty, (object)new Thickness(10.0, 0.0, 10.0, 0.0));
		((Layout)val14).Children.Add((IView)(object)ballListBox_SaiXuan_View);
		((BindableObject)val13).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.End);
		((BindableObject)val13).SetValue(StackBase.SpacingProperty, (object)10.0);
		((BindableObject)val13).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.End);
		((BindableObject)val13).SetValue(View.MarginProperty, (object)new Thickness(0.0, 0.0, 10.0, 0.0));
		val2.Source = instance;
		val2.StringFormat = "选中:{0}码";
		val2.Path = "SelectedBallNum";
		XamlServiceProvider val30 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val31 = new XmlNamespaceResolver();
		val31.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val31.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val31.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
		val31.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val31.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
		val31.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
		val31.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
		val30.Add(typeFromHandle2, (object)new XamlTypeResolver((IXmlNamespaceResolver)val31, typeof(Tool_SaiXuan).Assembly));
		BindingBase val32 = ((IMarkupExtension<BindingBase>)(object)val2).ProvideValue((IServiceProvider)val30);
		((BindableObject)val3).SetBinding(Label.TextProperty, val32);
		((BindableObject)val3).SetValue(Label.FontAttributesProperty, (object)(FontAttributes)1);
		((BindableObject)val3).SetValue(Label.TextColorProperty, (object)Colors.White);
		((BindableObject)val3).SetValue(Label.FontSizeProperty, (object)12.0);
		((BindableObject)val3).SetValue(Label.VerticalTextAlignmentProperty, (object)(TextAlignment)1);
		((Layout)val13).Children.Add((IView)(object)val3);
		((BindableObject)val12).SetValue(StackBase.SpacingProperty, (object)6.0);
		((BindableObject)val5).SetValue(SfButton.BackgroundProperty, (object)Brush.OliveDrab);
		((BindableObject)val5).SetValue(VisualElement.HeightRequestProperty, (object)25.0);
		((BindableObject)val5).SetValue(ButtonBase.TextProperty, (object)"复位");
		((BindableObject)val5).SetValue(ButtonBase.FontSizeProperty, (object)12.0);
		((BindableObject)val5).SetValue(VisualElement.WidthRequestProperty, (object)50.0);
		((BindableObject)val5).SetValue(ButtonBase.FontAttributesProperty, (object)(FontAttributes)1);
		((BindableObject)val5).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
		((BindableObject)val5).SetValue(SfButton.TextColorProperty, (object)Colors.White);
		((BindableObject)val5).SetValue(SfButton.CornerRadiusProperty, (object)new CornerRadius(2.0));
		val4.Path = "ResetCommand";
		XamlServiceProvider val33 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val34 = new XmlNamespaceResolver();
		val34.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val34.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val34.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
		val34.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val34.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
		val34.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
		val34.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
		val33.Add(typeFromHandle3, (object)new XamlTypeResolver((IXmlNamespaceResolver)val34, typeof(Tool_SaiXuan).Assembly));
		BindingBase val35 = ((IMarkupExtension<BindingBase>)(object)val4).ProvideValue((IServiceProvider)val33);
		((BindableObject)val5).SetBinding(ButtonBase.CommandProperty, val35);
		((Layout)val12).Children.Add((IView)(object)val5);
		((BindableObject)val7).SetValue(SfButton.BackgroundProperty, (object)Brush.MediumVioletRed);
		((BindableObject)val7).SetValue(VisualElement.HeightRequestProperty, (object)25.0);
		((BindableObject)val7).SetValue(ButtonBase.TextProperty, (object)"复制");
		((BindableObject)val7).SetValue(ButtonBase.FontSizeProperty, (object)12.0);
		((BindableObject)val7).SetValue(VisualElement.WidthRequestProperty, (object)50.0);
		((BindableObject)val7).SetValue(ButtonBase.FontAttributesProperty, (object)(FontAttributes)1);
		((BindableObject)val7).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
		((BindableObject)val7).SetValue(SfButton.TextColorProperty, (object)Colors.White);
		((BindableObject)val7).SetValue(SfButton.CornerRadiusProperty, (object)new CornerRadius(2.0));
		val6.Path = "CopyBallsCommand";
		XamlServiceProvider val36 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val37 = new XmlNamespaceResolver();
		val37.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val37.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val37.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
		val37.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val37.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
		val37.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
		val37.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
		val36.Add(typeFromHandle4, (object)new XamlTypeResolver((IXmlNamespaceResolver)val37, typeof(Tool_SaiXuan).Assembly));
		BindingBase val38 = ((IMarkupExtension<BindingBase>)(object)val6).ProvideValue((IServiceProvider)val36);
		((BindableObject)val7).SetBinding(ButtonBase.CommandProperty, val38);
		((Layout)val12).Children.Add((IView)(object)val7);
		((BindableObject)val11).SetValue(SfButton.BackgroundProperty, (object)new SolidColorBrush(new Color(157f / 255f, 133f / 255f, 28f / 255f, 0.8f)));
		((BindableObject)val11).SetValue(VisualElement.HeightRequestProperty, (object)25.0);
		((BindableObject)val11).SetValue(ButtonBase.TextProperty, (object)"更多");
		((BindableObject)val11).SetValue(ButtonBase.FontSizeProperty, (object)12.0);
		((BindableObject)val11).SetValue(VisualElement.WidthRequestProperty, (object)50.0);
		((BindableObject)val11).SetValue(ButtonBase.FontAttributesProperty, (object)(FontAttributes)1);
		((BindableObject)val11).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
		((BindableObject)val11).SetValue(SfButton.TextColorProperty, (object)Colors.White);
		((BindableObject)val11).SetValue(SfButton.CornerRadiusProperty, (object)new CornerRadius(2.0));
		val8.Key = "KillCodeAlphaValidConverter";
		StaticResourceExtension val39 = new StaticResourceExtension
		{
			Key = "KillCodeAlphaValidConverter"
		};
		XamlServiceProvider val40 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 8];
		array2[0] = val9;
		array2[1] = val11;
		array2[2] = val12;
		array2[3] = val13;
		array2[4] = val14;
		array2[5] = val22;
		array2[6] = val26;
		array2[7] = tool_SaiXuan;
		SimpleValueTargetProvider val41 = new SimpleValueTargetProvider(array2, (object)typeof(BindingExtension).GetRuntimeProperty("Converter"), (INameScope[])(object)new NameScope[9] { val27, val27, val27, val27, val27, val27, val27, val27, val27 }, (object)tool_SaiXuan);
		object obj3 = (object)val41;
		val40.Add(typeFromHandle5, (object)val41);
		val40.Add(typeof(IReferenceProvider), obj3);
		val40.Add(typeof(IRootObjectProvider), obj3);
		val40.Add(typeof(IXmlLineInfoProvider), (object)new XmlLineInfoProvider((IXmlLineInfo)new XmlLineInfo(35, 26)));
		object converter = val39.ProvideValue((IServiceProvider)val40);
		val9.Converter = (IValueConverter)converter;
		val9.Path = "ShowMore";
		XamlServiceProvider val42 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val43 = new XmlNamespaceResolver();
		val43.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val43.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val43.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
		val43.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val43.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
		val43.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
		val43.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
		val42.Add(typeFromHandle6, (object)new XamlTypeResolver((IXmlNamespaceResolver)val43, typeof(Tool_SaiXuan).Assembly));
		BindingBase val44 = ((IMarkupExtension<BindingBase>)(object)val9).ProvideValue((IServiceProvider)val42);
		((BindableObject)val11).SetBinding(VisualElement.OpacityProperty, val44);
		val10.Path = "ShowMoreCommand";
		XamlServiceProvider val45 = new XamlServiceProvider();
		Type? typeFromHandle7 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val46 = new XmlNamespaceResolver();
		val46.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val46.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val46.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
		val46.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val46.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
		val46.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
		val46.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
		val45.Add(typeFromHandle7, (object)new XamlTypeResolver((IXmlNamespaceResolver)val46, typeof(Tool_SaiXuan).Assembly));
		BindingBase val47 = ((IMarkupExtension<BindingBase>)(object)val10).ProvideValue((IServiceProvider)val45);
		((BindableObject)val11).SetBinding(ButtonBase.CommandProperty, val47);
		((Layout)val12).Children.Add((IView)(object)val11);
		((Layout)val13).Children.Add((IView)(object)val12);
		((Layout)val14).Children.Add((IView)(object)val13);
		((Layout)val22).Children.Add((IView)(object)val14);
		((BindableObject)val21).SetValue(Grid.RowProperty, (object)2);
		((BindableObject)val20).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.End);
		((BindableObject)val20).SetValue(Microsoft.Maui.Controls.Layout.PaddingProperty, (object)new Thickness(0.0, 10.0, 20.0, 0.0));
		val15.Path = "ShowMore";
		XamlServiceProvider val48 = new XamlServiceProvider();
		Type? typeFromHandle8 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val49 = new XmlNamespaceResolver();
		val49.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val49.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val49.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
		val49.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val49.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
		val49.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
		val49.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
		val48.Add(typeFromHandle8, (object)new XamlTypeResolver((IXmlNamespaceResolver)val49, typeof(Tool_SaiXuan).Assembly));
		BindingBase val50 = ((IMarkupExtension<BindingBase>)(object)val15).ProvideValue((IServiceProvider)val48);
		((BindableObject)val20).SetBinding(VisualElement.IsVisibleProperty, val50);
		((BindableObject)val20).SetValue(StackBase.SpacingProperty, (object)6.0);
		((BindableObject)val17).SetValue(SfButton.BackgroundProperty, (object)Brush.CadetBlue);
		((BindableObject)val17).SetValue(VisualElement.HeightRequestProperty, (object)25.0);
		((BindableObject)val17).SetValue(ButtonBase.TextProperty, (object)"+备忘");
		((BindableObject)val17).SetValue(ButtonBase.FontSizeProperty, (object)12.0);
		((BindableObject)val17).SetValue(VisualElement.WidthRequestProperty, (object)50.0);
		((BindableObject)val17).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
		((BindableObject)val17).SetValue(ButtonBase.FontAttributesProperty, (object)(FontAttributes)1);
		((BindableObject)val17).SetValue(SfButton.TextColorProperty, (object)Colors.White);
		((BindableObject)val17).SetValue(SfButton.CornerRadiusProperty, (object)new CornerRadius(2.0));
		val16.Path = "SaveToTiaoMaMemoCommand";
		XamlServiceProvider val51 = new XamlServiceProvider();
		Type? typeFromHandle9 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val52 = new XmlNamespaceResolver();
		val52.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val52.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val52.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
		val52.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val52.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
		val52.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
		val52.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
		val51.Add(typeFromHandle9, (object)new XamlTypeResolver((IXmlNamespaceResolver)val52, typeof(Tool_SaiXuan).Assembly));
		BindingBase val53 = ((IMarkupExtension<BindingBase>)(object)val16).ProvideValue((IServiceProvider)val51);
		((BindableObject)val17).SetBinding(ButtonBase.CommandProperty, val53);
		((Layout)val20).Children.Add((IView)(object)val17);
		((BindableObject)val19).SetValue(SfButton.BackgroundProperty, (object)Brush.ForestGreen);
		((BindableObject)val19).SetValue(VisualElement.HeightRequestProperty, (object)25.0);
		((BindableObject)val19).SetValue(ButtonBase.TextProperty, (object)"反选");
		((BindableObject)val19).SetValue(ButtonBase.FontSizeProperty, (object)12.0);
		((BindableObject)val19).SetValue(VisualElement.WidthRequestProperty, (object)50.0);
		((BindableObject)val19).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
		((BindableObject)val19).SetValue(ButtonBase.FontAttributesProperty, (object)(FontAttributes)1);
		((BindableObject)val19).SetValue(SfButton.TextColorProperty, (object)Colors.White);
		((BindableObject)val19).SetValue(SfButton.CornerRadiusProperty, (object)new CornerRadius(2.0));
		val18.Path = "InverseCommand";
		XamlServiceProvider val54 = new XamlServiceProvider();
		Type? typeFromHandle10 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val55 = new XmlNamespaceResolver();
		val55.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val55.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val55.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
		val55.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val55.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
		val55.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
		val55.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
		val54.Add(typeFromHandle10, (object)new XamlTypeResolver((IXmlNamespaceResolver)val55, typeof(Tool_SaiXuan).Assembly));
		BindingBase val56 = ((IMarkupExtension<BindingBase>)(object)val18).ProvideValue((IServiceProvider)val54);
		((BindableObject)val19).SetBinding(ButtonBase.CommandProperty, val56);
		((Layout)val20).Children.Add((IView)(object)val19);
		((Layout)val21).Children.Add((IView)(object)val20);
		((Layout)val22).Children.Add((IView)(object)val21);
		((Layout)val26).Children.Add((IView)(object)val22);
		((BindableObject)val25).SetValue(Grid.RowProperty, (object)1);
		((BindableObject)val25).SetValue(View.MarginProperty, (object)new Thickness(5.0));
		((BindableObject)val25).SetValue(ItemsView.VerticalScrollBarVisibilityProperty, (object)(ScrollBarVisibility)2);
		((BindableObject)val25).SetValue(SelectableItemsView.SelectionModeProperty, (object)(SelectionMode)0);
		((BindableObject)val25).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.Fill);
		val23.Source = instance2;
		val23.Path = "CategoryLayoutGroupItems";
		XamlServiceProvider val57 = new XamlServiceProvider();
		Type? typeFromHandle11 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val58 = new XmlNamespaceResolver();
		val58.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val58.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val58.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
		val58.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val58.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
		val58.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
		val58.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
		val57.Add(typeFromHandle11, (object)new XamlTypeResolver((IXmlNamespaceResolver)val58, typeof(Tool_SaiXuan).Assembly));
		BindingBase val59 = ((IMarkupExtension<BindingBase>)(object)val23).ProvideValue((IServiceProvider)val57);
		((BindableObject)val25).SetBinding(ItemsView.ItemsSourceProperty, val59);
		NameScope? _scope0 = val27;
		NameScope? _scope1 = val27;
		NameScope? _scope2 = val27;
		NameScope? _scope3 = val27;
		NameScope? _scope4 = val27;
		NameScope? _scope5 = val27;
		NameScope? _scope6 = val27;
		NameScope? _scope7 = val27;
		NameScope? _scope8 = val27;
		NameScope? _scope9 = val27;
		NameScope? _scope10 = val27;
		NameScope? _scope11 = val27;
		NameScope? _scope12 = val27;
		NameScope? _scope13 = val27;
		NameScope? _scope14 = val27;
		NameScope? _scope15 = val27;
		NameScope? _scope16 = val27;
		NameScope? _scope17 = val27;
		NameScope? _scope18 = val27;
		NameScope? _scope19 = val27;
		NameScope? _scope20 = val27;
		NameScope? _scope21 = val27;
		NameScope? _scope22 = val27;
		NameScope? _scope23 = val27;
		NameScope? _scope24 = val27;
		NameScope? _scope25 = val27;
		NameScope? _scope26 = val27;
		NameScope? _scope27 = val27;
		NameScope? _scope28 = val27;
		NameScope? _scope29 = val27;
		NameScope? _scope30 = val27;
		NameScope? _scope31 = val27;
		NameScope? _scope32 = val27;
		NameScope? _scope33 = val27;
		NameScope? _scope34 = val27;
		NameScope? _scope35 = val27;
		NameScope? _scope36 = val27;
		NameScope? _scope37 = val27;
		NameScope? _scope38 = val27;
		NameScope? _scope39 = val27;
		NameScope? _scope40 = val27;
		NameScope? _scope41 = val27;
		NameScope? _scope42 = val27;
		NameScope? _scope43 = val27;
		NameScope? _scope44 = val27;
		NameScope? _scope45 = val27;
		NameScope? _scope46 = val27;
		NameScope? _scope47 = val27;
		NameScope? _scope48 = val27;
		NameScope? _scope49 = val27;
		NameScope? _scope50 = val27;
		NameScope? _scope51 = val27;
		NameScope? _scope52 = val27;
		NameScope? _scope53 = val27;
		NameScope? _scope54 = val27;
		NameScope? _scope55 = val27;
		NameScope? _scope56 = val27;
		NameScope? _scope57 = val27;
		NameScope? _scope58 = val27;
		NameScope? _scope59 = val27;
		NameScope? _scope60 = val27;
		NameScope? _scope61 = val27;
		NameScope? _scope62 = val27;
		NameScope? _scope63 = val27;
		NameScope? _scope64 = val27;
		NameScope? _scope65 = val27;
		NameScope? _scope66 = val27;
		NameScope? _scope67 = val27;
		NameScope? _scope68 = val27;
		NameScope? _scope69 = val27;
		NameScope? _scope70 = val27;
		NameScope? _scope71 = val27;
		NameScope? _scope72 = val27;
		NameScope? _scope73 = val27;
		NameScope? _scope74 = val27;
		NameScope? _scope75 = val27;
		NameScope? _scope76 = val27;
		NameScope? _scope77 = val27;
		NameScope? _scope78 = val27;
		NameScope? _scope79 = val27;
		NameScope? _scope80 = val27;
		NameScope? _scope81 = val27;
		NameScope? _scope82 = val27;
		NameScope? _scope83 = val27;
		NameScope? _scope84 = val27;
		NameScope? _scope85 = val27;
		NameScope? _scope86 = val27;
		NameScope? _scope87 = val27;
		NameScope? _scope88 = val27;
		NameScope? _scope89 = val27;
		NameScope? _scope90 = val27;
		NameScope? _scope91 = val27;
		NameScope? _scope92 = val27;
		NameScope? _scope93 = val27;
		NameScope? _scope94 = val27;
		NameScope? _scope95 = val27;
		NameScope? _scope96 = val27;
		NameScope? _scope97 = val27;
		NameScope? _scope98 = val27;
		NameScope? _scope99 = val27;
		NameScope? _scope100 = val27;
		NameScope? _scope101 = val27;
		NameScope? _scope102 = val27;
		NameScope? _scope103 = val27;
		NameScope? _scope104 = val27;
		NameScope? _scope105 = val27;
		NameScope? _scope106 = val27;
		NameScope? _scope107 = val27;
		NameScope? _scope108 = val27;
		NameScope? _scope109 = val27;
		NameScope? _scope110 = val27;
		NameScope? _scope111 = val27;
		NameScope? _scope112 = val27;
		NameScope? _scope113 = val27;
		NameScope? _scope114 = val27;
		NameScope? _scope115 = val27;
		object[] array3 = new object[0 + 4];
		array3[0] = val24;
		array3[1] = val25;
		array3[2] = val26;
		array3[3] = tool_SaiXuan;
		object?[]? parentValues = array3;
		Tool_SaiXuan? root = tool_SaiXuan;
		((ElementTemplate)val24).LoadTemplate = () =>
		{
			//IL_039d: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a4: Expected Obj, but got Unknown
			//IL_03a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ab: Expected Obj, but got Unknown
			//IL_03ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b2: Expected Obj, but got Unknown
			//IL_03b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b9: Expected Obj, but got Unknown
			//IL_03b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c0: Expected Obj, but got Unknown
			//IL_03d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_03dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_03fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_040c: Unknown result type (might be due to invalid IL or missing references)
			//IL_041c: Unknown result type (might be due to invalid IL or missing references)
			//IL_042c: Unknown result type (might be due to invalid IL or missing references)
			//IL_043c: Unknown result type (might be due to invalid IL or missing references)
			//IL_044c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0470: Expected Obj, but got Unknown
			//IL_046b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0475: Expected Obj, but got Unknown
			//IL_047a: Expected Obj, but got Unknown
			//IL_0498: Unknown result type (might be due to invalid IL or missing references)
			//IL_049d: Unknown result type (might be due to invalid IL or missing references)
			//IL_04a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_04bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_04cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_04dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_04fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_050d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0531: Expected Obj, but got Unknown
			//IL_052c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0536: Expected Obj, but got Unknown
			//IL_053b: Expected Obj, but got Unknown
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
			NameScope val140 = _scope80;
			NameScope val141 = _scope81;
			NameScope val142 = _scope82;
			NameScope val143 = _scope83;
			NameScope val144 = _scope84;
			NameScope val145 = _scope85;
			NameScope val146 = _scope86;
			NameScope val147 = _scope87;
			NameScope val148 = _scope88;
			NameScope val149 = _scope89;
			NameScope val150 = _scope90;
			NameScope val151 = _scope91;
			NameScope val152 = _scope92;
			NameScope val153 = _scope93;
			NameScope val154 = _scope94;
			NameScope val155 = _scope95;
			NameScope val156 = _scope96;
			NameScope val157 = _scope97;
			NameScope val158 = _scope98;
			NameScope val159 = _scope99;
			NameScope val160 = _scope100;
			NameScope val161 = _scope101;
			NameScope val162 = _scope102;
			NameScope val163 = _scope103;
			NameScope val164 = _scope104;
			NameScope val165 = _scope105;
			NameScope val166 = _scope106;
			NameScope val167 = _scope107;
			NameScope val168 = _scope108;
			NameScope val169 = _scope109;
			NameScope val170 = _scope110;
			NameScope val171 = _scope111;
			NameScope val172 = _scope112;
			NameScope val173 = _scope113;
			NameScope val174 = _scope114;
			NameScope val175 = _scope115;
			BindingExtension val176 = new BindingExtension();
			BindingExtension val177 = new BindingExtension();
			DataTemplate val178 = new DataTemplate();
			Grid val179 = new Grid();
			NameScope val180 = new NameScope();
			NameScope.SetNameScope((BindableObject)(object)val179, (INameScope)(object)val180);
			val176.Path = "ColumnDefinitions";
			XamlServiceProvider val181 = new XamlServiceProvider();
			Type? typeFromHandle12 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val182 = new XmlNamespaceResolver();
			val182.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val182.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val182.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
			val182.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			val182.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
			val182.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
			val182.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
			val181.Add(typeFromHandle12, (object)new XamlTypeResolver((IXmlNamespaceResolver)val182, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_6).Assembly));
			BindingBase val183 = ((IMarkupExtension<BindingBase>)(object)val176).ProvideValue((IServiceProvider)val181);
			((BindableObject)val179).SetBinding(Grid.ColumnDefinitionsProperty, val183);
			val177.Path = "CategorySelectedInfos";
			XamlServiceProvider val184 = new XamlServiceProvider();
			Type? typeFromHandle13 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val185 = new XmlNamespaceResolver();
			val185.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val185.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val185.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
			val185.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			val185.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
			val185.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
			val185.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
			val184.Add(typeFromHandle13, (object)new XamlTypeResolver((IXmlNamespaceResolver)val185, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_6).Assembly));
			BindingBase val186 = ((IMarkupExtension<BindingBase>)(object)val177).ProvideValue((IServiceProvider)val184);
			((BindableObject)val179).SetBinding(BindableLayout.ItemsSourceProperty, val186);
			NameScope? _scope116 = val60;
			NameScope? _scope117 = val61;
			NameScope? _scope118 = val62;
			NameScope? _scope119 = val63;
			NameScope? _scope120 = val64;
			NameScope? _scope121 = val65;
			NameScope? _scope122 = val66;
			NameScope? _scope123 = val67;
			NameScope? _scope124 = val68;
			NameScope? _scope125 = val69;
			NameScope? _scope126 = val70;
			NameScope? _scope127 = val71;
			NameScope? _scope128 = val72;
			NameScope? _scope129 = val73;
			NameScope? _scope130 = val74;
			NameScope? _scope131 = val75;
			NameScope? _scope132 = val76;
			NameScope? _scope133 = val77;
			NameScope? _scope134 = val78;
			NameScope? _scope135 = val79;
			NameScope? _scope136 = val80;
			NameScope? _scope137 = val81;
			NameScope? _scope138 = val82;
			NameScope? _scope139 = val83;
			NameScope? _scope140 = val84;
			NameScope? _scope141 = val85;
			NameScope? _scope142 = val86;
			NameScope? _scope143 = val87;
			NameScope? _scope144 = val88;
			NameScope? _scope145 = val89;
			NameScope? _scope146 = val90;
			NameScope? _scope147 = val91;
			NameScope? _scope148 = val92;
			NameScope? _scope149 = val93;
			NameScope? _scope150 = val94;
			NameScope? _scope151 = val95;
			NameScope? _scope152 = val96;
			NameScope? _scope153 = val97;
			NameScope? _scope154 = val98;
			NameScope? _scope155 = val99;
			NameScope? _scope156 = val100;
			NameScope? _scope157 = val101;
			NameScope? _scope158 = val102;
			NameScope? _scope159 = val103;
			NameScope? _scope160 = val104;
			NameScope? _scope161 = val105;
			NameScope? _scope162 = val106;
			NameScope? _scope163 = val107;
			NameScope? _scope164 = val108;
			NameScope? _scope165 = val109;
			NameScope? _scope166 = val110;
			NameScope? _scope167 = val111;
			NameScope? _scope168 = val112;
			NameScope? _scope169 = val113;
			NameScope? _scope170 = val114;
			NameScope? _scope171 = val115;
			NameScope? _scope172 = val116;
			NameScope? _scope173 = val117;
			NameScope? _scope174 = val118;
			NameScope? _scope175 = val119;
			NameScope? _scope176 = val120;
			NameScope? _scope177 = val121;
			NameScope? _scope178 = val122;
			NameScope? _scope179 = val123;
			NameScope? _scope180 = val124;
			NameScope? _scope181 = val125;
			NameScope? _scope182 = val126;
			NameScope? _scope183 = val127;
			NameScope? _scope184 = val128;
			NameScope? _scope185 = val129;
			NameScope? _scope186 = val130;
			NameScope? _scope187 = val131;
			NameScope? _scope188 = val132;
			NameScope? _scope189 = val133;
			NameScope? _scope190 = val134;
			NameScope? _scope191 = val135;
			NameScope? _scope192 = val136;
			NameScope? _scope193 = val137;
			NameScope? _scope194 = val138;
			NameScope? _scope195 = val139;
			NameScope? _scope196 = val140;
			NameScope? _scope197 = val141;
			NameScope? _scope198 = val142;
			NameScope? _scope199 = val143;
			NameScope? _scope200 = val144;
			NameScope? _scope201 = val145;
			NameScope? _scope202 = val146;
			NameScope? _scope203 = val147;
			NameScope? _scope204 = val148;
			NameScope? _scope205 = val149;
			NameScope? _scope206 = val150;
			NameScope? _scope207 = val151;
			NameScope? _scope208 = val152;
			NameScope? _scope209 = val153;
			NameScope? _scope210 = val154;
			NameScope? _scope211 = val155;
			NameScope? _scope212 = val156;
			NameScope? _scope213 = val157;
			NameScope? _scope214 = val158;
			NameScope? _scope215 = val159;
			NameScope? _scope216 = val160;
			NameScope? _scope217 = val161;
			NameScope? _scope218 = val162;
			NameScope? _scope219 = val163;
			NameScope? _scope220 = val164;
			NameScope? _scope221 = val165;
			NameScope? _scope222 = val166;
			NameScope? _scope223 = val167;
			NameScope? _scope224 = val168;
			NameScope? _scope225 = val169;
			NameScope? _scope226 = val170;
			NameScope? _scope227 = val171;
			NameScope? _scope228 = val172;
			NameScope? _scope229 = val173;
			NameScope? _scope230 = val174;
			NameScope? _scope231 = val175;
			NameScope? _scope232 = val180;
			NameScope? _scope233 = val180;
			NameScope? _scope234 = val180;
			NameScope? _scope235 = val180;
			NameScope? _scope236 = val180;
			NameScope? _scope237 = val180;
			int length;
			object[] array4 = new object[(length = parentValues.Length) + 2];
			Array.Copy(parentValues, 0, array4, 2, length);
			array4[0] = val178;
			array4[1] = val179;
			object?[]? parentValues2 = array4;
			Tool_SaiXuan? root2 = root;
			((ElementTemplate)val178).LoadTemplate = () =>
			{
				//IL_03cd: Unknown result type (might be due to invalid IL or missing references)
				//IL_03d4: Expected Obj, but got Unknown
				//IL_03d4: Unknown result type (might be due to invalid IL or missing references)
				//IL_03db: Expected Obj, but got Unknown
				//IL_03db: Unknown result type (might be due to invalid IL or missing references)
				//IL_03e2: Expected Obj, but got Unknown
				//IL_03e2: Unknown result type (might be due to invalid IL or missing references)
				//IL_03e9: Expected Obj, but got Unknown
				//IL_03e9: Unknown result type (might be due to invalid IL or missing references)
				//IL_03f0: Expected Obj, but got Unknown
				//IL_03f0: Unknown result type (might be due to invalid IL or missing references)
				//IL_03f7: Expected Obj, but got Unknown
				//IL_03f7: Unknown result type (might be due to invalid IL or missing references)
				//IL_03fe: Expected Obj, but got Unknown
				//IL_0415: Unknown result type (might be due to invalid IL or missing references)
				//IL_041a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0425: Unknown result type (might be due to invalid IL or missing references)
				//IL_042a: Unknown result type (might be due to invalid IL or missing references)
				//IL_043a: Unknown result type (might be due to invalid IL or missing references)
				//IL_044a: Unknown result type (might be due to invalid IL or missing references)
				//IL_045a: Unknown result type (might be due to invalid IL or missing references)
				//IL_046a: Unknown result type (might be due to invalid IL or missing references)
				//IL_047a: Unknown result type (might be due to invalid IL or missing references)
				//IL_048a: Unknown result type (might be due to invalid IL or missing references)
				//IL_04ae: Expected Obj, but got Unknown
				//IL_04a9: Unknown result type (might be due to invalid IL or missing references)
				//IL_04b3: Expected Obj, but got Unknown
				//IL_04b8: Expected Obj, but got Unknown
				//IL_04d6: Unknown result type (might be due to invalid IL or missing references)
				//IL_04db: Unknown result type (might be due to invalid IL or missing references)
				//IL_04e6: Unknown result type (might be due to invalid IL or missing references)
				//IL_04eb: Unknown result type (might be due to invalid IL or missing references)
				//IL_04fb: Unknown result type (might be due to invalid IL or missing references)
				//IL_050b: Unknown result type (might be due to invalid IL or missing references)
				//IL_051b: Unknown result type (might be due to invalid IL or missing references)
				//IL_052b: Unknown result type (might be due to invalid IL or missing references)
				//IL_053b: Unknown result type (might be due to invalid IL or missing references)
				//IL_054b: Unknown result type (might be due to invalid IL or missing references)
				//IL_056f: Expected Obj, but got Unknown
				//IL_056a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0574: Expected Obj, but got Unknown
				//IL_0579: Expected Obj, but got Unknown
				//IL_0597: Unknown result type (might be due to invalid IL or missing references)
				//IL_059c: Unknown result type (might be due to invalid IL or missing references)
				//IL_05a7: Unknown result type (might be due to invalid IL or missing references)
				//IL_05ac: Unknown result type (might be due to invalid IL or missing references)
				//IL_05bc: Unknown result type (might be due to invalid IL or missing references)
				//IL_05cc: Unknown result type (might be due to invalid IL or missing references)
				//IL_05dc: Unknown result type (might be due to invalid IL or missing references)
				//IL_05ec: Unknown result type (might be due to invalid IL or missing references)
				//IL_05fc: Unknown result type (might be due to invalid IL or missing references)
				//IL_060c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0630: Expected Obj, but got Unknown
				//IL_062b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0635: Expected Obj, but got Unknown
				//IL_063a: Expected Obj, but got Unknown
				//IL_0658: Unknown result type (might be due to invalid IL or missing references)
				//IL_065d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0668: Unknown result type (might be due to invalid IL or missing references)
				//IL_066d: Unknown result type (might be due to invalid IL or missing references)
				//IL_067d: Unknown result type (might be due to invalid IL or missing references)
				//IL_068d: Unknown result type (might be due to invalid IL or missing references)
				//IL_069d: Unknown result type (might be due to invalid IL or missing references)
				//IL_06ad: Unknown result type (might be due to invalid IL or missing references)
				//IL_06bd: Unknown result type (might be due to invalid IL or missing references)
				//IL_06cd: Unknown result type (might be due to invalid IL or missing references)
				//IL_06f1: Expected Obj, but got Unknown
				//IL_06ec: Unknown result type (might be due to invalid IL or missing references)
				//IL_06f6: Expected Obj, but got Unknown
				//IL_06fb: Expected Obj, but got Unknown
				NameScope val187 = _scope116;
				NameScope val188 = _scope117;
				NameScope val189 = _scope118;
				NameScope val190 = _scope119;
				NameScope val191 = _scope120;
				NameScope val192 = _scope121;
				NameScope val193 = _scope122;
				NameScope val194 = _scope123;
				NameScope val195 = _scope124;
				NameScope val196 = _scope125;
				NameScope val197 = _scope126;
				NameScope val198 = _scope127;
				NameScope val199 = _scope128;
				NameScope val200 = _scope129;
				NameScope val201 = _scope130;
				NameScope val202 = _scope131;
				NameScope val203 = _scope132;
				NameScope val204 = _scope133;
				NameScope val205 = _scope134;
				NameScope val206 = _scope135;
				NameScope val207 = _scope136;
				NameScope val208 = _scope137;
				NameScope val209 = _scope138;
				NameScope val210 = _scope139;
				NameScope val211 = _scope140;
				NameScope val212 = _scope141;
				NameScope val213 = _scope142;
				NameScope val214 = _scope143;
				NameScope val215 = _scope144;
				NameScope val216 = _scope145;
				NameScope val217 = _scope146;
				NameScope val218 = _scope147;
				NameScope val219 = _scope148;
				NameScope val220 = _scope149;
				NameScope val221 = _scope150;
				NameScope val222 = _scope151;
				NameScope val223 = _scope152;
				NameScope val224 = _scope153;
				NameScope val225 = _scope154;
				NameScope val226 = _scope155;
				NameScope val227 = _scope156;
				NameScope val228 = _scope157;
				NameScope val229 = _scope158;
				NameScope val230 = _scope159;
				NameScope val231 = _scope160;
				NameScope val232 = _scope161;
				NameScope val233 = _scope162;
				NameScope val234 = _scope163;
				NameScope val235 = _scope164;
				NameScope val236 = _scope165;
				NameScope val237 = _scope166;
				NameScope val238 = _scope167;
				NameScope val239 = _scope168;
				NameScope val240 = _scope169;
				NameScope val241 = _scope170;
				NameScope val242 = _scope171;
				NameScope val243 = _scope172;
				NameScope val244 = _scope173;
				NameScope val245 = _scope174;
				NameScope val246 = _scope175;
				NameScope val247 = _scope176;
				NameScope val248 = _scope177;
				NameScope val249 = _scope178;
				NameScope val250 = _scope179;
				NameScope val251 = _scope180;
				NameScope val252 = _scope181;
				NameScope val253 = _scope182;
				NameScope val254 = _scope183;
				NameScope val255 = _scope184;
				NameScope val256 = _scope185;
				NameScope val257 = _scope186;
				NameScope val258 = _scope187;
				NameScope val259 = _scope188;
				NameScope val260 = _scope189;
				NameScope val261 = _scope190;
				NameScope val262 = _scope191;
				NameScope val263 = _scope192;
				NameScope val264 = _scope193;
				NameScope val265 = _scope194;
				NameScope val266 = _scope195;
				NameScope val267 = _scope196;
				NameScope val268 = _scope197;
				NameScope val269 = _scope198;
				NameScope val270 = _scope199;
				NameScope val271 = _scope200;
				NameScope val272 = _scope201;
				NameScope val273 = _scope202;
				NameScope val274 = _scope203;
				NameScope val275 = _scope204;
				NameScope val276 = _scope205;
				NameScope val277 = _scope206;
				NameScope val278 = _scope207;
				NameScope val279 = _scope208;
				NameScope val280 = _scope209;
				NameScope val281 = _scope210;
				NameScope val282 = _scope211;
				NameScope val283 = _scope212;
				NameScope val284 = _scope213;
				NameScope val285 = _scope214;
				NameScope val286 = _scope215;
				NameScope val287 = _scope216;
				NameScope val288 = _scope217;
				NameScope val289 = _scope218;
				NameScope val290 = _scope219;
				NameScope val291 = _scope220;
				NameScope val292 = _scope221;
				NameScope val293 = _scope222;
				NameScope val294 = _scope223;
				NameScope val295 = _scope224;
				NameScope val296 = _scope225;
				NameScope val297 = _scope226;
				NameScope val298 = _scope227;
				NameScope val299 = _scope228;
				NameScope val300 = _scope229;
				NameScope val301 = _scope230;
				NameScope val302 = _scope231;
				NameScope val303 = _scope232;
				NameScope val304 = _scope233;
				NameScope val305 = _scope234;
				NameScope val306 = _scope235;
				NameScope val307 = _scope236;
				NameScope val308 = _scope237;
				BindingExtension val309 = new BindingExtension();
				BindingExtension val310 = new BindingExtension();
				BindingExtension val311 = new BindingExtension();
				BindingExtension val312 = new BindingExtension();
				DataTemplate val313 = new DataTemplate();
				UniformItemsLayout val314 = new UniformItemsLayout();
				NameScope val315 = new NameScope();
				NameScope.SetNameScope((BindableObject)(object)val314, (INameScope)(object)val315);
				val309.Path = "Show";
				XamlServiceProvider val316 = new XamlServiceProvider();
				Type? typeFromHandle14 = typeof(IXamlTypeResolver);
				XmlNamespaceResolver val317 = new XmlNamespaceResolver();
				val317.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
				val317.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
				val317.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
				val317.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
				val317.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
				val317.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
				val317.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
				val316.Add(typeFromHandle14, (object)new XamlTypeResolver((IXmlNamespaceResolver)val317, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_6._003CLoadDataTemplate_003E_anonXamlCDataTemplate_7).Assembly));
				BindingBase val318 = ((IMarkupExtension<BindingBase>)(object)val309).ProvideValue((IServiceProvider)val316);
				((BindableObject)val314).SetBinding(VisualElement.IsVisibleProperty, val318);
				val310.Path = "MaxColumns";
				XamlServiceProvider val319 = new XamlServiceProvider();
				Type? typeFromHandle15 = typeof(IXamlTypeResolver);
				XmlNamespaceResolver val320 = new XmlNamespaceResolver();
				val320.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
				val320.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
				val320.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
				val320.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
				val320.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
				val320.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
				val320.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
				val319.Add(typeFromHandle15, (object)new XamlTypeResolver((IXmlNamespaceResolver)val320, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_6._003CLoadDataTemplate_003E_anonXamlCDataTemplate_7).Assembly));
				BindingBase val321 = ((IMarkupExtension<BindingBase>)(object)val310).ProvideValue((IServiceProvider)val319);
				((BindableObject)val314).SetBinding(UniformItemsLayout.MaxColumnsProperty, val321);
				val311.Path = "Column";
				XamlServiceProvider val322 = new XamlServiceProvider();
				Type? typeFromHandle16 = typeof(IXamlTypeResolver);
				XmlNamespaceResolver val323 = new XmlNamespaceResolver();
				val323.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
				val323.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
				val323.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
				val323.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
				val323.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
				val323.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
				val323.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
				val322.Add(typeFromHandle16, (object)new XamlTypeResolver((IXmlNamespaceResolver)val323, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_6._003CLoadDataTemplate_003E_anonXamlCDataTemplate_7).Assembly));
				BindingBase val324 = ((IMarkupExtension<BindingBase>)(object)val311).ProvideValue((IServiceProvider)val322);
				((BindableObject)val314).SetBinding(Grid.ColumnProperty, val324);
				val312.Path = "Categorys";
				XamlServiceProvider val325 = new XamlServiceProvider();
				Type? typeFromHandle17 = typeof(IXamlTypeResolver);
				XmlNamespaceResolver val326 = new XmlNamespaceResolver();
				val326.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
				val326.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
				val326.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
				val326.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
				val326.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
				val326.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
				val326.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
				val325.Add(typeFromHandle17, (object)new XamlTypeResolver((IXmlNamespaceResolver)val326, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_6._003CLoadDataTemplate_003E_anonXamlCDataTemplate_7).Assembly));
				BindingBase val327 = ((IMarkupExtension<BindingBase>)(object)val312).ProvideValue((IServiceProvider)val325);
				((BindableObject)val314).SetBinding(BindableLayout.ItemsSourceProperty, val327);
				NameScope? _scope238 = val187;
				NameScope? _scope239 = val188;
				NameScope? _scope240 = val189;
				NameScope? _scope241 = val190;
				NameScope? _scope242 = val191;
				NameScope? _scope243 = val192;
				NameScope? _scope244 = val193;
				NameScope? _scope245 = val194;
				NameScope? _scope246 = val195;
				NameScope? _scope247 = val196;
				NameScope? _scope248 = val197;
				NameScope? _scope249 = val198;
				NameScope? _scope250 = val199;
				NameScope? _scope251 = val200;
				NameScope? _scope252 = val201;
				NameScope? _scope253 = val202;
				NameScope? _scope254 = val203;
				NameScope? _scope255 = val204;
				NameScope? _scope256 = val205;
				NameScope? _scope257 = val206;
				NameScope? _scope258 = val207;
				NameScope? _scope259 = val208;
				NameScope? _scope260 = val209;
				NameScope? _scope261 = val210;
				NameScope? _scope262 = val211;
				NameScope? _scope263 = val212;
				NameScope? _scope264 = val213;
				NameScope? _scope265 = val214;
				NameScope? _scope266 = val215;
				NameScope? _scope267 = val216;
				NameScope? _scope268 = val217;
				NameScope? _scope269 = val218;
				NameScope? _scope270 = val219;
				NameScope? _scope271 = val220;
				NameScope? _scope272 = val221;
				NameScope? _scope273 = val222;
				NameScope? _scope274 = val223;
				NameScope? _scope275 = val224;
				NameScope? _scope276 = val225;
				NameScope? _scope277 = val226;
				NameScope? _scope278 = val227;
				NameScope? _scope279 = val228;
				NameScope? _scope280 = val229;
				NameScope? _scope281 = val230;
				NameScope? _scope282 = val231;
				NameScope? _scope283 = val232;
				NameScope? _scope284 = val233;
				NameScope? _scope285 = val234;
				NameScope? _scope286 = val235;
				NameScope? _scope287 = val236;
				NameScope? _scope288 = val237;
				NameScope? _scope289 = val238;
				NameScope? _scope290 = val239;
				NameScope? _scope291 = val240;
				NameScope? _scope292 = val241;
				NameScope? _scope293 = val242;
				NameScope? _scope294 = val243;
				NameScope? _scope295 = val244;
				NameScope? _scope296 = val245;
				NameScope? _scope297 = val246;
				NameScope? _scope298 = val247;
				NameScope? _scope299 = val248;
				NameScope? _scope300 = val249;
				NameScope? _scope301 = val250;
				NameScope? _scope302 = val251;
				NameScope? _scope303 = val252;
				NameScope? _scope304 = val253;
				NameScope? _scope305 = val254;
				NameScope? _scope306 = val255;
				NameScope? _scope307 = val256;
				NameScope? _scope308 = val257;
				NameScope? _scope309 = val258;
				NameScope? _scope310 = val259;
				NameScope? _scope311 = val260;
				NameScope? _scope312 = val261;
				NameScope? _scope313 = val262;
				NameScope? _scope314 = val263;
				NameScope? _scope315 = val264;
				NameScope? _scope316 = val265;
				NameScope? _scope317 = val266;
				NameScope? _scope318 = val267;
				NameScope? _scope319 = val268;
				NameScope? _scope320 = val269;
				NameScope? _scope321 = val270;
				NameScope? _scope322 = val271;
				NameScope? _scope323 = val272;
				NameScope? _scope324 = val273;
				NameScope? _scope325 = val274;
				NameScope? _scope326 = val275;
				NameScope? _scope327 = val276;
				NameScope? _scope328 = val277;
				NameScope? _scope329 = val278;
				NameScope? _scope330 = val279;
				NameScope? _scope331 = val280;
				NameScope? _scope332 = val281;
				NameScope? _scope333 = val282;
				NameScope? _scope334 = val283;
				NameScope? _scope335 = val284;
				NameScope? _scope336 = val285;
				NameScope? _scope337 = val286;
				NameScope? _scope338 = val287;
				NameScope? _scope339 = val288;
				NameScope? _scope340 = val289;
				NameScope? _scope341 = val290;
				NameScope? _scope342 = val291;
				NameScope? _scope343 = val292;
				NameScope? _scope344 = val293;
				NameScope? _scope345 = val294;
				NameScope? _scope346 = val295;
				NameScope? _scope347 = val296;
				NameScope? _scope348 = val297;
				NameScope? _scope349 = val298;
				NameScope? _scope350 = val299;
				NameScope? _scope351 = val300;
				NameScope? _scope352 = val301;
				NameScope? _scope353 = val302;
				NameScope? _scope354 = val303;
				NameScope? _scope355 = val304;
				NameScope? _scope356 = val305;
				NameScope? _scope357 = val306;
				NameScope? _scope358 = val307;
				NameScope? _scope359 = val308;
				NameScope? _scope360 = val315;
				NameScope? _scope361 = val315;
				NameScope? _scope362 = val315;
				NameScope? _scope363 = val315;
				NameScope? _scope364 = val315;
				NameScope? _scope365 = val315;
				NameScope? _scope366 = val315;
				NameScope? _scope367 = val315;
				NameScope? _scope368 = val315;
				NameScope? _scope369 = val315;
				int length2;
				object[] array5 = new object[(length2 = parentValues2.Length) + 2];
				Array.Copy(parentValues2, 0, array5, 2, length2);
				array5[0] = val313;
				array5[1] = val314;
				object?[]? parentValues3 = array5;
				Tool_SaiXuan? root3 = root2;
				((ElementTemplate)val313).LoadTemplate = () =>
				{
					//IL_041d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0424: Expected Obj, but got Unknown
					//IL_042b: Unknown result type (might be due to invalid IL or missing references)
					//IL_0432: Expected Obj, but got Unknown
					//IL_043d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0442: Unknown result type (might be due to invalid IL or missing references)
					//IL_044d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0452: Unknown result type (might be due to invalid IL or missing references)
					//IL_0462: Unknown result type (might be due to invalid IL or missing references)
					//IL_0472: Unknown result type (might be due to invalid IL or missing references)
					//IL_0482: Unknown result type (might be due to invalid IL or missing references)
					//IL_0492: Unknown result type (might be due to invalid IL or missing references)
					//IL_04a2: Unknown result type (might be due to invalid IL or missing references)
					//IL_04b2: Unknown result type (might be due to invalid IL or missing references)
					//IL_04d6: Expected Obj, but got Unknown
					//IL_04d1: Unknown result type (might be due to invalid IL or missing references)
					//IL_04db: Expected Obj, but got Unknown
					//IL_04e0: Expected Obj, but got Unknown
					NameScope val328 = _scope238;
					NameScope val329 = _scope239;
					NameScope val330 = _scope240;
					NameScope val331 = _scope241;
					NameScope val332 = _scope242;
					NameScope val333 = _scope243;
					NameScope val334 = _scope244;
					NameScope val335 = _scope245;
					NameScope val336 = _scope246;
					NameScope val337 = _scope247;
					NameScope val338 = _scope248;
					NameScope val339 = _scope249;
					NameScope val340 = _scope250;
					NameScope val341 = _scope251;
					NameScope val342 = _scope252;
					NameScope val343 = _scope253;
					NameScope val344 = _scope254;
					NameScope val345 = _scope255;
					NameScope val346 = _scope256;
					NameScope val347 = _scope257;
					NameScope val348 = _scope258;
					NameScope val349 = _scope259;
					NameScope val350 = _scope260;
					NameScope val351 = _scope261;
					NameScope val352 = _scope262;
					NameScope val353 = _scope263;
					NameScope val354 = _scope264;
					NameScope val355 = _scope265;
					NameScope val356 = _scope266;
					NameScope val357 = _scope267;
					NameScope val358 = _scope268;
					NameScope val359 = _scope269;
					NameScope val360 = _scope270;
					NameScope val361 = _scope271;
					NameScope val362 = _scope272;
					NameScope val363 = _scope273;
					NameScope val364 = _scope274;
					NameScope val365 = _scope275;
					NameScope val366 = _scope276;
					NameScope val367 = _scope277;
					NameScope val368 = _scope278;
					NameScope val369 = _scope279;
					NameScope val370 = _scope280;
					NameScope val371 = _scope281;
					NameScope val372 = _scope282;
					NameScope val373 = _scope283;
					NameScope val374 = _scope284;
					NameScope val375 = _scope285;
					NameScope val376 = _scope286;
					NameScope val377 = _scope287;
					NameScope val378 = _scope288;
					NameScope val379 = _scope289;
					NameScope val380 = _scope290;
					NameScope val381 = _scope291;
					NameScope val382 = _scope292;
					NameScope val383 = _scope293;
					NameScope val384 = _scope294;
					NameScope val385 = _scope295;
					NameScope val386 = _scope296;
					NameScope val387 = _scope297;
					NameScope val388 = _scope298;
					NameScope val389 = _scope299;
					NameScope val390 = _scope300;
					NameScope val391 = _scope301;
					NameScope val392 = _scope302;
					NameScope val393 = _scope303;
					NameScope val394 = _scope304;
					NameScope val395 = _scope305;
					NameScope val396 = _scope306;
					NameScope val397 = _scope307;
					NameScope val398 = _scope308;
					NameScope val399 = _scope309;
					NameScope val400 = _scope310;
					NameScope val401 = _scope311;
					NameScope val402 = _scope312;
					NameScope val403 = _scope313;
					NameScope val404 = _scope314;
					NameScope val405 = _scope315;
					NameScope val406 = _scope316;
					NameScope val407 = _scope317;
					NameScope val408 = _scope318;
					NameScope val409 = _scope319;
					NameScope val410 = _scope320;
					NameScope val411 = _scope321;
					NameScope val412 = _scope322;
					NameScope val413 = _scope323;
					NameScope val414 = _scope324;
					NameScope val415 = _scope325;
					NameScope val416 = _scope326;
					NameScope val417 = _scope327;
					NameScope val418 = _scope328;
					NameScope val419 = _scope329;
					NameScope val420 = _scope330;
					NameScope val421 = _scope331;
					NameScope val422 = _scope332;
					NameScope val423 = _scope333;
					NameScope val424 = _scope334;
					NameScope val425 = _scope335;
					NameScope val426 = _scope336;
					NameScope val427 = _scope337;
					NameScope val428 = _scope338;
					NameScope val429 = _scope339;
					NameScope val430 = _scope340;
					NameScope val431 = _scope341;
					NameScope val432 = _scope342;
					NameScope val433 = _scope343;
					NameScope val434 = _scope344;
					NameScope val435 = _scope345;
					NameScope val436 = _scope346;
					NameScope val437 = _scope347;
					NameScope val438 = _scope348;
					NameScope val439 = _scope349;
					NameScope val440 = _scope350;
					NameScope val441 = _scope351;
					NameScope val442 = _scope352;
					NameScope val443 = _scope353;
					NameScope val444 = _scope354;
					NameScope val445 = _scope355;
					NameScope val446 = _scope356;
					NameScope val447 = _scope357;
					NameScope val448 = _scope358;
					NameScope val449 = _scope359;
					NameScope val450 = _scope360;
					NameScope val451 = _scope361;
					NameScope val452 = _scope362;
					NameScope val453 = _scope363;
					NameScope val454 = _scope364;
					NameScope val455 = _scope365;
					NameScope val456 = _scope366;
					NameScope val457 = _scope367;
					NameScope val458 = _scope368;
					NameScope val459 = _scope369;
					BindingExtension val460 = new BindingExtension();
					CategoryView_SaiXuan categoryView_SaiXuan = new CategoryView_SaiXuan();
					NameScope val461 = new NameScope();
					NameScope.SetNameScope((BindableObject)(object)categoryView_SaiXuan, (INameScope)(object)val461);
					XamlServiceProvider val462 = new XamlServiceProvider();
					Type? typeFromHandle18 = typeof(IXamlTypeResolver);
					XmlNamespaceResolver val463 = new XmlNamespaceResolver();
					val463.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
					val463.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
					val463.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
					val463.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
					val463.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
					val463.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
					val463.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
					val462.Add(typeFromHandle18, (object)new XamlTypeResolver((IXmlNamespaceResolver)val463, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_6._003CLoadDataTemplate_003E_anonXamlCDataTemplate_7._003CLoadDataTemplate_003E_anonXamlCDataTemplate_8).Assembly));
					BindingBase val464 = ((IMarkupExtension<BindingBase>)(object)val460).ProvideValue((IServiceProvider)val462);
					((BindableObject)categoryView_SaiXuan).SetBinding(BindableObject.BindingContextProperty, val464);
					return categoryView_SaiXuan;
				};
				((BindableObject)val314).SetValue(BindableLayout.ItemTemplateProperty, (object)val313);
				return val314;
			};
			((BindableObject)val179).SetValue(BindableLayout.ItemTemplateProperty, (object)val178);
			return val179;
		};
		((BindableObject)val25).SetValue(ItemsView.ItemTemplateProperty, (object)val24);
		((Layout)val26).Children.Add((IView)(object)val25);
		((BindableObject)tool_SaiXuan).SetValue(ContentView.ContentProperty, (object)val26);
	}
}
