using System.Collections;
using UnityEngine;

public class ConfigDialog : DialogBase
{
	public enum PageType
	{
		TOP = 0,
		STOPPER = 1,
		SECURITY = 2,
		NONE = 3
	}

	public OnOffButton m_SEButton;

	public OnOffButton m_BGMButton;

	public OnOffButton m_PushButton;

	public OnOffButton m_StopperButton;

	public OnOffButton m_SecurityButton;

	public OnOffButton m_SNSButton;

	public OnOffButton m_SEButtonUS;

	public OnOffButton m_BGMButtonUS;

	public OnOffButton m_PushButtonUS;

	public GameObject m_BackButton;

	public GameObject m_TopGroup;

	public GameObject m_TopGroupUS;

	public GameObject m_StopperOnMessage;

	public GameObject m_StopperOffMessage;

	public GameObject m_SecurityGroup;

	public GameObject m_DetailText;

	public GameObject m_InputPasswordGroup;

	public GameObject m_SetPasswordGroup;

	public GameObject m_InputErrorText;

	public GameObject m_SetErrorText;

	public GameObject m_SecurityOnMessage;

	public GameObject m_SecurityOffMessage;

	public GameObject m_PresentBoxButton;

	public GameObject m_PresentBoxButtonUS;

	public Keyboard m_NewPassword;

	public Keyboard m_ConfirmPassword;

	public Keyboard m_InputPassword;

	private PageType m_PageType;

	private Keyboard m_CurrentKeyboard;

	private bool m_SecurityError;

	public GameObject m_SerialButton;

	public GameObject m_AchievementButton;

	public GameObject m_AdvancedButton;

	public GameObject m_AdvancedButtonUS;

	public GameObject m_ParentSprite;

	public GameObject m_TitleSprite;

	private Transform localPanel;
    private TextMeshHelper heading, info, footnote, tips, rateText, saveText, loadText;
    private GameObject saveButton, restoreButton;
    private FarmFiles.Snapshot snapshot;
    private string pending;
    private float confirmAt;

    static readonly Color Brown = new Color(0.36f, 0.21f, 0.105f);
    static readonly Color Green = new Color(0.13f, 0.45f, 0.23f);
    static readonly Color Rose = new Color(0.77f, 0.13f, 0.25f);

    static void SetLabel(TextMeshHelper label, string text, Color color, float size)
    {
        label.m_GameString = label.KeyString = string.Empty;
        label.useAnimation = false;
        label.isAutoLineFeed = false;
        label.Color = color;
        var mesh = label.GetComponent<TextMesh>();
        mesh.characterSize = size;
        mesh.anchor = TextAnchor.MiddleCenter;
        mesh.alignment = TextAlignment.Center;
        label.SetText(text);
    }

    private TextMeshHelper NewLabel(string id, float x, float y)
    {
        var template = localPanel.Find("UseButton/ButtonText").gameObject;
        var obj = Instantiate(template, localPanel, false);
        obj.name = id;
        obj.transform.localPosition = new Vector3(x, y, -8f);
        obj.SetActive(true);
        return obj.GetComponent<TextMeshHelper>();
    }

    private TextMeshHelper LocalButton(string key, string action, float x, float y)
    {
        var btn = localPanel.Find(key);
        btn.name = action;
        btn.localPosition = new Vector3(x, y, -10f);
        btn.gameObject.SetActive(true);
        var caption = btn.Find("ButtonText");
        caption.localPosition = new Vector3(0f, 9f, -4f);
        return caption.GetComponent<TextMeshHelper>();
    }

    static void AlignSwitch(OnOffButton toggle, string label)
    {
        foreach (string path in new[] { "On/OnText", "Off/OffText", label })
        {
            var t = toggle.transform.Find(path);
            if (t == null) continue;
            var pos = t.localPosition;
            pos.y = 10;
            t.localPosition = pos;
        }
    }

