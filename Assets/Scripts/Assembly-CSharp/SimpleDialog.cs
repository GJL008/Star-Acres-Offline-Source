using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class SimpleDialog : DialogBase
{
	[CompilerGenerated]
	private static Dictionary<string, int> _003C_003Ef__switch_0024map80;

	public override void ButtonReleased(ButtonManager iButton)
	{
		string text = iButton.name;
		if (text != null)
		{
			if (_003C_003Ef__switch_0024map80 == null)
			{
				_003C_003Ef__switch_0024map80 = new Dictionary<string, int>(0);
			}
			int value;
			if (!_003C_003Ef__switch_0024map80.TryGetValue(text, out value))
			{
			}
		}
		UIController.CloseDialog(base.name);
	}

	protected override void Open()
	{
		Debug.Log("Open " + base.name);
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
