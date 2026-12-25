using System.Collections.Generic;

public class ExplorerPointEventController
{
	private const int SILVER_POINT = 1;

	private const int GOLD_POINT = 2;

	private const int DIAMOND_POINT = 10;

	private static ExplorerPointEventController m_Instance;

	public ExplorerPointEventSaveModel m_SaveData = new ExplorerPointEventSaveModel();

	public static ExplorerPointEventController I
	{
		get
		{
			return GetInstance();
		}
	}

	private ExplorerPointEventController()
	{
	}

	private static ExplorerPointEventController GetInstance()
	{
		if (m_Instance == null)
		{
			m_Instance = new ExplorerPointEventController();
		}
		return m_Instance;
	}

	public bool IsNewEvent(string key)
	{
		if (string.IsNullOrEmpty(key))
		{
			return false;
		}
		return m_SaveData.key != key;
	}

	public void Initialize(string key)
	{
		m_SaveData.key = key;
		m_SaveData.count = 0;
		m_SaveData.point = 0;
		m_SaveData.presentNum = 0;
		EventObjectsController.I.EnableBoardAction();
		EventObjectsController.I.ShowBalloon();
	}

	public void AddPoint(string key, int point)
	{
		if (!string.IsNullOrEmpty(key))
		{
			m_SaveData.count++;
			m_SaveData.point += point;
		}
	}

	public bool IsReachToAchievement(int point)
	{
		int point2 = m_SaveData.point;
		int num = m_SaveData.point - point;
		int[] targets = EventController.EXPLORER_POINT_EVENT.targets;
		for (int i = 0; i < targets.Length; i++)
		{
			if (num < targets[i] && targets[i] <= point2)
			{
				return true;
			}
		}
		return false;
	}

	public int ChangeToPoint(Dictionary<ItemList, int> ores)
	{
		int num = 0;
		foreach (KeyValuePair<ItemList, int> ore in ores)
		{
			switch (ore.Key)
			{
			case ItemList.EXPLORERSILVER:
				num += 1 * ore.Value;
				break;
			case ItemList.EXPLORERGOLD:
				num += 2 * ore.Value;
				break;
			case ItemList.EXPLORERDIAMOND:
				num += 10 * ore.Value;
				break;
			}
		}
		return num;
	}
}
