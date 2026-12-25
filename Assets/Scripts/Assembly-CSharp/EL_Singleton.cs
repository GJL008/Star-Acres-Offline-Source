using UnityEngine;

public abstract class EL_Singleton<T> : MonoBehaviour where T : EL_Singleton<T>
{
	private static T sInstance;

	public static T GetInstance()
	{
		return sInstance;
	}

	protected abstract void Initialize();

	private void Awake()
	{
		if (sInstance != null && sInstance != (T)this)
		{
			Object.Destroy(base.gameObject);
			return;
		}
		Initialize();
		Object.DontDestroyOnLoad(base.gameObject);
		sInstance = (T)this;
	}
}
