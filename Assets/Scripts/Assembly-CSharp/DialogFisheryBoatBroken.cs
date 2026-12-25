using UnityEngine;

public class DialogFisheryBoatBroken : DialogBase
{
	[SerializeField]
	private exSprite m_BoatIcon;

	[SerializeField]
	private TextMeshHelper m_Price;

	[SerializeField]
	private SoundManager.SE m_OpenSE;

	[SerializeField]
	private exAtlas m_Atlas;

	private ItemList m_BoatItem = ItemList.NONE;

	protected override void StartOpen()
	{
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
		m_BoatItem = ItemList.NONE;
		base.gameObject.SetActive(false);
	}

	public override void ButtonReleased(ButtonManager iButton)
	{
		switch (iButton.name)
		{
		case "CloseButton":
			UIController.CloseDialog(base.name);
			if (!TutorialController.IsTutorialEnd("RepairFishery"))
			{
				Tutorial_RepairFishery.OnCloseDialog();
			}
			break;
		}
	}

	public void SetUp()
	{
		ItemList usingBoat = FisheryController.sInstance.m_UsingBoat;
		if (usingBoat != ItemList.NONE)
		{
			Transform transform = base.transform.Find("Info");
			FisheryBoatParam.Param usingBoatParamByName = FisheryController.sInstance.GetUsingBoatParamByName();
			ItemIconSprite component = base.transform.Find("BoatSprite").GetComponent<ItemIconSprite>();
			component.SetImage(usingBoat.ToString() + "_BROKEN");
			component.SetColor(new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue));
			ItemIconSprite component2 = base.transform.Find("Hint/Sprite").GetComponent<ItemIconSprite>();
			component2.SetSprite(usingBoat);
			component2.SetColor(new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue));
		}
	}

	private void SetTimer(ItemList item)
	{
		Transform transform = base.transform.Find("Info");
		FisheryBoatParam.Param usingBoatParamByName = FisheryController.sInstance.GetUsingBoatParamByName();
		string text = UIUtility.ConvertTime(usingBoatParamByName.RepairTime, true);
		TextMeshHelper component = transform.Find("Time/CounterFont").GetComponent<TextMeshHelper>();
		component.SetText(text);
	}

	public SoundManager.SE GetSE()
	{
		return m_OpenSE;
	}

	public override bool IsMoneyEnable()
	{
		return false;
	}
}
