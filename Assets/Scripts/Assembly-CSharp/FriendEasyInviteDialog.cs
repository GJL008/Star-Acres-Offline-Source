using UnityEngine;

public class FriendEasyInviteDialog : DialogBase
{
	private const int FriendMaxCount = 10;

	private string m_InviteCode = string.Empty;

	public GameObject m_InviteGameObject;

	public GameObject m_InputSerialGameObject;

	public GameObject m_AlreadyInputSerialGameObject;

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

	public TextMeshHelper m_FiendCodeText;

	public TextMeshHelper m_CopyText;

	public GameObject m_RubyCountBg;

	public NumberCode m_InputButton;

	public TextMeshHelper m_InputSubTitle;

	public TextMeshHelper m_InputAttentionText;

	public TextMeshHelper m_FailureText;

	public TextMeshHelper m_InputText;

	public TextMeshHelper m_FriendCode;

	public TextMeshHelper m_AlreadyInputText;

	private bool m_PushOkButtonFlag;

	private bool m_AlreadyInputSerialFlag;

	public override bool IsMoneyEnable()
	{
		return false;
	}

	public override void ButtonReleased(ButtonManager iButton)
	{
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
		case "OkButton":
			InputCheck();
			break;
		}
	}

	protected override void StartOpen()
	{
		TextSet();
		BorderCameraSet();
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
		m_InputSerialButtonText.SetTextByKeyString("INPUT_SERIALCODE_EASY", true, string.Empty);
		m_InviteButtonText.SetTextByKeyString("INVITE_FRIEND_EASY", true, string.Empty);
		m_FriendTitle.SetTextByKeyString("FRIEND_TITLE_EASY", true, string.Empty);
		m_FriendSubTitle.SetTextByKeyString("FRIEND_SUBTITLE_EASY", true, string.Empty);
		m_FriendCode.SetTextByKeyString("INVITE_CODE_TITLE", true, string.Empty);
		m_CopyText.SetTextByKeyString("COPY", true, string.Empty);
		m_InputSubTitle.SetTextByKeyString("FRIEND_SERIALCODE_SUBTITLE_EASY", true, string.Empty);
		m_InputAttentionText.SetTextByKeyString("INPUT_ATTENTION", true, string.Empty);
		m_FailureText.SetTextByKeyString("INPUT_FAILURE", true, string.Empty);
		m_InputText.SetTextByKeyString("INPUT", true, string.Empty);
		m_AlreadyInputText.SetTextByKeyString("ALREADY_INPUT_FRIEND_SERIAL", true, string.Empty);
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
		WebRequest.sInstance.GetFriendInviteInfo((FriendInviteInfoModel result) =>
		{
			m_FriendCountText.SetText(string.Format(GameString.GetString("FRIEND_COUNT"), result.maxInviteCount - result.inviteCount));
			m_InviteCode = result.inviteCode;
			m_FiendCodeText.SetText(m_InviteCode);
			m_AlreadyInputSerialFlag = result.alreadyInvite;
			m_InputSerialButton.gameObject.SetActive(true);
		});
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
		m_InputButton.Clear();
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
			WebRequest.sInstance.FriendEasyInvite(m_InputButton.GetText(), () =>
			{
				m_PushOkButtonFlag = false;
				WebRequest.sInstance.GetPresentList();
				Debug.Log("invite!!!");
			}, () =>
			{
				m_PushOkButtonFlag = false;
				m_InputButton.Clear();
				Debug.Log("failer");
			});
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
}