    private void SetupOffline()
    {
        if (m_TopGroupUS == null || !m_TopGroupUS.activeSelf) return;
        if (localPanel == null)
        {
            localPanel = m_TopGroupUS.transform.Find("BaseBorder");
            heading = NewLabel("FarmTitle", 0, 246);
            info = NewLabel("FarmStatus", 0, 142);
            footnote = NewLabel("FarmNote", 0, -230);
            tips = NewLabel("DisplayHint", 467, -181);
            saveText = LocalButton("UseButton", "FarmBackup", 0, 25);
            loadText = LocalButton("PrivacyButton", "FarmRestore", 0, -93);
            rateText = LocalButton("HelpButton", "FrameRate", 467, -32);
            saveButton = saveText.transform.parent.gameObject;
            restoreButton = loadText.transform.parent.gameObject;
            AlignSwitch(m_SEButtonUS, "SEText");
            AlignSwitch(m_BGMButtonUS, "BGMText");
        }
        pending = null;
        RefreshOffline();
    }

    private void DisplayRate()
    {
        bool fast = LocalFarm.FrameRate == 60;
        SetLabel(rateText, LocalFarm.FrameRate + " FPS", fast ? Green : Brown, 9f);
        SetLabel(tips, fast ? "Smooth motion\nTap for 30 FPS" : "Battery saver\nTap for 60 FPS", Brown, 7.2f);
    }

    private void RefreshOffline(string message = null, bool failed = false)
    {
        snapshot = LocalFarm.Slot();
        bool onFarm = GameController.IsInGameScene();
        bool hasFarm = onFarm ? SaveDataManager.LoadFinishFlag : !BootController.m_IsFirstPlay;
        bool canRestore = hasFarm && !onFarm && snapshot != null;
        SetLabel(heading, "Farm backup", Brown, 11f);
        string details = snapshot == null ? "No backup yet" :
            "Level " + snapshot.Level + "\n" + snapshot.Stamp.ToLocalTime().ToString("dd MMM yyyy   HH:mm", System.Globalization.CultureInfo.InvariantCulture);
        SetLabel(info, details, Brown, 7.8f);
        saveButton.SetActive(hasFarm);
        restoreButton.SetActive(canRestore);
        SetLabel(saveText, "Back up now", Green, 8.4f);
        SetLabel(loadText, "Restore", Brown, 8.4f);
        string note = !hasFarm ? "Start a farm first" : onFarm ? "Restore from the\ntitle screen" : "On this device only";
        SetLabel(footnote, message ?? note, failed ? Rose : (message == null ? Brown : Green), 7.3f);
        DisplayRate();
    }

    private void FarmButton(string action)
    {
        bool restore = action == "FarmRestore";
        if (pending == null && restore && (GameController.IsInGameScene() || snapshot == null)) return;
        if (pending == null && (restore || snapshot != null))
        {
            pending = action;
            confirmAt = Time.unscaledTime + 0.6f;
            SetLabel(info, restore ? "Replace your farm\nwith this backup?" : "Replace your\nprevious backup?", Rose, 8.2f);
            SetLabel(saveText, restore ? "Yes, restore" : "Yes, back up", Rose, 8f);
            restoreButton.SetActive(true);
            SetLabel(loadText, "Cancel", Brown, 8f);
            SetLabel(footnote, restore ? "Your current farm\nwill be kept" : "On this device only", Brown, 7f);
            return;
        }
        if (pending != null)
        {
            if (restore) { pending = null; RefreshOffline(); return; }
            if (Time.unscaledTime < confirmAt) return;
            restore = pending == "FarmRestore";
            pending = null;
        }
        int restoredLevel = restore ? snapshot.Level : 0;
        bool success = restore ? LocalFarm.Restore(snapshot.Stamp.Ticks) : LocalFarm.Backup();
        if (!success)
        {
            RefreshOffline(restore ? "Restore failed.\nTry again." : "Could not save.\nTry again.", true);
            return;
        }
        RefreshOffline(restore ? "Level " + restoredLevel + " restored\nTap Play" : "Backup saved");
        if (restore && snapshot != null)
            SetLabel(heading, "Saved backup", Brown, 10.5f);
    }

