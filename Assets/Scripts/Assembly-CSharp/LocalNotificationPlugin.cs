using UnityEngine;

public class LocalNotificationPlugin : MonoBehaviour
{
	private static readonly string JAVACLASS = "jp.colopl.unity.LocalNotificationPlugin";

	public static void Register(int id, string title, string body, int afterSeconds)
	{
		if (afterSeconds > 0)
		{
			Native.RegisterNotification(id, title, body, afterSeconds);
		}
	}

	public static void CancelAll()
	{
		if (!FriendIslandController.In())
		{
			Native.CancelAllNotification();
		}
	}
}
