using System;
using System.Linq;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using QFApp.Services.HeCai.mvcs.model.enums.tm_tool;

namespace QFApp.Services.HeCai.mvcs.model.tm_tool;

public class TmToolSetting
{
	private static TmToolSetting? instance;

	public static CategoryLayoutItem HeadCategoryLayoutItem = new CategoryLayoutItem
	{
		MaxColumns = 5,
		Column = 0,
		Categorys = MyGlobalData.Instance.HeadCategoryList
	};

	public static CategoryLayoutItem HeadSingleOrDoubleCategoryLayoutItem = new CategoryLayoutItem
	{
		MaxColumns = 5,
		Column = 0,
		Categorys = MyGlobalData.Instance.HeadSingleOrDoubleCategoryList
	};

	public static CategoryLayoutItem DoorCategoryLayoutItem = new CategoryLayoutItem
	{
		MaxColumns = 5,
		Column = 0,
		Categorys = MyGlobalData.Instance.DoorCategoryList
	};

	public static CategoryLayoutItem PartCategoryLayoutItem = new CategoryLayoutItem
	{
		MaxColumns = 7,
		Column = 0,
		Categorys = MyGlobalData.Instance.PartCategoryList
	};

	public static TmToolSetting Instance
	{
		get
		{
			if (instance == null)
			{
				instance = new TmToolSetting();
			}
			return instance;
		}
	}

	public CategoryLayoutGroupItem[] CategoryLayoutGroupItems { get; }

	private CategoryLayoutGroupItem[] _CategoryLayoutGroupItemsForTongJi { get; }

	public CategoryLayoutGroupItem[] CategoryLayoutGroupItemsForTongJi { get; set; }

	public void ResetForNumMode(ToolNumModeEnum mode)
	{
		MyGlobalData.Instance.ResetMergeCategoryList(SettingOption.Instance.NumMode);
		MyGlobalData.Instance.ResetHeadCategoryList(SettingOption.Instance.NumMode);
		MyGlobalData.Instance.ResetHeadSingleOrDoubleCategoryList(SettingOption.Instance.NumMode);
		switch (mode)
		{
		case ToolNumModeEnum._49码:
			HeadCategoryLayoutItem.MaxColumns = 5;
			HeadSingleOrDoubleCategoryLayoutItem.MaxColumns = 5;
			DoorCategoryLayoutItem.Show = true;
			PartCategoryLayoutItem.Show = true;
			break;
		case ToolNumModeEnum._61码:
			HeadCategoryLayoutItem.MaxColumns = 7;
			HeadSingleOrDoubleCategoryLayoutItem.MaxColumns = 7;
			DoorCategoryLayoutItem.Show = false;
			PartCategoryLayoutItem.Show = false;
			break;
		}
		bool selected = false;
		if (SettingOption.Instance.ToolMode == ToolModeEnum.挑码)
		{
			selected = true;
		}
		for (int i = 0; i < Instance.CategoryLayoutGroupItemsForTongJi.Length; i++)
		{
			CategoryLayoutItem[] categorySelectedInfos = Instance.CategoryLayoutGroupItemsForTongJi[i].CategorySelectedInfos;
			for (int j = 0; j < categorySelectedInfos.Length; j++)
			{
				foreach (CategorySelectedInfo category in categorySelectedInfos[j].Categorys)
				{
					category.Selected = selected;
				}
			}
		}
	}

