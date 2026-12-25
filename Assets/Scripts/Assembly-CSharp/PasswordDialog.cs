using System;

public class PasswordDialog : DialogBase
{
	public Keyboard m_Password;

	private Action action;

	public void SetAction(Action act)
	{
		action = act;
	}

	protected override void StartOpen()
	{
		m_Password.Clear();
	}

	public override void ButtonReleased(ButtonManager iButton)
	{
		Debug.Log("RELEASED BUTTON : " + iButton.name);
		switch (iButton.name)
		{
		case "CloseButton":
			UIController.CloseDialog(base.name);
			break;
		case "InputPassword":
			m_Password.Open((Keyboard.RESULT result, string text) =>
			{
				if (result != Keyboard.RESULT.SUCCESS)
				{
				}
			});
			break;
		case "OKButton":
			CheckPassword();
			break;
		}
	}

	private void CheckPassword()
	{
		Singleton<HTTPRequest2>.I.RequestAPI("/usersetting/checkpassword", HTTP.MakePostParams2("nowpassword", m_Password.GetText()), (UserSettingCheckPasswordModel result) =>
		{
			Debug.Log("result:" + result);
			if (result.status.CompareTo("OK") == 0)
			{
				Native.TrackPageView("/InputPasswordSccess");
				WebRequest.sInstance.sendLogData("[" + LogController.GenerateLogDataJson(7, 0, 0, "/InputPasswordSccess", null) + "]");
				CheckSuccess();
			}
			else
			{
				UIController.OpenOkDialogStartCoroutine(null, GameString.GetString("SAFETY_ERROR_PASSWORD_COMPARE"), null);
				Native.TrackPageView("/InputPasswordFailure");
				WebRequest.sInstance.sendLogData("[" + LogController.GenerateLogDataJson(7, 0, 0, "/InputPasswordFailure", null) + "]");
			}
		}, () =>
		{
			UIController.OpenNetworkErrorDialog();
		});
	}

	private void CheckSuccess()
	{
		UIController.CloseDialog(base.name);
		if (action != null)
		{
			action();
		}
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

	public override bool IsMoneyEnable()
	{
		return false;
	}
}
