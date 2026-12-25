using System;
using UnityEngine;

public class DialogInvite : DialogBase
{
	public const int USER_LEVEL_CREATE_FRIEND_ISLAND_INFORMATION = 11;

	public readonly Color DISABLED_COLOR = new Color(230f / 255f, 230f / 255f, 230f / 255f, 1f);

	public readonly Color ENABLED_COLOR = new Color(1f, 207f / 255f, 0f, 1f);

	public readonly Color TEXT_COLOR = new Color(98f / 255f, 81f / 255f, 58f / 255f, 1f);

	[SerializeField]
	private bool DisableButton;

	[SerializeField]
	private bool InviteButtonEnabled;

	public GameObject m_InviteButton;

	public GameObject m_IsInvitedButton;

	public TextMeshHelper m_FriendTitle;

	public TextMeshHelper m_FriendCountText;

	public TextMeshHelper m_FriendCountSubText;

	public TextMeshHelper m_FriendSubTitle;

	public GameObject m_InputText;

	public GameObject m_InputSubText;

	public TextMeshHelper m_InviteButtonText;

	public TextMeshHelper m_InviteButtonSubText;

	public TextMeshHelper m_InvitedButtonText;

	public TextMeshHelper m_InvitedButtonSubText;

	public TextMeshHelper m_RubyCountText;

	public GameObject m_NotInvitedIcon;

	public GameObject m_AlreadyInvitedIcon;

	private FriendInviteInfoModel m_InviteInfo;

