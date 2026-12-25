using System.Collections.Generic;
using UnityEngine;

public class CatOptionManager : MonoBehaviour
{
	public enum PartType
	{
		NONE = -1,
		HEAD = 0,
		EYE = 1,
		MOUTH = 2,
		SPECIAL = 3
	}

	private enum OptionParam
	{
		NONE = -1,
		FRONT = 0,
		BACK = 1,
		BOTH = 2
	}

	private Dictionary<string, float> PartsRate = new Dictionary<string, float>
	{
		{ "HACHIMAKI", 0f },
		{ "CHONMAGE", 0.03f },
		{ "MUGIWARA", 0.2f },
		{ "FLOWER", 0.3f },
		{ "CUTEEYE", 0.3f },
		{ "SUNGLASS", 0.05f },
		{ "HIGE", 0.1f }
	};

	private Dictionary<string, int> PartsSexType = new Dictionary<string, int>
	{
		{ "HACHIMAKI", 0 },
		{ "CHONMAGE", 1 },
		{ "MUGIWARA", 0 },
		{ "FLOWER", 2 },
		{ "CUTEEYE", 2 },
		{ "SUNGLASS", 1 },
		{ "HIGE", 1 }
	};

	public exSpriteAnimation m_OptionAnimation;

	public PartType m_OptionType;

	public bool m_ViewSpecialFlag;

	public float m_PartRate;

	public int m_PartSexType;

	private string m_OptionName;

	private OptionParam m_OptionParam;

	private void Start()
	{
		m_OptionName = base.transform.name;
		SetParam(m_OptionName);
	}

	private void Update()
	{
	}

	private void SetParam(string name)
	{
		switch (name)
		{
		case "HACHIMAKI":
		case "CHONMAGE":
		case "MUGIWARA":
			m_OptionParam = OptionParam.BOTH;
			m_OptionType = PartType.HEAD;
			m_PartRate = PartsRate[name];
			m_PartSexType = PartsSexType[name];
			break;
		case "FLOWER_BASE":
			m_OptionParam = OptionParam.FRONT;
			m_OptionType = PartType.HEAD;
			m_PartRate = PartsRate["FLOWER"];
			m_PartSexType = PartsSexType["FLOWER"];
			break;
		case "FLOWER_INNER":
			m_OptionParam = OptionParam.FRONT;
			m_OptionType = PartType.HEAD;
			break;
		case "CUTEEYE":
		case "SUNGLASS":
			m_OptionParam = OptionParam.FRONT;
			m_OptionType = PartType.EYE;
			m_PartRate = PartsRate[name];
			m_PartSexType = PartsSexType[name];
			break;
		case "HIGE":
			m_OptionParam = OptionParam.FRONT;
			m_OptionType = PartType.MOUTH;
			m_PartRate = PartsRate[name];
			m_PartSexType = PartsSexType[name];
			break;
		case "MABUTA":
			m_OptionParam = OptionParam.FRONT;
			m_OptionType = PartType.SPECIAL;
			break;
		default:
			m_OptionParam = OptionParam.FRONT;
			break;
		}
	}

	public bool GetVisibility(bool isFront)
	{
		if (isFront)
		{
			switch (m_OptionParam)
			{
			case OptionParam.FRONT:
			case OptionParam.BOTH:
				return true;
			default:
				return false;
			}
		}
		OptionParam optionParam = m_OptionParam;
		if (optionParam == OptionParam.BACK || optionParam == OptionParam.BOTH)
		{
			return true;
		}
		return false;
	}

	public void SetAnimation(bool isFront, string name)
	{
		if (GetVisibility(isFront))
		{
			string text = ConvertName(name);
			string text2 = m_OptionName + "_" + text + "_Animation";
			if (m_OptionAnimation != null)
			{
				m_OptionAnimation.Play(text2);
			}
			base.gameObject.SetActive(true);
		}
		else
		{
			base.gameObject.SetActive(false);
		}
	}

	private string ConvertName(string name)
	{
		switch (name)
		{
		case "runBack":
			return "runFlont";
		case "backwalk":
			return "walk";
		case "waitback":
			return "waitflont";
		default:
			return name;
		}
	}
}
