using UnityEngine;

public class ShopLevelDialog : DialogBase
{
	public TextMeshHelper m_ShopPopularityText;

	public TextMeshHelper m_ShopNyankoCountText;

	public TextMeshHelper m_ShopCatLineText;

	public TextMeshHelper m_ShopHintText;

	public TextMeshHelper m_HintText;

	public TextMeshHelper m_ShopLevelText;

	public TextMeshHelper m_ShopLevelMeterText;

	public exSpriteBorder m_ShopLevelMeter;

	public ExtendShopIconManager m_ExtendShop;

	public TextMeshHelper m_RankText;

	public RankObjectManager m_RankObject;

	public TextMeshHelper m_Ato;

	public TextMeshHelper m_De;

	public TextMeshHelper m_AddVisitorText;

	public TextMeshHelper m_ExtendFiendText;

	public TextMeshHelper m_CountText;

	public TextMeshHelper m_MaxText;

	public GameObject m_CountObjects;

	public GameObject m_NextOpenObjects;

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
		TextSet();
		UISet();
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

	private void TextSet()
	{
		int shopLevel = ShopLevelController.GetShopLevel();
		m_NextOpenObjects.SetActive(true);
		if (shopLevel < ShopLevelController.GetLimitLevel())
		{
			m_CountObjects.SetActive(true);
			m_MaxText.gameObject.SetActive(false);
		}
		else if (shopLevel == ShopLevelController.GetLimitLevel())
		{
			m_MaxText.gameObject.SetActive(true);
			m_CountObjects.SetActive(false);
			m_NextOpenObjects.SetActive(false);
			m_MaxText.SetTextByKeyString("SHOPLEVEL_MAX", true, string.Empty);
		}
		m_AddVisitorText.SetTextByKeyString("SHOPLEVEL_ADD_VISITOR", true, string.Empty);
		m_ExtendFiendText.SetTextByKeyString("SHOPLEVEL_EXTEND_FIELD", true, string.Empty);
		m_De.SetTextByKeyString("SHOPLEVEL_DE", true, string.Empty);
		m_Ato.SetTextByKeyString("SHOPLEVEL_REST", true, string.Empty);
		m_CountText.SetText(ShopLevelController.GetRemainExperienceToNextLevel().ToString());
		m_ExtendShop.UISet();
		m_RankObject.RankObjectUISet();
	}

	private void UISet()
	{
	}

	public override bool IsMoneyEnable()
	{
		return false;
	}
}
