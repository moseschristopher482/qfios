using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Xml;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;
using Microsoft.Maui.Graphics;

namespace QFApp.Services.HeCai.mvcs.view.pages;

[XamlFilePath("mvcs\\view\\pages\\WebViewPage.xaml")]
public class WebViewPage : ContentPage, IQueryAttributable
{
	public static readonly BindableProperty WebUrlProperty = BindableProperty.Create("WebUrl", typeof(string), typeof(WebViewPage), (object)string.Empty, (BindingMode)1);

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ContentPage me;

	public string WebUrl
	{
		get
		{
			return (string)GetValue(WebUrlProperty);
		}
		set
		{
			SetValue(WebUrlProperty, (object)value);
		}
	}

	public WebViewPage()
	{
		InitializeComponent();
	}

	public void ApplyQueryAttributes(IDictionary<string, object> query)
	{
		if (query.ContainsKey("title"))
		{
			Title = query["title"].ToString();
		}
		if (query.ContainsKey("web_url"))
		{
			WebUrl = query["web_url"].ToString();
		}
		query.Clear();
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
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Expected Obj, but got Unknown
		//IL_011c: Expected Obj, but got Unknown
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Expected Obj, but got Unknown
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Expected Obj, but got Unknown
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Expected Obj, but got Unknown
		//IL_01ae: Expected Obj, but got Unknown
		ReferenceExtension val = new ReferenceExtension();
		BindingExtension val2 = new BindingExtension();
		WebView val3 = new WebView();
		Grid val4 = new Grid();
		WebViewPage webViewPage;
		NameScope val5 = (NameScope)(((object)NameScope.GetNameScope((BindableObject)(object)(webViewPage = this))) ?? ((object)new NameScope()));
		NameScope.SetNameScope((BindableObject)(object)webViewPage, (INameScope)(object)val5);
		((INameScope)val5).RegisterName("me", (object)webViewPage);
		if (((Element)webViewPage).StyleId == null)
		{
			((Element)webViewPage).StyleId = "me";
		}
		((Element)val4).transientNamescope = (INameScope)(object)val5;
		((Element)val3).transientNamescope = (INameScope)(object)val5;
		me = (ContentPage)(object)webViewPage;
		((BindableObject)webViewPage).SetValue(Shell.TitleColorProperty, (object)Colors.Black);
		((BindableObject)webViewPage).SetValue(Shell.BackgroundColorProperty, (object)Colors.WhiteSmoke);
		((BindableObject)webViewPage).SetValue(Shell.ForegroundColorProperty, (object)Colors.Black);
		val.Name = "me";
		XamlServiceProvider val6 = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 4];
		array[0] = val2;
		array[1] = val3;
		array[2] = val4;
		array[3] = webViewPage;
		SimpleValueTargetProvider val7 = new SimpleValueTargetProvider(array, (object)typeof(BindingExtension).GetRuntimeProperty("Source"), (INameScope[])(object)new NameScope[5] { val5, val5, val5, val5, val5 }, (object)webViewPage);
		object obj = (object)val7;
		val6.Add(typeFromHandle, (object)val7);
		val6.Add(typeof(IReferenceProvider), obj);
		val6.Add(typeof(IRootObjectProvider), obj);
		object source = ((IMarkupExtension)val).ProvideValue((IServiceProvider)val6);
		val2.Source = source;
		val2.Path = "WebUrl";
		XamlServiceProvider val8 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val9 = new XmlNamespaceResolver();
		val9.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val9.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val8.Add(typeFromHandle2, (object)new XamlTypeResolver((IXmlNamespaceResolver)val9, typeof(WebViewPage).Assembly));
		BindingBase val10 = ((IMarkupExtension<BindingBase>)(object)val2).ProvideValue((IServiceProvider)val8);
		((BindableObject)val3).SetBinding(WebView.SourceProperty, val10);
		((Layout)val4).Children.Add((IView)(object)val3);
		((BindableObject)webViewPage).SetValue(ContentPage.ContentProperty, (object)val4);
	}
}
