using System;
using System.Collections.Generic;

[Serializable]
public class MapGridsSaveData
{
	public List<int> mapIdAndExtended = new List<int>();

	public List<int> tilemapIdAndExtended = new List<int>();

	public List<int> type = new List<int>();

	public List<int> tiletype = new List<int>();
}
