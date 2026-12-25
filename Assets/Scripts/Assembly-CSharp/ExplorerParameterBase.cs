using System.Collections.Generic;

public static class ExplorerParameterBase
{
	public const int EXPLORER_UNLOCK_LV = 35;

	public const int DROP_TIMBER_COUNT = 1;

	public const float ORDER_SCOOP_RATE = 0f;

	public static List<DropPerItem> ORDER_SCOOP_TYPE_RATE = new List<DropPerItem>
	{
		new DropPerItem(759, ItemList.EXPLORERSCOOP, 1),
		new DropPerItem(184, ItemList.EXPLORERSCOOPGOOD, 1),
		new DropPerItem(57, ItemList.EXPLORERSCOOPBEST, 1),
		new DropPerItem(759, ItemList.EXPLORERSCOOP, 2),
		new DropPerItem(184, ItemList.EXPLORERSCOOPGOOD, 2),
		new DropPerItem(57, ItemList.EXPLORERSCOOPBEST, 2),
		new DropPerItem(759, ItemList.EXPLORERSCOOP, 3),
		new DropPerItem(184, ItemList.EXPLORERSCOOPGOOD, 3),
		new DropPerItem(57, ItemList.EXPLORERSCOOPBEST, 3)
	};

	public static Dictionary<ItemList, int> EXPLORING_TIME = new Dictionary<ItemList, int>
	{
		{
			ItemList.EXPLORERSCOOP,
			3600
		},
		{
			ItemList.EXPLORERSCOOPGOOD,
			7200
		},
		{
			ItemList.EXPLORERSCOOPBEST,
			10800
		}
	};

	public static Dictionary<ItemList, int> EXPLORING_MIN_DELIVERABLES_AT_ONE_TIME = new Dictionary<ItemList, int>
	{
		{
			ItemList.EXPLORERSCOOP,
			6
		},
		{
			ItemList.EXPLORERSCOOPGOOD,
			7
		},
		{
			ItemList.EXPLORERSCOOPBEST,
			8
		}
	};

	public static Dictionary<ItemList, int> EXPLORING_MAX_DELIVERABLES_AT_ONE_TIME = new Dictionary<ItemList, int>
	{
		{
			ItemList.EXPLORERSCOOP,
			6
		},
		{
			ItemList.EXPLORERSCOOPGOOD,
			7
		},
		{
			ItemList.EXPLORERSCOOPBEST,
			8
		}
	};

	public static Dictionary<ItemList, Dictionary<ItemList, int>> MINERAL_POP_RATE = new Dictionary<ItemList, Dictionary<ItemList, int>>
	{
		{
			ItemList.EXPLORERSCOOP,
			new Dictionary<ItemList, int>
			{
				{
					ItemList.EXPLORERSILVER,
					780
				},
				{
					ItemList.EXPLORERGOLD,
					160
				},
				{
					ItemList.EXPLORERDIAMOND,
					60
				}
			}
		},
		{
			ItemList.EXPLORERSCOOPGOOD,
			new Dictionary<ItemList, int>
			{
				{
					ItemList.EXPLORERSILVER,
					500
				},
				{
					ItemList.EXPLORERGOLD,
					400
				},
				{
					ItemList.EXPLORERDIAMOND,
					100
				}
			}
		},
		{
			ItemList.EXPLORERSCOOPBEST,
			new Dictionary<ItemList, int>
			{
				{
					ItemList.EXPLORERSILVER,
					230
				},
				{
					ItemList.EXPLORERGOLD,
					650
				},
				{
					ItemList.EXPLORERDIAMOND,
					120
				}
			}
		}
	};
}
