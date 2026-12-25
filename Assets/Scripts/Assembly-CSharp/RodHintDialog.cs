using UnityEngine;

public class RodHintDialog : DialogBase
{
	public TextMeshHelper Text;

	public GameObject m_ShopIcon;

	public GameObject m_RodBoxIcon;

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

	public void Setup(RodHintType type)
	{
		switch (type)
		{
		case RodHintType.RODBOX:
			m_RodBoxIcon.SetActive(true);
			m_ShopIcon.SetActive(false);
			Text.SetTextByKeyString("HINT_ROD1", true, string.Empty);
			break;
		case RodHintType.SHOP:
			m_RodBoxIcon.SetActive(false);
			m_ShopIcon.SetActive(true);
			Text.SetTextByKeyString("HINT_ROD2", true, string.Empty);
			break;
		}
	}

	public override bool IsMoneyEnable()
	{
		return false;
	}
}
