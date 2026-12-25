using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FishingCircle : MonoBehaviour
{
	[Serializable]
	private class FishDifficult
	{
		public float[] Radius = new float[3] { 0.5f, 1f, 2f };
	}

	public static FishingCircle sInstance;

	public List<GameObject> m_EnterList;

	public bool m_IsFighting;

	public Vector3 m_WinningPoint;

	public Vector3 m_LosingPoint;

	public Vector3 m_LosingPointNext;

	public Vector3 m_LosingBasePoint_A;

	public Vector3 m_LosingBasePoint_B;

	public float m_PointSwitchTimer;

	public float m_StartWeight = 0.5f;

	public float m_LatestWeight;

	public float m_NextWeight;

	public bool m_PlayingResultEffect;

	public GameObject m_TargetFish;

	public Pier pier;

	[SerializeField]
	private float radiusAspect = 0.5f;

	private float[] radius = new float[3] { 0.5f, 1f, 2f };

	[SerializeField]
	private FishDifficult[] difficults;

	private void Awake()
	{
		sInstance = this;
	}

	private void Start()
	{
		m_IsFighting = false;
		base.transform.parent.position = Vector3.Lerp(m_LosingPoint, m_WinningPoint, m_StartWeight);
		m_NextWeight = m_StartWeight;
	}

	private void Update()
	{
	}

	private void OnTriggerEnter(Collider hitObj)
	{
		if (hitObj.GetComponent<Fish>() != null)
		{
			m_EnterList.Add(hitObj.gameObject);
		}
	}

	private void OnTriggerExit(Collider hitObj)
	{
		if (hitObj.GetComponent<Fish>() != null && sInstance.m_EnterList.Contains(hitObj.gameObject))
		{
			m_EnterList.Remove(hitObj.gameObject);
		}
		m_EnterList.RemoveAll((GameObject fish) => fish == null);
	}

	public bool TapUI()
	{
		if (m_TargetFish == null)
		{
			m_EnterList.RemoveAll((GameObject fish) => fish == null);
			if (m_EnterList.Count > 0)
			{
				m_TargetFish = m_EnterList[0];
				Vector3 position = pier.transform.Find("FishBox").position;
				float distanceToFish = GetDistanceToFish(position + m_TargetFish.transform.localPosition);
				foreach (GameObject enter in m_EnterList)
				{
					if (distanceToFish > GetDistanceToFish(position + enter.transform.localPosition))
					{
						m_TargetFish = enter;
					}
				}
				pier.SetTargetFish(m_TargetFish);
			}
		}
		return m_TargetFish != null;
	}

	public void SwitchLosePoint()
	{
		m_PointSwitchTimer += Time.deltaTime / 10f;
		m_LosingPoint = Vector3.Lerp(m_LosingPoint, m_LosingPointNext, m_PointSwitchTimer);
	}

	private IEnumerator SwitchLosePointCoroutine()
	{
		while (m_TargetFish != null)
		{
			yield return new WaitForSeconds(UnityEngine.Random.Range(0.5f, 3f));
			m_LosingPointNext = Vector3.Lerp(m_LosingBasePoint_A, m_LosingBasePoint_B, UnityEngine.Random.value / 2f);
			m_PointSwitchTimer = 0f;
		}
	}

	public void CheckFightResult()
	{
		if (!m_PlayingResultEffect)
		{
			m_PlayingResultEffect = true;
			Vector3 position = pier.transform.Find("FishBox").position;
			int pointByFishDistance = GetPointByFishDistance(GetDistanceToFish(m_TargetFish.transform.localPosition + position));
			float num = 0.1f;
			Debug.Log("point:" + (float)pointByFishDistance);
			num = ((pointByFishDistance != 0) ? (num * (float)pointByFishDistance) : (-0.2f));
			m_NextWeight += num;
			HitResult(pointByFishDistance);
		}
	}

	public void SetFishDifficult(int difficult)
	{
		FishDifficult fishDifficult = difficults[difficult];
		radius = fishDifficult.Radius;
	}

	public float GetDistanceToFish(Vector3 fishPosition)
	{
		Vector2 vector = fishPosition - base.transform.position;
		Vector2 vector2 = GetComponent<Collider>().bounds.size;
		vector.y *= radiusAspect;
		return vector.magnitude;
	}

	public int GetPointByFishDistance(float distance)
	{
		return radius.Length - radius.LowerBound(distance, Comparer<float>.Default);
	}

	private void HitResult(int point)
	{
		TouchController touchController = TouchController.sInstance;
		Transform parent = base.transform.parent;
		object text;
		switch (point)
		{
		case 0:
			text = "Bad...";
			break;
		case 1:
			text = "Good";
			break;
		case 2:
			text = "Great!";
			break;
		default:
			text = "Excellent!!!";
			break;
		}
		Color color;
		switch (point)
		{
		case 0:
			color = Color.blue;
			break;
		case 1:
			color = Color.red;
			break;
		case 2:
			color = Color.yellow;
			break;
		default:
			color = Color.magenta;
			break;
		}
		touchController.CreateFieldCaution(parent, (string)text, color, -1, base.transform.parent.position + new Vector3(0f, 3f, 0f));
		GameObject gameObject = null;
		foreach (Transform item in base.transform.parent)
		{
			switch (item.name)
			{
			case "Point":
			{
				item.position = m_TargetFish.transform.position + new Vector3(0f, 0f, -1f);
				item.gameObject.SetActive(true);
				exSprite component = item.GetComponent<exSprite>();
				Color color2;
				switch (point)
				{
				case 0:
					color2 = Color.blue;
					break;
				case 1:
					color2 = Color.red;
					break;
				case 2:
					color2 = Color.yellow;
					break;
				default:
					color2 = Color.magenta;
					break;
				}
				component.color = color2;
				break;
			}
			}
		}
		iTween.MoveTo(base.transform.parent.gameObject, iTween.Hash("position", Vector3.Lerp(m_LosingPoint, m_WinningPoint, m_NextWeight), "time", 1f, "easetype", "easeOutCubic", "oncomplete", "ClearCheck", "oncompletetarget", base.gameObject));
		m_PlayingResultEffect = false;
	}

	private IEnumerator FishingCircleAnimation(GameObject effect)
	{
		while (effect != null && effect.GetComponent<Animation>().isPlaying)
		{
			yield return null;
		}
		iTween.MoveTo(base.transform.parent.gameObject, iTween.Hash("position", Vector3.Lerp(m_LosingPoint, m_WinningPoint, m_NextWeight), "time", 1f, "easetype", "easeOutCubic", "oncomplete", "ClearCheck", "oncompletetarget", base.gameObject));
		m_PlayingResultEffect = false;
	}

	private void Reset()
	{
		m_IsFighting = false;
		base.transform.parent.position = Vector3.Lerp(m_LosingPoint, m_WinningPoint, m_StartWeight);
		m_NextWeight = m_StartWeight;
		foreach (Transform item in base.transform.parent)
		{
			switch (item.name)
			{
			case "Effect_Excellent":
			case "Effect_Great":
			case "Effect_Good":
				item.gameObject.SetActive(false);
				break;
			}
		}
	}
}
