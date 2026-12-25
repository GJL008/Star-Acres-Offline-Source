using System.Collections.Generic;

public class ExtendBuildingDialog : DialogBase
{
	private ExtendBuildingObject m_ExtendBuildingObject;

	public TextMeshHelper m_PriceFont;

	public TextMeshHelper m_TitleFont;

	public TextMeshHelper m_DescriptionFont;

	public TextMeshHelper m_OKButtonFont;

	public TextMeshHelper m_NGButtonFont;

	protected override void StartOpen()
	{
		m_TitleFont.SetTextByKeyString("EXTENDTITLE", true, string.Empty);
		m_OKButtonFont.SetTextByKeyString("EXTEND_BUILDING_YES", true, string.Empty);
		m_NGButtonFont.SetTextByKeyString("EXTEND_BUILDING_NO", true, string.Empty);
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
			UIController.CloseDialog(base.name);
			m_ExtendBuildingObject = null;
			break;
		case "ConsumeButton":
			if (PlayerController.GetMoney() < m_ExtendBuildingObject.Price)
			{
				Dictionary<string, int> dictionary = new Dictionary<string, int>();
				dictionary.Add("LostMoney", m_ExtendBuildingObject.Price - PlayerController.GetMoney());
				Dictionary<string, int> data = dictionary;
				UIController.OpenCautionDialog(CautionDialog.CautionType.SHORTAGE_MONEY, data);
			}
			else if (m_ExtendBuildingObject != null && m_ExtendBuildingObject.StartExtend())
			{
				UIController.CloseDialog(base.name);
				m_ExtendBuildingObject = null;
			}
			break;
		}
	}

	public void SetObject(string description, ExtendBuildingObject obj)
	{
		m_ExtendBuildingObject = obj;
		m_DescriptionFont.text = description;
		m_PriceFont.SetText(m_ExtendBuildingObject.Price.ToString());
	}

	public override bool IsMoneyEnable()
	{
		return false;
	}
}
