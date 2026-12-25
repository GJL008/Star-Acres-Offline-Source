using UnityEngine;

public class FriendDialog : DialogBase
{
	private const int FriendMaxCount = 10;

	private string m_InviteCode = string.Empty;

	public GameObject m_InviteGameObject;

	public GameObject m_InputSerialGameObject;

	public GameObject m_AlreadyInputSerialGameObject;

	public GameObject m_CopyButton;

	public exSpriteBorder m_InviteButton;

	public exSpriteBorder m_InputSerialButton;

	public TextMeshHelper m_InviteButtonText;

	public TextMeshHelper m_InputSerialButtonText;

	private Color m_ActiveBgBorderColor = new Color(0.9f, 0.435f, 0.06f, 1f);

	private Color m_NonActiveBgBorderColor = Color.white;

	private Color m_ActiveTextColor = Color.white;

	private Color m_NonActiveTextColor = new Color(0.23f, 0.114f, 0f, 1f);

	public TextMeshHelper m_FriendTitle;

	public TextMeshHelper m_FriendSubTitle;

	public TextMeshHelper m_FriendCountText;

	public TextMeshHelper m_FiendCodeTitle;

	public TextMeshHelper m_FiendCodeText;

	public TextMeshHelper m_CopyText;

	public TextMeshHelper m_MailText;

	public TextMeshHelper m_TwitterText;

	public TextMeshHelper m_LineText;

	public TextMeshHelper m_FaceBookText;

	public GameObject m_SNSJP;

	public GameObject m_SNSUS;

	public GameObject m_FaceBookButton;

	public GameObject m_MailButton;

	public GameObject m_LineButton;

	public GameObject m_TwitterButton;

	public GameObject m_WhatsappButton;

	public GameObject m_RubyCountBg;

	private Keyboard m_CurrentKeyboard;

	public Keyboard m_InputButton;

	public TextMeshHelper m_InputSubTitle;

	public TextMeshHelper m_InputAttentionText;

	public TextMeshHelper m_FailureText;

	public TextMeshHelper m_InputText;

	public TextMeshHelper m_FriendCode;

	public TextMeshHelper m_AlreadyInputText;

	public TextMeshHelper m_RubyCountText;

	private bool m_PushOkButtonFlag;

	private bool m_AlreadyInputSerialFlag;

	public override void ButtonReleased(ButtonManager iButton)
	{
		string empty = string.Empty;
		string empty2 = string.Empty;
		string empty3 = string.Empty;
		empty = string.Format(GameString.GetString("LINETEXT"), m_InviteCode);
		empty2 = string.Format(GameString.GetString("FACEBOOK_TEXT_1"), m_InviteCode);
		empty3 = string.Format(GameString.GetString("FACEBOOK_TEXT_2"), m_InviteCode);
		switch (iButton.name)
		{
		case "CloseButton":
			UIController.CloseDialog(base.name);
			break;
		case "InviteButton":
			InviteUISet();
			break;
		case "SerialInputButton":
			if (m_AlreadyInputSerialFlag)
			{
				AlreadyInputSerialUISet();
			}
			else
			{
				InputSerialUISet();
			}
			break;
		case "CopyButton":
			Native.CopyText(m_InviteCode);
			break;
		case "MailButton":
			Native.TrackPageView("FriendInvite/MAIL");
			Native.OpenMail(GameString.GetString("MAIL_INVITE_SUBJECT"), empty, string.Empty);
			break;
		case "TwitterButton":
			Native.TrackPageView("FriendInvite/TW");
			Native.PostTwitter(empty + " " + GameString.GetString("HASH_TAG"));
			break;
		case "LineButton":
			Native.TrackPageView("FriendInvite/LI");
			Native.PostLine(empty);
			break;
		case "FaceBookButton":
			Native.TrackPageView("FriendInvite/FB");
			Native.postFacebook("http://s.colo.pl/r/h/e/", GameString.GetString("GAME_TITLE"), empty2, empty3, GameString.GetString("SHARE_ICON_URL"));
			break;
		case "WhatsappButton":
			Native.TrackPageView("FriendInvite/WA");
			Native.PostWhatsApp(empty);
			break;
		case "InputButton":
			m_CurrentKeyboard = m_InputButton.GetComponent<Keyboard>();
			m_CurrentKeyboard.Open((Keyboard.RESULT result, string text) =>
			{
				if (result == Keyboard.RESULT.SUCCESS)
				{
				}
				m_CurrentKeyboard = null;
			});
			break;
		case "OkButton":
			InputCheck();
			break;
		}
	}

