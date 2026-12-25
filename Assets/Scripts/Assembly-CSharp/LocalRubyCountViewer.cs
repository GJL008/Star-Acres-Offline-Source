using System.Collections.Generic;
using UnityEngine;

public class LocalRubyCountViewer : MonoBehaviour
{
	private bool openDetail;

	private Vector2 scroll = Vector2.zero;

	private LocalRubyCounter.Histroy history;

	private static int delayFrame = 10;

	public static void Reload()
	{
		delayFrame = 10;
	}

	private void OnGUI()
	{
		float num = (float)Screen.height / 320f;
		GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(num, num, 1f));
		Rect position = new Rect(166.666f, 0f, 200f, 20f);
		if (--delayFrame == 0)
		{
			history = LocalRubyCounter.GetLocalRubyHistory();
		}
		if (!openDetail)
		{
			if (GUI.Button(position, "Ruby History " + ((history == null) ? (-1) : history.totalRubyCount)))
			{
				openDetail = true;
			}
			return;
		}
		if (GUI.Button(position, "Close"))
		{
			openDetail = false;
			return;
		}
		float num2 = Camera.main.pixelWidth / Camera.main.pixelHeight;
		float num3 = 10f;
		Rect screenRect = new Rect(num3, 30f, 320f * num2 - num3 - num3, 270f);
		Rect position2 = new Rect(screenRect.x - 10f, screenRect.y - 10f, screenRect.width + 20f, screenRect.height + 20f);
		GUI.Box(position2, string.Empty);
		GUI.Box(position2, string.Empty);
		GUILayout.BeginArea(screenRect);
		scroll = GUILayout.BeginScrollView(scroll, GUILayout.Width(screenRect.width), GUILayout.Height(screenRect.height));
		foreach (KeyValuePair<LocalRubyCounter.HistoryType, List<LocalRubyCounter.HistoryElement>> history in history.histories)
		{
			GUILayout.BeginHorizontal();
			GUILayout.Label(history.Key.ToString());
			GUILayout.EndHorizontal();
			foreach (LocalRubyCounter.HistoryElement item in history.Value)
			{
				GUILayout.BeginHorizontal();
				int useRuby = item.useRuby;
				int count = item.count;
				GUILayout.Label(string.Format("{0,8} = {1,4} x {2,3} : {3,-30}", useRuby * count, useRuby, count, item.text));
				GUILayout.EndHorizontal();
			}
			GUILayout.BeginHorizontal();
			GUILayout.Space(20f);
			GUILayout.EndHorizontal();
		}
		GUILayout.EndScrollView();
		GUILayout.EndArea();
	}
}
