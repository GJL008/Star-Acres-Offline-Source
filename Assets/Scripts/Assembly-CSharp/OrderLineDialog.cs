using System.Collections.Generic;
using UnityEngine;

public class OrderLineDialog : DialogBase
{
	private const int MAX_ORDER_LINE_MENU_CAT_COUNT = 17;

	private const int ORDER_MENU_IN = 3;

	private const float CHILD_POSITION = 380f;

	[SerializeField]
	private OrderLineMenuCat m_OrderLineMenuCatPrefab;

	private LegacyParticleEmitter[] m_ParticleEmitters;

	public List<OrderLineMenuCat> m_NormalOrder;

	public OrderLineMenuFunassyi m_FunaOrder;

	public OrderLineMenuGachapin m_GachapinOrder;

	public OrderLineMenuMukku m_MukkuOrder;

	private new void Awake()
	{
		m_ParticleEmitters = base.transform.GetComponentsInChildren<LegacyParticleEmitter>();
	}

	public void TextureRelease()
	{
		_UnloadTexture();
	}

	public override void ButtonReleased(ButtonManager iButton)
	{
		switch (iButton.name)
		{
		case "CloseButton":
			UIController.CloseDialog(base.name);
			break;
		}
	}

	protected override void StartOpen()
	{
		Debug.Log("StartOpen SwitchEmmitter");
		SetOrderLineDialog(ShopLineManager.sInstance);
		m_ScrollObj.transform.localPosition = new Vector3(0f, 0f, -1f);
		SwitchEmmitter(true);
	}

	protected override void Open()
	{
	}

	protected override void FinishOpen()
	{
	}

	protected override void Opened()
	{
		CheckTouch();
		UpdateReverb();
		OverLimitCheck();
	}

	protected override void StartClose()
	{
	}

	protected override void Close()
	{
	}

	protected override void FinishClose()
	{
		ShopOrderDialog dialog = UIController.GetDialog<ShopOrderDialog>("DialogShopOrder");
		if (dialog.gameObject.activeSelf && dialog.m_SelectCatName != string.Empty)
		{
			Singleton<DialogManager>.I.ForefrontPanel = dialog;
		}
		SwitchEmmitter(false);
		base.gameObject.SetActive(false);
	}

	private void SwitchEmmitter(bool visible)
	{
		LegacyParticleEmitter[] particleEmitters = m_ParticleEmitters;
		foreach (LegacyParticleEmitter particleEmitter in particleEmitters)
		{
			particleEmitter.emit = visible;
		}
	}

