using System.Collections.Generic;
using UnityEngine;

public class GachaMuk_FlyBalloon : MonoBehaviour
{
	[SerializeField]
	private List<GameObject> m_balloons;

	public void Show(bool isShow)
	{
		foreach (GameObject balloon in m_balloons)
		{
			if (balloon != null)
			{
				balloon.SetActive(isShow);
			}
		}
	}

	public void SetPos(Vector3 pos)
	{
		foreach (GameObject balloon in m_balloons)
		{
			if (balloon != null)
			{
				balloon.transform.position = new Vector3(pos.x, pos.y, balloon.transform.position.z);
			}
		}
	}

	public void SetLR(bool isFlip)
	{
		foreach (GameObject balloon in m_balloons)
		{
			if (balloon != null)
			{
				balloon.transform.localRotation = Quaternion.Euler(0f, (!isFlip) ? 0f : 180f, 0f);
			}
		}
	}
}
