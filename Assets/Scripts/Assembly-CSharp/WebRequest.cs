using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

public class WebRequest : MonoBehaviour
{
	public static WebRequest sInstance;

	private string deviceId = string.Empty;

	private string Request = "Request";

	public bool m_CreateFlag;

	private List<string> errorMessages = new List<string>();

	public bool m_VisibleConnectingPanel = true;

	public static bool m_CheckingRubyFlag;

	private void Awake()
	{
		sInstance = this;
	}

	private void Start()
	{
	}

	public void WebRequestStart()
	{
	}

	public bool IsNetwork(string type)
	{
		bool flag = Application.internetReachability != NetworkReachability.NotReachable;
		if (!flag)
		{
			StartCoroutine(SetErrorDialog(type));
		}
		return flag;
	}

	private IEnumerator SetErrorDialog(string type)
	{
		while (true)
		{
			yield return 10;
			if (Singleton<DialogManager>.I.ForefrontPanel == null)
			{
				break;
			}
			switch (Singleton<DialogManager>.I.ForefrontPanel.GetState())
			{
			case PanelState.NONE:
			case PanelState.OPENED:
			case PanelState.FINISH_CLOSE:
				UIController.OpenNetworkNoConnection(type);
				TouchController.sInstance.PurchaseRubyFailure();
				yield break;
			}
		}
		UIController.OpenNetworkNoConnection(type);
		TouchController.sInstance.PurchaseRubyFailure();
	}

	public void CreateUserData()
	{
		m_VisibleConnectingPanel = true;
		deviceId = NetworkNative.getUniqueDeviceId();
		UserFromAttributeData installReferrer = Native.GetInstallReferrer();
		string text = string.Empty;
		string text2 = string.Empty;
		string text3 = string.Empty;
		if (installReferrer != null)
		{
			text = ((installReferrer.fromAffiliate == null) ? string.Empty : installReferrer.fromAffiliate);
			text3 = ((installReferrer.fromCode == null) ? string.Empty : installReferrer.fromCode);
			text2 = ((installReferrer.fromParam == null) ? string.Empty : installReferrer.fromParam);
		}
		Singleton<HTTPRequest2>.I.RequestAPI("/user/create", HTTP.MakePostParams2("agreement", 1.ToString(), "d", deviceId, "a", text, "c", text3, "p", text2), (UserMyModel result) =>
		{
			switch (result.GetErrorCode())
			{
			case ErrorCode.NON_ERROR:
				if (result.my != null && result.my.id > 0)
				{
					PlayerController.SetUserId(result.my.id);
					PrefsAccessor.SetUserCreateSccess(true);
					m_CreateFlag = true;
					Native.PublishInstallToFacebook();
				}
				break;
			case ErrorCode.ERR_USER_ALREADY_REGISTRY:
				m_CreateFlag = true;
				break;
			default:
				UIController.OpenNetworkErrorDialog(result.error);
				break;
			}
		}, () =>
		{
			UIController.OpenNetworkErrorDialog();
		});
	}

	public void CreateUserDataSub()
	{
		deviceId = NetworkNative.getUniqueDeviceId();
		UserFromAttributeData installReferrer = Native.GetInstallReferrer();
		string text = string.Empty;
		string text2 = string.Empty;
		string text3 = string.Empty;
		if (installReferrer != null)
		{
			text = ((installReferrer.fromAffiliate == null) ? string.Empty : installReferrer.fromAffiliate);
			text3 = ((installReferrer.fromCode == null) ? string.Empty : installReferrer.fromCode);
			text2 = ((installReferrer.fromParam == null) ? string.Empty : installReferrer.fromParam);
		}
		Singleton<HTTPRequest2>.I.RequestAPI("/user/create", HTTP.MakePostParams2("agreement", 1.ToString(), "d", deviceId, "a", text, "c", text3, "p", text2), (UserMyModel result) =>
		{
			switch (result.GetErrorCode())
			{
			case ErrorCode.NON_ERROR:
				if (result.my != null && result.my.id > 0)
				{
					PlayerController.UpdateRuby(result.my.gold, false);
					PlayerController.SetUserId(result.my.id);
					Native.PublishInstallToFacebook();
				}
				break;
			case ErrorCode.ERR_USER_ALREADY_REGISTRY:
				break;
			default:
				UIController.OpenNetworkErrorDialog(result.error);
				break;
			}
		});
	}

	public void SaveUserParamater()
	{
		if (!FriendIslandController.In())
		{
			m_VisibleConnectingPanel = UIController.sInstance.m_NetworkConnectPanel.activeSelf;
			Singleton<HTTPRequest2>.I.RequestAPI("/save/param", HTTP.MakePostParams2("lv", PlayerController.sInstance.m_Level.ToString(), "exp", PlayerController.sInstance.m_Experience.ToString(), "money", PlayerController.sInstance.m_Money.ToString()), (UserMyModel result) =>
			{
				m_VisibleConnectingPanel = true;
			}, () =>
			{
				m_VisibleConnectingPanel = true;
			});
		}
	}

	public void SaveUserField()
	{
		string mapItemParamsToString = MapController.GetMapItemParamsToString();
		if (mapItemParamsToString != null)
		{
			m_VisibleConnectingPanel = UIController.sInstance.m_NetworkConnectPanel.activeSelf;
			Singleton<HTTPRequest2>.I.RequestAPI("/save/field", HTTP.MakePostParams2("field", mapItemParamsToString), (UserMyModel result) =>
			{
				m_VisibleConnectingPanel = true;
			}, () =>
			{
				Debug.LogError("Request Error");
				m_VisibleConnectingPanel = true;
			});
		}
		else
		{
			Debug.LogError("Map Data Is Null");
		}
	}

	public void SaveBackupPre(Action<BackupModel> successAct, Action falidAct)
	{
		m_VisibleConnectingPanel = UIController.sInstance.m_NetworkConnectPanel.activeSelf || GameController.InAdvancedBackup;
		Singleton<HTTPRequest2>.I.RequestAPI("/save/backuppre", (BackupModel result) =>
		{
			m_VisibleConnectingPanel = true;
			if (result.seed == null)
			{
				Debug.LogError("SaveBackup pre. seed is null");
			}
			else
			{
				successAct(result);
			}
		}, () =>
		{
			Debug.LogError("SaveBackup pre. Request Error");
			m_VisibleConnectingPanel = true;
			if (falidAct != null)
			{
				falidAct();
			}
		});
	}

	public void SaveBackup(string jsonData, string hash, int isAdvancedBackup)
	{
		if (jsonData == null || hash == null)
		{
			Debug.LogError("SaveBackup: any parameter is null. hash=" + hash + ", jsonData=" + jsonData);
			return;
		}
		Singleton<HTTPRequest2>.I.RequestAPI("/save/backup", HTTP.MakePostParams2("data", jsonData, "s", hash, "isAdvancedBackup", isAdvancedBackup.ToString()), (BackupModel result) =>
		{
			m_VisibleConnectingPanel = true;
		}, () =>
		{
			Debug.LogError("SaveBackup. Request Error");
			m_VisibleConnectingPanel = true;
		});
	}

