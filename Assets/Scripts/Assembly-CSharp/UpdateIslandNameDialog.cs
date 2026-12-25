using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UpdateIslandNameDialog : DialogBase
{
	public delegate void OnCloseDialog();

	public delegate void OnUpdateIslandName(string newName);

	public const int JP_NAME_MAX_LENGTH = 10;

	public const int US_NAME_MAX_LENGTH = 15;

	public static Dictionary<string, OnCloseDialog> sm_OnCloseDialog;

	public static Dictionary<string, OnUpdateIslandName> sm_OnUpdateIslandName;

	private static bool m_IsSignUpMode;

	private static string m_HasInputName = string.Empty;

	private static string m_NameTag = "DialogIslandName";

	private int NAME_MAX_LENGTH = 10;

	[SerializeField]
	private GameObject m_RegisterNameObject;

	[SerializeField]
	private Keyboard m_NameInputKeyboard;

	[SerializeField]
	private TextMeshHelper m_Hint1Text;

	[SerializeField]
	private GameObject m_CloseButtonObject;

	private Keyboard m_CurrentKeyboard;

	private List<string> m_RandomKeywordHeadList = new List<string>();

	private List<string> m_RandomKeywordTailList = new List<string>();

	public bool isRandomName;

	protected new void Awake()
	{
		if (Property.LanguageIndex != Property.LANGUAGES.JP)
		{
			NAME_MAX_LENGTH = 15;
		}
		else
		{
			NAME_MAX_LENGTH = 10;
		}
		if (m_NameInputKeyboard != null)
		{
			m_NameInputKeyboard.info.text_length_max = NAME_MAX_LENGTH;
		}
		base.Awake();
		LoadRandomKeyword();
		sm_OnCloseDialog = new Dictionary<string, OnCloseDialog>();
		sm_OnUpdateIslandName = new Dictionary<string, OnUpdateIslandName>();
	}

	public static void SetUp(bool IsSignUpMode)
	{
		m_IsSignUpMode = IsSignUpMode;
	}

	protected override void StartOpen()
	{
		m_NameInputKeyboard.Clear();
		string randomName = GetRandomName();
		m_NameInputKeyboard.SetText(randomName);
		m_NameInputKeyboard.InputText = randomName;
		isRandomName = true;
		m_RegisterNameObject.SetActive(true);
		m_CloseButtonObject.SetActive(true);
		m_Hint1Text.text = string.Format(GameString.GetString("UPDATE_ISLAND_NAME_HINT2"), NAME_MAX_LENGTH.ToString());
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
		sm_OnCloseDialog.Clear();
		sm_OnUpdateIslandName.Clear();
		m_IsSignUpMode = false;
	}

	public override void ButtonReleased(ButtonManager iButton)
	{
		switch (iButton.name)
		{
		case "CloseButton":
			foreach (OnCloseDialog value in sm_OnCloseDialog.Values)
			{
				value();
			}
			UIController.CloseDialog(base.name);
			break;
		case "NameInputButton":
			m_CurrentKeyboard = m_NameInputKeyboard.GetComponent<Keyboard>();
			if (isRandomName)
			{
				m_CurrentKeyboard.Clear();
				isRandomName = false;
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
				StartWebRequest(m_HasInputName);
			}
			break;
		case "RandomButton":
		{
			m_NameInputKeyboard.Clear();
			string randomName = GetRandomName();
			m_NameInputKeyboard.SetText(randomName);
			m_NameInputKeyboard.InputText = randomName;
			isRandomName = true;
			break;
		}
		}
	}

	private void StartWebRequest(string name)
	{
		if (m_IsSignUpMode)
		{
			WebRequest.sInstance.SetIslandName(name, ShopLevelController.GetShopLevel().ToString(), MapController.sInstance.GetLvOfExtendedField().ToString());
		}
		else
		{
			WebRequest.sInstance.ChangeIslandName(name);
		}
	}

	public static IEnumerator OnSuccessUpdateIslandName()
	{
		yield return new WaitForSeconds(0.01f);
		sm_OnCloseDialog.Clear();
		foreach (OnUpdateIslandName callback in sm_OnUpdateIslandName.Values)
		{
			callback(m_HasInputName);
		}
		PlayerController.sInstance.m_MyIslandInfo.friendDetail.name = m_HasInputName;
		UIController.CloseDialog(m_NameTag);
	}

	public static void AddCallback(string key, OnCloseDialog onCloseDialog, OnUpdateIslandName onUpdateIslandName)
	{
		sm_OnCloseDialog.Add(key, onCloseDialog);
		sm_OnUpdateIslandName.Add(key, onUpdateIslandName);
	}

	private bool IsValidName(string name)
	{
		char[] anyOf = new char[1] { '"' };
		int num = -1;
		int nAME_MAX_LENGTH = NAME_MAX_LENGTH;
		if (string.IsNullOrEmpty(name))
		{
			StartCoroutine(UIController.OpenOkDialog(string.Empty, GameString.GetString("ERROR_INPUT_EMPTY"), null));
			return false;
		}
		if (name.Length > nAME_MAX_LENGTH)
		{
			StartCoroutine(UIController.OpenOkDialog(string.Empty, string.Format(GameString.GetString("ERROR_INPUT_LENGTH_OVER"), nAME_MAX_LENGTH), null));
			return false;
		}
		if ((num = name.IndexOfAny(anyOf)) != -1)
		{
			StartCoroutine(UIController.OpenOkDialog(string.Empty, string.Format(GameString.GetString("ERROR_INPUT_INVALID_CHARA"), name[num]), null));
			return false;
		}
		return true;
	}

	private void LoadRandomKeyword()
	{
		RandomIslandNameList randomIslandNameList = (RandomIslandNameList)Resources.Load("RandomIslandNameList.param");
		RandomIslandNameList.InnerClass[] param = randomIslandNameList.Param;
		foreach (RandomIslandNameList.InnerClass innerClass in param)
		{
			if (innerClass.KeyIndex == 0)
			{
				m_RandomKeywordHeadList.Add(innerClass.StringKey);
			}
			else
			{
				m_RandomKeywordTailList.Add(innerClass.StringKey);
			}
		}
	}

	private string GetRandomName()
	{
		string text = string.Empty;
		string text2 = string.Empty;
		List<string> list = new List<string>();
		if (Property.LanguageIndex != Property.LANGUAGES.JP)
		{
			if (Random.Range(0, 1) <= 0)
			{
				text = GameString.GetString(m_RandomKeywordHeadList[Random.Range(0, m_RandomKeywordHeadList.Count)]);
				for (int i = 0; i < m_RandomKeywordTailList.Count; i++)
				{
					string text3 = GameString.GetString(m_RandomKeywordTailList[i]);
					if (text3.Length <= 15 - text.Length)
					{
						list.Add(text3);
					}
				}
				if (list.Count > 0)
				{
					text2 = list[Random.Range(0, list.Count)];
				}
			}
			else
			{
				text2 = GameString.GetString(m_RandomKeywordTailList[Random.Range(0, m_RandomKeywordTailList.Count)]);
				for (int j = 0; j < m_RandomKeywordHeadList.Count; j++)
				{
					string text4 = GameString.GetString(m_RandomKeywordHeadList[j]);
					if (text4.Length <= 15 - text2.Length)
					{
						list.Add(text4);
					}
				}
				if (list.Count > 0)
				{
					text = list[Random.Range(0, list.Count)];
				}
			}
		}
		else
		{
			text = GameString.GetString(m_RandomKeywordHeadList[Random.Range(0, m_RandomKeywordHeadList.Count)]);
			text2 = GameString.GetString(m_RandomKeywordTailList[Random.Range(0, m_RandomKeywordTailList.Count)]);
		}
		return text + text2;
	}

	public override bool IsMoneyEnable()
	{
		return false;
	}
}
