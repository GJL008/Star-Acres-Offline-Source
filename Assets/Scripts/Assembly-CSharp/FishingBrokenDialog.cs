using System;
using UnityEngine;

public class FishingBrokenDialog : DialogBase
{
	[SerializeField]
	private exSprite m_RodIcon;

	[SerializeField]
	private TextMeshHelper m_Price;

	[SerializeField]
	private SoundManager.SE m_OpenSE;

	[SerializeField]
	private exAtlas m_Atlas;

	private ItemList m_RodItem = ItemList.NONE;

	private Action m_Callback;

	protected override void StartOpen()
	{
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
		m_RodItem = ItemList.NONE;
		if (m_Callback != null)
		{
			m_Callback();
			m_Callback = null;
		}
		base.gameObject.SetActive(false);
	}

	public override void ButtonReleased(ButtonManager iButton)
	{
		switch (iButton.name)
		{
		case "CloseButton":
			UIController.CloseDialog(base.name);
			if (!TutorialController.IsTutorialEnd("FishingRepairRod"))
			{
				Tutorial_FishingRepairRod.OnCloseCaution();
			}
			break;
		}
	}

	public void SetUp(ItemList rod, Action callback)
	{
		if (rod != ItemList.NONE)
		{
			SpriteUtility.SetSpriteFromName(m_RodIcon, FishingController.GetRodParam(rod).BreakImageKey);
		}
		m_Callback = callback;
	}

	public SoundManager.SE GetSE()
	{
		return m_OpenSE;
	}

	public override bool IsMoneyEnable()
	{
		return false;
	}
}
