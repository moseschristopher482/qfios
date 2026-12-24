using System;
using System.CodeDom.Compiler;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.Controls;
using QFApp.Services.HeCai.utils;

namespace QFApp.Services.HeCai.mvcs.view.pages.global;

public class PagingPageBase : ContentPage
{
	public static readonly BindableProperty LoadingProperty = BindableProperty.Create("Loading", typeof(bool), typeof(PagingPageBase), (object)false, (BindingMode)1);

	public static readonly BindableProperty MoreLoadingProperty = BindableProperty.Create("MoreLoading", typeof(bool), typeof(PagingPageBase), (object)false, (BindingMode)1);

	protected uint page = 1u;

	protected uint pageSize = 50u;

	protected bool __loading;

	private DateTime lastLoadTime = DateTime.Now.AddMinutes(-1.0);

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? refreshCommand;

	public bool Loading
	{
		get
		{
			return (bool)GetValue(LoadingProperty);
		}
		set
		{
			SetValue(LoadingProperty, (object)value);
		}
	}

	public bool MoreLoading
	{
		get
		{
			return (bool)GetValue(MoreLoadingProperty);
		}
		set
		{
			SetValue(MoreLoadingProperty, (object)value);
		}
	}

	public ICommand RemainingItemsThresholdReachedCommand
	{
		get
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected Obj, but got Unknown
			return (ICommand)new Command((Action)(() =>
			{
				if (!__loading)
				{
					reload(needLoading: false);
				}
			}));
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand RefreshCommand
	{
		get
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Expected Obj, but got Unknown
			//IL_0024: Expected Obj, but got Unknown
			RelayCommand obj = refreshCommand;
			if (obj == null)
			{
				RelayCommand val = new RelayCommand((Action)Refresh);
				RelayCommand val2 = val;
				refreshCommand = val;
				obj = val2;
			}
			return (IRelayCommand)(object)obj;
		}
	}

	protected virtual void beforeReload()
	{
	}

	protected virtual void Refresh()
	{
		page = 1u;
		reload();
	}

	protected virtual void me_Loaded(object sender, EventArgs e)
	{
	}

	protected virtual Task GetPageListFromService()
	{
		return Task.CompletedTask;
	}

	protected void reload(bool needLoading = true, bool needDur = false)
	{
		DateTime now = DateTime.Now;
		if ((now - lastLoadTime).TotalMilliseconds < 500.0 || __loading)
		{
			return;
		}
		lastLoadTime = now;
		__loading = true;
		beforeReload();
		if (needLoading)
		{
			Loading = true;
		}
		MoreLoading = true;
		Task.Run(async () =>
		{
			await GetPageListFromService();
			__loading = false;
			MainThreadStaticClass.InvokeOnMainThread(() =>
			{
				Loading = false;
				MoreLoading = false;
			});
		});
	}

	protected void CollectionView_RemainingItemsThresholdReached(object sender, EventArgs e)
	{
		RemainingItemsThresholdReachedCommand.Execute(null);
	}
}
