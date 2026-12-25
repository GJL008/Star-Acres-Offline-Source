using System.Collections;
using UnityEngine;

public class FriendNormalOutput : DialogBase
{
	private const int FriendMaxCount = 10;

	private readonly Color CODE_COLOR = new Vector4(219f / 255f, 22f / 255f, 40f / 255f, 1f);

	private string m_InviteCode = string.Empty;

	public GameObject m_CopyButton;

	public TextMeshHelper m_FriendInviteTitle;

	public TextMeshHelper m_FriendMainText;

	public TextMeshHelper m_FriendSubText;

	public TextMeshHelper m_FriendNoticeText;

	public TextMeshHelper m_CopyText;

	public TextMeshHelper m_FriendInviteCode8char;

	public TextMeshHelper m_FriendInviteCode5char;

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

	public TextMeshHelper m_TimerText;

	public GameObject m_Meter;

	private bool m_PushOkButtonFlag;

	private float m_LifeTime = 180f;

	private float m_TimeCounter;

	private bool m_StartTimer;

	private float t;

	public override bool IsMoneyEnable()
	{
		return false;
	}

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
		case "BackButton":
			UIController.CloseDialog(base.name, () =>
			{
				UIController.OpenDialog("DialogCheckInviteMode");
			});
			break;
		case "CopyButton":
			Debug.Log(m_InviteCode);
			Native.CopyText(m_InviteCode);
			UIController.OpenInviteDialogStartCoroutine("DialogCopy", string.Empty, null);
			break;
		case "MailButton":
			Native.OpenMail(GameString.GetString("MAIL_INVITE_SUBJECT"), empty, string.Empty);
			break;
		case "TwitterButton":
			Native.PostTwitter(empty + " " + GameString.GetString("HASH_TAG"));
			break;
		case "LineButton":
			Native.PostLine(empty);
			break;
		case "FaceBookButton":
			Native.postFacebook("http://s.colo.pl/r/h/e/", GameString.GetString("GAME_TITLE"), empty2, empty3, GameString.GetString("SHARE_ICON_URL"));
			break;
		case "WhatsappButton":
			Native.PostWhatsApp(empty);
			break;
		}
	}

	protected override void StartOpen()
	{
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
			m_FriendMainText.transform.localPosition = new Vector3(-7f, 160f, -1f);
			base.transform.Find("Invite/FriendCode").gameObject.transform.localPosition = new Vector3(-75f, 75f, 0f);
			m_CopyButton.transform.localPosition = new Vector3(250f, -15f, -2f);
			m_SNSUS.transform.localPosition = new Vector3(-50f, -150f, 0f);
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
		SNSCheck();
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

	private IEnumerator ActiveTimer()
	{
		while (!m_StartTimer)
		{
			yield return null;
		}
		while (m_TimeCounter <= m_LifeTime)
		{
			float scale = Mathf.Clamp01(m_TimeCounter / m_LifeTime);
			int minite = (int)(m_LifeTime - m_TimeCounter) / 60;
			int second = (int)(m_LifeTime - m_TimeCounter) % 60;
			m_TimerText.SetText(string.Format("{0:D2}", minite) + ":" + string.Format("{0:D2}", second));
			m_Meter.transform.localScale = new Vector3(scale, 1f, 1f);
			m_TimeCounter += Time.deltaTime;
			yield return null;
		}
		Debug.Log("timeout");
		UIController.OpenInviteDialogStartCoroutine("DialogTimeoutRetry", string.Empty, null);
	}

	public void GetOneTimePass()
	{
		m_StartTimer = false;
		WebRequest.sInstance.GetOneTimePassInfo((OneTimePassInfoModel result) =>
		{
			m_FriendInviteCode5char.SetText(result.inviteCode);
			m_FriendInviteCode5char.Color = CODE_COLOR;
			m_LifeTime = result.lifeTime;
			m_TimeCounter = 0f;
			m_StartTimer = true;
		});
	}

	private void TextSet()
	{
		m_FriendInviteTitle.SetTextByKeyString("NEW_FRIEND_INVITE_TITLE", true, string.Empty);
		m_FriendMainText.SetTextByKeyString("NEW_FRIEND_CODEINVITE_TEXT", true, string.Empty);
		m_FriendSubText.SetTextByKeyString("NEW_FRIEND_CODEINVITE_TITLE", true, string.Empty);
		m_FriendNoticeText.SetTextByKeyString("NEW_FRIEND_NUMBERINVITE_NOTICE_TEXT", true, string.Empty);
		m_CopyText.SetTextByKeyString("NEW_FRIEND_CODEINVITE_COPY", true, string.Empty);
		m_MailText.SetTextByKeyString("MAIL", true, string.Empty);
		m_TwitterText.SetTextByKeyString("TWITTER", true, string.Empty);
		m_LineText.SetTextByKeyString("LINE", true, string.Empty);
		m_FaceBookText.SetTextByKeyString("FACEBOOK", true, string.Empty);
		string text = (m_InviteCode = base.transform.parent.gameObject.GetComponent<InviteDialogManager>().getInviteCode());
		m_FriendInviteCode8char.SetText(text);
		m_FriendInviteCode8char.Color = CODE_COLOR;
	}

	private void InputSccess()
	{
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
}
