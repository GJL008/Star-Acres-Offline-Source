public class ExtendFieldDialog : DialogBase
{
	private ExtendFieldManager m_ExtendFieldManager;

	public TextMeshHelper m_PriceFont;

	public TextMeshHelper m_TitleFont;

	public TextMeshHelper m_DescriptionFont;

	public TextMeshHelper m_OKButtonFont;

	public TextMeshHelper m_NGButtonFont;

	protected override void StartOpen()
	{
		m_TitleFont.SetTextByKeyString("EXTENDTITLE", true, string.Empty);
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
			m_ExtendFieldManager = null;
			break;
		case "ConsumeButton":
			if (m_ExtendFieldManager != null && m_ExtendFieldManager.StartExtend())
			{
				UIController.CloseDialog(base.name);
				m_ExtendFieldManager = null;
			}
			break;
		}
	}

	public void SetManager(ExtendFieldManager mng)
	{
		m_ExtendFieldManager = mng;
		if (m_ExtendFieldManager.IsBridge())
		{
			m_DescriptionFont.SetTextByKeyString("BRIDGESCRIPTION", true, string.Empty);
			m_OKButtonFont.SetTextByKeyString("EXTEND_BUILDING_YES", true, string.Empty);
			m_NGButtonFont.SetTextByKeyString("EXTEND_BUILDING_NO", true, string.Empty);
		}
		else if (m_ExtendFieldManager.IsStaircase())
		{
			m_DescriptionFont.SetTextByKeyString("STEPSSCRIOTION", true, string.Empty);
			m_OKButtonFont.SetTextByKeyString("EXTEND_BUILDING2_YES", true, string.Empty);
			m_NGButtonFont.SetTextByKeyString("EXTEND_BUILDING_NO", true, string.Empty);
		}
		else
		{
			m_DescriptionFont.SetTextByKeyString("EXTENDDESCRIPTION", true, string.Empty);
			m_OKButtonFont.SetTextByKeyString("EXTEND_FIELD_OK", true, string.Empty);
			m_NGButtonFont.SetTextByKeyString("EXTEND_FIELD_NG", true, string.Empty);
		}
		m_PriceFont.SetText(m_ExtendFieldManager.GetPrice().ToString());
	}

	public override bool IsMoneyEnable()
	{
		return false;
	}
}
