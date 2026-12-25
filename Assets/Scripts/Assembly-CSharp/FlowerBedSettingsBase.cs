using System;
using System.Collections.Generic;

public static class FlowerBedSettingsBase
{
	[Serializable]
	public enum RANK
	{
		NONE = -1,
		NORMAL = 0,
		HIGH_NORMAL = 1,
		RARE = 2
	}

	[Serializable]
	public enum VARIETY
	{
		NONE = -1,
		FLORIST_ROSE = 0,
		FLORIST_TULIP = 1,
		FLORIST_PANSY = 2,
		FLORIST_VIOLET = 3,
		FLORIST_SWEETPEA = 4,
		FLORIST_NARCISSUS = 5
	}

	public class GoodsMaterial
	{
		public VARIETY Variety { get; set; }

		public int Count { get; set; }
	}

	public class FlowerMaterial
	{
		public VARIETY Variety { get; set; }

		public RANK Rank { get; set; }

		public ItemList Seed { get; set; }

		public FlowerMaterial(VARIETY v, RANK r, ItemList seed)
		{
			Variety = v;
			Rank = r;
			Seed = seed;
		}
	}

	public const int FLOWERBED_UNLOCK_LV = 25;

	public const int ORDER_UNLOCK_MIN_LEVEL = 25;

	public const int ORDER_UNLOCK_MAX_LEVEL = 31;

	public const int ORDER_MAX_CAT_COUNT = 1;

	public const float ORDER_RATE = 0.1f;

	public const float ORDER_SEED_RATE = 0.05f;

	public const int BIG_MOLE_SEED_RATIO = 10;

	public const int BIG_MOLE_MAX_COUNT = 1;

	public const int BIG_CRAB_SEED_RATIO = 10;

	public const int BIG_CRAB_MAX_COUNT = 1;

	public static List<DropPerItem> ORDER_SEED_TYPE_RATE = new List<DropPerItem>
	{
		new DropPerItem(759, ItemList.FLORISTSEEDSPRINGNORMAL, 1),
		new DropPerItem(184, ItemList.FLORISTSEEDSPRINGGOOD, 1),
		new DropPerItem(57, ItemList.FLORISTSEEDSPRINGBEST, 1),
		new DropPerItem(759, ItemList.FLORISTSEEDSPRINGNORMAL, 2),
		new DropPerItem(184, ItemList.FLORISTSEEDSPRINGGOOD, 2),
		new DropPerItem(57, ItemList.FLORISTSEEDSPRINGBEST, 2),
		new DropPerItem(759, ItemList.FLORISTSEEDSPRINGNORMAL, 3),
		new DropPerItem(184, ItemList.FLORISTSEEDSPRINGGOOD, 3),
		new DropPerItem(57, ItemList.FLORISTSEEDSPRINGBEST, 3)
	};

	public static float NORMAL_MOLE_SEED_RATE = 0.05f;

	public static List<DropPerItem> NORMAL_MOLE_PARAM = new List<DropPerItem>
	{
		new DropPerItem(759, ItemList.FLORISTSEEDSPRINGNORMAL, 1),
		new DropPerItem(184, ItemList.FLORISTSEEDSPRINGGOOD, 1),
		new DropPerItem(57, ItemList.FLORISTSEEDSPRINGBEST, 1)
	};

	public static List<DropPerItem> BIG_MOLE_PARAM = new List<DropPerItem>
	{
		new DropPerItem(759, ItemList.FLORISTSEEDSPRINGNORMAL, 1),
		new DropPerItem(184, ItemList.FLORISTSEEDSPRINGGOOD, 1),
		new DropPerItem(57, ItemList.FLORISTSEEDSPRINGBEST, 1)
	};

	public static float NORMAL_CRAB_SEED_RATE = 0.05f;

	public static List<DropPerItem> NORMAL_CRAB_PARAM = new List<DropPerItem>
	{
		new DropPerItem(759, ItemList.FLORISTSEEDSPRINGNORMAL, 1),
		new DropPerItem(184, ItemList.FLORISTSEEDSPRINGGOOD, 1),
		new DropPerItem(57, ItemList.FLORISTSEEDSPRINGBEST, 1)
	};

	public static List<DropPerItem> BIG_CRAB_PARAM = new List<DropPerItem>
	{
		new DropPerItem(759, ItemList.FLORISTSEEDSPRINGNORMAL, 1),
		new DropPerItem(184, ItemList.FLORISTSEEDSPRINGGOOD, 1),
		new DropPerItem(57, ItemList.FLORISTSEEDSPRINGBEST, 1)
	};

