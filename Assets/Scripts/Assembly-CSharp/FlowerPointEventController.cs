public class FlowerPointEventController
{
	private const int NORMAL_POINT = 1;

	private const int HIGH_NORMAL_POINT = 3;

	private const int RARE_POINT = 6;

	private static FlowerPointEventController m_Instance;

	public FlowerPointEventSaveModel m_SaveData = new FlowerPointEventSaveModel();

	public static FlowerPointEventController I
	{
		get
		{
			return GetInstance();
		}
	}

	private FlowerPointEventController()
	{
	}

	private static FlowerPointEventController GetInstance()
	{
		if (m_Instance == null)
		{
			m_Instance = new FlowerPointEventController();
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

	public void AddFlowerPoint(string key, ItemList flower)
	{
		if (!string.IsNullOrEmpty(key))
		{
			m_SaveData.count++;
			m_SaveData.point += ChangeToPoint(flower);
		}
	}

	public bool IsReachToAchievement(ItemList flower)
	{
		int point = m_SaveData.point;
		int num = m_SaveData.point - ChangeToPoint(flower);
		int[] targets = EventController.FLOWER_POINT_EVENT.targets;
		for (int i = 0; i < targets.Length; i++)
		{
			if (num < targets[i] && targets[i] <= point)
			{
				return true;
			}
		}
		return false;
	}

	private int ChangeToPoint(ItemList flower)
	{
		if (FlowerBedSettingsUtil.I.FlowerList.Contains(flower))
		{
			switch (FlowerBedSettings.FLOWER_MATERIAL[flower].Rank)
			{
			case FlowerBedSettingsBase.RANK.NORMAL:
				return 1;
			case FlowerBedSettingsBase.RANK.HIGH_NORMAL:
				return 3;
			case FlowerBedSettingsBase.RANK.RARE:
				return 6;
			default:
				return 0;
			}
		}
		return 0;
	}
}
