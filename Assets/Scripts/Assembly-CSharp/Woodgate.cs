public class Woodgate : DecopartsManager
{
	protected override void OnChangePosition()
	{
		_SetObjectId();
	}

	protected override void OnChangeTurn()
	{
		_SetObjectId();
	}

	private void _SetObjectId()
	{
		int mapId = objManager.m_MapId;
		int num = 30;
		MapGridController[] mapGrid = MapController.m_MapGrid;
		int num2 = mapId;
		int num3 = mapId + 1;
		mapGrid[mapId].m_ObjectId = num2;
		mapGrid[mapId + num - 1].m_ObjectId = num3;
		mapGrid[mapId - 1].m_ObjectId = ((!objManager.TurnFlag) ? num2 : num3);
		mapGrid[mapId + num].m_ObjectId = ((!objManager.TurnFlag) ? num3 : num2);
	}
}
