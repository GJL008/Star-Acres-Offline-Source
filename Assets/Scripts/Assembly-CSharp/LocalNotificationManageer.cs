using System.Collections.Generic;
using UnityEngine;

public class LocalNotificationManageer : MonoBehaviour
{
	private const string GAME_TITLE = "GAME_TITLE";

	private const string FARM_COMPLETE = "LOCALNOTIFICATION_FARM_COMPLETE";

	private const string PRODUCT_COMPLETE = "LOCALNOTIFICATION_PRODUCT_COMPLETE";

	private const string BUILDING_COMPLETE = "LOCALNOTIFICATION_BUILDING_COMPLETE";

	private const string FACILITY_COMPLETE = "LOCALNOTIFICATION_FACILITY_COMPLETE";

	private const string STAR_METEORITE = "LOCALNOTIFICATION_STAR_METEORITE";

	private const string NOACCESS = "LOCALNOTIFICATION_NOACCESS";

	private const string ALLCOMPLETE = "LOCALNOTIFICATION_ALL_COMPLETE";

	private int m_FieldTime;

	private int m_AnimalTime;

	private int m_TreeTime;

	private int m_BuildingTime;

	private int m_FacilityTime;

	private int m_StarMeteoriteTime;

	private int m_NoAccessTime;

	private List<int> m_TimeList = new List<int>();

	private int NoAccessLocalNotificationDay = 3;

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void CreateNotificationFarm()
	{
		int num = 0;
		string text = GameString.GetString("GAME_TITLE");
		string text2 = GameString.GetString("LOCALNOTIFICATION_FARM_COMPLETE");
		int num2 = 0;
		foreach (Transform item in GameController.sInstance.m_FieldBox.transform)
		{
			FieldManager component = item.GetComponent<FieldManager>();
			if (component != null && component.GetRemainingTime() > 0 && num2 < component.GetRemainingTime())
			{
				num2 = component.GetRemainingTime();
			}
		}
		if (num2 > 0)
		{
			m_TimeList.Add(num2);
		}
	}

	private void CreateNotificationAnimal()
	{
		DomesticAnimalManager domesticAnimalManager = null;
		Transform[] array = new Transform[4]
		{
			GameController.sInstance.m_ChickenCoopBox.transform,
			GameController.sInstance.m_ApiaryBox.transform,
			GameController.sInstance.m_CowPastureBox.transform,
			GameController.sInstance.m_PigPenBox.transform
		};
		int num = 1;
		string text = GameString.GetString("GAME_TITLE");
		string empty = string.Empty;
		int num2 = 0;
		for (int i = 0; i < array.Length; i++)
		{
			foreach (Transform item in array[i])
			{
				DomesticAnimalManager component = item.GetComponent<DomesticAnimalManager>();
				if (component != null && component.GetRemainingTime() > 0 && num2 < component.GetRemainingTime())
				{
					num2 = component.GetRemainingTime();
					domesticAnimalManager = component;
				}
			}
		}
		if (num2 <= 0)
		{
			return;
		}
		if (domesticAnimalManager != null)
		{
			string text2 = domesticAnimalManager.name;
			switch (text2)
			{
			case "CHICKENCOOP":
				text2 = ItemList.EGG.ToString();
				break;
			case "APIARY":
				text2 = ItemList.HONEY.ToString();
				break;
			case "COWPASTURE":
				text2 = ItemList.MILK.ToString();
				break;
			case "PIGPEN":
				text2 = ItemList.PORK.ToString();
				break;
			}
			empty = string.Format(GameString.GetString("LOCALNOTIFICATION_PRODUCT_COMPLETE"), GameString.GetStringInSentence(text2, true, false));
		}
		m_TimeList.Add(num2);
	}

