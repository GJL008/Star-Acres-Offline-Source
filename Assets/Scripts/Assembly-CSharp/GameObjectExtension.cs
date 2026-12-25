using UnityEngine;

public static class GameObjectExtension
{
	public static T GetComponentInParents<T>(this GameObject go) where T : Component
	{
		if (go == null)
		{
			return (T)null;
		}
		T component = go.GetComponent<T>();
		if (component == null)
		{
			Transform parent = go.transform.parent;
			while (parent != null && component == null)
			{
				component = parent.gameObject.GetComponent<T>();
				parent = parent.parent;
			}
		}
		return component;
	}

	public static void SetPosition(this GameObject go, Vector3 pos)
	{
		go.transform.position = pos;
	}

	public static void SetlocalPosition(this GameObject go, Vector3 pos)
	{
		go.transform.localPosition = pos;
	}

	public static void SetlocalOneScale(this GameObject go)
	{
		go.transform.localScale = Vector3.one;
	}

	public static void SetParent(this GameObject go, Transform parent)
	{
		go.transform.parent = parent;
	}

	public static Vector3 GetlocalPosition(this GameObject go)
	{
		return go.transform.localPosition;
	}
}
