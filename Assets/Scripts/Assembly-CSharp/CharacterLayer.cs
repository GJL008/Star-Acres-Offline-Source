using System.Collections.Generic;
using System.Linq;

public class CharacterLayer
{
	private static readonly Dictionary<string, float> optionZValueDict = new Dictionary<string, float>
	{
		{ "0", -0.01f },
		{ "1", -0.0096f },
		{ "2", -0.0093f },
		{ "3", -0.009f },
		{ "4", -0.0087f },
		{ "5", -0.0084f },
		{ "6", -0.0081f },
		{ "7", -0.0078f },
		{ "8", -0.0075f },
		{ "9", -0.0072f },
		{ "10", -0.0069f },
		{ "11", -0.0066f },
		{ "12", -0.0063f },
		{ "13", -0.006f },
		{ "14", -0.0057f },
		{ "15", -0.0054f },
		{ "16", -0.0051f },
		{ "17", -0.0048f },
		{ "18", -0.0045f },
		{ "19", -0.0042f },
		{ "20", -0.0039f },
		{ "21", -0.0036f },
		{ "22", -0.0033f },
		{ "23", -0.003f },
		{ "24", -0.0027f },
		{ "25", -0.0024f },
		{ "26", -0.0021f },
		{ "27", -0.0018f },
		{ "28", -0.0015f },
		{ "29", -0.0012f },
		{ "30", -0.0009f },
		{ "31", -0.0006f },
		{ "32", -0.0003f },
		{ "33", 0f },
		{ "34", 0.0003f },
		{ "35", 0.0006f },
		{ "36", 0.0009f },
		{ "37", 0.0011f },
		{ "38", 0.0014f },
		{ "39", 0.0017f },
		{ "40", 0.002f },
		{ "41", 0.0023f },
		{ "42", 0.0026f },
		{ "43", 0.0029f },
		{ "44", 0.0032f },
		{ "45", 0.0035f },
		{ "46", 0.0038f },
		{ "47", 0.0041f },
		{ "48", 0.0044f },
		{ "49", 0.0047f },
		{ "50", 0.005f },
		{ "51", 0.0053f },
		{ "52", 0.0056f },
		{ "53", 0.0059f },
		{ "54", 0.0062f },
		{ "55", 0.0065f },
		{ "56", 0.0068f },
		{ "57", 0.0071f },
		{ "58", 0.0074f },
		{ "59", 0.0077f },
		{ "60", 0.008f }
	};

	private static readonly Dictionary<string, float> accessoryOptionZValueDict = new Dictionary<string, float>
	{
		{ "本体より手前(袖など)", -0.0056f },
		{ "頭より手前(帽子など)", -0.0042f },
		{ "体より手前(ベースの服)", -0.0036f },
		{ "マスクより奥(左腕など)", -0.0027f },
		{ "後ろの腕より奥(羽衣)", 0.0062f },
		{ "後ろ向きで体より手前(羽衣)", -0.006f },
		{ "加工施設の手の手前(Foodなど)", -1.7f },
		{ "ドラムセットの手より手前(袖)", -0.0063f },
		{ "釣りのときの腕より前", -0.053f },
		{ "袖より前(頭)", -0.0057f },
		{ "釣りのときの袖よりも前", -0.055f }
	};

	private string[] m_optionZValueDictKeyCache;

	private float[] m_optionZValueDictValueCache;

	private string[] m_accessoryOptionZValueDictKeyCache;

	private float[] m_accessoryOptionZValueDictValueCache;

	public string[] DisplayIndexArray
	{
		get
		{
			if (m_optionZValueDictKeyCache == null)
			{
				m_optionZValueDictKeyCache = optionZValueDict.Keys.ToArray();
			}
			return m_optionZValueDictKeyCache;
		}
	}

	public string[] AccessoryToolDisplayIndexArray
	{
		get
		{
			if (m_accessoryOptionZValueDictKeyCache == null)
			{
				m_accessoryOptionZValueDictKeyCache = accessoryOptionZValueDict.Keys.ToArray();
			}
			return m_accessoryOptionZValueDictKeyCache;
		}
	}

	public float[] OptionZValueArray
	{
		get
		{
			if (m_optionZValueDictValueCache == null)
			{
				m_optionZValueDictValueCache = optionZValueDict.Values.ToArray();
			}
			return m_optionZValueDictValueCache;
		}
	}

	public float[] ToolOptionZValueArray
	{
		get
		{
			if (m_accessoryOptionZValueDictValueCache == null)
			{
				m_accessoryOptionZValueDictValueCache = accessoryOptionZValueDict.Values.ToArray();
			}
			return m_accessoryOptionZValueDictValueCache;
		}
	}

	public Dictionary<string, float> OptionZValueDict
	{
		get
		{
			return optionZValueDict;
		}
	}

	public float GetOptionZValue(int index)
	{
		float[] optionZValueArray = OptionZValueArray;
		if (index <= optionZValueArray.Length)
		{
			return optionZValueArray[index];
		}
		return optionZValueArray[0];
	}

	public float GetToolOptionZValue(int index)
	{
		float[] toolOptionZValueArray = ToolOptionZValueArray;
		if (index <= toolOptionZValueArray.Length)
		{
			return toolOptionZValueArray[index];
		}
		return toolOptionZValueArray[0];
	}

	public static float TryGetOptionZValue(string key)
	{
		float value;
		if (optionZValueDict.TryGetValue(key, out value))
		{
			return value;
		}
		return optionZValueDict["1"];
	}

	public static float TryGetAccessoryZValue(int index)
	{
		if (index < 0)
		{
			return 0f;
		}
		return accessoryOptionZValueDict.ElementAt(index).Value;
	}
}
