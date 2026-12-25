using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class RockManager : MonoBehaviour
{
	public enum RockType
	{
		OBSTRACLE = 0,
		STAR = 1
	}

	public enum RockState
	{
		NONE = 0,
		DESTROING = 1
	}

	private RockState m_RockState;

	private bool m_DestroyFlag;

	private PresentItemType m_PresentType;

	public ObjectManager m_ObjectManager;

	public exSprite m_ThisSprite;

	public GameObject m_Particle;

	public GameObject m_NetworkPresent;

	public GameObject m_LocalPresent;

	public ItemIconSprite m_LocalItem;

	public RockType m_RockType;

	public GameObject m_RockStarGetItem;

	public int m_RockStarId;

	public bool m_IsBroken;

	public bool m_IsNetworkPresent;

	public ItemList m_RockStarItem = ItemList.YELLOWTILE;

	public int m_RockStarItemCount;

	private Dictionary<PresentItemType, float> m_PresentRate = new Dictionary<PresentItemType, float>
	{
		{
			PresentItemType.SPECIALPRESENT,
			0f
		},
		{
			PresentItemType.PRODUCT,
			0f
		},
		{
			PresentItemType.DECOPART,
			1f
		}
	};

	public GameObject m_GetUIItem;

	public GameObject m_GetUICoin;

	public ItemList m_PresentItem;

	public int m_PresentItemCount;

	private void Start()
	{
	}

	private void Update()
	{
		if (m_DestroyFlag)
		{
			m_ThisSprite.color = new Color(m_ThisSprite.color.r, m_ThisSprite.color.g, m_ThisSprite.color.b, Mathf.Lerp(m_ThisSprite.color.a, 0f, 0.1f));
			if (m_ThisSprite.color.a < 0.01f)
			{
				TouchController.m_TouchableFlag = true;
				Object.Destroy(base.gameObject);
			}
		}
	}

	public void SettingRockStar()
	{
		if (m_IsBroken)
		{
			SpriteUtility.SetSpriteFromName(m_ThisSprite, "field_starInseki01");
			m_NetworkPresent.SetActive(m_IsNetworkPresent);
			m_LocalPresent.SetActive(!m_IsNetworkPresent);
			if (!m_IsNetworkPresent)
			{
				m_LocalItem.GetComponent<exSprite>().color = Color.white;
				m_LocalItem.SetSprite(m_RockStarItem);
				m_LocalItem.SetEnabled(false);
			}
		}
	}

	public void SetItem(RockstarMasterModel result, int uniqueId)
	{
		m_RockStarId = uniqueId;
		ChooseItem(result.itemList);
		if (m_RockStarItem != ItemList.NONE)
		{
			m_LocalItem.GetComponent<exSprite>().color = Color.white;
			m_LocalItem.SetSprite(m_RockStarItem);
			m_LocalItem.SetEnabled(false);
		}
	}

	private void ChooseItem(List<RockstarItemModel> itemList)
	{
		int num = 0;
		foreach (RockstarItemModel item in itemList)
		{
			num += item.weight;
		}
		int num2 = Random.Range(0, num);
		int num3 = 0;
		RockstarItemModel rockstarItem;
		foreach (RockstarItemModel item2 in itemList)
		{
			rockstarItem = item2;
			num3 += rockstarItem.weight;
			if (num2 >= num3)
			{
				continue;
			}
			ItemListParam itemList2 = GameController.sInstance.m_ItemList;
			foreach (ItemList item3 in from c in itemList2.Param
				where c.ObjectId == rockstarItem.id
				select c.ObjectName)
			{
				Debug.Log(item3);
				m_RockStarItem = item3;
			}
			m_RockStarItemCount = rockstarItem.count;
			break;
		}
	}

	public void DestroyReserve()
	{
		if (m_RockType == RockType.STAR)
		{
			m_IsBroken = true;
			AchievementController.sInstance.CountUp("TOTAL_DESTORY_STAR_METEO");
		}
		else
		{
			MapController.SetObjectType(m_ObjectManager.m_MapId, 1, -1004, m_ObjectManager, string.Empty);
		}
	}

	public void DestroyStart()
	{
		StartCoroutine(CreateExpStar());
		ChangeSprite();
		EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.RockRemove);
		if (m_RockType != RockType.STAR)
		{
			RemoveRock();
		}
	}

	public void SetDestroy()
	{
		SetState(RockState.DESTROING);
		MeshCollider component = base.transform.GetComponent<MeshCollider>();
		if (component != null)
		{
			component.enabled = false;
		}
		if (m_RockType == RockType.STAR)
		{
			GameController.SetStarRockTime(GameController.GetNowTime());
		}
	}

	public void RemoveRock()
	{
		int num = 0;
		num = m_ObjectManager.m_MapId;
		MapController.SetObjectType(num, 1, -1, m_ObjectManager, string.Empty);
		StartCoroutine(DestroyFlagSet());
	}

	private void SetState(RockState state)
	{
		m_RockState = state;
	}

	public RockState GetState()
	{
		return m_RockState;
	}

	public void ChangeSprite()
	{
		if (m_RockType == RockType.OBSTRACLE)
		{
			SpriteUtility.SetSpriteFromName(m_ThisSprite, "bg_rock_break02");
		}
		else if (m_RockType == RockType.STAR)
		{
			SpriteUtility.SetSpriteFromName(m_ThisSprite, "field_starInseki01");
			m_NetworkPresent.SetActive(m_IsNetworkPresent);
			m_LocalPresent.SetActive(!m_IsNetworkPresent);
		}
	}

	public void CreateParticle()
	{
		GameObject gameObject = Object.Instantiate(m_Particle);
		gameObject.transform.parent = m_ThisSprite.transform;
		gameObject.transform.localPosition = new Vector3(0f, 1f, -1f);
	}

	private IEnumerator DestroyFlagSet()
	{
		yield return new WaitForSeconds(1f);
		m_DestroyFlag = true;
	}

	private IEnumerator CreateExpStar()
	{
		for (int i = 0; i < 5; i++)
		{
			yield return new WaitForSeconds(0.1f);
			GameController.CreateExpStar(base.gameObject, (m_RockType != RockType.OBSTRACLE) ? ItemList.ROCKSTAR : ItemList.ROCK);
		}
	}

	public void GetRockStarItem()
	{
		ItemListParam itemList = GameController.sInstance.m_ItemList;
		if (m_RockStarItem == ItemList.NONE)
		{
			float value = Random.value;
			m_RockStarItem = ((value < 0.3f) ? ItemList.YELLOWTILE : ((!(value < 0.6f)) ? ItemList.REDTILE : ItemList.BLUETILE));
			m_RockStarItemCount = 1;
			PlayerController.AddBoxItemList(m_RockStarItem, m_RockStarItemCount);
		}
		else if (m_RockStarItemCount != 0 && (itemList.Param[(int)m_RockStarItem].ShopType == ShopType.DECORATION || itemList.Param[(int)m_RockStarItem].ShopType == ShopType.NONSEASON || itemList.Param[(int)m_RockStarItem].ShopType == ShopType.SEASON))
		{
			PlayerController.AddBoxItemList(m_RockStarItem, m_RockStarItemCount);
		}
		else
		{
			float value2 = Random.value;
			m_RockStarItem = ((value2 < 0.3f) ? ItemList.YELLOWTILE : ((!(value2 < 0.6f)) ? ItemList.REDTILE : ItemList.BLUETILE));
			m_RockStarItemCount = 1;
			PlayerController.AddBoxItemList(m_RockStarItem, m_RockStarItemCount);
		}
		ItemListParam.InnerClass itemParam = GameController.GetItemParam(m_RockStarItem);
		WebRequest.sInstance.sendRockStarActionLog(itemParam.ObjectId, m_RockStarItemCount);
		GetRockStarSpecialItem(m_RockStarItem, 1);
	}

	public PresentItemType GetPresentType()
	{
		return m_PresentType;
	}

	public void GetRockStarSpecialItem(ItemList getItem, int getCount)
	{
		m_NetworkPresent.gameObject.SetActive(false);
		m_PresentItem = getItem;
		m_PresentItemCount = getCount;
		UIController.OpenRockStarItemDialog(this);
		RemoveRock();
		m_LocalPresent.gameObject.SetActive(false);
		m_NetworkPresent.gameObject.SetActive(false);
	}
}
