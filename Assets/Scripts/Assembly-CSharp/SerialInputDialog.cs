public class SerialInputDialog : DialogBase
{
	private const int CAMPAIGN_ADVANCED_REGISTRATION = 1;

	public TextMeshHelper m_SerialTitle;

	public TextMeshHelper m_InputSubTitle;

	public TextMeshHelper m_FailureText;

	public TextMeshHelper m_InputText;

	public TextMeshHelper m_InstructionsText;

	public Keyboard m_InputButton;

	private Keyboard m_CurrentKeyboard;

	public override void ButtonReleased(ButtonManager iButton)
	{
		switch (iButton.name)
		{
		case "CloseButton":
			UIController.CloseDialog(base.name);
			break;
		case "OkButton":
			InputCheck();
			break;
		case "InputButton":
			m_CurrentKeyboard = m_InputButton.GetComponent<Keyboard>();
			m_CurrentKeyboard.Open((Keyboard.RESULT result, string text) =>
			{
				if (result == Keyboard.RESULT.SUCCESS)
				{
				}
				m_CurrentKeyboard = null;
			});
			break;
		}
	}

	protected override void StartOpen()
	{
		SetText();
		m_InputButton.Clear();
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

	private void SetText()
	{
		m_SerialTitle.SetTextByKeyString("INPUT_SERIAL_TITLE", true, string.Empty);
		m_InputSubTitle.SetTextByKeyString("INPUT_SERIAL_SUBTITLE", true, string.Empty);
		m_InputText.SetTextByKeyString("INPUT", true, string.Empty);
		m_InstructionsText.SetTextByKeyString("INPUT_SERIAL_ATTENTION", true, string.Empty);
	}

	private void InputCheck()
	{
		WebRequest.sInstance.InputSerialCode(1, m_InputButton.GetText(), () =>
		{
		}, () =>
		{
		});
	}

	private void InputSccess()
	{
	}

	public override bool IsMoneyEnable()
	{
		return false;
	}
}
