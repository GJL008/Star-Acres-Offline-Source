using UnityEngine;

public class BrokenFisheryBoat : MonoBehaviour
{
	public void OnTap()
	{
		if (!FishingController.sInstance.m_BrokenFishingPoint.HasExtended())
		{
			TouchController.sInstance.CreateFieldCaution(base.transform, GameString.GetString("HINT17"), Color.black, -1);
			return;
		}
		if (FishingController.GetLevel() < FisherySettings.FISHERY_UNLOCK_FISHING_LEVEL)
		{
			TouchController.sInstance.CreateFieldCaution(base.transform, string.Format(GameString.GetString("FIELDCAUTION5"), FisherySettings.FISHERY_UNLOCK_FISHING_LEVEL), Color.black, -1);
			return;
		}
		if (!TutorialController.IsTutorialEnd("LetsFishery"))
		{
			Tutorial_LetsFishery.OnTapBrokenFisheryHarbor();
		}
		ExtendBuildingObject component = base.transform.GetComponent<ExtendBuildingObject>();
		if (component != null)
		{
			if (component.IsExtending())
			{
				Vector3 position = GameCamera.Get().WorldToScreenPoint(base.transform.position);
				Vector3 vector = UICamera.Get().ScreenToWorldPoint(position);
				Vector3 position2 = new Vector3(vector.x - 100f, vector.y - 20f, -50f);
				UIController.GrowMeterActiveOn(component, position2);
			}
			else
			{
				UIController.OpenFisheryExtendDialog(component);
			}
		}
	}
}
