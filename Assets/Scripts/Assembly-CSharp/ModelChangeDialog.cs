using System.Collections.Generic;
using UnityEngine;

public class ModelChangeDialog : DialogBase
{
	public GameObject m_First;

	public GameObject m_Mail;

	public GameObject m_Forget;

	private Keyboard m_CurrentKeyboard;

	public Keyboard m_MailInputButton;

	public Keyboard m_PassWordInputButton;

	public TextMeshHelper m_MailButtonText;

	public TextMeshHelper m_PassWordText1;

	public TextMeshHelper m_PassWordText2;

	public TextMeshHelper m_PassWordText3;

	public Keyboard m_ForgetMailInputButton;

	public Keyboard m_ForgetQuestionAnswerInputButton;

	public TextMeshHelper m_QuestionText;

	private int m_QuestionsNum;

	public GameObject m_Questions;

	public exSpriteBorder m_QuestionButton;

	private float[] m_BorderVal = new float[2] { 250f, 35f };

	protected override void StartOpen()
	{
		TextSet();
		MailUISet();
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
		case "MailButton":
			MailUISet();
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
		case "LoginButton":
			LoginCheck();
			break;
		case "InquiryButton":
			ForgetUISet();
			break;
		case "MailForgetInputButton":
			m_CurrentKeyboard = m_ForgetMailInputButton.GetComponent<Keyboard>();
			m_CurrentKeyboard.Open((Keyboard.RESULT result, string text) =>
			{
				if (result == Keyboard.RESULT.SUCCESS)
				{
				}
				m_CurrentKeyboard = null;
			});
			break;
		case "QuestionForgetButton":
			PulldownOn();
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
		case "QuestionAnswerForgetInputButton":
			m_CurrentKeyboard = m_ForgetQuestionAnswerInputButton.GetComponent<Keyboard>();
			m_CurrentKeyboard.Open((Keyboard.RESULT result, string text) =>
			{
				if (result == Keyboard.RESULT.SUCCESS)
				{
				}
				m_CurrentKeyboard = null;
			});
			break;
		case "SendMailButton":
			SendMail();
			break;
		}
	}

	public void FirstUISet()
	{
		m_First.SetActive(true);
		m_Mail.SetActive(false);
		m_Forget.SetActive(false);
	}

	public void MailUISet()
	{
		m_First.SetActive(false);
		m_Mail.SetActive(true);
		m_Forget.SetActive(false);
		m_MailInputButton.Clear();
		m_PassWordInputButton.Clear();
	}

	public void ForgetUISet()
	{
		m_First.SetActive(false);
		m_Mail.SetActive(false);
		m_Forget.SetActive(true);
		m_QuestionsNum = -1;
		m_QuestionText.SetText(string.Empty);
		m_ForgetMailInputButton.Clear();
		m_ForgetQuestionAnswerInputButton.Clear();
	}

	public void TextSet()
	{
		m_MailButtonText.SetTextByKeyString("ADVANCED_LOGIN_QUIZ_TITLE", true, string.Empty);
		m_PassWordText1.SetTextByKeyString("ADVANCED_LOGIN_PASSWORD_FORGET_01", true, string.Empty);
		m_PassWordText2.SetTextByKeyString("ADVANCED_LOGIN_PASSWORD_FORGET_02", true, string.Empty);
		m_PassWordText3.SetTextByKeyString("ADVANCED_LOGIN_PASSWORD_FORGET_03", true, string.Empty);
	}

	public void LoginCheck()
	{
		string text = m_MailInputButton.GetText();
		string text2 = m_PassWordInputButton.GetText();
		if (string.IsNullOrEmpty(text))
		{
			StartCoroutine(UIController.OpenOkDialog(string.Empty, GameString.GetString("ADVANCED_ERROR_MAIL"), null));
			return;
		}
		if (!GameController.isAtMarkCheck(text))
		{
			StartCoroutine(UIController.OpenOkDialog(string.Empty, GameString.GetString("ADVANCED_ERROR_MAIL"), null));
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
		GameController.AuthAdvancedAccount(text, text2, () =>
		{
			SuccessdAction();
		}, (List<string> result) =>
		{
			FaildAction();
		});
	}

	public void SuccessdAction()
	{
		UIController.CloseDialog(base.name);
		PrefsAccessor.SetAdvanced(true);
		BootController.m_IsFirstPlay = false;
		WebRequest.sInstance.m_CreateFlag = true;
	}

	public void FaildAction()
	{
		Debug.Log("Faild");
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

	public void SendMail()
	{
		string text = m_ForgetMailInputButton.GetText();
		string text2 = m_QuestionsNum.ToString();
		string text3 = m_ForgetQuestionAnswerInputButton.GetText();
		if (string.IsNullOrEmpty(text))
		{
			StartCoroutine(UIController.OpenOkDialog(string.Empty, GameString.GetString("ADVANCED_LOGIN_PASSWORD_FORGET_ERROR"), null));
			return;
		}
		if (!GameController.isAtMarkCheck(text))
		{
			StartCoroutine(UIController.OpenOkDialog(string.Empty, GameString.GetString("ADVANCED_LOGIN_PASSWORD_FORGET_ERROR"), null));
			return;
		}
		if (text2 == "-1")
		{
			StartCoroutine(UIController.OpenOkDialog(string.Empty, GameString.GetString("ADVANCED_LOGIN_PASSWORD_FORGET_ERROR"), null));
			return;
		}
		if (string.IsNullOrEmpty(text3))
		{
			StartCoroutine(UIController.OpenOkDialog(string.Empty, GameString.GetString("ADVANCED_LOGIN_PASSWORD_FORGET_ERROR"), null));
			return;
		}
		Debug.Log("email:" + text);
		Debug.Log("secretQuestionType:" + text2);
		Debug.Log("secretQuestionAnswer:" + text3);
		string format = GameString.GetString("ADVANCED_LOGIN_PASSWORD_FORGET_MAIL_BODY");
		format = string.Format(format, text, text3);
		Debug.Log("sendString:" + format);
		Native.OpenMail(GameString.GetString("MAIL_ADVANCED_SUBJECT"), format, GameString.GetString("MAIL_ADDRESS"));
	}

	public override bool IsMoneyEnable()
	{
		return false;
	}
}
