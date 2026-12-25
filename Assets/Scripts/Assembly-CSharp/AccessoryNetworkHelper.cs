using System.Collections.Generic;

public class AccessoryNetworkHelper
{
	public static bool m_HasUpdateBuyableAccessoryList = true;

	private static string m_DefaultRecommendJson = "{\"items\":[]}\n";

	private static string m_DefaultHeadJson = "{\"items\":[]}\n";

	private static string m_DefaultBodyJson = "{\"items\":[1486]}\n";

	private static string m_BeforeReadRecommendJson = string.Empty;

	private static string m_BeforeReadHeadJson = string.Empty;

	private static string m_BeforeReadBodyJson = string.Empty;

	public static bool m_IsShowAccessoryNews;

	public static bool IsJsonSameAsBefore()
	{
		if (m_BeforeReadRecommendJson == string.Empty || GetRecommendJson() != m_BeforeReadRecommendJson)
		{
			return false;
		}
		if (m_BeforeReadHeadJson == string.Empty || GetHeadJson() != m_BeforeReadHeadJson)
		{
			return false;
		}
		if (m_BeforeReadBodyJson == string.Empty || GetBodyJson() != m_BeforeReadBodyJson)
		{
			return false;
		}
		return true;
	}

	private static string GetRecommendJson()
	{
		string accessoryRecommendSpaceList = PrefsAccessor.GetAccessoryRecommendSpaceList();
		if (string.IsNullOrEmpty(accessoryRecommendSpaceList))
		{
			return m_DefaultRecommendJson;
		}
		return accessoryRecommendSpaceList;
	}

	public static List<AccessoryRecommendShelfModel> GetRecommendSpace()
	{
		List<string> list = new List<string>((m_BeforeReadRecommendJson = GetRecommendJson()).Split());
		List<AccessoryRecommendShelfModel> list2 = new List<AccessoryRecommendShelfModel>();
		if (list != null && 0 < list.Count)
		{
			foreach (string item in list)
			{
				if (item != null && item != string.Empty)
				{
					list2.Add(JSONSerializer.Deserialize<AccessoryRecommendShelfModel>(item));
				}
			}
		}
		return list2;
	}

	private static string GetHeadJson()
	{
		string accessoryHeadSpaceList = PrefsAccessor.GetAccessoryHeadSpaceList();
		if (string.IsNullOrEmpty(accessoryHeadSpaceList))
		{
			return m_DefaultHeadJson;
		}
		return accessoryHeadSpaceList;
	}

	public static List<AccessoryHeadShelfModel> GetHeadSpace()
	{
		List<string> list = new List<string>((m_BeforeReadHeadJson = GetHeadJson()).Split());
		List<AccessoryHeadShelfModel> list2 = new List<AccessoryHeadShelfModel>();
		if (list != null && 0 < list.Count)
		{
			foreach (string item in list)
			{
				if (item != null && item != string.Empty)
				{
					list2.Add(JSONSerializer.Deserialize<AccessoryHeadShelfModel>(item));
				}
			}
		}
		return list2;
	}

	private static string GetBodyJson()
	{
		string accessoryBodySpaceList = PrefsAccessor.GetAccessoryBodySpaceList();
		if (string.IsNullOrEmpty(accessoryBodySpaceList))
		{
			return m_DefaultBodyJson;
		}
		return accessoryBodySpaceList;
	}

	public static List<AccessoryBodyShelfModel> GetBodySpace()
	{
		List<string> list = new List<string>((m_BeforeReadBodyJson = GetBodyJson()).Split());
		List<AccessoryBodyShelfModel> list2 = new List<AccessoryBodyShelfModel>();
		if (list != null && 0 < list.Count)
		{
			foreach (string item in list)
			{
				if (item != null && item != string.Empty)
				{
					list2.Add(JSONSerializer.Deserialize<AccessoryBodyShelfModel>(item));
				}
			}
		}
		return list2;
	}
}
