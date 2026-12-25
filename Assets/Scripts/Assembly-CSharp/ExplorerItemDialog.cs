using System.Collections.Generic;
using UnityEngine;

public class ExplorerItemDialog : DialogBase
{
	public GameObject m_OpenSandbag;

	public GameObject m_CloseSandbag;

	public List<ItemIconSprite> m_ItemSprites;

	public Transform m_Crackers;

	public BoxCollider m_CloseButton;

	public List<TextMeshHelper> m_ItemCountFonts;

	public List<exSpriteBorder> m_ItemCountBgs;

	public ItemIconSprite m_SpecialPresentSprite;

	public TextMeshHelper m_SpecialPresentCountFont;

	public exSpriteBorder m_SpecialPresentCountBg;

	private List<ItemList> m_Items;

	private int m_ItemCount;

	private int m_KeyCount;

	private Dictionary<ItemList, int> m_PopItem;

	protected override void StartOpen()
	{
		m_CloseButton.enabled = false;
		CloseSandbag();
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
	}

	protected override void StartClose()
	{
	}

	protected override void Close()
	{
	}

	protected override void FinishClose()
	{
		CloseSandbag();
		base.gameObject.SetActive(false);
		if (!TutorialController.IsTutorialEnd("LetsExplorer"))
		{
			Tutorial_LetsExplorer.OnTapSandbag();
		}
	}

	public override void ButtonReleased(ButtonManager iButton)
	{
		switch (iButton.name)
		{
		case "CloseButton":
			if (!m_CloseButton.enabled)
			{
				break;
			}
			foreach (ItemList item in m_Items)
			{
				switch (item)
				{
				case ItemList.COIN:
					PlayerController.AddDummyMoney(m_ItemCount);
					break;
				case ItemList.RUBY:
					WebRequest.sInstance.GetUserData(null, null, true);
					break;
				}
			}
			UIController.CloseDialog(base.name);
			HideClackerParticle();
			break;
		}
	}

	public void SetItemInfo(ExplorerManager explorer)
	{
		ResetItem();
		m_Items = explorer.m_DeliverableItems;
		m_KeyCount = m_Items.Count;
		m_PopItem = new Dictionary<ItemList, int>();
		foreach (ItemList item in m_Items)
		{
			if (m_PopItem.ContainsKey(item))
			{
				Dictionary<ItemList, int> popItem;
				Dictionary<ItemList, int> dictionary = (popItem = m_PopItem);
				ItemList key2;
				ItemList key = (key2 = item);
				int num = popItem[key2];
				dictionary[key] = num + 1;
			}
			else
			{
				m_PopItem.Add(item, 1);
			}
		}
		if (m_PopItem != null || explorer.m_ExplorerItem != ItemList.NONE)
		{
			WebRequest.sInstance.sendExplorerActionLog(m_PopItem, explorer.m_ExplorerItem, PlayerController.GetItemCount(explorer.m_ExplorerItem), ExplorerController.GetLotteryRubyCount());
			if (EventController.IsExplorerPointEventEnable())
			{
				if (ExplorerPointEventController.I.IsNewEvent(EventController.EXPLORER_POINT_EVENT.key))
				{
					ExplorerPointEventController.I.Initialize(EventController.EXPLORER_POINT_EVENT.key);
				}
				int point = ExplorerPointEventController.I.ChangeToPoint(m_PopItem);
				WebRequest.sInstance.sendExplorerPointEventActionLog(m_PopItem, point);
				ExplorerPointEventController.I.AddPoint(EventController.EXPLORER_POINT_EVENT.key, point);
				EventCurrencyCounterManager.sInstance.SetEventCurrencyText(ExplorerPointEventController.I.m_SaveData.point.ToString());
				if (ExplorerPointEventController.I.IsReachToAchievement(point))
				{
					UIController.sInstance.OpenExplorerPointEventDialogRequest();
					EventObjectsController.I.EnableBoardAction();
					EventObjectsController.I.ShowBalloon();
				}
			}
		}
		for (int i = 0; i < m_KeyCount; i++)
		{
			using (List<ItemList>.Enumerator enumerator2 = m_Items.GetEnumerator())
			{
				if (enumerator2.MoveNext())
				{
					ItemList current2 = enumerator2.Current;
					m_ItemCount = 1;
					if (m_ItemCount <= 1)
					{
						m_ItemCountBgs[i].gameObject.SetActive(false);
					}
					else
					{
						m_ItemCountBgs[i].gameObject.SetActive(true);
						m_ItemCountFonts[i].SetText(m_ItemCount.ToString());
						m_ItemCountBgs[i].width = 120f + (float)(m_ItemCount.ToString().Length - 2) * 20f;
					}
					m_ItemSprites[i].GetComponent<exSprite>().color = Color.white;
					ItemList key2 = current2;
					m_ItemSprites[i].SetSprite(current2, new Vector2(200f, 200f));
					m_Items.Remove(current2);
				}
			}
		}
		m_ItemCount = ExplorerController.GetLotteryRubyCount();
		m_SpecialPresentCountFont.SetText(m_ItemCount.ToString());
		m_SpecialPresentCountBg.width = 120f + (float)(m_ItemCount.ToString().Length - 2) * 20f;
		m_SpecialPresentSprite.GetComponent<exSprite>().color = Color.white;
		m_SpecialPresentSprite.SetSprite(ItemList.RUBY, new Vector2(220f, 220f));
		StartAnimation(base.transform);
	}

	public void ResetItem()
	{
		foreach (ItemIconSprite itemSprite in m_ItemSprites)
		{
			itemSprite.transform.localScale = new Vector3(0f, 0f, 1f);
		}
		m_SpecialPresentSprite.transform.localScale = new Vector3(0f, 0f, 1f);
	}

	public void FinishEffects()
	{
		m_CloseButton.enabled = true;
	}

	private void ShowClackerParticle()
	{
		UIController.sInstance.ShowClackerParticle();
	}

	private void HideClackerParticle()
	{
		UIController.sInstance.HideClackerParticle();
	}

	private void OpenSandbag()
	{
		m_OpenSandbag.SetActive(true);
		m_CloseSandbag.SetActive(false);
	}

	private void CloseSandbag()
	{
		m_CloseSandbag.SetActive(true);
		m_OpenSandbag.SetActive(false);
	}

	public void StartAnimation(Transform obj)
	{
		foreach (Transform item in obj)
		{
			if (item.GetComponent<Animation>() != null)
			{
				AnimationClip clip = item.GetComponent<Animation>().clip;
				if (!item.GetComponent<Animation>().isPlaying)
				{
					switch (item.name)
					{
					case "Sandbag_Open":
						item.GetComponent<Animation>().Play(clip.name + "_" + m_KeyCount);
						break;
					case "SpecialPresentParent":
						if (ExplorerController.GetLotteryRubyResult())
						{
							item.GetComponent<Animation>().Play(clip.name);
							ExplorerController.SetLetteryRubyResult(false);
						}
						break;
					default:
						item.GetComponent<Animation>().Play(clip.name);
						break;
					}
				}
			}
			StartAnimation(item);
		}
	}

	private void PlayDrumroll()
	{
		EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.DRUMROLLSHORT);
	}

	public override bool IsMoneyEnable()
	{
		return false;
	}
}
