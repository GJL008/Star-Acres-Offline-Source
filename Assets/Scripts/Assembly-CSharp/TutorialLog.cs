using System;
using UnityEngine;

public class TutorialLog : MonoBehaviour
{
	[Serializable]
	private struct DATA
	{
		public string name;

		public int param;

		public string date;

		public DATA(string name, int param, string date)
		{
			this.name = name;
			this.param = param;
			this.date = date;
		}
	}

	private static bool _IsTutorialEnabled(string name)
	{
		return name != "WaitAkindoShopOpen" && name != "WaitShopOpen";
	}

	public static void StartTutorial(string name)
	{
		if (_IsTutorialEnabled(name))
		{
			DATA data = new DATA(name, 0, LogController.GetUnixTime());
			_SendData(data);
		}
	}

	public static void EndTutorial(string name)
	{
		if (_IsTutorialEnabled(name))
		{
			DATA data = new DATA(name, 1, LogController.GetUnixTime());
			_SendData(data);
		}
	}

	private static void _SendData(DATA data)
	{
		string logData = "[" + LogController.GenerateLogDataJson(6, data.param, 0, data.name, null) + "]";
		WebRequest.sInstance.sendLogData(logData);
	}
}