	protected override void StartOpen()
	{
		ResetUI();
		foreach (Transform item in GetComponentsInChildren<Transform>(true))
		{
			switch (item.name)
			{
				case "WebViewButtons": case "HelpButton": case "UseButton":
				case "PrivacyButton": case "LicenseButton": case "SerialButton":
				case "AchivementButton": case "AchievementButton": case "RubyButton":
				case "ShikinButton": case "TokuteiButton": case "ItemizeButton":
					item.gameObject.SetActive(false);
					break;
			}
		}
		if (Property.LanguageIndex != Property.LANGUAGES.JP)
		{
			if (m_ParentSprite != null)
			{
				m_ParentSprite.SetActive(false);
			}
			if (m_TitleSprite != null)
			{
				m_TitleSprite.SetActive(false);
			}
		}
		SetSNSButton();
		SetupOffline();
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
		switch (iButton.name)
		{
		case "FarmRestore":
		case "FarmBackup":
			FarmButton(iButton.name);
			return;
		case "FrameRate":
			LocalFarm.ToggleRate();
			DisplayRate();
			return;
		case "BackButton":
			BackButtonLogic();
			break;
		case "CloseButton":
			if (m_SecurityError)
			{
				m_SecurityButton.toggle();
				PrefsAccessor.SetUseSecurity(m_SecurityButton.m_IsOn);
			}
			UIController.CloseDialog(base.name);
			break;
		case "SEButton":
			Native.TrackPageView("/Config/SE");
			if (m_SEButton != null && m_SEButton != m_SEButtonUS) m_SEButton.toggle();
			m_SEButtonUS.toggle();
			SaveButtonState(m_SEButtonUS);
			PlayerPrefs.Save();
			break;
		case "BGMButton":
			Native.TrackPageView("/Config/BGM");
			if (m_BGMButton != null && m_BGMButton != m_BGMButtonUS) m_BGMButton.toggle();
			m_BGMButtonUS.toggle();
			SaveButtonState(m_BGMButtonUS);
			PlayerPrefs.Save();
			break;
		case "PushButton":
			Native.TrackPageView("/Config/Notification");
			m_PushButton.toggle();
			m_PushButtonUS.toggle();
			SaveButtonState(m_PushButton);
			break;
		case "StopperButton":
			m_StopperButton.toggle();
			SaveButtonState(m_StopperButton);
			SaveStopperStatus();
			break;
		case "SNSButton":
			m_SNSButton.toggle();
			SaveButtonState(m_SNSButton);
			UIController.sInstance.UpdateActiveShareIcon();
			break;
		case "SecurityButton":
			Native.TrackPageView("/Config/Security");
			if (GameController.IsInGameScene())
			{
				WebRequest.sInstance.sendLogData("[" + LogController.GenerateLogDataJson(7, 0, 0, "/Config/Security", null) + "]");
			}
			m_SecurityButton.toggle();
			m_SecurityError = true;
			if (m_SecurityButton.m_IsOn)
			{
				m_TopGroup.SetActive(false);
				m_TopGroupUS.SetActive(false);
				m_BackButton.SetActive(true);
				m_SecurityGroup.SetActive(true);
				m_SecurityOnMessage.SetActive(false);
				m_SecurityOffMessage.SetActive(false);
				m_DetailText.SetActive(true);
				m_InputPasswordGroup.SetActive(false);
				m_SetPasswordGroup.SetActive(true);
				m_SetErrorText.SetActive(false);
				m_PageType = PageType.SECURITY;
			}
			else
			{
				m_TopGroup.SetActive(false);
				m_TopGroupUS.SetActive(false);
				m_BackButton.SetActive(true);
				m_SecurityGroup.SetActive(true);
				m_SecurityOnMessage.SetActive(false);
				m_SecurityOffMessage.SetActive(false);
				m_DetailText.SetActive(false);
				m_SetPasswordGroup.SetActive(false);
				m_InputPasswordGroup.SetActive(true);
				m_InputErrorText.SetActive(false);
				m_PageType = PageType.SECURITY;
			}
			InputAreaReset();
			break;
		case "NewPassword":
			m_CurrentKeyboard = m_NewPassword.GetComponent<Keyboard>();
			m_CurrentKeyboard.Open((Keyboard.RESULT result, string text) =>
			{
				if (result == Keyboard.RESULT.SUCCESS)
				{
				}
				m_CurrentKeyboard = null;
			});
			break;
		case "ConfirmPassword":
			m_CurrentKeyboard = m_ConfirmPassword.GetComponent<Keyboard>();
			m_CurrentKeyboard.Open((Keyboard.RESULT result, string text) =>
			{
				if (result == Keyboard.RESULT.SUCCESS)
				{
				}
				m_CurrentKeyboard = null;
			});
			break;
		case "InputPassword":
			m_CurrentKeyboard = m_InputPassword.GetComponent<Keyboard>();
			m_CurrentKeyboard.Open((Keyboard.RESULT result, string text) =>
			{
				if (result == Keyboard.RESULT.SUCCESS)
				{
				}
				m_CurrentKeyboard = null;
			});
			break;
		case "OKButton":
			SaveSecurityStatus();
			break;
		case "SetPasswordButton":
			SaveSecurityStatus();
			break;
		case "UseButton":
			if (GameController.IsInGameScene())
			{
				WebRequest.sInstance.sendLogData("[" + LogController.GenerateLogDataJson(7, 0, 0, "/Config/terms", null) + "]");
			}
			Native.TrackPageView("/Config/terms");
			UIController.OpenWebView("/help/terms");
			break;
		case "RubyButton":
			if (GameController.IsInGameScene())
			{
				WebRequest.sInstance.sendLogData("[" + LogController.GenerateLogDataJson(7, 0, 0, "/Config/termsgold", null) + "]");
			}
			Native.TrackPageView("/Config/termsgold");
			UIController.OpenWebView("/help/termsgold");
			break;
		case "PrivacyButton":
			if (GameController.IsInGameScene())
			{
				WebRequest.sInstance.sendLogData("[" + LogController.GenerateLogDataJson(7, 0, 0, "/Config/privacy", null) + "]");
			}
			Native.TrackPageView("/Config/privacy");
			Native.OpenURL("http://colopl.co.jp/app/privacypolicy/hoshinyan/en.html");
			break;
		case "TokuteiButton":
			if (GameController.IsInGameScene())
			{
				WebRequest.sInstance.sendLogData("[" + LogController.GenerateLogDataJson(7, 0, 0, "/Config/commercialtransactions", null) + "]");
			}
			Native.TrackPageView("/Config/commercialtransactions");
			UIController.OpenWebView("/help/commercialtransactions");
			break;
		case "ShikinButton":
			if (GameController.IsInGameScene())
			{
				WebRequest.sInstance.sendLogData("[" + LogController.GenerateLogDataJson(7, 0, 0, "/Config/paymenthelp", null) + "]");
			}
			Native.TrackPageView("/Config/paymenthelp");
			UIController.OpenWebView("/help/paymenthelp");
			break;
		case "HelpButton":
			if (GameController.IsInGameScene())
			{
				WebRequest.sInstance.sendLogData("[" + LogController.GenerateLogDataJson(7, 0, 0, "/Config/inquiry", null) + "]");
			}
			Native.TrackPageView("/Config/inquiry");
			UIController.OpenWebView("/help/inquiry");
			break;
		case "LicenseButton":
			if (GameController.IsInGameScene())
			{
				WebRequest.sInstance.sendLogData("[" + LogController.GenerateLogDataJson(7, 0, 0, "/Config/license", null) + "]");
			}
			Native.TrackPageView("/Config/license");
			UIController.OpenWebView("/help/license");
			break;
		case "ItemizeButton":
			if (GameController.IsInGameScene())
			{
				WebRequest.sInstance.sendLogData("[" + LogController.GenerateLogDataJson(7, 0, 0, "/Config/license", null) + "]");
			}
			Native.TrackPageView("/Config/havingruby");
			UIController.OpenWebView("/help/havingruby");
			break;
		case "PresentBoxButton":
			if (GameController.IsInGameScene())
			{
				WebRequest.sInstance.sendLogData("[" + LogController.GenerateLogDataJson(7, 0, 0, "/Config/PresentBoxButton", null) + "]");
			}
			Native.TrackPageView("/Config/PresentBoxButton");
			WebRequest.sInstance.GetPresentList((PresentListModel result) =>
			{
				UIController.OpenDialog("DialogPresentBox");
			}, () =>
			{
				UIController.OpenNetworkErrorDialog();
			});
			break;
		case "SerialButton":
			if (GameController.IsInGameScene())
			{
				WebRequest.sInstance.sendLogData("[" + LogController.GenerateLogDataJson(7, 0, 0, "/Config/SerialButton", null) + "]");
			}
			Native.TrackPageView("/Config/SerialButton");
			UIController.OpenDialog("DialogSerialInput");
			break;
		case "AdvancedButton":
			UIController.OpenDialog("DialogAdvanced");
			break;
		case "AchievementButton":
			if (!Singleton<GameService>.I.IsAutoLoginEnable())
			{
				StartCoroutine(_ShowAchievements(1f));
			}
			else
			{
				StartCoroutine(_ShowAchievements(0f));
			}
			break;
		}
	}

