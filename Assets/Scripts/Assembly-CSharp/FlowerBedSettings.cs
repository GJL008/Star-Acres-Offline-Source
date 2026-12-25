using System.Collections.Generic;

public class FlowerBedSettings
{
	public static int FLOWERBED_UNLOCK_LV
	{
		get
		{
			return 25;
		}
	}

	public static int ORDER_UNLOCK_MIN_LEVEL
	{
		get
		{
			return 25;
		}
	}

	public static int ORDER_UNLOCK_MAX_LEVEL
	{
		get
		{
			return 31;
		}
	}

	public static int ORDER_MAX_CAT_COUNT
	{
		get
		{
			return 1;
		}
	}

	public static float ORDER_RATE
	{
		get
		{
			return 0.1f;
		}
	}

	public static float ORDER_SEED_RATE
	{
		get
		{
			if (FlowerBedSettingsModel.IsEnable)
			{
				return FlowerBedSettingsModel.ORDER_SEED_RATE;
			}
			return 0.05f;
		}
	}

	public static List<DropPerItem> ORDER_SEED_TYPE_RATE
	{
		get
		{
			if (FlowerBedSettingsModel.IsEnable)
			{
				return FlowerBedSettingsModel.ORDER_SEED_TYPE_RATE;
			}
			return FlowerBedSettingsBase.ORDER_SEED_TYPE_RATE;
		}
	}

	public static float NORMAL_MOLE_SEED_RATE
	{
		get
		{
			if (FlowerBedSettingsModel.IsEnable)
			{
				return FlowerBedSettingsModel.NORMAL_MOLE_SEED_RATE;
			}
			return FlowerBedSettingsBase.NORMAL_MOLE_SEED_RATE;
		}
	}

	public static List<DropPerItem> NORMAL_MOLE_PARAM
	{
		get
		{
			if (FlowerBedSettingsModel.IsEnable)
			{
				return FlowerBedSettingsModel.NORMAL_MOLE_PARAM;
			}
			return FlowerBedSettingsBase.NORMAL_MOLE_PARAM;
		}
	}

	public static int BIG_MOLE_SEED_RATIO
	{
		get
		{
			if (FlowerBedSettingsModel.IsEnable)
			{
				return FlowerBedSettingsModel.BIG_MOLE_SEED_RATIO;
			}
			return 10;
		}
	}

	public static int BIG_MOLE_MAX_COUNT
	{
		get
		{
			if (FlowerBedSettingsModel.IsEnable)
			{
				return FlowerBedSettingsModel.BIG_MOLE_MAX_COUNT;
			}
			return 1;
		}
	}

	public static List<DropPerItem> BIG_MOLE_PARAM
	{
		get
		{
			if (FlowerBedSettingsModel.IsEnable)
			{
				return FlowerBedSettingsModel.BIG_MOLE_PARAM;
			}
			return FlowerBedSettingsBase.BIG_MOLE_PARAM;
		}
	}

	public static float NORMAL_CRAB_SEED_RATE
	{
		get
		{
			if (FlowerBedSettingsModel.IsEnable)
			{
				return FlowerBedSettingsModel.NORMAL_CRAB_SEED_RATE;
			}
			return FlowerBedSettingsBase.NORMAL_CRAB_SEED_RATE;
		}
	}

	public static List<DropPerItem> NORMAL_CRAB_PARAM
	{
		get
		{
			if (FlowerBedSettingsModel.IsEnable)
			{
				return FlowerBedSettingsModel.NORMAL_CRAB_PARAM;
			}
			return FlowerBedSettingsBase.NORMAL_CRAB_PARAM;
		}
	}

	public static int BIG_CRAB_SEED_RATIO
	{
		get
		{
			if (FlowerBedSettingsModel.IsEnable)
			{
				return FlowerBedSettingsModel.BIG_CRAB_SEED_RATIO;
			}
			return 10;
		}
	}

	public static int BIG_CRAB_MAX_COUNT
	{
		get
		{
			if (FlowerBedSettingsModel.IsEnable)
			{
				return FlowerBedSettingsModel.BIG_CRAB_MAX_COUNT;
			}
			return 1;
		}
	}

	public static List<DropPerItem> BIG_CRAB_PARAM
	{
		get
		{
			if (FlowerBedSettingsModel.IsEnable)
			{
				return FlowerBedSettingsModel.BIG_CRAB_PARAM;
			}
			return FlowerBedSettingsBase.BIG_CRAB_PARAM;
		}
	}

	public static float BUTTERFLY_APPER_RATE
	{
		get
		{
			if (FlowerBedSettingsModel.IsEnable)
			{
				return FlowerBedSettingsModel.BUTTERFLY_APPER_RATE;
			}
			return FlowerBedSettingsBase.BUTTERFLY_APPER_RATE;
		}
	}

	public static List<DropPerItem> NORMAL_BUTTERFLY_PARAM
	{
		get
		{
			if (FlowerBedSettingsModel.IsEnable)
			{
				return FlowerBedSettingsModel.NORMAL_BUTTERFLY_PARAM;
			}
			return FlowerBedSettingsBase.NORMAL_BUTTERFLY_PARAM;
		}
	}

	public static int BUTTERFLY_TERM_OF_MIN
	{
		get
		{
			return FlowerBedSettingsBase.BUTTERFLY_TERM_OF_MIN;
		}
	}

	public static int BUTTERFLY_APPER_SEED_COUNT
	{
		get
		{
			if (FlowerBedSettingsModel.IsEnable)
			{
				return FlowerBedSettingsModel.BUTTERFLY_APPER_SEED_COUNT;
			}
			return FlowerBedSettingsBase.BUTTERFLY_APPER_SEED_COUNT;
		}
	}

	public static int MAX_BUTTERFLY_COUNT
	{
		get
		{
			if (FlowerBedSettingsModel.IsEnable)
			{
				return FlowerBedSettingsModel.MAX_BUTTERFLY_COUNT;
			}
			return FlowerBedSettingsBase.MAX_BUTTERFLY_COUNT;
		}
	}

	public static int MAX_BUTTERFLY_COUNT_IN_TERM
	{
		get
		{
			if (FlowerBedSettingsModel.IsEnable)
			{
				return FlowerBedSettingsModel.MAX_BUTTERFLY_COUNT_IN_TERM;
			}
			return FlowerBedSettingsBase.MAX_BUTTERFLY_COUNT_IN_TERM;
		}
	}

	public static int BUTTERFLY_REAPPER_TIME
	{
		get
		{
			if (FlowerBedSettingsModel.IsEnable)
			{
				return FlowerBedSettingsModel.BUTTERFLY_REAPPER_TIME;
			}
			return FlowerBedSettingsBase.BUTTERFLY_REAPPER_TIME;
		}
	}

	public static Dictionary<ItemList, Dictionary<ItemList, int>> FLOWER_POP_RATE
	{
		get
		{
			if (FlowerBedSettingsModel.IsEnable)
			{
				return FlowerBedSettingsModel.FLOWER_POP_RATE;
			}
			return FlowerBedSettingsBase.FLOWER_POP_RATE;
		}
	}

	public static Dictionary<ItemList, FlowerBedSettingsBase.FlowerMaterial> FLOWER_MATERIAL
	{
		get
		{
			return FlowerBedSettingsBase.FLOWER_MATERIAL;
		}
	}

	public static Dictionary<ItemList, List<FlowerBedSettingsBase.GoodsMaterial>> FLORIST_GOODS_MATERIAL
	{
		get
		{
			return FlowerBedSettingsBase.FLORIST_GOODS_MATERIAL;
		}
	}
}
