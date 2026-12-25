using UnityEngine;

public class ChristmasFenceRibbon : DecoPartConnect
{
	[SerializeField]
	private GameObject Fence_R;

	[SerializeField]
	private GameObject Fence_L;

	[SerializeField]
	private GameObject Ribbon_R;

	[SerializeField]
	private GameObject Ribbon_L;

	public override void ConnectAction()
	{
		ObjectManager component = GetComponent<ObjectManager>();
		int objectType = component.m_ObjectType;
		int mapId = component.m_MapId;
		bool flag = false;
		bool flag2 = false;
		if (!IsBottomLeftCorner(mapId) && MapController.m_MapGrid[mapId - 30].m_ObjectType == objectType)
		{
			flag = true;
		}
		if (MapController.m_MapGrid[mapId + 1].m_ObjectType == objectType)
		{
			flag2 = true;
		}
		if (Fence_R.activeSelf || flag)
		{
			Ribbon_L.SetActive(false);
			Ribbon_R.SetActive(true);
		}
		if (Fence_L.activeSelf || flag2)
		{
			Ribbon_L.SetActive(true);
			Ribbon_R.SetActive(false);
		}
		if (Fence_R.activeSelf && Fence_L.activeSelf && flag && flag2)
		{
			Ribbon_L.SetActive(true);
			Ribbon_R.SetActive(false);
		}
		if (!Fence_R.activeSelf && !Fence_L.activeSelf && !flag && !flag2)
		{
			Ribbon_L.SetActive(true);
			Ribbon_R.SetActive(false);
		}
	}

	public bool IsBottomLeftCorner(int mapId)
	{
		return mapId < 30;
	}
}