	private IEnumerator _ShowAchievements(float waitTimeSec)
	{
		yield return new WaitForSeconds(waitTimeSec);
		Singleton<GameService>.I.ShowAchievements();
	}

	private void SaveStopperStatus()
	{
		if (!m_StopperButton.m_IsOn)
		{
			Singleton<HTTPRequest2>.I.RequestAPI("/usersetting/resetstopper", (UserSettingResModel result) =>
			{
				if (result.GetErrorCode() == ErrorCode.NON_ERROR)
				{
					m_TopGroup.SetActive(false);
					m_TopGroupUS.SetActive(false);
					m_BackButton.SetActive(true);
					m_StopperOffMessage.SetActive(true);
					m_PageType = PageType.STOPPER;
				}
				else
				{
					m_SecurityButton.toggle();
					PrefsAccessor.SetUseStopper(m_StopperButton.m_IsOn);
				}
			}, () =>
			{
				UIController.OpenNetworkErrorDialog();
			});
			return;
		}
		Singleton<HTTPRequest2>.I.RequestAPI("/usersetting/setstopper", (UserSettingResModel result) =>
		{
			if (result.GetErrorCode() == ErrorCode.NON_ERROR)
			{
				m_TopGroup.SetActive(false);
				m_TopGroupUS.SetActive(false);
				m_BackButton.SetActive(true);
				m_StopperOnMessage.SetActive(true);
				m_PageType = PageType.STOPPER;
			}
			else
			{
				m_SecurityButton.toggle();
				PrefsAccessor.SetUseStopper(m_StopperButton.m_IsOn);
			}
		}, () =>
		{
			UIController.OpenNetworkErrorDialog();
		});
	}

