using System.IO;
using UnityEngine;

public class IslandViewer : MonoBehaviour
{
	private string userId = string.Empty;

	private int shopShow = 1;

	private GameObject shop;

	private void Awake()
	{
		Object.DontDestroyOnLoad(base.gameObject);
	}

	private void OnGUI()
	{
		float num = (float)Screen.height / 320f;
		GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(num, num, 1f));
		GUILayout.BeginHorizontal();
		userId = GUILayout.TextArea(userId, GUILayout.Width(80f), GUILayout.Height(24f));
		if (GUILayout.Button("Go"))
		{
			int result;
			if (int.TryParse(userId, out result))
			{
				FriendIslandController.MoveIsland(userId, null);
			}
			else
			{
				userId = userId.Trim();
				PlayerPrefs.SetString("savedata", userId);
				PlayerPrefs.SetString("savedata_backup", userId);
				userId = string.Empty;
				FriendIslandController.BackToHome();
			}
		}
		if (GUI.Button(new Rect((float)Screen.width - 240f, (float)Screen.height - 32f, 240f, 32f), "Chache Clear"))
		{
			Caching.ClearCache();
			string imageCacheDir = getImageCacheDir();
			if (Directory.Exists(imageCacheDir))
			{
				Directory.Delete(imageCacheDir, true);
			}
		}
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		string[] array = new string[2] { "店の表示", "店の非表示" };
		if (GUILayout.Button(array[shopShow]))
		{
			shopShow ^= 1;
			if (shop == null)
			{
				shop = GameObject.Find("Game/CATHOUSE");
			}
			shop.SetActive(shopShow != 0);
		}
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		if (!FriendIslandController.In())
		{
			GUILayout.TextArea("データの取得/ロードに失敗したか、初期状態です");
		}
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		string text = "木と岩の削除";
		if (GUILayout.Button(text))
		{
			Transform transform = GameObject.Find("Game").transform.Find("TreeBox");
			foreach (Transform item in transform)
			{
				ObstacleTreeManager component = item.GetComponent<ObstacleTreeManager>();
				component.DestroyReserve();
				component.SetChopAction();
				component.SetFallsDownAction(true);
			}
			Transform transform3 = GameObject.Find("Game").transform.Find("RockBox");
			foreach (Transform item2 in transform3)
			{
				RockManager component2 = item2.GetComponent<RockManager>();
				component2.DestroyReserve();
				component2.CreateParticle();
				component2.DestroyStart();
			}
		}
		GUILayout.EndHorizontal();
	}

	private static string getImageCacheDir()
	{
		return Application.temporaryCachePath;
	}
}
