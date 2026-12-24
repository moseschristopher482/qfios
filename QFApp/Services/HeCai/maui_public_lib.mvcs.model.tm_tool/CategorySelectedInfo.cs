using System;
using System.CodeDom.Compiler;
using System.Diagnostics.CodeAnalysis;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.Devices;
using QFApp.Services.HeCai.mvcs.controller.tm_tool;
using QFApp.Services.HeCai.mvcs.model.enums.tm_tool;

namespace QFApp.Services.HeCai.mvcs.model.tm_tool;

public class CategorySelectedInfo : SelectedInfo<CategoryEnum>
{
	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? computeCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand ComputeCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			RelayCommand obj = computeCommand;
			if (obj == null)
			{
				RelayCommand val = new RelayCommand((Action)Compute);
				RelayCommand val2 = val;
				computeCommand = val;
				obj = val2;
			}
			return (IRelayCommand)(object)obj;
		}
	}

	public void Compute()
	{
		switch (SettingOption.Instance.ToolMode)
		{
		case ToolModeEnum.挑码:
			Selected = !Selected;
			break;
		case ToolModeEnum.统计器:
			Selected = true;
			MyGlobalData.Instance.AddValueToInputData(Label + " ");
			SelectedNum++;
			break;
		case ToolModeEnum.筛选:
			Selected = !Selected;
			break;
		}
		if (SettingOption.Instance.EnableHapticFeedback)
		{
			HapticFeedback.Default.Perform((HapticFeedbackType)0);
		}
		TiaoMaModeController.Instance.ComputeBalls();
	}
}
