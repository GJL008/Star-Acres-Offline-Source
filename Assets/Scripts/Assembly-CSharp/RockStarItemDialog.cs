using UnityEngine;

public class RockStarItemDialog : DialogBase
{
	public ItemIconSprite m_ItemSprite;

	public Transform m_Crackers;

	public BoxCollider m_CloseButton;

	public TextMeshHelper m_ItemCountFont;

	public exSpriteBorder m_ItemCountBg;

	private ItemList m_Item;

	private int m_ItemCount;

	protected override void StartOpen()
	{
		m_CloseButton.enabled = false;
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
		base.gameObject.SetActive(false);
	}

	public override void ButtonReleased(ButtonManager iButton)
	{
		switch (iButton.name)
		{
		case "CloseButton":
			if (m_CloseButton.enabled)
			{
				switch (m_Item)
				{
				case ItemList.COIN:
					PlayerController.AddDummyMoney(m_ItemCount);
					break;
				case ItemList.RUBY:
					WebRequest.sInstance.GetUserData(null, null, true);
					break;
				}
				UIController.CloseDialog(base.name);
				HideClackerParticle();
			}
			break;
		}
	}

	public void SetItemInfo(RockManager rockStar)
	{
		m_Item = rockStar.m_RockStarItem;
		m_ItemCount = rockStar.m_RockStarItemCount;
		m_ItemCountFont.SetText(m_ItemCount.ToString());
		m_ItemCountBg.width = 120f + (float)(m_ItemCount.ToString().Length - 2) * 20f;
		m_ItemSprite.GetComponent<exSprite>().color = Color.white;
		switch (m_Item)
		{
		case ItemList.PINWHEELYELLOW:
		case ItemList.PINWHEELORANGE:
		case ItemList.PINWHEELRED:
		case ItemList.PINWHEELPINK:
		case ItemList.PINWHEELLIGHTPINK:
		case ItemList.PINWHEELPURPLE:
		case ItemList.PINWHEELBLUE:
		case ItemList.PINWHEELLIGHTBLUE:
		case ItemList.PINWHEELGREEN:
		case ItemList.PINWHEELWHITE:
			m_ItemSprite.SetSprite(m_Item, new Vector2(250f, 250f));
			break;
		default:
			m_ItemSprite.SetSprite(m_Item, new Vector2(300f, 300f));
			break;
		}
		m_ItemSprite.SetSprite(m_Item);
		StartAnimation(base.transform);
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

	public void StartAnimation(Transform obj)
	{
		foreach (Transform item in obj)
		{
			if (item.GetComponent<Animation>() != null)
			{
				AnimationClip clip = item.GetComponent<Animation>().clip;
				if (!item.GetComponent<Animation>().isPlaying)
				{
					item.GetComponent<Animation>().Play(clip.name);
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
