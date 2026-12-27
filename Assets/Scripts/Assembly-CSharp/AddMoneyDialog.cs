public class AddMoneyDialog : DialogBase
{
	private const int m_MoneyButtonCount = 6;

	public TextMeshHelper[] m_CoinCountText = new TextMeshHelper[6];

	public TextMeshHelper[] m_RubyCountText = new TextMeshHelper[6];

	public TextMeshHelper m_TitleText;

	private int[] m_CoinCount = new int[6] { 10000, 51000, 105000, 220000, 580000, 1000000 };

	private int[] m_RubyCount = new int[6] { 10, 50, 100, 200, 500, 800 };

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

	public override void ButtonReleased(ButtonManager iButton)
	{
		if (iButton.name == "CloseButton")
		{
			UIController.CloseDialog(base.name);
			return;
		}
		for (int i = 0; i < m_RubyCount.Length; i++)
		{
			if (iButton.name == "Button_money0" + (i + 1))
			{
				UIController.OpenUseRubyDialog(m_RubyCount[i], null, "BuyCoin", m_CoinCount[i]);
				return;
			}
		}
	}

	// The restored font sits lower than the original on Android.
	private static void AlignLabel(TextMeshHelper label, float y)
	{
		var t = label.transform;
		t.localPosition = new UnityEngine.Vector3(t.localPosition.x, y, t.localPosition.z);
	}

	public void CountTextSet()
	{
		for (int i = 0; i < 6; i++)
		{
			AlignLabel(m_CoinCountText[i], -59f);
			AlignLabel(m_RubyCountText[i], 10f);
			m_CoinCountText[i].SetText(m_CoinCount[i].ToString());
			m_RubyCountText[i].SetText(m_RubyCount[i].ToString());
		}
		AlignLabel(m_TitleText, 12f);
		m_TitleText.SetTextByKeyString("COINSHOP", true, string.Empty);
	}

	public override bool IsMoneyEnable()
	{
		return false;
	}
}