	protected override void StartOpen()
	{
		m_RubyCountText.text = string.Empty;
		Native.TrackPageView("FriendInvite");
		if (Property.LanguageIndex != Property.LANGUAGES.JP)
		{
			m_SNSJP.SetActive(false);
			m_SNSUS.SetActive(true);
			Transform transform = null;
			transform = m_SNSUS.transform.Find("FaceBookButton");
			if (transform != null)
			{
				m_FaceBookButton = transform.gameObject;
			}
			transform = m_SNSUS.transform.Find("LineButton");
			if (transform != null)
			{
				m_LineButton = transform.gameObject;
			}
			transform = m_SNSUS.transform.Find("MailButton");
			if (transform != null)
			{
				m_MailButton = transform.gameObject;
			}
			transform = m_SNSUS.transform.Find("TwitterButton");
			if (transform != null)
			{
				m_TwitterButton = transform.gameObject;
			}
			transform = m_SNSUS.transform.Find("WhatsappButton");
			if (transform != null)
			{
				m_WhatsappButton = transform.gameObject;
			}
		}
		else
		{
			m_SNSJP.SetActive(true);
			m_SNSUS.SetActive(false);
			Transform transform2 = null;
			transform2 = m_SNSJP.transform.Find("FaceBookButton");
			if (transform2 != null)
			{
				m_FaceBookButton = transform2.gameObject;
			}
			transform2 = m_SNSJP.transform.Find("LineButton");
			if (transform2 != null)
			{
				m_LineButton = transform2.gameObject;
			}
			transform2 = m_SNSJP.transform.Find("MailButton");
			if (transform2 != null)
			{
				m_MailButton = transform2.gameObject;
			}
			transform2 = m_SNSJP.transform.Find("TwitterButton");
			if (transform2 != null)
			{
				m_TwitterButton = transform2.gameObject;
			}
			transform2 = m_SNSUS.transform.Find("WhatsappButton");
			if (transform2 != null)
			{
				m_WhatsappButton = transform2.gameObject;
			}
		}
		TextSet();
		BorderCameraSet();
		m_InputButton.Clear();
		InviteUISet();
		m_InputSerialButton.gameObject.SetActive(false);
	}