	private void SaveSecurityStatus()
	{
		if (!m_SecurityButton.m_IsOn)
		{
			Singleton<HTTPRequest2>.I.RequestAPI("/usersetting/resetpassword", HTTP.MakePostParams2("nowpassword", m_InputPassword.GetText()), (UserSettingResModel result) =>
			{
				if (result.GetErrorCode() == ErrorCode.NON_ERROR)
				{
					m_SecurityError = false;
					m_InputPasswordGroup.SetActive(false);
					m_SecurityOnMessage.SetActive(false);
					m_SecurityOffMessage.SetActive(true);
					SaveButtonState(m_SecurityButton);
				}
				else
				{
					m_SecurityError = true;
					StartCoroutine(UIController.OpenOkDialog(string.Empty, GameString.GetString("OPTION_SAFETY_PASSERROR"), null));
				}
			}, () =>
			{
				UIController.OpenNetworkErrorDialog();
			});
			return;
		}
		Singleton<HTTPRequest2>.I.RequestAPI("/usersetting/setpassword", HTTP.MakePostParams2("newpassword", m_NewPassword.GetText(), "confirmpassword", m_ConfirmPassword.GetText()), (UserSettingResModel result) =>
		{
			if (result.GetErrorCode() == ErrorCode.NON_ERROR)
			{
				m_SecurityError = false;
				m_SetPasswordGroup.SetActive(false);
				m_SecurityOnMessage.SetActive(true);
				m_SecurityOffMessage.SetActive(false);
				SaveButtonState(m_SecurityButton);
			}
			else
			{
				m_SecurityError = true;
				StartCoroutine(UIController.OpenOkDialog(string.Empty, GameString.GetString("OPTION_SAFETY_PASSERROR"), null));
			}
		}, () =>
		{
			UIController.OpenNetworkErrorDialog();
		});
	}

	private void ResetUI()
	{
		m_PageType = PageType.TOP;
		m_SecurityError = false;
		m_BackButton.SetActive(false);
		m_StopperOnMessage.SetActive(false);
		m_StopperOffMessage.SetActive(false);
		m_SecurityGroup.SetActive(false);
		m_TopGroup.SetActive(Property.IsJP());
		m_TopGroupUS.SetActive(!Property.IsJP());
		SetOnOffButtonBySaveData(m_SEButton);
		SetOnOffButtonBySaveData(m_BGMButton);
		SetOnOffButtonBySaveData(m_SEButtonUS);
		SetOnOffButtonBySaveData(m_BGMButtonUS);
		foreach (GameObject button in new[] { m_PresentBoxButton, m_PresentBoxButtonUS, m_AchievementButton, m_SerialButton, m_AdvancedButton, m_AdvancedButtonUS })
			if (button != null) button.SetActive(false);
		foreach (OnOffButton button in new[] { m_PushButton, m_PushButtonUS, m_StopperButton, m_SecurityButton, m_SNSButton })
			if (button != null) button.gameObject.SetActive(false);
	}

