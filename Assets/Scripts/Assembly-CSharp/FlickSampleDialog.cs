using UnityEngine;

public class FlickSampleDialog : DialogBase
{
	[SerializeField]
	private float m_SlideLimit = -3000f;

	[SerializeField]
	private TextMeshHelper m_PageIndexText;

	protected override void Update()
	{
		base.Update();
		m_PageIndexText.text = GetPageIndex() + "/" + m_Flick.m_MaxPageNum;
	}

	protected override void StartOpen()
	{
		SetLimit(m_SlideLimit);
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
		UpdateReverb();
		OverLimitCheck();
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
		case "LeftButton":
			PrevPage();
			break;
		case "RightButton":
			NextPage();
			break;
		}
	}

	public override bool IsMoneyEnable()
	{
		return false;
	}
}
