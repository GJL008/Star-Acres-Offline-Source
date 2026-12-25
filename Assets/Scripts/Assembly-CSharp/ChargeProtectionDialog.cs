using System;
using UnityEngine;

public class ChargeProtectionDialog : DialogBase
{
	public TextMeshHelper m_TitleText;

	public TextMeshHelper m_Title2Text;

	public TextMeshHelper m_CorrectText;

	public TextMeshHelper m_IncorrectText;

	public TextMeshHelper m_QuestionText;

	public Keyboard m_InputAnswer;

	private Keyboard m_CurrentKeyboard;

	private int q0;

	private int q1;

	private int q2;

	private int q3;

	private int answer;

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
		answer = 0;
		do
		{
			q0 = UnityEngine.Random.Range(1, 10);
			q1 = UnityEngine.Random.Range(1, 10);
			answer = q0 * q1;
		}
		while (answer < 0);
	}

	public void QuestionTextSet()
	{
		string text = q0.ToString();
		string text2 = q1.ToString();
		m_QuestionText.SetText(text + " x " + text2 + "=");
	}

	private void TextSet()
	{
		m_TitleText.SetTextByKeyString("PROTECTION_TITLE", true, string.Empty);
		m_Title2Text.SetTextByKeyString("PROTECTION_QUESTION", true, string.Empty);
		m_IncorrectText.SetTextByKeyString("PROTECTION_INCORRECT", true, string.Empty);
	}

	private void FirstTextActiveSet()
	{
		m_TitleText.gameObject.SetActive(true);
		m_Title2Text.gameObject.SetActive(true);
		m_QuestionText.gameObject.SetActive(true);
		m_IncorrectText.gameObject.SetActive(false);
		m_CorrectText.gameObject.SetActive(false);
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
		UIController.CloseDialog(base.name, () =>
		{
			if (m_NextPanel != null)
			{
				switch (m_NextPanel.name)
				{
				case "DialogAddRuby":
				{
					Native.TrackPageView("/InputParentalGateSccess/Ruby");
					if (!GameController.IsStartBoot())
					{
						WebRequest.sInstance.sendLogData("[" + LogController.GenerateLogDataJson(7, 0, 0, "/InputParentalGateSccess/Ruby", null) + "]");
					}
					AddRubyDialog dialog = UIController.GetDialog<AddRubyDialog>("DialogAddRuby");
					if (dialog != null)
					{
						dialog.gameObject.SetActive(true);
						dialog.PlayOpenAnimation("OpenDialog", dialog);
					}
					break;
				}
				case "DialogConfig":
					Native.TrackPageView("/InputParentalGateSccess/Config");
					if (!GameController.IsStartBoot())
					{
						WebRequest.sInstance.sendLogData("[" + LogController.GenerateLogDataJson(7, 0, 0, "/InputParentalGateSccess/Config", null) + "]");
					}
					UIController.OpenDialog("DialogConfig");
					break;
				case "DialogConnectMethodSelect":
					UIController.OpenDialog("DialogConnectMethodSelect");
					break;
				}
				m_NextPanel = null;
			}
		});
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
