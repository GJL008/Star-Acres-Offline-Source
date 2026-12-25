using UnityEngine;

public class DecoPartConnectManager : MonoBehaviour
{
	private int beforeMapId = -2;

	private DecoPartConnect _GetMovingObject()
	{
		if (TouchController.sInstance == null || !TouchController.GetMovingModeFlag())
		{
			return null;
		}
		GameObject movingObject = TouchController.sInstance.GetMovingObject();
		if (movingObject == null)
		{
			return null;
		}
		return movingObject.GetComponent<DecoPartConnect>();
	}

	private void Update()
	{
		DecoPartConnect decoPartConnect = _GetMovingObject();
		if (decoPartConnect == null)
		{
			if (beforeMapId != -1)
			{
				AllDecoPartCheck();
			}
			beforeMapId = -1;
			return;
		}
		int mapId = decoPartConnect.objManager.m_MapId;
		if (mapId != beforeMapId)
		{
			beforeMapId = mapId;
			AllDecoPartCheck();
		}
	}

	public void AllDecoPartCheck()
	{
		DecoPartConnect movingConnect = _GetMovingObject();
		foreach (Transform item in base.transform)
		{
			DecoPartConnect component = item.GetComponent<DecoPartConnect>();
			if (!(component == null))
			{
				component.CheckConnect(movingConnect);
			}
		}
	}
}
