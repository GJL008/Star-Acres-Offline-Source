using UnityEngine;

public class LoginBonusPopupDialog : DialogBase
{
	public exSprite m_ItemIcon;

	public TextMesh m_ItemName;

	public TextMesh m_ItemCount;

	public LoginBonusModel m_LoginBonusModel;

	public int m_IconSpriteIndex;

	public exAtlas m_MainAtlas;

	protected override void StartOpen()
	{
		SetIconSprite((LoginBonusDialog.ItemType)m_IconSpriteIndex);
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

	public void ButtonPressed(ButtonManager iButton)
	{
	}

	public override void ButtonReleased(ButtonManager iButton)
	{
		Debug.Log("RELEASED BUTTON : " + iButton.name);
		switch (iButton.name)
		{
		case "ColliderBox":
			UIController.CloseDialog(base.name);
			break;
		}
	}

	private void SetIconSprite(LoginBonusDialog.ItemType itemType)
	{
		if (itemType != LoginBonusDialog.ItemType.CATID)
		{
			m_ItemIcon.SetSprite(m_MainAtlas, m_IconSpriteIndex);
		}
	}

	private void BackButtonLogic()
	{
	}

	public override bool IsMoneyEnable()
	{
		return false;
	}
}
