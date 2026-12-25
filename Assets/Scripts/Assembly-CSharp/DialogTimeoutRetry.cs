using System;
using UnityEngine;

public class DialogTimeoutRetry : DialogBase
{
	public TextMeshHelper m_MainText;

	public GameObject m_FAILED;

	public GameObject m_SUCCESS;

	private Action action;

	public void SetAction(Action act)
	{
		action = act;
	}

	public void SetMessage(string message, bool autoLineFeed = true)
	{
		string text = string.Empty;
		string[] array = message.Replace("\\n", "\\").Split("\\"[0]);
		if (array.Length < 2)
		{
			text = ((!autoLineFeed) ? message : AutoLineFeed(message));
		}
		else
		{
			for (int i = 0; i < array.Length; i++)
			{
				text = text + array[i] + "\n";
			}
		}
		m_FAILED.SetActive(false);
		m_SUCCESS.SetActive(true);
		m_MainText.SetText(text);
	}

	private string AutoLineFeed(string text)
	{
		int num = 12;
		int num2 = 1;
		string text2 = "\n";
		if (Property.LanguageIndex != Property.LANGUAGES.JP)
		{
			num *= 2;
		}
		while (true)
		{
			int num3 = num * num2 + (num2 - 1) * text2.Length;
			if (text.Length >= num3)
			{
				text = text.Insert(num3, text2);
				num2++;
				continue;
			}
			break;
		}
		return text;
	}

	public override void ButtonReleased(ButtonManager iButton)
	{
		switch (iButton.name)
		{
		case "CloseButton":
			UIController.CloseDialog(base.name);
			return;
		case "RetryButton":
			UIController.CloseDialog(base.name);
			return;
		}
		Debug.Log("Default Close");
		if (CheckOpenLineMatchingMenu())
		{
			UIController.CloseDialog(base.name, () =>
			{
				UIController.CloseDialog("DialogInput", () =>
				{
					UIController.OpenDialog("DialogLineMatchingMenu");
				});
			});
		}
		else
		{
			UIController.CloseDialog(base.name, () =>
			{
				UIController.CloseDialog("DialogInput");
			});
		}
	}

	public override bool IsMoneyEnable()
	{
		return false;
	}

	protected override void StartOpen()
	{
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
		if (action != null)
		{
			action();
			Debug.Log("act");
		}
		base.gameObject.SetActive(false);
	}

	private bool CheckOpenLineMatchingMenu()
	{
		InviteDialogManager component = GameObject.Find("DialogInvite").GetComponent<InviteDialogManager>();
		if (component != null && component.GetExistUserIsland())
		{
			LineMatchingMenuDialog.forceSetUserId = true;
			return true;
		}
		return false;
	}
}
