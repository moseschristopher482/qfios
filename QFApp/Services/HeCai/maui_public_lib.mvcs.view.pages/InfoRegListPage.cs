using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;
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
using QFApp.Services.HeCai.mvcs.view.pages.global;
using QFApp.Services.HeCai.utils;

namespace QFApp.Services.HeCai.mvcs.view.pages;

[XamlFilePath("mvcs\\view\\pages\\InfoRegListPage.xaml")]
public class InfoRegListPage : PagingPageBase, IQueryAttributable
{
	[CompilerGenerated]
	internal sealed class _003CInitializeComponent_003E_anonXamlCDataTemplate_17
	{
		internal object[] parentValues;

		internal InfoRegListPage root;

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

		internal object LoadDataTemplate()
		{
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c4: Expected Obj, but got Unknown
			//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cb: Expected Obj, but got Unknown
			//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d2: Expected Obj, but got Unknown
			//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d9: Expected Obj, but got Unknown
			//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e0: Expected Obj, but got Unknown
			//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e7: Expected Obj, but got Unknown
			//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ee: Expected Obj, but got Unknown
			//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f5: Expected Obj, but got Unknown
			//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fc: Expected Obj, but got Unknown
			//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0203: Expected Obj, but got Unknown
			//IL_0203: Unknown result type (might be due to invalid IL or missing references)
			//IL_020a: Expected Obj, but got Unknown
			//IL_020a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0211: Expected Obj, but got Unknown
			//IL_0211: Unknown result type (might be due to invalid IL or missing references)
			//IL_0218: Expected Obj, but got Unknown
			//IL_0218: Unknown result type (might be due to invalid IL or missing references)
			//IL_021f: Expected Obj, but got Unknown
			//IL_029b: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02db: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ea: Expected Obj, but got Unknown
			//IL_0325: Unknown result type (might be due to invalid IL or missing references)
			//IL_0342: Unknown result type (might be due to invalid IL or missing references)
			//IL_0347: Unknown result type (might be due to invalid IL or missing references)
			//IL_0352: Unknown result type (might be due to invalid IL or missing references)
			//IL_0357: Unknown result type (might be due to invalid IL or missing references)
			//IL_0367: Unknown result type (might be due to invalid IL or missing references)
			//IL_0377: Unknown result type (might be due to invalid IL or missing references)
			//IL_0387: Unknown result type (might be due to invalid IL or missing references)
			//IL_0397: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_03eb: Expected Obj, but got Unknown
			//IL_03e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f0: Expected Obj, but got Unknown
			//IL_03f5: Expected Obj, but got Unknown
			//IL_0447: Unknown result type (might be due to invalid IL or missing references)
			//IL_044c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0457: Unknown result type (might be due to invalid IL or missing references)
			//IL_045c: Unknown result type (might be due to invalid IL or missing references)
			//IL_046c: Unknown result type (might be due to invalid IL or missing references)
			//IL_047c: Unknown result type (might be due to invalid IL or missing references)
			//IL_048c: Unknown result type (might be due to invalid IL or missing references)
			//IL_049c: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_04bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_04cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_04f0: Expected Obj, but got Unknown
			//IL_04eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_04f5: Expected Obj, but got Unknown
			//IL_04fa: Expected Obj, but got Unknown
			//IL_0581: Unknown result type (might be due to invalid IL or missing references)
			//IL_0586: Unknown result type (might be due to invalid IL or missing references)
			//IL_0591: Unknown result type (might be due to invalid IL or missing references)
			//IL_0596: Unknown result type (might be due to invalid IL or missing references)
			//IL_05a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_05b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_05c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_05d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_05e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_05f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0606: Unknown result type (might be due to invalid IL or missing references)
			//IL_062a: Expected Obj, but got Unknown
			//IL_0625: Unknown result type (might be due to invalid IL or missing references)
			//IL_062f: Expected Obj, but got Unknown
			//IL_0634: Expected Obj, but got Unknown
			//IL_0676: Unknown result type (might be due to invalid IL or missing references)
			//IL_069a: Unknown result type (might be due to invalid IL or missing references)
			//IL_069f: Unknown result type (might be due to invalid IL or missing references)
			//IL_06c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_06d3: Expected Obj, but got Unknown
			//IL_0705: Unknown result type (might be due to invalid IL or missing references)
			//IL_073f: Unknown result type (might be due to invalid IL or missing references)
			//IL_075c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0761: Unknown result type (might be due to invalid IL or missing references)
			//IL_076c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0771: Unknown result type (might be due to invalid IL or missing references)
			//IL_0781: Unknown result type (might be due to invalid IL or missing references)
			//IL_0791: Unknown result type (might be due to invalid IL or missing references)
			//IL_07a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_07b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_07c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_07d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_07e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0805: Expected Obj, but got Unknown
			//IL_0800: Unknown result type (might be due to invalid IL or missing references)
			//IL_080a: Expected Obj, but got Unknown
			//IL_080f: Expected Obj, but got Unknown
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
			BindingExtension val57 = new BindingExtension();
			TapGestureRecognizer val58 = new TapGestureRecognizer();
			BindingExtension val59 = new BindingExtension();
			Label val60 = new Label();
			BindingExtension val61 = new BindingExtension();
			Label val62 = new Label();
			BindingExtension val63 = new BindingExtension();
			Label val64 = new Label();
			Border val65 = new Border();
			FlexLayout val66 = new FlexLayout();
			VerticalStackLayout val67 = new VerticalStackLayout();
			Border val68 = new Border();
			Grid val69 = new Grid();
			NameScope val70 = new NameScope();
			NameScope.SetNameScope((BindableObject)(object)val69, (INameScope)(object)val70);
			((Element)val68).transientNamescope = (INameScope)(object)val70;
			((Element)val58).transientNamescope = (INameScope)(object)val70;
			((Element)val67).transientNamescope = (INameScope)(object)val70;
			((Element)val60).transientNamescope = (INameScope)(object)val70;
			((Element)val66).transientNamescope = (INameScope)(object)val70;
			((Element)val62).transientNamescope = (INameScope)(object)val70;
			((Element)val65).transientNamescope = (INameScope)(object)val70;
			((Element)val64).transientNamescope = (INameScope)(object)val70;
			((BindableObject)val69).SetValue(Microsoft.Maui.Controls.Layout.PaddingProperty, (object)new Thickness(8.0, 2.0, 8.0, 2.0));
			((BindableObject)val68).SetValue(Border.StrokeShapeProperty, (object)new RoundRectangle
			{
				CornerRadius = new CornerRadius(4.0, 4.0, 4.0, 4.0)
			});
			((BindableObject)val68).SetValue(Border.StrokeThicknessProperty, (object)0.2);
			((BindableObject)val68).SetValue(VisualElement.BackgroundProperty, (object)Brush.White);
			((BindableObject)val68).SetValue(Border.PaddingProperty, (object)new Thickness(10.0));
			val57.Path = "RouterToInfoPageCommand";
			XamlServiceProvider val71 = new XamlServiceProvider();
			Type? typeFromHandle = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val72 = new XmlNamespaceResolver();
			val72.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val72.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val72.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
			val72.Add("global", "clr-namespace:QFApp.Services.HeCai.mvcs.view.pages.global");
			val72.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			val72.Add("shimmer", "clr-namespace:Syncfusion.Maui.Toolkit.Shimmer;assembly=Syncfusion.Maui.Toolkit");
			val72.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
			val72.Add("ffimageloading", "clr-namespace:FFImageLoading.Maui;assembly=FFImageLoading.Maui");
			val71.Add(typeFromHandle, (object)new XamlTypeResolver((IXmlNamespaceResolver)val72, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_17).Assembly));
			BindingBase val73 = ((IMarkupExtension<BindingBase>)(object)val57).ProvideValue((IServiceProvider)val71);
			((BindableObject)val58).SetBinding(TapGestureRecognizer.CommandProperty, val73);
			((View)val68).GestureRecognizers.Add((IGestureRecognizer)(object)val58);
			((BindableObject)val67).SetValue(StackBase.SpacingProperty, (object)4.0);
			val59.StringFormat = "标题:{0}";
			val59.Path = "Title";
			XamlServiceProvider val74 = new XamlServiceProvider();
			Type? typeFromHandle2 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val75 = new XmlNamespaceResolver();
			val75.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val75.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val75.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
			val75.Add("global", "clr-namespace:QFApp.Services.HeCai.mvcs.view.pages.global");
			val75.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			val75.Add("shimmer", "clr-namespace:Syncfusion.Maui.Toolkit.Shimmer;assembly=Syncfusion.Maui.Toolkit");
			val75.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
			val75.Add("ffimageloading", "clr-namespace:FFImageLoading.Maui;assembly=FFImageLoading.Maui");
			val74.Add(typeFromHandle2, (object)new XamlTypeResolver((IXmlNamespaceResolver)val75, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_17).Assembly));
			BindingBase val76 = ((IMarkupExtension<BindingBase>)(object)val59).ProvideValue((IServiceProvider)val74);
			((BindableObject)val60).SetBinding(Label.TextProperty, val76);
			((BindableObject)val60).SetValue(Label.TextColorProperty, (object)Colors.Gray);
			((BindableObject)val60).SetValue(Label.FontAttributesProperty, (object)(FontAttributes)1);
			((BindableObject)val60).SetValue(Label.FontSizeProperty, (object)12.0);
			((Layout)val67).Children.Add((IView)(object)val60);
			((BindableObject)val66).SetValue(FlexLayout.JustifyContentProperty, (object)(FlexJustify)5);
			val61.StringFormat = "提交时间: {0:yyyy-MM-dd HH:mm}";
			val61.Path = "CreatedAt";
			XamlServiceProvider val77 = new XamlServiceProvider();
			Type? typeFromHandle3 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val78 = new XmlNamespaceResolver();
			val78.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val78.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val78.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
			val78.Add("global", "clr-namespace:QFApp.Services.HeCai.mvcs.view.pages.global");
			val78.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			val78.Add("shimmer", "clr-namespace:Syncfusion.Maui.Toolkit.Shimmer;assembly=Syncfusion.Maui.Toolkit");
			val78.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
			val78.Add("ffimageloading", "clr-namespace:FFImageLoading.Maui;assembly=FFImageLoading.Maui");
			val77.Add(typeFromHandle3, (object)new XamlTypeResolver((IXmlNamespaceResolver)val78, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_17).Assembly));
			BindingBase val79 = ((IMarkupExtension<BindingBase>)(object)val61).ProvideValue((IServiceProvider)val77);
			((BindableObject)val62).SetBinding(Label.TextProperty, val79);
			((BindableObject)val62).SetValue(Label.TextColorProperty, (object)Colors.Gray);
			((BindableObject)val62).SetValue(Label.FontSizeProperty, (object)10.0);
			((BindableObject)val62).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
			((Layout)val66).Children.Add((IView)(object)val62);
			((BindableObject)val65).SetValue(Border.StrokeShapeProperty, (object)new RoundRectangle
			{
				CornerRadius = new CornerRadius(4.0, 4.0, 4.0, 4.0)
			});
			((BindableObject)val65).SetValue(Border.StrokeThicknessProperty, (object)0.0);
			((BindableObject)val65).SetValue(VisualElement.BackgroundProperty, (object)Brush.Orange);
			((BindableObject)val65).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.End);
			((BindableObject)val65).SetValue(Border.PaddingProperty, (object)new Thickness(10.0, 4.0, 10.0, 4.0));
			val63.Path = "FormatFeedbackStatus";
			XamlServiceProvider val80 = new XamlServiceProvider();
			Type? typeFromHandle4 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val81 = new XmlNamespaceResolver();
			val81.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val81.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val81.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
			val81.Add("global", "clr-namespace:QFApp.Services.HeCai.mvcs.view.pages.global");
			val81.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			val81.Add("shimmer", "clr-namespace:Syncfusion.Maui.Toolkit.Shimmer;assembly=Syncfusion.Maui.Toolkit");
			val81.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
			val81.Add("ffimageloading", "clr-namespace:FFImageLoading.Maui;assembly=FFImageLoading.Maui");
			val80.Add(typeFromHandle4, (object)new XamlTypeResolver((IXmlNamespaceResolver)val81, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_17).Assembly));
			BindingBase val82 = ((IMarkupExtension<BindingBase>)(object)val63).ProvideValue((IServiceProvider)val80);
			((BindableObject)val64).SetBinding(Label.TextProperty, val82);
			((BindableObject)val64).SetValue(Label.TextColorProperty, (object)Colors.White);
			((BindableObject)val65).SetValue(Border.ContentProperty, (object)val64);
			((Layout)val66).Children.Add((IView)(object)val65);
			((Layout)val67).Children.Add((IView)(object)val66);
			((BindableObject)val68).SetValue(Border.ContentProperty, (object)val67);
			((Layout)val69).Children.Add((IView)(object)val68);
			return val69;
		}
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private PagingPageBase me;

	public ObservableCollection<AppInfoRegRecordService.FeedbackListItem> Items { get; } = new ObservableCollection<AppInfoRegRecordService.FeedbackListItem>();

	public AppInfoRegRecordService.GetFeedbackPageListForm Form { get; } = new AppInfoRegRecordService.GetFeedbackPageListForm();

	protected void addItems(List<AppInfoRegRecordService.FeedbackListItem> items)
	{
		for (int i = 0; i < items.Count; i++)
		{
			AppInfoRegRecordService.FeedbackListItem item = items[i];
			if (!Items.Any((AppInfoRegRecordService.FeedbackListItem n) => n.Uuid == item.Uuid))
			{
				Items.Add(item);
			}
		}
	}

	protected override async Task GetPageListFromService()
	{
		Body<PageResult<AppInfoRegRecordService.FeedbackListItem>> result = await SingleServiceInstance<AppInfoRegRecordService>.Instance.GetYourRecordListPageResult(Form);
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
	}

	public InfoRegListPage()
	{
		InitializeComponent();
	}

	protected override void Refresh()
	{
		Items.Clear();
		base.Refresh();
	}

	public void ApplyQueryAttributes(IDictionary<string, object> query)
	{
		if (query.ContainsKey("app_type"))
		{
			Form.AppType = new AppTypeEnum(query["app_type"].ToString());
		}
		string machineCode = MachineCodeTool.GetMachineCode();
		Form.MachineCode = machineCode;
		reload();
		query.Clear();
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
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected Obj, but got Unknown
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Expected Obj, but got Unknown
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Expected Obj, but got Unknown
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Expected Obj, but got Unknown
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Expected Obj, but got Unknown
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Expected Obj, but got Unknown
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Expected Obj, but got Unknown
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Expected Obj, but got Unknown
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Expected Obj, but got Unknown
		//IL_0287: Expected Obj, but got Unknown
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Expected Obj, but got Unknown
		//IL_030d: Unknown result type (might be due to invalid IL or missing references)
		//IL_032b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0330: Unknown result type (might be due to invalid IL or missing references)
		//IL_0336: Expected Obj, but got Unknown
		//IL_0338: Unknown result type (might be due to invalid IL or missing references)
		//IL_033d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0343: Expected Obj, but got Unknown
		//IL_0343: Unknown result type (might be due to invalid IL or missing references)
		//IL_034d: Expected Obj, but got Unknown
		//IL_038a: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_03da: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_040a: Unknown result type (might be due to invalid IL or missing references)
		//IL_041a: Unknown result type (might be due to invalid IL or missing references)
		//IL_042a: Unknown result type (might be due to invalid IL or missing references)
		//IL_044e: Expected Obj, but got Unknown
		//IL_0449: Unknown result type (might be due to invalid IL or missing references)
		//IL_0453: Expected Obj, but got Unknown
		//IL_0458: Expected Obj, but got Unknown
		//IL_0474: Unknown result type (might be due to invalid IL or missing references)
		//IL_0479: Unknown result type (might be due to invalid IL or missing references)
		//IL_0484: Unknown result type (might be due to invalid IL or missing references)
		//IL_0489: Unknown result type (might be due to invalid IL or missing references)
		//IL_0499: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_051d: Expected Obj, but got Unknown
		//IL_0518: Unknown result type (might be due to invalid IL or missing references)
		//IL_0522: Expected Obj, but got Unknown
		//IL_0527: Expected Obj, but got Unknown
		//IL_053e: Unknown result type (might be due to invalid IL or missing references)
		//IL_057f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0584: Unknown result type (might be due to invalid IL or missing references)
		//IL_058f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0594: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0604: Unknown result type (might be due to invalid IL or missing references)
		//IL_0628: Expected Obj, but got Unknown
		//IL_0623: Unknown result type (might be due to invalid IL or missing references)
		//IL_062d: Expected Obj, but got Unknown
		//IL_0632: Expected Obj, but got Unknown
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
		//IL_06f9: Expected Obj, but got Unknown
		//IL_06f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fe: Expected Obj, but got Unknown
		//IL_0703: Expected Obj, but got Unknown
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
		//IL_0a72: Expected Obj, but got Unknown
		//IL_0a6d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a77: Expected Obj, but got Unknown
		//IL_0a7c: Expected Obj, but got Unknown
		//IL_0af4: Unknown result type (might be due to invalid IL or missing references)
		StatusBarView statusBarView = new StatusBarView();
		ReferenceExtension val = new ReferenceExtension();
		BindingExtension val2 = new BindingExtension();
		BindingExtension val3 = new BindingExtension();
		BindingExtension val4 = new BindingExtension();
		BindingExtension val5 = new BindingExtension();
		DataTemplate val6 = new DataTemplate();
		CollectionView val7 = new CollectionView();
		SfShimmer val8 = new SfShimmer();
		RefreshView val9 = new RefreshView();
		BindingExtension val10 = new BindingExtension();
		Label val11 = new Label();
		Grid val12 = new Grid();
		Grid val13 = new Grid();
		NavigationBarView navigationBarView = new NavigationBarView();
		Grid val14 = new Grid();
		InfoRegListPage infoRegListPage;
		NameScope val15 = (NameScope)(((object)NameScope.GetNameScope((BindableObject)(object)(infoRegListPage = this))) ?? ((object)new NameScope()));
		NameScope.SetNameScope((BindableObject)(object)infoRegListPage, (INameScope)(object)val15);
		((INameScope)val15).RegisterName("me", (object)infoRegListPage);
		if (((Element)infoRegListPage).StyleId == null)
		{
			((Element)infoRegListPage).StyleId = "me";
		}
		((Element)val14).transientNamescope = (INameScope)(object)val15;
		((Element)statusBarView).transientNamescope = (INameScope)(object)val15;
		((Element)val13).transientNamescope = (INameScope)(object)val15;
		((Element)val12).transientNamescope = (INameScope)(object)val15;
		((Element)val9).transientNamescope = (INameScope)(object)val15;
		((Element)val8).transientNamescope = (INameScope)(object)val15;
		((Element)val7).transientNamescope = (INameScope)(object)val15;
		((Element)val11).transientNamescope = (INameScope)(object)val15;
		((Element)navigationBarView).transientNamescope = (INameScope)(object)val15;
		me = infoRegListPage;
		((BindableObject)infoRegListPage).SetValue(Shell.NavBarIsVisibleProperty, (object)false);
		((VisualElement)infoRegListPage).Loaded += infoRegListPage.me_Loaded;
		((BindableObject)val14).SetValue(Grid.RowDefinitionsProperty, (object)new RowDefinitionCollection(new RowDefinition[3]
		{
			new RowDefinition(GridLength.Auto),
			new RowDefinition(GridLength.Star),
			new RowDefinition(GridLength.Auto)
		}));
		((BindableObject)val14).SetValue(VisualElement.MaximumWidthRequestProperty, (object)800.0);
		((BindableObject)statusBarView).SetValue(StatusBarView.TitleProperty, (object)"我的反馈");
		((BindableObject)statusBarView).SetValue(VisualElement.BackgroundProperty, (object)Brush.Goldenrod);
		((BindableObject)statusBarView).SetValue(StatusBarView.BackArrowColorProperty, (object)Colors.White);
		((BindableObject)statusBarView).SetValue(StatusBarView.TextColorProperty, (object)Colors.White);
		((Layout)val14).Children.Add((IView)(object)statusBarView);
		((BindableObject)val13).SetValue(Grid.RowProperty, (object)1);
		((BindableObject)val13).SetValue(Grid.RowDefinitionsProperty, (object)new RowDefinitionCollection(new RowDefinition[2]
		{
			new RowDefinition(GridLength.Auto),
			new RowDefinition(GridLength.Star)
		}));
		((BindableObject)val13).SetValue(VisualElement.BackgroundProperty, (object)Brush.White);
		val.Name = "me";
		XamlServiceProvider val16 = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 3];
		array[0] = val13;
		array[1] = val14;
		array[2] = infoRegListPage;
		SimpleValueTargetProvider val17 = new SimpleValueTargetProvider(array, (object)BindableObject.BindingContextProperty, (INameScope[])(object)new NameScope[4] { val15, val15, val15, val15 }, (object)infoRegListPage);
		object obj = (object)val17;
		val16.Add(typeFromHandle, (object)val17);
		val16.Add(typeof(IReferenceProvider), obj);
		val16.Add(typeof(IRootObjectProvider), obj);
		object obj2 = ((IMarkupExtension)val).ProvideValue((IServiceProvider)val16);
		((BindableObject)val13).SetValue(BindableObject.BindingContextProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? obj2 : obj2);
		((BindableObject)val13).SetValue(Microsoft.Maui.Controls.Layout.PaddingProperty, (object)new Thickness(0.0, 10.0, 0.0, 0.0));
		((BindableObject)val12).SetValue(Grid.RowDefinitionsProperty, (object)new RowDefinitionCollection(new RowDefinition[2]
		{
			new RowDefinition(GridLength.Star),
			new RowDefinition(GridLength.Auto)
		}));
		((BindableObject)val12).SetValue(Grid.RowProperty, (object)1);
		((BindableObject)val12).SetValue(View.MarginProperty, (object)new Thickness(0.0, 0.0, 0.0, 0.0));
		val2.Path = "RefreshCommand";
		XamlServiceProvider val18 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val19 = new XmlNamespaceResolver();
		val19.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val19.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val19.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
		val19.Add("global", "clr-namespace:QFApp.Services.HeCai.mvcs.view.pages.global");
		val19.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val19.Add("shimmer", "clr-namespace:Syncfusion.Maui.Toolkit.Shimmer;assembly=Syncfusion.Maui.Toolkit");
		val19.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
		val19.Add("ffimageloading", "clr-namespace:FFImageLoading.Maui;assembly=FFImageLoading.Maui");
		val18.Add(typeFromHandle2, (object)new XamlTypeResolver((IXmlNamespaceResolver)val19, typeof(InfoRegListPage).Assembly));
		BindingBase val20 = ((IMarkupExtension<BindingBase>)(object)val2).ProvideValue((IServiceProvider)val18);
		((BindableObject)val9).SetBinding(RefreshView.CommandProperty, val20);
		val3.Path = "Loading";
		XamlServiceProvider val21 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val22 = new XmlNamespaceResolver();
		val22.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val22.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val22.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
		val22.Add("global", "clr-namespace:QFApp.Services.HeCai.mvcs.view.pages.global");
		val22.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val22.Add("shimmer", "clr-namespace:Syncfusion.Maui.Toolkit.Shimmer;assembly=Syncfusion.Maui.Toolkit");
		val22.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
		val22.Add("ffimageloading", "clr-namespace:FFImageLoading.Maui;assembly=FFImageLoading.Maui");
		val21.Add(typeFromHandle3, (object)new XamlTypeResolver((IXmlNamespaceResolver)val22, typeof(InfoRegListPage).Assembly));
		BindingBase val23 = ((IMarkupExtension<BindingBase>)(object)val3).ProvideValue((IServiceProvider)val21);
		((BindableObject)val9).SetBinding(RefreshView.IsRefreshingProperty, val23);
		((BindableObject)val8).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Fill);
		((BindableObject)val8).SetValue(SfShimmer.RepeatCountProperty, (object)8);
		((BindableObject)val8).SetValue(SfShimmer.TypeProperty, (object)(ShimmerType)6);
		val4.Path = "Loading";
		XamlServiceProvider val24 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val25 = new XmlNamespaceResolver();
		val25.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val25.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val25.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
		val25.Add("global", "clr-namespace:QFApp.Services.HeCai.mvcs.view.pages.global");
		val25.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val25.Add("shimmer", "clr-namespace:Syncfusion.Maui.Toolkit.Shimmer;assembly=Syncfusion.Maui.Toolkit");
		val25.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
		val25.Add("ffimageloading", "clr-namespace:FFImageLoading.Maui;assembly=FFImageLoading.Maui");
		val24.Add(typeFromHandle4, (object)new XamlTypeResolver((IXmlNamespaceResolver)val25, typeof(InfoRegListPage).Assembly));
		BindingBase val26 = ((IMarkupExtension<BindingBase>)(object)val4).ProvideValue((IServiceProvider)val24);
		((BindableObject)val8).SetBinding(SfShimmer.IsActiveProperty, val26);
		val5.Path = "Items";
		XamlServiceProvider val27 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val28 = new XmlNamespaceResolver();
		val28.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val28.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val28.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
		val28.Add("global", "clr-namespace:QFApp.Services.HeCai.mvcs.view.pages.global");
		val28.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val28.Add("shimmer", "clr-namespace:Syncfusion.Maui.Toolkit.Shimmer;assembly=Syncfusion.Maui.Toolkit");
		val28.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
		val28.Add("ffimageloading", "clr-namespace:FFImageLoading.Maui;assembly=FFImageLoading.Maui");
		val27.Add(typeFromHandle5, (object)new XamlTypeResolver((IXmlNamespaceResolver)val28, typeof(InfoRegListPage).Assembly));
		BindingBase val29 = ((IMarkupExtension<BindingBase>)(object)val5).ProvideValue((IServiceProvider)val27);
		((BindableObject)val7).SetBinding(ItemsView.ItemsSourceProperty, val29);
		((BindableObject)val7).SetValue(ItemsView.RemainingItemsThresholdProperty, (object)1);
		((ItemsView)val7).RemainingItemsThresholdReached += infoRegListPage.CollectionView_RemainingItemsThresholdReached;
		((BindableObject)val7).SetValue(SelectableItemsView.SelectionModeProperty, (object)(SelectionMode)0);
		((BindableObject)val7).SetValue(ItemsView.VerticalScrollBarVisibilityProperty, (object)(ScrollBarVisibility)2);
		NameScope _scope0 = val15;
		NameScope _scope1 = val15;
		NameScope _scope2 = val15;
		NameScope _scope3 = val15;
		NameScope _scope4 = val15;
		NameScope _scope5 = val15;
		NameScope _scope6 = val15;
		NameScope _scope7 = val15;
		NameScope _scope8 = val15;
		NameScope _scope9 = val15;
		NameScope _scope10 = val15;
		NameScope _scope11 = val15;
		NameScope _scope12 = val15;
		NameScope _scope13 = val15;
		NameScope _scope14 = val15;
		NameScope _scope15 = val15;
		NameScope _scope16 = val15;
		NameScope _scope17 = val15;
		NameScope _scope18 = val15;
		NameScope _scope19 = val15;
		NameScope _scope20 = val15;
		NameScope _scope21 = val15;
		NameScope _scope22 = val15;
		NameScope _scope23 = val15;
		NameScope _scope24 = val15;
		NameScope _scope25 = val15;
		NameScope _scope26 = val15;
		NameScope _scope27 = val15;
		NameScope _scope28 = val15;
		NameScope _scope29 = val15;
		NameScope _scope30 = val15;
		NameScope _scope31 = val15;
		NameScope _scope32 = val15;
		NameScope _scope33 = val15;
		NameScope _scope34 = val15;
		NameScope _scope35 = val15;
		NameScope _scope36 = val15;
		NameScope _scope37 = val15;
		NameScope _scope38 = val15;
		NameScope _scope39 = val15;
		NameScope _scope40 = val15;
		NameScope _scope41 = val15;
		NameScope _scope42 = val15;
		NameScope _scope43 = val15;
		NameScope _scope44 = val15;
		NameScope _scope45 = val15;
		NameScope _scope46 = val15;
		NameScope _scope47 = val15;
		NameScope _scope48 = val15;
		NameScope _scope49 = val15;
		NameScope _scope50 = val15;
		NameScope _scope51 = val15;
		NameScope _scope52 = val15;
		NameScope _scope53 = val15;
		NameScope _scope54 = val15;
		NameScope _scope55 = val15;
		object[] array2 = new object[0 + 8];
		array2[0] = val6;
		array2[1] = val7;
		array2[2] = val8;
		array2[3] = val9;
		array2[4] = val12;
		array2[5] = val13;
		array2[6] = val14;
		array2[7] = infoRegListPage;
		object[] parentValues = array2;
		InfoRegListPage root = infoRegListPage;
		((ElementTemplate)val6).LoadTemplate = () =>
		{
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c4: Expected Obj, but got Unknown
			//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cb: Expected Obj, but got Unknown
			//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d2: Expected Obj, but got Unknown
			//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d9: Expected Obj, but got Unknown
			//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e0: Expected Obj, but got Unknown
			//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e7: Expected Obj, but got Unknown
			//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ee: Expected Obj, but got Unknown
			//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f5: Expected Obj, but got Unknown
			//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fc: Expected Obj, but got Unknown
			//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0203: Expected Obj, but got Unknown
			//IL_0203: Unknown result type (might be due to invalid IL or missing references)
			//IL_020a: Expected Obj, but got Unknown
			//IL_020a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0211: Expected Obj, but got Unknown
			//IL_0211: Unknown result type (might be due to invalid IL or missing references)
			//IL_0218: Expected Obj, but got Unknown
			//IL_0218: Unknown result type (might be due to invalid IL or missing references)
			//IL_021f: Expected Obj, but got Unknown
			//IL_029b: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02db: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ea: Expected Obj, but got Unknown
			//IL_0325: Unknown result type (might be due to invalid IL or missing references)
			//IL_0342: Unknown result type (might be due to invalid IL or missing references)
			//IL_0347: Unknown result type (might be due to invalid IL or missing references)
			//IL_0352: Unknown result type (might be due to invalid IL or missing references)
			//IL_0357: Unknown result type (might be due to invalid IL or missing references)
			//IL_0367: Unknown result type (might be due to invalid IL or missing references)
			//IL_0377: Unknown result type (might be due to invalid IL or missing references)
			//IL_0387: Unknown result type (might be due to invalid IL or missing references)
			//IL_0397: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_03eb: Expected Obj, but got Unknown
			//IL_03e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f0: Expected Obj, but got Unknown
			//IL_03f5: Expected Obj, but got Unknown
			//IL_0447: Unknown result type (might be due to invalid IL or missing references)
			//IL_044c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0457: Unknown result type (might be due to invalid IL or missing references)
			//IL_045c: Unknown result type (might be due to invalid IL or missing references)
			//IL_046c: Unknown result type (might be due to invalid IL or missing references)
			//IL_047c: Unknown result type (might be due to invalid IL or missing references)
			//IL_048c: Unknown result type (might be due to invalid IL or missing references)
			//IL_049c: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_04bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_04cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_04f0: Expected Obj, but got Unknown
			//IL_04eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_04f5: Expected Obj, but got Unknown
			//IL_04fa: Expected Obj, but got Unknown
			//IL_0581: Unknown result type (might be due to invalid IL or missing references)
			//IL_0586: Unknown result type (might be due to invalid IL or missing references)
			//IL_0591: Unknown result type (might be due to invalid IL or missing references)
			//IL_0596: Unknown result type (might be due to invalid IL or missing references)
			//IL_05a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_05b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_05c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_05d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_05e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_05f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0606: Unknown result type (might be due to invalid IL or missing references)
			//IL_062a: Expected Obj, but got Unknown
			//IL_0625: Unknown result type (might be due to invalid IL or missing references)
			//IL_062f: Expected Obj, but got Unknown
			//IL_0634: Expected Obj, but got Unknown
			//IL_0676: Unknown result type (might be due to invalid IL or missing references)
			//IL_069a: Unknown result type (might be due to invalid IL or missing references)
			//IL_069f: Unknown result type (might be due to invalid IL or missing references)
			//IL_06c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_06d3: Expected Obj, but got Unknown
			//IL_0705: Unknown result type (might be due to invalid IL or missing references)
			//IL_073f: Unknown result type (might be due to invalid IL or missing references)
			//IL_075c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0761: Unknown result type (might be due to invalid IL or missing references)
			//IL_076c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0771: Unknown result type (might be due to invalid IL or missing references)
			//IL_0781: Unknown result type (might be due to invalid IL or missing references)
			//IL_0791: Unknown result type (might be due to invalid IL or missing references)
			//IL_07a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_07b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_07c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_07d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_07e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0805: Expected Obj, but got Unknown
			//IL_0800: Unknown result type (might be due to invalid IL or missing references)
			//IL_080a: Expected Obj, but got Unknown
			//IL_080f: Expected Obj, but got Unknown
			NameScope val33 = _scope0;
			NameScope val34 = _scope1;
			NameScope val35 = _scope2;
			NameScope val36 = _scope3;
			NameScope val37 = _scope4;
			NameScope val38 = _scope5;
			NameScope val39 = _scope6;
			NameScope val40 = _scope7;
			NameScope val41 = _scope8;
			NameScope val42 = _scope9;
			NameScope val43 = _scope10;
			NameScope val44 = _scope11;
			NameScope val45 = _scope12;
			NameScope val46 = _scope13;
			NameScope val47 = _scope14;
			NameScope val48 = _scope15;
			NameScope val49 = _scope16;
			NameScope val50 = _scope17;
			NameScope val51 = _scope18;
			NameScope val52 = _scope19;
			NameScope val53 = _scope20;
			NameScope val54 = _scope21;
			NameScope val55 = _scope22;
			NameScope val56 = _scope23;
			NameScope val57 = _scope24;
			NameScope val58 = _scope25;
			NameScope val59 = _scope26;
			NameScope val60 = _scope27;
			NameScope val61 = _scope28;
			NameScope val62 = _scope29;
			NameScope val63 = _scope30;
			NameScope val64 = _scope31;
			NameScope val65 = _scope32;
			NameScope val66 = _scope33;
			NameScope val67 = _scope34;
			NameScope val68 = _scope35;
			NameScope val69 = _scope36;
			NameScope val70 = _scope37;
			NameScope val71 = _scope38;
			NameScope val72 = _scope39;
			NameScope val73 = _scope40;
			NameScope val74 = _scope41;
			NameScope val75 = _scope42;
			NameScope val76 = _scope43;
			NameScope val77 = _scope44;
			NameScope val78 = _scope45;
			NameScope val79 = _scope46;
			NameScope val80 = _scope47;
			NameScope val81 = _scope48;
			NameScope val82 = _scope49;
			NameScope val83 = _scope50;
			NameScope val84 = _scope51;
			NameScope val85 = _scope52;
			NameScope val86 = _scope53;
			NameScope val87 = _scope54;
			NameScope val88 = _scope55;
			BindingExtension val89 = new BindingExtension();
			TapGestureRecognizer val90 = new TapGestureRecognizer();
			BindingExtension val91 = new BindingExtension();
			Label val92 = new Label();
			BindingExtension val93 = new BindingExtension();
			Label val94 = new Label();
			BindingExtension val95 = new BindingExtension();
			Label val96 = new Label();
			Border val97 = new Border();
			FlexLayout val98 = new FlexLayout();
			VerticalStackLayout val99 = new VerticalStackLayout();
			Border val100 = new Border();
			Grid val101 = new Grid();
			NameScope val102 = new NameScope();
			NameScope.SetNameScope((BindableObject)(object)val101, (INameScope)(object)val102);
			((Element)val100).transientNamescope = (INameScope)(object)val102;
			((Element)val90).transientNamescope = (INameScope)(object)val102;
			((Element)val99).transientNamescope = (INameScope)(object)val102;
			((Element)val92).transientNamescope = (INameScope)(object)val102;
			((Element)val98).transientNamescope = (INameScope)(object)val102;
			((Element)val94).transientNamescope = (INameScope)(object)val102;
			((Element)val97).transientNamescope = (INameScope)(object)val102;
			((Element)val96).transientNamescope = (INameScope)(object)val102;
			((BindableObject)val101).SetValue(Microsoft.Maui.Controls.Layout.PaddingProperty, (object)new Thickness(8.0, 2.0, 8.0, 2.0));
			((BindableObject)val100).SetValue(Border.StrokeShapeProperty, (object)new RoundRectangle
			{
				CornerRadius = new CornerRadius(4.0, 4.0, 4.0, 4.0)
			});
			((BindableObject)val100).SetValue(Border.StrokeThicknessProperty, (object)0.2);
			((BindableObject)val100).SetValue(VisualElement.BackgroundProperty, (object)Brush.White);
			((BindableObject)val100).SetValue(Border.PaddingProperty, (object)new Thickness(10.0));
			val89.Path = "RouterToInfoPageCommand";
			XamlServiceProvider val103 = new XamlServiceProvider();
			Type? typeFromHandle7 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val104 = new XmlNamespaceResolver();
			val104.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val104.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val104.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
			val104.Add("global", "clr-namespace:QFApp.Services.HeCai.mvcs.view.pages.global");
			val104.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			val104.Add("shimmer", "clr-namespace:Syncfusion.Maui.Toolkit.Shimmer;assembly=Syncfusion.Maui.Toolkit");
			val104.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
			val104.Add("ffimageloading", "clr-namespace:FFImageLoading.Maui;assembly=FFImageLoading.Maui");
			val103.Add(typeFromHandle7, (object)new XamlTypeResolver((IXmlNamespaceResolver)val104, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_17).Assembly));
			BindingBase val105 = ((IMarkupExtension<BindingBase>)(object)val89).ProvideValue((IServiceProvider)val103);
			((BindableObject)val90).SetBinding(TapGestureRecognizer.CommandProperty, val105);
			((View)val100).GestureRecognizers.Add((IGestureRecognizer)(object)val90);
			((BindableObject)val99).SetValue(StackBase.SpacingProperty, (object)4.0);
			val91.StringFormat = "标题:{0}";
			val91.Path = "Title";
			XamlServiceProvider val106 = new XamlServiceProvider();
			Type? typeFromHandle8 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val107 = new XmlNamespaceResolver();
			val107.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val107.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val107.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
			val107.Add("global", "clr-namespace:QFApp.Services.HeCai.mvcs.view.pages.global");
			val107.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			val107.Add("shimmer", "clr-namespace:Syncfusion.Maui.Toolkit.Shimmer;assembly=Syncfusion.Maui.Toolkit");
			val107.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
			val107.Add("ffimageloading", "clr-namespace:FFImageLoading.Maui;assembly=FFImageLoading.Maui");
			val106.Add(typeFromHandle8, (object)new XamlTypeResolver((IXmlNamespaceResolver)val107, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_17).Assembly));
			BindingBase val108 = ((IMarkupExtension<BindingBase>)(object)val91).ProvideValue((IServiceProvider)val106);
			((BindableObject)val92).SetBinding(Label.TextProperty, val108);
			((BindableObject)val92).SetValue(Label.TextColorProperty, (object)Colors.Gray);
			((BindableObject)val92).SetValue(Label.FontAttributesProperty, (object)(FontAttributes)1);
			((BindableObject)val92).SetValue(Label.FontSizeProperty, (object)12.0);
			((Layout)val99).Children.Add((IView)(object)val92);
			((BindableObject)val98).SetValue(FlexLayout.JustifyContentProperty, (object)(FlexJustify)5);
			val93.StringFormat = "提交时间: {0:yyyy-MM-dd HH:mm}";
			val93.Path = "CreatedAt";
			XamlServiceProvider val109 = new XamlServiceProvider();
			Type? typeFromHandle9 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val110 = new XmlNamespaceResolver();
			val110.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val110.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val110.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
			val110.Add("global", "clr-namespace:QFApp.Services.HeCai.mvcs.view.pages.global");
			val110.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			val110.Add("shimmer", "clr-namespace:Syncfusion.Maui.Toolkit.Shimmer;assembly=Syncfusion.Maui.Toolkit");
			val110.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
			val110.Add("ffimageloading", "clr-namespace:FFImageLoading.Maui;assembly=FFImageLoading.Maui");
			val109.Add(typeFromHandle9, (object)new XamlTypeResolver((IXmlNamespaceResolver)val110, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_17).Assembly));
			BindingBase val111 = ((IMarkupExtension<BindingBase>)(object)val93).ProvideValue((IServiceProvider)val109);
			((BindableObject)val94).SetBinding(Label.TextProperty, val111);
			((BindableObject)val94).SetValue(Label.TextColorProperty, (object)Colors.Gray);
			((BindableObject)val94).SetValue(Label.FontSizeProperty, (object)10.0);
			((BindableObject)val94).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
			((Layout)val98).Children.Add((IView)(object)val94);
			((BindableObject)val97).SetValue(Border.StrokeShapeProperty, (object)new RoundRectangle
			{
				CornerRadius = new CornerRadius(4.0, 4.0, 4.0, 4.0)
			});
			((BindableObject)val97).SetValue(Border.StrokeThicknessProperty, (object)0.0);
			((BindableObject)val97).SetValue(VisualElement.BackgroundProperty, (object)Brush.Orange);
			((BindableObject)val97).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.End);
			((BindableObject)val97).SetValue(Border.PaddingProperty, (object)new Thickness(10.0, 4.0, 10.0, 4.0));
			val95.Path = "FormatFeedbackStatus";
			XamlServiceProvider val112 = new XamlServiceProvider();
			Type? typeFromHandle10 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver val113 = new XmlNamespaceResolver();
			val113.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			val113.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			val113.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
			val113.Add("global", "clr-namespace:QFApp.Services.HeCai.mvcs.view.pages.global");
			val113.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			val113.Add("shimmer", "clr-namespace:Syncfusion.Maui.Toolkit.Shimmer;assembly=Syncfusion.Maui.Toolkit");
			val113.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
			val113.Add("ffimageloading", "clr-namespace:FFImageLoading.Maui;assembly=FFImageLoading.Maui");
			val112.Add(typeFromHandle10, (object)new XamlTypeResolver((IXmlNamespaceResolver)val113, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_17).Assembly));
			BindingBase val114 = ((IMarkupExtension<BindingBase>)(object)val95).ProvideValue((IServiceProvider)val112);
			((BindableObject)val96).SetBinding(Label.TextProperty, val114);
			((BindableObject)val96).SetValue(Label.TextColorProperty, (object)Colors.White);
			((BindableObject)val97).SetValue(Border.ContentProperty, (object)val96);
			((Layout)val98).Children.Add((IView)(object)val97);
			((Layout)val99).Children.Add((IView)(object)val98);
			((BindableObject)val100).SetValue(Border.ContentProperty, (object)val99);
			((Layout)val101).Children.Add((IView)(object)val100);
			return val101;
		};
		((BindableObject)val7).SetValue(ItemsView.ItemTemplateProperty, (object)val6);
		((BindableObject)val8).SetValue(SfContentView.ContentProperty, (object)val7);
		((BindableObject)val9).SetValue(ContentView.ContentProperty, (object)val8);
		((Layout)val12).Children.Add((IView)(object)val9);
		((BindableObject)val11).SetValue(Label.TextProperty, (object)"-正在加载更多数据-");
		val10.Path = "MoreLoading";
		XamlServiceProvider val30 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val31 = new XmlNamespaceResolver();
		val31.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val31.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val31.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
		val31.Add("global", "clr-namespace:QFApp.Services.HeCai.mvcs.view.pages.global");
		val31.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val31.Add("shimmer", "clr-namespace:Syncfusion.Maui.Toolkit.Shimmer;assembly=Syncfusion.Maui.Toolkit");
		val31.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
		val31.Add("ffimageloading", "clr-namespace:FFImageLoading.Maui;assembly=FFImageLoading.Maui");
		val30.Add(typeFromHandle6, (object)new XamlTypeResolver((IXmlNamespaceResolver)val31, typeof(InfoRegListPage).Assembly));
		BindingBase val32 = ((IMarkupExtension<BindingBase>)(object)val10).ProvideValue((IServiceProvider)val30);
		((BindableObject)val11).SetBinding(VisualElement.IsVisibleProperty, val32);
		((BindableObject)val11).SetValue(Grid.RowProperty, (object)2);
		((BindableObject)val11).SetValue(Label.FontSizeProperty, (object)10.0);
		((BindableObject)val11).SetValue(Label.TextColorProperty, (object)Colors.Gray);
		((BindableObject)val11).SetValue(View.MarginProperty, (object)new Thickness(0.0, 0.0, 0.0, 4.0));
		((BindableObject)val11).SetValue(VisualElement.HeightRequestProperty, (object)16.0);
		((BindableObject)val11).SetValue(Label.HorizontalTextAlignmentProperty, (object)(TextAlignment)1);
		((BindableObject)val11).SetValue(Label.VerticalTextAlignmentProperty, (object)(TextAlignment)1);
		((Layout)val12).Children.Add((IView)(object)val11);
		((Layout)val13).Children.Add((IView)(object)val12);
		((Layout)val14).Children.Add((IView)(object)val13);
		((BindableObject)navigationBarView).SetValue(Grid.RowProperty, (object)2);
		((Layout)val14).Children.Add((IView)(object)navigationBarView);
		((BindableObject)infoRegListPage).SetValue(ContentPage.ContentProperty, (object)val14);
	}
}
