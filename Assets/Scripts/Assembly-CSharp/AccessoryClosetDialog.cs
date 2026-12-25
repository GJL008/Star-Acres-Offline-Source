using System.Linq;

public class AccessoryClosetDialog : AccessoryDialogBase
{
	protected override void StartOpen()
	{
		base.StartOpen();
		m_CharacterName.text = m_GameCharacter.m_NName;
		m_UICharacterAccessory.SetAccessories(m_GameCharacterAccessory.GetAccessoryList(), false);
		foreach (Accessory accessory in m_GameCharacterAccessory.GetAccessoryList())
		{
			WearAccessoryInfo wearAccessoryInfo = AccessoryUtil.GetWearAccessoryInfo(accessory);
			if (wearAccessoryInfo != null && !m_CachedWearingWear.ContainsKey(wearAccessoryInfo.name))
			{
				m_CachedWearingWear.Add(wearAccessoryInfo.name, wearAccessoryInfo);
			}
		}
	}

	protected override void FinishClose()
	{
		base.FinishClose();
		UIController.sInstance.HideUINamePlate();
	}

	protected override void ReloadAssortment()
	{
	}

	protected override void LoadRegisteredWearAccessoryInfo()
	{
		m_RegisteredRecommendParts.Clear();
		m_RegisteredHeadParts.Clear();
		m_RegisteredFaceParts.Clear();
		m_RegisteredBodyParts.Clear();
	}

	public override void ButtonReleased(ButtonManager iButton)
	{
		base.ButtonReleased(iButton);
		if (iButton.name == "ChangeButton")
		{
			SetAccessoryToGameCharacter(m_CachedWearingWear.Values.ToList());
			UIController.CloseDialog(base.name);
		}
		else if (iButton.name == "CopyButton")
		{
			UIController.sInstance.OpenDialogAccessoryCopy(this);
			TouchController.m_TouchableFlag = true;
			base.gameObject.SetActive(false);
		}
		else if (iButton.name == "AnchorButton_Shop")
		{
			m_CachedWearingWear.Clear();
			UIController.CloseDialog(base.name);
			UIController.OpenDialogAccessoryShop(m_GameCharacter);
		}
	}

	public override bool IsMoneyEnable()
	{
		return true;
	}

	public override bool IsBackgroundEnable()
	{
		return false;
	}
}
