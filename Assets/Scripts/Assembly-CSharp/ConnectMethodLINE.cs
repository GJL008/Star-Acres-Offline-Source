using UnityEngine;

public class ConnectMethodLINE : DialogBase
{
	public GameObject LineObjects;

	public GameObject RetryObjects;

	public GameObject m_LineButton;

	private int m_UserId;

	private bool m_TouchOKFlag;

	protected override void Start()
	{
		base.Start();
		m_UserId = PlayerController.GetUserId();
		if (m_UserId <= 0)
		{
			GetUserId();
		}
		else
		{
			m_TouchOKFlag = true;
			LineObjectsUISet();
		}
		Debug.Log(m_UserId);
	}

	protected override void Update()
	{
		base.Update();
		if (m_TouchOKFlag)
		{
			CheckTouch();
		}
		if (Input.GetKeyDown(KeyCode.Escape))
		{
			Close();
		}
	}

	public void GetUserId()
	{
		WebRequest.sInstance.GetUserData((UserMyModel result) =>
		{
			SuccessAction(result);
		}, () =>
		{
			FailedActtion();
		});
	}

	public void SuccessAction(UserMyModel result)
	{
		m_UserId = result.my.id;
		if (PlayerController.GetUserId() <= 0)
		{
			PlayerController.SetUserId(m_UserId);
		}
		m_TouchOKFlag = true;
		LineObjectsUISet();
	}

	public void FailedActtion()
	{
		m_TouchOKFlag = true;
		RetryObjectsUISet();
	}

	public void LineObjectsUISet()
	{
		Debug.Log("userId:" + m_UserId);
		LineObjects.SetActive(true);
		RetryObjects.SetActive(false);
	}

	public void RetryObjectsUISet()
	{
		LineObjects.SetActive(false);
		RetryObjects.SetActive(true);
	}

	public void PostLine()
	{
		string text = string.Format(GameString.GetString("FRIEND_ISLAND_LINE_INVITE_TEXT"), LINEMatching.GetInvitationUrl(m_UserId.ToString()), "http://s.colo.pl/r/h/e/");
		Debug.Log("poststr:" + text);
		Native.PostLine(text);
	}

	protected override void StartOpen()
	{
		MoveFriendIslandDialog.SetCatPosition(base.transform.position.z, -5f);
	}

	protected override void FinishClose()
	{
		MoveFriendIslandDialog.ResetCatPosition();
		base.gameObject.SetActive(false);
	}

	public override void ButtonReleased(ButtonManager iButton)
	{
		switch (iButton.name)
		{
		case "LINEButton":
			PostLine();
			break;
		case "CopyButton":
		{
			Debug.Log("copy");
			string text = string.Format(GameString.GetString("FRIEND_ISLAND_LINE_INVITE_TEXT"), LINEMatching.GetInvitationUrl(m_UserId.ToString()), "http://s.colo.pl/r/h/e/");
			Native.CopyText(text);
			UIController.OpenOkDialogStartCoroutine(string.Empty, GameString.GetString("FRIEND_INVITE_COPY_TEXT"), null);
			break;
		}
		case "RetryButton":
			m_TouchOKFlag = false;
			GetUserId();
			break;
		case "CloseButton":
			UIController.CloseDialog(base.name);
			break;
		}
	}

	public override bool IsMoneyEnable()
	{
		return false;
	}

	private void CheckInstallLine()
	{
		m_LineButton.SetActive(Native.checkInstallPackage("jp.naver.line.android"));
	}
}
