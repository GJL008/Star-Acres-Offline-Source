using UnityEngine;

public class NekocanItemDialog : DialogBase
{
	public ItemIconSprite m_ItemSprite;

	public Transform m_Crackers;

	public BoxCollider m_CloseButton;

	public TextMeshHelper m_ItemCountFont;

	public exSpriteBorder m_ItemCountBg;

	public GameObject m_StarParticleBase;

	private GameObject m_StarParticle;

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
		HideClackerParticle();
	}

	protected override void Close()
	{
	}

	protected override void FinishClose()
	{
		if (m_StarParticle != null)
		{
			Object.Destroy(m_StarParticle);
		}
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
				case ItemList.RUBY:
					WebRequest.sInstance.GetUserData(null, null, true);
					break;
				}
				UIController.CloseDialog(base.name, "CloseNekocanItemDialog", () =>
				{
					UIController.OpenOkDialogStartCoroutine(string.Empty, GameString.GetString("CATFOOD_GET_TEXT"), null);
				});
				CatFood.sInstance.Remove();
			}
			break;
		}
	}

	public void SetItemInfo(CatfoodGetItemModel result)
	{
		m_Item = result.GetItemType();
		m_ItemCount = result.count;
		m_ItemCountFont.SetText(m_ItemCount.ToString());
		m_ItemCountBg.width = 90f + (float)(m_ItemCount.ToString().Length - 1) * 31f;
		if (m_Item == ItemList.COIN)
		{
			m_ItemSprite.enabled = false;
			m_ItemSprite.GetComponent<exSprite>().enabled = false;
			m_ItemSprite.SetEnabled(false);
			base.transform.Find("NekocanBase/Item/Coin").gameObject.SetActive(true);
		}
		else
		{
			m_ItemSprite.GetComponent<exSprite>().enabled = true;
			m_ItemSprite.SetSprite(m_Item);
			m_ItemSprite.SetEnabled(true);
			m_ItemSprite.enabled = true;
			base.transform.Find("NekocanBase/Item/Coin").gameObject.SetActive(false);
		}
		base.transform.Find("NekocanBase").GetComponent<Animation>().Play("NekocanAnimation");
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

	private void ShowStarParticle()
	{
		m_StarParticle = Object.Instantiate(m_StarParticleBase);
		m_StarParticle.transform.parent = base.transform;
		m_StarParticle.transform.localPosition = Vector3.zero;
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
