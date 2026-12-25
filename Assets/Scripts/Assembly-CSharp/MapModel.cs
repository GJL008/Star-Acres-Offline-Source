using System;
using System.Collections.Generic;

[Serializable]
public class MapModel
{
	public MapGridController[] grid = new MapGridController[0];

	public List<int> extend_area = new List<int>();

	public List<string> extend_time = new List<string>();

	public string extend_bridge_time = "0";

	public string extend_staircase_time = "0";

	public MapGridsSaveData grid2 = new MapGridsSaveData();
}
