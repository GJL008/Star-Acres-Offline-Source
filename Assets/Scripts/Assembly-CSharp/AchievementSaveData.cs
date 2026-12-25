using System;
using System.Collections.Generic;

[Serializable]
public class AchievementSaveData
{
	[Serializable]
	public class AchievementRecord
	{
		public long c;

		public bool u;
	}

	public Dictionary<string, AchievementRecord> records = new Dictionary<string, AchievementRecord>();
}