	public TmToolSetting()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected Obj, but got Unknown
		//IL_002c: Expected Obj, but got Unknown
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected Obj, but got Unknown
		//IL_0042: Expected Obj, but got Unknown
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected Obj, but got Unknown
		//IL_0058: Expected Obj, but got Unknown
		//IL_005d: Expected Obj, but got Unknown
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Expected Obj, but got Unknown
		//IL_0101: Expected Obj, but got Unknown
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Expected Obj, but got Unknown
		//IL_0117: Expected Obj, but got Unknown
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Expected Obj, but got Unknown
		//IL_012d: Expected Obj, but got Unknown
		//IL_0132: Expected Obj, but got Unknown
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Expected Obj, but got Unknown
		//IL_01e0: Expected Obj, but got Unknown
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Expected Obj, but got Unknown
		//IL_0200: Expected Obj, but got Unknown
		//IL_0205: Expected Obj, but got Unknown
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Expected Obj, but got Unknown
		//IL_0283: Expected Obj, but got Unknown
		//IL_0288: Expected Obj, but got Unknown
		//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e0: Expected Obj, but got Unknown
		//IL_02e0: Expected Obj, but got Unknown
		//IL_02e5: Expected Obj, but got Unknown
		//IL_0304: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_030a: Unknown result type (might be due to invalid IL or missing references)
		//IL_030f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0310: Unknown result type (might be due to invalid IL or missing references)
		//IL_031f: Expected Obj, but got Unknown
		//IL_031f: Expected Obj, but got Unknown
		//IL_0324: Expected Obj, but got Unknown
		//IL_0361: Unknown result type (might be due to invalid IL or missing references)
		//IL_0366: Unknown result type (might be due to invalid IL or missing references)
		//IL_0367: Unknown result type (might be due to invalid IL or missing references)
		//IL_036c: Unknown result type (might be due to invalid IL or missing references)
		//IL_036d: Unknown result type (might be due to invalid IL or missing references)
		//IL_037c: Expected Obj, but got Unknown
		//IL_037c: Expected Obj, but got Unknown
		//IL_0381: Expected Obj, but got Unknown
		//IL_03be: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d9: Expected Obj, but got Unknown
		//IL_03d9: Expected Obj, but got Unknown
		//IL_03de: Expected Obj, but got Unknown
		//IL_03fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0402: Unknown result type (might be due to invalid IL or missing references)
		//IL_0403: Unknown result type (might be due to invalid IL or missing references)
		//IL_0408: Unknown result type (might be due to invalid IL or missing references)
		//IL_0409: Unknown result type (might be due to invalid IL or missing references)
		//IL_0418: Expected Obj, but got Unknown
		//IL_0418: Expected Obj, but got Unknown
		//IL_041d: Expected Obj, but got Unknown
		//IL_045b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0460: Unknown result type (might be due to invalid IL or missing references)
		//IL_0461: Unknown result type (might be due to invalid IL or missing references)
		//IL_0466: Unknown result type (might be due to invalid IL or missing references)
		//IL_0467: Unknown result type (might be due to invalid IL or missing references)
		//IL_0476: Expected Obj, but got Unknown
		//IL_0476: Expected Obj, but got Unknown
		//IL_047b: Expected Obj, but got Unknown
		//IL_049b: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b6: Expected Obj, but got Unknown
		//IL_04b6: Expected Obj, but got Unknown
		//IL_04bb: Expected Obj, but got Unknown
		//IL_04db: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f6: Expected Obj, but got Unknown
		//IL_04f6: Expected Obj, but got Unknown
		//IL_04fb: Expected Obj, but got Unknown
		//IL_0544: Unknown result type (might be due to invalid IL or missing references)
		//IL_0549: Unknown result type (might be due to invalid IL or missing references)
		//IL_054a: Unknown result type (might be due to invalid IL or missing references)
		//IL_054f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0550: Unknown result type (might be due to invalid IL or missing references)
		//IL_055f: Expected Obj, but got Unknown
		//IL_055f: Expected Obj, but got Unknown
		//IL_0564: Expected Obj, but got Unknown
		CategoryLayoutGroupItem[] array = new CategoryLayoutGroupItem[12];
		CategoryLayoutGroupItem categoryLayoutGroupItem = new CategoryLayoutGroupItem();
		CategoryLayoutGroupItem categoryLayoutGroupItem2 = categoryLayoutGroupItem;
		ColumnDefinitionCollection val = new ColumnDefinitionCollection();
		((DefinitionCollection<ColumnDefinition>)val).Add(new ColumnDefinition
		{
			Width = GridLength.Star
		});
		((DefinitionCollection<ColumnDefinition>)val).Add(new ColumnDefinition
		{
			Width = GridLength.Star
		});
		((DefinitionCollection<ColumnDefinition>)val).Add(new ColumnDefinition
		{
			Width = GridLength.Star
		});
		categoryLayoutGroupItem2.ColumnDefinitions = val;
		categoryLayoutGroupItem.CategorySelectedInfos = new CategoryLayoutItem[3]
		{
			new CategoryLayoutItem
			{
				MaxColumns = 2,
				Column = 0,
				Categorys = MyGlobalData.Instance.BigOrLowCategoryList
			},
			new CategoryLayoutItem
			{
				MaxColumns = 2,
				Column = 1,
				Categorys = MyGlobalData.Instance.PoultryOrBeastCategoryList
			},
			new CategoryLayoutItem
			{
				MaxColumns = 2,
				Column = 2,
				Categorys = MyGlobalData.Instance.BigOrLowTailCategoryList
			}
		};
		array[0] = categoryLayoutGroupItem;
		categoryLayoutGroupItem = new CategoryLayoutGroupItem();
		CategoryLayoutGroupItem categoryLayoutGroupItem3 = categoryLayoutGroupItem;
		ColumnDefinitionCollection val2 = new ColumnDefinitionCollection();
		((DefinitionCollection<ColumnDefinition>)val2).Add(new ColumnDefinition
		{
			Width = GridLength.Star
		});
		((DefinitionCollection<ColumnDefinition>)val2).Add(new ColumnDefinition
		{
			Width = GridLength.Star
		});
		((DefinitionCollection<ColumnDefinition>)val2).Add(new ColumnDefinition
		{
			Width = GridLength.Star
		});
		categoryLayoutGroupItem3.ColumnDefinitions = val2;
		categoryLayoutGroupItem.CategorySelectedInfos = new CategoryLayoutItem[3]
		{
			new CategoryLayoutItem
			{
				MaxColumns = 2,
				Column = 0,
				Categorys = MyGlobalData.Instance.MergeBigOrLowCategoryList
			},
			new CategoryLayoutItem
			{
				MaxColumns = 2,
				Column = 1,
				Categorys = MyGlobalData.Instance.MergeSingleOrDoubleCategoryList
			},
			new CategoryLayoutItem
			{
				MaxColumns = 2,
				Column = 2,
				Categorys = MyGlobalData.Instance.SingleOrDoubleCategoryList
			}
		};
		array[1] = categoryLayoutGroupItem;
		categoryLayoutGroupItem = new CategoryLayoutGroupItem();
		CategoryLayoutGroupItem categoryLayoutGroupItem4 = categoryLayoutGroupItem;
		ColumnDefinitionCollection val3 = new ColumnDefinitionCollection();
		((DefinitionCollection<ColumnDefinition>)val3).Add(new ColumnDefinition
		{
			Width = new GridLength(6.0, (GridUnitType)1)
		});
		((DefinitionCollection<ColumnDefinition>)val3).Add(new ColumnDefinition
		{
			Width = new GridLength(4.0, (GridUnitType)1)
		});
		categoryLayoutGroupItem4.ColumnDefinitions = val3;
		categoryLayoutGroupItem.CategorySelectedInfos = new CategoryLayoutItem[2]
		{
			new CategoryLayoutItem
			{
				MaxColumns = 4,
				Column = 0,
				Categorys = MyGlobalData.Instance.HalfSingleOrDoubleCategoryList
			},
			new CategoryLayoutItem
			{
				MaxColumns = 3,
				Column = 1,
				Categorys = MyGlobalData.Instance.RgbCategoryList
			}
		};
		array[2] = categoryLayoutGroupItem;
		categoryLayoutGroupItem = new CategoryLayoutGroupItem();
		CategoryLayoutGroupItem categoryLayoutGroupItem5 = categoryLayoutGroupItem;
		ColumnDefinitionCollection val4 = new ColumnDefinitionCollection();
		((DefinitionCollection<ColumnDefinition>)val4).Add(new ColumnDefinition
		{
			Width = GridLength.Star
		});
		categoryLayoutGroupItem5.ColumnDefinitions = val4;
		categoryLayoutGroupItem.CategorySelectedInfos = new CategoryLayoutItem[1]
		{
			new CategoryLayoutItem
			{
				MaxColumns = 6,
				Column = 0,
				Categorys = MyGlobalData.Instance.HalfRgbCategoryList
			}
		};
		array[3] = categoryLayoutGroupItem;
		categoryLayoutGroupItem = new CategoryLayoutGroupItem();
		CategoryLayoutGroupItem categoryLayoutGroupItem6 = categoryLayoutGroupItem;
		ColumnDefinitionCollection val5 = new ColumnDefinitionCollection();
		((DefinitionCollection<ColumnDefinition>)val5).Add(new ColumnDefinition
		{
			Width = GridLength.Star
		});
		categoryLayoutGroupItem6.ColumnDefinitions = val5;
		categoryLayoutGroupItem.CategorySelectedInfos = new CategoryLayoutItem[1] { HeadCategoryLayoutItem };
		array[4] = categoryLayoutGroupItem;
		categoryLayoutGroupItem = new CategoryLayoutGroupItem();
		CategoryLayoutGroupItem categoryLayoutGroupItem7 = categoryLayoutGroupItem;
		ColumnDefinitionCollection val6 = new ColumnDefinitionCollection();
		((DefinitionCollection<ColumnDefinition>)val6).Add(new ColumnDefinition
		{
			Width = GridLength.Star
		});
		categoryLayoutGroupItem7.ColumnDefinitions = val6;
		categoryLayoutGroupItem.CategorySelectedInfos = new CategoryLayoutItem[1]
		{
			new CategoryLayoutItem
			{
				MaxColumns = 5,
				Column = 0,
				Categorys = MyGlobalData.Instance.FiveElementCategoryList
			}
		};
		array[5] = categoryLayoutGroupItem;
		categoryLayoutGroupItem = new CategoryLayoutGroupItem();
		CategoryLayoutGroupItem categoryLayoutGroupItem8 = categoryLayoutGroupItem;
		ColumnDefinitionCollection val7 = new ColumnDefinitionCollection();
		((DefinitionCollection<ColumnDefinition>)val7).Add(new ColumnDefinition
		{
			Width = GridLength.Star
		});
		categoryLayoutGroupItem8.ColumnDefinitions = val7;
		categoryLayoutGroupItem.CategorySelectedInfos = new CategoryLayoutItem[1]
		{
			new CategoryLayoutItem
			{
				MaxColumns = 5,
				Column = 0,
				Categorys = MyGlobalData.Instance.TailCategoryList
			}
		};
		array[6] = categoryLayoutGroupItem;
		categoryLayoutGroupItem = new CategoryLayoutGroupItem();
		CategoryLayoutGroupItem categoryLayoutGroupItem9 = categoryLayoutGroupItem;
		ColumnDefinitionCollection val8 = new ColumnDefinitionCollection();
		((DefinitionCollection<ColumnDefinition>)val8).Add(new ColumnDefinition
		{
			Width = GridLength.Star
		});
		categoryLayoutGroupItem9.ColumnDefinitions = val8;
		categoryLayoutGroupItem.CategorySelectedInfos = new CategoryLayoutItem[1] { HeadSingleOrDoubleCategoryLayoutItem };
		array[7] = categoryLayoutGroupItem;
		categoryLayoutGroupItem = new CategoryLayoutGroupItem();
		CategoryLayoutGroupItem categoryLayoutGroupItem10 = categoryLayoutGroupItem;
		ColumnDefinitionCollection val9 = new ColumnDefinitionCollection();
		((DefinitionCollection<ColumnDefinition>)val9).Add(new ColumnDefinition
		{
			Width = GridLength.Star
		});
		categoryLayoutGroupItem10.ColumnDefinitions = val9;
		categoryLayoutGroupItem.CategorySelectedInfos = new CategoryLayoutItem[1]
		{
			new CategoryLayoutItem
			{
				MaxColumns = 5,
				Column = 0,
				Categorys = MyGlobalData.Instance.MergeTailCategoryList
			}
		};
		array[8] = categoryLayoutGroupItem;
		categoryLayoutGroupItem = new CategoryLayoutGroupItem();
		CategoryLayoutGroupItem categoryLayoutGroupItem11 = categoryLayoutGroupItem;
		ColumnDefinitionCollection val10 = new ColumnDefinitionCollection();
		((DefinitionCollection<ColumnDefinition>)val10).Add(new ColumnDefinition
		{
			Width = GridLength.Star
		});
		categoryLayoutGroupItem11.ColumnDefinitions = val10;
		categoryLayoutGroupItem.CategorySelectedInfos = new CategoryLayoutItem[1] { PartCategoryLayoutItem };
		array[9] = categoryLayoutGroupItem;
		categoryLayoutGroupItem = new CategoryLayoutGroupItem();
		CategoryLayoutGroupItem categoryLayoutGroupItem12 = categoryLayoutGroupItem;
		ColumnDefinitionCollection val11 = new ColumnDefinitionCollection();
		((DefinitionCollection<ColumnDefinition>)val11).Add(new ColumnDefinition
		{
			Width = GridLength.Star
		});
		categoryLayoutGroupItem12.ColumnDefinitions = val11;
		categoryLayoutGroupItem.CategorySelectedInfos = new CategoryLayoutItem[1] { DoorCategoryLayoutItem };
		array[10] = categoryLayoutGroupItem;
		categoryLayoutGroupItem = new CategoryLayoutGroupItem();
		CategoryLayoutGroupItem categoryLayoutGroupItem13 = categoryLayoutGroupItem;
		ColumnDefinitionCollection val12 = new ColumnDefinitionCollection();
		((DefinitionCollection<ColumnDefinition>)val12).Add(new ColumnDefinition
		{
			Width = GridLength.Star
		});
		categoryLayoutGroupItem13.ColumnDefinitions = val12;
		categoryLayoutGroupItem.CategorySelectedInfos = new CategoryLayoutItem[1]
		{
			new CategoryLayoutItem
			{
				MaxColumns = 7,
				Column = 0,
				Categorys = MyGlobalData.Instance.MergeCategoryList
			}
		};
		array[11] = categoryLayoutGroupItem;
		CategoryLayoutGroupItems = array;
		CategoryLayoutGroupItem[] array2 = new CategoryLayoutGroupItem[1];
		categoryLayoutGroupItem = new CategoryLayoutGroupItem();
		CategoryLayoutGroupItem categoryLayoutGroupItem14 = categoryLayoutGroupItem;
		ColumnDefinitionCollection val13 = new ColumnDefinitionCollection();
		((DefinitionCollection<ColumnDefinition>)val13).Add(new ColumnDefinition
		{
			Width = GridLength.Star
		});
		categoryLayoutGroupItem14.ColumnDefinitions = val13;
		categoryLayoutGroupItem.CategorySelectedInfos = new CategoryLayoutItem[1]
		{
			new CategoryLayoutItem
			{
				MaxColumns = 6,
				Column = 0,
				Categorys = MyGlobalData.Instance.ZodiacCategoryListForTongji
			}
		};
		array2[0] = categoryLayoutGroupItem;
		_CategoryLayoutGroupItemsForTongJi = array2;
		CategoryLayoutGroupItemsForTongJi = Array.Empty<CategoryLayoutGroupItem>();
		CategoryLayoutGroupItemsForTongJi = _CategoryLayoutGroupItemsForTongJi.Concat(CategoryLayoutGroupItems).ToArray();
	}
}
