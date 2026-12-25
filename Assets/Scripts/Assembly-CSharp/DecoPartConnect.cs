using UnityEngine;

public class DecoPartConnect : MonoBehaviour
{
	public GameObject m_LeftPart;

	public GameObject m_RightPart;

	public ObjectManager objManager;

	private void Awake()
	{
		objManager = GetComponent<ObjectManager>();
	}

	public void CheckConnect(DecoPartConnect movingConnect)
	{
		if (objManager == null)
		{
			return;
		}
		int objectType = objManager.m_ObjectType;
		int num = -1;
		int num2 = objManager.EdgeLength();
		Vector2Int coordinateByMapId = MapController.GetCoordinateByMapId(objManager.m_MapId);
		Vector2Int[] array = new Vector2Int[2]
		{
			new Vector2Int(-1, 0) * num2,
			new Vector2Int(0, 1) * num2
		};
		int num3 = 0;
		for (int i = 0; i < 2; i++)
		{
			Vector2Int vector2Int = coordinateByMapId + array[i];
			if (MapController.Inside(vector2Int))
			{
				int mapId = MapController.GetMapId(vector2Int);
				MapGridController grid = MapController.GetGrid(vector2Int);
				if ((grid != null && grid.m_ObjectType == objectType) || (!(movingConnect == null) && !(movingConnect.objManager == null) && movingConnect.objManager.m_MapId == mapId && movingConnect.objManager.m_ObjectType == objectType))
				{
					num3 |= 1 << (i & 0x1F);
				}
			}
		}
		m_LeftPart.SetActive((num3 & 1) != 0);
		m_RightPart.SetActive((num3 & 2) != 0);
		ConnectAction();
	}

	public virtual void ConnectAction()
	{
	}
}
