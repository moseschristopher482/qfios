using System;
using Microsoft.Maui.Controls;

namespace QFApp.Services.HeCai.mvcs.model.tm_tool;

public class CategoryLayoutGroupItem
{
	public ColumnDefinitionCollection ColumnDefinitions { get; set; } = new ColumnDefinitionCollection();

	public CategoryLayoutItem[] CategorySelectedInfos { get; set; } = Array.Empty<CategoryLayoutItem>();

	public CategoryLayoutGroupItem()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
	}
}
