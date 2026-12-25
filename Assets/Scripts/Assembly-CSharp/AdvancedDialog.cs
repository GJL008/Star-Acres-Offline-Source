using UnityEngine;

public class AdvancedDialog : DialogBase
{
	private Keyboard m_CurrentKeyboard;

	public Keyboard m_MailInputButton;

	public Keyboard m_PassWordInputButton;

	public Keyboard m_RePassWordInputButton;

	public Keyboard m_QuestionAnswerInputButton;

	public GameObject m_First;

	public GameObject m_Encourage;

	public GameObject m_NyankoEntry;

	public GameObject m_GoogleEntry;

	public GameObject m_NyankoRegistered;

	public GameObject m_ChangePassword;

	public string m_Email;

	public string m_Password;

	public string m_ConfirmPassword;

	public string m_SecretQuestionType;

	public string m_SecretQuestionAnswer;

	public string m_UserType;

	public static bool m_EncourageFlag;

	public TextMeshHelper m_QuestionText;

	public GameObject m_Questions;

	public exSpriteBorder m_QuestionButton;

	private float[] m_BorderVal = new float[2] { 250f, 35f };

	private int m_QuestionsNum;

	public Keyboard m_NewPassWordInputButton;

	public Keyboard m_OldPassWordInputButton;

	public Keyboard m_ChangePasswordRePassWordInputButton;

	public TextMeshHelper m_RegisteredMailAddressTitleTextText;

