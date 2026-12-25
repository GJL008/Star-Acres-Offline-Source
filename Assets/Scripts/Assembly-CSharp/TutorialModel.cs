using System;
using System.Collections.Generic;

[Serializable]
public class TutorialModel
{
	[Serializable]
	public class Progress
	{
		public string name = string.Empty;

		public int subState = -1;
	}

	public Dictionary<string, Progress> progress = new Dictionary<string, Progress>();

	public bool catByeBye;

	public bool orderShopOpened;
}
