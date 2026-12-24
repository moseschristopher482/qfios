using System.CodeDom.Compiler;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using QFApp.Services.HeCai.mvcs.model;
using QFApp.Services.HeCai.mvcs.view.componts;

namespace QFApp.Pages.HeCai;

[XamlFilePath("mvcs\\view\\pages\\VersionInfoPage.xaml")]
public class VersionInfoPage : ContentPage
{
	public VersionInfoPage()
	{
		InitializeComponent();
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private void InitializeComponent()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected Obj, but got Unknown
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected Obj, but got Unknown
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Expected Obj, but got Unknown
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Expected Obj, but got Unknown
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Expected Obj, but got Unknown
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Expected Obj, but got Unknown
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		StatusBarView val = new StatusBarView();
		AppTypeEnum tiaoMa = AppTypeEnum.TiaoMa;
		CheckAppVersionUpdate val2 = new CheckAppVersionUpdate();
		NavigationBarView val3 = new NavigationBarView();
		Grid val4 = new Grid();
		VersionInfoPage versionInfoPage;
		NameScope val5 = (NameScope)(((object)NameScope.GetNameScope((BindableObject)(object)(versionInfoPage = this))) ?? ((object)new NameScope()));
		NameScope.SetNameScope((BindableObject)(object)versionInfoPage, (INameScope)(object)val5);
		((Element)val4).transientNamescope = (INameScope)(object)val5;
		((Element)val).transientNamescope = (INameScope)(object)val5;
		((Element)val2).transientNamescope = (INameScope)(object)val5;
		((Element)val3).transientNamescope = (INameScope)(object)val5;
		((BindableObject)versionInfoPage).SetValue(Shell.NavBarIsVisibleProperty, (object)false);
		((BindableObject)versionInfoPage).SetValue(VisualElement.BackgroundProperty, (object)Brush.WhiteSmoke);
		((BindableObject)versionInfoPage).SetValue(Page.TitleProperty, (object)"版本信息");
		((BindableObject)val4).SetValue(Grid.RowDefinitionsProperty, (object)new RowDefinitionCollection(new RowDefinition[3]
		{
			new RowDefinition(GridLength.Auto),
			new RowDefinition(GridLength.Star),
			new RowDefinition(GridLength.Auto)
		}));
		((BindableObject)val).SetValue(StatusBarView.TitleProperty, (object)"版本信息");
		((Layout)val4).Children.Add((IView)(object)val);
		((BindableObject)val2).SetValue(CheckAppVersionUpdate.AppTypeProperty, (object)tiaoMa);
		((BindableObject)val2).SetValue(Grid.RowProperty, (object)1);
		((Layout)val4).Children.Add((IView)(object)val2);
		((BindableObject)val3).SetValue(Grid.RowProperty, (object)2);
		((Layout)val4).Children.Add((IView)(object)val3);
		((BindableObject)versionInfoPage).SetValue(ContentPage.ContentProperty, (object)val4);
	}
}