	// All existing shop, placement and confirmation callbacks run synchronously
	// against the same local wallet. No connection or purchase receipt is needed.
	public bool CheckRuby(string type, string amount, ItemList itemName = ItemList.NONE, bool skipAll = false)
	{
		m_VisibleConnectingPanel = false;
		UseRubyType kind;
		if (m_CheckingRubyFlag || !Enum.TryParse(type, out kind) || kind == UseRubyType.NONE)
			return false;

		bool placement = kind == UseRubyType.shopitem_decoparts || kind == UseRubyType.extend_animalbox;
		bool committed = false;
		var panel = Singleton<DialogManager>.I.ForefrontPanel;
		var accessory = panel as AccessorySpeechDialog;
		m_CheckingRubyFlag = true;
		try
		{
			int cost;
			if (!int.TryParse(amount, out cost) || cost <= 0 || !SaveDataManager.GetLoadFinishFlag()
				|| FriendIslandController.In() || PlayerController.sInstance == null || UIController.sInstance == null)
				return false;

			System.Action grant;
			if (placement)
			{
				if (TouchController.sInstance == null || itemName == ItemList.NONE
					|| !TouchController.GetMovingModeFlag() || GameController.GetRubyPriceAfterFixed(itemName) != cost)
					return false;
				grant = TouchController.sInstance.PurchaseRubyResult;
			}
			else if (kind == UseRubyType.buy_accessory)
			{
				if (accessory == null || itemName == ItemList.NONE || GameController.GetRubyPrice(itemName) != cost)
					return false;
				grant = accessory.OnSuccessCheckRuby;
			}
			else if (kind == UseRubyType.buy_animal || kind == UseRubyType.buy_fishingrod
				|| (kind == UseRubyType.shortage_tools && itemName != ItemList.NONE))
			{
				var shop = panel as ShopDialog;
				if (shop == null || !shop.CanBuyWithRubies(kind, itemName, cost)) return false;
				grant = () => shop.UseRubyResult(itemName);
			}
			else
			{
				var dialog = panel as UseRubyDialog;
				if (dialog == null || !dialog.CanSpend(kind, cost, skipAll)) return false;
				grant = () => dialog.UseRubyResult(skipAll);
			}

			int balance = PlayerController.GetRuby();
			if (balance < cost)
			{
				UIController.OpenCautionDialog(CautionDialog.CautionType.SHORTAGE_RUBY,
					new Dictionary<string, int> { { "LostRuby", cost - balance } });
				return false;
			}

			// Debit before any callback that can trigger its own save or level reward.
			PlayerController.sInstance.m_Ruby -= cost;
			try
			{
				grant();
				committed = true;
			}
			catch (Exception e)
			{
				PlayerController.sInstance.m_Ruby += cost;
				Debug.LogException(e);
				return false;
			}
			// SavePrepare cancels any new object being placed in continuous build mode.
			AutoSave.SaveWhenNextFrame();
			if (!TouchController.GetMovingModeFlag() && ObjectManager.m_MovingObject == null)
			{
				try { GameController.SaveAll(); }
				catch (Exception e) { Debug.LogException(e); }
			}
			UIController.SetRuby(false);
			return true;
		}
		finally
		{
			m_CheckingRubyFlag = false;
			if (!committed && placement && TouchController.sInstance != null)
				TouchController.sInstance.PurchaseRubyFailure();
			if (!committed && kind == UseRubyType.buy_accessory && accessory != null)
				accessory.OnFailedCheckRuby();
		}
	}

	public void GetUserData(Action<UserMyModel> successAct, Action failedAct, bool sound = false)
	{
		m_VisibleConnectingPanel = UIController.sInstance.m_NetworkConnectPanel.activeSelf;
		Singleton<HTTPRequest2>.I.RequestAPI("/user/my", (UserMyModel result) =>
		{
			if (result.GetErrorCode() == ErrorCode.NON_ERROR)
			{
				if (!Property.release)
				{
					Debug.Log("result.my.gold:" + result.my.gold);
				}
				PlayerController.UpdateRuby(result.my.gold, sound);
				if (successAct != null)
				{
					successAct(result);
				}
			}
			else
			{
				UIController.OpenNetworkErrorDialog(result.error);
				if (failedAct != null)
				{
					failedAct();
				}
			}
			m_VisibleConnectingPanel = true;
		}, () =>
		{
			m_VisibleConnectingPanel = true;
			if (failedAct != null)
			{
				failedAct();
			}
		});
	}

	public void GetUserSetting(Action<UserSettingModel> successAct, Action failedAct)
	{
		m_VisibleConnectingPanel = true;
		Singleton<HTTPRequest2>.I.RequestAPI("/usersetting/my", (UserSettingModel result) =>
		{
			if (result.GetErrorCode() == ErrorCode.NON_ERROR)
			{
				Debug.Log("result:" + result);
				successAct(result);
			}
			else
			{
				UIController.OpenNetworkErrorDialog(result.error);
			}
		}, failedAct);
	}

	public void GetUserAge(Action<UserAgeMyModel> successAct, Action failedAct)
	{
		m_VisibleConnectingPanel = true;
		Singleton<HTTPRequest2>.I.RequestAPI("/userage/my", (UserAgeMyModel result) =>
		{
			if (result.GetErrorCode() == ErrorCode.NON_ERROR)
			{
				Debug.Log("result:" + result);
				successAct(result);
			}
			else
			{
				UIController.OpenNetworkErrorDialog(result.error);
			}
		}, failedAct);
	}

	public void UnlockPurchaseLimit(Action successAct, Action failedAct)
	{
		m_VisibleConnectingPanel = true;
		Singleton<HTTPRequest2>.I.RequestAPI("/userage/unlocklimit", (EmptyModel result) =>
		{
			if (result.GetErrorCode() == ErrorCode.NON_ERROR)
			{
				successAct();
			}
			else
			{
				UIController.OpenNetworkErrorDialog(result.error);
				failedAct();
			}
		}, failedAct);
	}

	public void GetRockstarParam(Action<RockstarMasterModel> successAct, Action failedAct)
	{
		m_VisibleConnectingPanel = UIController.sInstance.m_NetworkConnectPanel.activeSelf;
		Singleton<HTTPRequest2>.I.RequestAPI("/rockstar/getparameter", (RockstarMasterModel result) =>
		{
			successAct(result);
			m_VisibleConnectingPanel = true;
		}, () =>
		{
			failedAct();
			m_VisibleConnectingPanel = true;
		});
	}

	public void GetRockstarItem(int rockId, Action<RockstarGetItemModel> successAct, Action failedAct)
	{
		Debug.Log("WebRequest:GetRockstarItem:" + rockId);
		m_VisibleConnectingPanel = true;
		Singleton<HTTPRequest2>.I.RequestAPI("/rockstar/getitem", HTTP.MakePostParams2("rock", rockId.ToString()), (RockstarGetItemModel result) =>
		{
			if (result.GetErrorCode() == ErrorCode.NON_ERROR)
			{
				Debug.Log("result:" + result);
				successAct(result);
			}
			else
			{
				UIController.OpenNetworkErrorDialog(result.error);
			}
		}, failedAct);
	}

	public void GetCatfoodItem(Action<CatfoodGetItemModel> successAct, Action failedAct)
	{
		m_VisibleConnectingPanel = true;
		Singleton<HTTPRequest2>.I.RequestAPI("/catfood/getitem", HTTP.MakePostParams2("targetUser", FriendIslandController.GetFriendUserId().ToString()), (CatfoodGetItemModel result) =>
		{
			if (result.GetErrorCode() == ErrorCode.NON_ERROR)
			{
				Debug.Log("itemtype:" + result.type);
				Debug.Log("count:" + result.count);
				successAct(result);
			}
			else
			{
				UIController.OpenNetworkErrorDialog(result.error);
			}
		}, () =>
		{
			UIController.OpenNetworkErrorDialog();
			if (failedAct != null)
			{
				failedAct();
			}
		});
	}

	public void GetFlowerSeedItem(Action<FlowerSeedGetItemModel> successAct, Action failedAct)
	{
		m_VisibleConnectingPanel = true;
		Singleton<HTTPRequest2>.I.RequestAPI("/flower/getitem", HTTP.MakePostParams2("targetUser", FriendIslandController.GetFriendUserId().ToString()), (FlowerSeedGetItemModel result) =>
		{
			if (result.GetErrorCode() == ErrorCode.NON_ERROR)
			{
				Debug.Log("itemtype:" + result.type);
				Debug.Log("count:" + result.count);
				successAct(result);
			}
			else
			{
				UIController.OpenNetworkErrorDialog(result.error);
			}
		}, () =>
		{
			UIController.OpenNetworkErrorDialog();
			if (failedAct != null)
			{
				failedAct();
			}
		});
	}

	public void GetFunassyiItem(Action<FunassyiGetItemModel> successAct, Action failedAct)
	{
		m_VisibleConnectingPanel = true;
		Singleton<HTTPRequest2>.I.RequestAPI("/event/getfunassyiitem", HTTP.MakePostParams2("targetUser", FriendIslandController.GetFriendUserId().ToString()), (FunassyiGetItemModel result) =>
		{
			if (result.GetErrorCode() == ErrorCode.NON_ERROR)
			{
				Debug.Log("itemtype:" + result.type);
				Debug.Log("count:" + result.count);
				successAct(result);
			}
			else
			{
				UIController.OpenNetworkErrorDialog(result.error);
			}
		}, () =>
		{
			UIController.OpenNetworkErrorDialog();
			if (failedAct != null)
			{
				failedAct();
			}
		});
	}

	public void DepositAchievemntReward(int id, Action<DepositAchievementModel> successAct, Action failedAct)
	{
		m_VisibleConnectingPanel = true;
		Singleton<HTTPRequest2>.I.RequestAPI("/achievement/deposit", HTTP.MakePostParams2("id", id.ToString()), (DepositAchievementModel result) =>
		{
			if (result.GetErrorCode() == ErrorCode.NON_ERROR)
			{
				if (!result.isDeposit && result.alreadyDeposit)
				{
					Debug.Log("already deposit!");
				}
				successAct(result);
			}
			else
			{
				UIController.OpenNetworkErrorDialog(result.error);
				if (failedAct != null)
				{
					failedAct();
				}
			}
		}, () =>
		{
			UIController.OpenNetworkErrorDialog();
			if (failedAct != null)
			{
				failedAct();
			}
		});
	}

