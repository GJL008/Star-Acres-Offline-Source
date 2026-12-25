using System.Collections.Generic;
using UnityEngine;

public class AssistArrow : MonoBehaviour
{
	private void Start()
	{
	}

	private void Update()
	{
	}

	public void ColorChange(bool canput)
	{
		List<Transform> list = new List<Transform>();
		List<Transform> list2 = new List<Transform>();
		Transform transform = null;
		if (canput)
		{
			foreach (Transform item5 in base.transform)
			{
				list.Add(item5);
			}
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i].gameObject.activeSelf)
				{
					transform = list[i].Find("Grid");
				}
			}
			if (transform != null)
			{
				list2.Add(transform);
				foreach (Transform item6 in transform)
				{
					list2.Add(item6);
				}
			}
			for (int j = 0; j < list2.Count; j++)
			{
				exSprite component = list2[j].GetComponent<exSprite>();
				if (component != null)
				{
					component.color = Color.white;
				}
			}
			return;
		}
		foreach (Transform item7 in base.transform)
		{
			list.Add(item7);
		}
		for (int k = 0; k < list.Count; k++)
		{
			if (list[k].gameObject.activeSelf)
			{
				transform = list[k].Find("Grid");
			}
		}
		if (transform != null)
		{
			list2.Add(transform);
			foreach (Transform item8 in transform)
			{
				list2.Add(item8);
			}
		}
		for (int l = 0; l < list2.Count; l++)
		{
			exSprite component2 = list2[l].GetComponent<exSprite>();
			if (component2 != null)
			{
				component2.color = Color.red;
			}
		}
	}
}
