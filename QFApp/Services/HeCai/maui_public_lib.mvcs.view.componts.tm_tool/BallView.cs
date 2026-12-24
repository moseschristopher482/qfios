using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;
using QFApp.Services.HeCai.mvcs.model;
using QFApp.Services.HeCai.mvcs.model.enums.tm_tool;
using QFApp.Services.HeCai.mvcs.model.tm_tool;

namespace QFApp.Services.HeCai.mvcs.view.componts.tm_tool;

[XamlFilePath("mvcs\\view\\componts\\tm_tool\\BallView.xaml")]
public class BallView : ContentView
{
	public static readonly BindableProperty BallModelProperty = BindableProperty.Create("BallModel", typeof(Ball), typeof(BallView), (object)new Ball(), (BindingMode)1);

	private ContentView? ballControl;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ContentView me;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Grid mBox;

	public Ball BallModel
	{
		get
		{
			return (Ball)GetValue(BallModelProperty);
		}
		set
		{
			if (value != null)
			{
				SetValue(BallModelProperty, (object)value);
			}
		}
	}

	public BallView()
	{
		InitializeComponent();
	}

	private void reloadBallView()
	{
		if (ballControl != null)
		{
			((Layout)mBox).Children.Remove((IView)(object)ballControl);
			ballControl = null;
		}
		switch (SettingOption.Instance.ToolMode)
		{
		case ToolModeEnum.挑码:
			ballControl = (ContentView?)(object)new Ball_TiaoMa_View
			{
				BallModel = BallModel
			};
			break;
		case ToolModeEnum.统计器:
			ballControl = (ContentView?)(object)new Ball_TongJi_View
			{
				BallModel = BallModel
			};
			break;
		case ToolModeEnum.筛选:
			ballControl = (ContentView?)(object)new Ball_SaiXuan_View
			{
				BallModel = BallModel
			};
			break;
		}
		if (ballControl != null)
		{
			((Layout)mBox).Children.Add((IView)(object)ballControl);
		}
	}

	private void me_Loaded(object sender, EventArgs e)
	{
		reloadBallView();
		((ObservableObject)SettingOption.Instance).PropertyChanged += Instance_PropertyChanged;
	}

	private void Instance_PropertyChanged(object? sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "ToolMode")
		{
			reloadBallView();
		}
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("me")]
	[MemberNotNull("mBox")]
	private void InitializeComponent()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected Obj, but got Unknown
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Expected Obj, but got Unknown
		//IL_00de: Expected Obj, but got Unknown
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Expected Obj, but got Unknown
		ReferenceExtension val = new ReferenceExtension();
		Grid val2 = new Grid();
		BallView ballView;
		NameScope val3 = (NameScope)(((object)NameScope.GetNameScope((BindableObject)(object)(ballView = this))) ?? ((object)new NameScope()));
		NameScope.SetNameScope((BindableObject)(object)ballView, (INameScope)(object)val3);
		((INameScope)val3).RegisterName("me", (object)ballView);
		if (((Element)ballView).StyleId == null)
		{
			((Element)ballView).StyleId = "me";
		}
		((Element)val2).transientNamescope = (INameScope)(object)val3;
		((INameScope)val3).RegisterName("mBox", (object)val2);
		if (((Element)val2).StyleId == null)
		{
			((Element)val2).StyleId = "mBox";
		}
		me = (ContentView)(object)ballView;
		mBox = val2;
		((VisualElement)ballView).Loaded += ballView.me_Loaded;
		val.Name = "me";
		XamlServiceProvider val4 = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 2];
		array[0] = val2;
		array[1] = ballView;
		SimpleValueTargetProvider val5 = new SimpleValueTargetProvider(array, (object)BindableObject.BindingContextProperty, (INameScope[])(object)new NameScope[3] { val3, val3, val3 }, (object)ballView);
		object obj = (object)val5;
		val4.Add(typeFromHandle, (object)val5);
		val4.Add(typeof(IReferenceProvider), obj);
		val4.Add(typeof(IRootObjectProvider), obj);
		object obj2 = ((IMarkupExtension)val).ProvideValue((IServiceProvider)val4);
		((BindableObject)val2).SetValue(BindableObject.BindingContextProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? obj2 : obj2);
		((BindableObject)ballView).SetValue(ContentView.ContentProperty, (object)val2);
	}
}
