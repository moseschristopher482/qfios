using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;
using CommunityToolkit.Maui.Views;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;
using Microsoft.Maui.Graphics;

namespace QFApp.Services.HeCai.mvcs.view.componts.popups;

[XamlFilePath("mvcs\\view\\componts\\popups\\LotteryTypeSelectPopup.xaml")]
public class LotteryTypeSelectPopup : Popup<LotterySelectInfo>
{
	[CompilerGenerated]
	internal sealed class _003CInitializeComponent_003E_anonXamlCDataTemplate_2
	{
		internal object[] parentValues;

		internal LotteryTypeSelectPopup root;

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

		internal object LoadDataTemplate()
		{
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Expected Obj, but got Unknown
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Expected Obj, but got Unknown
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Expected Obj, but got Unknown
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Expected Obj, but got Unknown
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Expected Obj, but got Unknown
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Expected Obj, but got Unknown
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Expected Obj, but got Unknown
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Expected Obj, but got Unknown
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Expected Obj, but got Unknown
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Expected Obj, but got Unknown
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_018a: Expected Obj, but got Unknown
			//IL_018f: Expected Obj, but got Unknown
			//IL_018f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b8: Expected Obj, but got Unknown
			//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0206: Unknown result type (might be due to invalid IL or missing references)
			//IL_0216: Unknown result type (might be due to invalid IL or missing references)
			//IL_0226: Unknown result type (might be due to invalid IL or missing references)
			//IL_024a: Expected Obj, but got Unknown
			//IL_0245: Unknown result type (might be due to invalid IL or missing references)
			//IL_024f: Expected Obj, but got Unknown
			//IL_0254: Expected Obj, but got Unknown
			//IL_0266: Unknown result type (might be due to invalid IL or missing references)
			//IL_026b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0276: Unknown result type (might be due to invalid IL or missing references)
			//IL_027b: Unknown result type (might be due to invalid IL or missing references)
			//IL_028b: Unknown result type (might be due to invalid IL or missing references)
			//IL_029b: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_02df: Expected Obj, but got Unknown
			//IL_02da: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e4: Expected Obj, but got Unknown
			//IL_02e9: Expected Obj, but got Unknown
			//IL_0315: Unknown result type (might be due to invalid IL or missing references)
			//IL_031a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0325: Unknown result type (might be due to invalid IL or missing references)
			//IL_032a: Unknown result type (might be due to invalid IL or missing references)
			//IL_033a: Unknown result type (might be due to invalid IL or missing references)
			//IL_034a: Unknown result type (might be due to invalid IL or missing references)
			//IL_035a: Unknown result type (might be due to invalid IL or missing references)
			//IL_036a: Unknown result type (might be due to invalid IL or missing references)
			//IL_038e: Expected Obj, but got Unknown
			//IL_0389: Unknown result type (might be due to invalid IL or missing references)
			//IL_0393: Expected Obj, but got Unknown
			//IL_0398: Expected Obj, but got Unknown
			//IL_03e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0407: Unknown result type (might be due to invalid IL or missing references)
			//IL_0417: Unknown result type (might be due to invalid IL or missing references)
			//IL_0427: Unknown result type (might be due to invalid IL or missing references)
			//IL_0437: Unknown result type (might be due to invalid IL or missing references)
			//IL_045b: Expected Obj, but got Unknown
			//IL_0456: Unknown result type (might be due to invalid IL or missing references)
			//IL_0460: Expected Obj, but got Unknown
			//IL_0465: Expected Obj, but got Unknown
			//IL_047c: Unknown result type (might be due to invalid IL or missing references)
			//IL_04b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_04f8: Expected Obj, but got Unknown
			//IL_04f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_04fd: Expected Obj, but got Unknown
			//IL_051e: Unknown result type (might be due to invalid IL or missing references)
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
			ReferenceExtension val17 = new ReferenceExtension();
			BindingExtension val18 = new BindingExtension();
			BindingExtension val19 = new BindingExtension();
			TapGestureRecognizer val20 = new TapGestureRecognizer();
			BindingExtension val21 = new BindingExtension();
			BindingExtension val22 = new BindingExtension();
			Label val23 = new Label();
			Grid val24 = new Grid();
			Grid val25 = new Grid();
			NameScope val26 = new NameScope();
			NameScope.SetNameScope((BindableObject)(object)val25, (INameScope)(object)val26);
			((Element)val20).transientNamescope = (INameScope)(object)val26;
			((Element)val23).transientNamescope = (INameScope)(object)val26;
			((Element)val24).transientNamescope = (INameScope)(object)val26;
			val17.Name = "me";
			XamlServiceProvider val27 = new XamlServiceProvider();
			Type? typeFromHandle = typeof(IProvideValueTarget);
			int length;
			object[] array = new object[(length = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array, 3, length);
			array[0] = val18;
			array[1] = val20;
			array[2] = val25;
			SimpleValueTargetProvider val28 = new SimpleValueTargetProvider(array, (object)typeof(BindingExtension).GetRuntimeProperty("Source"), (INameScope[])(object)new NameScope[8] { val26, val26, val26, val26, val16, val12, val9, val }, (object)root);
			object obj = (object)val28;
			val27.Add(typeFromHandle, (object)val28);
			val27.Add(typeof(IReferenceProvider), obj);
			val27.Add(typeof(IRootObjectProvider), obj);
			object source = ((IMarkupExtension)val17).ProvideValue((IServiceProvider)val27);
			val18.Source = source;
			val18.Path = "SelectedCommand";
			XamlServiceProvider val29 = new XamlServiceProvider();
			Type? typeFromHandle2 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val30 = new XmlNamespaceResolver();
			val30.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val30.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val30.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			val30.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
			val30.Add("local", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.popups");
			val29.Add(typeFromHandle2, (object)new XamlTypeResolver((IXmlNamespaceResolver)val30, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_2).Assembly));
			BindingBase val31 = ((IMarkupExtension<BindingBase>)(object)val18).ProvideValue((IServiceProvider)val29);
			((BindableObject)val20).SetBinding(TapGestureRecognizer.CommandProperty, val31);
			XamlServiceProvider val32 = new XamlServiceProvider();
			Type? typeFromHandle3 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val33 = new XmlNamespaceResolver();
			val33.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val33.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val33.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			val33.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
			val33.Add("local", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.popups");
			val32.Add(typeFromHandle3, (object)new XamlTypeResolver((IXmlNamespaceResolver)val33, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_2).Assembly));
			BindingBase val34 = ((IMarkupExtension<BindingBase>)(object)val19).ProvideValue((IServiceProvider)val32);
			((BindableObject)val20).SetBinding(TapGestureRecognizer.CommandParameterProperty, val34);
			((View)val25).GestureRecognizers.Add((IGestureRecognizer)(object)val20);
			val21.Path = "Label";
			XamlServiceProvider val35 = new XamlServiceProvider();
			Type? typeFromHandle4 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val36 = new XmlNamespaceResolver();
			val36.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val36.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val36.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			val36.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
			val36.Add("local", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.popups");
			val35.Add(typeFromHandle4, (object)new XamlTypeResolver((IXmlNamespaceResolver)val36, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_2).Assembly));
			BindingBase val37 = ((IMarkupExtension<BindingBase>)(object)val21).ProvideValue((IServiceProvider)val35);
			((BindableObject)val23).SetBinding(Label.TextProperty, val37);
			((BindableObject)val23).SetValue(Label.FontSizeProperty, (object)20.0);
			((BindableObject)val23).SetValue(Label.FontAttributesProperty, (object)(FontAttributes)1);
			val22.Path = "LabelColor";
			XamlServiceProvider val38 = new XamlServiceProvider();
			Type? typeFromHandle5 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val39 = new XmlNamespaceResolver();
			val39.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val39.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val39.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			val39.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
			val39.Add("local", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.popups");
			val38.Add(typeFromHandle5, (object)new XamlTypeResolver((IXmlNamespaceResolver)val39, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_2).Assembly));
			BindingBase val40 = ((IMarkupExtension<BindingBase>)(object)val22).ProvideValue((IServiceProvider)val38);
			((BindableObject)val23).SetBinding(Label.TextColorProperty, val40);
			((BindableObject)val23).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.Center);
			((BindableObject)val23).SetValue(View.MarginProperty, (object)new Thickness(0.0, 10.0, 0.0, 20.0));
			((Layout)val25).Children.Add((IView)(object)val23);
			((BindableObject)val24).SetValue(VisualElement.BackgroundProperty, (object)new SolidColorBrush(new Color(135f / 255f, 131f / 255f, 131f / 255f, 0.2f)));
			((BindableObject)val24).SetValue(VisualElement.HeightRequestProperty, (object)1.0);
			((BindableObject)val24).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.End);
			((Layout)val25).Children.Add((IView)(object)val24);
			return val25;
		}
	}

	public static readonly BindableProperty LotteryPicketOptionsProperty = BindableProperty.Create("LotteryPicketOptions", typeof(List<LotterySelectInfo>), typeof(LotteryTypeSelectPopup), (object)new List<LotterySelectInfo>(), (BindingMode)1);

	private readonly object _lock = new object();

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Popup<LotterySelectInfo> me;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand<LotterySelectInfo>? selectedCommand;

	public List<LotterySelectInfo> LotteryPicketOptions
	{
		get
		{
			return (List<LotterySelectInfo>)GetValue(LotteryPicketOptionsProperty);
		}
		set
		{
			SetValue(LotteryPicketOptionsProperty, (object)value);
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand<LotterySelectInfo> SelectedCommand => (IAsyncRelayCommand<LotterySelectInfo>)(object)(selectedCommand ?? (selectedCommand = new AsyncRelayCommand<LotterySelectInfo>((Func<LotterySelectInfo, Task>)Selected)));

	public LotteryTypeSelectPopup()
	{
		InitializeComponent();
	}

	private async Task Selected(LotterySelectInfo item)
	{
		new CancellationTokenSource(TimeSpan.FromSeconds(1L));
		try
		{
			lock (_lock)
			{
				LotteryPicketOptions.ForEach((LotterySelectInfo l) =>
				{
					l.Selected = ((object)l).Equals((object?)item);
				});
			}
		}
		catch (Exception ex)
		{
			await ((IAlert)Toast.Make(ex.Message, (ToastDuration)0, 14.0)).Show(default(CancellationToken));
			return;
		}
		await ((Popup<LotterySelectInfo>)(object)this).CloseAsync(item, default(CancellationToken));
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
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Expected Obj, but got Unknown
		//IL_012d: Expected Obj, but got Unknown
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Expected Obj, but got Unknown
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Expected Obj, but got Unknown
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Expected Obj, but got Unknown
		//IL_0217: Expected Obj, but got Unknown
		ReferenceExtension val = new ReferenceExtension();
		BindingExtension val2 = new BindingExtension();
		DataTemplate val3 = new DataTemplate();
		VerticalStackLayout val4 = new VerticalStackLayout();
		Grid val5 = new Grid();
		LotteryTypeSelectPopup lotteryTypeSelectPopup;
		NameScope val6 = (NameScope)(((object)NameScope.GetNameScope((BindableObject)(object)(lotteryTypeSelectPopup = this))) ?? ((object)new NameScope()));
		NameScope.SetNameScope((BindableObject)(object)lotteryTypeSelectPopup, (INameScope)(object)val6);
		((INameScope)val6).RegisterName("me", (object)lotteryTypeSelectPopup);
		if (((Element)lotteryTypeSelectPopup).StyleId == null)
		{
			((Element)lotteryTypeSelectPopup).StyleId = "me";
		}
		((Element)val5).transientNamescope = (INameScope)(object)val6;
		((Element)val4).transientNamescope = (INameScope)(object)val6;
		me = (Popup<LotterySelectInfo>)(object)lotteryTypeSelectPopup;
		((BindableObject)lotteryTypeSelectPopup).SetValue(VisualElement.BackgroundProperty, (object)Brush.White);
		((BindableObject)lotteryTypeSelectPopup).SetValue(Popup.PaddingProperty, (object)new Thickness(0.0));
		((BindableObject)lotteryTypeSelectPopup).SetValue(Popup.HorizontalOptionsProperty, (object)LayoutOptions.Fill);
		((BindableObject)lotteryTypeSelectPopup).SetValue(Popup.VerticalOptionsProperty, (object)LayoutOptions.Center);
		val.Name = "me";
		XamlServiceProvider val7 = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 2];
		array[0] = val5;
		array[1] = lotteryTypeSelectPopup;
		SimpleValueTargetProvider val8 = new SimpleValueTargetProvider(array, (object)BindableObject.BindingContextProperty, (INameScope[])(object)new NameScope[3] { val6, val6, val6 }, (object)lotteryTypeSelectPopup);
		object obj = (object)val8;
		val7.Add(typeFromHandle, (object)val8);
		val7.Add(typeof(IReferenceProvider), obj);
		val7.Add(typeof(IRootObjectProvider), obj);
		object obj2 = ((IMarkupExtension)val).ProvideValue((IServiceProvider)val7);
		((BindableObject)val5).SetValue(BindableObject.BindingContextProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? obj2 : obj2);
		val2.Path = "LotteryPicketOptions";
		XamlServiceProvider val9 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val10 = new XmlNamespaceResolver();
		val10.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val10.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val10.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val10.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
		val10.Add("local", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.popups");
		val9.Add(typeFromHandle2, (object)new XamlTypeResolver((IXmlNamespaceResolver)val10, typeof(LotteryTypeSelectPopup).Assembly));
		BindingBase val11 = ((IMarkupExtension<BindingBase>)(object)val2).ProvideValue((IServiceProvider)val9);
		((BindableObject)val4).SetBinding(BindableLayout.ItemsSourceProperty, val11);
		((BindableObject)val4).SetValue(StackBase.SpacingProperty, (object)20.0);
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
		NameScope _scope15 = val6;
		object[] array2 = new object[0 + 4];
		array2[0] = val3;
		array2[1] = val4;
		array2[2] = val5;
		array2[3] = lotteryTypeSelectPopup;
		object[] parentValues = array2;
		LotteryTypeSelectPopup root = lotteryTypeSelectPopup;
		((ElementTemplate)val3).LoadTemplate = () =>
		{
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Expected Obj, but got Unknown
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Expected Obj, but got Unknown
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Expected Obj, but got Unknown
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Expected Obj, but got Unknown
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Expected Obj, but got Unknown
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Expected Obj, but got Unknown
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Expected Obj, but got Unknown
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Expected Obj, but got Unknown
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Expected Obj, but got Unknown
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Expected Obj, but got Unknown
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_018a: Expected Obj, but got Unknown
			//IL_018f: Expected Obj, but got Unknown
			//IL_018f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b8: Expected Obj, but got Unknown
			//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0206: Unknown result type (might be due to invalid IL or missing references)
			//IL_0216: Unknown result type (might be due to invalid IL or missing references)
			//IL_0226: Unknown result type (might be due to invalid IL or missing references)
			//IL_024a: Expected Obj, but got Unknown
			//IL_0245: Unknown result type (might be due to invalid IL or missing references)
			//IL_024f: Expected Obj, but got Unknown
			//IL_0254: Expected Obj, but got Unknown
			//IL_0266: Unknown result type (might be due to invalid IL or missing references)
			//IL_026b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0276: Unknown result type (might be due to invalid IL or missing references)
			//IL_027b: Unknown result type (might be due to invalid IL or missing references)
			//IL_028b: Unknown result type (might be due to invalid IL or missing references)
			//IL_029b: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_02df: Expected Obj, but got Unknown
			//IL_02da: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e4: Expected Obj, but got Unknown
			//IL_02e9: Expected Obj, but got Unknown
			//IL_0315: Unknown result type (might be due to invalid IL or missing references)
			//IL_031a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0325: Unknown result type (might be due to invalid IL or missing references)
			//IL_032a: Unknown result type (might be due to invalid IL or missing references)
			//IL_033a: Unknown result type (might be due to invalid IL or missing references)
			//IL_034a: Unknown result type (might be due to invalid IL or missing references)
			//IL_035a: Unknown result type (might be due to invalid IL or missing references)
			//IL_036a: Unknown result type (might be due to invalid IL or missing references)
			//IL_038e: Expected Obj, but got Unknown
			//IL_0389: Unknown result type (might be due to invalid IL or missing references)
			//IL_0393: Expected Obj, but got Unknown
			//IL_0398: Expected Obj, but got Unknown
			//IL_03e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0407: Unknown result type (might be due to invalid IL or missing references)
			//IL_0417: Unknown result type (might be due to invalid IL or missing references)
			//IL_0427: Unknown result type (might be due to invalid IL or missing references)
			//IL_0437: Unknown result type (might be due to invalid IL or missing references)
			//IL_045b: Expected Obj, but got Unknown
			//IL_0456: Unknown result type (might be due to invalid IL or missing references)
			//IL_0460: Expected Obj, but got Unknown
			//IL_0465: Expected Obj, but got Unknown
			//IL_047c: Unknown result type (might be due to invalid IL or missing references)
			//IL_04b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_04f8: Expected Obj, but got Unknown
			//IL_04f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_04fd: Expected Obj, but got Unknown
			//IL_051e: Unknown result type (might be due to invalid IL or missing references)
			NameScope val12 = _scope0;
			NameScope val13 = _scope1;
			NameScope val14 = _scope2;
			NameScope val15 = _scope3;
			NameScope val16 = _scope4;
			NameScope val17 = _scope5;
			NameScope val18 = _scope6;
			NameScope val19 = _scope7;
			NameScope val20 = _scope8;
			NameScope val21 = _scope9;
			NameScope val22 = _scope10;
			NameScope val23 = _scope11;
			NameScope val24 = _scope12;
			NameScope val25 = _scope13;
			NameScope val26 = _scope14;
			NameScope val27 = _scope15;
			ReferenceExtension val28 = new ReferenceExtension();
			BindingExtension val29 = new BindingExtension();
			BindingExtension val30 = new BindingExtension();
			TapGestureRecognizer val31 = new TapGestureRecognizer();
			BindingExtension val32 = new BindingExtension();
			BindingExtension val33 = new BindingExtension();
			Label val34 = new Label();
			Grid val35 = new Grid();
			Grid val36 = new Grid();
			NameScope val37 = new NameScope();
			NameScope.SetNameScope((BindableObject)(object)val36, (INameScope)(object)val37);
			((Element)val31).transientNamescope = (INameScope)(object)val37;
			((Element)val34).transientNamescope = (INameScope)(object)val37;
			((Element)val35).transientNamescope = (INameScope)(object)val37;
			val28.Name = "me";
			XamlServiceProvider val38 = new XamlServiceProvider();
			Type? typeFromHandle3 = typeof(IProvideValueTarget);
			int length;
			object[] array3 = new object[(length = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array3, 3, length);
			array3[0] = val29;
			array3[1] = val31;
			array3[2] = val36;
			SimpleValueTargetProvider val39 = new SimpleValueTargetProvider(array3, (object)typeof(BindingExtension).GetRuntimeProperty("Source"), (INameScope[])(object)new NameScope[8] { val37, val37, val37, val37, val27, val23, val20, val12 }, (object)root);
			object obj3 = (object)val39;
			val38.Add(typeFromHandle3, (object)val39);
			val38.Add(typeof(IReferenceProvider), obj3);
			val38.Add(typeof(IRootObjectProvider), obj3);
			object source = ((IMarkupExtension)val28).ProvideValue((IServiceProvider)val38);
			val29.Source = source;
			val29.Path = "SelectedCommand";
			XamlServiceProvider val40 = new XamlServiceProvider();
			Type? typeFromHandle4 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val41 = new XmlNamespaceResolver();
			val41.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val41.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val41.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			val41.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
			val41.Add("local", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.popups");
			val40.Add(typeFromHandle4, (object)new XamlTypeResolver((IXmlNamespaceResolver)val41, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_2).Assembly));
			BindingBase val42 = ((IMarkupExtension<BindingBase>)(object)val29).ProvideValue((IServiceProvider)val40);
			((BindableObject)val31).SetBinding(TapGestureRecognizer.CommandProperty, val42);
			XamlServiceProvider val43 = new XamlServiceProvider();
			Type? typeFromHandle5 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val44 = new XmlNamespaceResolver();
			val44.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val44.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val44.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			val44.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
			val44.Add("local", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.popups");
			val43.Add(typeFromHandle5, (object)new XamlTypeResolver((IXmlNamespaceResolver)val44, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_2).Assembly));
			BindingBase val45 = ((IMarkupExtension<BindingBase>)(object)val30).ProvideValue((IServiceProvider)val43);
			((BindableObject)val31).SetBinding(TapGestureRecognizer.CommandParameterProperty, val45);
			((View)val36).GestureRecognizers.Add((IGestureRecognizer)(object)val31);
			val32.Path = "Label";
			XamlServiceProvider val46 = new XamlServiceProvider();
			Type? typeFromHandle6 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val47 = new XmlNamespaceResolver();
			val47.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val47.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val47.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			val47.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
			val47.Add("local", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.popups");
			val46.Add(typeFromHandle6, (object)new XamlTypeResolver((IXmlNamespaceResolver)val47, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_2).Assembly));
			BindingBase val48 = ((IMarkupExtension<BindingBase>)(object)val32).ProvideValue((IServiceProvider)val46);
			((BindableObject)val34).SetBinding(Label.TextProperty, val48);
			((BindableObject)val34).SetValue(Label.FontSizeProperty, (object)20.0);
			((BindableObject)val34).SetValue(Label.FontAttributesProperty, (object)(FontAttributes)1);
			val33.Path = "LabelColor";
			XamlServiceProvider val49 = new XamlServiceProvider();
			Type? typeFromHandle7 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val50 = new XmlNamespaceResolver();
			val50.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val50.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val50.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			val50.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
			val50.Add("local", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.popups");
			val49.Add(typeFromHandle7, (object)new XamlTypeResolver((IXmlNamespaceResolver)val50, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_2).Assembly));
			BindingBase val51 = ((IMarkupExtension<BindingBase>)(object)val33).ProvideValue((IServiceProvider)val49);
			((BindableObject)val34).SetBinding(Label.TextColorProperty, val51);
			((BindableObject)val34).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.Center);
			((BindableObject)val34).SetValue(View.MarginProperty, (object)new Thickness(0.0, 10.0, 0.0, 20.0));
			((Layout)val36).Children.Add((IView)(object)val34);
			((BindableObject)val35).SetValue(VisualElement.BackgroundProperty, (object)new SolidColorBrush(new Color(135f / 255f, 131f / 255f, 131f / 255f, 0.2f)));
			((BindableObject)val35).SetValue(VisualElement.HeightRequestProperty, (object)1.0);
			((BindableObject)val35).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.End);
			((Layout)val36).Children.Add((IView)(object)val35);
			return val36;
		};
		((BindableObject)val4).SetValue(BindableLayout.ItemTemplateProperty, (object)val3);
		((Layout)val5).Children.Add((IView)(object)val4);
		((BindableObject)lotteryTypeSelectPopup).SetValue(ContentView.ContentProperty, (object)val5);
	}
}
