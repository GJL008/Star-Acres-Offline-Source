using UnityEngine;

public class TutorialSaveManager
{
	private static TutorialModel saveData = new TutorialModel();

	public static TutorialModel GetSaveData()
	{
		if (FriendIslandController.In())
		{
			return null;
		}
		return saveData;
	}

	public static void SetSaveData(TutorialModel saveData_)
	{
		if (!FriendIslandController.In())
		{
			saveData = saveData_;
		}
	}

	public static void SetCatByebye()
	{
		if (!FriendIslandController.In())
		{
			saveData.catByeBye = true;
		}
	}

	public static bool GetCatByebye()
	{
		string key = "Tutorial_CatByebye";
		if (PlayerPrefs.HasKey(key))
		{
			saveData.catByeBye = PlayerPrefs.GetInt(key, 0) != 0;
			PlayerPrefs.DeleteKey(key);
		}
		return saveData.catByeBye;
	}

	public static void SetShopOpenData()
	{
		if (!FriendIslandController.In())
		{
			saveData.orderShopOpened = true;
		}
	}

	public static bool GetShopOpenData()
	{
		string key = "ShopOpenData" + Property.SaveVersion();
		if (PlayerPrefs.HasKey(key))
		{
			saveData.orderShopOpened = PlayerPrefs.GetInt(key, 0) != 1;
			PlayerPrefs.DeleteKey(key);
		}
		return saveData.orderShopOpened;
	}

	public static string GetCurrentTutorialName(string key)
	{
		_LoadProgressFromPlayerPrefs(key);
		TutorialModel.Progress value;
		if (!saveData.progress.TryGetValue(key, out value))
		{
			return null;
		}
		return value.name;
	}

	public static void SetCurrentTutorialName(string key, string name)
	{
		if (!FriendIslandController.In())
		{
			TutorialModel.Progress value;
			if (!saveData.progress.TryGetValue(key, out value))
			{
				value = new TutorialModel.Progress();
				value.subState = -1;
				saveData.progress.Add(key, value);
			}
			value.name = name;
		}
	}

	private static void _LoadProgressFromPlayerPrefs(string key)
	{
		string key2 = _GetCurrentTutorialNameKey(key);
		if (PlayerPrefs.HasKey(key2))
		{
			string name = PlayerPrefs.GetString(key2);
			PlayerPrefs.DeleteKey(key2);
			string key3 = _GetCurrentTutorialSubStateKey(key);
			int subState = -1;
			if (PlayerPrefs.HasKey(key3))
			{
				subState = PlayerPrefs.GetInt(key3);
				PlayerPrefs.DeleteKey(key3);
			}
			TutorialModel.Progress progress = new TutorialModel.Progress();
			progress.name = name;
			progress.subState = subState;
			saveData.progress.Add(key, progress);
		}
	}

	public static int GetCurrentTutorialSubState(string key)
	{
		_LoadProgressFromPlayerPrefs(key);
		TutorialModel.Progress value;
		if (!saveData.progress.TryGetValue(key, out value))
		{
			return -1;
		}
		return value.subState;
	}

	public static void SetCurrentTutorialSubState(string key, int subState)
	{
		if (!FriendIslandController.In())
		{
			TutorialModel.Progress value;
			if (!saveData.progress.TryGetValue(key, out value))
			{
				value = new TutorialModel.Progress();
				value.name = null;
				saveData.progress.Add(key, value);
			}
			value.subState = subState;
		}
	}

	private static string _GetCurrentTutorialNameKey(string key)
	{
		return "CurrentTutorial_" + key + Property.SaveVersion();
	}

	private static string _GetCurrentTutorialSubStateKey(string name)
	{
		return "TutorialSubState_" + name + "_" + Property.SaveVersion();
	}
}
