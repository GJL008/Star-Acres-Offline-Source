using System;
using DynamicAtlas;
using UnityEngine;

public class ResourceManagerSetter : MonoBehaviour
{
	public bool RequestLoad(string path, int version, ResourceLoader.PRIORITY priority, Action<ResourceHolder> oncomplete, Action<bool> onfailed)
	{
		Action<ResourceHolder> oncomplete2 = (ResourceHolder holder) =>
		{
			if (oncomplete != null)
			{
				oncomplete(holder);
			}
		};
		Action<bool> onfailed2 = (bool b) =>
		{
			if (onfailed != null)
			{
				onfailed(b);
			}
		};
		if (ResourceLoader.PRIORITY.LOW < priority)
		{
			return false;
		}
		return Singleton<ResourceManager>.GetInstance().RequestLoad(path, oncomplete2, onfailed2, version, priority, true);
	}

	public bool SetPriority(string key, ResourceLoader.PRIORITY priority)
	{
		if (ResourceLoader.PRIORITY.LOW < priority)
		{
			Debug.LogError("Invalid priority. " + key);
			return false;
		}
		return Singleton<ResourceManager>.GetInstance().SetPriority(key, priority);
	}

	private void Awake()
	{
		ResourceManagerHandler.GetInstance().m_RequestLoad = RequestLoad;
		ResourceManagerHandler.GetInstance().m_SetPriority = SetPriority;
	}
}