	public void initComplete()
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
		LINEMatching.ClearPartnerLineToken();
		base.gameObject.SetActive(false);
	}

	private void TextSet()
	{
		m_InputSerialButtonText.SetTextByKeyString("INPUT_SERIALCODE", true, string.Empty);
		m_InviteButtonText.SetTextByKeyString("INVITE_FRIEND", true, string.Empty);
		m_FriendTitle.SetTextByKeyString("FRIEND_TITLE_NORMAL", true, string.Empty);
		m_FriendSubTitle.SetTextByKeyString("FRIEND_SUBTITLE", true, string.Empty);
		m_FriendCode.SetTextByKeyString("INVITE_CODE_TITLE", true, string.Empty);
		m_CopyText.SetTextByKeyString("COPY", true, string.Empty);
		m_MailText.SetTextByKeyString("MAIL", true, string.Empty);
		m_TwitterText.SetTextByKeyString("TWITTER", true, string.Empty);
		m_LineText.SetTextByKeyString("LINE", true, string.Empty);
		m_FaceBookText.SetTextByKeyString("FACEBOOK", true, string.Empty);
		m_InputSubTitle.SetTextByKeyString("FRIEND_SERIALCODE_SUBTITLE", true, string.Empty);
		m_InputAttentionText.SetTextByKeyString("INPUT_ATTENTION", true, string.Empty);
		m_FailureText.SetTextByKeyString("INPUT_FAILURE", true, string.Empty);
		m_InputText.SetTextByKeyString("INPUT", true, string.Empty);
		m_AlreadyInputText.SetTextByKeyString("ALREADY_INPUT_FRIEND_SERIAL", true, string.Empty);
		m_FiendCodeTitle.SetTextByKeyString("INVITE_CODE_TITLE", true, string.Empty);
	}

	private void InviteUISet()
	{
		m_InviteGameObject.SetActive(true);
		m_InputSerialGameObject.SetActive(false);
		m_AlreadyInputSerialGameObject.SetActive(false);
		m_InviteButton.color = m_ActiveBgBorderColor;
		m_InviteButtonText.SetColor(m_ActiveTextColor);
		m_InputSerialButton.color = m_NonActiveBgBorderColor;
		m_InputSerialButtonText.SetColor(m_NonActiveTextColor);
		BoxCollider component = m_InviteButton.GetComponent<BoxCollider>();
		if (component != null)
		{
			component.enabled = false;
		}
		BoxCollider component2 = m_InputSerialButton.GetComponent<BoxCollider>();
		if (component2 != null)
		{
			component2.enabled = true;
		}
		SNSCheck();
		m_PushOkButtonFlag = false;
	}

	private void BorderCameraSet()
	{
		Camera camera = null;
		camera = ((!(UIController.sInstance != null)) ? GameObject.Find("TitleCamera").GetComponent<Camera>() : UIController.sInstance.m_UICamera);
		if (camera != null)
		{
			m_InviteButton.renderCamera = camera;
			m_InputSerialButton.renderCamera = camera;
		}
	}

	private void InputSerialUISet()
	{
		m_InviteGameObject.SetActive(false);
		m_InputSerialGameObject.SetActive(true);
		m_AlreadyInputSerialGameObject.SetActive(false);
		m_InviteButton.color = m_NonActiveBgBorderColor;
		m_InviteButtonText.SetColor(m_NonActiveTextColor);
		m_InputSerialButton.color = m_ActiveBgBorderColor;
		m_InputSerialButtonText.SetColor(m_ActiveTextColor);
		BoxCollider component = m_InviteButton.GetComponent<BoxCollider>();
		if (component != null)
		{
			component.enabled = true;
		}
		BoxCollider component2 = m_InputSerialButton.GetComponent<BoxCollider>();
		if (component2 != null)
		{
			component2.enabled = false;
		}
		m_FailureText.gameObject.SetActive(false);
		m_FriendCode.SetText(string.Empty);
	}

	private void AlreadyInputSerialUISet()
	{
		m_InviteGameObject.SetActive(false);
		m_InputSerialGameObject.SetActive(false);
		m_AlreadyInputSerialGameObject.SetActive(true);
		m_InviteButton.color = m_NonActiveBgBorderColor;
		m_InviteButtonText.SetColor(m_NonActiveTextColor);
		m_InputSerialButton.color = m_ActiveBgBorderColor;
		m_InputSerialButtonText.SetColor(m_ActiveTextColor);
		BoxCollider component = m_InviteButton.GetComponent<BoxCollider>();
		if (component != null)
		{
			component.enabled = true;
		}
		BoxCollider component2 = m_InputSerialButton.GetComponent<BoxCollider>();
		if (component2 != null)
		{
			component2.enabled = false;
		}
	}

	private void InputCheck()
	{
		if (!m_PushOkButtonFlag)
		{
			m_PushOkButtonFlag = true;
		}
	}

	private void InputSccess()
	{
	}

	private void InputFailure()
	{
		m_InputButton.Clear();
		m_FailureText.gameObject.SetActive(false);
	}

	public void SNSCheck()
	{
		if (Property.LanguageIndex == Property.LANGUAGES.JP)
		{
			m_MailButton.SetActive(false);
			m_TwitterButton.SetActive(false);
			m_FaceBookButton.SetActive(false);
			m_WhatsappButton.SetActive(false);
		}
		m_LineButton.SetActive(Native.checkInstallPackage("jp.naver.line.android"));
		if (Property.LanguageIndex != Property.LANGUAGES.JP)
		{
			m_WhatsappButton.SetActive(Native.checkInstallPackage("com.whatsapp"));
			m_FaceBookButton.SetActive(true);
		}
	}

	public override bool IsMoneyEnable()
	{
		return false;
	}
}
