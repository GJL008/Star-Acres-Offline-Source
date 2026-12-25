using UnityEngine;

public class PrefsAccessor : Singleton<PrefsAccessor>
{
	private const string SYSTEM_USE_BGM = "SystemUseBGM";

	private const string SYSTEM_USE_SE = "SystemUseSE";

	private const string SYSTEM_FIRST_ACTIVE = "SystemFirstActive";

	private const string SYSTEM_FINISH_TIME = "SystemFinishTime";

	private const string SYSTEM_USE_PUSH = "SystemUsePush";

	private const string SYSTEM_USE_STOPPER = "SystemUseStopper";

	private const string SYSTEM_USE_SECURITY = "SystemUseSecurity";

	private const string SYSTEM_USE_SNS = "SystemUseSNS";

	private const string SYSTEM_ADVANCED = "SystemAdvanced";

	private const string SYSTEM_ADVANCED_COUNT = "SystemAdvancedCount";

	private const string SYSTEM_EASY_DRAW = "SystemEasyDraw";

	private const string CREATE_USERDATA_SUCCESS = "CreateUserDataSuccess";

	private const string MOVE_PANCAKE_FINISH = "MovePancakeFinish";

	private const string MOVE_PBREAD_FINISH = "MoveBreadFinish";

	private const string SHOW_SNOOPY_BADGE = "ShowSnoopyBadge";

	private const string RECOMMEND_SNOOPY_DECOPARTS = "RecommendSnoopyDecoParts";

	private const string FLOWER_BUTTERFLY_TERM = "FlowerButterflyTerm";

	private const string FLOWER_BUTTERFLY_COUNT = "FlowerButterflyCount";

	private const string SHOP_DECOPARTS_LIST = "ShopDecoPartsList";

	private const string SHOW_CAMPAIGN_BADGE = "ShowCampaignBadge";

	private const string RECOMMEND_CAMPAIGN_DECOPARTS = "RecommendCampaignDecoParts";

	private const string ACCESSORY_RECOMMEND_SPACE_LIST = "AccessoryRecommendSpaceList";

	private const string ACCESSORY_BODY_SPACE_LIST = "AccessoryBodySpaceList";

	private const string ACCESSORY_HEAD_SPACE_LIST = "AccessoryHeadSpaceList";

	private const string FUNCTION_NOTE = "FunctionNote";

	private const string SHOW_FUNASSYI_BADGE = "ShowFunassyiBadge";

	private const string RECOMMEND_FUNASSYI_DECOPARTS = "RecommendFunassyiDecoParts";

	private const string FUNASSYI_MOLE_TERM = "FunassyiMoleTerm";

	private const string FUNASSYI_MOLE_COUNT = "FunassyiMoleCount";

	public static bool GetUseBGM()
	{
		return PlayerPrefs.GetInt("SystemUseBGM" + Property.SaveVersion(), 1) == 1;
	}

	public static bool GetUseSE()
	{
		return PlayerPrefs.GetInt("SystemUseSE" + Property.SaveVersion(), 1) == 1;
	}

	public static bool GetFirstActive()
	{
		return PlayerPrefs.GetInt("SystemFirstActive" + Property.SaveVersion(), 0) == 0;
	}

	public static string GetFinishTime()
	{
		return PlayerPrefs.GetString("SystemFinishTime" + Property.SaveVersion(), string.Empty);
	}

	public static bool GetUsePush()
	{
		return PlayerPrefs.GetInt("SystemUsePush" + Property.SaveVersion(), 1) == 1;
	}

	public static bool GetUseStopper()
	{
		return PlayerPrefs.GetInt("SystemUseStopper" + Property.SaveVersion(), 0) == 1;
	}

	public static bool GetUseSecurity()
	{
		return PlayerPrefs.GetInt("SystemUseSecurity" + Property.SaveVersion(), 0) == 1;
	}

	public static bool GetUseSNS()
	{
		return PlayerPrefs.GetInt("SystemUseSNS" + Property.SaveVersion(), 1) == 1;
	}

	public static bool GetAdvanced()
	{
		return PlayerPrefs.GetInt("SystemAdvanced" + Property.SaveVersion(), 0) == 1;
	}

	public static bool GetEasyDraw()
	{
		return PlayerPrefs.GetInt("SystemEasyDraw" + Property.SaveVersion(), 0) == 1;
	}

