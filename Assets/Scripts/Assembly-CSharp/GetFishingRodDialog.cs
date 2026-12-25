public class GetFishingRodDialog : DialogBase
{
	public override void ButtonReleased(ButtonManager iButton)
	{
		switch (iButton.name)
		{
		case "CloseButton":
			UIController.CloseDialog(base.transform.name, "CloseGetFishingRodDialog");
			break;
		}
	}

	protected override void StartOpen()
	{
		UIController.sInstance.ShowClackerParticle(base.transform);
		EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.RodGet);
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
		ShopDialog.sInstance.OpenEquipSpeechDialog();
	}

	protected override void Close()
	{
	}

	protected override void FinishClose()
	{
		UIController.sInstance.HideClackerParticle();
		base.gameObject.SetActive(false);
	}

	public void SetUp(ItemList item)
	{
		Debug.LogError("SetUp");
		base.transform.Find("Item").GetComponent<ItemIconSprite>().SetSprite(item);
		base.transform.Find("Name").GetComponent<TextMeshHelper>().SetTextByKeyString(item.ToString(), true, string.Empty);
	}

	public override bool IsMoneyEnable()
	{
		return false;
	}
}
