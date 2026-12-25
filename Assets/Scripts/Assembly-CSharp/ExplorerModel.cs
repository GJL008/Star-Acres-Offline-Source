using System;
using System.Collections.Generic;

[Serializable]
public class ExplorerModel
{
	[Serializable]
	public class ExploringInfo
	{
		public string item = string.Empty;

		public string time = string.Empty;

		public List<string> deliverables = new List<string>();

		public bool isExploring;
	}

	[Serializable]
	public class BrokenInfo
	{
		public bool hasExtended;

		public string extendStartTime = "0";
	}

	public ExploringInfo exploringInfo = new ExploringInfo();

	public BrokenInfo brokenInfo = new BrokenInfo();
}
