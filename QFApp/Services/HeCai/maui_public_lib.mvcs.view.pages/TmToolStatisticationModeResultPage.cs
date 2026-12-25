using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Xml;
using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Behaviors;
using CommunityToolkit.Maui.Core;
using Microsoft.Maui;
using Microsoft.Maui.ApplicationModel.DataTransfer;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Controls.Xaml.Internals;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Layouts;
using QFApp.Services.HeCai.mvcs.model;
using QFApp.Services.HeCai.mvcs.model.tm_tool;
using QFApp.Services.HeCai.mvcs.view.componts;
using QFApp.Services.HeCai.mvcs.view.pages.global;

namespace QFApp.Services.HeCai.mvcs.view.pages;

[XamlFilePath("mvcs\\view\\pages\\TmToolStatisticationModeResultPage.xaml")]
public class TmToolStatisticationModeResultPage : _PageBase
{
	[CompilerGenerated]
	internal sealed class _003CInitializeComponent_003E_anonXamlCDataTemplate_22
	{
		internal object[] parentValues;

		internal TmToolStatisticationModeResultPage root;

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

		internal object LoadDataTemplate()
		{
			//IL_022d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0234: Expected Obj, but got Unknown
			//IL_0234: Unknown result type (might be due to invalid IL or missing references)
			//IL_023b: Expected Obj, but got Unknown
			//IL_023b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0242: Expected Obj, but got Unknown
			//IL_0242: Unknown result type (might be due to invalid IL or missing references)
			//IL_0249: Expected Obj, but got Unknown
			//IL_0249: Unknown result type (might be due to invalid IL or missing references)
			//IL_0250: Expected Obj, but got Unknown
			//IL_0250: Unknown result type (might be due to invalid IL or missing references)
			//IL_0257: Expected Obj, but got Unknown
			//IL_0257: Unknown result type (might be due to invalid IL or missing references)
			//IL_025e: Expected Obj, but got Unknown
			//IL_025e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0265: Expected Obj, but got Unknown
			//IL_0265: Unknown result type (might be due to invalid IL or missing references)
			//IL_026c: Expected Obj, but got Unknown
			//IL_026c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0273: Expected Obj, but got Unknown
			//IL_0273: Unknown result type (might be due to invalid IL or missing references)
			//IL_027a: Expected Obj, but got Unknown
			//IL_027a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0281: Expected Obj, but got Unknown
			//IL_0281: Unknown result type (might be due to invalid IL or missing references)
			//IL_0288: Expected Obj, but got Unknown
			//IL_0288: Unknown result type (might be due to invalid IL or missing references)
			//IL_028f: Expected Obj, but got Unknown
			//IL_028f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0296: Expected Obj, but got Unknown
			//IL_0296: Unknown result type (might be due to invalid IL or missing references)
			//IL_029d: Expected Obj, but got Unknown
			//IL_032b: Unknown result type (might be due to invalid IL or missing references)
			//IL_035b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0387: Unknown result type (might be due to invalid IL or missing references)
			//IL_038c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0392: Expected Obj, but got Unknown
			//IL_0394: Unknown result type (might be due to invalid IL or missing references)
			//IL_0399: Unknown result type (might be due to invalid IL or missing references)
			//IL_039f: Expected Obj, but got Unknown
			//IL_039f: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a9: Expected Obj, but got Unknown
			//IL_03b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_03db: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_03eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_03fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_040b: Unknown result type (might be due to invalid IL or missing references)
			//IL_041b: Unknown result type (might be due to invalid IL or missing references)
			//IL_042b: Unknown result type (might be due to invalid IL or missing references)
			//IL_043b: Unknown result type (might be due to invalid IL or missing references)
			//IL_045f: Expected Obj, but got Unknown
			//IL_045a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0464: Expected Obj, but got Unknown
			//IL_0469: Expected Obj, but got Unknown
			//IL_04e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0537: Unknown result type (might be due to invalid IL or missing references)
			//IL_0571: Unknown result type (might be due to invalid IL or missing references)
			//IL_058e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0593: Unknown result type (might be due to invalid IL or missing references)
			//IL_059e: Unknown result type (might be due to invalid IL or missing references)
			//IL_05a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_05b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_05c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_05d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_05e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_05f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0617: Expected Obj, but got Unknown
			//IL_0612: Unknown result type (might be due to invalid IL or missing references)
			//IL_061c: Expected Obj, but got Unknown
			//IL_0621: Expected Obj, but got Unknown
			//IL_0676: Unknown result type (might be due to invalid IL or missing references)
			//IL_06b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_06cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_06d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_06dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_06e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_06f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0702: Unknown result type (might be due to invalid IL or missing references)
			//IL_0712: Unknown result type (might be due to invalid IL or missing references)
			//IL_0722: Unknown result type (might be due to invalid IL or missing references)
			//IL_0732: Unknown result type (might be due to invalid IL or missing references)
			//IL_0756: Expected Obj, but got Unknown
			//IL_0751: Unknown result type (might be due to invalid IL or missing references)
			//IL_075b: Expected Obj, but got Unknown
			//IL_0760: Expected Obj, but got Unknown
			//IL_07b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_07c2: Expected Obj, but got Unknown
			//IL_07c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0803: Unknown result type (might be due to invalid IL or missing references)
			//IL_0820: Unknown result type (might be due to invalid IL or missing references)
			//IL_0825: Unknown result type (might be due to invalid IL or missing references)
			//IL_0830: Unknown result type (might be due to invalid IL or missing references)
			//IL_0835: Unknown result type (might be due to invalid IL or missing references)
			//IL_0845: Unknown result type (might be due to invalid IL or missing references)
			//IL_0855: Unknown result type (might be due to invalid IL or missing references)
			//IL_0865: Unknown result type (might be due to invalid IL or missing references)
			//IL_0875: Unknown result type (might be due to invalid IL or missing references)
			//IL_0885: Unknown result type (might be due to invalid IL or missing references)
			//IL_08a9: Expected Obj, but got Unknown
			//IL_08a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_08ae: Expected Obj, but got Unknown
			//IL_08b3: Expected Obj, but got Unknown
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
			BoxView val71 = new BoxView();
			BindingExtension val72 = new BindingExtension();
			Editor val73 = new Editor();
			BindingExtension val74 = new BindingExtension();
			TapGestureRecognizer val75 = new TapGestureRecognizer();
			Label val76 = new Label();
			BindingExtension val77 = new BindingExtension();
			TapGestureRecognizer val78 = new TapGestureRecognizer();
			Label val79 = new Label();
			BindingExtension val80 = new BindingExtension();
			TapGestureRecognizer val81 = new TapGestureRecognizer();
			Label val82 = new Label();
			HorizontalStackLayout val83 = new HorizontalStackLayout();
			Grid val84 = new Grid();
			Grid val85 = new Grid();
			NameScope val86 = new NameScope();
			NameScope.SetNameScope((BindableObject)(object)val85, (INameScope)(object)val86);
			((Element)val71).transientNamescope = (INameScope)(object)val86;
			((Element)val84).transientNamescope = (INameScope)(object)val86;
			((Element)val73).transientNamescope = (INameScope)(object)val86;
			((Element)val83).transientNamescope = (INameScope)(object)val86;
			((Element)val76).transientNamescope = (INameScope)(object)val86;
			((Element)val75).transientNamescope = (INameScope)(object)val86;
			((Element)val79).transientNamescope = (INameScope)(object)val86;
			((Element)val78).transientNamescope = (INameScope)(object)val86;
			((Element)val82).transientNamescope = (INameScope)(object)val86;
			((Element)val81).transientNamescope = (INameScope)(object)val86;
			((BindableObject)val85).SetValue(View.MarginProperty, (object)new Thickness(5.0, 5.0, 5.0, 10.0));
			((BindableObject)val71).SetValue(VisualElement.BackgroundProperty, (object)Brush.White);
			((BindableObject)val71).SetValue(BoxView.CornerRadiusProperty, (object)new CornerRadius(5.0));
			((Layout)val85).Children.Add((IView)(object)val71);
			((BindableObject)val84).SetValue(Grid.RowDefinitionsProperty, (object)new RowDefinitionCollection(new RowDefinition[2]
			{
				new RowDefinition(GridLength.Star),
				new RowDefinition(GridLength.Auto)
			}));
			((BindableObject)val84).SetValue(Microsoft.Maui.Controls.Layout.PaddingProperty, (object)new Thickness(5.0));
			val72.Path = "Result";
			XamlServiceProvider val87 = new XamlServiceProvider();
			Type? typeFromHandle = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val88 = new XmlNamespaceResolver();
			val88.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val88.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val88.Add("pageGlobal", "clr-namespace:QFApp.Services.HeCai.mvcs.view.pages.global");
			val88.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
			val88.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			val88.Add("QFApp.Services.HeCai", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
			val87.Add(typeFromHandle, (object)new XamlTypeResolver((IXmlNamespaceResolver)val88, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_22).Assembly));
			BindingBase val89 = ((IMarkupExtension<BindingBase>)(object)val72).ProvideValue((IServiceProvider)val87);
			((BindableObject)val73).SetBinding(Editor.TextProperty, val89);
			((BindableObject)val73).SetValue(Editor.FontSizeProperty, (object)14.0);
			((BindableObject)val73).SetValue(Editor.CharacterSpacingProperty, (object)1.2);
			((BindableObject)val73).SetValue(Editor.TextColorProperty, (object)Colors.Black);
			((Layout)val84).Children.Add((IView)(object)val73);
			((BindableObject)val83).SetValue(Grid.RowProperty, (object)1);
			((BindableObject)val83).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.End);
			((BindableObject)val83).SetValue(StackBase.SpacingProperty, (object)20.0);
			((BindableObject)val76).SetValue(Label.TextProperty, (object)"+备忘");
			((BindableObject)val76).SetValue(Label.TextColorProperty, (object)Colors.CadetBlue);
			((BindableObject)val76).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.End);
			((BindableObject)val76).SetValue(View.MarginProperty, (object)new Thickness(5.0, 10.0, 10.0, 0.0));
			val74.Path = "AddToNotesCommand";
			XamlServiceProvider val90 = new XamlServiceProvider();
			Type? typeFromHandle2 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val91 = new XmlNamespaceResolver();
			val91.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val91.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val91.Add("pageGlobal", "clr-namespace:QFApp.Services.HeCai.mvcs.view.pages.global");
			val91.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
			val91.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			val91.Add("QFApp.Services.HeCai", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
			val90.Add(typeFromHandle2, (object)new XamlTypeResolver((IXmlNamespaceResolver)val91, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_22).Assembly));
			BindingBase val92 = ((IMarkupExtension<BindingBase>)(object)val74).ProvideValue((IServiceProvider)val90);
			((BindableObject)val75).SetBinding(TapGestureRecognizer.CommandProperty, val92);
			((View)val76).GestureRecognizers.Add((IGestureRecognizer)(object)val75);
			((Layout)val83).Children.Add((IView)(object)val76);
			((BindableObject)val79).SetValue(Label.TextProperty, (object)"重置");
			((BindableObject)val79).SetValue(Label.TextColorProperty, (object)Colors.BlueViolet);
			((BindableObject)val79).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.End);
			((BindableObject)val79).SetValue(View.MarginProperty, (object)new Thickness(5.0, 10.0, 10.0, 0.0));
			val77.Path = "ResetContentCommand";
			XamlServiceProvider val93 = new XamlServiceProvider();
			Type? typeFromHandle3 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val94 = new XmlNamespaceResolver();
			val94.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val94.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val94.Add("pageGlobal", "clr-namespace:QFApp.Services.HeCai.mvcs.view.pages.global");
			val94.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
			val94.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			val94.Add("QFApp.Services.HeCai", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
			val93.Add(typeFromHandle3, (object)new XamlTypeResolver((IXmlNamespaceResolver)val94, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_22).Assembly));
			BindingBase val95 = ((IMarkupExtension<BindingBase>)(object)val77).ProvideValue((IServiceProvider)val93);
			((BindableObject)val78).SetBinding(TapGestureRecognizer.CommandProperty, val95);
			((View)val79).GestureRecognizers.Add((IGestureRecognizer)(object)val78);
			((Layout)val83).Children.Add((IView)(object)val79);
			((BindableObject)val82).SetValue(Label.TextProperty, (object)"复制");
			((BindableObject)val82).SetValue(Label.TextColorProperty, (object)new Color(194f / 255f, 54f / 255f, 54f / 255f, 1f));
			((BindableObject)val82).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.End);
			((BindableObject)val82).SetValue(View.MarginProperty, (object)new Thickness(5.0, 10.0, 10.0, 0.0));
			val80.Path = "CopyContentCommand";
			XamlServiceProvider val96 = new XamlServiceProvider();
			Type? typeFromHandle4 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val97 = new XmlNamespaceResolver();
			val97.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val97.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val97.Add("pageGlobal", "clr-namespace:QFApp.Services.HeCai.mvcs.view.pages.global");
			val97.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
			val97.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			val97.Add("QFApp.Services.HeCai", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
			val96.Add(typeFromHandle4, (object)new XamlTypeResolver((IXmlNamespaceResolver)val97, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_22).Assembly));
			BindingBase val98 = ((IMarkupExtension<BindingBase>)(object)val80).ProvideValue((IServiceProvider)val96);
			((BindableObject)val81).SetBinding(TapGestureRecognizer.CommandProperty, val98);
			((View)val82).GestureRecognizers.Add((IGestureRecognizer)(object)val81);
			((Layout)val83).Children.Add((IView)(object)val82);
			((Layout)val84).Children.Add((IView)(object)val83);
			((Layout)val85).Children.Add((IView)(object)val84);
			return val85;
		}
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private _PageBase me;

	public TmToolStatisticationModeResultPage()
	{
		InitializeComponent();
	}

	private void me_Loaded(object sender, EventArgs e)
	{
	}

	// ===== 用户要求：统计结果每一条「〖N次〗」后面都带一个「复制」按钮，自己点哪条复制哪条 =====
	private bool _customBuilt;

	protected override void OnAppearing()
	{
		base.OnAppearing();
		try
		{
			if (_customBuilt) return;
			_customBuilt = true;
			Content = BuildResultUi();
		}
		catch { }
	}

	/// <summary>截取一条「〖N次〗:号码…」里的纯号码（去 🔥/★/☆/括号/共N码）。</summary>
	private static string GroupNumbers(string line)
	{
		try
		{
			if (string.IsNullOrEmpty(line)) return "";
			int a = line.IndexOf('〖');
			int b = line.IndexOf("次〗", StringComparison.Ordinal);
			if (a < 0 || b <= a) return "";
			// 实测结果行没有冒号：「〖01次〗 03 04 …（共18码）」；也兼容带冒号的旧写法
			string data = line.Substring(b + "次〗".Length).TrimStart();
			if (data.Length > 0 && (data[0] == ':' || data[0] == '：')) data = data.Substring(1).TrimStart();
			int par = data.IndexOf('（');
			if (par < 0) par = data.IndexOf('(');
			if (par >= 0) data = data.Substring(0, par);
			data = data.Replace("🔥", "").Replace("★", "").Replace("☆", "");
			List<string> nums = new List<string>();
			foreach (string tok in data.Split(new char[] { ' ', ',', '，', '\t' }, StringSplitOptions.RemoveEmptyEntries))
			{
				string t = tok.Trim();
				int v;
				if (t.Length >= 1 && t.Length <= 2 && int.TryParse(t, out v)) nums.Add(v.ToString("00"));
			}
			return string.Join(" ", nums.ToArray());
		}
		catch { return ""; }
	}

	private async System.Threading.Tasks.Task CopyGroupLineAsync(string line, string count)
	{
		try
		{
			string nums = GroupNumbers(line);
			if (nums.Length == 0)
			{
				await ((IAlert)Toast.Make("这行没有可复制的号码", (ToastDuration)0, 14.0)).Show(default(CancellationToken));
				return;
			}
			await Clipboard.Default.SetTextAsync(nums);
			await ((IAlert)Toast.Make("已复制 " + count + "次 号码", (ToastDuration)0, 14.0)).Show(default(CancellationToken));
		}
		catch { }
	}

	private View BuildResultUi()
	{
		Grid root = new Grid { BackgroundColor = Colors.White };
		root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
		root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Star });
		root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

		// 顶部：返回 + 标题
		Grid top = new Grid { ColumnSpacing = 6, Padding = new Thickness(8, 8, 8, 4) };
		top.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		top.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		Button back = new Button { Text = "‹ 返回", FontSize = 14, HeightRequest = 34, Padding = new Thickness(8, 0), BackgroundColor = Colors.Transparent, TextColor = Color.FromArgb("#2F6BFF") };
		back.Clicked += async delegate { try { await HeCaiNav.BackAsync(); } catch { try { await Navigation.PopAsync(); } catch { } } };
		top.Add(back, 0, 0);
		top.Add(new Label { Text = "统计结果", FontSize = 17, FontAttributes = FontAttributes.Bold, TextColor = Color.FromArgb("#1F2A36"), VerticalOptions = LayoutOptions.Center, HorizontalOptions = LayoutOptions.Center }, 1, 0);
		root.Add(top, 0, 0);

		// 统计结果正文：每条 〖N次〗 后面一个「复制」按钮
		VerticalStackLayout body = new VerticalStackLayout { Spacing = 4, Padding = new Thickness(14, 4, 10, 16) };
		try
		{
			ObservableCollection<StatisticationItemModel> items = MyGlobalData.Instance.TmpResultModelList;
			bool firstItem = true;
			foreach (StatisticationItemModel it in items)
			{
				if (it == null || string.IsNullOrEmpty(it.Result)) continue;
				if (!firstItem) body.Children.Add(new BoxView { HeightRequest = 1, Color = Color.FromArgb("#E8ECF1"), Margin = new Thickness(0, 10, 0, 8) });
				firstItem = false;
				foreach (string raw in it.Result.Replace("\r", "").Split('\n'))
				{
					string line = raw.TrimEnd();
					if (line.Trim().Length == 0) continue;
					bool isStat = line.IndexOf('〖') >= 0 && line.IndexOf("次〗", StringComparison.Ordinal) > 0;
					if (isStat)
					{
						// 用户要求：复制按钮紧跟在每行末尾「（共N码）」后面 —— 用 FlexLayout 让号码自然换行，按钮接在（共N码）之后
						int aa0 = line.IndexOf('〖');
						int bb0 = line.IndexOf("次〗", StringComparison.Ordinal);
						string cnt0 = (aa0 >= 0 && bb0 > aa0) ? line.Substring(aa0 + 1, bb0 - aa0 - 1).Trim() : "";
						int c0 = line.IndexOf(':', bb0 >= 0 ? bb0 : 0);
						string prefix = c0 >= 0 ? line.Substring(0, c0 + 1) : line;
						string rest = c0 >= 0 ? line.Substring(c0 + 1).Trim() : "";
						int par0 = rest.IndexOf('（');
						if (par0 < 0) par0 = rest.IndexOf('(');
						string bodyNums = par0 >= 0 ? rest.Substring(0, par0).Trim() : rest;
						string suffix = par0 >= 0 ? rest.Substring(par0).Trim() : "";
						FlexLayout flow = new FlexLayout
						{
							Wrap = FlexWrap.Wrap,
							Direction = FlexDirection.Row,
							AlignItems = FlexAlignItems.Center,
							JustifyContent = FlexJustify.Start,
							Margin = new Thickness(0, 2, 0, 4)
						};
						flow.Children.Add(new Label { Text = prefix, FontSize = 15, FontAttributes = FontAttributes.Bold, TextColor = Color.FromArgb("#1F2A36"), Margin = new Thickness(0, 2, 6, 2) });
						foreach (string tok in bodyNums.Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries))
						{
							flow.Children.Add(new Label { Text = tok, FontSize = 15, TextColor = Color.FromArgb("#1F2A36"), Margin = new Thickness(0, 3, 6, 3) });
						}
						if (suffix.Length > 0)
							flow.Children.Add(new Label { Text = suffix, FontSize = 15, TextColor = Color.FromArgb("#1F2A36"), Margin = new Thickness(0, 3, 4, 3) });
						Button cp = new Button
						{
							Text = "复制",
							FontSize = 10.5,
							HeightRequest = 26,
							WidthRequest = 48,
							MinimumWidthRequest = 0,
							Padding = new Thickness(4, 0),
							CornerRadius = 7,
							BackgroundColor = Color.FromArgb("#EAF1FF"),
							TextColor = Color.FromArgb("#1B3A8B"),
							VerticalOptions = LayoutOptions.Center,
							HorizontalOptions = LayoutOptions.Start,
							Margin = new Thickness(0, 1, 0, 1)
						};
						string capturedLine = line, capturedCnt = cnt0;
						cp.Clicked += async delegate { await CopyGroupLineAsync(capturedLine, capturedCnt); };
						flow.Children.Add(cp);
						body.Children.Add(flow);
					}
					else
					{
						bool isTitle = line.StartsWith("预测期号") || line.StartsWith("📅");
						bool isSub = line.StartsWith("彩种") || line.StartsWith("类型");
						bool isHead = line.StartsWith("【");
						bool isSep = line.StartsWith("──");
						body.Children.Add(new Label
						{
							Text = line,
							FontSize = isTitle ? 17 : (isHead ? 15.5 : 15),
							FontAttributes = (isTitle || isHead) ? FontAttributes.Bold : FontAttributes.None,
							TextColor = isSep ? Color.FromArgb("#8A97A5") : (isSub ? Color.FromArgb("#1F2A36") : Color.FromArgb("#1F2A36")),
							LineBreakMode = LineBreakMode.WordWrap,
							Margin = new Thickness(0, isHead ? 8 : 0, 0, 0)
						});
					}
				}
			}
		}
		catch { }
		ScrollView scroll = new ScrollView { Content = body };
		root.Add(scroll, 0, 1);

		// 底部：+备忘 / 重置 / 复制 / 分享
		Grid bottom = new Grid { ColumnSpacing = 0, Padding = new Thickness(4, 4, 4, 8) };
		for (int i = 0; i < 5; i++) bottom.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		Button noteBtn = new Button { Text = "+备忘", FontSize = 14, HeightRequest = 42, BackgroundColor = Colors.Transparent, TextColor = Color.FromArgb("#2A9D8F") };
		noteBtn.Clicked += async delegate
		{
			try
			{
				string all = getAllResult();
				if (!string.IsNullOrEmpty(all)) { NoteBookModel.Instance.Add(all); NoteBookModel.Instance.Save(); }
			}
			catch { }
			await System.Threading.Tasks.Task.CompletedTask;
		};
		Button resetBtn = new Button { Text = "重置", FontSize = 14, HeightRequest = 42, BackgroundColor = Colors.Transparent, TextColor = Color.FromArgb("#7B3FF2") };
		resetBtn.Clicked += delegate
		{
			try
			{
				foreach (StatisticationItemModel it in MyGlobalData.Instance.TmpResultModelList)
				{
					if (it != null && !string.IsNullOrEmpty(it.ResetResult)) it.Result = it.ResetResult;
				}
				_customBuilt = false;
				Content = BuildResultUi();
			}
			catch { }
		};
		Button copyBtn = new Button { Text = "复制", FontSize = 14, HeightRequest = 42, BackgroundColor = Colors.Transparent, TextColor = Color.FromArgb("#D9534F") };
		copyBtn.Clicked += async delegate
		{
			try
			{
				string nums = StatisticationItemModel.NumbersOnly(getAllResult());
				if (nums.Length > 0)
				{
					await Clipboard.Default.SetTextAsync(nums);
					await ((IAlert)Toast.Make("已复制号码", (ToastDuration)0, 14.0)).Show(default(CancellationToken));
				}
			}
			catch { }
		};
		Button shareBtn = new Button { Text = "分享", FontSize = 14, HeightRequest = 42, BackgroundColor = Colors.Transparent, TextColor = Color.FromArgb("#1B3A8B") };
		shareBtn.Clicked += async delegate
		{
			try
			{
				string all = getAllResult();
				if (!string.IsNullOrEmpty(all))
					await Share.Default.RequestAsync(new ShareTextRequest { Title = "统计结果", Text = all, Subject = "" });
			}
			catch { }
		};
		Button dshBtn = new Button { Text = "DSH Go", FontSize = 13, HeightRequest = 42, BackgroundColor = Colors.Transparent, TextColor = Color.FromArgb("#2F6BFF"), Padding = new Thickness(2, 0) };
		dshBtn.Clicked += async delegate
		{
			try
			{
				string all = getAllResult();
				string note = "请帮我分析这份号码统计结果，并结合当前彩种、最新开奖给出下一期选号参考。";
				string prompt = QFApp.Services.DshGoShare.BuildPrompt(note, all);
				await QFApp.Services.DshGoShare.ShareAsync(this, prompt);
			}
			catch { }
		};
		bottom.Add(noteBtn, 0, 0);
		bottom.Add(resetBtn, 1, 0);
		bottom.Add(copyBtn, 2, 0);
		bottom.Add(shareBtn, 3, 0);
		bottom.Add(dshBtn, 4, 0);
		root.Add(bottom, 0, 2);
		return root;
	}

	private async void handlerRouteNotePage(object sender, TappedEventArgs e)
	{
		await HeCaiNav.GoAsync("NotePage");
	}

	private string getAllResult()
	{
		DateTime now = DateTime.Now;
		ObservableCollection<StatisticationItemModel> tmpResultModelList = MyGlobalData.Instance.TmpResultModelList;
		List<string> list = new List<string>();
		for (int i = 0; i < tmpResultModelList.Count; i++)
		{
			list.Add(tmpResultModelList[i].Result);
		}
		// 用户要求：保存/复制全部结果不要带「好彩头挑码助手 安卓版/网址」广告头，只留统计结果 + 时间
		return string.Join("\r\n", list) + "\r\n\r\n[" + now.ToString("yyyy/M/d HH:mm:ss") + "]";
	}

	private async void handlerTapAllToNote(object sender, TappedEventArgs e)
	{
		string allResult = getAllResult();
		if (!string.IsNullOrEmpty(allResult))
		{
			NoteBookModel.Instance.Add(allResult);
			NoteBookModel.Instance.Save();
			// 用户要求：保存不要弹窗/提示，静默保存即可
		}
	}

	private async void handlerTapCopyAll(object sender, TappedEventArgs e)
	{
		// 用户要求：复制全部也只复制统计出来的号码（纯数字，一行一组）
		string allResult = getAllResult();
		string nums = StatisticationItemModel.NumbersOnly(allResult);
		if (!string.IsNullOrEmpty(nums))
		{
			await Clipboard.Default.SetTextAsync(nums);
			await ((IAlert)Toast.Make("已复制号码", (ToastDuration)0, 14.0)).Show(default(CancellationToken));
		}
	}

	private async void handlerTapShareAll(object sender, TappedEventArgs e)
	{
		string subject = "";
		string allResult = getAllResult();
		if (!string.IsNullOrEmpty(allResult))
		{
			await Share.Default.RequestAsync(new ShareTextRequest
			{
				Title = "统计结果",
				Text = allResult,
				Subject = subject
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
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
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
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Expected Obj, but got Unknown
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Expected Obj, but got Unknown
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Expected Obj, but got Unknown
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Expected Obj, but got Unknown
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Expected Obj, but got Unknown
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Expected Obj, but got Unknown
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Expected Obj, but got Unknown
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Expected Obj, but got Unknown
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0359: Unknown result type (might be due to invalid IL or missing references)
		//IL_0363: Expected Obj, but got Unknown
		//IL_03d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0408: Unknown result type (might be due to invalid IL or missing references)
		//IL_042c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0442: Unknown result type (might be due to invalid IL or missing references)
		//IL_0496: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_053f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0544: Unknown result type (might be due to invalid IL or missing references)
		//IL_054f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0554: Unknown result type (might be due to invalid IL or missing references)
		//IL_0564: Unknown result type (might be due to invalid IL or missing references)
		//IL_0574: Unknown result type (might be due to invalid IL or missing references)
		//IL_0584: Unknown result type (might be due to invalid IL or missing references)
		//IL_0594: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c8: Expected Obj, but got Unknown
		//IL_05c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cd: Expected Obj, but got Unknown
		//IL_05d2: Expected Obj, but got Unknown
		//IL_0616: Unknown result type (might be due to invalid IL or missing references)
		//IL_0650: Unknown result type (might be due to invalid IL or missing references)
		//IL_067a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0684: Expected Obj, but got Unknown
		//IL_06ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0701: Unknown result type (might be due to invalid IL or missing references)
		//IL_0711: Unknown result type (might be due to invalid IL or missing references)
		//IL_0735: Expected Obj, but got Unknown
		//IL_0730: Unknown result type (might be due to invalid IL or missing references)
		//IL_073a: Expected Obj, but got Unknown
		//IL_073f: Expected Obj, but got Unknown
		//IL_07a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b3: Expected Obj, but got Unknown
		//IL_07b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c0: Expected Obj, but got Unknown
		//IL_07c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ca: Expected Obj, but got Unknown
		//IL_0805: Unknown result type (might be due to invalid IL or missing references)
		//IL_080a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0815: Unknown result type (might be due to invalid IL or missing references)
		//IL_081a: Unknown result type (might be due to invalid IL or missing references)
		//IL_082a: Unknown result type (might be due to invalid IL or missing references)
		//IL_083a: Unknown result type (might be due to invalid IL or missing references)
		//IL_084a: Unknown result type (might be due to invalid IL or missing references)
		//IL_085a: Unknown result type (might be due to invalid IL or missing references)
		//IL_086a: Unknown result type (might be due to invalid IL or missing references)
		//IL_088e: Expected Obj, but got Unknown
		//IL_0889: Unknown result type (might be due to invalid IL or missing references)
		//IL_0893: Expected Obj, but got Unknown
		//IL_0898: Expected Obj, but got Unknown
		//IL_08d3: Unknown result type (might be due to invalid IL or missing references)
		TapGestureRecognizer val = new TapGestureRecognizer();
		IconTintColorBehavior val2 = new IconTintColorBehavior();
		Image val3 = new Image();
		HorizontalStackLayout val4 = new HorizontalStackLayout();
		StatusBarView statusBarView = new StatusBarView();
		BoxView val5 = new BoxView();
		BindingExtension val6 = new BindingExtension();
		TapGestureRecognizer val7 = new TapGestureRecognizer();
		Label val8 = new Label();
		BindingExtension val9 = new BindingExtension();
		TapGestureRecognizer val10 = new TapGestureRecognizer();
		Label val11 = new Label();
		HorizontalStackLayout val12 = new HorizontalStackLayout();
		Grid val13 = new Grid();
		MyGlobalData instance = MyGlobalData.Instance;
		BindingExtension val14 = new BindingExtension();
		DataTemplate val15 = new DataTemplate();
		VerticalStackLayout val16 = new VerticalStackLayout();
		ScrollView val17 = new ScrollView();
		Grid val18 = new Grid();
		NavigationBarView navigationBarView = new NavigationBarView();
		Grid val19 = new Grid();
		TmToolStatisticationModeResultPage tmToolStatisticationModeResultPage;
		NameScope val20 = (NameScope)(((object)NameScope.GetNameScope((BindableObject)(object)(tmToolStatisticationModeResultPage = this))) ?? ((object)new NameScope()));
		NameScope.SetNameScope((BindableObject)(object)tmToolStatisticationModeResultPage, (INameScope)(object)val20);
		((INameScope)val20).RegisterName("me", (object)tmToolStatisticationModeResultPage);
		if (((Element)tmToolStatisticationModeResultPage).StyleId == null)
		{
			((Element)tmToolStatisticationModeResultPage).StyleId = "me";
		}
		((Element)val19).transientNamescope = (INameScope)(object)val20;
		((Element)statusBarView).transientNamescope = (INameScope)(object)val20;
		((Element)val4).transientNamescope = (INameScope)(object)val20;
		((Element)val3).transientNamescope = (INameScope)(object)val20;
		((Element)val).transientNamescope = (INameScope)(object)val20;
		((Element)val13).transientNamescope = (INameScope)(object)val20;
		((Element)val5).transientNamescope = (INameScope)(object)val20;
		((Element)val12).transientNamescope = (INameScope)(object)val20;
		((Element)val8).transientNamescope = (INameScope)(object)val20;
		((Element)val7).transientNamescope = (INameScope)(object)val20;
		((Element)val11).transientNamescope = (INameScope)(object)val20;
		((Element)val10).transientNamescope = (INameScope)(object)val20;
		((Element)val18).transientNamescope = (INameScope)(object)val20;
		((Element)val17).transientNamescope = (INameScope)(object)val20;
		((Element)val16).transientNamescope = (INameScope)(object)val20;
		((Element)navigationBarView).transientNamescope = (INameScope)(object)val20;
		me = tmToolStatisticationModeResultPage;
		((BindableObject)tmToolStatisticationModeResultPage).SetValue(Shell.NavBarIsVisibleProperty, (object)false);
		((BindableObject)tmToolStatisticationModeResultPage).SetValue(VisualElement.BackgroundProperty, (object)new SolidColorBrush(new Color(32f / 255f, 31f / 255f, 31f / 255f, 1f)));
		((BindableObject)tmToolStatisticationModeResultPage).SetValue(Page.TitleProperty, (object)"统计结果");
		((VisualElement)tmToolStatisticationModeResultPage).Loaded += tmToolStatisticationModeResultPage.me_Loaded;
		((BindableObject)val19).SetValue(Grid.RowDefinitionsProperty, (object)new RowDefinitionCollection(new RowDefinition[4]
		{
			new RowDefinition(GridLength.Auto),
			new RowDefinition(GridLength.Auto),
			new RowDefinition(GridLength.Star),
			new RowDefinition(GridLength.Auto)
		}));
		((BindableObject)val19).SetValue(VisualElement.BackgroundProperty, (object)Brush.LightGray);
		((BindableObject)statusBarView).SetValue(StatusBarView.TitleProperty, (object)"统计结果");
		((BindableObject)statusBarView).SetValue(VisualElement.BackgroundProperty, (object)Brush.LightGray);
		((BindableObject)val4).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.End);
		((BindableObject)val4).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
		((BindableObject)val4).SetValue(StackBase.SpacingProperty, (object)5.0);
		((BindableObject)val4).SetValue(View.MarginProperty, (object)new Thickness(0.0, 0.0, 10.0, 0.0));
		((BindableObject)val3).SetValue(Image.SourceProperty, (object)ImageSource.FromFile("icon_note.png"));
		((BindableObject)val3).SetValue(Image.AspectProperty, (object)(Aspect)0);
		((BindableObject)val3).SetValue(VisualElement.WidthRequestProperty, (object)24.0);
		((BindableObject)val3).SetValue(VisualElement.HeightRequestProperty, (object)24.0);
		val.Tapped += tmToolStatisticationModeResultPage.handlerRouteNotePage;
		((View)val3).GestureRecognizers.Add((IGestureRecognizer)(object)val);
		((BindableObject)val2).SetValue(IconTintColorBehavior.TintColorProperty, (object)new Color(32f / 255f, 31f / 255f, 31f / 255f, 1f));
		((ICollection<Behavior>)((BindableObject)val3).GetValue(VisualElement.BehaviorsProperty)).Add((Behavior)(object)val2);
		((Layout)val4).Children.Add((IView)(object)val3);
		((BindableObject)statusBarView).SetValue(StatusBarView.SlotRightContentProperty, (object)val4);
		((Layout)val19).Children.Add((IView)(object)statusBarView);
		((BindableObject)val13).SetValue(Grid.RowProperty, (object)1);
		((BindableObject)val13).SetValue(View.MarginProperty, (object)new Thickness(5.0, 5.0, 5.0, 10.0));
		((BindableObject)val5).SetValue(VisualElement.BackgroundProperty, (object)Brush.White);
		((BindableObject)val5).SetValue(BoxView.CornerRadiusProperty, (object)new CornerRadius(5.0));
		((Layout)val13).Children.Add((IView)(object)val5);
		((BindableObject)val12).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
		((BindableObject)val12).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.End);
		((BindableObject)val12).SetValue(StackBase.SpacingProperty, (object)5.0);
		((BindableObject)val12).SetValue(View.MarginProperty, (object)new Thickness(0.0, 10.0, 10.0, 10.0));
		((BindableObject)val8).SetValue(Label.TextProperty, (object)"全部添加备忘");
		((BindableObject)val8).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
		((BindableObject)val8).SetValue(View.MarginProperty, (object)new Thickness(0.0, 0.0, 10.0, 0.0));
		((BindableObject)val8).SetValue(Label.TextColorProperty, (object)Colors.CadetBlue);
		((BindableObject)val8).SetValue(Label.FontAttributesProperty, (object)(FontAttributes)1);
		val7.Tapped += tmToolStatisticationModeResultPage.handlerTapAllToNote;
		XamlServiceProvider val21 = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val22 = new XmlNamespaceResolver();
		val22.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val22.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val22.Add("pageGlobal", "clr-namespace:QFApp.Services.HeCai.mvcs.view.pages.global");
		val22.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
		val22.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val22.Add("QFApp.Services.HeCai", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
		val21.Add(typeFromHandle, (object)new XamlTypeResolver((IXmlNamespaceResolver)val22, typeof(TmToolStatisticationModeResultPage).Assembly));
		BindingBase val23 = ((IMarkupExtension<BindingBase>)(object)val6).ProvideValue((IServiceProvider)val21);
		((BindableObject)val7).SetBinding(TapGestureRecognizer.CommandParameterProperty, val23);
		((View)val8).GestureRecognizers.Add((IGestureRecognizer)(object)val7);
		((Layout)val12).Children.Add((IView)(object)val8);
		((BindableObject)val11).SetValue(Label.TextProperty, (object)"复制全部");
		((BindableObject)val11).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
		((BindableObject)val11).SetValue(View.MarginProperty, (object)new Thickness(0.0, 0.0, 10.0, 0.0));
		((BindableObject)val11).SetValue(Label.TextColorProperty, (object)new Color(162f / 255f, 9f / 255f, 9f / 255f, 1f));
		((BindableObject)val11).SetValue(Label.FontAttributesProperty, (object)(FontAttributes)1);
		val10.Tapped += tmToolStatisticationModeResultPage.handlerTapCopyAll;
		XamlServiceProvider val24 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val25 = new XmlNamespaceResolver();
		val25.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val25.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val25.Add("pageGlobal", "clr-namespace:QFApp.Services.HeCai.mvcs.view.pages.global");
		val25.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
		val25.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val25.Add("QFApp.Services.HeCai", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
		val24.Add(typeFromHandle2, (object)new XamlTypeResolver((IXmlNamespaceResolver)val25, typeof(TmToolStatisticationModeResultPage).Assembly));
		BindingBase val26 = ((IMarkupExtension<BindingBase>)(object)val9).ProvideValue((IServiceProvider)val24);
		((BindableObject)val10).SetBinding(TapGestureRecognizer.CommandParameterProperty, val26);
		((View)val11).GestureRecognizers.Add((IGestureRecognizer)(object)val10);
		((Layout)val12).Children.Add((IView)(object)val11);
		((Layout)val13).Children.Add((IView)(object)val12);
		((Layout)val19).Children.Add((IView)(object)val13);
		((BindableObject)val18).SetValue(Grid.RowProperty, (object)2);
		((BindableObject)val18).SetValue(Grid.RowDefinitionsProperty, (object)new RowDefinitionCollection(new RowDefinition[2]
		{
			new RowDefinition(GridLength.Auto),
			new RowDefinition(GridLength.Star)
		}));
		((BindableObject)val17).SetValue(Grid.RowProperty, (object)1);
		((BindableObject)val17).SetValue(ScrollView.OrientationProperty, (object)(ScrollOrientation)0);
		val14.Source = instance;
		val14.Path = "TmpResultModelList";
		XamlServiceProvider val27 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val28 = new XmlNamespaceResolver();
		val28.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val28.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val28.Add("pageGlobal", "clr-namespace:QFApp.Services.HeCai.mvcs.view.pages.global");
		val28.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
		val28.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val28.Add("QFApp.Services.HeCai", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
		val27.Add(typeFromHandle3, (object)new XamlTypeResolver((IXmlNamespaceResolver)val28, typeof(TmToolStatisticationModeResultPage).Assembly));
		BindingBase val29 = ((IMarkupExtension<BindingBase>)(object)val14).ProvideValue((IServiceProvider)val27);
		((BindableObject)val16).SetBinding(BindableLayout.ItemsSourceProperty, val29);
		((BindableObject)val16).SetValue(Microsoft.Maui.Controls.Layout.PaddingProperty, (object)new Thickness(0.0, 0.0, 0.0, 20.0));
		NameScope _scope0 = val20;
		NameScope _scope1 = val20;
		NameScope _scope2 = val20;
		NameScope _scope3 = val20;
		NameScope _scope4 = val20;
		NameScope _scope5 = val20;
		NameScope _scope6 = val20;
		NameScope _scope7 = val20;
		NameScope _scope8 = val20;
		NameScope _scope9 = val20;
		NameScope _scope10 = val20;
		NameScope _scope11 = val20;
		NameScope _scope12 = val20;
		NameScope _scope13 = val20;
		NameScope _scope14 = val20;
		NameScope _scope15 = val20;
		NameScope _scope16 = val20;
		NameScope _scope17 = val20;
		NameScope _scope18 = val20;
		NameScope _scope19 = val20;
		NameScope _scope20 = val20;
		NameScope _scope21 = val20;
		NameScope _scope22 = val20;
		NameScope _scope23 = val20;
		NameScope _scope24 = val20;
		NameScope _scope25 = val20;
		NameScope _scope26 = val20;
		NameScope _scope27 = val20;
		NameScope _scope28 = val20;
		NameScope _scope29 = val20;
		NameScope _scope30 = val20;
		NameScope _scope31 = val20;
		NameScope _scope32 = val20;
		NameScope _scope33 = val20;
		NameScope _scope34 = val20;
		NameScope _scope35 = val20;
		NameScope _scope36 = val20;
		NameScope _scope37 = val20;
		NameScope _scope38 = val20;
		NameScope _scope39 = val20;
		NameScope _scope40 = val20;
		NameScope _scope41 = val20;
		NameScope _scope42 = val20;
		NameScope _scope43 = val20;
		NameScope _scope44 = val20;
		NameScope _scope45 = val20;
		NameScope _scope46 = val20;
		NameScope _scope47 = val20;
		NameScope _scope48 = val20;
		NameScope _scope49 = val20;
		NameScope _scope50 = val20;
		NameScope _scope51 = val20;
		NameScope _scope52 = val20;
		NameScope _scope53 = val20;
		NameScope _scope54 = val20;
		NameScope _scope55 = val20;
		NameScope _scope56 = val20;
		NameScope _scope57 = val20;
		NameScope _scope58 = val20;
		NameScope _scope59 = val20;
		NameScope _scope60 = val20;
		NameScope _scope61 = val20;
		NameScope _scope62 = val20;
		NameScope _scope63 = val20;
		NameScope _scope64 = val20;
		NameScope _scope65 = val20;
		NameScope _scope66 = val20;
		NameScope _scope67 = val20;
		NameScope _scope68 = val20;
		NameScope _scope69 = val20;
		object[] array = new object[0 + 6];
		array[0] = val15;
		array[1] = val16;
		array[2] = val17;
		array[3] = val18;
		array[4] = val19;
		array[5] = tmToolStatisticationModeResultPage;
		object[] parentValues = array;
		TmToolStatisticationModeResultPage root = tmToolStatisticationModeResultPage;
		((ElementTemplate)val15).LoadTemplate = () =>
		{
			//IL_022d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0234: Expected Obj, but got Unknown
			//IL_0234: Unknown result type (might be due to invalid IL or missing references)
			//IL_023b: Expected Obj, but got Unknown
			//IL_023b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0242: Expected Obj, but got Unknown
			//IL_0242: Unknown result type (might be due to invalid IL or missing references)
			//IL_0249: Expected Obj, but got Unknown
			//IL_0249: Unknown result type (might be due to invalid IL or missing references)
			//IL_0250: Expected Obj, but got Unknown
			//IL_0250: Unknown result type (might be due to invalid IL or missing references)
			//IL_0257: Expected Obj, but got Unknown
			//IL_0257: Unknown result type (might be due to invalid IL or missing references)
			//IL_025e: Expected Obj, but got Unknown
			//IL_025e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0265: Expected Obj, but got Unknown
			//IL_0265: Unknown result type (might be due to invalid IL or missing references)
			//IL_026c: Expected Obj, but got Unknown
			//IL_026c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0273: Expected Obj, but got Unknown
			//IL_0273: Unknown result type (might be due to invalid IL or missing references)
			//IL_027a: Expected Obj, but got Unknown
			//IL_027a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0281: Expected Obj, but got Unknown
			//IL_0281: Unknown result type (might be due to invalid IL or missing references)
			//IL_0288: Expected Obj, but got Unknown
			//IL_0288: Unknown result type (might be due to invalid IL or missing references)
			//IL_028f: Expected Obj, but got Unknown
			//IL_028f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0296: Expected Obj, but got Unknown
			//IL_0296: Unknown result type (might be due to invalid IL or missing references)
			//IL_029d: Expected Obj, but got Unknown
			//IL_032b: Unknown result type (might be due to invalid IL or missing references)
			//IL_035b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0387: Unknown result type (might be due to invalid IL or missing references)
			//IL_038c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0392: Expected Obj, but got Unknown
			//IL_0394: Unknown result type (might be due to invalid IL or missing references)
			//IL_0399: Unknown result type (might be due to invalid IL or missing references)
			//IL_039f: Expected Obj, but got Unknown
			//IL_039f: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a9: Expected Obj, but got Unknown
			//IL_03b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_03db: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_03eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_03fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_040b: Unknown result type (might be due to invalid IL or missing references)
			//IL_041b: Unknown result type (might be due to invalid IL or missing references)
			//IL_042b: Unknown result type (might be due to invalid IL or missing references)
			//IL_043b: Unknown result type (might be due to invalid IL or missing references)
			//IL_045f: Expected Obj, but got Unknown
			//IL_045a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0464: Expected Obj, but got Unknown
			//IL_0469: Expected Obj, but got Unknown
			//IL_04e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0537: Unknown result type (might be due to invalid IL or missing references)
			//IL_0571: Unknown result type (might be due to invalid IL or missing references)
			//IL_058e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0593: Unknown result type (might be due to invalid IL or missing references)
			//IL_059e: Unknown result type (might be due to invalid IL or missing references)
			//IL_05a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_05b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_05c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_05d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_05e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_05f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0617: Expected Obj, but got Unknown
			//IL_0612: Unknown result type (might be due to invalid IL or missing references)
			//IL_061c: Expected Obj, but got Unknown
			//IL_0621: Expected Obj, but got Unknown
			//IL_0676: Unknown result type (might be due to invalid IL or missing references)
			//IL_06b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_06cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_06d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_06dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_06e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_06f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0702: Unknown result type (might be due to invalid IL or missing references)
			//IL_0712: Unknown result type (might be due to invalid IL or missing references)
			//IL_0722: Unknown result type (might be due to invalid IL or missing references)
			//IL_0732: Unknown result type (might be due to invalid IL or missing references)
			//IL_0756: Expected Obj, but got Unknown
			//IL_0751: Unknown result type (might be due to invalid IL or missing references)
			//IL_075b: Expected Obj, but got Unknown
			//IL_0760: Expected Obj, but got Unknown
			//IL_07b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_07c2: Expected Obj, but got Unknown
			//IL_07c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0803: Unknown result type (might be due to invalid IL or missing references)
			//IL_0820: Unknown result type (might be due to invalid IL or missing references)
			//IL_0825: Unknown result type (might be due to invalid IL or missing references)
			//IL_0830: Unknown result type (might be due to invalid IL or missing references)
			//IL_0835: Unknown result type (might be due to invalid IL or missing references)
			//IL_0845: Unknown result type (might be due to invalid IL or missing references)
			//IL_0855: Unknown result type (might be due to invalid IL or missing references)
			//IL_0865: Unknown result type (might be due to invalid IL or missing references)
			//IL_0875: Unknown result type (might be due to invalid IL or missing references)
			//IL_0885: Unknown result type (might be due to invalid IL or missing references)
			//IL_08a9: Expected Obj, but got Unknown
			//IL_08a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_08ae: Expected Obj, but got Unknown
			//IL_08b3: Expected Obj, but got Unknown
			NameScope val30 = _scope0;
			NameScope val31 = _scope1;
			NameScope val32 = _scope2;
			NameScope val33 = _scope3;
			NameScope val34 = _scope4;
			NameScope val35 = _scope5;
			NameScope val36 = _scope6;
			NameScope val37 = _scope7;
			NameScope val38 = _scope8;
			NameScope val39 = _scope9;
			NameScope val40 = _scope10;
			NameScope val41 = _scope11;
			NameScope val42 = _scope12;
			NameScope val43 = _scope13;
			NameScope val44 = _scope14;
			NameScope val45 = _scope15;
			NameScope val46 = _scope16;
			NameScope val47 = _scope17;
			NameScope val48 = _scope18;
			NameScope val49 = _scope19;
			NameScope val50 = _scope20;
			NameScope val51 = _scope21;
			NameScope val52 = _scope22;
			NameScope val53 = _scope23;
			NameScope val54 = _scope24;
			NameScope val55 = _scope25;
			NameScope val56 = _scope26;
			NameScope val57 = _scope27;
			NameScope val58 = _scope28;
			NameScope val59 = _scope29;
			NameScope val60 = _scope30;
			NameScope val61 = _scope31;
			NameScope val62 = _scope32;
			NameScope val63 = _scope33;
			NameScope val64 = _scope34;
			NameScope val65 = _scope35;
			NameScope val66 = _scope36;
			NameScope val67 = _scope37;
			NameScope val68 = _scope38;
			NameScope val69 = _scope39;
			NameScope val70 = _scope40;
			NameScope val71 = _scope41;
			NameScope val72 = _scope42;
			NameScope val73 = _scope43;
			NameScope val74 = _scope44;
			NameScope val75 = _scope45;
			NameScope val76 = _scope46;
			NameScope val77 = _scope47;
			NameScope val78 = _scope48;
			NameScope val79 = _scope49;
			NameScope val80 = _scope50;
			NameScope val81 = _scope51;
			NameScope val82 = _scope52;
			NameScope val83 = _scope53;
			NameScope val84 = _scope54;
			NameScope val85 = _scope55;
			NameScope val86 = _scope56;
			NameScope val87 = _scope57;
			NameScope val88 = _scope58;
			NameScope val89 = _scope59;
			NameScope val90 = _scope60;
			NameScope val91 = _scope61;
			NameScope val92 = _scope62;
			NameScope val93 = _scope63;
			NameScope val94 = _scope64;
			NameScope val95 = _scope65;
			NameScope val96 = _scope66;
			NameScope val97 = _scope67;
			NameScope val98 = _scope68;
			NameScope val99 = _scope69;
			BoxView val100 = new BoxView();
			BindingExtension val101 = new BindingExtension();
			Editor val102 = new Editor();
			BindingExtension val103 = new BindingExtension();
			TapGestureRecognizer val104 = new TapGestureRecognizer();
			Label val105 = new Label();
			BindingExtension val106 = new BindingExtension();
			TapGestureRecognizer val107 = new TapGestureRecognizer();
			Label val108 = new Label();
			BindingExtension val109 = new BindingExtension();
			TapGestureRecognizer val110 = new TapGestureRecognizer();
			Label val111 = new Label();
			HorizontalStackLayout val112 = new HorizontalStackLayout();
			Grid val113 = new Grid();
			Grid val114 = new Grid();
			NameScope val115 = new NameScope();
			NameScope.SetNameScope((BindableObject)(object)val114, (INameScope)(object)val115);
			((Element)val100).transientNamescope = (INameScope)(object)val115;
			((Element)val113).transientNamescope = (INameScope)(object)val115;
			((Element)val102).transientNamescope = (INameScope)(object)val115;
			((Element)val112).transientNamescope = (INameScope)(object)val115;
			((Element)val105).transientNamescope = (INameScope)(object)val115;
			((Element)val104).transientNamescope = (INameScope)(object)val115;
			((Element)val108).transientNamescope = (INameScope)(object)val115;
			((Element)val107).transientNamescope = (INameScope)(object)val115;
			((Element)val111).transientNamescope = (INameScope)(object)val115;
			((Element)val110).transientNamescope = (INameScope)(object)val115;
			((BindableObject)val114).SetValue(View.MarginProperty, (object)new Thickness(5.0, 5.0, 5.0, 10.0));
			((BindableObject)val100).SetValue(VisualElement.BackgroundProperty, (object)Brush.White);
			((BindableObject)val100).SetValue(BoxView.CornerRadiusProperty, (object)new CornerRadius(5.0));
			((Layout)val114).Children.Add((IView)(object)val100);
			((BindableObject)val113).SetValue(Grid.RowDefinitionsProperty, (object)new RowDefinitionCollection(new RowDefinition[2]
			{
				new RowDefinition(GridLength.Star),
				new RowDefinition(GridLength.Auto)
			}));
			((BindableObject)val113).SetValue(Microsoft.Maui.Controls.Layout.PaddingProperty, (object)new Thickness(5.0));
			val101.Path = "Result";
			XamlServiceProvider val116 = new XamlServiceProvider();
			Type? typeFromHandle4 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val117 = new XmlNamespaceResolver();
			val117.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val117.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val117.Add("pageGlobal", "clr-namespace:QFApp.Services.HeCai.mvcs.view.pages.global");
			val117.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
			val117.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			val117.Add("QFApp.Services.HeCai", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
			val116.Add(typeFromHandle4, (object)new XamlTypeResolver((IXmlNamespaceResolver)val117, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_22).Assembly));
			BindingBase val118 = ((IMarkupExtension<BindingBase>)(object)val101).ProvideValue((IServiceProvider)val116);
			((BindableObject)val102).SetBinding(Editor.TextProperty, val118);
			((BindableObject)val102).SetValue(Editor.FontSizeProperty, (object)14.0);
			((BindableObject)val102).SetValue(Editor.CharacterSpacingProperty, (object)1.2);
			((BindableObject)val102).SetValue(Editor.TextColorProperty, (object)Colors.Black);
			((Layout)val113).Children.Add((IView)(object)val102);
			((BindableObject)val112).SetValue(Grid.RowProperty, (object)1);
			((BindableObject)val112).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.End);
			((BindableObject)val112).SetValue(StackBase.SpacingProperty, (object)20.0);
			((BindableObject)val105).SetValue(Label.TextProperty, (object)"+备忘");
			((BindableObject)val105).SetValue(Label.TextColorProperty, (object)Colors.CadetBlue);
			((BindableObject)val105).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.End);
			((BindableObject)val105).SetValue(View.MarginProperty, (object)new Thickness(5.0, 10.0, 10.0, 0.0));
			val103.Path = "AddToNotesCommand";
			XamlServiceProvider val119 = new XamlServiceProvider();
			Type? typeFromHandle5 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val120 = new XmlNamespaceResolver();
			val120.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val120.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val120.Add("pageGlobal", "clr-namespace:QFApp.Services.HeCai.mvcs.view.pages.global");
			val120.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
			val120.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			val120.Add("QFApp.Services.HeCai", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
			val119.Add(typeFromHandle5, (object)new XamlTypeResolver((IXmlNamespaceResolver)val120, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_22).Assembly));
			BindingBase val121 = ((IMarkupExtension<BindingBase>)(object)val103).ProvideValue((IServiceProvider)val119);
			((BindableObject)val104).SetBinding(TapGestureRecognizer.CommandProperty, val121);
			((View)val105).GestureRecognizers.Add((IGestureRecognizer)(object)val104);
			((Layout)val112).Children.Add((IView)(object)val105);
			((BindableObject)val108).SetValue(Label.TextProperty, (object)"重置");
			((BindableObject)val108).SetValue(Label.TextColorProperty, (object)Colors.BlueViolet);
			((BindableObject)val108).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.End);
			((BindableObject)val108).SetValue(View.MarginProperty, (object)new Thickness(5.0, 10.0, 10.0, 0.0));
			val106.Path = "ResetContentCommand";
			XamlServiceProvider val122 = new XamlServiceProvider();
			Type? typeFromHandle6 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val123 = new XmlNamespaceResolver();
			val123.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val123.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val123.Add("pageGlobal", "clr-namespace:QFApp.Services.HeCai.mvcs.view.pages.global");
			val123.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
			val123.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			val123.Add("QFApp.Services.HeCai", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
			val122.Add(typeFromHandle6, (object)new XamlTypeResolver((IXmlNamespaceResolver)val123, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_22).Assembly));
			BindingBase val124 = ((IMarkupExtension<BindingBase>)(object)val106).ProvideValue((IServiceProvider)val122);
			((BindableObject)val107).SetBinding(TapGestureRecognizer.CommandProperty, val124);
			((View)val108).GestureRecognizers.Add((IGestureRecognizer)(object)val107);
			((Layout)val112).Children.Add((IView)(object)val108);
			((BindableObject)val111).SetValue(Label.TextProperty, (object)"复制");
			((BindableObject)val111).SetValue(Label.TextColorProperty, (object)new Color(194f / 255f, 54f / 255f, 54f / 255f, 1f));
			((BindableObject)val111).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.End);
			((BindableObject)val111).SetValue(View.MarginProperty, (object)new Thickness(5.0, 10.0, 10.0, 0.0));
			val109.Path = "CopyContentCommand";
			XamlServiceProvider val125 = new XamlServiceProvider();
			Type? typeFromHandle7 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val126 = new XmlNamespaceResolver();
			val126.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val126.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val126.Add("pageGlobal", "clr-namespace:QFApp.Services.HeCai.mvcs.view.pages.global");
			val126.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
			val126.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			val126.Add("QFApp.Services.HeCai", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
			val125.Add(typeFromHandle7, (object)new XamlTypeResolver((IXmlNamespaceResolver)val126, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_22).Assembly));
			BindingBase val127 = ((IMarkupExtension<BindingBase>)(object)val109).ProvideValue((IServiceProvider)val125);
			((BindableObject)val110).SetBinding(TapGestureRecognizer.CommandProperty, val127);
			((View)val111).GestureRecognizers.Add((IGestureRecognizer)(object)val110);
			((Layout)val112).Children.Add((IView)(object)val111);
			((Layout)val113).Children.Add((IView)(object)val112);
			((Layout)val114).Children.Add((IView)(object)val113);
			return val114;
		};
		((BindableObject)val16).SetValue(BindableLayout.ItemTemplateProperty, (object)val15);
		val17.Content = (View)(object)val16;
		((Layout)val18).Children.Add((IView)(object)val17);
		((Layout)val19).Children.Add((IView)(object)val18);
		((BindableObject)navigationBarView).SetValue(Grid.RowProperty, (object)3);
		((Layout)val19).Children.Add((IView)(object)navigationBarView);
		((BindableObject)tmToolStatisticationModeResultPage).SetValue(ContentPage.ContentProperty, (object)val19);
	}
}
