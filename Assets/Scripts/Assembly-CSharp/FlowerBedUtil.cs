using System.Collections.Generic;

public class FlowerBedUtil
{
	private static FlowerBedUtil m_Instance;

	public static FlowerBedUtil I
	{
		get
		{
			return GetInstance();
		}
	}

	private FlowerBedUtil()
	{
	}

	private static FlowerBedUtil GetInstance()
	{
		if (m_Instance == null)
		{
			m_Instance = new FlowerBedUtil();
		}
		return m_Instance;
	}

	public Dictionary<ItemList, int> GetDecreasingOrder()
	{
		Dictionary<ItemList, int> dictionary = new Dictionary<ItemList, int>();
		List<KeyValuePair<ItemList, int>> list = new List<KeyValuePair<ItemList, int>>();
		foreach (ItemList flower in FlowerBedSettingsUtil.I.FlowerList)
		{
			KeyValuePair<ItemList, int> item = new KeyValuePair<ItemList, int>(flower, PlayerController.GetItemCount(flower));
			list.Add(item);
		}
		list.Sort((KeyValuePair<ItemList, int> a, KeyValuePair<ItemList, int> b) => b.Value - a.Value);
		foreach (KeyValuePair<ItemList, int> item2 in list)
		{
			dictionary.Add(item2.Key, item2.Value);
		}
		return dictionary;
	}

	public string GetFacilitySprite(ItemList item)
	{
		return GetFacilitySprite(FlowerBedSettings.FLOWER_MATERIAL[item].Variety);
	}

	public string GetFacilitySprite(FlowerBedSettingsBase.VARIETY variety)
	{
		switch (variety)
		{
		case FlowerBedSettingsBase.VARIETY.FLORIST_ROSE:
			return "COLORVARI_ROSE";
		case FlowerBedSettingsBase.VARIETY.FLORIST_TULIP:
			return "COLORVARI_TURIP";
		case FlowerBedSettingsBase.VARIETY.FLORIST_PANSY:
			return "COLORVARI_PANSY";
		case FlowerBedSettingsBase.VARIETY.FLORIST_VIOLET:
			return "COLORVARI_VIOLET";
		case FlowerBedSettingsBase.VARIETY.FLORIST_SWEETPEA:
			return "COLORVARI_SWEETPEA";
		case FlowerBedSettingsBase.VARIETY.FLORIST_NARCISSUS:
			return "COLORVARI_NARCISSUS";
		default:
			Debug.LogError(variety.ToString() + " is not registered.");
			return "item1733";
		}
	}
}
