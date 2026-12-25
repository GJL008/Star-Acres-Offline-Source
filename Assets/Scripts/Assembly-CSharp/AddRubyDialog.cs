using UnityEngine;

public class AddRubyDialog : DialogBase
{
	private const int STOPPER_LIMIT_AMOUNT = 10000;

	public const string PURCHASE_URL = "jp.colopl.nyankoprivatechannel/purchase";

	public new static AddRubyDialog sInstance;

	public TextMeshHelper m_Item01NedanFont;

	public TextMeshHelper m_Item02NedanFont;

	public TextMeshHelper m_Item03NedanFont;

	public TextMeshHelper m_Item04NedanFont;

	public TextMeshHelper m_Item05NedanFont;

	public TextMeshHelper m_Item06NedanFont;

	public TextMeshHelper m_Item01AmountFont;

	public TextMeshHelper m_Item02AmountFont;

	public TextMeshHelper m_Item03AmountFont;

	public TextMeshHelper m_Item04AmountFont;

	public TextMeshHelper m_Item05AmountFont;

	public TextMeshHelper m_Item06AmountFont;

	public GameObject m_RubyButton;

	public GameObject m_ShikinButton;

	public GameObject m_TokuteiButton;

	public TextMeshHelper m_TitleText;

	public GameObject m_PanalProtect2;

	private PurchaseItemListModel m_ItemList;

	private int m_exchangeRate;

	private string m_LoadingText = "---";

	private bool FirstCheck;

	protected override void StartOpen()
	{
		if (Property.LanguageIndex != Property.LANGUAGES.JP)
		{
			if (m_RubyButton != null)
			{
				m_RubyButton.SetActive(false);
			}
			if (m_ShikinButton != null)
			{
				m_ShikinButton.SetActive(false);
			}
			if (m_TokuteiButton != null)
			{
				m_TokuteiButton.SetActive(false);
			}
		}
		NetworkNative.setHost();
		NetworkNative.setSidToken(Singleton<CookieManager>.I.MainToken);
		Native.RestorePurchasedItem(false);
		m_TitleText.SetTextByKeyString("RUBYSHOP", true, string.Empty);
		m_Item01NedanFont.text = m_LoadingText;
		m_Item02NedanFont.text = m_LoadingText;
		m_Item03NedanFont.text = m_LoadingText;
		m_Item04NedanFont.text = m_LoadingText;
		m_Item05NedanFont.text = m_LoadingText;
		m_Item06NedanFont.text = m_LoadingText;
		m_Item01AmountFont.text = m_LoadingText;
		m_Item02AmountFont.text = m_LoadingText;
		m_Item03AmountFont.text = m_LoadingText;
		m_Item04AmountFont.text = m_LoadingText;
		m_Item05AmountFont.text = m_LoadingText;
		m_Item06AmountFont.text = m_LoadingText;
		m_ItemList = null;
		WebRequest.sInstance.GetPurchaseItemList((PurchaseItemListModel result) =>
		{
			m_ItemList = result;
			if (Property.LanguageIndex == Property.LANGUAGES.JP)
			{
				m_Item01NedanFont.text = GameString.GetString("DENOMINATION") + m_ItemList.goldItems[0].priceTaxInclude;
				m_Item02NedanFont.text = GameString.GetString("DENOMINATION") + m_ItemList.goldItems[1].priceTaxInclude;
				m_Item03NedanFont.text = GameString.GetString("DENOMINATION") + m_ItemList.goldItems[2].priceTaxInclude;
				m_Item04NedanFont.text = GameString.GetString("DENOMINATION") + m_ItemList.goldItems[3].priceTaxInclude;
				m_Item05NedanFont.text = GameString.GetString("DENOMINATION") + m_ItemList.goldItems[4].priceTaxInclude;
				m_Item06NedanFont.text = GameString.GetString("DENOMINATION") + m_ItemList.goldItems[5].priceTaxInclude;
			}
			else
			{
				m_exchangeRate = m_ItemList.goldItems[0].exchangeRate;
				if (m_exchangeRate == 0)
				{
					m_exchangeRate = 1;
				}
				m_Item01NedanFont.text = GameString.GetString("DENOMINATION") + m_ItemList.goldItems[0].priceTaxInclude / m_exchangeRate;
				m_Item02NedanFont.text = GameString.GetString("DENOMINATION") + m_ItemList.goldItems[1].priceTaxInclude / m_exchangeRate;
				m_Item03NedanFont.text = GameString.GetString("DENOMINATION") + m_ItemList.goldItems[2].priceTaxInclude / m_exchangeRate;
				m_Item04NedanFont.text = GameString.GetString("DENOMINATION") + m_ItemList.goldItems[3].priceTaxInclude / m_exchangeRate;
				m_Item05NedanFont.text = GameString.GetString("DENOMINATION") + m_ItemList.goldItems[4].priceTaxInclude / m_exchangeRate;
				m_Item06NedanFont.text = GameString.GetString("DENOMINATION") + m_ItemList.goldItems[5].priceTaxInclude / m_exchangeRate;
			}
			m_Item01AmountFont.text = m_ItemList.goldItems[0].goldCount.ToString();
			m_Item02AmountFont.text = m_ItemList.goldItems[1].goldCount.ToString();
			m_Item03AmountFont.text = m_ItemList.goldItems[2].goldCount.ToString();
			m_Item04AmountFont.text = m_ItemList.goldItems[3].goldCount.ToString();
			m_Item05AmountFont.text = m_ItemList.goldItems[4].goldCount.ToString();
			m_Item06AmountFont.text = m_ItemList.goldItems[5].goldCount.ToString();
		}, () =>
		{
			UIController.CloseDialog(base.name);
			UIController.OpenNetworkErrorDialog();
		});
		WebRequest.sInstance.GetUserData(null, null);
		Native.RestorePurchasedItem(false);
		SwitchEmmitter(true, base.transform);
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
		SwitchEmmitter(false, base.transform);
		base.gameObject.SetActive(false);
	}

