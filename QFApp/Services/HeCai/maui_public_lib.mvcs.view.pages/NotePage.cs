using System;
using System.CodeDom.Compiler;
using System.Threading;
using System.Xml;
using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;
using Microsoft.Maui.Graphics;
using QFApp.Services.HeCai.mvcs.model;
using QFApp.Services.HeCai.mvcs.view.componts;
using QFApp.Services.HeCai.mvcs.view.pages.global;

namespace QFApp.Services.HeCai.mvcs.view.pages;

[XamlFilePath("mvcs\\view\\pages\\NotePage.xaml")]
public class NotePage : _PageBase
{
	public NotePage()
	{
		InitializeComponent();
	}

	protected override void OnAppearing()
	{
		base.OnAppearing();
		ApplyStarMarks();
	}

	/// <summary>
	/// 给保存记录里的特肖补 ★：读记录头部的「期号=NNN（YYYY年）」→ 开奖库查特码（第 7 个球）的生肖，
	/// 只给这一个肖加 ★（口径同三肖统计历史页）。查不到开奖 / 老记录没有期号 → 不标星。
	/// </summary>
	private void ApplyStarMarks()
	{
		try
		{
			NoteBookModel model = NoteBookModel.Instance;
			string before = model.Input;
			string after = HeCaiStarMark.Refresh(before);
			if (!string.Equals(before ?? "", after ?? "", StringComparison.Ordinal))
			{
				model.Input = after;
				model.Save();
			}
		}
		catch
		{
		}
	}

	private async void handlerRefreshStar(object sender, TappedEventArgs e)
	{
		ApplyStarMarks();
		await ((IAlert)Toast.Make("已按开奖库对照特肖", (ToastDuration)0, 14.0)).Show(default(CancellationToken));
	}

	private async void handlerClearNote(object sender, TappedEventArgs e)
	{
		if (await DisplayAlert("警告!", "是否清空?", "是", "否"))
		{
			NoteBookModel.Instance.Input = "";
			NoteBookModel.Instance.Save();
			await ((IAlert)Toast.Make("清空成功", (ToastDuration)0, 14.0)).Show(default(CancellationToken));
		}
	}

