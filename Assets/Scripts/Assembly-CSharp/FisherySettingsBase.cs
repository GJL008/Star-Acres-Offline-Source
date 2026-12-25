public static class FisherySettingsBase
{
	public const int FISHERY_UNLOCK_FISHING_LEVEL = 8;

	public const float FISHERY_RICH_RATE = 100f;

	public const float FISHERY_RICH_RATE_1 = 15f;

	public const float FISHERY_RICH_RATE_2 = 10f;

	public const float FISHERY_RICH_RATE_3 = 5f;

	public const float FISHERY_EXP_RATE = 1f;

	private static FisheryBoatParam.Param[] m_FisheryBoatParams;

	private static FisheryRouteParam.Param[] m_FisheryRouteParam;

	private static FisheryResultParam.Param[] m_FisheryResultParam;

	public static FisheryBoatParam.Param[] FISHERY_BOAT_PARAMS
	{
		get
		{
			FisheryBoatParam.Param[] obj = m_FisheryBoatParams ?? FisheryController.sInstance.m_FisheryBoatParam.Params;
			m_FisheryBoatParams = obj;
			return obj;
		}
	}

	public static FisheryRouteParam.Param[] FISHERY_ROUTE_PARAMS
	{
		get
		{
			FisheryRouteParam.Param[] obj = m_FisheryRouteParam ?? FisheryController.sInstance.m_FisheryRouteParam.Params;
			m_FisheryRouteParam = obj;
			return obj;
		}
	}

	public static FisheryResultParam.Param[] FISHERY_RESULT_PARAMS
	{
		get
		{
			FisheryResultParam.Param[] obj = m_FisheryResultParam ?? FisheryController.sInstance.m_FisheryResultParam.Params;
			m_FisheryResultParam = obj;
			return obj;
		}
	}
}
