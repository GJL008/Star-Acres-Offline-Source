using System.Collections.Generic;
using UnityEngine;

public class GachapinSettings
{
	private const string EVENT_NAME = "PKIDS";

	public const int MAX_VISITOR_COUNT = 1;

	public const int ENABLE_LEVEL = 11;

	public const int MAX_SKIP_COUT = 12;

	public const int DEFAULT_REVISIT_TIME_BYEBYE = 3900;

	public const int DEFAULT_REVISIT_TIME_CLEAR = 3600;

	public const int MIN_REVISIT_TIME_BYEBYE = 300;

	public const int MIN_REVISIT_TIME_CLEAR = 3;

	public const int SHORT_TIME = 300;

	public const float COIN_INCREASE_MAX_RATE = 1f;

	public const float COIN_INCREASE_MIN_RATE = 1f;

	private static GachapinSettings m_Instance = null;

	private static readonly HashSet<ItemList> BonusDecoparts = new HashSet<ItemList>
	{
		ItemList.PKIDSSTAGE,
		ItemList.PKIDSSWING,
		ItemList.PKIDSFOUNTAIN,
		ItemList.PKIDSGACHAHOUSE,
		ItemList.PKIDSGACHASLIDE,
		ItemList.PKIDSGACHASTATUE,
		ItemList.PKIDSGACHADOLL,
		ItemList.PKIDSGACHATRAMPOLINE,
		ItemList.PKIDSGACHASOFA,
		ItemList.PKIDSCHALLENGE,
		ItemList.PKIDSGACHABALLOON,
		ItemList.PKIDSGACHATILE,
		ItemList.PKIDSGACHAFENCE
	};

	private static readonly HashSet<ItemList> RequireDecoparts = new HashSet<ItemList> { ItemList.PKIDSFLAG };

	public static GachapinSettings I
	{
		get
		{
			return GetInstance();
		}
	}

	private GachapinSettings()
	{
	}

	private static GachapinSettings GetInstance()
	{
		if (m_Instance == null)
		{
			m_Instance = new GachapinSettings();
		}
		return m_Instance;
	}

	public bool IsGachapinDecoparts(ItemList item)
	{
		foreach (ItemList bonusDecopart in BonusDecoparts)
		{
			if (bonusDecopart == item)
			{
				return true;
			}
		}
		return false;
	}

	public string GetEventName()
	{
		return "PKIDS";
	}

	public SoundManager.SE GetSEOpenOrderDialog()
	{
		float value = Random.value;
		if (value < 0.5f)
		{
			return SoundManager.SE.gachaname1;
		}
		return SoundManager.SE.gachaname2;
	}

	public SoundManager.SE GetSEClearOrder()
	{
		float value = Random.value;
		if (value < 0.25f)
		{
			return SoundManager.SE.gachathanks1;
		}
		if (value < 0.5f)
		{
			return SoundManager.SE.gachathanks2;
		}
		if (value < 0.75f)
		{
			return SoundManager.SE.gachaglad1;
		}
		return SoundManager.SE.gachaglad2;
	}

	public SoundManager.SE GetSEByeByeOrder()
	{
		float value = Random.value;
		if (value < 0.5f)
		{
			return SoundManager.SE.gachaseeya1;
		}
		return SoundManager.SE.gachaseeya2;
	}

	public SoundManager.SE GetSESkipTime()
	{
		float value = Random.value;
		if (value < 0.125f)
		{
			return SoundManager.SE.gachayahho1;
		}
		if (value < 0.25f)
		{
			return SoundManager.SE.gachayahho2;
		}
		if (value < 0.375f)
		{
			return SoundManager.SE.gachayeah1;
		}
		if (value < 0.5f)
		{
			return SoundManager.SE.gachayeah2;
		}
		if (value < 0.625f)
		{
			return SoundManager.SE.gachawai1;
		}
		if (value < 0.75f)
		{
			return SoundManager.SE.gachawai2;
		}
		if (value < 0.875f)
		{
			return SoundManager.SE.gachayatta1;
		}
		return SoundManager.SE.gachayatta2;
	}

	public SoundManager.SE GetTapSEInOrderDialog()
	{
		float value = Random.value;
		if (value < 0.25f)
		{
			return SoundManager.SE.gachanyanko1;
		}
		if (value < 0.5f)
		{
			return SoundManager.SE.gachanyanko2;
		}
		if (value < 0.75f)
		{
			return SoundManager.SE.gachanya1;
		}
		return SoundManager.SE.gachanya2;
	}

	public SoundManager.SE GetTapSEOutOrderDialog()
	{
		float value = Random.value;
		if (value < 0.5f)
		{
			return SoundManager.SE.gachabusy1;
		}
		return SoundManager.SE.gachabusy2;
	}

	public int GetByeByeTime()
	{
		return Mathf.Max(3900 - 300 * GetEnableSkipCount(), 300);
	}

	public int GetClearTime()
	{
		return Mathf.Max(3600 - 300 * GetEnableSkipCount(), 3);
	}

	public int GetEnableSkipCount()
	{
		return Mathf.Min(12, GetBonusDecoCount());
	}

	private int GetBonusDecoCount()
	{
		int num = 0;
		foreach (ItemList bonusDecopart in BonusDecoparts)
		{
			if (0 < PlayerController.GetItemCount(bonusDecopart) || 0 < PlayerController.GetCountInBox(bonusDecopart) || MapController.IsSetUp(bonusDecopart))
			{
				num++;
			}
		}
		return num;
	}

	public bool CanAppearEventCharacter()
	{
		foreach (ItemList requireDecopart in RequireDecoparts)
		{
			if (MapController.IsSetUp(requireDecopart))
			{
				return true;
			}
		}
		return false;
	}
}
