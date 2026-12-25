using System;
using System.Collections.Generic;

[Serializable]
public class RockStarModel
{
	[Serializable]
	public class RockStarData
	{
		public int id;

		public int mapId;

		public bool isBroken;

		public bool isPresent;

		public int itemId;

		public int itemCount;
	}

	public int rock_star_unique_id = 1;

	public List<RockStarData> rock_star_list = new List<RockStarData>();
}