	public void SetOrderLineDialog(ShopLineManager lineMng)
	{
		if (FriendIslandController.In())
		{
			return;
		}
		bool flag = EventController.IsFunassyiOrderEventEnable();
		bool flag2 = EventController.IsPKidsOrderEventEnable();
		int count = lineMng.m_VisitCats.Count;
		int count2 = lineMng.m_CatWaitTimeList.Count;
		int num = (flag ? lineMng.m_VisitFunas.Count : 0);
		int num2 = (flag ? lineMng.m_FunaWaitTimeList.Count : 0);
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		if (flag2 && (GachapinSettings.I.CanAppearEventCharacter() || lineMng.m_VisitGachapins.Count == 1))
		{
			num3 = lineMng.m_VisitGachapins.Count;
			num4 = lineMng.m_WaitGachapins.Count;
		}
		if (flag2 && (MukkuSettings.I.CanAppearEventCharacter() || lineMng.m_VisitMukkus.Count == 1))
		{
			num5 = lineMng.m_VisitMukkus.Count;
			num6 = lineMng.m_WaitMukkus.Count;
		}
		if (flag)
		{
			m_FunaOrder.gameObject.SetActive(true);
			m_FunaOrder.transform.localScale = Vector3.one;
			if (lineMng.m_VisitFunas.Count == 1)
			{
				m_FunaOrder.transform.localPosition = Vector3.zero;
				OrderShopCharaManager component = lineMng.m_VisitFunas[0].GetComponent<OrderShopCharaManager>();
				if (component.m_CharaState == OrderShopCharaManager.State.WAITSHOP)
				{
					m_FunaOrder.SetOrderLineMenu(component);
				}
				else
				{
					m_FunaOrder.SetOrderLineMove();
				}
			}
			else
			{
				m_FunaOrder.transform.localPosition = new Vector3((float)count * 380f, 0f, 0f);
				m_FunaOrder.SetOrderLineWait(0, lineMng.m_FunaWaitTimeList[0].Key, lineMng.m_FunaWaitTimeList[0].Value, FunassyiSettings.I.GetEnableSkipCount());
			}
		}
		else
		{
			m_FunaOrder.gameObject.SetActive(false);
		}
		if (flag2)
		{
			if (GachapinSettings.I.CanAppearEventCharacter() || lineMng.m_VisitGachapins.Count == 1)
			{
				m_GachapinOrder.gameObject.SetActive(true);
				m_GachapinOrder.transform.localScale = Vector3.one;
				if (lineMng.m_VisitGachapins.Count == 1)
				{
					m_GachapinOrder.transform.localPosition = Vector3.zero;
					OrderShopCharaManager component2 = lineMng.m_VisitGachapins[0].GetComponent<OrderShopCharaManager>();
					if (component2.m_CharaState == OrderShopCharaManager.State.WAITSHOP)
					{
						m_GachapinOrder.SetOrderLineMenu(component2);
					}
					else
					{
						m_GachapinOrder.SetOrderLineMove();
					}
				}
				else
				{
					if (lineMng.m_VisitMukkus.Count == 1)
					{
						m_GachapinOrder.transform.localPosition = new Vector3((float)(count + 1) * 380f, 0f, 0f);
					}
					else
					{
						m_GachapinOrder.transform.localPosition = new Vector3((float)count * 380f, 0f, 0f);
					}
					if (lineMng.m_GachapinsWaitTimeList.Count > 0)
					{
						m_GachapinOrder.SetOrderLineWait(0, lineMng.m_GachapinsWaitTimeList[0].Key, lineMng.m_GachapinsWaitTimeList[0].Value, GachapinSettings.I.GetEnableSkipCount());
					}
					else
					{
						m_GachapinOrder.gameObject.SetActive(false);
					}
				}
			}
			else
			{
				m_GachapinOrder.gameObject.SetActive(false);
			}
			if (MukkuSettings.I.CanAppearEventCharacter() || lineMng.m_VisitMukkus.Count == 1)
			{
				m_MukkuOrder.gameObject.SetActive(true);
				m_MukkuOrder.transform.localScale = Vector3.one;
				if (lineMng.m_VisitMukkus.Count == 1)
				{
					if (lineMng.m_VisitGachapins.Count == 1)
					{
						m_MukkuOrder.transform.localPosition = new Vector3(380f, 0f, 0f);
					}
					else
					{
						m_MukkuOrder.transform.localPosition = Vector3.zero;
					}
					OrderShopCharaManager component3 = lineMng.m_VisitMukkus[0].GetComponent<OrderShopCharaManager>();
					if (component3.m_CharaState == OrderShopCharaManager.State.WAITSHOP)
					{
						m_MukkuOrder.SetOrderLineMenu(component3);
					}
					else
					{
						m_MukkuOrder.SetOrderLineMove();
					}
				}
				else if (lineMng.m_MukkusWaitTimeList.Count > 0)
				{
					m_MukkuOrder.transform.localPosition = new Vector3((float)(count + 1) * 380f, 0f, 0f);
					m_MukkuOrder.SetOrderLineWait(0, lineMng.m_MukkusWaitTimeList[0].Key, lineMng.m_MukkusWaitTimeList[0].Value, MukkuSettings.I.GetEnableSkipCount());
				}
				else
				{
					m_MukkuOrder.gameObject.SetActive(false);
				}
			}
			else
			{
				m_MukkuOrder.gameObject.SetActive(false);
			}
		}
		else
		{
			m_GachapinOrder.gameObject.SetActive(false);
			m_MukkuOrder.gameObject.SetActive(false);
		}
		for (int i = 0; i < 17; i++)
		{
			if (m_NormalOrder.Count < i + 1)
			{
				m_NormalOrder.Add(InstantiateOrderLineMenuCat());
			}
			if (i < count2 + count)
			{
				m_NormalOrder[i].gameObject.SetActive(true);
				m_NormalOrder[i].transform.localScale = Vector3.one;
				if (i < count)
				{
					m_NormalOrder[i].transform.localPosition = new Vector3((float)(i + num + num3 + num5) * 380f, 0f, 0f);
					OrderShopCharaManager component4 = lineMng.m_VisitCats[i].GetComponent<OrderShopCharaManager>();
					if (component4.m_CharaState == OrderShopCharaManager.State.WAITSHOP)
					{
						m_NormalOrder[i].SetOrderLineMenu(component4);
					}
					else
					{
						m_NormalOrder[i].SetOrderLineMove();
					}
				}
				else
				{
					m_NormalOrder[i].transform.localPosition = new Vector3((float)(i + num + num2 + num3 + num4 + num5 + num6) * 380f, 0f, 0f);
					int num7 = i - lineMng.m_VisitCats.Count;
					if (num7 <= lineMng.m_CatWaitTimeList.Count)
					{
						m_NormalOrder[i].SetOrderLineWait(num7, lineMng.m_CatWaitTimeList[num7], 300L);
					}
				}
			}
			else if (i < m_NormalOrder.Count)
			{
				m_NormalOrder[i].gameObject.SetActive(false);
			}
		}
		int num8 = count + count2 + num + num2 + num3 + num4 + num5 + num6 - 3;
		if (0 < num8)
		{
			SetLimit((float)num8 * 380f * -1f);
		}
		else
		{
			SetLimit(0f);
		}
	}

	private OrderLineMenuCat InstantiateOrderLineMenuCat()
	{
		GameObject gameObject = Object.Instantiate(m_OrderLineMenuCatPrefab.gameObject);
		Transform transform = gameObject.transform;
		transform.parent = m_ScrollObj.transform;
		transform.localPosition = Vector3.zero;
		transform.localScale = Vector3.one;
		transform.name = transform.name.Replace("(Clone)", string.Empty);
		return transform.GetComponent<OrderLineMenuCat>();
	}

	public override bool IsMoneyEnable()
	{
		return false;
	}
}
