using System;
using UnityEngine;

public class LogController : MonoBehaviour
{
	private const int log_send_count = 100;

	private const string logcomment = "SAVEDATALOG";

	public static LogController I;

	private int Count;

	private void Start()
	{
		I = this;
	}

	public static string GetUnixTime()
	{
		return DateTime.Now.ToUniversalTime().ToString();
	}

	public static string GenerateLogDataJson(int type, int param, int count, string detail, string actedAt)
	{
		int num = 0;
		if (!string.IsNullOrEmpty(actedAt))
		{
			num = (int)(DateTime.Parse(actedAt).ToUniversalTime() - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalSeconds;
		}
		return "{\"userId\":" + PlayerController.GetUserId() + ",\"type\":" + type + ", \"param\":" + param + ", \"count\":" + count + ", \"detail\":\"" + detail + "\", \"actedAt\":" + num + "}";
	}

	public void SendCoinLogData(int param, int count, string detail, string actedAt)
	{
		string text = detail;
		detail = text + "/AllGetCoin:" + PlayerController.GetAllGetMoney() + "/AllUseCoin:" + PlayerController.GetAllUseMoney();
		string text2 = "[" + GenerateLogDataJson(3, param, count, detail, actedAt) + "]";
		Debug.Log("SendLogCoin:" + text2);
		WebRequest.sInstance.sendLogData(text2);
	}
}
