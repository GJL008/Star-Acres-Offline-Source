using System.Collections.Generic;
using UnityEngine;

public class MukkuSettings : MonoBehaviour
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

	private static MukkuSettings m_Instance = null;

	private static readonly HashSet<ItemList> BonusDecoparts = new HashSet<ItemList>
	{
		ItemList.PKIDSSTAGE,
		ItemList.PKIDSSWING,
		ItemList.PKIDSFOUNTAIN,
		ItemList.PKIDSMUKKUHOUSE,
		ItemList.PKIDSMUKKUSLIDE,
		ItemList.PKIDSMUKKUSTATUE,
		ItemList.PKIDSMUKKUDOLL,
		ItemList.PKIDSMUKKUTRAMPOLINE,
		ItemList.PKIDSMUKKUSOFA,
		ItemList.PKIDSMUKKUCAR,
		ItemList.PKIDSMUKKUWINDMILL,
		ItemList.PKIDSMUKKUBALLOON,
		ItemList.PKIDSMUKKUTILE,
		ItemList.PKIDSMUKKUFENCE
	};

	private static readonly HashSet<ItemList> RequireDecoparts = new HashSet<ItemList> { ItemList.PKIDSFLAG };

	public static MukkuSettings I
	{
		get
		{
			return GetInstance();
		}
	}

	private MukkuSettings()
	{
	}

	private static MukkuSettings GetInstance()
	{
		if (m_Instance == null)
		{
			m_Instance = new MukkuSettings();
		}
		return m_Instance;
	}

	public bool IsMukkuDecoparts(ItemList item)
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
			return SoundManager.SE.mukuname1;
		}
		return SoundManager.SE.mukuname2;
	}

	public SoundManager.SE GetSEClearOrder()
	{
		float value = Random.value;
		if (value < 0.25f)
		{
			return SoundManager.SE.mukuthanks1;
		}
		if (value < 0.5f)
		{
			return SoundManager.SE.mukuthanks2;
		}
		if (value < 0.75f)
		{
			return SoundManager.SE.mukuglad1;
		}
		return SoundManager.SE.mukuglad2;
	}

	public SoundManager.SE GetSEByeByeOrder()
	{
		float value = Random.value;
		if (value < 0.5f)
		{
			return SoundManager.SE.mukusad1;
		}
		return SoundManager.SE.mukusad2;
	}

	public SoundManager.SE GetSESkipTime()
	{
		float value = Random.value;
		if (value < 0.125f)
		{
			return SoundManager.SE.mukufantastic1;
		}
		if (value < 0.25f)
		{
			return SoundManager.SE.mukufantastic2;
		}
		if (value < 0.375f)
		{
			return SoundManager.SE.mukuwai1;
		}
		if (value < 0.5f)
		{
			return SoundManager.SE.mukuwai2;
		}
		if (value < 0.625f)
		{
			return SoundManager.SE.mukuyatta1;
		}
		if (value < 0.75f)
		{
			return SoundManager.SE.mukuyatta2;
		}
		if (value < 0.875f)
		{
			return SoundManager.SE.mukuyeah1;
		}
		return SoundManager.SE.mukuyeah2;
	}

	public SoundManager.SE GetTapSEInOrderDialog()
	{
		float value = Random.value;
		if (value < 0.25f)
		{
			return SoundManager.SE.mukunyanko1;
		}
		if (value < 0.5f)
		{
			return SoundManager.SE.mukunyanko2;
		}
		if (value < 0.75f)
		{
			return SoundManager.SE.mukunya1;
		}
		return SoundManager.SE.mukunya2;
	}

	public SoundManager.SE GetTapSEOutOrderDialog()
	{
		float value = Random.value;
		if (value < 0.5f)
		{
			return SoundManager.SE.mukubusy1;
		}
		return SoundManager.SE.mukubusy2;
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