	protected override void StartOpen()
	{
		TextSet();
		m_First.SetActive(false);
		m_Encourage.SetActive(false);
		m_NyankoEntry.SetActive(false);
		m_GoogleEntry.SetActive(false);
		m_NyankoRegistered.SetActive(false);
		m_ChangePassword.SetActive(false);
		if (m_EncourageFlag)
		{
			EncourageUISet();
			return;
		}
		WebRequest.sInstance.GetAdvancedStatus((AdvancedModel advancedModel) =>
		{
			ScondStart(advancedModel);
		});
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
		case "NyankoEntryButton":
			NyankoEntryUISet();
			break;
		case "GoogleEntryButton":
			GoogleEntryUISet();
			break;
		case "MailInputButton":
			m_CurrentKeyboard = m_MailInputButton.GetComponent<Keyboard>();
			m_CurrentKeyboard.Open((Keyboard.RESULT result, string text) =>
			{
				if (result == Keyboard.RESULT.SUCCESS)
				{
				}
				m_CurrentKeyboard = null;
			});
			break;
		case "PassWordInputButton":
			m_CurrentKeyboard = m_PassWordInputButton.GetComponent<Keyboard>();
			m_CurrentKeyboard.Open((Keyboard.RESULT result, string text) =>
			{
				if (result == Keyboard.RESULT.SUCCESS)
				{
				}
				m_CurrentKeyboard = null;
			});
			break;
		case "RePassWordInputButton":
			m_CurrentKeyboard = m_RePassWordInputButton.GetComponent<Keyboard>();
			m_CurrentKeyboard.Open((Keyboard.RESULT result, string text) =>
			{
				if (result == Keyboard.RESULT.SUCCESS)
				{
				}
				m_CurrentKeyboard = null;
			});
			break;
		case "QuestionButton":
			PulldownOn();
			break;
		case "QuestionAnswerInputButton":
			m_CurrentKeyboard = m_QuestionAnswerInputButton.GetComponent<Keyboard>();
			m_CurrentKeyboard.Open((Keyboard.RESULT result, string text) =>
			{
				if (result == Keyboard.RESULT.SUCCESS)
				{
				}
				m_CurrentKeyboard = null;
			});
			break;
		case "Question1":
			m_QuestionsNum = 0;
			m_QuestionText.SetTextByKeyString("ADVANCED_SECRET_Q1", true, string.Empty);
			PulldownOff();
			break;
		case "Question2":
			m_QuestionsNum = 1;
			m_QuestionText.SetTextByKeyString("ADVANCED_SECRET_Q2", true, string.Empty);
			PulldownOff();
			break;
		case "Question3":
			m_QuestionsNum = 2;
			m_QuestionText.SetTextByKeyString("ADVANCED_SECRET_Q3", true, string.Empty);
			PulldownOff();
			break;
		case "Question4":
			m_QuestionsNum = 3;
			m_QuestionText.SetTextByKeyString("ADVANCED_SECRET_Q4", true, string.Empty);
			PulldownOff();
			break;
		case "EntryButton":
			AdvancedCheck();
			break;
		case "ChangePasswordButton":
			ChangePassWordUISet();
			break;
		case "ChangeSecretQuestionButton":
			AdvancedCheck();
			break;
		case "OldPassWordInputButton":
			m_CurrentKeyboard = m_OldPassWordInputButton.GetComponent<Keyboard>();
			m_CurrentKeyboard.Open((Keyboard.RESULT result, string text) =>
			{
				if (result == Keyboard.RESULT.SUCCESS)
				{
				}
				m_CurrentKeyboard = null;
			});
			break;
		case "NewPassWordInputButton":
			m_CurrentKeyboard = m_NewPassWordInputButton.GetComponent<Keyboard>();
			m_CurrentKeyboard.Open((Keyboard.RESULT result, string text) =>
			{
				if (result == Keyboard.RESULT.SUCCESS)
				{
				}
				m_CurrentKeyboard = null;
			});
			break;
		case "ChangePasswordRePassWordInputButton":
			m_CurrentKeyboard = m_ChangePasswordRePassWordInputButton.GetComponent<Keyboard>();
			m_CurrentKeyboard.Open((Keyboard.RESULT result, string text) =>
			{
				if (result == Keyboard.RESULT.SUCCESS)
				{
				}
				m_CurrentKeyboard = null;
			});
			break;
		case "RegistrerPassWordButton":
			CheckChangePassWord();
			break;
		case "EncourageEntryButton":
			FirstUISet();
			break;
		}
	}

	public void ScondStart(AdvancedModel result)
	{
		if (result.guestUser != null)
		{
			SetAdvansdState(result);
			PrefsAccessor.SetAdvanced(true);
		}
		else
		{
			FirstUISet();
		}
	}

	public void FirstUISet()
	{
		m_First.SetActive(true);
		m_Encourage.SetActive(false);
		m_NyankoEntry.SetActive(false);
		m_GoogleEntry.SetActive(false);
		m_NyankoRegistered.SetActive(false);
		m_ChangePassword.SetActive(false);
	}

	public void EncourageUISet()
	{
		m_First.SetActive(false);
		m_Encourage.SetActive(true);
		m_NyankoEntry.SetActive(false);
		m_GoogleEntry.SetActive(false);
		m_NyankoRegistered.SetActive(false);
		m_ChangePassword.SetActive(false);
		m_EncourageFlag = false;
	}

	public void NyankoEntryUISet()
	{
		m_First.SetActive(false);
		m_Encourage.SetActive(false);
		m_NyankoEntry.SetActive(true);
		m_GoogleEntry.SetActive(false);
		m_NyankoRegistered.SetActive(false);
		m_ChangePassword.SetActive(false);
		m_MailInputButton.Clear();
		m_PassWordInputButton.Clear();
		m_RePassWordInputButton.Clear();
		m_QuestionText.SetText(string.Empty);
		m_QuestionAnswerInputButton.Clear();
		m_QuestionsNum = -1;
	}

	public void NyankoRegisteredUISet()
	{
		m_RegisteredMailAddressTitleTextText.SetText(m_Email);
		m_First.SetActive(false);
		m_Encourage.SetActive(false);
		m_NyankoEntry.SetActive(false);
		m_GoogleEntry.SetActive(false);
		m_NyankoRegistered.SetActive(true);
		m_ChangePassword.SetActive(false);
	}

	public void ChangePassWordUISet()
	{
		m_First.SetActive(false);
		m_Encourage.SetActive(false);
		m_NyankoEntry.SetActive(false);
		m_GoogleEntry.SetActive(false);
		m_NyankoRegistered.SetActive(false);
		m_ChangePassword.SetActive(true);
		m_NewPassWordInputButton.Clear();
		m_OldPassWordInputButton.Clear();
		m_ChangePasswordRePassWordInputButton.Clear();
	}

	public void ChangeSecretQuestionUISet()
	{
		m_First.SetActive(false);
		m_Encourage.SetActive(false);
		m_NyankoEntry.SetActive(false);
		m_GoogleEntry.SetActive(false);
		m_NyankoRegistered.SetActive(false);
		m_ChangePassword.SetActive(true);
	}

	public void GoogleEntryUISet()
	{
		m_First.SetActive(false);
		m_Encourage.SetActive(false);
		m_NyankoEntry.SetActive(false);
		m_GoogleEntry.SetActive(true);
		m_NyankoRegistered.SetActive(false);
		m_ChangePassword.SetActive(false);
	}

	public void TextSet()
	{
	}

	public void PulldownOn()
	{
		Debug.Log("pulldown");
		m_Questions.SetActive(true);
		m_QuestionText.SetTextByKeyString("ADVANCED_SECRET_TITLE_2", true, string.Empty);
		Camera camera = null;
		camera = ((!GameController.IsInGameScene()) ? GameObject.Find("TitleCamera").GetComponent<Camera>() : UIController.sInstance.m_UICamera);
		m_QuestionButton.renderCamera = camera;
		m_QuestionButton.height = m_BorderVal[0];
	}

	public void PulldownOff()
	{
		m_Questions.SetActive(false);
		m_QuestionButton.height = m_BorderVal[1];
	}

	public void AdvancedCheck()
	{
		m_Email = m_MailInputButton.GetText();
		m_Password = m_PassWordInputButton.GetText();
		m_ConfirmPassword = m_RePassWordInputButton.GetText();
		m_SecretQuestionType = m_QuestionsNum.ToString();
		m_SecretQuestionAnswer = m_QuestionAnswerInputButton.GetText();
		Debug.Log("email:" + m_Email);
		Debug.Log("password:" + m_Password);
		Debug.Log("confirmPassword:" + m_ConfirmPassword);
		Debug.Log("secretQuestionType:" + m_SecretQuestionType);
		Debug.Log("secretQuestionAnswer:" + m_SecretQuestionAnswer);
		if (string.IsNullOrEmpty(m_Email))
		{
			StartCoroutine(UIController.OpenOkDialog(string.Empty, GameString.GetString("ADVANCED_ERROR_MAIL"), null));
			return;
		}
		if (!GameController.isAtMarkCheck(m_Email))
		{
			StartCoroutine(UIController.OpenOkDialog(string.Empty, GameString.GetString("ADVANCED_ERROR_MAIL"), null));
			return;
		}
		if (string.IsNullOrEmpty(m_Password))
		{
			StartCoroutine(UIController.OpenOkDialog(string.Empty, GameString.GetString("ADVANCED_ERROR_PASSWORD_0001"), null));
			return;
		}
		if (m_Password.Length < 6)
		{
			StartCoroutine(UIController.OpenOkDialog(string.Empty, GameString.GetString("ADVANCED_ERROR_PASSWORD"), null));
			return;
		}
		if (m_Password != m_ConfirmPassword)
		{
			StartCoroutine(UIController.OpenOkDialog(string.Empty, GameString.GetString("ADVANCED_ERROR_PASSWORD_COMPARE"), null));
			return;
		}
		if (m_SecretQuestionType == "-1")
		{
			StartCoroutine(UIController.OpenOkDialog(string.Empty, GameString.GetString("ADVANCED_ERROR_SECRET_Q"), null));
			return;
		}
		if (string.IsNullOrEmpty(m_SecretQuestionAnswer))
		{
			StartCoroutine(UIController.OpenOkDialog(string.Empty, GameString.GetString("ADVANCED_ERROR_SECRET_A"), null));
			return;
		}
		GameController.CreateAdvancedAccount(m_Email, m_Password, m_ConfirmPassword, m_SecretQuestionType, m_SecretQuestionAnswer, () =>
		{
			SuccessdAction();
		});
	}

	public void SuccessdAction()
	{
		PrefsAccessor.SetAdvanced(true);
		StartCoroutine(UIController.OpenOkDialog(string.Empty, GameString.GetString("ADVANCED_OK"), null));
	}

	public void SetAdvansdState(AdvancedModel result)
	{
		m_Email = result.account.email;
		m_Password = result.account.password;
		m_SecretQuestionType = result.account.secretQuestionType.ToString();
		m_SecretQuestionAnswer = result.account.secretQuestionAnswer;
		m_UserType = result.guestUser.userType.ToString();
		Debug.Log("setstate");
		Debug.Log("email:" + m_Email);
		Debug.Log("password:" + m_Password);
		Debug.Log("secretQuestionType:" + m_SecretQuestionType);
		Debug.Log("secretQuestionAnswer:" + m_SecretQuestionAnswer);
		Debug.Log("userType:" + m_UserType);
		if (m_UserType == "3")
		{
			NyankoRegisteredUISet();
		}
		else if (!(m_UserType == "4"))
		{
		}
	}

	public void CheckChangePassWord()
	{
		string text = m_OldPassWordInputButton.GetText();
		string text2 = m_NewPassWordInputButton.GetText();
		string text3 = m_ChangePasswordRePassWordInputButton.GetText();
		if (string.IsNullOrEmpty(text))
		{
			StartCoroutine(UIController.OpenOkDialog(string.Empty, GameString.GetString("ADVANCED_ERROR_PASSWORD_0001"), null));
			return;
		}
		if (text.Length < 6)
		{
			StartCoroutine(UIController.OpenOkDialog(string.Empty, GameString.GetString("ADVANCED_ERROR_PASSWORD"), null));
			return;
		}
		if (string.IsNullOrEmpty(text2))
		{
			StartCoroutine(UIController.OpenOkDialog(string.Empty, GameString.GetString("ADVANCED_ERROR_PASSWORD_0001"), null));
			return;
		}
		if (text2.Length < 6)
		{
			StartCoroutine(UIController.OpenOkDialog(string.Empty, GameString.GetString("ADVANCED_ERROR_PASSWORD"), null));
			return;
		}
		if (text2 != text3)
		{
			StartCoroutine(UIController.OpenOkDialog(string.Empty, GameString.GetString("ADVANCED_ERROR_PASSWORD_COMPARE"), null));
			return;
		}
		Debug.Log("oldpassword:" + text);
		Debug.Log("newpassword:" + text2);
		Debug.Log("renewpassword:" + text3);
		WebRequest.sInstance.ChangeAdvancedPassWord(text, text2, text3);
	}

	public override bool IsMoneyEnable()
	{
		return false;
	}
}
