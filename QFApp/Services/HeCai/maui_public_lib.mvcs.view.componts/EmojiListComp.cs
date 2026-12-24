using System;
using System.CodeDom.Compiler;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Xml;
using CommunityToolkit.Maui.Layouts;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;

namespace QFApp.Services.HeCai.mvcs.view.componts;

[XamlFilePath("mvcs\\view\\componts\\EmojiListComp.xaml")]
public class EmojiListComp : ContentView
{
	[CompilerGenerated]
	internal sealed class _003CInitializeComponent_003E_anonXamlCDataTemplate_0
	{
		internal object[] parentValues;

		internal EmojiListComp root;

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

		internal object LoadDataTemplate()
		{
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Expected Obj, but got Unknown
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Expected Obj, but got Unknown
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Expected Obj, but got Unknown
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Expected Obj, but got Unknown
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Expected Obj, but got Unknown
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Expected Obj, but got Unknown
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Expected Obj, but got Unknown
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Expected Obj, but got Unknown
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Expected Obj, but got Unknown
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_017f: Expected Obj, but got Unknown
			//IL_0184: Expected Obj, but got Unknown
			//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0253: Unknown result type (might be due to invalid IL or missing references)
			//IL_0258: Unknown result type (might be due to invalid IL or missing references)
			//IL_025b: Expected Obj, but got Unknown
			//IL_0260: Expected Obj, but got Unknown
			//IL_0260: Unknown result type (might be due to invalid IL or missing references)
			//IL_0272: Unknown result type (might be due to invalid IL or missing references)
			//IL_0289: Expected Obj, but got Unknown
			//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fb: Expected Obj, but got Unknown
			//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0300: Expected Obj, but got Unknown
			//IL_0305: Expected Obj, but got Unknown
			//IL_0317: Unknown result type (might be due to invalid IL or missing references)
			//IL_031c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0327: Unknown result type (might be due to invalid IL or missing references)
			//IL_032c: Unknown result type (might be due to invalid IL or missing references)
			//IL_033c: Unknown result type (might be due to invalid IL or missing references)
			//IL_034c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0370: Expected Obj, but got Unknown
			//IL_036b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0375: Expected Obj, but got Unknown
			//IL_037a: Expected Obj, but got Unknown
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
			BindingExtension val23 = new BindingExtension();
			ReferenceExtension val24 = new ReferenceExtension();
			BindingExtension val25 = new BindingExtension();
			BindingExtension val26 = new BindingExtension();
			TapGestureRecognizer val27 = new TapGestureRecognizer();
			Label val28 = new Label();
			Grid val29 = new Grid();
			NameScope val30 = new NameScope();
			NameScope.SetNameScope((BindableObject)(object)val29, (INameScope)(object)val30);
			((Element)val28).transientNamescope = (INameScope)(object)val30;
			((Element)val27).transientNamescope = (INameScope)(object)val30;
			((BindableObject)val29).SetValue(Microsoft.Maui.Controls.Layout.PaddingProperty, (object)new Thickness(10.0));
			XamlServiceProvider val31 = new XamlServiceProvider();
			Type? typeFromHandle = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val32 = new XmlNamespaceResolver();
			val32.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val32.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val32.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			val31.Add(typeFromHandle, (object)new XamlTypeResolver((IXmlNamespaceResolver)val32, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_0).Assembly));
			BindingBase val33 = ((IMarkupExtension<BindingBase>)(object)val23).ProvideValue((IServiceProvider)val31);
			((BindableObject)val28).SetBinding(Label.TextProperty, val33);
			((BindableObject)val28).SetValue(Label.FontSizeProperty, (object)24.0);
			val24.Name = "me";
			XamlServiceProvider val34 = new XamlServiceProvider();
			Type? typeFromHandle2 = typeof(IProvideValueTarget);
			int length;
			object[] array = new object[(length = parentValues.Length) + 4];
			Array.Copy(parentValues, 0, array, 4, length);
			array[0] = val25;
			array[1] = val27;
			array[2] = val28;
			array[3] = val29;
			SimpleValueTargetProvider val35 = new SimpleValueTargetProvider(array, (object)typeof(BindingExtension).GetRuntimeProperty("Source"), (INameScope[])(object)new NameScope[9] { val30, val30, val30, val30, val30, val13, val5, val4, val }, (object)root);
			object obj = (object)val35;
			val34.Add(typeFromHandle2, (object)val35);
			val34.Add(typeof(IReferenceProvider), obj);
			val34.Add(typeof(IRootObjectProvider), obj);
			object source = ((IMarkupExtension)val24).ProvideValue((IServiceProvider)val34);
			val25.Source = source;
			val25.Path = "SelectEmojiCommand";
			XamlServiceProvider val36 = new XamlServiceProvider();
			Type? typeFromHandle3 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val37 = new XmlNamespaceResolver();
			val37.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val37.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val37.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			val36.Add(typeFromHandle3, (object)new XamlTypeResolver((IXmlNamespaceResolver)val37, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_0).Assembly));
			BindingBase val38 = ((IMarkupExtension<BindingBase>)(object)val25).ProvideValue((IServiceProvider)val36);
			((BindableObject)val27).SetBinding(TapGestureRecognizer.CommandProperty, val38);
			XamlServiceProvider val39 = new XamlServiceProvider();
			Type? typeFromHandle4 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val40 = new XmlNamespaceResolver();
			val40.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val40.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val40.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			val39.Add(typeFromHandle4, (object)new XamlTypeResolver((IXmlNamespaceResolver)val40, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_0).Assembly));
			BindingBase val41 = ((IMarkupExtension<BindingBase>)(object)val26).ProvideValue((IServiceProvider)val39);
			((BindableObject)val27).SetBinding(TapGestureRecognizer.CommandParameterProperty, val41);
			((View)val28).GestureRecognizers.Add((IGestureRecognizer)(object)val27);
			((Layout)val29).Children.Add((IView)(object)val28);
			return val29;
		}
	}

	[CompilerGenerated]
	internal sealed class _003CInitializeComponent_003E_anonXamlCDataTemplate_1
	{
		internal object[] parentValues;

		internal EmojiListComp root;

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

		internal object LoadDataTemplate()
		{
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Expected Obj, but got Unknown
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Expected Obj, but got Unknown
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Expected Obj, but got Unknown
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Expected Obj, but got Unknown
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Expected Obj, but got Unknown
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Expected Obj, but got Unknown
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Expected Obj, but got Unknown
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Expected Obj, but got Unknown
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Expected Obj, but got Unknown
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_017f: Expected Obj, but got Unknown
			//IL_0184: Expected Obj, but got Unknown
			//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0253: Unknown result type (might be due to invalid IL or missing references)
			//IL_0258: Unknown result type (might be due to invalid IL or missing references)
			//IL_025b: Expected Obj, but got Unknown
			//IL_0260: Expected Obj, but got Unknown
			//IL_0260: Unknown result type (might be due to invalid IL or missing references)
			//IL_0272: Unknown result type (might be due to invalid IL or missing references)
			//IL_0289: Expected Obj, but got Unknown
			//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fb: Expected Obj, but got Unknown
			//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0300: Expected Obj, but got Unknown
			//IL_0305: Expected Obj, but got Unknown
			//IL_0317: Unknown result type (might be due to invalid IL or missing references)
			//IL_031c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0327: Unknown result type (might be due to invalid IL or missing references)
			//IL_032c: Unknown result type (might be due to invalid IL or missing references)
			//IL_033c: Unknown result type (might be due to invalid IL or missing references)
			//IL_034c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0370: Expected Obj, but got Unknown
			//IL_036b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0375: Expected Obj, but got Unknown
			//IL_037a: Expected Obj, but got Unknown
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
			BindingExtension val23 = new BindingExtension();
			ReferenceExtension val24 = new ReferenceExtension();
			BindingExtension val25 = new BindingExtension();
			BindingExtension val26 = new BindingExtension();
			TapGestureRecognizer val27 = new TapGestureRecognizer();
			Label val28 = new Label();
			Grid val29 = new Grid();
			NameScope val30 = new NameScope();
			NameScope.SetNameScope((BindableObject)(object)val29, (INameScope)(object)val30);
			((Element)val28).transientNamescope = (INameScope)(object)val30;
			((Element)val27).transientNamescope = (INameScope)(object)val30;
			((BindableObject)val29).SetValue(Microsoft.Maui.Controls.Layout.PaddingProperty, (object)new Thickness(10.0));
			XamlServiceProvider val31 = new XamlServiceProvider();
			Type? typeFromHandle = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val32 = new XmlNamespaceResolver();
			val32.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val32.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val32.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			val31.Add(typeFromHandle, (object)new XamlTypeResolver((IXmlNamespaceResolver)val32, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_1).Assembly));
			BindingBase val33 = ((IMarkupExtension<BindingBase>)(object)val23).ProvideValue((IServiceProvider)val31);
			((BindableObject)val28).SetBinding(Label.TextProperty, val33);
			((BindableObject)val28).SetValue(Label.FontSizeProperty, (object)24.0);
			val24.Name = "me";
			XamlServiceProvider val34 = new XamlServiceProvider();
			Type? typeFromHandle2 = typeof(IProvideValueTarget);
			int length;
			object[] array = new object[(length = parentValues.Length) + 4];
			Array.Copy(parentValues, 0, array, 4, length);
			array[0] = val25;
			array[1] = val27;
			array[2] = val28;
			array[3] = val29;
			SimpleValueTargetProvider val35 = new SimpleValueTargetProvider(array, (object)typeof(BindingExtension).GetRuntimeProperty("Source"), (INameScope[])(object)new NameScope[9] { val30, val30, val30, val30, val30, val22, val14, val4, val }, (object)root);
			object obj = (object)val35;
			val34.Add(typeFromHandle2, (object)val35);
			val34.Add(typeof(IReferenceProvider), obj);
			val34.Add(typeof(IRootObjectProvider), obj);
			object source = ((IMarkupExtension)val24).ProvideValue((IServiceProvider)val34);
			val25.Source = source;
			val25.Path = "SelectEmojiCommand";
			XamlServiceProvider val36 = new XamlServiceProvider();
			Type? typeFromHandle3 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val37 = new XmlNamespaceResolver();
			val37.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val37.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val37.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			val36.Add(typeFromHandle3, (object)new XamlTypeResolver((IXmlNamespaceResolver)val37, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_1).Assembly));
			BindingBase val38 = ((IMarkupExtension<BindingBase>)(object)val25).ProvideValue((IServiceProvider)val36);
			((BindableObject)val27).SetBinding(TapGestureRecognizer.CommandProperty, val38);
			XamlServiceProvider val39 = new XamlServiceProvider();
			Type? typeFromHandle4 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val40 = new XmlNamespaceResolver();
			val40.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val40.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val40.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			val39.Add(typeFromHandle4, (object)new XamlTypeResolver((IXmlNamespaceResolver)val40, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_1).Assembly));
			BindingBase val41 = ((IMarkupExtension<BindingBase>)(object)val26).ProvideValue((IServiceProvider)val39);
			((BindableObject)val27).SetBinding(TapGestureRecognizer.CommandParameterProperty, val41);
			((View)val28).GestureRecognizers.Add((IGestureRecognizer)(object)val27);
			((Layout)val29).Children.Add((IView)(object)val28);
			return val29;
		}
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ContentView me;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand<string>? selectEmojiCommand;

	public string[][] EmojiList { get; } = new string[2][]
	{
		new string[35]
		{
			"\ud83d\ude00", "\ud83d\ude03", "\ud83d\ude04", "\ud83d\ude01", "\ud83d\ude06", "\ud83d\ude05", "\ud83d\ude02", "\ud83e\udd23", "\ud83d\ude0a", "\ud83d\ude07",
			"\ud83d\ude42", "\ud83d\ude43", "\ud83d\ude09", "\ud83d\ude0c", "\ud83d\ude0d", "\ud83d\ude18", "\ud83d\ude17", "\ud83d\ude19", "\ud83d\ude1a", "\ud83d\ude0b",
			"\ud83d\ude1b", "\ud83d\ude1c", "\ud83e\udd2a", "\ud83e\udd28", "\ud83e\uddd0", "\ud83e\udd13", "\ud83d\ude0e", "\ud83e\udd29", "\ud83e\udd73", "\ud83d\ude0f",
			"\ud83d\ude12", "\ud83d\ude44", "\ud83d\ude2c", "\ud83e\udd25", "\ud83d\ude0c"
		},
		new string[12]
		{
			"\ud83d\udc0d", "\ud83d\udc09", "\ud83d\udc07", "\ud83d\udc05", "\ud83d\udc02", "\ud83d\udc01", "\ud83d\udc16", "\ud83d\udc15", "\ud83d\udc13", "\ud83d\udc12",
			"\ud83d\udc10", "\ud83d\udc0e"
		}
	};

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand<string> SelectEmojiCommand => (IRelayCommand<string>)(object)(selectEmojiCommand ?? (selectEmojiCommand = new RelayCommand<string>((Action<string>)SelectEmoji)));

	public event EventHandler<string>? OnEmojiSelected;

	public EmojiListComp()
	{
		InitializeComponent();
	}

	private void SelectEmoji(string emoji)
	{
		if (!string.IsNullOrEmpty(emoji))
		{
			OnEmojiSelected?.Invoke(this, emoji);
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
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Expected Obj, but got Unknown
		//IL_0127: Expected Obj, but got Unknown
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Expected Obj, but got Unknown
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Expected Obj, but got Unknown
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Expected Obj, but got Unknown
		//IL_01c9: Expected Obj, but got Unknown
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Expected Obj, but got Unknown
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Expected Obj, but got Unknown
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Expected Obj, but got Unknown
		//IL_0233: Expected Obj, but got Unknown
		//IL_0387: Unknown result type (might be due to invalid IL or missing references)
		//IL_038c: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f0: Expected Obj, but got Unknown
		//IL_03f5: Expected Obj, but got Unknown
		//IL_03f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0407: Unknown result type (might be due to invalid IL or missing references)
		//IL_041e: Expected Obj, but got Unknown
		//IL_0437: Unknown result type (might be due to invalid IL or missing references)
		//IL_043c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0447: Unknown result type (might be due to invalid IL or missing references)
		//IL_044c: Unknown result type (might be due to invalid IL or missing references)
		//IL_045c: Unknown result type (might be due to invalid IL or missing references)
		//IL_046c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0490: Expected Obj, but got Unknown
		//IL_048b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0495: Expected Obj, but got Unknown
		//IL_049a: Expected Obj, but got Unknown
		//IL_04c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04db: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e5: Expected Obj, but got Unknown
		//IL_04e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fe: Expected Obj, but got Unknown
		//IL_04f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0503: Expected Obj, but got Unknown
		//IL_0508: Expected Obj, but got Unknown
		ReferenceExtension val = new ReferenceExtension();
		BindingExtension val2 = new BindingExtension();
		OnIdiomExtension val3 = new OnIdiomExtension();
		DataTemplate val4 = new DataTemplate();
		UniformItemsLayout val5 = new UniformItemsLayout();
		ReferenceExtension val6 = new ReferenceExtension();
		BindingExtension val7 = new BindingExtension();
		OnIdiomExtension val8 = new OnIdiomExtension();
		DataTemplate val9 = new DataTemplate();
		UniformItemsLayout val10 = new UniformItemsLayout();
		VerticalStackLayout val11 = new VerticalStackLayout();
		EmojiListComp emojiListComp;
		NameScope val12 = (NameScope)(((object)NameScope.GetNameScope((BindableObject)(object)(emojiListComp = this))) ?? ((object)new NameScope()));
		NameScope.SetNameScope((BindableObject)(object)emojiListComp, (INameScope)(object)val12);
		((INameScope)val12).RegisterName("me", (object)emojiListComp);
		if (((Element)emojiListComp).StyleId == null)
		{
			((Element)emojiListComp).StyleId = "me";
		}
		((Element)val11).transientNamescope = (INameScope)(object)val12;
		((Element)val5).transientNamescope = (INameScope)(object)val12;
		((Element)val10).transientNamescope = (INameScope)(object)val12;
		me = (ContentView)(object)emojiListComp;
		val.Name = "me";
		XamlServiceProvider val13 = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 4];
		array[0] = val2;
		array[1] = val5;
		array[2] = val11;
		array[3] = emojiListComp;
		SimpleValueTargetProvider val14 = new SimpleValueTargetProvider(array, (object)typeof(BindingExtension).GetRuntimeProperty("Source"), (INameScope[])(object)new NameScope[5] { val12, val12, val12, val12, val12 }, (object)emojiListComp);
		object obj = (object)val14;
		val13.Add(typeFromHandle, (object)val14);
		val13.Add(typeof(IReferenceProvider), obj);
		val13.Add(typeof(IRootObjectProvider), obj);
		object source = ((IMarkupExtension)val).ProvideValue((IServiceProvider)val13);
		val2.Source = source;
		val2.Path = "EmojiList[0]";
		XamlServiceProvider val15 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val16 = new XmlNamespaceResolver();
		val16.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val16.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val16.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val15.Add(typeFromHandle2, (object)new XamlTypeResolver((IXmlNamespaceResolver)val16, typeof(EmojiListComp).Assembly));
		BindingBase val17 = ((IMarkupExtension<BindingBase>)(object)val2).ProvideValue((IServiceProvider)val15);
		((BindableObject)val5).SetBinding(BindableLayout.ItemsSourceProperty, val17);
		val3.Default = "8";
		val3.Desktop = "20";
		XamlServiceProvider val18 = new XamlServiceProvider();
		val18.Add(typeof(IProvideValueTarget), (object)new ValueTargetProvider((object)val5, (object)UniformItemsLayout.MaxColumnsProperty));
		val18.Add(typeof(IXmlLineInfoProvider), (object)new XmlLineInfoProvider((IXmlLineInfo)new XmlLineInfo(7, 115)));
		object obj2 = ((IMarkupExtension)val3).ProvideValue((IServiceProvider)val18);
		((BindableObject)val5).SetValue(UniformItemsLayout.MaxColumnsProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? ((object)(int)obj2) : obj2);
		NameScope _scope0 = val12;
		NameScope _scope1 = val12;
		NameScope _scope2 = val12;
		NameScope _scope3 = val12;
		NameScope _scope4 = val12;
		NameScope _scope5 = val12;
		NameScope _scope6 = val12;
		NameScope _scope7 = val12;
		NameScope _scope8 = val12;
		NameScope _scope9 = val12;
		NameScope _scope10 = val12;
		NameScope _scope11 = val12;
		NameScope _scope12 = val12;
		NameScope _scope13 = val12;
		NameScope _scope14 = val12;
		NameScope _scope15 = val12;
		NameScope _scope16 = val12;
		NameScope _scope17 = val12;
		NameScope _scope18 = val12;
		NameScope _scope19 = val12;
		NameScope _scope20 = val12;
		NameScope _scope21 = val12;
		object[] array2 = new object[0 + 4];
		array2[0] = val4;
		array2[1] = val5;
		array2[2] = val11;
		array2[3] = emojiListComp;
		object[] parentValues = array2;
		EmojiListComp root = emojiListComp;
		((ElementTemplate)val4).LoadTemplate = () =>
		{
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Expected Obj, but got Unknown
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Expected Obj, but got Unknown
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Expected Obj, but got Unknown
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Expected Obj, but got Unknown
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Expected Obj, but got Unknown
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Expected Obj, but got Unknown
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Expected Obj, but got Unknown
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Expected Obj, but got Unknown
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Expected Obj, but got Unknown
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_017f: Expected Obj, but got Unknown
			//IL_0184: Expected Obj, but got Unknown
			//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0253: Unknown result type (might be due to invalid IL or missing references)
			//IL_0258: Unknown result type (might be due to invalid IL or missing references)
			//IL_025b: Expected Obj, but got Unknown
			//IL_0260: Expected Obj, but got Unknown
			//IL_0260: Unknown result type (might be due to invalid IL or missing references)
			//IL_0272: Unknown result type (might be due to invalid IL or missing references)
			//IL_0289: Expected Obj, but got Unknown
			//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fb: Expected Obj, but got Unknown
			//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0300: Expected Obj, but got Unknown
			//IL_0305: Expected Obj, but got Unknown
			//IL_0317: Unknown result type (might be due to invalid IL or missing references)
			//IL_031c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0327: Unknown result type (might be due to invalid IL or missing references)
			//IL_032c: Unknown result type (might be due to invalid IL or missing references)
			//IL_033c: Unknown result type (might be due to invalid IL or missing references)
			//IL_034c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0370: Expected Obj, but got Unknown
			//IL_036b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0375: Expected Obj, but got Unknown
			//IL_037a: Expected Obj, but got Unknown
			NameScope val25 = _scope0;
			NameScope val26 = _scope1;
			NameScope val27 = _scope2;
			NameScope val28 = _scope3;
			NameScope val29 = _scope4;
			NameScope val30 = _scope5;
			NameScope val31 = _scope6;
			NameScope val32 = _scope7;
			NameScope val33 = _scope8;
			NameScope val34 = _scope9;
			NameScope val35 = _scope10;
			NameScope val36 = _scope11;
			NameScope val37 = _scope12;
			NameScope val38 = _scope13;
			NameScope val39 = _scope14;
			NameScope val40 = _scope15;
			NameScope val41 = _scope16;
			NameScope val42 = _scope17;
			NameScope val43 = _scope18;
			NameScope val44 = _scope19;
			NameScope val45 = _scope20;
			NameScope val46 = _scope21;
			BindingExtension val47 = new BindingExtension();
			ReferenceExtension val48 = new ReferenceExtension();
			BindingExtension val49 = new BindingExtension();
			BindingExtension val50 = new BindingExtension();
			TapGestureRecognizer val51 = new TapGestureRecognizer();
			Label val52 = new Label();
			Grid val53 = new Grid();
			NameScope val54 = new NameScope();
			NameScope.SetNameScope((BindableObject)(object)val53, (INameScope)(object)val54);
			((Element)val52).transientNamescope = (INameScope)(object)val54;
			((Element)val51).transientNamescope = (INameScope)(object)val54;
			((BindableObject)val53).SetValue(Microsoft.Maui.Controls.Layout.PaddingProperty, (object)new Thickness(10.0));
			XamlServiceProvider val55 = new XamlServiceProvider();
			Type? typeFromHandle5 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val56 = new XmlNamespaceResolver();
			val56.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val56.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val56.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			val55.Add(typeFromHandle5, (object)new XamlTypeResolver((IXmlNamespaceResolver)val56, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_0).Assembly));
			BindingBase val57 = ((IMarkupExtension<BindingBase>)(object)val47).ProvideValue((IServiceProvider)val55);
			((BindableObject)val52).SetBinding(Label.TextProperty, val57);
			((BindableObject)val52).SetValue(Label.FontSizeProperty, (object)24.0);
			val48.Name = "me";
			XamlServiceProvider val58 = new XamlServiceProvider();
			Type? typeFromHandle6 = typeof(IProvideValueTarget);
			int length;
			object[] array5 = new object[(length = parentValues.Length) + 4];
			Array.Copy(parentValues, 0, array5, 4, length);
			array5[0] = val49;
			array5[1] = val51;
			array5[2] = val52;
			array5[3] = val53;
			SimpleValueTargetProvider val59 = new SimpleValueTargetProvider(array5, (object)typeof(BindingExtension).GetRuntimeProperty("Source"), (INameScope[])(object)new NameScope[9] { val54, val54, val54, val54, val54, val37, val29, val28, val25 }, (object)root);
			object obj5 = (object)val59;
			val58.Add(typeFromHandle6, (object)val59);
			val58.Add(typeof(IReferenceProvider), obj5);
			val58.Add(typeof(IRootObjectProvider), obj5);
			object source3 = ((IMarkupExtension)val48).ProvideValue((IServiceProvider)val58);
			val49.Source = source3;
			val49.Path = "SelectEmojiCommand";
			XamlServiceProvider val60 = new XamlServiceProvider();
			Type? typeFromHandle7 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val61 = new XmlNamespaceResolver();
			val61.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val61.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val61.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			val60.Add(typeFromHandle7, (object)new XamlTypeResolver((IXmlNamespaceResolver)val61, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_0).Assembly));
			BindingBase val62 = ((IMarkupExtension<BindingBase>)(object)val49).ProvideValue((IServiceProvider)val60);
			((BindableObject)val51).SetBinding(TapGestureRecognizer.CommandProperty, val62);
			XamlServiceProvider val63 = new XamlServiceProvider();
			Type? typeFromHandle8 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val64 = new XmlNamespaceResolver();
			val64.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val64.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val64.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			val63.Add(typeFromHandle8, (object)new XamlTypeResolver((IXmlNamespaceResolver)val64, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_0).Assembly));
			BindingBase val65 = ((IMarkupExtension<BindingBase>)(object)val50).ProvideValue((IServiceProvider)val63);
			((BindableObject)val51).SetBinding(TapGestureRecognizer.CommandParameterProperty, val65);
			((View)val52).GestureRecognizers.Add((IGestureRecognizer)(object)val51);
			((Layout)val53).Children.Add((IView)(object)val52);
			return val53;
		};
		((BindableObject)val5).SetValue(BindableLayout.ItemTemplateProperty, (object)val4);
		((Layout)val11).Children.Add((IView)(object)val5);
		val6.Name = "me";
		XamlServiceProvider val19 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 4];
		array3[0] = val7;
		array3[1] = val10;
		array3[2] = val11;
		array3[3] = emojiListComp;
		SimpleValueTargetProvider val20 = new SimpleValueTargetProvider(array3, (object)typeof(BindingExtension).GetRuntimeProperty("Source"), (INameScope[])(object)new NameScope[5] { val12, val12, val12, val12, val12 }, (object)emojiListComp);
		object obj3 = (object)val20;
		val19.Add(typeFromHandle3, (object)val20);
		val19.Add(typeof(IReferenceProvider), obj3);
		val19.Add(typeof(IRootObjectProvider), obj3);
		object source2 = ((IMarkupExtension)val6).ProvideValue((IServiceProvider)val19);
		val7.Source = source2;
		val7.Path = "EmojiList[1]";
		XamlServiceProvider val21 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val22 = new XmlNamespaceResolver();
		val22.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val22.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val22.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val21.Add(typeFromHandle4, (object)new XamlTypeResolver((IXmlNamespaceResolver)val22, typeof(EmojiListComp).Assembly));
		BindingBase val23 = ((IMarkupExtension<BindingBase>)(object)val7).ProvideValue((IServiceProvider)val21);
		((BindableObject)val10).SetBinding(BindableLayout.ItemsSourceProperty, val23);
		val8.Default = "8";
		val8.Desktop = "20";
		XamlServiceProvider val24 = new XamlServiceProvider();
		val24.Add(typeof(IProvideValueTarget), (object)new ValueTargetProvider((object)val10, (object)UniformItemsLayout.MaxColumnsProperty));
		val24.Add(typeof(IXmlLineInfoProvider), (object)new XmlLineInfoProvider((IXmlLineInfo)new XmlLineInfo(21, 115)));
		object obj4 = ((IMarkupExtension)val8).ProvideValue((IServiceProvider)val24);
		((BindableObject)val10).SetValue(UniformItemsLayout.MaxColumnsProperty, (obj4 == null || !typeof(BindingBase).IsAssignableFrom(obj4.GetType())) ? ((object)(int)obj4) : obj4);
		NameScope _scope22 = val12;
		NameScope _scope23 = val12;
		NameScope _scope24 = val12;
		NameScope _scope25 = val12;
		NameScope _scope26 = val12;
		NameScope _scope27 = val12;
		NameScope _scope28 = val12;
		NameScope _scope29 = val12;
		NameScope _scope30 = val12;
		NameScope _scope31 = val12;
		NameScope _scope32 = val12;
		NameScope _scope33 = val12;
		NameScope _scope34 = val12;
		NameScope _scope35 = val12;
		NameScope _scope36 = val12;
		NameScope _scope37 = val12;
		NameScope _scope38 = val12;
		NameScope _scope39 = val12;
		NameScope _scope40 = val12;
		NameScope _scope41 = val12;
		NameScope _scope42 = val12;
		NameScope _scope43 = val12;
		object[] array4 = new object[0 + 4];
		array4[0] = val9;
		array4[1] = val10;
		array4[2] = val11;
		array4[3] = emojiListComp;
		object[] parentValues2 = array4;
		EmojiListComp root2 = emojiListComp;
		((ElementTemplate)val9).LoadTemplate = () =>
		{
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Expected Obj, but got Unknown
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Expected Obj, but got Unknown
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Expected Obj, but got Unknown
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Expected Obj, but got Unknown
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Expected Obj, but got Unknown
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Expected Obj, but got Unknown
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Expected Obj, but got Unknown
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Expected Obj, but got Unknown
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Expected Obj, but got Unknown
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_017f: Expected Obj, but got Unknown
			//IL_0184: Expected Obj, but got Unknown
			//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0253: Unknown result type (might be due to invalid IL or missing references)
			//IL_0258: Unknown result type (might be due to invalid IL or missing references)
			//IL_025b: Expected Obj, but got Unknown
			//IL_0260: Expected Obj, but got Unknown
			//IL_0260: Unknown result type (might be due to invalid IL or missing references)
			//IL_0272: Unknown result type (might be due to invalid IL or missing references)
			//IL_0289: Expected Obj, but got Unknown
			//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fb: Expected Obj, but got Unknown
			//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0300: Expected Obj, but got Unknown
			//IL_0305: Expected Obj, but got Unknown
			//IL_0317: Unknown result type (might be due to invalid IL or missing references)
			//IL_031c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0327: Unknown result type (might be due to invalid IL or missing references)
			//IL_032c: Unknown result type (might be due to invalid IL or missing references)
			//IL_033c: Unknown result type (might be due to invalid IL or missing references)
			//IL_034c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0370: Expected Obj, but got Unknown
			//IL_036b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0375: Expected Obj, but got Unknown
			//IL_037a: Expected Obj, but got Unknown
			NameScope val25 = _scope22;
			NameScope val26 = _scope23;
			NameScope val27 = _scope24;
			NameScope val28 = _scope25;
			NameScope val29 = _scope26;
			NameScope val30 = _scope27;
			NameScope val31 = _scope28;
			NameScope val32 = _scope29;
			NameScope val33 = _scope30;
			NameScope val34 = _scope31;
			NameScope val35 = _scope32;
			NameScope val36 = _scope33;
			NameScope val37 = _scope34;
			NameScope val38 = _scope35;
			NameScope val39 = _scope36;
			NameScope val40 = _scope37;
			NameScope val41 = _scope38;
			NameScope val42 = _scope39;
			NameScope val43 = _scope40;
			NameScope val44 = _scope41;
			NameScope val45 = _scope42;
			NameScope val46 = _scope43;
			BindingExtension val47 = new BindingExtension();
			ReferenceExtension val48 = new ReferenceExtension();
			BindingExtension val49 = new BindingExtension();
			BindingExtension val50 = new BindingExtension();
			TapGestureRecognizer val51 = new TapGestureRecognizer();
			Label val52 = new Label();
			Grid val53 = new Grid();
			NameScope val54 = new NameScope();
			NameScope.SetNameScope((BindableObject)(object)val53, (INameScope)(object)val54);
			((Element)val52).transientNamescope = (INameScope)(object)val54;
			((Element)val51).transientNamescope = (INameScope)(object)val54;
			((BindableObject)val53).SetValue(Microsoft.Maui.Controls.Layout.PaddingProperty, (object)new Thickness(10.0));
			XamlServiceProvider val55 = new XamlServiceProvider();
			Type? typeFromHandle5 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val56 = new XmlNamespaceResolver();
			val56.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val56.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val56.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			val55.Add(typeFromHandle5, (object)new XamlTypeResolver((IXmlNamespaceResolver)val56, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_1).Assembly));
			BindingBase val57 = ((IMarkupExtension<BindingBase>)(object)val47).ProvideValue((IServiceProvider)val55);
			((BindableObject)val52).SetBinding(Label.TextProperty, val57);
			((BindableObject)val52).SetValue(Label.FontSizeProperty, (object)24.0);
			val48.Name = "me";
			XamlServiceProvider val58 = new XamlServiceProvider();
			Type? typeFromHandle6 = typeof(IProvideValueTarget);
			int length;
			object[] array5 = new object[(length = parentValues2.Length) + 4];
			Array.Copy(parentValues2, 0, array5, 4, length);
			array5[0] = val49;
			array5[1] = val51;
			array5[2] = val52;
			array5[3] = val53;
			SimpleValueTargetProvider val59 = new SimpleValueTargetProvider(array5, (object)typeof(BindingExtension).GetRuntimeProperty("Source"), (INameScope[])(object)new NameScope[9] { val54, val54, val54, val54, val54, val46, val38, val28, val25 }, (object)root2);
			object obj5 = (object)val59;
			val58.Add(typeFromHandle6, (object)val59);
			val58.Add(typeof(IReferenceProvider), obj5);
			val58.Add(typeof(IRootObjectProvider), obj5);
			object source3 = ((IMarkupExtension)val48).ProvideValue((IServiceProvider)val58);
			val49.Source = source3;
			val49.Path = "SelectEmojiCommand";
			XamlServiceProvider val60 = new XamlServiceProvider();
			Type? typeFromHandle7 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val61 = new XmlNamespaceResolver();
			val61.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val61.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val61.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			val60.Add(typeFromHandle7, (object)new XamlTypeResolver((IXmlNamespaceResolver)val61, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_1).Assembly));
			BindingBase val62 = ((IMarkupExtension<BindingBase>)(object)val49).ProvideValue((IServiceProvider)val60);
			((BindableObject)val51).SetBinding(TapGestureRecognizer.CommandProperty, val62);
			XamlServiceProvider val63 = new XamlServiceProvider();
			Type? typeFromHandle8 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val64 = new XmlNamespaceResolver();
			val64.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val64.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val64.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			val63.Add(typeFromHandle8, (object)new XamlTypeResolver((IXmlNamespaceResolver)val64, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_1).Assembly));
			BindingBase val65 = ((IMarkupExtension<BindingBase>)(object)val50).ProvideValue((IServiceProvider)val63);
			((BindableObject)val51).SetBinding(TapGestureRecognizer.CommandParameterProperty, val65);
			((View)val52).GestureRecognizers.Add((IGestureRecognizer)(object)val51);
			((Layout)val53).Children.Add((IView)(object)val52);
			return val53;
		};
		((BindableObject)val10).SetValue(BindableLayout.ItemTemplateProperty, (object)val9);
		((Layout)val11).Children.Add((IView)(object)val10);
		((BindableObject)emojiListComp).SetValue(ContentView.ContentProperty, (object)val11);
	}
}
