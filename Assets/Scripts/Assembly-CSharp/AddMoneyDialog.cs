public class AddMoneyDialog : DialogBase
{
	private const int m_MoneyButtonCount = 6;

	public TextMeshHelper[] m_CoinCountText = new TextMeshHelper[6];

	public TextMeshHelper[] m_RubyCountText = new TextMeshHelper[6];

	public TextMeshHelper m_TitleText;

	private int[] m_CoinCount = new int[6] { 10000, 51000, 105000, 220000, 580000, 1000000 };

	private int[] m_RubyCount = new int[6] { 10, 50, 100, 200, 500, 800 };

	private bool m_IsFocusing;

	protected override void StartOpen()
	{
		CountTextSet();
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

	protected override void Update()
	{
		base.Update();
		if (!m_IsFocusing && Singleton<DialogManager>.I.ForefrontPanel.name == "DialogAddMoney")
		{
			m_IsFocusing = true;
			OnResume();
		}
		if (Singleton<DialogManager>.I.ForefrontPanel == null || Singleton<DialogManager>.I.ForefrontPanel.name == null || Singleton<DialogManager>.I.ForefrontPanel.name != "DialogAddMoney")
		{
			m_IsFocusing = false;
		}
	}

	private void OnResume()
	{
	}

	public void ButtonPressed(ButtonManager iButton)
	{
	}

	public override void ButtonReleased(ButtonManager iButton)
	{
		switch (iButton.name)
		{
		case "CloseButton":
			UIController.CloseDialog(base.name);
			break;
		case "Button_money01":
			Native.TrackPageView("/CoinShop/item01");
			WebRequest.sInstance.sendLogData("[" + LogController.GenerateLogDataJson(7, 0, 0, "/CoinShop/item01", null) + "]");
			UIController.OpenUseRubyDialog(m_RubyCount[0], null, "BuyCoin", m_CoinCount[0]);
			break;
		case "Button_money02":
			Native.TrackPageView("/CoinShop/item02");
			WebRequest.sInstance.sendLogData("[" + LogController.GenerateLogDataJson(7, 0, 0, "/CoinShop/item02", null) + "]");
			UIController.OpenUseRubyDialog(m_RubyCount[1], null, "BuyCoin", m_CoinCount[1]);
			break;
		case "Button_money03":
			Native.TrackPageView("/CoinShop/item03");
			WebRequest.sInstance.sendLogData("[" + LogController.GenerateLogDataJson(7, 0, 0, "/CoinShop/item03", null) + "]");
			UIController.OpenUseRubyDialog(m_RubyCount[2], null, "BuyCoin", m_CoinCount[2]);
			break;
		case "Button_money04":
			Native.TrackPageView("/CoinShop/item04");
			WebRequest.sInstance.sendLogData("[" + LogController.GenerateLogDataJson(7, 0, 0, "/CoinShop/item04", null) + "]");
			UIController.OpenUseRubyDialog(m_RubyCount[3], null, "BuyCoin", m_CoinCount[3]);
			break;
		case "Button_money05":
			Native.TrackPageView("/CoinShop/item05");
			WebRequest.sInstance.sendLogData("[" + LogController.GenerateLogDataJson(7, 0, 0, "/CoinShop/item05", null) + "]");
			UIController.OpenUseRubyDialog(m_RubyCount[4], null, "BuyCoin", m_CoinCount[4]);
			break;
		case "Button_money06":
			Native.TrackPageView("/CoinShop/item06");
			WebRequest.sInstance.sendLogData("[" + LogController.GenerateLogDataJson(7, 0, 0, "/CoinShop/item06", null) + "]");
			UIController.OpenUseRubyDialog(m_RubyCount[5], null, "BuyCoin", m_CoinCount[5]);
			break;
		}
	}

	public void CountTextSet()
	{
		for (int i = 0; i < 6; i++)
		{
			m_CoinCountText[i].SetText(m_CoinCount[i].ToString());
			m_RubyCountText[i].SetText(m_RubyCount[i].ToString());
		}
		m_TitleText.SetTextByKeyString("COINSHOP", true, string.Empty);
	}

	public override bool IsMoneyEnable()
	{
		return false;
	}
}
