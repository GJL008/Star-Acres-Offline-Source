using System;
using UnityEngine;

public class DialogInviteEasyInput : DialogBase
{
	private const int FriendMaxCount = 10;

	private string m_InviteCode = string.Empty;

	public GameObject m_AlreadyInputSerialGameObject;

	public TextMeshHelper m_AlreadyInputText;

	public TextMeshHelper m_FriendTitle;

	public TextMeshHelper m_FriendSubTitle;

	public NumberCode m_InputButton;

	public TextMeshHelper m_InputSubTitle;

	public TextMeshHelper m_InputAttentionText;

	public TextMeshHelper m_FailureText;

	private Action action;

	public void SetAction(Action act)
	{
		action = act;
	}

	public override void ButtonReleased(ButtonManager iButton)
	{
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
		case "OkButton":
			InputCheck();
			break;
		}
	}

	public override bool IsMoneyEnable()
	{
		return false;
	}

	protected override void StartOpen()
	{
		TextSet();
		m_InputButton.initCode();
	}

	public void initComplete()
	{
	}

	protected override void Open()
	{
	}

	protected override void FinishOpen()
	{
		m_InputButton.GetComponent<NumberCode>().Clear();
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
		if (action != null)
		{
			action();
			Debug.Log("Action");
		}
	}

	private void TextSet()
	{
		m_FriendTitle.SetTextByKeyString("NEW_FRIEND_INVITE_TITLE", true, string.Empty);
		if (m_FriendTitle != null)
		{
			m_FriendSubTitle.SetTextByKeyString("NEW_FRIEND_NUMBERINVITED_TEXT", true, string.Empty);
		}
		m_FailureText.SetTextByKeyString("INPUT_FAILURE", true, string.Empty);
		m_AlreadyInputText.SetTextByKeyString("ALREADY_INPUT_FRIEND_SERIAL", true, string.Empty);
	}

	private void InputCheck()
	{
		WebRequest.sInstance.FriendInvite(m_InputButton.GetText(), () =>
		{
			WebRequest.sInstance.GetPresentList();
			Debug.Log("invite!!!");
		}, () =>
		{
			Debug.Log("failer");
		});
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
