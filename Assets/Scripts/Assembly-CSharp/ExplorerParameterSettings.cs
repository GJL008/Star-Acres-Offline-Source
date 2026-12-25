using System.Collections.Generic;

public class ExplorerParameterSettings
{
	public static int EXPLORER_UNLOCK_LV
	{
		get
		{
			return 35;
		}
	}

	public static int DROP_TIMBER_COUNT
	{
		get
		{
			if (ExplorerParameterModel.IsEnable)
			{
				return ExplorerParameterModel.DROP_TIMBER_COUNT;
			}
			return 1;
		}
	}

	public static float ORDER_SCOOP_RATE
	{
		get
		{
			if (ExplorerParameterModel.IsEnable)
			{
				return ExplorerParameterModel.ORDER_SCOOP_RATE;
			}
			return 0f;
		}
	}

	public static List<DropPerItem> ORDER_SCOOP_TYPE_RATE
	{
		get
		{
			if (ExplorerParameterModel.IsEnable)
			{
				return ExplorerParameterModel.ORDER_SCOOP_TYPE_RATE;
			}
			return ExplorerParameterBase.ORDER_SCOOP_TYPE_RATE;
		}
	}

	public static Dictionary<ItemList, int> EXPLORING_TIME
	{
		get
		{
			if (ExplorerParameterModel.IsEnable)
			{
				return ExplorerParameterModel.EXPLORING_TIME;
			}
			return ExplorerParameterBase.EXPLORING_TIME;
		}
	}

	public static Dictionary<ItemList, int> EXPLORING_MIN_DELIVERABLES_AT_ONE_TIME
	{
		get
		{
			if (ExplorerParameterModel.IsEnable)
			{
				return ExplorerParameterModel.EXPLORING_MIN_DELIVERABLES_AT_ONE_TIME;
			}
			return ExplorerParameterBase.EXPLORING_MIN_DELIVERABLES_AT_ONE_TIME;
		}
	}

	public static Dictionary<ItemList, int> EXPLORING_MAX_DELIVERABLES_AT_ONE_TIME
	{
		get
		{
			if (ExplorerParameterModel.IsEnable)
			{
				return ExplorerParameterModel.EXPLORING_MAX_DELIVERABLES_AT_ONE_TIME;
			}
			return ExplorerParameterBase.EXPLORING_MAX_DELIVERABLES_AT_ONE_TIME;
		}
	}

	public static Dictionary<ItemList, Dictionary<ItemList, int>> MINERAL_POP_RATE
	{
		get
		{
			if (ExplorerParameterModel.IsEnable)
			{
				return ExplorerParameterModel.MINERAL_POP_RATE;
			}
			return ExplorerParameterBase.MINERAL_POP_RATE;
		}
	}
}
