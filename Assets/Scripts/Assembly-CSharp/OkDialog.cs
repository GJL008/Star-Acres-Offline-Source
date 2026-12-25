using System;

public class OkDialog : DialogBase
{
	public TextMeshHelper Text;

	private Action action;

	public void SetMessage(string message, bool autoLineFeed)
	{
		Text.text = ((!autoLineFeed) ? message : AutoLineFeed(message));
	}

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
		if (action != null)
		{
			action();
		}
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

	public override bool IsMoneyEnable()
	{
		return false;
	}
}
