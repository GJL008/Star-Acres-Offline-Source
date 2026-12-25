using System;
using System.Collections.Generic;
using UnityEngine;

public class UpdateNyankoNameDialog : DialogBase
{
	private const int NAME_MAX_LENGTH = 10;

	[SerializeField]
	private Keyboard m_NameInputKeyboard;

	[SerializeField]
	private TextMeshHelper m_Hint1Text;

	private List<string> m_RandomNyankoNameList = new List<string>();

	private static string m_HasInputName = string.Empty;

	private Keyboard m_CurrentKeyboard;

	private Action<string> m_OnComplete;

	private bool m_IsRandomName;

	private Character m_Character;

	private CharacterAccessoryManager m_CharacterAccessory;

	private new void Awake()
	{
		base.Awake();
		if (m_NameInputKeyboard != null)
		{
			m_NameInputKeyboard.info.text_length_max = 10;
		}
		RandomNyankoNameList.InnerClass[] param = ((RandomNyankoNameList)Resources.Load("RandomNyankoNameList.param")).Param;
		foreach (RandomNyankoNameList.InnerClass innerClass in param)
		{
			m_RandomNyankoNameList.Add(innerClass.StringKey);
		}
	}

	protected override void StartOpen()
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
		base.gameObject.SetActive(false);
	}

	public override void ButtonReleased(ButtonManager iButton)
	{
		switch (iButton.name)
		{
		case "CloseButton":
			UIController.CloseDialog(base.name);
			break;
		case "NameInputButton":
			m_CurrentKeyboard = m_NameInputKeyboard.GetComponent<Keyboard>();
			if (m_IsRandomName)
			{
				m_CurrentKeyboard.Clear();
				m_IsRandomName = false;
			}
			m_CurrentKeyboard.Open((Keyboard.RESULT result, string text) =>
			{
				m_CurrentKeyboard = null;
			});
			break;
		case "RegisterButton":
			m_HasInputName = m_NameInputKeyboard.GetText();
			if (IsValidName(m_HasInputName))
			{
				RegisterNewName(m_HasInputName);
			}
			break;
		case "RandomButton":
		{
			m_NameInputKeyboard.Clear();
			string randomName = GetRandomName();
			m_NameInputKeyboard.SetText(randomName);
			m_NameInputKeyboard.InputText = randomName;
			m_IsRandomName = true;
			break;
		}
		}
	}

	public void SetUp(Character character, CharacterAccessoryManager accessory, Action<string> onComplete)
	{
		m_Character = character;
		m_CharacterAccessory = accessory;
		m_OnComplete = onComplete;
	}

	private void RegisterNewName(string name)
	{
		m_Character.m_NName = name;
		if (m_OnComplete != null)
		{
			m_OnComplete(name);
		}
		UIController.CloseDialog(base.name);
	}

	private bool IsValidName(string name)
	{
		char[] anyOf = new char[1] { '"' };
		int num = -1;
		int num2 = 10;
		if (string.IsNullOrEmpty(name))
		{
			StartCoroutine(UIController.OpenOkDialog(string.Empty, GameString.GetString("ERROR_INPUT_EMPTY"), null));
			return false;
		}
		if (name.Length > num2)
		{
			StartCoroutine(UIController.OpenOkDialog(string.Empty, string.Format(GameString.GetString("ERROR_INPUT_LENGTH_OVER"), num2), null));
			return false;
		}
		if ((num = name.IndexOfAny(anyOf)) != -1)
		{
			StartCoroutine(UIController.OpenOkDialog(string.Empty, string.Format(GameString.GetString("ERROR_INPUT_INVALID_CHARA"), name[num]), null));
			return false;
		}
		return true;
	}

	private string GetRandomName()
	{
		return GameString.GetString(m_RandomNyankoNameList[UnityEngine.Random.Range(0, m_RandomNyankoNameList.Count)]);
	}

	public override bool IsMoneyEnable()
	{
		return false;
	}
}