	public static float BUTTERFLY_APPER_RATE = 0.00555f;

	public static List<DropPerItem> NORMAL_BUTTERFLY_PARAM = new List<DropPerItem>
	{
		new DropPerItem(253, ItemList.FLORISTSEEDSPRINGNORMAL, 1),
		new DropPerItem(61, ItemList.FLORISTSEEDSPRINGGOOD, 1),
		new DropPerItem(19, ItemList.FLORISTSEEDSPRINGBEST, 1),
		new DropPerItem(380, ItemList.FLORISTSEEDSPRINGNORMAL, 2),
		new DropPerItem(92, ItemList.FLORISTSEEDSPRINGGOOD, 2),
		new DropPerItem(29, ItemList.FLORISTSEEDSPRINGBEST, 2),
		new DropPerItem(759, ItemList.FLORISTSEEDSPRINGNORMAL, 3),
		new DropPerItem(184, ItemList.FLORISTSEEDSPRINGGOOD, 3),
		new DropPerItem(57, ItemList.FLORISTSEEDSPRINGBEST, 3),
		new DropPerItem(380, ItemList.FLORISTSEEDSPRINGNORMAL, 4),
		new DropPerItem(92, ItemList.FLORISTSEEDSPRINGGOOD, 4),
		new DropPerItem(29, ItemList.FLORISTSEEDSPRINGBEST, 4),
		new DropPerItem(253, ItemList.FLORISTSEEDSPRINGNORMAL, 5),
		new DropPerItem(61, ItemList.FLORISTSEEDSPRINGGOOD, 5),
		new DropPerItem(19, ItemList.FLORISTSEEDSPRINGBEST, 5)
	};

	public static int BUTTERFLY_TERM_OF_MIN = 144;

	public static int BUTTERFLY_APPER_SEED_COUNT = 10;

	public static int MAX_BUTTERFLY_COUNT = 1;

	public static int MAX_BUTTERFLY_COUNT_IN_TERM = 7;

	public static int BUTTERFLY_REAPPER_TIME = 10;

