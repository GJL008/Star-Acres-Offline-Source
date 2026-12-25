using System;
using System.Collections.Generic;

[Serializable]
public class FisheryModel
{
	[Serializable]
	public class FishingInfo
	{
		public string boat = string.Empty;

		public string route = string.Empty;

		public bool isFishing;

		public string startTime = string.Empty;

		public int richLevel;
	}

	[Serializable]
	public class BrokenInfo
	{
		public bool hasExtended;

		public string extendStartTime = "0";
	}

	[Serializable]
	public class BoatInfo
	{
		public bool isBuy;

		public int count;

		public string time = "0";
	}

	[Serializable]
	public class RouteInfo
	{
		public bool hasTapped;
	}

	public FishingInfo fishingInfo = new FishingInfo();

	public BrokenInfo brokenInfo = new BrokenInfo();

	public Dictionary<string, BoatInfo> boat = new Dictionary<string, BoatInfo>();

	public Dictionary<string, RouteInfo> route = new Dictionary<string, RouteInfo>();
}