	public static void SetUseBGM(bool flag)
	{
		PlayerPrefs.SetInt("SystemUseBGM" + Property.SaveVersion(), flag ? 1 : 0);
	}

	public static void SetUseSE(bool flag)
	{
		PlayerPrefs.SetInt("SystemUseSE" + Property.SaveVersion(), flag ? 1 : 0);
	}

	public static void SetFirstActive(bool flag)
	{
		PlayerPrefs.SetInt("SystemFirstActive" + Property.SaveVersion(), flag ? 1 : 0);
	}

	public static void SetFinishTime(string time)
	{
		PlayerPrefs.SetString("SystemFinishTime" + Property.SaveVersion(), time);
	}

	public static void SetUsePush(bool flag)
	{
		PlayerPrefs.SetInt("SystemUsePush" + Property.SaveVersion(), flag ? 1 : 0);
	}

	public static void SetUseStopper(bool flag)
	{
		PlayerPrefs.SetInt("SystemUseStopper" + Property.SaveVersion(), flag ? 1 : 0);
	}

	public static void SetUseSecurity(bool flag)
	{
		PlayerPrefs.SetInt("SystemUseSecurity" + Property.SaveVersion(), flag ? 1 : 0);
	}

	public static void SetUseSNS(bool flag)
	{
		PlayerPrefs.SetInt("SystemUseSNS" + Property.SaveVersion(), flag ? 1 : 0);
	}

	public static void SetAdvanced(bool flag)
	{
		PlayerPrefs.SetInt("SystemAdvanced" + Property.SaveVersion(), flag ? 1 : 0);
	}

	public static void SetEasyDraw(bool flag)
	{
		PlayerPrefs.SetInt("SystemEasyDraw" + Property.SaveVersion(), flag ? 1 : 0);
	}

	public static bool GetUserCreateSccess()
	{
		return PlayerPrefs.GetInt("CreateUserDataSuccess" + Property.SaveVersion(), 0) == 1;
	}

	public static void SetUserCreateSccess(bool flag)
	{
		PlayerPrefs.SetInt("CreateUserDataSuccess" + Property.SaveVersion(), flag ? 1 : 0);
	}

	public static bool GetMovePancakeFinish()
	{
		return PlayerPrefs.GetInt("MovePancakeFinish" + Property.SaveVersion(), 0) == 1;
	}

	public static void SetMovePancakeFinish(bool flag)
	{
		PlayerPrefs.SetInt("MovePancakeFinish" + Property.SaveVersion(), flag ? 1 : 0);
	}

	public static bool GetMoveBreadFinish()
	{
		return PlayerPrefs.GetInt("MoveBreadFinish" + Property.SaveVersion(), 0) == 1;
	}

	public static void SetMoveBreadFinish(bool flag)
	{
		PlayerPrefs.SetInt("MoveBreadFinish" + Property.SaveVersion(), flag ? 1 : 0);
	}

	public static bool HasSnoopyBadgeShown()
	{
		return PlayerPrefs.GetInt("ShowSnoopyBadge" + Property.SaveVersion(), 0) == 1;
	}

	public static void EnableSnoopyBadgeShown()
	{
		PlayerPrefs.SetInt("ShowSnoopyBadge" + Property.SaveVersion(), 1);
	}

	public static bool HasSnoopyDecoPartsRecommended()
	{
		return PlayerPrefs.GetInt("RecommendSnoopyDecoParts" + Property.SaveVersion(), 0) == 1;
	}

	public static void EnableSnoopyDecoPartsRecommended()
	{
		PlayerPrefs.SetInt("RecommendSnoopyDecoParts" + Property.SaveVersion(), 1);
	}

	public static string GetButterflyTerm()
	{
		return PlayerPrefs.GetString("FlowerButterflyTerm" + Property.SaveVersion(), string.Empty);
	}

	public static void SetButterflyTerm(string day, string term)
	{
		PlayerPrefs.SetString("FlowerButterflyTerm" + Property.SaveVersion(), day + term);
	}

	public static int GetButterflyCount()
	{
		return PlayerPrefs.GetInt("FlowerButterflyCount" + Property.SaveVersion(), 0);
	}

	public static void SetButterflyCount(int count)
	{
		PlayerPrefs.SetInt("FlowerButterflyCount" + Property.SaveVersion(), count);
	}

	public static string GetShopDecoPartsList()
	{
		return PlayerPrefs.GetString("ShopDecoPartsList" + Property.SaveVersion(), string.Empty);
	}

