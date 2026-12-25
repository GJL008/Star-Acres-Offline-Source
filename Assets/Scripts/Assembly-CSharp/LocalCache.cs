public class LocalCache<T> where T : BaseModel<T>, new()
{
	private string m_apiUrl;

	private T m_CacheModel;

	public LocalCache(string api)
	{
		m_apiUrl = api;
	}

	public void get(LocalCacheOneCallback<T> callback = null)
	{
		if (m_CacheModel != null)
		{
			T m = m_CacheModel.Clone<T>();
			if (callback != null)
			{
				callback(m);
			}
		}
		else
		{
			getServer(callback);
		}
	}

	public T GetClone()
	{
		if (m_CacheModel == null)
		{
			return (T)null;
		}
		return m_CacheModel.Clone<T>();
	}

	private void getServer(LocalCacheOneCallback<T> callback = null)
	{
		Debug.Log("LocalCacheRequest:" + m_apiUrl);
		Singleton<HTTPRequest2>.I.RequestAPI_New(m_apiUrl, (T result) =>
		{
			m_CacheModel = result;
			T m = m_CacheModel.Clone<T>();
			callback(m);
		});
	}

	public void Update(T model)
	{
		m_CacheModel = model.Clone<T>();
	}

	public void Clear()
	{
		m_CacheModel = (T)null;
	}
}
