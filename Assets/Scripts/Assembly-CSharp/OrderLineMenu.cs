using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OrderLineMenu : MonoBehaviour
{
	public int m_OrderId;

	[SerializeField]
	private TextMeshHelper m_TimerTextMesh;

	[SerializeField]
	private exSpriteBorder m_TimerMeter;

	[SerializeField]
	private GameObject m_ShortageButton;

	public exSpriteAnimation m_CatAnimation;

	public Transform m_CatOptionList;

	public bool m_TimeCountFlag;

	public long m_RevisitTime;

	public long m_RevisitMaxTime = 300L;

	protected List<ItemList> m_OrderItem = new List<ItemList>();

	protected List<int> m_OrderItemCount = new List<int>();

	protected Color NORMAL_TEXT_COLOR = new Color(0.596f, 0.525f, 0.443f);

	protected Color NORMAL_OUTLINE_COLOR = Color.clear;

	protected Color NORMAL_TITLE_COLOR = new Color(0.757f, 0.714f, 0.647f);

	protected Color NORMAL_PAPER_COLOR = Color.white;

	protected Color INCREASE_TEXT_COLOR = new Color(1f, 0.267f, 0.447f);

	protected Color DEFAULT_SHOP_LABEL_COLOR_BLUE = new Color(77f / 255f, 196f / 255f, 1f, 1f);

	protected Color DEFAULT_SHOP_LABEL_COLOR_RED = new Color(1f, 98f / 255f, 146f / 255f, 1f);

	protected Color EVENT_SHOP_LABEL_COLOR = new Color(1f, 150f / 255f, 72f / 255f, 1f);

	protected bool m_MovingFlag;

	protected OrderShopCharaManager m_Manager;

	protected int m_WaitId = -1;

	private bool m_FlashFlag;

	public exSpriteAnimation m_FlashAnimation;

	public exGUIBorder m_NormalMemoBorder;

	public exGUIBorder m_SpecialMemoBorder;

	public virtual void ButtonReleased(ButtonManager iButton)
	{
	}

	protected void Update()
	{
		if (m_TimeCountFlag)
		{
			long diffTime = GetDiffTime();
			float num = (float)(m_RevisitMaxTime - diffTime) / (float)m_RevisitMaxTime;
			m_TimerMeter.scale = new Vector2((!(num < 1f)) ? 1f : num, 1f);
			m_TimerTextMesh.SetText(GameController.sInstance.ConvertTimer((int)diffTime));
			if (diffTime <= 0)
			{
				m_TimerTextMesh.SetText(GameString.GetString("ORDERLINEMOVE"));
				m_ShortageButton.SetActive(false);
				m_TimeCountFlag = false;
				m_MovingFlag = true;
				m_WaitId = -1;
			}
		}
	}

	private IEnumerator FlashAnimation()
	{
		m_FlashFlag = true;
		yield return new WaitForSeconds(Random.Range(0.5f, 3f));
		m_FlashAnimation.gameObject.SetActive(true);
		m_FlashAnimation.Play("FlashAnimation");
		yield return new WaitForSeconds(0.4f);
		m_FlashAnimation.gameObject.SetActive(false);
		m_FlashFlag = false;
	}

	public long GetDiffTime()
	{
		return -GameController.GetDiffTime(m_RevisitTime);
	}

	public virtual void SkipTime()
	{
	}

	public virtual void SkipTimeAll()
	{
	}

	public virtual void SendSkipTimeActionLog(bool isSkipAll, string useRuby)
	{
	}

	public virtual void SetOrderLineMenu(OrderShopCharaManager order)
	{
	}

	public void SetOrderLineWait(int id, long revisitTime, long maxRevisitTime)
	{
		m_WaitId = id;
		m_RevisitTime = revisitTime;
		m_RevisitMaxTime = maxRevisitTime;
		m_TimeCountFlag = true;
		m_MovingFlag = false;
		m_ShortageButton.SetActive(true);
		foreach (Transform item in base.transform)
		{
			switch (item.name)
			{
			case "Lines":
			case "MemoTitle":
			case "Timer":
				item.gameObject.SetActive(true);
				break;
			default:
				item.gameObject.SetActive(false);
				break;
			}
		}
		GetComponent<exSpriteBorder>().color = new Color(1f, 1f, 1f, 0.5f);
	}

	public void SetOrderLineMove()
	{
		m_TimeCountFlag = false;
		m_MovingFlag = true;
		m_ShortageButton.SetActive(false);
		foreach (Transform item in base.transform)
		{
			switch (item.name)
			{
			case "Lines":
			case "MemoTitle":
			case "Timer":
				item.gameObject.SetActive(true);
				break;
			default:
				item.gameObject.SetActive(false);
				break;
			}
		}
		m_TimerMeter.scale = Vector2.one;
		m_TimerTextMesh.SetText(GameString.GetString("ORDERLINEMOVE"));
		GetComponent<exSpriteBorder>().color = new Color(1f, 1f, 1f, 0.5f);
	}

	private bool IsFlowerBedOrder(ItemList item)
	{
		ItemListParam.InnerClass item2;
		if (GameController.TryGetItemByName(item.ToString(), out item2))
		{
			return item2.ShopType == ShopType.FLOWER;
		}
		return false;
	}

	protected void SetUpItem(Transform child, int i)
	{
		child.gameObject.SetActive(true);
		child.GetComponent<ItemIconSprite>().SetSprite(m_OrderItem[i]);
		child.Find("Count").GetComponent<TextMeshHelper>().SetText(m_OrderItemCount[i].ToString());
		child.Find("Check").gameObject.SetActive(PlayerController.GetItemCount(m_OrderItem[i]) >= m_OrderItemCount[i]);
	}
}