	public static Dictionary<ItemList, Dictionary<ItemList, int>> FLOWER_POP_RATE = new Dictionary<ItemList, Dictionary<ItemList, int>>
	{
		{
			ItemList.FLORISTSEEDSPRINGNORMAL,
			new Dictionary<ItemList, int>
			{
				{
					ItemList.FLORISTROSEBLUE,
					20
				},
				{
					ItemList.FLORISTROSERED,
					60
				},
				{
					ItemList.FLORISTROSEYELLOW,
					60
				},
				{
					ItemList.FLORISTROSEWHITE,
					60
				},
				{
					ItemList.FLORISTROSEPINK,
					60
				},
				{
					ItemList.FLORISTTULIPRED,
					53
				},
				{
					ItemList.FLORISTTULIPPINK,
					53
				},
				{
					ItemList.FLORISTTULIPYELLOW,
					53
				},
				{
					ItemList.FLORISTTULIPORANGE,
					53
				},
				{
					ItemList.FLORISTTULIPWHITE,
					53
				},
				{
					ItemList.FLORISTTULIPPURPLE,
					53
				},
				{
					ItemList.FLORISTPANSYORANGE,
					607
				},
				{
					ItemList.FLORISTPANSYRED,
					607
				},
				{
					ItemList.FLORISTPANSYPURPLE,
					607
				},
				{
					ItemList.FLORISTPANSYYELLOW,
					607
				},
				{
					ItemList.FLORISTPANSYWHITE,
					607
				},
				{
					ItemList.FLORISTVIOLETPURPLE,
					758
				},
				{
					ItemList.FLORISTVIOLETWHITE,
					758
				},
				{
					ItemList.FLORISTVIOLETYELLOW,
					758
				},
				{
					ItemList.FLORISTVIOLETBLUE,
					758
				},
				{
					ItemList.FLORISTSWEETPEARED,
					758
				},
				{
					ItemList.FLORISTSWEETPEAWHITE,
					758
				},
				{
					ItemList.FLORISTSWEETPEAPINK,
					758
				},
				{
					ItemList.FLORISTSWEETPEAPURPLE,
					758
				},
				{
					ItemList.FLORISTNARCISSUSWHITE,
					160
				},
				{
					ItemList.FLORISTNARCISSUSYELLOW,
					160
				}
			}
		},
		{
			ItemList.FLORISTSEEDSPRINGGOOD,
			new Dictionary<ItemList, int>
			{
				{
					ItemList.FLORISTROSEBLUE,
					20
				},
				{
					ItemList.FLORISTROSERED,
					100
				},
				{
					ItemList.FLORISTROSEYELLOW,
					100
				},
				{
					ItemList.FLORISTROSEWHITE,
					100
				},
				{
					ItemList.FLORISTROSEPINK,
					100
				},
				{
					ItemList.FLORISTTULIPRED,
					733
				},
				{
					ItemList.FLORISTTULIPPINK,
					733
				},
				{
					ItemList.FLORISTTULIPYELLOW,
					733
				},
				{
					ItemList.FLORISTTULIPORANGE,
					733
				},
				{
					ItemList.FLORISTTULIPWHITE,
					733
				},
				{
					ItemList.FLORISTTULIPPURPLE,
					733
				},
				{
					ItemList.FLORISTPANSYORANGE,
					52
				},
				{
					ItemList.FLORISTPANSYRED,
					52
				},
				{
					ItemList.FLORISTPANSYPURPLE,
					52
				},
				{
					ItemList.FLORISTPANSYYELLOW,
					52
				},
				{
					ItemList.FLORISTPANSYWHITE,
					52
				},
				{
					ItemList.FLORISTVIOLETPURPLE,
					65
				},
				{
					ItemList.FLORISTVIOLETWHITE,
					65
				},
				{
					ItemList.FLORISTVIOLETYELLOW,
					65
				},
				{
					ItemList.FLORISTVIOLETBLUE,
					65
				},
				{
					ItemList.FLORISTSWEETPEARED,
					65
				},
				{
					ItemList.FLORISTSWEETPEAWHITE,
					65
				},
				{
					ItemList.FLORISTSWEETPEAPINK,
					65
				},
				{
					ItemList.FLORISTSWEETPEAPURPLE,
					65
				},
				{
					ItemList.FLORISTNARCISSUSWHITE,
					2200
				},
				{
					ItemList.FLORISTNARCISSUSYELLOW,
					2200
				}
			}
		},
		{
			ItemList.FLORISTSEEDSPRINGBEST,
			new Dictionary<ItemList, int>
			{
				{
					ItemList.FLORISTROSEBLUE,
					300
				},
				{
					ItemList.FLORISTROSERED,
					2300
				},
				{
					ItemList.FLORISTROSEYELLOW,
					2300
				},
				{
					ItemList.FLORISTROSEWHITE,
					2300
				},
				{
					ItemList.FLORISTROSEPINK,
					2300
				},
				{
					ItemList.FLORISTTULIPRED,
					20
				},
				{
					ItemList.FLORISTTULIPPINK,
					20
				},
				{
					ItemList.FLORISTTULIPYELLOW,
					20
				},
				{
					ItemList.FLORISTTULIPORANGE,
					20
				},
				{
					ItemList.FLORISTTULIPWHITE,
					20
				},
				{
					ItemList.FLORISTTULIPPURPLE,
					20
				},
				{
					ItemList.FLORISTPANSYORANGE,
					17
				},
				{
					ItemList.FLORISTPANSYRED,
					17
				},
				{
					ItemList.FLORISTPANSYPURPLE,
					17
				},
				{
					ItemList.FLORISTPANSYYELLOW,
					17
				},
				{
					ItemList.FLORISTPANSYWHITE,
					17
				},
				{
					ItemList.FLORISTVIOLETPURPLE,
					22
				},
				{
					ItemList.FLORISTVIOLETWHITE,
					22
				},
				{
					ItemList.FLORISTVIOLETYELLOW,
					22
				},
				{
					ItemList.FLORISTVIOLETBLUE,
					22
				},
				{
					ItemList.FLORISTSWEETPEARED,
					22
				},
				{
					ItemList.FLORISTSWEETPEAWHITE,
					22
				},
				{
					ItemList.FLORISTSWEETPEAPINK,
					22
				},
				{
					ItemList.FLORISTSWEETPEAPURPLE,
					22
				},
				{
					ItemList.FLORISTNARCISSUSWHITE,
					60
				},
				{
					ItemList.FLORISTNARCISSUSYELLOW,
					60
				}
			}
		}
	};

