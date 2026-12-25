using UnityEngine;

public class BrokenExplorerCave : MonoBehaviour
{
	public void OnTap()
	{
		Tutorial_LetsExplorer.OnTapBrokenExplorerCave();
		if (PlayerController.sInstance.m_Level < GameController.sInstance.m_ItemList.Param[1243].UnLockLevel)
		{
			TouchController.sInstance.CreateFieldCaution(base.transform, string.Format(GameString.GetString("FIELDCAUTION0"), GameController.sInstance.m_ItemList.Param[1243].UnLockLevel), Color.black, -1);
			return;
		}
		if (!MapController.sInstance.m_BrokenBridge.HasOpenedBridge())
		{
			TouchController.sInstance.CreateFieldCaution(base.transform, GameString.GetString("HINT17"), Color.black, -1);
			return;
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
				UIController.OpenExplorerExtendDialog(component);
			}
		}
	}
}