	private void SwitchEmmitter(bool visible, Transform parent)
	{
		foreach (Transform item in parent)
		{
			LegacyParticleEmitter component = item.GetComponent<LegacyParticleEmitter>();
			if (component != null)
			{
				component.emit = visible;
			}
			SwitchEmmitter(visible, item);
		}
	}

	public void ButtonPressed(ButtonManager iButton)
	{
	}

	public override void ButtonReleased(ButtonManager iButton)
	{
		switch (iButton.name)
		{
		case "CloseButton":
			UIController.CloseDialog(base.name);
			break;
		case "Button_item01":
			Native.TrackPageView("/RubyShop/item01");
			WebRequest.sInstance.sendLogData("[" + LogController.GenerateLogDataJson(7, 0, 0, "/RubyShop/item01", null) + "]");
			PurchaseItem(0);
			break;
		case "Button_item02":
			Native.TrackPageView("/RubyShop/item02");
			WebRequest.sInstance.sendLogData("[" + LogController.GenerateLogDataJson(7, 0, 0, "/RubyShop/item02", null) + "]");
			PurchaseItem(1);
			break;
		case "Button_item03":
			Native.TrackPageView("/RubyShop/item03");
			WebRequest.sInstance.sendLogData("[" + LogController.GenerateLogDataJson(7, 0, 0, "/RubyShop/item03", null) + "]");
			PurchaseItem(2);
			break;
		case "Button_item04":
			Native.TrackPageView("/RubyShop/item04");
			WebRequest.sInstance.sendLogData("[" + LogController.GenerateLogDataJson(7, 0, 0, "/RubyShop/item04", null) + "]");
			PurchaseItem(3);
			break;
		case "Button_item05":
			Native.TrackPageView("/RubyShop/item05");
			WebRequest.sInstance.sendLogData("[" + LogController.GenerateLogDataJson(7, 0, 0, "/RubyShop/item05", null) + "]");
			PurchaseItem(4);
			break;
		case "Button_item06":
			Native.TrackPageView("/RubyShop/item06");
			WebRequest.sInstance.sendLogData("[" + LogController.GenerateLogDataJson(7, 0, 0, "/RubyShop/item06", null) + "]");
			PurchaseItem(5);
			break;
		case "TokuteiButton":
			if (GameController.IsInGameScene())
			{
				WebRequest.sInstance.sendLogData("[" + LogController.GenerateLogDataJson(7, 0, 0, "/Ruby/commercialtransactions", null) + "]");
			}
			Native.TrackPageView("/Ruby/commercialtransactions");
			UIController.OpenWebView("/help/commercialtransactions");
			break;
		case "ShikinButton":
			if (GameController.IsInGameScene())
			{
				WebRequest.sInstance.sendLogData("[" + LogController.GenerateLogDataJson(7, 0, 0, "/Ruby/paymenthelp", null) + "]");
			}
			Native.TrackPageView("/Ruby/paymenthelp");
			UIController.OpenWebView("/help/paymenthelp");
			break;
		case "RubyButton":
			if (GameController.IsInGameScene())
			{
				WebRequest.sInstance.sendLogData("[" + LogController.GenerateLogDataJson(7, 0, 0, "/Ruby/termsgold", null) + "]");
			}
			Native.TrackPageView("/Ruby/termsgold");
			UIController.OpenWebView("/help/termsgold");
			break;
		}
	}

	public void OpneBirthDialog()
	{
		UIController.OpenDialog("DialogBirth");
	}

	private void PurchaseItem(int itemIndex)
	{
		if (m_ItemList == null || m_ItemList.goldItems == null)
		{
			Debug.Log("ItemList is null");
			return;
		}
		if (m_ItemList.goldItems.Count <= itemIndex)
		{
			Debug.Log("ItemList out of range");
			return;
		}
		PurchaseItemModel model = m_ItemList.goldItems[itemIndex];
		WebRequest.sInstance.GetUserAge((UserAgeMyModel result) =>
		{
			GetUserSettingModel(result, model);
		}, () =>
		{
			UIController.OpenNetworkErrorDialog();
		});
	}

