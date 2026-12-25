using System.Collections.Generic;

public class FisherySettingsModel
{
	private static bool m_IsEnable = false;

	public static int FISHERY_UNLOCK_FISHING_LEVEL = 8;

	public static float FISHERY_RICH_RATE = 100f;

	public static float FISHERY_RICH_RATE_1 = 15f;

	public static float FISHERY_RICH_RATE_2 = 10f;

	public static float FISHERY_RICH_RATE_3 = 5f;

	public static float FISHERY_EXP_RATE = 1f;

	public static List<FisheryBoatParamSettingsModel> FISHERY_BOAT_PARAMS = new List<FisheryBoatParamSettingsModel>();

	public static List<FisheryRouteParamSettingsModel> FISHERY_ROUTE_PARAMS = new List<FisheryRouteParamSettingsModel>();

	public static List<FisheryResultParamSettingsModel> FISHERY_RESULT_PARAMS = new List<FisheryResultParamSettingsModel>();

	public static bool IsEnable
	{
		get
		{
			return m_IsEnable;
		}
		set
		{
			m_IsEnable = value;
		}
	}

	public static void SetServerFisheryParameters(ServerParameterModel param = null)
	{
		if (param == null)
		{
			IsEnable = false;
			return;
		}
		IsEnable = true;
		FISHERY_RICH_RATE = param.FISHERY_RICH_RATE;
		FISHERY_RICH_RATE_1 = param.FISHERY_RICH_RATE_1;
		FISHERY_RICH_RATE_2 = param.FISHERY_RICH_RATE_2;
		FISHERY_RICH_RATE_3 = param.FISHERY_RICH_RATE_3;
		FISHERY_EXP_RATE = param.FISHERY_EXP_RATE;
		FISHERY_BOAT_PARAMS = param.FISHERY_BOAT_PARAMS;
		FISHERY_ROUTE_PARAMS = param.FISHERY_ROUTE_PARAMS;
		FISHERY_RESULT_PARAMS = param.FISHERY_RESULT_PARAMS;
	}

	public static FisheryBoatParam.Param _ParseBoatParam(FisheryBoatParamSettingsModel _param)
	{
		FisheryBoatParam.Param param = new FisheryBoatParam.Param();
		param.Name = GameController.GetItemNameByName(_param.Name);
		param.UnlockFishingLevel = _param.UnlockFishingLevel;
		param.MaxUseCount = _param.MaxUseCount;
		param.RepairTime = _param.RepairTime;
		param.MinResultCount = _param.MinResultCount;
		param.MaxResultCount = _param.MaxUseCount;
		param.Rich1 = _param.Rich1;
		param.Rich2 = _param.Rich2;
		param.Rich3 = _param.Rich3;
		return param;
	}

	public static FisheryRouteParam.Param _ParseRouteParam(FisheryRouteParamSettingsModel _param)
	{
		FisheryRouteParam.Param param = new FisheryRouteParam.Param();
		param.Id = _param.Id;
		param.Name = GameController.GetItemNameByName(_param.Name);
		param.BoatName = GameController.GetItemNameByName(_param.BoatName);
		param.NeedPeople = _param.NeedPeople;
		param.FisheryTime = _param.FisheryTime;
		return param;
	}

	public static FisheryResultParam.Param _ParseResultParam(FisheryResultParamSettingsModel _param)
	{
		FisheryResultParam.Param param = new FisheryResultParam.Param();
		param.Id = _param.Id;
		param.Name = GameController.GetItemNameByName(_param.Name);
		param.FishName = GameController.GetItemNameByName(_param.FishName);
		param.Rate = _param.Rate;
		param.Sea = _param.Sea;
		return param;
	}
}