	public void UpdateUserAge(int birthYear, int birthMonth, Action<UserAgeUpdateBirthdayModel> successAct, Action failedAct)
	{
		m_VisibleConnectingPanel = true;
		Singleton<HTTPRequest2>.I.RequestAPI("/userage/updatebirthday", HTTP.MakePostParams2("birthday", birthYear + "-" + birthMonth + "-01"), (UserAgeUpdateBirthdayModel result) =>
		{
			switch (result.GetErrorCode())
			{
			case ErrorCode.NON_ERROR:
				successAct(result);
				break;
			case ErrorCode.ERR_USERAGE_INVALID_BIRTH:
				UIController.OpenOkDialogStartCoroutine(null, GameString.GetString("TUTORIAL_AGE_ERROR"), null);
				break;
			default:
				UIController.OpenNetworkErrorDialog(result.error);
				break;
			}
		}, failedAct);
	}

	public void GetPurchaseItemList(Action<PurchaseItemListModel> successAct, Action failedAct)
	{
		m_VisibleConnectingPanel = true;
		if (!IsNetwork("Ruby"))
		{
			return;
		}
		Singleton<HTTPRequest2>.I.RequestAPI("/gold/purchaseitemlist", (PurchaseItemListModel result) =>
		{
			if (result.GetErrorCode() == ErrorCode.NON_ERROR)
			{
				Debug.Log("result:" + result);
				successAct(result);
			}
			else
			{
				UIController.OpenNetworkErrorDialog(result.error);
			}
		}, failedAct);
	}

	public void sendLogData(string logData)
	{
	}

	public void sendUserLevelUpActionLog()
	{
		int level = PlayerController.GetLevel();
		m_VisibleConnectingPanel = UIController.sInstance.m_NetworkConnectPanel.activeSelf;
		Singleton<HTTPRequest2>.I.RequestAPI("/actionlog/userlevelup", HTTP.MakePostParams2("level", level.ToString()), (LogModel result) =>
		{
			m_VisibleConnectingPanel = true;
		}, () =>
		{
			m_VisibleConnectingPanel = true;
		});
	}

	public void sendGetMoneyActionLog(int money, string getMoneyType, string eventType = "none")
	{
		m_VisibleConnectingPanel = UIController.sInstance.m_NetworkConnectPanel.activeSelf;
		Singleton<HTTPRequest2>.I.RequestAPI("/actionlog/getmoney", HTTP.MakePostParams2("money", money.ToString(), "getMoneyType", getMoneyType, "eventType", eventType), (LogModel result) =>
		{
			m_VisibleConnectingPanel = true;
		}, () =>
		{
			m_VisibleConnectingPanel = true;
		});
	}

	public void sendUseMoneyActionLog(int money, string useMoneyType)
	{
		m_VisibleConnectingPanel = UIController.sInstance.m_NetworkConnectPanel.activeSelf;
		Singleton<HTTPRequest2>.I.RequestAPI("/actionlog/usemoney", HTTP.MakePostParams2("money", money.ToString(), "useMoneyType", useMoneyType), (LogModel result) =>
		{
			m_VisibleConnectingPanel = true;
		}, () =>
		{
			m_VisibleConnectingPanel = true;
		});
	}

	public void sendPushStartActionLog()
	{
	}

	public void sendGoBackgroundActionLog(int sessionTime)
	{
	}

	public void sendViewFriendIslandActionLog(int targetUserId, int fireworksType)
	{
		m_VisibleConnectingPanel = UIController.sInstance.m_NetworkConnectPanel.activeSelf;
		Singleton<HTTPRequest2>.I.RequestAPI("/actionlog/viewfriendisland", HTTP.MakePostParams2("targetUserId", targetUserId.ToString(), "fireworksType", fireworksType.ToString()), (LogModel result) =>
		{
			m_VisibleConnectingPanel = true;
		}, () =>
		{
			m_VisibleConnectingPanel = true;
		});
	}

	public void sendRockStarActionLog(int itemId, int count)
	{
		m_VisibleConnectingPanel = UIController.sInstance.m_NetworkConnectPanel.activeSelf;
		Singleton<HTTPRequest2>.I.RequestAPI("/actionlog/rockstardeposit", HTTP.MakePostParams2("itemId", itemId.ToString(), "count", count.ToString()), (LogModel result) =>
		{
			m_VisibleConnectingPanel = true;
		}, () =>
		{
			m_VisibleConnectingPanel = true;
		});
	}

	public void sendSkiptimeActionLog(string itemType, string itemName, string facility, int count, string useRuby)
	{
		m_VisibleConnectingPanel = UIController.sInstance.m_NetworkConnectPanel.activeSelf;
		Singleton<HTTPRequest2>.I.RequestAPI("/actionlog/skiptimeitem", HTTP.MakePostParams2("type", itemType, "itemName", itemName, "facility", facility, "count", count.ToString(), "useRuby", useRuby), (LogModel result) =>
		{
			m_VisibleConnectingPanel = true;
		}, () =>
		{
			m_VisibleConnectingPanel = true;
		});
	}

	public void sendAddFacillityCountActionLog(string facility, int facilityCount, string useRuby)
	{
		m_VisibleConnectingPanel = UIController.sInstance.m_NetworkConnectPanel.activeSelf;
		Singleton<HTTPRequest2>.I.RequestAPI("/actionlog/addfacilitycount", HTTP.MakePostParams2("facility", facility, "facilityCount", facilityCount.ToString(), "useRuby", useRuby), (LogModel result) =>
		{
			m_VisibleConnectingPanel = true;
		}, () =>
		{
			m_VisibleConnectingPanel = true;
		});
	}

	public void sendPlayFishingActionLog(bool isWin, string fishName, string rodName, string lureName, long playTime, int fishingLevel)
	{
		m_VisibleConnectingPanel = UIController.sInstance.m_NetworkConnectPanel.activeSelf;
		Singleton<HTTPRequest2>.I.RequestAPI("/actionlog/playfishing", HTTP.MakePostParams2("result", (!isWin) ? "0" : "1", "fish", fishName, "rod", rodName, "lure", lureName, "playTime", playTime.ToString(), "fishingLevel", fishingLevel.ToString()), (LogModel result) =>
		{
			m_VisibleConnectingPanel = true;
		}, () =>
		{
			m_VisibleConnectingPanel = true;
		});
	}

	public void sendFishingLevelUpActionLog(int level)
	{
		m_VisibleConnectingPanel = UIController.sInstance.m_NetworkConnectPanel.activeSelf;
		Singleton<HTTPRequest2>.I.RequestAPI("/actionlog/fishinglevelup", HTTP.MakePostParams2("level", level.ToString()), (LogModel result) =>
		{
			m_VisibleConnectingPanel = true;
		}, () =>
		{
			m_VisibleConnectingPanel = true;
		});
	}

	public void sendGetEventCurrencyActionLog(int eventId, int count, EventCurrencyType type = EventCurrencyType.NONE)
	{
		m_VisibleConnectingPanel = UIController.sInstance.m_NetworkConnectPanel.activeSelf;
		Singleton<HTTPRequest2>.I.RequestAPI("/actionlog/geteventcurrency", HTTP.MakePostParams2("eventId", eventId.ToString(), "count", count.ToString(), "type", type.ToString()), (LogModel result) =>
		{
			m_VisibleConnectingPanel = true;
		}, () =>
		{
			m_VisibleConnectingPanel = true;
		});
	}

	public void sendUseEventCurrencyActionLog(int eventId, int itemId, int count, int totalCount)
	{
		m_VisibleConnectingPanel = UIController.sInstance.m_NetworkConnectPanel.activeSelf;
		Singleton<HTTPRequest2>.I.RequestAPI("/actionlog/useeventcurrency", HTTP.MakePostParams2("eventId", eventId.ToString(), "itemId", itemId.ToString(), "count", count.ToString(), "totalCount", totalCount.ToString()), (LogModel result) =>
		{
			m_VisibleConnectingPanel = true;
		}, () =>
		{
			m_VisibleConnectingPanel = true;
		});
	}

