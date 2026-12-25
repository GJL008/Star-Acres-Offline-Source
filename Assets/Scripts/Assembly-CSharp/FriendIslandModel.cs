using System;
using System.Collections.Generic;

[Serializable]
public class FriendIslandModel
{
	[Serializable]
	public class IslandBoxInfo
	{
		public int type;
	}

	[Serializable]
	public class IslandInfo
	{
		public int index;

		public int page;
	}

	public Dictionary<string, IslandInfo> islandInfoTable = new Dictionary<string, IslandInfo>();

	public IslandBoxInfo[] islandBoxList = new IslandBoxInfo[0];

	public int maxPages;

	public bool hasRegisterFinished;
}
