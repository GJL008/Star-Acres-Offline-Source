using System.Collections.Generic;
using UnityEngine;

public class PrefabSingleton : MonoBehaviour
{
	[SerializeField]
	private GameObject prefab;

	private static Dictionary<GameObject, GameObject> alreadyInstantiate = new Dictionary<GameObject, GameObject>();

	private GameObject _Create()
	{
		GameObject gameObject = Object.Instantiate(prefab);
		gameObject.name = gameObject.name.Replace("(Clone)", string.Empty);
		return gameObject;
	}

	private void Awake()
	{
		GameObject value;
		if (!alreadyInstantiate.TryGetValue(prefab, out value))
		{
			alreadyInstantiate.Add(prefab, _Create());
		}
		else if (value == null)
		{
			alreadyInstantiate[prefab] = _Create();
		}
		Object.Destroy(base.gameObject);
	}
}