	private void CreateNotificationTree()
	{
		TreeManager treeManager = null;
		int num = 1;
		string text = GameString.GetString("GAME_TITLE");
		string empty = string.Empty;
		int num2 = 0;
		foreach (Transform item in GameController.sInstance.m_ValuableTreeBox.transform)
		{
			TreeManager component = item.GetComponent<TreeManager>();
			if (component != null && component.GetRemainingTime() > 0 && num2 < component.GetRemainingTime())
			{
				num2 = component.GetRemainingTime();
				treeManager = component;
			}
		}
		if (num2 <= 0)
		{
			return;
		}
		if (treeManager != null)
		{
			string text2 = treeManager.name;
			switch (text2)
			{
			case "BANANATREE":
				text2 = ItemList.BANANA.ToString();
				break;
			case "APPLETREE":
				text2 = ItemList.APPLE.ToString();
				break;
			case "CACAOTREE":
				text2 = ItemList.CACAO.ToString();
				break;
			case "COCONUTTREE":
				text2 = ItemList.COCONUT.ToString();
				break;
			case "PEARTREE":
				text2 = ItemList.PEAR.ToString();
				break;
			}
			empty = string.Format(GameString.GetString("LOCALNOTIFICATION_PRODUCT_COMPLETE"), GameString.GetStringInSentence(text2, true, false));
		}
		m_TreeTime = num2;
		m_TimeList.Add(num2);
	}

	private void CreateNotificationBuilding()
	{
		ProcessingFacilityManager processingFacilityManager = null;
		int num = 3;
		string text = GameString.GetString("GAME_TITLE");
		string empty = string.Empty;
		int num2 = 0;
		foreach (Transform facilityTransform in GameController.GetFacilityTransforms())
		{
			ProcessingFacilityManager component = facilityTransform.GetComponent<ProcessingFacilityManager>();
			if (component != null && component.GetBuildingRemainingTime() > 0 && num2 < component.GetBuildingRemainingTime())
			{
				num2 = component.GetBuildingRemainingTime();
				processingFacilityManager = component;
			}
		}
		if (num2 > 0)
		{
			if (processingFacilityManager != null)
			{
				empty = string.Format(GameString.GetString("LOCALNOTIFICATION_BUILDING_COMPLETE"), GameString.GetStringInSentence(processingFacilityManager.name, true, false));
			}
			m_TimeList.Add(num2);
		}
	}

	private void CreateNotificationFacility()
	{
		ProcessingFacilityManager processingFacilityManager = null;
		int num = 4;
		string text = GameString.GetString("GAME_TITLE");
		string empty = string.Empty;
		int num2 = 0;
		foreach (Transform facilityTransform in GameController.GetFacilityTransforms())
		{
			ProcessingFacilityManager component = facilityTransform.GetComponent<ProcessingFacilityManager>();
			if (component != null && component.GetRemainingTime() > 0 && num2 < component.GetRemainingTime())
			{
				num2 = component.GetRemainingTime();
				processingFacilityManager = component;
			}
		}
		if (num2 > 0)
		{
			if (processingFacilityManager != null)
			{
				empty = string.Format(GameString.GetString("LOCALNOTIFICATION_FACILITY_COMPLETE"), GameString.GetStringInSentence(processingFacilityManager.name, true, false));
			}
			m_TimeList.Add(num2);
		}
	}

	private void CreateNotificationNoAccess()
	{
		int id = 7;
		string title = GameString.GetString("GAME_TITLE");
		string body = GameString.GetString("LOCALNOTIFICATION_NOACCESS");
		int afterSeconds = NoAccessLocalNotificationDay * 24 * 60 * 60;
		LocalNotificationPlugin.Register(id, title, body, afterSeconds);
	}

	public void AllLocalNotificationSend()
	{
		if (!PrefsAccessor.GetUsePush() || FriendIslandController.In())
		{
			return;
		}
		m_TimeList = new List<int>();
		CreateNotificationFarm();
		CreateNotificationAnimal();
		CreateNotificationTree();
		CreateNotificationBuilding();
		CreateNotificationFacility();
		CreateNotificationNoAccess();
		int num = 0;
		for (int i = 0; i < m_TimeList.Count; i++)
		{
			if (m_TimeList[i] > num)
			{
				num = m_TimeList[i];
			}
		}
		int id = 7;
		string title = GameString.GetString("GAME_TITLE");
		string body = GameString.GetString("LOCALNOTIFICATION_ALL_COMPLETE");
		if (num > 0)
		{
			LocalNotificationPlugin.Register(id, title, body, num);
		}
	}
}
