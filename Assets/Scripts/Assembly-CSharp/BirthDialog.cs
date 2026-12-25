using UnityEngine;

public class BirthDialog : DialogBase
{
	public Keyboard m_BirthYear;

	public Keyboard m_BirthMonth;

	public TextMeshHelper m_OKText;

	public TextMeshHelper m_BirthTitle;

	public TextMeshHelper m_BirthSubTitle;

	public TextMeshHelper m_FailureText;

	public TextMeshHelper m_YearText;

	public TextMeshHelper m_MonthText;

	public GameObject m_YearObject;

	public GameObject m_MonthObject;

	private Vector3[] m_YearObjectPosition = new Vector3[2]
	{
		new Vector3(-140f, -50f, -1f),
		new Vector3(100f, -50f, -1f)
	};

	private Vector3[] m_MonthObjectPosition = new Vector3[2]
	{
		new Vector3(100f, -50f, -1f),
		new Vector3(-180f, -50f, -1f)
	};

	protected override void StartOpen()
	{
		m_BirthYear.Clear();
		m_BirthMonth.Clear();
		TextSet();
		StartUISet();
	}

	public override void ButtonReleased(ButtonManager iButton)
	{
		Debug.Log("RELEASED BUTTON : " + iButton.name);
		switch (iButton.name)
		{
		case "CloseButton":
			UIController.CloseDialog(base.name);
			break;
		case "InputYear":
			m_BirthYear.Open((Keyboard.RESULT result, string text) =>
			{
				if (result != Keyboard.RESULT.SUCCESS)
				{
				}
			});
			break;
		case "InputMonth":
			m_BirthMonth.Open((Keyboard.RESULT result, string text) =>
			{
				if (result != Keyboard.RESULT.SUCCESS)
				{
				}
			});
			break;
		case "OKButton":
			SetBirthday();
			break;
		}
	}

	private bool isValidYear(int year)
	{
		return 1900 <= year && year <= 2030;
	}

	private bool isValidMonth(int month)
	{
		return 1 <= month && month <= 12;
	}

	private void SetBirthday()
	{
		int result = 0;
		int result2 = 0;
		if (!int.TryParse(m_BirthYear.GetText(), out result) || !int.TryParse(m_BirthMonth.GetText(), out result2))
		{
			InputFailure();
			return;
		}
		if (!isValidYear(result) || !isValidMonth(result2))
		{
			InputFailure();
			return;
		}
		WebRequest.sInstance.UpdateUserAge(result, result2, (UserAgeUpdateBirthdayModel model) =>
		{
			UIController.CloseDialog(base.name);
			UIController.OpenOkDialogStartCoroutine(null, GameString.GetString("PURCHASE_AGE_AUTH_OK_BODY"), null, GetComponent<DialogBase>());
			Native.TrackPageView("/InputBirthSccess");
		}, () =>
		{
			UIController.OpenNetworkErrorDialog();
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

	private void TextSet()
	{
		m_BirthTitle.SetTextByKeyString("PROTECTION_TITLE", true, string.Empty);
		m_BirthSubTitle.SetTextByKeyString("PURCHASE_AGE_AUTH_BODY", true, string.Empty);
		m_FailureText.SetTextByKeyString("TUTORIAL_AGE_ERROR", true, string.Empty);
		m_YearText.SetTextByKeyString("TUTORIAL_AGE_YEAR", true, string.Empty);
		m_MonthText.SetTextByKeyString("TUTORIAL_AGE_MONTH", true, string.Empty);
		m_OKText.SetTextByKeyString("OPTION_BTN_OK", true, string.Empty);
	}

	private void StartUISet()
	{
		m_FailureText.gameObject.SetActive(false);
		if (Property.LanguageIndex == Property.LANGUAGES.JP)
		{
			m_YearObject.transform.localPosition = m_YearObjectPosition[0];
			m_MonthObject.transform.localPosition = m_MonthObjectPosition[0];
		}
		else if (Property.LanguageIndex == Property.LANGUAGES.EN)
		{
			m_YearObject.transform.localPosition = m_YearObjectPosition[1];
			m_MonthObject.transform.localPosition = m_MonthObjectPosition[1];
		}
	}

	private void InputFailure()
	{
		m_FailureText.gameObject.SetActive(true);
		m_BirthYear.Clear();
		m_BirthMonth.Clear();
		Native.TrackPageView("/InputBirthFailure");
		WebRequest.sInstance.sendLogData("[" + LogController.GenerateLogDataJson(7, 0, 0, "/InputBirthFailure", null) + "]");
	}

	public override bool IsMoneyEnable()
	{
		return false;
	}
}
