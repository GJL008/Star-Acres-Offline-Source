using System;
using UnityEngine;

public class NewFlowerDialog : DialogBase
{
	public TextMeshHelper m_NameText;

	public exSprite m_FlowerSprite;

	public Action m_OnClose;

	public void SetItem(ItemList item)
	{
		m_FlowerSprite.CancelLoad();
		SpriteUtility.SetItemSprite(m_FlowerSprite, item);
		m_FlowerSprite.LoadDynamicSprite();
		string text = GameString.GetString(item.ToString() + "_r");
		int num = ((Property.LanguageIndex == Property.LANGUAGES.EN) ? 14 : 7);
		if (text != null)
		{
			int num2 = 0;
			if (Property.LanguageIndex == Property.LANGUAGES.JP)
			{
				num2 = text.IndexOf("(");
				if (num2 >= 0)
				{
					text = text.Insert(num2, "\n") + string.Empty;
				}
			}
			else
			{
				num2 = text.Length;
			}
			m_NameText.GetComponent<TextMesh>().characterSize = ((num2 >= num) ? 7 : 8);
		}
		else
		{
			text = GameString.GetString(item.ToString());
			if (text == null)
			{
				text = item.ToString();
			}
			m_NameText.GetComponent<TextMesh>().characterSize = ((text.Length >= num) ? 7 : 8);
		}
		m_NameText.SetText(text);
	}

	public void SetCallback(Action onClose)
	{
		m_OnClose = onClose;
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
		if (m_OnClose != null)
		{
			m_OnClose();
			m_OnClose = null;
		}
	}

	public override bool IsMoneyEnable()
	{
		return false;
	}
}
