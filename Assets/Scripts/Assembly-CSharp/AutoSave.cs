using UnityEngine;

public class AutoSave : MonoBehaviour
{
	private static AutoSave sInstance;

	[SerializeField]
	private float interval = 3f;

	private float time;

	private void Awake()
	{
		sInstance = this;
	}

	private void Update()
	{
		if (!SaveDataManager.GetLoadFinishFlag() || FriendIslandController.In() || BootController.startGameBlocked) return;
		time += Time.unscaledDeltaTime;
		if (time < interval || TouchController.GetMovingModeFlag() || ObjectManager.m_MovingObject != null) return;
		time = 0f;
		try { GameController.SaveAll(); }
		catch (System.Exception e) { UnityEngine.Debug.LogException(e); }
	}

	public static void SaveWhenNextFrame()
	{
		if (sInstance != null)
		{
			sInstance.time = sInstance.interval;
		}
	}
}
