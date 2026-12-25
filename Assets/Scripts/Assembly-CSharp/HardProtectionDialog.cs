using System;
using UnityEngine;

public class HardProtectionDialog : DialogBase
{
	public TextMeshHelper m_TitleText;

	public TextMeshHelper m_Title2Text;

	public TextMeshHelper m_CautionText;

	public TextMeshHelper m_CorrectText;

	public TextMeshHelper m_IncorrectText;

	public TextMeshHelper m_QuestionText;

	public Keyboard m_InputAnswer;

	private Keyboard m_CurrentKeyboard;

	private int q0;

	private int q1;

	private int q2;

	private int q3;

	private int q4;

	private bool isAdd;

	private int answer;

	private string cautionMessage;

	private int chargeLimit;

	public PurchaseItemModel m_PurchaseItemModel;

	public DialogBase m_NextPanel;

	private bool m_HasSucceeded;

	private Action m_OnSuccess;

	public void RegisterOnSuccess(Action callback)
	{
		m_OnSuccess = callback;
	}

	protected override void StartOpen()
	{
		m_InputAnswer.Clear();
		CreateQuestion();
		QuestionTextSet();
		TextSet();
		FirstTextActiveSet();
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
		if (m_HasSucceeded && m_OnSuccess != null)
		{
			m_OnSuccess();
		}
		m_OnSuccess = null;
		m_HasSucceeded = false;
		base.gameObject.SetActive(false);
	}

	public override void ButtonReleased(ButtonManager iButton)
	{
		switch (iButton.name)
		{
		case "CloseButton":
			UIController.CloseDialog(base.name);
			break;
		case "InputAnswer":
			m_CurrentKeyboard = m_InputAnswer.GetComponent<Keyboard>();
			m_CurrentKeyboard.Open((Keyboard.RESULT result, string text) =>
			{
				if (result == Keyboard.RESULT.SUCCESS)
				{
					m_InputAnswer.SetText(text);
				}
				m_CurrentKeyboard = null;
			});
			break;
		case "OKButton":
			AnswerCheck();
			break;
		}
	}

	private void CreateQuestion()
	{
		m_HasSucceeded = false;
		q0 = 0;
		q1 = 0;
		q2 = 0;
		q3 = 0;
		q4 = 0;
		answer = 0;
		float value = UnityEngine.Random.value;
		do
		{
			q0 = UnityEngine.Random.Range(1, 10);
			q1 = UnityEngine.Random.Range(1, 10);
			q2 = UnityEngine.Random.Range(1, 10);
			q3 = UnityEngine.Random.Range(1, 10);
			q4 = UnityEngine.Random.Range(1, 10);
			isAdd = ((value < 0.5f) ? true : false);
			if (isAdd)
			{
				answer = q0 * q1 + q2 * q3 + q4;
			}
			else
			{
				answer = q0 * q1 + q2 * q3 - q4;
			}
		}
		while (answer < 0);
	}

	public void SetCautionMessage(string message)
	{
		cautionMessage = message;
	}

	public void SetChargeLimit(int limit)
	{
		chargeLimit = limit;
	}

	public void QuestionTextSet()
	{
		string text = q0.ToString();
		string text2 = q1.ToString();
		string text3 = q2.ToString();
		string text4 = q3.ToString();
		string text5 = q4.ToString();
		string text6 = text + " x " + text2 + " + " + text3 + " x " + text4;
		text6 = ((!isAdd) ? (text6 + " - " + text5) : (text6 + " + " + text5));
		m_QuestionText.SetText(text6 + " =");
	}

	private void TextSet()
	{
		m_TitleText.SetTextByKeyString("PROTECTION_TITLE", true, string.Empty);
		string text = string.Format(GameString.GetString("HARD_PROTECTION_QUESTION"), chargeLimit.ToString());
		m_Title2Text.SetText(text);
		m_IncorrectText.SetTextByKeyString("PROTECTION_INCORRECT", true, string.Empty);
		if (!string.IsNullOrEmpty(cautionMessage))
		{
			m_CautionText.SetText(cautionMessage);
		}
	}

	private void FirstTextActiveSet()
	{
		m_TitleText.gameObject.SetActive(true);
		m_Title2Text.gameObject.SetActive(true);
		m_QuestionText.gameObject.SetActive(true);
		m_IncorrectText.gameObject.SetActive(false);
		m_CorrectText.gameObject.SetActive(false);
		m_CautionText.gameObject.SetActive(true);
	}

	private void AnswerCheck()
	{
		if (m_InputAnswer.GetText() == answer.ToString())
		{
			Success();
		}
		else
		{
			Failure();
		}
	}

	private void Success()
	{
		m_HasSucceeded = true;
		if (!(m_NextPanel != null))
		{
			return;
		}
		switch (m_NextPanel.name)
		{
		case "DialogAddRuby":
			WebRequest.sInstance.UnlockPurchaseLimit(() =>
			{
				UIController.CloseDialog(base.name, () =>
				{
					m_NextPanel = null;
				});
			}, () =>
			{
			});
			break;
		default:
			UIController.CloseDialog(base.name);
			m_NextPanel = null;
			break;
		}
	}

	private void Failure()
	{
		m_IncorrectText.gameObject.SetActive(true);
		m_Title2Text.gameObject.SetActive(false);
		m_InputAnswer.Clear();
		CreateQuestion();
		QuestionTextSet();
		Native.TrackPageView("/InputParentalGateFailure");
		WebRequest.sInstance.sendLogData("[" + LogController.GenerateLogDataJson(7, 0, 0, "/InputParentalGateFailure", null) + "]");
	}

	public override bool IsMoneyEnable()
	{
		return false;
	}
}
