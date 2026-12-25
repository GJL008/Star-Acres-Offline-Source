using UnityEngine;

public class FriendNormalInput : DialogBase
{
	private const int FriendMaxCount = 10;

	private string m_InviteCode = string.Empty;

	public GameObject m_AlreadyInputSerialGameObject;

	public TextMeshHelper m_AlreadyInputText;

	public TextMeshHelper m_FiendCodeTitle;

	private Keyboard m_CurrentKeyboard;

	public Keyboard m_InputButton;

	public TextMeshHelper m_InputSubTitle;

	public TextMeshHelper m_InputAttentionText;

	public TextMeshHelper m_FailureText;

	public TextMeshHelper m_InputText;

	public TextMeshHelper m_FriendCode;

	private bool m_PushOkButtonFlag;

	private bool m_AlreadyInputSerialFlag;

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
		case "BackButton":
			UIController.CloseDialog(base.name, () =>
			{
				UIController.OpenDialog("DialogCheckInviteMethod");
			});
			break;
		}
	}

	protected override void StartOpen()
	{
		TextSet();
		m_InputButton.Clear();
		InviteUISet();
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
		m_FriendCode.SetText(string.Empty);
		m_FailureText.SetTextByKeyString("INPUT_FAILURE", true, string.Empty);
		m_AlreadyInputText.SetTextByKeyString("ALREADY_INPUT_FRIEND_SERIAL", true, string.Empty);
	}

	private void InviteUISet()
	{
		m_AlreadyInputSerialGameObject.SetActive(false);
		m_PushOkButtonFlag = false;
	}

	private void InputSerialUISet()
	{
		m_AlreadyInputSerialGameObject.SetActive(false);
		m_FailureText.gameObject.SetActive(false);
	}

	private void AlreadyInputSerialUISet()
	{
		m_AlreadyInputSerialGameObject.SetActive(true);
	}

	private void InputCheck()
	{
		if (!m_PushOkButtonFlag)
		{
			m_PushOkButtonFlag = true;
			WebRequest.sInstance.FriendInvite(m_InputButton.GetText(), () =>
			{
				m_PushOkButtonFlag = false;
				WebRequest.sInstance.GetPresentList();
				Debug.Log("invite!!!");
			}, () =>
			{
				m_PushOkButtonFlag = false;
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
