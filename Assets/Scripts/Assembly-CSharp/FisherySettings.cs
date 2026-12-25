using System.Collections.Generic;

public class FisherySettings
{
	public static int FISHERY_UNLOCK_FISHING_LEVEL
	{
		get
		{
			return 8;
		}
	}

	public static float FISHERY_RICH_RATE
	{
		get
		{
			if (FisherySettingsModel.IsEnable)
			{
				return FisherySettingsModel.FISHERY_RICH_RATE;
			}
			return 100f;
		}
	}

	public static float FISHERY_RICH_RATE_1
	{
		get
		{
			if (FisherySettingsModel.IsEnable)
			{
				return FisherySettingsModel.FISHERY_RICH_RATE_1;
			}
			return 15f;
		}
	}

	public static float FISHERY_RICH_RATE_2
	{
		get
		{
			if (FisherySettingsModel.IsEnable)
			{
				return FisherySettingsModel.FISHERY_RICH_RATE_2;
			}
			return 10f;
		}
	}

	public static float FISHERY_RICH_RATE_3
	{
		get
		{
			if (FisherySettingsModel.IsEnable)
			{
				return FisherySettingsModel.FISHERY_RICH_RATE_3;
			}
			return 5f;
		}
	}

	public static float FISHERY_EXP_RATE
	{
		get
		{
			if (FisherySettingsModel.IsEnable)
			{
				return FisherySettingsModel.FISHERY_EXP_RATE;
			}
			return 1f;
		}
	}

	public static List<FisheryBoatParam.Param> FISHERY_BOAT_PARAMS
	{
		get
		{
			Dictionary<string, FisheryBoatParamSettingsModel> dictionary = new Dictionary<string, FisheryBoatParamSettingsModel>();
			if (FisherySettingsModel.IsEnable)
			{
				List<FisheryBoatParamSettingsModel> fISHERY_BOAT_PARAMS = FisherySettingsModel.FISHERY_BOAT_PARAMS;
				if (fISHERY_BOAT_PARAMS != null)
				{
					foreach (FisheryBoatParamSettingsModel item in fISHERY_BOAT_PARAMS)
					{
						dictionary.Add(item.Name, item);
					}
				}
			}
			List<FisheryBoatParam.Param> list = new List<FisheryBoatParam.Param>();
			FisheryBoatParam.Param[] fISHERY_BOAT_PARAMS2 = FisherySettingsBase.FISHERY_BOAT_PARAMS;
			foreach (FisheryBoatParam.Param param in fISHERY_BOAT_PARAMS2)
			{
				FisheryBoatParam.Param param2 = new FisheryBoatParam.Param();
				if (dictionary.ContainsKey(param.Name.ToString()))
				{
					param2 = FisherySettingsModel._ParseBoatParam(dictionary[param.Name.ToString()]);
				}
				else
				{
					param2.Copy(param);
				}
				list.Add(param2);
			}
			return list;
		}
	}

	public static List<FisheryRouteParam.Param> FISHERY_ROUTE_PARAMS
	{
		get
		{
			Dictionary<int, FisheryRouteParamSettingsModel> dictionary = new Dictionary<int, FisheryRouteParamSettingsModel>();
			if (FisherySettingsModel.IsEnable)
			{
				List<FisheryRouteParamSettingsModel> fISHERY_ROUTE_PARAMS = FisherySettingsModel.FISHERY_ROUTE_PARAMS;
				if (fISHERY_ROUTE_PARAMS != null)
				{
					foreach (FisheryRouteParamSettingsModel item in fISHERY_ROUTE_PARAMS)
					{
						dictionary.Add(item.Id, item);
					}
				}
			}
			List<FisheryRouteParam.Param> list = new List<FisheryRouteParam.Param>();
			FisheryRouteParam.Param[] fISHERY_ROUTE_PARAMS2 = FisherySettingsBase.FISHERY_ROUTE_PARAMS;
			foreach (FisheryRouteParam.Param param in fISHERY_ROUTE_PARAMS2)
			{
				FisheryRouteParam.Param param2 = new FisheryRouteParam.Param();
				if (dictionary.ContainsKey(param.Id))
				{
					param2 = FisherySettingsModel._ParseRouteParam(dictionary[param.Id]);
				}
				else
				{
					param2.Copy(param);
				}
				list.Add(param2);
			}
			return list;
		}
	}

	public static List<FisheryResultParam.Param> FISHERY_RESULT_PARAMS
	{
		get
		{
			Dictionary<int, FisheryResultParamSettingsModel> dictionary = new Dictionary<int, FisheryResultParamSettingsModel>();
			if (FisherySettingsModel.IsEnable)
			{
				List<FisheryResultParamSettingsModel> fISHERY_RESULT_PARAMS = FisherySettingsModel.FISHERY_RESULT_PARAMS;
				if (fISHERY_RESULT_PARAMS != null)
				{
					foreach (FisheryResultParamSettingsModel item in fISHERY_RESULT_PARAMS)
					{
						dictionary.Add(item.Id, item);
					}
				}
			}
			List<FisheryResultParam.Param> list = new List<FisheryResultParam.Param>();
			FisheryResultParam.Param[] fISHERY_RESULT_PARAMS2 = FisherySettingsBase.FISHERY_RESULT_PARAMS;
			foreach (FisheryResultParam.Param param in fISHERY_RESULT_PARAMS2)
			{
				FisheryResultParam.Param param2 = new FisheryResultParam.Param();
				if (dictionary.ContainsKey(param.Id))
				{
					param2 = FisherySettingsModel._ParseResultParam(dictionary[param.Id]);
				}
				else
				{
					param2.Copy(param);
				}
				list.Add(param2);
			}
			return list;
		}
	}
}
