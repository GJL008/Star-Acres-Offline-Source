using System;
using System.Collections.Generic;

[Serializable]
public class FishingModel
{
	[Serializable]
	public class RodInfo
	{
		public bool isBuy;

		public int count;

		public string time = string.Empty;

		public bool hasTapped;
	}

	[Serializable]
	public class BrokenInfo
	{
		public bool hasExtended;

		public string extendStartTime = "0";
	}

	[Serializable]
	public class FishRecord
	{
		public int count;

		public float size;

		public int achieve1_state;

		public int achieve2_state;

		public int achieve3_state;

		public bool isNew;

		public FishRecord Copy()
		{
			FishRecord fishRecord = new FishRecord();
			fishRecord.count = count;
			fishRecord.size = size;
			fishRecord.achieve1_state = achieve1_state;
			fishRecord.achieve2_state = achieve2_state;
			fishRecord.achieve3_state = achieve3_state;
			fishRecord.isNew = isNew;
			return fishRecord;
		}
	}

	[Serializable]
	public class Event
	{
		public int number = 1;

		public float length;

		public int count;

		public int getPresentNum;

		public bool finishTutorialCameraMove;

		public bool finishTutorialTouch;
	}

	public Dictionary<string, RodInfo> rod = new Dictionary<string, RodInfo>();

	public int level = 1;

	public int exp;

	public string useRod = string.Empty;

	public BrokenInfo brokenInfo = new BrokenInfo();

	public long rareFishLastTime;

	public Event fishevent = new Event();

	public Dictionary<string, FishRecord> record = new Dictionary<string, FishRecord>();
}