	public static void SetShopDecoPartsList(string json)
	{
		PlayerPrefs.SetString("ShopDecoPartsList" + Property.SaveVersion(), json);
	}

	public static bool HasCampaingBadgeShown(string name)
	{
		return PlayerPrefs.GetInt("ShowCampaignBadge" + name + Property.SaveVersion(), 0) == 1;
	}

	public static void EnableCampaignBadgeShown(string name)
	{
		PlayerPrefs.SetInt("ShowCampaignBadge" + name + Property.SaveVersion(), 1);
	}

	public static bool HasCampaignDecoPartsRecommended(string name)
	{
		return PlayerPrefs.GetInt("RecommendCampaignDecoParts" + name + Property.SaveVersion(), 0) == 1;
	}

	public static void EnableCampaignDecoPartsRecommended(string name)
	{
		PlayerPrefs.SetInt("RecommendCampaignDecoParts" + name + Property.SaveVersion(), 1);
	}

	public static string GetAccessoryRecommendSpaceList()
	{
		return PlayerPrefs.GetString("AccessoryRecommendSpaceList" + Property.SaveVersion(), string.Empty);
	}

	public static void SetAccessoryRecommendSpaceList(string json)
	{
		PlayerPrefs.SetString("AccessoryRecommendSpaceList" + Property.SaveVersion(), json);
	}

	public static string GetAccessoryBodySpaceList()
	{
		return PlayerPrefs.GetString("AccessoryBodySpaceList" + Property.SaveVersion(), string.Empty);
	}

	public static void SetAccessoryBodySpaceList(string json)
	{
		PlayerPrefs.SetString("AccessoryBodySpaceList" + Property.SaveVersion(), json);
	}

	public static string GetAccessoryHeadSpaceList()
	{
		return PlayerPrefs.GetString("AccessoryHeadSpaceList" + Property.SaveVersion(), string.Empty);
	}

	public static void SetAccessoryHeadSpaceList(string json)
	{
		PlayerPrefs.SetString("AccessoryHeadSpaceList" + Property.SaveVersion(), json);
	}

	public static string GetFunctionNote()
	{
		return PlayerPrefs.GetString("FunctionNote" + Property.SaveVersion(), string.Empty);
	}

	public static void SetFunctionNote(string functionNote)
	{
		PlayerPrefs.SetString("FunctionNote" + Property.SaveVersion(), functionNote);
	}

	public static bool HasFunassyiBadgeShown()
	{
		return PlayerPrefs.GetInt("ShowFunassyiBadge" + Property.SaveVersion(), 0) == 1;
	}

	public static void EnableFunassyiBadgeShown()
	{
		PlayerPrefs.SetInt("ShowFunassyiBadge" + Property.SaveVersion(), 1);
	}

	public static bool HasFunassyiDecoPartsRecommended()
	{
		return PlayerPrefs.GetInt("RecommendFunassyiDecoParts" + Property.SaveVersion(), 0) == 1;
	}

	public static void EnableFunassyiDecoPartsRecommended()
	{
		PlayerPrefs.SetInt("RecommendFunassyiDecoParts" + Property.SaveVersion(), 1);
	}

	public static string GetFunassyiMoleTerm()
	{
		return PlayerPrefs.GetString("FunassyiMoleTerm" + Property.SaveVersion(), string.Empty);
	}

	public static void SetFunassyiMoleTerm(string day, string term)
	{
		PlayerPrefs.SetString("FunassyiMoleTerm" + Property.SaveVersion(), day + term);
	}

	public static int GetFunassyiMoleCount()
	{
		return PlayerPrefs.GetInt("FunassyiMoleCount" + Property.SaveVersion(), 0);
	}

	public static void SetFunassyiMoleCount(int count)
	{
		PlayerPrefs.SetInt("FunassyiMoleCount" + Property.SaveVersion(), count);
	}

	protected override void Initialize()
	{
	}

	public static void Save()
	{
		PlayerPrefs.Save();
		if (!Property.release)
		{
			Debug.Log("PlayerPrefsSave!!!");
		}
	}

	public static void Reset()
	{
		string value = PlayerPrefs.GetString("COOKIE_STORE");
		PlayerPrefs.DeleteAll();
		PlayerPrefs.SetString("COOKIE_STORE", value);
		PlayerPrefs.Save();
		if (!Property.release)
		{
			Debug.Log("PlayerPrefsReset!!!");
		}
	}
}
