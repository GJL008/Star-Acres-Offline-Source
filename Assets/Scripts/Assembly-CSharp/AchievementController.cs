using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class AchievementController : MonoBehaviour
{
	public static AchievementController sInstance;

	private static AchievementSaveData m_SaveData = new AchievementSaveData();

	private static Dictionary<string, AchievementList.InnerClass> m_CSVDataList = new Dictionary<string, AchievementList.InnerClass>();

	private Queue<KeyValuePair<string, int>> m_WebRequestQueue = new Queue<KeyValuePair<string, int>>();

	private bool m_IsWebRequesting;

	[SerializeField]
	private AchievementList m_AchievementList;

	public Dictionary<string, AchievementList.InnerClass> CSVDataList
	{
		get
		{
			return m_CSVDataList;
		}
	}

	private void Awake()
	{
		sInstance = this;
		AchievementList.InnerClass[] param = m_AchievementList.Param;
		foreach (AchievementList.InnerClass innerClass in param)
		{
			if (!m_CSVDataList.ContainsKey(innerClass.AchievementName))
			{
				m_CSVDataList.Add(innerClass.AchievementName, innerClass);
			}
		}
	}

	private void Update()
	{
		if (m_WebRequestQueue != null && m_WebRequestQueue.Count != 0 && !m_IsWebRequesting)
		{
			DequeueWebRequest();
		}
	}

	public static AchievementSaveData GetSaveData()
	{
		return m_SaveData;
	}

	public static void SetSaveData(AchievementSaveData model)
	{
		m_SaveData = model;
		foreach (string key in m_CSVDataList.Keys)
		{
			if (!m_SaveData.records.ContainsKey(key))
			{
				AddNewRecord(key);
			}
		}
	}

	public void ResentUnlockAchievements()
	{
		if (!FriendIslandController.In() && Singleton<GameService>.I.IsAutoLoginEnable())
		{
			StartCoroutine(_ResentUnlockAchievements());
		}
	}

	private IEnumerator _ResentUnlockAchievements()
	{
		yield return new WaitForSeconds(1f);
		while (!Singleton<GameService>.I.IsUserAuthenticated())
		{
			Debug.Log("Wait authenticate...");
			yield return new WaitForSeconds(10f);
		}
		Debug.Log("Request unlock...");
		UnlockPermanentAchievements();
	}

	private void UnlockPermanentAchievements()
	{
		if (!FriendIslandController.In())
		{
			Overwrite("TOTAL_WORK_NYANKO", PlayerController.GetAllCatCount());
			Overwrite("EXTEND_SHOP_HOUSE", ShopLevelController.GetShopLevel());
			Overwrite("EXTEND_ISLAND_GROUND", ExtendFieldManager.m_ExtendedFieldIds.Count);
			Overwrite("EXTEND_CLIFF_TOP", ExtendFieldManager.GetExtendedCliffTop());
		}
	}

	public void CountUpFacility(string facilityName, int count)
	{
		CountUp(facilityName, count);
	}

	public void CountUpItem(ItemList itemKind, int count)
	{
		switch (itemKind)
		{
		case ItemList.WHEAT:
		case ItemList.CORN:
		case ItemList.ASTRAGALUS:
		case ItemList.CARROT:
		case ItemList.POTATO:
		case ItemList.TOMATO:
		case ItemList.STRAWBERRY:
		case ItemList.CABBAGE:
		case ItemList.RICE:
		case ItemList.ADZUKI:
		case ItemList.SOYBEAN:
			CountUp("FARM", count);
			break;
		case ItemList.BANANA:
		case ItemList.APPLE:
		case ItemList.CACAO:
		case ItemList.COCONUT:
		case ItemList.PEAR:
			CountUp("FRUIT", count);
			break;
		case ItemList.EGG:
		case ItemList.HONEY:
		case ItemList.MILK:
		case ItemList.PORK:
			CountUp("ANIMAL", count);
			break;
		}
		CountUp(itemKind.ToString(), count);
	}

	public void CountUp(string achievementName, int count = 1)
	{
		if (FriendIslandController.In())
		{
			return;
		}
		if (!m_SaveData.records.ContainsKey(achievementName))
		{
			AddNewRecord(achievementName);
		}
		m_SaveData.records[achievementName].c += count;
		if (IsSupporsUnlock(achievementName))
		{
			if (HasUnlocked(achievementName))
			{
				Debug.Log("CountUp. " + achievementName + " has already unlocked.");
			}
			else
			{
				ReportAchievement(achievementName, CalculateParcent(achievementName));
			}
		}
	}

	public void Overwrite(string achievementName, int count)
	{
		Debug.Log("Achievement::Overwrite " + achievementName + " +" + count);
		if (FriendIslandController.In())
		{
			return;
		}
		if (!m_SaveData.records.ContainsKey(achievementName))
		{
			AddNewRecord(achievementName);
		}
		if (count > m_SaveData.records[achievementName].c)
		{
			m_SaveData.records[achievementName].c = count;
		}
		if (IsSupporsUnlock(achievementName))
		{
			if (HasUnlocked(achievementName))
			{
				Debug.Log("Overwrite. " + achievementName + " has already unlocked.");
			}
			else
			{
				ReportAchievement(achievementName, CalculateParcent(achievementName));
			}
		}
	}

	private void DequeueWebRequest()
	{
		m_IsWebRequesting = true;
		KeyValuePair<string, int> keyValuePair = m_WebRequestQueue.Dequeue();
		string achievementName = keyValuePair.Key;
		int value = keyValuePair.Value;
		Debug.Log("Dequeue " + value + " " + achievementName + " fCount:" + Time.frameCount);
		if (m_SaveData.records[achievementName].u)
		{
			Debug.Log("Already sended request.");
			m_IsWebRequesting = false;
			return;
		}
		if (Application.internetReachability == NetworkReachability.NotReachable)
		{
			Debug.Log("InternetReachability : " + NetworkReachability.NotReachable);
			m_IsWebRequesting = false;
			return;
		}
		WebRequest.sInstance.DepositAchievemntReward(value, (DepositAchievementModel depositAchievementModel) =>
		{
			Debug.Log("WebRequest DepositAchievementReward. Success");
			m_SaveData.records[achievementName].u = true;
			GameController.sInstance.CheckPresentBox();
			m_IsWebRequesting = false;
		}, () =>
		{
			Debug.Log("WebRequest DepositAchievementReward. False");
			m_IsWebRequesting = false;
		});
	}

	public void OnReportAchievementIOS(string achievementID, float percent)
	{
		Debug.Log("AC::OnReportAchievementIOS(" + percent + "). Success. " + achievementID + " fCount:" + Time.frameCount);
		if (percent < 100f)
		{
			return;
		}
		int num = -1;
		string key = string.Empty;
		foreach (string key2 in m_CSVDataList.Keys)
		{
			if (m_CSVDataList[key2].AchievementID == achievementID)
			{
				num = m_CSVDataList[key2].ID;
				key = key2;
				break;
			}
		}
		if (num == -1)
		{
			Debug.Log("Not Found Index.");
		}
		else
		{
			m_WebRequestQueue.Enqueue(new KeyValuePair<string, int>(key, num));
		}
	}

	public void OnReportAchievement(string achievementID, int statusCode, int percent)
	{
		Debug.Log("AC::OnReportAchievement(" + percent + "). Success. " + achievementID + " fCount:" + Time.frameCount);
		if ((float)percent < 100f)
		{
			return;
		}
		if (Application.internetReachability == NetworkReachability.NotReachable)
		{
			Debug.Log("InternetReachability : " + NetworkReachability.NotReachable);
			return;
		}
		int num = -1;
		string key = string.Empty;
		foreach (string key2 in m_CSVDataList.Keys)
		{
			if (m_CSVDataList[key2].AchievementID == achievementID)
			{
				num = m_CSVDataList[key2].ID;
				key = key2;
				break;
			}
		}
		if (num != -1)
		{
			m_WebRequestQueue.Enqueue(new KeyValuePair<string, int>(key, num));
		}
	}

	private bool IsSupporsUnlock(string achievementName)
	{
		if (m_CSVDataList.ContainsKey(achievementName))
		{
			return m_CSVDataList[achievementName].IsSupportsUnlock;
		}
		return false;
	}

	private bool HasUnlocked(string achievementName)
	{
		if (!m_SaveData.records.ContainsKey(achievementName))
		{
			AddNewRecord(achievementName);
		}
		return m_SaveData.records[achievementName].u;
	}

	private static void AddNewRecord(string achievementName)
	{
		AchievementSaveData.AchievementRecord achievementRecord = new AchievementSaveData.AchievementRecord();
		achievementRecord.c = 0L;
		achievementRecord.u = false;
		m_SaveData.records.Add(achievementName, achievementRecord);
	}

	private void ReportAchievement(string achievementName, float percent)
	{
		Singleton<GameService>.I.ReportAchievement(m_CSVDataList[achievementName].AchievementID, Mathf.FloorToInt(percent));
	}

	private float CalculateParcent(string achievementName)
	{
		if (m_SaveData.records[achievementName].c == 0L)
		{
			return 0f;
		}
		AchievementList.InnerClass innerClass = m_CSVDataList[achievementName];
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(achievementName);
		stringBuilder.Append(" " + m_SaveData.records[achievementName].c);
		stringBuilder.Append("/" + innerClass.Count);
		stringBuilder.Append("(" + (float)m_SaveData.records[achievementName].c / (float)innerClass.Count * 100f + "%)");
		return Mathf.Clamp((float)m_SaveData.records[achievementName].c / (float)innerClass.Count * 100f, 0f, 100f);
	}
}
