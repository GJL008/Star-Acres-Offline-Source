using System.Collections.Generic;
using UnityEngine;

public class ForceDispositionManager : MonoBehaviour
{
	private static ForceDispositionManager sInstance;

	private static ForceDispositionManager tmp;

	private SortedDictionary<string, int[]> disposition = new SortedDictionary<string, int[]>();

	public static bool IsEnded
	{
		get
		{
			return sInstance == null;
		}
	}

	public static void Quit()
	{
		if (sInstance != null)
		{
			sInstance._Quit();
		}
	}

	public void Awake()
	{
		if (FriendIslandController.In())
		{
			Object.Destroy(base.gameObject);
			sInstance = null;
			tmp = null;
		}
		else
		{
			tmp = this;
		}
	}

	public static void Init(bool quit)
	{
		if (tmp == null)
		{
			return;
		}
		if (quit)
		{
			Object.Destroy(tmp.gameObject);
			return;
		}
		sInstance = tmp;
		string[] array = new string[5] { "FIELD", "APIARY", "BAKERY", "COWPASTURE", "DAIRY" };
		int[][] array2 = new int[5][]
		{
			new int[13]
			{
				1, 12, 13, 42, 43, 10, 11, 40, 41, 70,
				71, 100, 101
			},
			new int[2] { 1, 258 },
			new int[2] { 1, 137 },
			new int[2] { 1, 19 },
			new int[2] { 1, 139 }
		};
		for (int i = 0; i < array.Length; i++)
		{
			sInstance.disposition.Add(array[i], array2[i]);
		}
	}

	public void Update()
	{
		if (PlayerController.IsMoveModeActived())
		{
			_Quit();
		}
	}

	public static void Apply()
	{
		if (sInstance == null)
		{
			return;
		}
		MapGridController[] mapGrid = MapController.m_MapGrid;
		List<string> list = new List<string>();
		Dictionary<int, int[]> dictionary = new Dictionary<int, int[]>();
		foreach (KeyValuePair<string, int[]> item2 in sInstance.disposition)
		{
			ItemListParam.InnerClass item;
			if (GameController.TryGetItemByName(item2.Key, out item))
			{
				dictionary[(int)item.ObjectName] = item2.Value;
			}
		}
		MapGridController[] array = mapGrid;
		foreach (MapGridController mapGridController in array)
		{
			int objectType = mapGridController.m_ObjectType;
			int[] value;
			if (objectType >= 0 && dictionary.TryGetValue(objectType, out value))
			{
				value[0]++;
			}
		}
		sInstance.disposition["FIELD"][0] -= 4;
		foreach (KeyValuePair<string, int[]> item3 in sInstance.disposition)
		{
			int[] value2 = item3.Value;
			if (value2.Length <= value2[0])
			{
				list.Add(item3.Key);
			}
		}
		foreach (string item4 in list)
		{
			sInstance.disposition.Remove(item4);
		}
		if (sInstance.disposition.Count == 0)
		{
			sInstance._Quit();
		}
	}

	public static bool IsForceDisposition(ObjectManager obj, out int mapid)
	{
		if (sInstance != null)
		{
			return sInstance._IsForceDisposition(obj, out mapid);
		}
		mapid = -1;
		return false;
	}

	private void OnDestroy()
	{
		sInstance = null;
	}

	private void _Quit()
	{
		Object.Destroy(base.gameObject);
	}

	private bool _IsForceDisposition(ObjectManager obj, out int mapid)
	{
		string key = obj.name;
		int[] value;
		if (!disposition.TryGetValue(key, out value))
		{
			mapid = -1;
			return false;
		}
		int num = value[0]++;
		mapid = value[num];
		if (value.Length <= num + 1)
		{
			disposition.Remove(key);
			if (disposition.Count == 0)
			{
				_Quit();
			}
		}
		return true;
	}
}
