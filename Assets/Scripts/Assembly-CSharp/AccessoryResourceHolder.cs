using System.Collections.Generic;
using UnityEngine;

public class AccessoryResourceHolder
{
	private static AccessoryResourceHolder sInstance;

	private Dictionary<string, GameObject> m_LoadedGameObject = new Dictionary<string, GameObject>();

	public static AccessoryResourceHolder I
	{
		get
		{
			if (sInstance == null)
			{
				sInstance = new AccessoryResourceHolder();
			}
			return sInstance;
		}
	}

	private AccessoryResourceHolder()
	{
	}

	public GameObject GetAccessoryResource(string name)
	{
		GameObject gameObject = null;
		if (m_LoadedGameObject.ContainsKey(name))
		{
			Debug.Log("@@@ Get " + name);
			gameObject = m_LoadedGameObject[name];
		}
		else
		{
			gameObject = Resources.Load<GameObject>(name);
			if (gameObject == null)
			{
				Debug.LogError(name + " prefab isn't found.");
			}
			else
			{
				Debug.Log("@@@@@@ -> " + name);
				m_LoadedGameObject.Add(name, gameObject);
			}
		}
		return gameObject;
	}
}
