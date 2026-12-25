using System.Collections.Generic;
using UnityEngine;

public class EventBalloon : MonoBehaviour
{
	[SerializeField]
	private Transform m_ShopLevelOffset;

	[SerializeField]
	private GameObject m_Balloon;

	[SerializeField]
	private GameObject m_Images;

	[SerializeField]
	private GameObject m_Collider;

	[SerializeField]
	private List<Vector3> m_ShopLevelOffsets;

	private Vector3 defaultPosition = Vector3.zero;

	private Vector3 defaultScale = Vector3.one;

	private void Update()
	{
		if (!FriendIslandController.In() && EventController.IS_EVENT_BALLOON_ENABLE && (EventController.IsFlowerPointEventBoardEnable() || EventController.IsExplorerPointEventBoardEnable()) && EventObjectsController.I.IsBalloonEnable())
		{
			EnabledAll();
		}
		else
		{
			DisableAll();
		}
	}

	public void TapAction()
	{
		EventObjectsController.I.HideBalloon();
		EventObjectsController.I.DisableBoardAction();
		ExplorerPointEventSaveModel saveData = ExplorerPointEventController.I.m_SaveData;
		Debug.Log("@@@ Key : " + saveData.key + " Point : " + saveData.point + " Count : " + saveData.count);
		EventNewsDialog dialog = UIController.GetDialog<EventNewsDialog>("DialogEventNews");
		WebRequest.sInstance.setExplorerPointEventParameters(dialog, saveData.key, saveData.point, saveData.count, (ExplorerPointEventRecvModel result) =>
		{
			dialog.EnableLoadWebPage();
			Debug.Log("Success Request");
		}, () =>
		{
			Debug.Log("Failed Request");
		});
		UIController.sInstance.OpenEventNewsDialog(EventController.EXPLORER_POINT_EVENT.url);
	}

	private void EnabledAll()
	{
		m_Balloon.SetActive(true);
		m_Images.SetActive(true);
		m_Collider.SetActive(true);
		if (ShopLevelController.GetDummyShopLevel() != -1)
		{
			m_ShopLevelOffset.localPosition = m_ShopLevelOffsets[ShopLevelController.GetDummyShopLevel()];
		}
	}

	private void DisableAll()
	{
		m_Balloon.SetActive(false);
		m_Images.SetActive(false);
		m_Collider.SetActive(false);
	}
}