	private async void handlerSaveNote(object sender, TappedEventArgs e)
	{
		ApplyStarMarks();
		NoteBookModel.Instance.Save();
		// 用户要求：保存不要弹窗/提示，静默保存即可
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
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
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected Obj, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected Obj, but got Unknown
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Expected Obj, but got Unknown
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Expected Obj, but got Unknown
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Expected Obj, but got Unknown
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Expected Obj, but got Unknown
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Expected Obj, but got Unknown
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Expected Obj, but got Unknown
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0367: Unknown result type (might be due to invalid IL or missing references)
		//IL_036c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0377: Unknown result type (might be due to invalid IL or missing references)
		//IL_037c: Unknown result type (might be due to invalid IL or missing references)
		//IL_038c: Unknown result type (might be due to invalid IL or missing references)
		//IL_039c: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e0: Expected Obj, but got Unknown
		//IL_03db: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e5: Expected Obj, but got Unknown
		//IL_03ea: Expected Obj, but got Unknown
		//IL_041b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		TapGestureRecognizer val = new TapGestureRecognizer();
		Label val2 = new Label();
		TapGestureRecognizer val3 = new TapGestureRecognizer();
		Label val4 = new Label();
		TapGestureRecognizer valStar = new TapGestureRecognizer();
		Label valStarLabel = new Label();
		HorizontalStackLayout val5 = new HorizontalStackLayout();
		StatusBarView statusBarView = new StatusBarView();
		NoteBookModel instance = NoteBookModel.Instance;
		BindingExtension val6 = new BindingExtension();
		Editor val7 = new Editor();
		NavigationBarView navigationBarView = new NavigationBarView();
		Grid val8 = new Grid();
		NotePage notePage;
		NameScope val9 = (NameScope)(((object)NameScope.GetNameScope((BindableObject)(object)(notePage = this))) ?? ((object)new NameScope()));
		NameScope.SetNameScope((BindableObject)(object)notePage, (INameScope)(object)val9);
		((Element)val8).transientNamescope = (INameScope)(object)val9;
		((Element)statusBarView).transientNamescope = (INameScope)(object)val9;
		((Element)val5).transientNamescope = (INameScope)(object)val9;
		((Element)val2).transientNamescope = (INameScope)(object)val9;
		((Element)val).transientNamescope = (INameScope)(object)val9;
		((Element)val4).transientNamescope = (INameScope)(object)val9;
		((Element)val3).transientNamescope = (INameScope)(object)val9;
		((Element)val7).transientNamescope = (INameScope)(object)val9;
		((Element)navigationBarView).transientNamescope = (INameScope)(object)val9;
		((BindableObject)notePage).SetValue(Shell.NavBarIsVisibleProperty, (object)false);
		((BindableObject)notePage).SetValue(VisualElement.BackgroundProperty, (object)new SolidColorBrush(new Color(32f / 255f, 31f / 255f, 31f / 255f, 1f)));
		((BindableObject)notePage).SetValue(Page.TitleProperty, (object)"备忘录");
		((BindableObject)val8).SetValue(Grid.RowDefinitionsProperty, (object)new RowDefinitionCollection(new RowDefinition[3]
		{
			new RowDefinition(GridLength.Auto),
			new RowDefinition(GridLength.Star),
			new RowDefinition(GridLength.Auto)
		}));
		((BindableObject)val8).SetValue(VisualElement.BackgroundProperty, (object)Brush.White);
		((BindableObject)statusBarView).SetValue(StatusBarView.TitleProperty, (object)"备忘录");
		((BindableObject)statusBarView).SetValue(VisualElement.BackgroundProperty, (object)Brush.WhiteSmoke);
		((BindableObject)val5).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.End);
		((BindableObject)val5).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
		((BindableObject)val5).SetValue(StackBase.SpacingProperty, (object)20.0);
		((BindableObject)val5).SetValue(View.MarginProperty, (object)new Thickness(0.0, 0.0, 10.0, 0.0));
		// 「★对照」：按开奖库重新给保存记录里的特肖补 ★（页面打开时也会自动跑一次）
		((BindableObject)valStarLabel).SetValue(Label.TextProperty, (object)"🔥对照");
		((BindableObject)valStarLabel).SetValue(Label.TextColorProperty, (object)Colors.OrangeRed);
		((BindableObject)valStarLabel).SetValue(Label.FontAttributesProperty, (object)(FontAttributes)1);
		((BindableObject)valStarLabel).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.End);
		((BindableObject)valStarLabel).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
		((BindableObject)valStarLabel).SetValue(Label.VerticalTextAlignmentProperty, (object)(TextAlignment)1);
		valStar.Tapped += notePage.handlerRefreshStar;
		((View)valStarLabel).GestureRecognizers.Add((IGestureRecognizer)(object)valStar);
		((Layout)val5).Children.Add((IView)(object)valStarLabel);
		((BindableObject)val2).SetValue(Label.TextProperty, (object)"清空");
		((BindableObject)val2).SetValue(Label.TextColorProperty, (object)Colors.DarkRed);
		((BindableObject)val2).SetValue(Label.FontAttributesProperty, (object)(FontAttributes)1);
		((BindableObject)val2).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.End);
		((BindableObject)val2).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
		((BindableObject)val2).SetValue(Label.VerticalTextAlignmentProperty, (object)(TextAlignment)1);
		val.Tapped += notePage.handlerClearNote;
		((View)val2).GestureRecognizers.Add((IGestureRecognizer)(object)val);
		((Layout)val5).Children.Add((IView)(object)val2);
		((BindableObject)val4).SetValue(Label.TextProperty, (object)"保存");
		((BindableObject)val4).SetValue(Label.TextColorProperty, (object)Colors.BlueViolet);
		((BindableObject)val4).SetValue(Label.FontAttributesProperty, (object)(FontAttributes)1);
		((BindableObject)val4).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.End);
		((BindableObject)val4).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
		((BindableObject)val4).SetValue(Label.VerticalTextAlignmentProperty, (object)(TextAlignment)1);
		val3.Tapped += notePage.handlerSaveNote;
		((View)val4).GestureRecognizers.Add((IGestureRecognizer)(object)val3);
		((Layout)val5).Children.Add((IView)(object)val4);
		((BindableObject)statusBarView).SetValue(StatusBarView.SlotRightContentProperty, (object)val5);
		((Layout)val8).Children.Add((IView)(object)statusBarView);
		((BindableObject)val7).SetValue(Grid.RowProperty, (object)1);
		val6.Source = instance;
		val6.Path = "Input";
		XamlServiceProvider val10 = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val11 = new XmlNamespaceResolver();
		val11.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val11.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val11.Add("pageGlobal", "clr-namespace:QFApp.Services.HeCai.mvcs.view.pages.global");
		val11.Add("QFApp.Services.HeCai", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts;assembly=QFApp");
		val11.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model");
		val10.Add(typeFromHandle, (object)new XamlTypeResolver((IXmlNamespaceResolver)val11, typeof(NotePage).Assembly));
		BindingBase val12 = ((IMarkupExtension<BindingBase>)(object)val6).ProvideValue((IServiceProvider)val10);
		((BindableObject)val7).SetBinding(Editor.TextProperty, val12);
		((BindableObject)val7).SetValue(Editor.TextColorProperty, (object)Colors.Black);
		((BindableObject)val7).SetValue(View.MarginProperty, (object)new Thickness(10.0));
		((Layout)val8).Children.Add((IView)(object)val7);
		((BindableObject)navigationBarView).SetValue(Grid.RowProperty, (object)2);
		((Layout)val8).Children.Add((IView)(object)navigationBarView);
		((BindableObject)notePage).SetValue(ContentPage.ContentProperty, (object)val8);
	}
}
