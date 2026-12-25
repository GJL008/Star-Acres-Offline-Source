using System.Collections;
using UnityEngine;

public class DialogInviteEasyOutput : DialogBase
{
	public GameObject m_AlreadyInputSerialGameObject;

	public TextMeshHelper m_AlreadyInputText;

	public TextMeshHelper m_FriendTitle;

	public TextMeshHelper m_FriendSubTitle;

	public TextMeshHelper m_FriendEasyCodeText;

	private InviteDialogManager m_Parent;

	private OneTimePassInfoModel m_OneTimePassInfo;

	private float m_LifeTime = 180f;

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
				UIController.OpenDialog("DialogCheckInviteMethod");
			});
			break;
		}
	}

	public override bool IsMoneyEnable()
	{
		return false;
	}

	protected override void StartOpen()
	{
		m_FriendEasyCodeText.SetText("-----");
		GetOneTimePass();
	}

	public void initComplete()
	{
	}

	protected override void Open()
	{
	}

	protected override void FinishOpen()
	{
		StartCoroutine("SetTimer");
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

	public void GetOneTimePass()
	{
		WebRequest.sInstance.GetOneTimePassInfo((OneTimePassInfoModel result) =>
		{
			m_OneTimePassInfo = result;
			m_FriendEasyCodeText.SetText(result.inviteCode);
			m_LifeTime = result.lifeTime;
		});
	}

	private IEnumerator SetTimer()
	{
		float t = 0f;
		while (t < m_LifeTime)
		{
			t += Time.deltaTime;
			yield return null;
		}
		Debug.Log("timeout");
		UIController.OpenInviteDialogStartCoroutine("DialogTimeoutRetry", string.Empty, null);
	}
}