	public static Dictionary<ItemList, FlowerMaterial> FLOWER_MATERIAL = new Dictionary<ItemList, FlowerMaterial>
	{
		{
			ItemList.FLORISTROSEBLUE,
			new FlowerMaterial(VARIETY.FLORIST_ROSE, RANK.RARE, ItemList.FLORISTSEEDSPRINGBEST)
		},
		{
			ItemList.FLORISTROSERED,
			new FlowerMaterial(VARIETY.FLORIST_ROSE, RANK.RARE, ItemList.FLORISTSEEDSPRINGBEST)
		},
		{
			ItemList.FLORISTROSEYELLOW,
			new FlowerMaterial(VARIETY.FLORIST_ROSE, RANK.RARE, ItemList.FLORISTSEEDSPRINGBEST)
		},
		{
			ItemList.FLORISTROSEWHITE,
			new FlowerMaterial(VARIETY.FLORIST_ROSE, RANK.RARE, ItemList.FLORISTSEEDSPRINGBEST)
		},
		{
			ItemList.FLORISTROSEPINK,
			new FlowerMaterial(VARIETY.FLORIST_ROSE, RANK.RARE, ItemList.FLORISTSEEDSPRINGBEST)
		},
		{
			ItemList.FLORISTTULIPRED,
			new FlowerMaterial(VARIETY.FLORIST_TULIP, RANK.HIGH_NORMAL, ItemList.FLORISTSEEDSPRINGGOOD)
		},
		{
			ItemList.FLORISTTULIPPINK,
			new FlowerMaterial(VARIETY.FLORIST_TULIP, RANK.HIGH_NORMAL, ItemList.FLORISTSEEDSPRINGGOOD)
		},
		{
			ItemList.FLORISTTULIPYELLOW,
			new FlowerMaterial(VARIETY.FLORIST_TULIP, RANK.HIGH_NORMAL, ItemList.FLORISTSEEDSPRINGGOOD)
		},
		{
			ItemList.FLORISTTULIPORANGE,
			new FlowerMaterial(VARIETY.FLORIST_TULIP, RANK.HIGH_NORMAL, ItemList.FLORISTSEEDSPRINGGOOD)
		},
		{
			ItemList.FLORISTTULIPWHITE,
			new FlowerMaterial(VARIETY.FLORIST_TULIP, RANK.HIGH_NORMAL, ItemList.FLORISTSEEDSPRINGGOOD)
		},
		{
			ItemList.FLORISTTULIPPURPLE,
			new FlowerMaterial(VARIETY.FLORIST_TULIP, RANK.HIGH_NORMAL, ItemList.FLORISTSEEDSPRINGGOOD)
		},
		{
			ItemList.FLORISTPANSYORANGE,
			new FlowerMaterial(VARIETY.FLORIST_PANSY, RANK.NORMAL, ItemList.FLORISTSEEDSPRINGNORMAL)
		},
		{
			ItemList.FLORISTPANSYRED,
			new FlowerMaterial(VARIETY.FLORIST_PANSY, RANK.NORMAL, ItemList.FLORISTSEEDSPRINGNORMAL)
		},
		{
			ItemList.FLORISTPANSYPURPLE,
			new FlowerMaterial(VARIETY.FLORIST_PANSY, RANK.NORMAL, ItemList.FLORISTSEEDSPRINGNORMAL)
		},
		{
			ItemList.FLORISTPANSYYELLOW,
			new FlowerMaterial(VARIETY.FLORIST_PANSY, RANK.NORMAL, ItemList.FLORISTSEEDSPRINGNORMAL)
		},
		{
			ItemList.FLORISTPANSYWHITE,
			new FlowerMaterial(VARIETY.FLORIST_PANSY, RANK.NORMAL, ItemList.FLORISTSEEDSPRINGNORMAL)
		},
		{
			ItemList.FLORISTVIOLETPURPLE,
			new FlowerMaterial(VARIETY.FLORIST_VIOLET, RANK.NORMAL, ItemList.FLORISTSEEDSPRINGNORMAL)
		},
		{
			ItemList.FLORISTVIOLETWHITE,
			new FlowerMaterial(VARIETY.FLORIST_VIOLET, RANK.NORMAL, ItemList.FLORISTSEEDSPRINGNORMAL)
		},
		{
			ItemList.FLORISTVIOLETYELLOW,
			new FlowerMaterial(VARIETY.FLORIST_VIOLET, RANK.NORMAL, ItemList.FLORISTSEEDSPRINGNORMAL)
		},
		{
			ItemList.FLORISTVIOLETBLUE,
			new FlowerMaterial(VARIETY.FLORIST_VIOLET, RANK.NORMAL, ItemList.FLORISTSEEDSPRINGNORMAL)
		},
		{
			ItemList.FLORISTSWEETPEARED,
			new FlowerMaterial(VARIETY.FLORIST_SWEETPEA, RANK.NORMAL, ItemList.FLORISTSEEDSPRINGNORMAL)
		},
		{
			ItemList.FLORISTSWEETPEAWHITE,
			new FlowerMaterial(VARIETY.FLORIST_SWEETPEA, RANK.NORMAL, ItemList.FLORISTSEEDSPRINGNORMAL)
		},
		{
			ItemList.FLORISTSWEETPEAPINK,
			new FlowerMaterial(VARIETY.FLORIST_SWEETPEA, RANK.NORMAL, ItemList.FLORISTSEEDSPRINGNORMAL)
		},
		{
			ItemList.FLORISTSWEETPEAPURPLE,
			new FlowerMaterial(VARIETY.FLORIST_SWEETPEA, RANK.NORMAL, ItemList.FLORISTSEEDSPRINGNORMAL)
		},
		{
			ItemList.FLORISTNARCISSUSWHITE,
			new FlowerMaterial(VARIETY.FLORIST_NARCISSUS, RANK.HIGH_NORMAL, ItemList.FLORISTSEEDSPRINGGOOD)
		},
		{
			ItemList.FLORISTNARCISSUSYELLOW,
			new FlowerMaterial(VARIETY.FLORIST_NARCISSUS, RANK.HIGH_NORMAL, ItemList.FLORISTSEEDSPRINGGOOD)
		}
	};

