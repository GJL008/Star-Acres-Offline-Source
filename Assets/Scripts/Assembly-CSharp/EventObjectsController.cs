public class EventObjectsController
{
	private static EventObjectsController m_Instance;

	public EventObjectsSaveModel m_SaveData = new EventObjectsSaveModel();

	public static EventObjectsController I
	{
		get
		{
			return GetInstance();
		}
	}

	private EventObjectsController()
	{
	}

	private static EventObjectsController GetInstance()
	{
		if (m_Instance == null)
		{
			m_Instance = new EventObjectsController();
		}
		return m_Instance;
	}

	public void EnableBoardAction()
	{
		GameController.sInstance.m_EventBoard.EnableAchieveAction();
	}

	public void DisableBoardAction()
	{
		GameController.sInstance.m_EventBoard.DisableAchieveAction();
	}

	public void ShowBalloon()
	{
		m_SaveData.isBalloonEnable = true;
	}

	public bool IsBalloonEnable()
	{
		return m_SaveData.isBalloonEnable;
	}

	public void HideBalloon()
	{
		m_SaveData.isBalloonEnable = false;
	}

	public void DisableBoardHand()
	{
		m_SaveData.IsBoardHandEnable = false;
	}

	public bool IsBoardHandEnable()
	{
		return m_SaveData.IsBoardHandEnable;
	}
}
