using System;
using System.Collections.Generic;

public class NetworkErrorDialog : DialogBase
{
	private const string IconAnimationName = "waitflont";

	public TextMeshHelper m_MainText;

	public TextMeshHelper m_ErrorCordText;

	public exSpriteAnimation m_IconAnimation;

	private Action m_Callback;

	public override void ButtonReleased(ButtonManager iButton)
	{
		switch (iButton.name)
		{
		case "CloseButton":
			UIController.CloseDialog(base.name);
			break;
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
		if (!m_IconAnimation.IsPlaying("waitflont"))
		{
			m_IconAnimation.Play("waitflont");
		}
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
		if (m_Callback != null)
		{
			m_Callback();
		}
	}

	public void SetErrorText(List<string> errorLog = null)
	{
		if (errorLog != null && errorLog[1] != null)
		{
			m_MainText.SetText(AutoLineFeed(errorLog[1]));
		}
		else
		{
			m_MainText.SetTextByKeyString("NETWORK_ERROR_FATAL", true, string.Empty);
		}
		if (errorLog != null && errorLog[0] != null)
		{
			m_ErrorCordText.SetText(GameString.GetString("NETWORK_ERRORCODE") + errorLog[0]);
		}
		else
		{
			m_ErrorCordText.SetText(GameString.GetString("NETWORK_ERRORCODE") + "1001");
		}
	}

	public void SetErrorText(string errorText)
	{
		if (errorText != null)
		{
			m_MainText.SetText(errorText);
		}
		else
		{
			m_MainText.SetText(string.Empty);
		}
		m_ErrorCordText.SetText(string.Empty);
	}

	public void SetCallback(Action callback)
	{
		m_Callback = callback;
	}

	private string AutoLineFeed(string text)
	{
		string[] value = text.Split(new string[1] { "\\r\\n" }, StringSplitOptions.None);
		string empty = string.Empty;
		return string.Join("\n", value);
	}

	public override bool IsMoneyEnable()
	{
		return false;
	}
}
