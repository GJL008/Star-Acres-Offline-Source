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

	private float pending = -1f;

    // Batch a swipe over several fields into a single write. Immediate saves
    // requested by purchases and cooking take precedence.
    public static void AfterAction()
    {
        if (sInstance == null || !SaveDataManager.LoadFinishFlag) return;
        if (sInstance.pending < 0f) sInstance.pending = 1.25f;
    }

    private void Update()
    {
		if (!SaveDataManager.GetLoadFinishFlag() || FriendIslandController.In() || BootController.startGameBlocked) return;
		time += Time.unscaledDeltaTime;
		if (pending > 0f) pending = Mathf.Max(0f, pending - Time.unscaledDeltaTime);
        if (time < interval && pending != 0f) return;
        if (TouchController.GetMovingModeFlag() || ObjectManager.m_MovingObject != null) return;
        pending = -1f;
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
