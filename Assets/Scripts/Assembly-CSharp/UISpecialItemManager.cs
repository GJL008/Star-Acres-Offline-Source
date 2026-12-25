using DynamicAtlas;
using UnityEngine;

public class UISpecialItemManager : MonoBehaviour
{
	public exSprite m_GetItem;

	public exSpriteBorder m_CounterBase;

	public TextMeshHelper m_ItemCountText;

	public int m_MoneyCount = -1;

	public bool m_AddDummyMoneyFlag;

	private void Start()
	{
	}

	private void Update()
	{
		if (m_GetItem != null && m_GetItem.IsLoadComplete())
		{
			DynamicSpriteManager.NotifyBlitComplete(m_GetItem);
			m_GetItem.GetComponent<Renderer>().enabled = true;
		}
	}

	public void SetItem(ItemList item, int itemCount, int animationType)
	{
		m_GetItem.CancelLoad();
		SpriteUtility.SetItemSprite(m_GetItem, item);
		m_GetItem.LoadDynamicSprite();
		if (m_GetItem.atlas != null && !m_GetItem.atlas.dynamic && m_GetItem.meshFilter.mesh == null)
		{
			m_GetItem.meshFilter.mesh = new Mesh();
		}
		m_GetItem.GetComponent<Renderer>().enabled = false;
		ItemListParam.InnerClass innerClass = GameController.sInstance.m_ItemList.Param[(int)item];
		int eventId = innerClass.EventId;
		if (itemCount > 1)
		{
			m_CounterBase.gameObject.SetActive(true);
			int num = itemCount.ToString().Length - 3;
			m_CounterBase.width = 120f + ((num <= 0) ? 0f : ((float)num * 20f));
			m_ItemCountText.SetText(itemCount.ToString());
		}
		else
		{
			m_CounterBase.gameObject.SetActive(false);
		}
		GetComponent<Animation>().Play("GetSpecialItemBox_" + animationType);
		base.transform.Find("PresentFuta").GetComponent<Animation>().Play("GetSpecialItemFuta_" + animationType);
		if (eventId > 0)
		{
			int num2 = eventId;
			if (num2 == 1)
			{
				m_CounterBase.gameObject.SetActive(false);
				base.transform.Find("Item").GetComponent<Animation>().Play("GetEventCurrency_" + animationType);
				EventController.AddEventCurrency(eventId, itemCount);
				UIController.SetEventCurrency(eventId);
				WebRequest.sInstance.sendGetEventCurrencyActionLog(eventId, itemCount);
			}
			else
			{
				m_CounterBase.gameObject.SetActive(false);
				base.transform.Find("Item").GetComponent<Animation>().Play("GetEventCurrency_" + animationType);
				WebRequest.sInstance.sendGetEventCurrencyActionLog(eventId, itemCount, EventCurrencyType.ORDER);
			}
		}
		else if (FlowerBedSettingsUtil.I.FlowerSeedList.Contains(item))
		{
			m_CounterBase.gameObject.SetActive(false);
			base.transform.Find("Item").GetComponent<Animation>().Play("GetSpecialItem_" + animationType);
		}
		else
		{
			base.transform.Find("Item").GetComponent<Animation>().Play("GetSpecialItem_" + animationType);
		}
		if (item == ItemList.COIN)
		{
			m_MoneyCount = itemCount;
		}
	}

	public void PlaySound()
	{
		if (m_MoneyCount > 0)
		{
			if (!m_AddDummyMoneyFlag)
			{
				m_AddDummyMoneyFlag = true;
				PlayerController.AddDummyMoney(m_MoneyCount);
			}
		}
		else
		{
			EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.BarnEnter);
		}
	}

	public void DestroyThis()
	{
		Object.Destroy(base.gameObject);
	}
}
