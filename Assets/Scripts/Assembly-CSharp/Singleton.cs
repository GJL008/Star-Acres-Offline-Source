using UnityEngine;

public abstract class Singleton<T> : MonoBehaviour where T : Singleton<T>
{
	private static T m_Instance;

	public static T I
	{
		get
		{
			return GetInstance();
		}
	}

	public static T GetInstance()
	{
		if (m_Instance == null)
		{
			m_Instance = (T)Object.FindObjectOfType(typeof(T));
		}
		return m_Instance;
	}

	protected abstract void Initialize();

	private void Awake()
	{
		if (m_Instance != null && m_Instance != (T)this)
		{
			Object.Destroy(base.gameObject);
			return;
		}
		Initialize();
		m_Instance = (T)this;
	}
}