	public void sendTapButterflyActionLog(int itemId, int count)
	{
		m_VisibleConnectingPanel = UIController.sInstance.m_NetworkConnectPanel.activeSelf;
		Singleton<HTTPRequest2>.I.RequestAPI("/actionlog/tapbutterfly", HTTP.MakePostParams2("itemId", itemId.ToString(), "count", count.ToString()), (LogModel result) =>
		{
			m_VisibleConnectingPanel = true;
		}, () =>
		{
			m_VisibleConnectingPanel = true;
		});
	}

	public void sendTapMoleActionLog(int itemId, int count)
	{
		m_VisibleConnectingPanel = UIController.sInstance.m_NetworkConnectPanel.activeSelf;
		Singleton<HTTPRequest2>.I.RequestAPI("/actionlog/tapmole", HTTP.MakePostParams2("itemId", itemId.ToString(), "count", count.ToString()), (LogModel result) =>
		{
			m_VisibleConnectingPanel = true;
		}, () =>
		{
			m_VisibleConnectingPanel = true;
		});
	}

	public void sendTapBigMoleActionLog(List<Pair<ItemList, int>> getItems, int tapCount)
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < getItems.Count; i++)
		{
			stringBuilder.Append("(").Append((int)getItems[i].Key).Append(",")
				.Append(getItems[i].Value)
				.Append(")");
			if (i != getItems.Count - 1)
			{
				stringBuilder.Append(",");
			}
		}
		m_VisibleConnectingPanel = UIController.sInstance.m_NetworkConnectPanel.activeSelf;
		Singleton<HTTPRequest2>.I.RequestAPI("/actionlog/tapbigmole", HTTP.MakePostParams2("getItems", stringBuilder.ToString(), "tapCount", tapCount.ToString()), (LogModel result) =>
		{
			m_VisibleConnectingPanel = true;
		}, () =>
		{
			m_VisibleConnectingPanel = true;
		});
	}

	public void sendTapCrabActionLog(int itemId, int count)
	{
		m_VisibleConnectingPanel = UIController.sInstance.m_NetworkConnectPanel.activeSelf;
		Singleton<HTTPRequest2>.I.RequestAPI("/actionlog/tapcrab", HTTP.MakePostParams2("itemId", itemId.ToString(), "count", count.ToString()), (LogModel result) =>
		{
			m_VisibleConnectingPanel = true;
		}, () =>
		{
			m_VisibleConnectingPanel = true;
		});
	}

	public void sendTapBigCrabActionLog(List<Pair<ItemList, int>> getItems, int tapCount)
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < getItems.Count; i++)
		{
			stringBuilder.Append("(").Append((int)getItems[i].Key).Append(",")
				.Append(getItems[i].Value)
				.Append(")");
			if (i != getItems.Count - 1)
			{
				stringBuilder.Append(",");
			}
		}
		m_VisibleConnectingPanel = UIController.sInstance.m_NetworkConnectPanel.activeSelf;
		Singleton<HTTPRequest2>.I.RequestAPI("/actionlog/tapbigcrab", HTTP.MakePostParams2("getItems", stringBuilder.ToString(), "tapCount", tapCount.ToString()), (LogModel result) =>
		{
			m_VisibleConnectingPanel = true;
		}, () =>
		{
			m_VisibleConnectingPanel = true;
		});
	}

	public void sendGetItemByOrderActionLog(List<Pair<ItemList, int>> getItems)
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < getItems.Count; i++)
		{
			stringBuilder.Append("(").Append((int)getItems[i].Key).Append(",")
				.Append(getItems[i].Value)
				.Append(")");
			if (i != getItems.Count - 1)
			{
				stringBuilder.Append(",");
			}
		}
		m_VisibleConnectingPanel = UIController.sInstance.m_NetworkConnectPanel.activeSelf;
		Singleton<HTTPRequest2>.I.RequestAPI("/actionlog/getitembyorder", HTTP.MakePostParams2("getItems", stringBuilder.ToString()), (LogModel result) =>
		{
			m_VisibleConnectingPanel = true;
		}, () =>
		{
			m_VisibleConnectingPanel = true;
		});
	}

	public void SendSeedCountsActionLog(List<Pair<ItemList, int>> seeds)
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < seeds.Count; i++)
		{
			stringBuilder.Append("(").Append((int)seeds[i].Key).Append(",")
				.Append(seeds[i].Value)
				.Append(")");
			if (i != seeds.Count - 1)
			{
				stringBuilder.Append(",");
			}
		}
		m_VisibleConnectingPanel = UIController.sInstance.m_NetworkConnectPanel.activeSelf;
		Singleton<HTTPRequest2>.I.RequestAPI("/actionlog/seedcounts", HTTP.MakePostParams2("seedCounts", stringBuilder.ToString()), (LogModel result) =>
		{
			m_VisibleConnectingPanel = true;
		}, () =>
		{
			m_VisibleConnectingPanel = true;
		});
	}

	public void AddRuby(string amount, bool oneTimeLimit)
	{
		string text = ((!oneTimeLimit) ? "0" : "1");
		m_VisibleConnectingPanel = true;
		Singleton<HTTPRequest2>.I.RequestAPI("/gold/add", HTTP.MakePostParams2("amount", amount, "oneTimeLimit", text), (UserMyModel result) =>
		{
			if (result.GetErrorCode() == ErrorCode.NON_ERROR)
			{
				PlayerController.UpdateRuby(result.my.gold);
			}
			else
			{
				UIController.OpenNetworkErrorDialog(result.error);
			}
		});
	}

	public void StartLoginBonus(string debug, bool isResume)
	{
		if (FriendIslandController.In())
		{
			return;
		}
		TutorialLine.StopTutorialByNews = true;
		if (UIController.sInstance != null)
		{
			m_VisibleConnectingPanel = UIController.sInstance.m_NetworkConnectPanel.activeSelf;
		}
		else
		{
			m_VisibleConnectingPanel = false;
		}
		Singleton<HTTPRequest2>.I.RequestAPI("/loginBonus/list", HTTP.MakePostParams2("debug", debug), (LoginBonusModel result) =>
		{
			if (result.isAdd)
			{
				if (result.GetErrorCode() == ErrorCode.NON_ERROR)
				{
					StartCoroutine(OpenLogInBonus(result));
				}
				else
				{
					TutorialLine.StopTutorial = false;
					TutorialLine.StopTutorialByNews = false;
					UIController.OpenNetworkErrorDialog(result.error);
				}
			}
			else
			{
				StartCoroutine(OpenNewsDialog(result.latestNewsId));
				TutorialLine.StopTutorial = false;
			}
			m_VisibleConnectingPanel = true;
		}, () =>
		{
			if (!isResume)
			{
				StartCoroutine(OpenNetworkNoConnection("LoginBonus"));
			}
			else
			{
				TutorialLine.StopTutorial = false;
				TutorialLine.StopTutorialByNews = false;
			}
			m_VisibleConnectingPanel = true;
		});
	}

	public void GetPresentList(Action<PresentListModel> successAct = null, Action failedAct = null)
	{
		if (FriendIslandController.In() || UIController.sInstance == null)
		{
			return;
		}
		m_VisibleConnectingPanel = true;
		string text = string.Empty;
		foreach (int presentId in PlayerController.GetPresentIds())
		{
			text = text + presentId + ",";
		}
		text = text.TrimEnd(',');
		Singleton<HTTPRequest2>.I.RequestAPI("/present/list", HTTP.MakePostParams2("acceptedIds", text), (PresentListModel result) =>
		{
			if (result.GetErrorCode() == ErrorCode.NON_ERROR)
			{
				UIController.GetDialog<PresentBoxDialog>("DialogPresentBox").SetPresentData(result);
				UIController.GetDialog<PresentBoxDialog>("DialogPresentBox").SetPresentInfo(result);
				if (successAct != null)
				{
					successAct(result);
				}
			}
			else
			{
				UIController.OpenNetworkErrorDialog(result.error);
			}
			m_VisibleConnectingPanel = true;
		}, () =>
		{
			if (failedAct != null)
			{
				failedAct();
			}
			m_VisibleConnectingPanel = true;
		});
	}

	public void AcceptPresent(string ids, Action<PresentListModel> successAct)
	{
		m_VisibleConnectingPanel = true;
		Singleton<HTTPRequest2>.I.RequestAPI("/present/accept", HTTP.MakePostParams2("ids", ids), (PresentListModel result) =>
		{
			if (result.GetErrorCode() == ErrorCode.NON_ERROR)
			{
				successAct(result);
			}
			else
			{
				UIController.OpenNetworkErrorDialog(result.error);
			}
		}, () =>
		{
			UIController.OpenNetworkErrorDialog();
		});
	}

	public void InputSerialCode(int campaignId, string serialCode, Action successAct, Action failureAct)
	{
		m_VisibleConnectingPanel = true;
		Debug.Log("campaignId:" + campaignId + " serialCode:" + serialCode);
		Singleton<HTTPRequest2>.I.RequestAPI("/serial/input", HTTP.MakePostParams2("id", campaignId.ToString(), "code", serialCode.ToString()), (PresentListModel result) =>
		{
			if (result.GetErrorCode() == ErrorCode.NON_ERROR)
			{
				if (result.message != null)
				{
					UIController.OpenOkDialogStartCoroutine(string.Empty, result.message, failureAct, null, true);
				}
				successAct();
			}
			else
			{
				UIController.OpenNetworkErrorDialog(result.error);
			}
		}, () =>
		{
			UIController.OpenNetworkErrorDialog();
			failureAct();
		});
	}

	public void FriendQuickPermit(int targetUserId, int friendType, Action<FriendQuickPermitModel> successAct)
	{
		m_VisibleConnectingPanel = true;
		Singleton<HTTPRequest2>.I.RequestAPI("/friend/quickpermit", HTTP.MakePostParams2("targetUserId", targetUserId.ToString(), "friendType", friendType.ToString()), (FriendQuickPermitModel result) =>
		{
			if (result.GetErrorCode() == ErrorCode.NON_ERROR)
			{
				successAct(result);
			}
			else
			{
				UIController.OpenNetworkErrorDialog(result.error);
			}
		}, () =>
		{
			UIController.OpenNetworkErrorDialog();
		});
	}

	public void createGeoHash(double lat, double lon, string hash, Action<GeoCreateFriendModel> onSuccess = null)
	{
		m_VisibleConnectingPanel = true;
		Singleton<HTTPRequest2>.I.RequestAPI("/geo/createfriend", HTTP.MakePostParams2("lat", lat.ToString(), "lon", lon.ToString(), "hash", hash), (GeoCreateFriendModel result) =>
		{
			if (result.GetErrorCode() == ErrorCode.NON_ERROR)
			{
				if (result.success)
				{
					Debug.Log("(success)/geo/createfriend");
				}
				else
				{
					Debug.Log("createGeoHash faild");
				}
			}
			else
			{
				UIController.OpenNetworkErrorDialog(result.error);
			}
			if (onSuccess != null)
			{
				onSuccess(result);
			}
		}, () =>
		{
			UIController.OpenNetworkErrorDialog();
		});
	}

	public void searchGeoHash(double lat, double lon, string hash, Action<GeoSearchFriendModel> onSuccess = null)
	{
		m_VisibleConnectingPanel = true;
		Singleton<HTTPRequest2>.I.RequestAPI("/geo/searchfriend", HTTP.MakePostParams2("lat", lat.ToString(), "lon", lon.ToString(), "hash", hash), (GeoSearchFriendModel result) =>
		{
			if (result.GetErrorCode() == ErrorCode.NON_ERROR)
			{
				if (result.userList != null)
				{
					foreach (FriendListInfoModel user in result.userList)
					{
						Debug.Log("<Color=#00ffff>userId:" + user.friendDetail.userId + " name:" + user.friendDetail.name + " level:" + user.friendDetail.lv + "</Color>");
					}
				}
				else
				{
					Debug.Log("user not found!");
				}
			}
			else
			{
				UIController.OpenNetworkErrorDialog(result.error);
			}
			if (onSuccess != null)
			{
				onSuccess(result);
			}
		}, () =>
		{
			UIController.OpenNetworkErrorDialog();
		});
	}

	public void FriendRemove(int targetUserId, Action<FriendRemoveModel> successAct, Action failedAct)
	{
		m_VisibleConnectingPanel = true;
		Singleton<HTTPRequest2>.I.RequestAPI("/friend/remove", HTTP.MakePostParams2("targetUserId", targetUserId.ToString()), (FriendRemoveModel result) =>
		{
			if (result.GetErrorCode() == ErrorCode.NON_ERROR)
			{
				successAct(result);
			}
			else
			{
				UIController.OpenNetworkErrorDialog(result.error);
				failedAct();
			}
		}, () =>
		{
			UIController.OpenNetworkErrorDialog();
		});
	}

	public void GetFriendInviteInfo(Action<FriendInviteInfoModel> successAct)
	{
		m_VisibleConnectingPanel = true;
		Singleton<HTTPRequest2>.I.RequestAPI("/invite/status", (FriendInviteInfoModel result) =>
		{
			if (result.GetErrorCode() == ErrorCode.NON_ERROR)
			{
				successAct(result);
			}
			else
			{
				UIController.OpenNetworkErrorDialog(result.error);
			}
		}, () =>
		{
			UIController.OpenNetworkErrorDialog();
		});
	}

	public void GetOneTimePassInfo(Action<OneTimePassInfoModel> successAct)
	{
		m_VisibleConnectingPanel = true;
		Singleton<HTTPRequest2>.I.RequestAPI("/invite/getonetimepass", (OneTimePassInfoModel result) =>
		{
			if (result.GetErrorCode() == ErrorCode.NON_ERROR)
			{
				successAct(result);
			}
			else
			{
				UIController.OpenNetworkErrorDialog(result.error);
			}
		}, () =>
		{
			UIController.OpenNetworkErrorDialog();
		});
	}

	public void FriendFollow(int targetUserId, Action<FriendFollowModel> successAct, Action<FriendFollowModel> errorFailedAct = null, Action failedAct = null)
	{
		m_VisibleConnectingPanel = true;
		Singleton<HTTPRequest2>.I.RequestAPI("/friend/follow", HTTP.MakePostParams2("targetUserId", targetUserId.ToString()), (FriendFollowModel result) =>
		{
			if (result.GetErrorCode() == ErrorCode.NON_ERROR)
			{
				successAct(result);
			}
			else
			{
				if (errorFailedAct != null)
				{
					errorFailedAct(result);
				}
				UIController.OpenNetworkErrorDialog(result.error);
			}
		}, () =>
		{
			if (failedAct != null)
			{
				failedAct();
			}
			UIController.OpenNetworkErrorDialog();
		});
	}

	public void FriendUnfollow(int targetUserId, Action<FriendUnfollowModel> successAct, Action<FriendUnfollowModel> errorFailedAct = null, Action failedAct = null)
	{
		m_VisibleConnectingPanel = true;
		Singleton<HTTPRequest2>.I.RequestAPI("/friend/unfollow", HTTP.MakePostParams2("targetUserId", targetUserId.ToString()), (FriendUnfollowModel result) =>
		{
			if (result.GetErrorCode() == ErrorCode.NON_ERROR)
			{
				successAct(result);
			}
			else
			{
				if (errorFailedAct != null)
				{
					errorFailedAct(result);
				}
				UIController.OpenNetworkErrorDialog(result.error);
			}
		}, () =>
		{
			if (failedAct != null)
			{
				failedAct();
			}
			UIController.OpenNetworkErrorDialog();
		});
	}

	public void FriendForceFollow(int targetUserId, Action<FriendFollowModel> successAct, Action<FriendFollowModel> errorFailedAct = null, Action failedAct = null)
	{
		m_VisibleConnectingPanel = true;
		Singleton<HTTPRequest2>.I.RequestAPI("/friend/forcefollow", HTTP.MakePostParams2("targetUserId", targetUserId.ToString()), (FriendFollowModel result) =>
		{
			if (result.GetErrorCode() == ErrorCode.NON_ERROR)
			{
				successAct(result);
			}
			else
			{
				if (errorFailedAct != null)
				{
					errorFailedAct(result);
				}
				UIController.OpenNetworkErrorDialog(result.error);
			}
		}, () =>
		{
			if (failedAct != null)
			{
				failedAct();
			}
			UIController.OpenNetworkErrorDialog();
		});
	}

	public void GetFriendFollowList(Action<FriendFollowListModel> successAct, Action failedAct, int shopLevel = -1, int extendFieldLevel = -1)
	{
		m_VisibleConnectingPanel = true;
		Singleton<HTTPRequest2>.I.RequestAPI("/friend/followlist", HTTP.MakePostParams2("shopLevel", shopLevel.ToString(), "extendFieldLevel", extendFieldLevel.ToString()), (FriendFollowListModel result) =>
		{
			if (result.GetErrorCode() == ErrorCode.NON_ERROR)
			{
				for (int i = 0; i < result.friends.Count; i++)
				{
				}
				successAct(result);
			}
			else
			{
				UIController.OpenNetworkErrorDialog(result.error);
				if (failedAct != null)
				{
					failedAct();
				}
			}
		}, () =>
		{
			UIController.OpenNetworkErrorDialog();
			if (failedAct != null)
			{
				failedAct();
			}
		});
	}

	public void GetFriendFollowerList(int offset, int limit, Action<FriendFollowerListModel> successAct, Action failedAct)
	{
		m_VisibleConnectingPanel = true;
		Singleton<HTTPRequest2>.I.RequestAPI("/friend/followerlist", HTTP.MakePostParams2("offset", offset.ToString(), "limit", limit.ToString()), (FriendFollowerListModel result) =>
		{
			if (result.GetErrorCode() == ErrorCode.NON_ERROR)
			{
				successAct(result);
			}
			else
			{
				UIController.OpenNetworkErrorDialog(result.error);
				if (failedAct != null)
				{
					failedAct();
				}
			}
		}, () =>
		{
			UIController.OpenNetworkErrorDialog();
			if (failedAct != null)
			{
				failedAct();
			}
		});
	}

	public void GetRecommendUserList(int limit, Action<RecommendUserListModel> successAct, Action failedAct)
	{
		m_VisibleConnectingPanel = true;
		Singleton<HTTPRequest2>.I.RequestAPI("/recommenduser/list", HTTP.MakePostParams2("limit", limit.ToString()), (RecommendUserListModel result) =>
		{
			if (result.GetErrorCode() == ErrorCode.NON_ERROR)
			{
				successAct(result);
			}
			else
			{
				UIController.OpenNetworkErrorDialog(result.error);
				if (failedAct != null)
				{
					failedAct();
				}
			}
		}, () =>
		{
			UIController.OpenNetworkErrorDialog();
			if (failedAct != null)
			{
				failedAct();
			}
		});
	}

	public void FriendInvite(string inviteCode, Action successAct, Action failureAct)
	{
		m_VisibleConnectingPanel = true;
		Singleton<HTTPRequest2>.I.RequestAPI("/friend/invite", HTTP.MakePostParams2("inviteCode", inviteCode), (FriendInviteModel result) =>
		{
			switch (result.GetErrorCode())
			{
			case ErrorCode.NON_ERROR:
				if (result.message != null)
				{
					InviteDialogManager component2 = GameObject.Find("DialogInvite").GetComponent<InviteDialogManager>();
					if (component2 != null)
					{
						component2.SetFriendUserid(result.FriendUserId);
					}
					UIController.OpenInviteDialogStartCoroutine("DialogErrorMessage", result.message, failureAct, null, true);
				}
				successAct();
				break;
			case ErrorCode.ERR_FRIEND_ALREADY_FOLLOW:
			{
				Debug.Log("Invite is Ok, but Already followed");
				InviteDialogManager component3 = GameObject.Find("DialogInvite").GetComponent<InviteDialogManager>();
				if (component3 != null)
				{
					component3.SetFriendUserid(result.FriendUserId);
				}
				UIController.OpenInviteDialogStartCoroutine("DialogErrorMessage", result.message, failureAct, null, true);
				successAct();
				break;
			}
			case ErrorCode.ERR_FRIEND_CAN_NOT_APPLY_OVER_MY_FOLLOW_MAX_COUNT:
			{
				Debug.Log("Invite is Ok, but too much favarite islands");
				InviteDialogManager component = GameObject.Find("DialogInvite").GetComponent<InviteDialogManager>();
				if (component != null)
				{
					component.SetFriendUserid(result.FriendUserId);
				}
				UIController.OpenInviteDialogStartCoroutine("DialogErrorMessage", result.message, failureAct, null, true);
				successAct();
				break;
			}
			default:
				Debug.Log("Invite Code Error");
				UIController.OpenNetworkErrorDialog(result.error);
				failureAct();
				break;
			}
		}, () =>
		{
			UIController.OpenNetworkErrorDialog();
			failureAct();
		});
	}

	public void FriendEasyInvite(string inviteCode, Action successAct, Action failureAct)
	{
		m_VisibleConnectingPanel = true;
		Singleton<HTTPRequest2>.I.RequestAPI("/friend/easyinvite", HTTP.MakePostParams2("inviteCode", inviteCode), (FriendInviteModel result) =>
		{
			if (result.GetErrorCode() == ErrorCode.NON_ERROR)
			{
				if (result.message != null)
				{
					UIController.OpenOkDialogStartCoroutine(string.Empty, result.message, failureAct, null, true);
				}
				successAct();
			}
			else
			{
				UIController.OpenNetworkErrorDialog(result.error);
			}
		}, () =>
		{
			UIController.OpenNetworkErrorDialog();
			failureAct();
		});
	}

	public void GetInviteIncentive(string inviteCode, Action<FriendInviteInfoModel> successAct)
	{
		m_VisibleConnectingPanel = true;
		Singleton<HTTPRequest2>.I.RequestAPI("/friend/getinviteincentive", (FriendInviteInfoModel result) =>
		{
			if (result.GetErrorCode() == ErrorCode.NON_ERROR)
			{
				successAct(result);
			}
			else
			{
				UIController.OpenNetworkErrorDialog(result.error);
			}
		}, () =>
		{
			UIController.OpenNetworkErrorDialog();
		});
	}

	public void CanInvite(Action successAct)
	{
		m_VisibleConnectingPanel = false;
		Singleton<HTTPRequest2>.I.RequestAPI("/invite/caninvite", (CanInviteInfoModel result) =>
		{
			if (result.GetErrorCode() == ErrorCode.NON_ERROR)
			{
				if (result.canInvite)
				{
					successAct();
				}
			}
			else
			{
				Debug.Log("dekinaiyo");
			}
		}, () =>
		{
		});
	}

	public void EnabledSerialCodeButton(Action successAct)
	{
		m_VisibleConnectingPanel = false;
		Singleton<HTTPRequest2>.I.RequestAPI("/serial/enabledbutton", (SerialButtonEnabledModel result) =>
		{
			if (result.GetErrorCode() == ErrorCode.NON_ERROR)
			{
				if (result.isEnabled)
				{
					successAct();
				}
			}
			else
			{
				Debug.Log("Serial Code Input Button is Disabled");
			}
		}, () =>
		{
		});
	}

	public void ErrorCookie()
	{
		Singleton<HTTPRequest2>.I.RequestAPI("/debug/errorcookie", (UserMyModel result) =>
		{
		}, () =>
		{
		});
	}

	public void GetAdvancedStatus(Action<AdvancedModel> onSuccessd, bool isOpen = true)
	{
		m_VisibleConnectingPanel = false;
		Singleton<HTTPRequest2>.I.RequestAPI("/advanced/checkstatus", (AdvancedModel result) =>
		{
			if (result.GetErrorCode() == ErrorCode.NON_ERROR)
			{
				m_VisibleConnectingPanel = true;
				if (onSuccessd != null)
				{
					onSuccessd(result);
				}
			}
			else
			{
				if (isOpen)
				{
					UIController.OpenNetworkErrorDialog(result.error);
				}
				m_VisibleConnectingPanel = true;
			}
			UIController.SetNetworkConnectPanel(false);
		}, () =>
		{
			if (isOpen)
			{
				UIController.OpenNetworkErrorDialog();
				Debug.LogError("SaveBackup. Request Error");
				m_VisibleConnectingPanel = true;
				UIController.SetNetworkConnectPanel(false);
			}
		});
	}

	public void CheckAdvancedAccount(Action<RegisterModel> successd)
	{
	}

	public void ChangeAdvancedPassWord(string oldpassword, string newpassword, string renewpassword)
	{
		Singleton<HTTPRequest2>.I.RequestAPI("/advanced/changepassword", HTTP.MakePostParams2("currentPassword", oldpassword, "newPassword", newpassword, "newPasswordConfirm", renewpassword), (AdvancedModel result) =>
		{
			if (result.GetErrorCode() == ErrorCode.NON_ERROR)
			{
				StartCoroutine(UIController.OpenOkDialog(string.Empty, GameString.GetString("ADVANCED_PASSWORD_CHANGE_SUCCESS"), null));
			}
			else
			{
				UIController.OpenNetworkErrorDialog(result.error);
			}
		}, () =>
		{
			Debug.LogError("SaveBackup. Request Error");
			UIController.OpenNetworkErrorDialog();
		});
	}

	public void GetMyIsland(Action<FriendMyIslandModel> onSuccess, Action onFailed, bool isBackground = false)
	{
		Singleton<HTTPRequest2>.I.RequestAPI("/friendisland/myisland", (FriendMyIslandModel result) =>
		{
			if (result.GetErrorCode() == ErrorCode.NON_ERROR)
			{
				Debug.Log("success");
				onSuccess(result);
			}
			else if (!isBackground)
			{
				UIController.OpenNetworkErrorDialog(result.error, onFailed);
			}
		}, () =>
		{
			if (!isBackground)
			{
				UIController.OpenNetworkErrorDialog(null, onFailed);
			}
		});
	}

	public void SetIslandName(string name, string shopLevel, string extendFieldLevel)
	{
		Singleton<HTTPRequest2>.I.RequestAPI("/friendisland/create", HTTP.MakePostParams2("name", name, "shopLevel", shopLevel, "extendFieldLevel", extendFieldLevel), (FriendIslandCreateModel result) =>
		{
			switch (result.GetErrorCode())
			{
			case ErrorCode.NON_ERROR:
				if (result.success)
				{
					StartCoroutine(UpdateIslandNameDialog.OnSuccessUpdateIslandName());
					sInstance.GetPresentList();
				}
				else
				{
					UIController.OpenNetworkErrorDialog();
				}
				break;
			case ErrorCode.ERR_FRIENDISLAND_ALREADY_REGISTERED:
				UIController.OpenNetworkErrorDialog(result.error, () =>
				{
					StartCoroutine(UpdateIslandNameDialog.OnSuccessUpdateIslandName());
				});
				break;
			default:
				UIController.OpenNetworkErrorDialog(result.error);
				break;
			}
		}, () =>
		{
			UIController.OpenNetworkErrorDialog();
		});
	}

	public void SetIslandDeco(int decoType, string time, int rubyCount)
	{
		Singleton<HTTPRequest2>.I.RequestAPI("/friendisland/setislanddeco", HTTP.MakePostParams2("islandDecoType", decoType.ToString()), (FriendSetIslandDecoModel result) =>
		{
			switch (result.GetErrorCode())
			{
			case ErrorCode.NON_ERROR:
				StartCoroutine(PreviewIslandDeco.OnSuccessSetIslandDeco());
				if (result.my != null)
				{
					PlayerController.UpdateRuby(result.my.gold);
				}
				break;
			case ErrorCode.ERR_FRIENDISLAND_LACK_GOLD:
			{
				Dictionary<string, int> data = new Dictionary<string, int> { 
				{
					"LostRuby",
					rubyCount - result.my.gold
				} };
				UIController.OpenCautionDialog(CautionDialog.CautionType.SHORTAGE_RUBY, data);
				UIController.GetDialog<UseRubyDialog>("DialogUseRuby").ResetDoubleTouch();
				break;
			}
			default:
				UIController.OpenNetworkErrorDialog(result.error, () =>
				{
					StartCoroutine(PreviewIslandDeco.OnFailedSetIslandDeco());
				});
				break;
			}
		}, () =>
		{
			UIController.OpenNetworkErrorDialog();
		});
	}

	public void ChangeIslandName(string name)
	{
		Singleton<HTTPRequest2>.I.RequestAPI("/friendisland/changename", HTTP.MakePostParams2("name", name), (FriendChangeNameModel result) =>
		{
			if (result.GetErrorCode() == ErrorCode.NON_ERROR)
			{
				StartCoroutine(UpdateIslandNameDialog.OnSuccessUpdateIslandName());
			}
			else
			{
				UIController.OpenNetworkErrorDialog(result.error);
			}
		}, () =>
		{
			UIController.OpenNetworkErrorDialog();
		});
	}

	public void AddLikeCount(int friendUserId, Action onSuccess = null)
	{
		Singleton<HTTPRequest2>.I.RequestAPI("/friendisland/addlike", HTTP.MakePostParams2("friendUserId", friendUserId.ToString()), (FriendAddLikeCountModel result) =>
		{
			switch (result.GetErrorCode())
			{
			case ErrorCode.NON_ERROR:
				FriendIslandController.SetFriendIslandDetail(result.friendIsland.friendDetail);
				if (onSuccess != null)
				{
					onSuccess();
				}
				break;
			case ErrorCode.ERR_FRIENDISLAND_ALREADY_LIKE:
				TouchController.sInstance.CreateUICaution(UIController.sInstance.m_LikeButton.transform, GameString.GetString("LIKE_LIMIT_NYANKO_TEXT"), new Color(0.11f, 0.32f, 0.36f, 1f), new Vector3(-70f, 50f, 0f));
				break;
			default:
				UIController.OpenNetworkErrorDialog(result.error);
				break;
			}
		}, () =>
		{
			UIController.OpenNetworkErrorDialog();
		});
	}

	public void GetFriendIslandData(int friendUserId, Action<FriendIslandFromUserIdModel> onSuccess, Action onFailed)
	{
		Singleton<HTTPRequest2>.I.RequestAPI("/friendisland/getfriendislandinformation", HTTP.MakePostParams2("friendUserId", friendUserId.ToString()), (FriendIslandFromUserIdModel result) =>
		{
			if (result.GetErrorCode() == ErrorCode.NON_ERROR)
			{
				Debug.Log("success");
				onSuccess(result);
			}
			else
			{
				UIController.OpenNetworkErrorDialog(result.error, onFailed);
			}
		}, () =>
		{
			UIController.OpenNetworkErrorDialog(null, onFailed);
		});
	}

	public void setFishingAchievement(int fishId, FishingModel.FishRecord record, Action<FishingAchievementModel> onSuccess, Action onFailed)
	{
		Singleton<HTTPRequest2>.I.RequestAPI("/fishing/getachieve", HTTP.MakePostParams2("fishId", fishId.ToString(), "achieve1", record.achieve1_state.ToString(), "achieve2", record.achieve2_state.ToString(), "achieve3", record.achieve3_state.ToString()), (FishingAchievementModel result) =>
		{
			if (result.GetErrorCode() == ErrorCode.NON_ERROR)
			{
				if (result.acceptCount > 0)
				{
					GetPresentList();
				}
				onSuccess(result);
			}
			else
			{
				onFailed();
			}
		}, () =>
		{
			onFailed();
		});
	}

	public void setFishingEventParameters(DialogBase dialog, int versionId, int length, int count, Action<FishingEventModel> onSuccess, Action onFailed)
	{
		Singleton<HTTPRequest2>.I.RequestAPI("/fishing/seteventparam", HTTP.MakePostParams2("version", versionId.ToString(), "length", length.ToString(), "count", count.ToString()), (FishingEventModel result) =>
		{
			if (result.GetErrorCode() == ErrorCode.NON_ERROR)
			{
				if (onSuccess != null)
				{
					onSuccess(result);
				}
				FishingController.CheckFishingEventNumber(result.versionId);
				int getPresentNum = FishingController.GetGetPresentNum();
				if (getPresentNum < result.alreadyGotPresentNum)
				{
					sInstance.GetPresentList();
					FishingController.UpdateGetPresentNum(result.alreadyGotPresentNum);
				}
			}
			else
			{
				onFailed();
				UIController.CloseDialog(dialog.name, () =>
				{
					UIController.OpenNetworkErrorDialog(result.error);
				});
			}
		}, () =>
		{
			onFailed();
			UIController.CloseDialog(dialog.name, () =>
			{
				UIController.OpenNetworkErrorDialog();
			});
		});
	}

	public void setFlowerPointEventParameters(DialogBase dialog, string key, int point, int count, Action<FlowerPointEventRecvModel> onSuccess, Action onFailed)
	{
		Singleton<HTTPRequest2>.I.RequestAPI("/flower/seteventparam", HTTP.MakePostParams2("key", key, "point", point.ToString(), "count", count.ToString()), (FlowerPointEventRecvModel result) =>
		{
			if (result.GetErrorCode() == ErrorCode.NON_ERROR)
			{
				if (onSuccess != null)
				{
					onSuccess(result);
				}
				if (FlowerPointEventController.I.m_SaveData.presentNum < result.alreadyGotPresentNum)
				{
					sInstance.GetPresentList();
					FlowerPointEventController.I.m_SaveData.presentNum = result.alreadyGotPresentNum;
				}
			}
			else
			{
				onFailed();
				UIController.CloseDialog(dialog.name, () =>
				{
					UIController.OpenNetworkErrorDialog(result.error);
				});
			}
		}, () =>
		{
			onFailed();
			UIController.CloseDialog(dialog.name, () =>
			{
				UIController.OpenNetworkErrorDialog();
			});
		});
	}

	public void setExplorerPointEventParameters(DialogBase dialog, string key, int point, int count, Action<ExplorerPointEventRecvModel> onSuccess, Action onFailed)
	{
		Singleton<HTTPRequest2>.I.RequestAPI("/explorer/seteventparam", HTTP.MakePostParams2("key", key, "point", point.ToString(), "count", count.ToString()), (ExplorerPointEventRecvModel result) =>
		{
			if (result.GetErrorCode() == ErrorCode.NON_ERROR)
			{
				if (onSuccess != null)
				{
					onSuccess(result);
				}
				if (ExplorerPointEventController.I.m_SaveData.presentNum < result.alreadyGotPresentNum)
				{
					sInstance.GetPresentList();
					ExplorerPointEventController.I.m_SaveData.presentNum = result.alreadyGotPresentNum;
				}
			}
			else
			{
				onFailed();
				UIController.CloseDialog(dialog.name, () =>
				{
					UIController.OpenNetworkErrorDialog(result.error);
				});
			}
		}, () =>
		{
			onFailed();
			UIController.CloseDialog(dialog.name, () =>
			{
				UIController.OpenNetworkErrorDialog();
			});
		});
	}

	public void TwitterDeposit(Action<TwitterDepositModel> successAct, Action alreadyDepositAct, Action failedAct = null)
	{
		m_VisibleConnectingPanel = true;
		Singleton<HTTPRequest2>.I.RequestAPI("/sns/twitterdeposit", (TwitterDepositModel result) =>
		{
			switch (result.GetErrorCode())
			{
			case ErrorCode.NON_ERROR:
				successAct(result);
				break;
			case ErrorCode.ERR_SNS_TWITTER_ALREADY_DEPOSIT:
				alreadyDepositAct();
				break;
			case ErrorCode.ERR_SNS_TWITTER_OUT_OF_TERM:
				alreadyDepositAct();
				break;
			default:
				failedAct();
				break;
			}
		}, () =>
		{
			failedAct();
		});
	}

	public void FacebookReward()
	{
		Singleton<HTTPRequest2>.I.RequestAPI("/facebook/facebookreward", (FacebookRewardModel result) =>
		{
			Debug.LogError(result);
		});
	}

	public void GetFunctionNote(Action<FunctionNoteRecvModel> onSuccess, Action onFailed)
	{
		Singleton<HTTPRequest2>.I.RequestAPI("/function/getfunctionnote", (FunctionNoteRecvModel result) =>
		{
			if (result.GetErrorCode() == ErrorCode.NON_ERROR)
			{
				if (onSuccess != null)
				{
					onSuccess(result);
				}
			}
			else
			{
				onFailed();
				Debug.Log("@@@ WebRequest Failed. " + result.error);
			}
		}, () =>
		{
			onFailed();
			Debug.Log("@@@ WebRequest Failed");
		});
	}

	public void GetTutorialSkipNote(Action<TutorialSkipNoteRecvModel> onSuccess, Action onFailed)
	{
		Singleton<HTTPRequest2>.I.RequestAPI("/tutorialskip/getskipnote", (TutorialSkipNoteRecvModel result) =>
		{
			if (result.GetErrorCode() == ErrorCode.NON_ERROR)
			{
				if (onSuccess != null)
				{
					onSuccess(result);
				}
			}
			else
			{
				onFailed();
				Debug.Log("@@@ WebRequest Failed. " + result.error);
			}
		}, () =>
		{
			onFailed();
			Debug.Log("@@@ WebRequest Failed");
		});
	}

	public IEnumerator OpenLogInBonus(LoginBonusModel result)
	{
		while (TouchController.GetTouchingFlag() || !TouchController.m_TouchableFlag || !(Singleton<DialogManager>.I.ForefrontPanel == null) || !BootController.QuitBootScene || FriendIslandController.In())
		{
			yield return null;
		}
		UIController.GetDialog<LoginBonusDialog>("DialogLoginBonus").m_LoginBonusModel = result;
		sInstance.GetPresentList();
		UIController.OpenDialog("DialogLoginBonus");
		if (result.my != null)
		{
			PlayerController.UpdateRuby(result.my.gold);
		}
	}

	public IEnumerator OpenNetworkNoConnection(string type)
	{
		while (TouchController.GetTouchingFlag() || !TouchController.m_TouchableFlag || !(Singleton<DialogManager>.I.ForefrontPanel == null) || !BootController.QuitBootScene)
		{
			yield return null;
		}
		UIController.OpenNetworkNoConnection(type);
	}

	public void OpenNewsDialogCoroutine(int newsId)
	{
		StartCoroutine(OpenNewsDialog(newsId));
	}

	public IEnumerator OpenNewsDialog(int newsId)
	{
		while (FriendIslandController.In() || TouchController.GetTouchingFlag() || !TouchController.m_TouchableFlag || !(Singleton<DialogManager>.I.ForefrontPanel == null) || !BootController.QuitBootScene || FriendIslandController.In())
		{
			yield return null;
		}
		if (newsId > PlayerController.GetLatestNewsId() && PlayerController.GetLevel() > 1)
		{
			PlayerController.SetLatestNewsId(newsId);
			UIController.sInstance.OpenNewsDialog();
		}
		else
		{
			TutorialLine.StopTutorialByNews = false;
		}
	}

	public void sendExplorerActionLog(Dictionary<ItemList, int> getItems, ItemList useItem, int amount, int rubyCount)
	{
		ItemList[] array = new ItemList[getItems.Keys.Count];
		getItems.Keys.CopyTo(array, 0);
		string text = string.Empty;
		for (int i = 0; i < array.Count(); i++)
		{
			string text2 = text;
			text = text2 + "(" + array[i].ToString() + "," + getItems[array[i]] + ")";
			if (i != array.Count() - 1)
			{
				text += ",";
			}
		}
		Singleton<HTTPRequest2>.I.RequestAPI("/actionlog/playexploring", HTTP.MakePostParams2("getItems", text, "useTool", useItem.ToString(), "toolAmount", amount.ToString(), "rubyCount", rubyCount.ToString()), (LogModel result) =>
		{
			m_VisibleConnectingPanel = true;
		}, () =>
		{
			m_VisibleConnectingPanel = true;
		});
	}

	public void sendExplorerPointEventActionLog(Dictionary<ItemList, int> getItems, int point)
	{
		ItemList[] array = new ItemList[getItems.Keys.Count];
		getItems.Keys.CopyTo(array, 0);
		string text = string.Empty;
		for (int i = 0; i < array.Count(); i++)
		{
			string text2 = text;
			text = text2 + "(" + array[i].ToString() + "," + getItems[array[i]] + ")";
			if (i != array.Count() - 1)
			{
				text += ",";
			}
		}
		Singleton<HTTPRequest2>.I.RequestAPI("/actionlog/explorerpointevent", HTTP.MakePostParams2("point", point.ToString(), "getItems", text), (LogModel result) =>
		{
			m_VisibleConnectingPanel = true;
		}, () =>
		{
			m_VisibleConnectingPanel = true;
		});
	}

	public void SendSeedCounts()
	{
		if (!TutorialController.IsTutorialEnd("SearchSeed"))
		{
			return;
		}
		List<Pair<ItemList, int>> list = new List<Pair<ItemList, int>>();
		foreach (ItemList flowerSeed in FlowerBedSettingsUtil.I.FlowerSeedList)
		{
			list.Add(new Pair<ItemList, int>(flowerSeed, PlayerController.GetItemCount(flowerSeed)));
		}
	}

	public void SendEventCurrencyStatus(int eventId, int itemId, int count, int totalCount)
	{
		m_VisibleConnectingPanel = UIController.sInstance.m_NetworkConnectPanel.activeSelf;
		Singleton<HTTPRequest2>.I.RequestAPI("/event/eventcurrencystatus", HTTP.MakePostParams2("eventId", eventId.ToString(), "itemId", itemId.ToString(), "count", count.ToString(), "totalCount", totalCount.ToString()), (EventCurrencyStatusModel result) =>
		{
			m_VisibleConnectingPanel = true;
		}, () =>
		{
			m_VisibleConnectingPanel = true;
		});
	}

	public void sendFisheryActionLog(int fishingLevel, ItemList useBoat, ItemList useRoute, Dictionary<ItemList, int> getItems)
	{
		ItemList[] array = new ItemList[getItems.Keys.Count];
		getItems.Keys.CopyTo(array, 0);
		string text = string.Empty;
		for (int i = 0; i < array.Count(); i++)
		{
			string text2 = text;
			text = text2 + "(" + array[i].ToString() + "," + getItems[array[i]] + ")";
			if (i != array.Count() - 1)
			{
				text += ",";
			}
		}
		Singleton<HTTPRequest2>.I.RequestAPI("/actionlog/playfishery", HTTP.MakePostParams2("fishingLevel", fishingLevel.ToString(), "useBoat", useBoat.ToString(), "useRoute", useRoute.ToString(), "getItems", text), (LogModel result) =>
		{
			m_VisibleConnectingPanel = true;
		}, () =>
		{
			m_VisibleConnectingPanel = true;
		});
	}
}
