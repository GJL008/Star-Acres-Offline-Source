using System;
using System.Collections.Generic;
using DynamicAtlas;
using UnityEngine;

public class SuccessionBuyDialog : DialogBase
{
	public TextMeshHelper m_PurchaseText;

	public TextMeshHelper m_PriceText;

	public TextMeshHelper m_NameText;

	public exSprite m_IconTexture;

	public GameObject m_BuyButton;

	public GameObject m_NotBuyButton;

	public exSprite m_PriceIcon;

	private int m_Price;

	private bool m_IsRuby;

	private Action m_OnComplete;

	private Action m_OnCancel;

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
		if (m_OnCancel != null)
		{
			m_OnCancel();
		}
		if (m_OnComplete != null)
		{
			m_OnComplete();
		}
		base.gameObject.SetActive(false);
	}

	public override void ButtonReleased(ButtonManager iButton)
	{
		switch (iButton.name)
		{
		case "CloseButton":
			m_OnCancel = null;
			m_OnComplete = null;
			UIController.CloseDialog(base.name);
			break;
		case "PurchaseButton":
		{
			if (m_IsRuby)
			{
				m_OnCancel = null;
				UIController.CloseDialog(base.name);
				break;
			}
			if (PlayerController.HasMoney(-m_Price))
			{
				m_OnCancel = null;
				UIController.CloseDialog(base.name);
				break;
			}
			int value = PlayerController.GetMoney() - m_Price;
			Dictionary<string, int> dictionary = new Dictionary<string, int>();
			dictionary.Add("LostMoney", Mathf.Abs(value));
			UIController.OpenCautionDialog(CautionDialog.CautionType.SHORTAGE_MONEY, dictionary);
			break;
		}
		case "NonPurchaseButton":
			m_OnComplete = null;
			UIController.CloseDialog(base.name);
			break;
		}
	}

	public override bool IsMoneyEnable()
	{
		return true;
	}

	public void SetUI(ItemList item, Action onComplete, Action onCancel)
	{
		m_OnComplete = onComplete;
		m_OnCancel = onCancel;
		m_IconTexture.transform.localPosition = new Vector3(-120f, -20f, -1f);
		ItemListParam itemList = GameController.sInstance.m_ItemList;
		m_PurchaseText.SetTextByKeyString("SUCCESSION_PURCHASE_TEXT", true, string.Empty);
		m_BuyButton.SetActive(true);
		m_BuyButton.transform.localPosition = new Vector3(150f, -205f, -1f);
		m_NotBuyButton.SetActive(true);
		m_PriceIcon.gameObject.SetActive(true);
		m_PriceText.gameObject.SetActive(true);
		int coinPrice = GameController.GetCoinPrice(item);
		int rubyPrice = GameController.GetRubyPrice(item);
		m_IsRuby = coinPrice == -1;
		if (m_IsRuby)
		{
			m_Price = rubyPrice;
			m_PriceIcon.SetSprite(m_PriceIcon.atlas, m_PriceIcon.atlas.GetIndexByName("IconAtlasRuby"));
		}
		else
		{
			m_Price = coinPrice;
			m_PriceIcon.SetSprite(m_PriceIcon.atlas, m_PriceIcon.atlas.GetIndexByName("IconAtlasCoin"));
		}
		m_PriceText.SetText(m_Price.ToString());
		m_NameText.SetTextByKeyString(itemList.Param[(int)item].ObjectName.ToString(), true, string.Empty);
		m_NameText.transform.localPosition = new Vector3(0f, 115f, -2f);
		m_IconTexture.CancelLoad();
		SpriteUtility.SetItemSprite(m_IconTexture, item);
		m_IconTexture.color = Color.white;
		GameController.ColorVariationDeco(item, m_IconTexture);
		m_IconTexture.LoadDynamicSprite();
		float num = 0f;
		num = ((!(m_IconTexture.width - m_IconTexture.height < 0f)) ? (180f / m_IconTexture.width) : (180f / m_IconTexture.height));
		m_IconTexture.scale = new Vector2(num, num);
		m_IconTexture.gameObject.SetActive(true);
		m_PriceIcon.transform.localPosition = new Vector3(60f, -20f, -1f);
	}

	private void FixedUpdate()
	{
		if (m_IconTexture != null && m_IconTexture.IsLoadComplete())
		{
			DynamicSpriteManager.NotifyBlitComplete(m_IconTexture);
		}
	}
}