	private void InputAreaReset()
	{
		m_NewPassword.Clear();
		m_ConfirmPassword.Clear();
		m_InputPassword.Clear();
	}

	private void SetOnOffButtonBySaveData(OnOffButton button)
	{
		bool flag = false;
		switch (button.m_ButtonType)
		{
		default:
			return;
		case OnOffButton.ButtonType.SE:
			flag = PrefsAccessor.GetUseSE();
			break;
		case OnOffButton.ButtonType.BGM:
			flag = PrefsAccessor.GetUseBGM();
			break;
		case OnOffButton.ButtonType.PUSH:
			flag = PrefsAccessor.GetUsePush();
			break;
		case OnOffButton.ButtonType.SECURITY:
			flag = PrefsAccessor.GetUseSecurity();
			break;
		case OnOffButton.ButtonType.STOPPER:
			flag = PrefsAccessor.GetUseStopper();
			break;
		case OnOffButton.ButtonType.SNS:
			flag = PrefsAccessor.GetUseSNS();
			break;
		}
		SetOnOffButton(button, flag);
	}

	private void SetOnOffButton(OnOffButton button, bool isOn)
	{
		if (isOn)
		{
			button.On();
		}
		else
		{
			button.Off();
		}
	}

	private void SaveButtonState(OnOffButton button)
	{
		switch (button.m_ButtonType)
		{
		case OnOffButton.ButtonType.SE:
			PrefsAccessor.SetUseSE(button.m_IsOn);
			break;
		case OnOffButton.ButtonType.BGM:
			PrefsAccessor.SetUseBGM(button.m_IsOn);
			EL_Singleton<SoundManager>.GetInstance().BGM_Config_Controll();
			break;
		case OnOffButton.ButtonType.PUSH:
			PrefsAccessor.SetUsePush(button.m_IsOn);
			break;
		case OnOffButton.ButtonType.SECURITY:
			PrefsAccessor.SetUseSecurity(button.m_IsOn);
			break;
		case OnOffButton.ButtonType.STOPPER:
			PrefsAccessor.SetUseStopper(button.m_IsOn);
			break;
		case OnOffButton.ButtonType.SNS:
			PrefsAccessor.SetUseSNS(button.m_IsOn);
			break;
		}
	}

	private void BackButtonLogic()
	{
		if (m_PageType == PageType.STOPPER)
		{
			m_StopperOnMessage.SetActive(false);
			m_StopperOffMessage.SetActive(false);
			m_BackButton.SetActive(false);
			m_TopGroup.SetActive(Property.IsJP());
			m_TopGroupUS.SetActive(!Property.IsJP());
		}
		else if (m_PageType == PageType.SECURITY)
		{
			if (m_SecurityError)
			{
				m_SecurityButton.toggle();
				PrefsAccessor.SetUseSecurity(m_SecurityButton.m_IsOn);
			}
			m_SecurityError = false;
			m_SecurityGroup.SetActive(false);
			m_BackButton.SetActive(false);
			m_TopGroup.SetActive(Property.IsJP());
			m_TopGroupUS.SetActive(!Property.IsJP());
		}
		else if (m_PageType == PageType.TOP)
		{
			UIController.CloseDialog(base.name);
		}
	}

	public void SerialButtonOn()
	{
		if (m_SerialButton != null) m_SerialButton.SetActive(false);
	}

	public void AdvancedButtonCheck(AdvancedModel advancedModel)
	{
		AdvancedButtonOn();
	}

	public void AdvancedButtonOn()
	{
		if (m_AdvancedButton != null) m_AdvancedButton.SetActive(false);
		if (m_AdvancedButtonUS != null) m_AdvancedButtonUS.SetActive(false);
	}

	public override bool IsMoneyEnable()
	{
		return false;
	}

	private void SetSNSButton()
	{
		if (m_SNSButton != null) m_SNSButton.gameObject.SetActive(false);
	}
}