	public static Dictionary<ItemList, List<GoodsMaterial>> FLORIST_GOODS_MATERIAL = new Dictionary<ItemList, List<GoodsMaterial>>
	{
		{
			ItemList.FLORISTCORONAL,
			new List<GoodsMaterial>
			{
				new GoodsMaterial
				{
					Variety = VARIETY.FLORIST_PANSY,
					Count = 2
				},
				new GoodsMaterial
				{
					Variety = VARIETY.FLORIST_VIOLET,
					Count = 2
				},
				new GoodsMaterial
				{
					Variety = VARIETY.NONE,
					Count = 0
				},
				new GoodsMaterial
				{
					Variety = VARIETY.NONE,
					Count = 0
				}
			}
		},
		{
			ItemList.FLORISTBOUQUET,
			new List<GoodsMaterial>
			{
				new GoodsMaterial
				{
					Variety = VARIETY.FLORIST_TULIP,
					Count = 2
				},
				new GoodsMaterial
				{
					Variety = VARIETY.FLORIST_SWEETPEA,
					Count = 2
				},
				new GoodsMaterial
				{
					Variety = VARIETY.NONE,
					Count = 0
				},
				new GoodsMaterial
				{
					Variety = VARIETY.NONE,
					Count = 0
				}
			}
		},
		{
			ItemList.FLORISTFLOWERPICNICHAMPER,
			new List<GoodsMaterial>
			{
				new GoodsMaterial
				{
					Variety = VARIETY.FLORIST_NARCISSUS,
					Count = 2
				},
				new GoodsMaterial
				{
					Variety = VARIETY.FLORIST_PANSY,
					Count = 2
				},
				new GoodsMaterial
				{
					Variety = VARIETY.FLORIST_VIOLET,
					Count = 2
				},
				new GoodsMaterial
				{
					Variety = VARIETY.FLORIST_SWEETPEA,
					Count = 2
				}
			}
		},
		{
			ItemList.FLORISTROSEBOUQUET,
			new List<GoodsMaterial>
			{
				new GoodsMaterial
				{
					Variety = VARIETY.FLORIST_ROSE,
					Count = 2
				},
				new GoodsMaterial
				{
					Variety = VARIETY.NONE,
					Count = 0
				},
				new GoodsMaterial
				{
					Variety = VARIETY.NONE,
					Count = 0
				},
				new GoodsMaterial
				{
					Variety = VARIETY.NONE,
					Count = 0
				}
			}
		}
	};
}