	private Camera m_UICamera
	{
		get
		{
			return (!(UICamera.Get() == null)) ? UICamera.Get() : TitleCamera.Get();
		}
	}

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
		{
			Action afterAct = () =>
			{
				UIController.OpenDialog("DialogOutputSimple");
			};
			UIController.CloseDialog(base.name, afterAct);
			break;
		}
		case "BeInvitedButton":
		{
			Action afterAct = () =>
			{
				UIController.OpenDialog("DialogInput");
			};
			UIController.CloseDialog(base.name, afterAct);
			break;
		}
		case "BackButton":
			UIController.CloseDialog(base.name, () =>
			{
				UIController.OpenDialog("DialogCheckInviteMode");
			});
			break;
		}
	}

	protected override void StartOpen()
	{
		SetDisableInvitedButton();
		m_InvitedButtonSubText.gameObject.SetActive(false);
		CheckUserLevel(true);
		m_FriendCountText.SetText(string.Format(GameString.GetString("NEW_FRIEND_INVITE_COUNT"), 0));
		m_FriendCountSubText.SetText("0");
		m_FriendCountText.transform.localPosition = new Vector3(-141.5029f, 4.86377f, -2f);
		m_FriendCountSubText.transform.localPosition = new Vector3(-132.1489f, 4.86377f, -3f);
		GetFriendInviteInfoModelByWebRequest();
		TextSet();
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
		base.gameObject.SetActive(false);
	}

	private void CheckUserLevel(bool forceEnabled = false)
	{
		bool flag = false;
		InviteDialogManager component = base.transform.parent.gameObject.GetComponent<InviteDialogManager>();
		if (component != null)
		{
			flag = component.GetExistUserIsland();
		}
		if (!flag && !forceEnabled)
		{
			if (m_InviteButton.GetComponent<exSpriteBorder>().renderCamera == null)
			{
				m_InviteButton.GetComponent<exSpriteBorder>().renderCamera = m_UICamera;
			}
			m_InviteButton.GetComponent<exSpriteBorder>().color = DISABLED_COLOR;
			m_InviteButton.GetComponent<BoxCollider>().enabled = false;
			m_InviteButtonSubText.gameObject.SetActive(true);
			m_InviteButtonText.Color = TEXT_COLOR;
			m_InviteButtonText.GetComponent<TextMesh>().color = TEXT_COLOR;
			m_InviteButtonSubText.Color = TEXT_COLOR;
			m_InviteButtonSubText.GetComponent<TextMesh>().color = TEXT_COLOR;
			for (int i = 0; i < m_InviteButtonText.transform.childCount; i++)
			{
				m_InviteButtonText.transform.GetChild(i).gameObject.SetActive(false);
				m_InviteButtonSubText.transform.GetChild(i).gameObject.SetActive(false);
			}
			InviteButtonEnabled = false;
		}
		else
		{
			if (m_InviteButton.GetComponent<exSpriteBorder>().renderCamera == null)
			{
				m_InviteButton.GetComponent<exSpriteBorder>().renderCamera = m_UICamera;
			}
			m_InviteButton.GetComponent<exSpriteBorder>().color = ENABLED_COLOR;
			m_InviteButton.GetComponent<BoxCollider>().enabled = true;
			m_InviteButtonText.Color = Color.white;
			m_InviteButtonText.GetComponent<TextMesh>().color = Color.white;
			for (int j = 0; j < m_InviteButtonText.transform.childCount; j++)
			{
				m_InviteButtonText.transform.GetChild(j).gameObject.SetActive(true);
			}
			m_InviteButtonSubText.gameObject.SetActive(false);
			InviteButtonEnabled = true;
		}
	}

	private void TextSet()
	{
		if (m_FriendTitle != null)
		{
			m_FriendTitle.SetTextByKeyString("NEW_FRIEND_INVITE_TITLE", true, string.Empty);
		}
		if (m_FriendSubTitle != null)
		{
			m_FriendSubTitle.SetTextByKeyString("NEW_FRIEND_INVITE_TEXT", true, string.Empty);
		}
		if (m_InviteButtonText != null)
		{
			m_InviteButtonText.SetTextByKeyString("NEW_FRIEND_INVITE_BUTTON", true, string.Empty);
		}
		if (m_InvitedButtonText != null)
		{
			m_InvitedButtonText.SetTextByKeyString("NEW_FRIEND_INVITED_BUTTON", true, string.Empty);
		}
		if (m_InvitedButtonSubText != null)
		{
			m_InvitedButtonSubText.SetTextByKeyString("NEW_FRIEND_ALREADY_INPUT_SERIAL", true, string.Empty);
		}
		if (m_InviteButtonSubText != null)
		{
			m_InviteButtonSubText.SetTextByKeyString("NEW_FRIEND_INSUFFICIENT_USER_LEVEL", true, string.Empty);
		}
	}

	public void GetFriendInviteInfoModelByWebRequest()
	{
		m_AlreadyInvitedIcon.SetActive(false);
		m_NotInvitedIcon.SetActive(true);
		if (m_InputSubText != null)
		{
			m_InputSubText.SetActive(false);
		}
		WebRequest.sInstance.GetFriendInviteInfo((FriendInviteInfoModel result) =>
		{
			m_InviteInfo = result;
			Debug.LogError("m_InviteInfo.inviteCode" + m_InviteInfo.inviteCode);
			base.transform.parent.gameObject.GetComponent<InviteDialogManager>().setInviteCode(m_InviteInfo.inviteCode);
			base.transform.parent.gameObject.GetComponent<InviteDialogManager>().setFriendInviteInfoModel(m_InviteInfo);
			if (m_RubyCountText != null)
			{
				m_RubyCountText.SetText(result.inviteRubyCount.ToString());
			}
			int num = m_InviteInfo.maxInviteCount - m_InviteInfo.inviteCount;
			if (m_FriendCountText != null)
			{
				m_FriendCountText.SetText(string.Format(GameString.GetString("NEW_FRIEND_INVITE_COUNT"), num));
			}
			if (m_FriendCountSubText != null)
			{
				m_FriendCountSubText.SetText(num.ToString());
			}
			if (!InviteButtonEnabled && result.existUserIsland)
			{
				CheckUserLevel(true);
			}
			if (!result.alreadyInvite && m_IsInvitedButton != null)
			{
				SetDisableInvitedButton(false);
			}
			else
			{
				m_IsInvitedButton.GetComponent<exSpriteBorder>().color = DISABLED_COLOR;
				m_InvitedButtonSubText.gameObject.SetActive(true);
				m_InputText.GetComponent<TextMesh>().color = TEXT_COLOR;
				m_InputSubText.GetComponent<TextMesh>().color = TEXT_COLOR;
				for (int i = 0; i < m_InputText.transform.childCount; i++)
				{
					m_InputText.transform.GetChild(i).gameObject.SetActive(false);
				}
				m_AlreadyInvitedIcon.SetActive(true);
				m_NotInvitedIcon.SetActive(false);
			}
			Debug.Log("inviteCode->" + result.inviteCode);
		});
	}

	private void SetDisableInvitedButton(bool flag = true)
	{
		m_IsInvitedButton.GetComponent<exSpriteBorder>().renderCamera = m_UICamera;
		m_IsInvitedButton.GetComponent<exSpriteBorder>().color = ENABLED_COLOR;
		m_IsInvitedButton.GetComponent<BoxCollider>().enabled = !flag;
		m_InputSubText.SetActive(flag);
		m_InputSubText.GetComponent<TextMesh>().color = TEXT_COLOR;
		for (int i = 0; i < m_InputSubText.transform.childCount; i++)
		{
			m_InputSubText.transform.GetChild(i).gameObject.SetActive(!flag);
		}
		m_AlreadyInvitedIcon.SetActive(flag);
		m_NotInvitedIcon.SetActive(!flag);
	}
}
