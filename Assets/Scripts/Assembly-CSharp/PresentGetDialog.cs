using System.Collections.Generic;

public class PresentGetDialog : DialogBase
{
	public TextMeshHelper m_ItemText;

	public TextMeshHelper m_GetText;

	public void SetItemText(List<PresentBoxDialog.AcceptedItem> itemInfoList)
	{
		string text = string.Empty;
		int num = 0;
		foreach (PresentBoxDialog.AcceptedItem itemInfo in itemInfoList)
		{
			text = text + GetItemCountText(GameString.GetString(itemInfo.item.ToString()), itemInfo.count) + "\n";
			num++;
			if (num >= 5)
			{
				break;
			}
		}
		m_ItemText.SetText(text);
		if (num >= 5)
		{
			m_GetText.SetTextByKeyString("PRESENT_GET_MANY", true, string.Empty);
		}
		else
		{
			m_GetText.SetTextByKeyString("PRESENT_GET_LITTLE", true, string.Empty);
		}
	}

	private string GetItemCountText(string itemText, int count)
	{
		string text = ((count <= 1) ? string.Empty : (" x" + count));
		return itemText + text;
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
	}

	public override bool IsMoneyEnable()
	{
		return false;
	}
}
