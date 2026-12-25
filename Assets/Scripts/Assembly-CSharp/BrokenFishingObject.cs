using UnityEngine;

public class BrokenFishingObject : MonoBehaviour
{
	public void OnTap()
	{
		if (PlayerController.sInstance.m_Level < FishingController.sInstance.m_TutorialParam.UnlockLevel)
		{
			TouchController.sInstance.CreateFieldCaution(base.transform, string.Format(GameString.GetString("FIELDCAUTION0"), FishingController.sInstance.m_TutorialParam.UnlockLevel), Color.black, -1);
			return;
		}
		if (!MapController.sInstance.HasExtendedArea(0))
		{
			TouchController.sInstance.CreateFieldCaution(base.transform, GameString.GetString("HINT17"), Color.black, -1);
			Tutorial_LetsFishing.OnTapBrokenFishPoint();
			return;
		}
		ExtendBuildingObject component = base.transform.GetComponent<ExtendBuildingObject>();
		if (component != null)
		{
			Tutorial_LetsFishing.OnTapBrokenFishPoint();
			if (component.IsExtending())
			{
				Vector3 position = GameCamera.Get().WorldToScreenPoint(base.transform.position);
				Vector3 vector = UICamera.Get().ScreenToWorldPoint(position);
				Vector3 position2 = new Vector3(vector.x - 100f, vector.y - 20f, -50f);
				UIController.GrowMeterActiveOn(component, position2);
			}
			else
			{
				UIController.OpenFishingExtendDialog(component);
			}
		}
	}
}
