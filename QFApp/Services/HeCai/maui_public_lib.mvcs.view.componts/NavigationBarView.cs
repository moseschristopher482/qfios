using System;
using System.CodeDom.Compiler;
using System.Diagnostics.CodeAnalysis;
#if ANDROID
using Android.App;
using Android.Content.Res;
#endif
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;

namespace QFApp.Services.HeCai.mvcs.view.componts;

[XamlFilePath("mvcs\\view\\componts\\NavigationBarView.xaml")]
public class NavigationBarView : ContentView
{
	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ContentView me;

	public NavigationBarView()
	{
		InitializeComponent();
	}

	private void me_Loaded(object sender, EventArgs e)
	{
#if ANDROID
		Activity currentActivity = Platform.CurrentActivity;
		Resources resources = currentActivity.Window.DecorView.Resources;
		double heightRequest = 1.0;
		FragmentManager fragmentManager = currentActivity.FragmentManager;
		if (fragmentManager != null && fragmentManager.BackStackEntryCount == 0)
		{
			HeightRequest = 0.0;
			return;
		}
		int identifier = resources.GetIdentifier("config_showNavigationBar", "bool", "android");
		int identifier2 = resources.GetIdentifier("navigation_bar_height", "dimen", "android");
		if (identifier2 > 0)
		{
			int dimensionPixelSize = resources.GetDimensionPixelSize(identifier2);
			if (identifier > 0)
			{
				if (resources.DisplayMetrics != null && resources.DisplayMetrics.Density != 0f)
				{
					float density = resources.DisplayMetrics.Density;
					heightRequest = (float)dimensionPixelSize / density;
				}
				else
				{
					heightRequest = dimensionPixelSize / 3;
				}
			}
			else
			{
				heightRequest = dimensionPixelSize / 3;
			}
		}
		HeightRequest = heightRequest;
#else
		// iOS: 底部 home indicator 由 SafeArea 处理，此处不需要额外占位
		HeightRequest = 0.0;
#endif
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("me")]
	private void InitializeComponent()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		Grid val = new Grid();
		NavigationBarView navigationBarView;
		NameScope val2 = (NameScope)(((object)NameScope.GetNameScope((BindableObject)(object)(navigationBarView = this))) ?? ((object)new NameScope()));
		NameScope.SetNameScope((BindableObject)(object)navigationBarView, (INameScope)(object)val2);
		((INameScope)val2).RegisterName("me", (object)navigationBarView);
		if (((Element)navigationBarView).StyleId == null)
		{
			((Element)navigationBarView).StyleId = "me";
		}
		((Element)val).transientNamescope = (INameScope)(object)val2;
		me = (ContentView)(object)navigationBarView;
		((VisualElement)navigationBarView).Loaded += navigationBarView.me_Loaded;
		((BindableObject)navigationBarView).SetValue(ContentView.ContentProperty, (object)val);
	}
}
