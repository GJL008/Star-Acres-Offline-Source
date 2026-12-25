using System;
using UnityEngine;

public class FishingCircleController : MonoBehaviour
{
	[Serializable]
	private class FishDifficult
	{
		public float[] Radius = new float[3] { 0.6f, 1.1f, 1.6f };
	}

	[SerializeField]
	private Transform Points;

	[SerializeField]
	private PointAnimation PointObject;

	private int m_StarCount = 1;

	private bool m_AlreadyHit;

	public FightController fightController;

	private Transform CircleList;

	[SerializeField]
	private float radiusAspect = 2f;

	[SerializeField]
	private float circleRadius = 0.6f;

	private Transform[] circles;

	private float[] radius = new float[3] { 0.6f, 1.1f, 1.6f };

	[SerializeField]
	private FishDifficult[] difficults;

	public Vector3[] extendPointArea;

	private void Start()
	{
		CircleList = base.transform.Find("CircleList");
		int childCount = CircleList.childCount;
		Transform[] array = new Transform[childCount];
		int num = 0;
		foreach (Transform circle in CircleList)
		{
			array[num] = circle;
			num++;
		}
		circles = array;
		FishDifficult fishDifficult = difficults[0];
		radius = fishDifficult.Radius;
	}

	public void Init(FightController controller, Transform parent, Vector3 pos, int starCount = 1)
	{
		fightController = controller;
		GameObject gameObject = UnityEngine.Object.Instantiate(base.gameObject);
		FishingCircleController component = gameObject.GetComponent<FishingCircleController>();
		component.m_StarCount = starCount;
		int num = 0;
		foreach (Transform point in component.Points)
		{
			if (num < component.m_StarCount)
			{
				switch (component.m_StarCount)
				{
				case 1:
					point.localPosition = Vector3.zero;
					break;
				case 2:
					point.localPosition = new Vector3((num != 0) ? 0.5f : (-0.5f), 0f, 0f);
					break;
				case 3:
				{
					float x;
					switch (num)
					{
					case 0:
						x = -0.7f;
						break;
					case 1:
						x = 0f;
						break;
					default:
						x = 0.7f;
						break;
					}
					point.localPosition = new Vector3(x, (num != 1) ? (-0.1f) : 0f, 0f);
					break;
				}
				}
				point.gameObject.SetActive(true);
			}
			else
			{
				point.gameObject.SetActive(false);
			}
			num++;
		}
		gameObject.SetParent(parent);
		gameObject.transform.position = pos;
	}

	public void HitCircleAction(Action callback)
	{
		if (m_AlreadyHit)
		{
			return;
		}
		m_AlreadyHit = true;
		FishingCircleController component = base.transform.GetComponent<FishingCircleController>();
		int num = 0;
		foreach (Transform point in component.Points)
		{
			if (point.gameObject.activeSelf)
			{
				PointObject.Init(FishingFightUI.sInstance.transform.Find("FishGauge/FishIcon"), _GetUIPosition(point), num, callback);
				point.gameObject.SetActive(false);
			}
			num++;
		}
		SetPointAnimation();
		EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.CoinEnter);
	}

	private void SetPointAnimation()
	{
		base.transform.Find("HitParticle").GetComponent<LegacyParticleEmitter>().emit = true;
		iTween.ShakePosition(base.gameObject, iTween.Hash("amount", new Vector3(0f, 0.3f, 0f), "time", 0.2f));
		iTween.ScaleTo(base.transform.Find("Circle").gameObject, iTween.Hash("scale", Vector3.zero, "time", 0.5f, "delay", 0.2f, "oncomplete", "_DestroyDelay", "oncompletetarget", base.gameObject));
	}

	private void _DestroyDelay()
	{
		base.transform.Find("HitParticle").GetComponent<LegacyParticleEmitter>().emit = false;
		iTween.ScaleTo(base.gameObject, iTween.Hash("scale", Vector3.zero, "time", 0.3f, "easetype", "easeOutElastic", "oncomplete", "_DestroyThis", "oncompletetarget", base.gameObject));
	}

	private void _DestroyThis()
	{
		fightController._CreateCircle();
		UnityEngine.Object.Destroy(base.gameObject);
	}

	private Vector3 _GetUIPosition(Transform obj)
	{
		Vector3 vector = GameController.sInstance.m_MainCamera.WorldToScreenPoint(obj.position);
		return UIController.sInstance.m_UICamera.ScreenToWorldPoint(new Vector3(vector.x, vector.y, 0f));
	}

	public int GetStarCount(Transform fish)
	{
		int result = InFish(fish.GetComponent<Fish>().GetHeadTransform().position);
		if (InFish(fish.GetComponent<Fish>().GetHeadTransform().position) == 0)
		{
			return 0;
		}
		return result;
	}

	private static bool _InTriangle(Vector3[] triangle, Vector3 p)
	{
		Vector2 vector = p;
		for (int i = 0; i < 3; i++)
		{
			Vector2 vector2 = triangle[i];
			Vector2 vector3 = triangle[(i + 1) % 3];
			Vector2 vector4 = vector3 - vector2;
			Vector2 vector5 = vector - vector2;
			if (vector4.x * vector5.y - vector4.y * vector5.x >= 0f)
			{
				return false;
			}
		}
		return true;
	}

	public int InFish(Vector3 fishPosition)
	{
		for (int i = 0; i < extendPointArea.Length; i += 3)
		{
			Vector3[] triangle = new Vector3[3]
			{
				extendPointArea[i],
				extendPointArea[i + 1],
				extendPointArea[i + 2]
			};
			if (_InTriangle(triangle, fishPosition - base.transform.position))
			{
				return 1;
			}
		}
		float num = _GetSqrDistanceToFish(fishPosition);
		if (radius == null || radius.Length <= 0)
		{
			return 0;
		}
		for (int j = 0; j < radius.Length; j++)
		{
			if (radius[j] * radius[j] >= num)
			{
				return radius.Length - j;
			}
		}
		return 0;
	}

	public float GetMaxRadius()
	{
		return radius[radius.Length - 1];
	}

	public float GetRadius(int level)
	{
		return radius[level];
	}

	private float _GetSqrDistanceToFish(Vector3 fishPosition)
	{
		Vector2 vector = fishPosition - base.transform.position;
		vector.y *= radiusAspect;
		return vector.sqrMagnitude;
	}

	public void ResetCircleParam()
	{
		if (CircleList == null)
		{
			CircleList = base.transform.Find("CircleList");
		}
		foreach (Transform circle in CircleList)
		{
			circle.localPosition = new Vector3(0f, 0f, circle.localPosition.z);
			circle.localEulerAngles = Vector3.zero;
			circle.localScale = Vector3.one;
		}
	}

	public void PlayDefaultAnimation()
	{
		if (!CircleList.GetComponent<Animation>().isPlaying)
		{
			CircleList.GetComponent<Animation>().Play("FishingCircle_Default");
		}
	}

	public void HitAnimation(int hitCount)
	{
		switch (hitCount)
		{
		case 3:
			CircleList.GetComponent<Animation>().Play("FishingCircle_Hit_Mid");
			break;
		case 4:
			CircleList.GetComponent<Animation>().Play("FishingCircle_Hit_High");
			break;
		default:
			PlayDefaultAnimation();
			break;
		}
	}
}