	private void GetUserSettingModel(UserAgeMyModel userAge, PurchaseItemModel item)
	{
		WebRequest.sInstance.GetUserSetting((UserSettingModel result) =>
		{
			CheckAgeLimit(result, userAge, item);
		}, () =>
		{
			UIController.OpenNetworkErrorDialog();
		});
	}

	private void CheckAgeLimit(UserSettingModel setting, UserAgeMyModel userAge, PurchaseItemModel item)
	{
		if (userAge == null || userAge.ageLimit == null)
		{
			Debug.Log("UserAge is null");
		}
		else if (userAge.ageLimit.name.CompareTo("notset") == 0)
		{
			if (setting.setting.safety.CompareTo("on") == 0)
			{
				Debug.Log("aaa");
				UIController.OpenPasswordDialog(() =>
				{
					OpneBirthDialog();
				});
			}
			else
			{
				OpneBirthDialog();
			}
		}
		else if (!userAge.ageLimit.charge)
		{
			UIController.OpenOkDialogStartCoroutine(GameString.GetString("AGELIMIT_SHOP_TITLE"), GameString.GetString("CHILD_LOCK"), null);
		}
		else
		{
			int priceTaxInclude = item.priceTaxInclude;
			if (CheckAgeLimit(userAge, item))
			{
				CheckPassword(setting, item);
			}
		}
	}

	private bool CheckAgeLimit(UserAgeMyModel userAge, PurchaseItemModel item)
	{
		int num = ((!userAge.unlockLimit) ? userAge.ageLimit.chargeLimit : userAge.unlockLimitYen);
		if (num < userAge.thisMonthYen + item.priceTaxInclude)
		{
			string empty = string.Empty;
			if (Property.LanguageIndex == Property.LANGUAGES.JP)
			{
				empty = string.Format(GameString.GetString("STOPPER_SHOP_BODY"), num.ToString());
				if (userAge.thisMonthYen < num)
				{
					int num2 = num - userAge.thisMonthYen;
					empty = empty + "\n" + string.Format(GameString.GetString("PURCHASE_OVER_BODY"), num2.ToString());
				}
				else if (num <= userAge.thisMonthYen)
				{
					empty = ((20 > userAge.ageLimit.fromAge) ? (empty + "\n" + GameString.GetString("PURCHASE_OVER_BODY_TEEN")) : (empty + "\n" + GameString.GetString("PURCHASE_OVER_BODY_ADULT")));
				}
				if (!userAge.unlockLimit && 20 <= userAge.ageLimit.fromAge)
				{
					UIController.OpenHardProtectionDialog(empty, userAge.unlockLimitYen);
					return false;
				}
				UIController.OpenOkDialogStartCoroutine(null, empty, null);
			}
			else
			{
				empty = string.Format(GameString.GetString("STOPPER_SHOP_BODY"), (num / m_exchangeRate).ToString());
				if (userAge.thisMonthYen < num)
				{
					int num3 = (num - userAge.thisMonthYen) / m_exchangeRate;
					empty += string.Format(GameString.GetString("PURCHASE_OVER_BODY"), num3.ToString());
				}
				else if (num <= userAge.thisMonthYen)
				{
					empty = ((20 > userAge.ageLimit.fromAge) ? (empty + GameString.GetString("PURCHASE_OVER_BODY_TEEN")) : (empty + GameString.GetString("PURCHASE_OVER_BODY_ADULT")));
				}
				UIController.OpenOkDialogStartCoroutine(null, empty, null, null, true);
			}
			Native.TrackPageView("/UpperLimit/" + userAge.thisMonthYen + "/" + item.priceTaxInclude);
			return false;
		}
		return true;
	}

	private void CheckStopper(UserSettingModel model, PurchaseItemModel item, int thisMonthYen)
	{
	}

	private void CheckPassword(UserSettingModel model, PurchaseItemModel item)
	{
		if (model.setting.safety.CompareTo("on") == 0)
		{
			UIController.OpenPasswordDialog(() =>
			{
				Purchase(item);
			});
		}
		else
		{
			Purchase(item);
		}
	}

	public static void Purchase(PurchaseItemModel item)
	{
		string message = item.productId.Replace(Property.BundleIdentifier + ".", string.Empty);
		Debug.Log(message);
		Debug.Log(item.productId);
		Debug.Log("jp.colopl.nyankoprivatechannel/purchase");
		message = item.productId.Replace(Property.BundleIdentifier + ".", string.Empty);
		if (Native.RequestPurchase(message, item.productId, "jp.colopl.nyankoprivatechannel/purchase"))
		{
			AddRubyDialog dialog = UIController.GetDialog<AddRubyDialog>("DialogAddRuby");
			if (dialog != null)
			{
				dialog.SetProtectActive(true);
			}
		}
	}

	public void SetProtectActive(bool value)
	{
		m_PanalProtect2.SetActive(value);
	}

	public override bool IsMoneyEnable()
	{
		return false;
	}
}
