using System;
using UnityEngine;

public class FishMover5 : MonoBehaviour
{
	private Fish fish;

	private FishMover2 mover2;

	private LookToFront lookToFront;

	[SerializeField]
	private float discoveryRadius;

	[SerializeField]
	private float discoveryDegree;

	private Float fishingFloat;

	private FishingPoint fishingPoint;

	private float discoveryRadianCos;

	private bool enter;

	private bool locking;

	[SerializeField]
	private float pickSpeed = 2f;

	[SerializeField]
	private float pickLength = 0.5f;

	public void SetParam(FishListParam.InnerClass param)
	{
		discoveryDegree = param.VisionDegree;
		discoveryRadianCos = Mathf.Cos(discoveryDegree * ((float)Math.PI / 180f));
	}

	private void Awake()
	{
		fish = GetComponent<Fish>();
		mover2 = GetComponent<FishMover2>();
		lookToFront = GetComponent<LookToFront>();
	}

	public void ApproachFloat(bool enter, Float fishingFloat, FishingPoint fishingPoint)
	{
		this.enter = enter;
		this.fishingFloat = fishingFloat;
		this.fishingPoint = fishingPoint;
		if (!enter)
		{
			base.enabled = false;
			_SetLocking(false);
		}
		else
		{
			base.enabled = true;
		}
	}

	private bool _IsLocking()
	{
		return locking;
	}

	private void _SetLocking(bool active)
	{
		locking = active;
		mover2.enabled = !active;
		lookToFront.enabled = false;
		if (!active)
		{
			fish.SetAnime(FishShadow.AnimeType.stay);
		}
		else
		{
			fish.SetAnime(FishShadow.AnimeType.swim);
		}
	}

	private bool _IsFloatVisiable()
	{
		if (!fishingPoint.IsFishing() || fishingFloat == null || !fishingFloat.gameObject.activeSelf || (fishingPoint != null && fishingPoint.IsAlreadyHiting()))
		{
			return false;
		}
		Vector3 position = base.transform.position;
		Vector3 position2 = fishingFloat.transform.position;
		position.z = 0f;
		position2.z = 0f;
		Vector3 rhs = position2 - position;
		float magnitude = rhs.magnitude;
		if (magnitude > discoveryRadius * mover2.Param.Vision)
		{
			return false;
		}
		Vector3 lhs = base.transform.rotation * Vector3.up;
		if (Vector3.Dot(lhs, rhs) < discoveryRadianCos * magnitude)
		{
			return false;
		}
		return true;
	}

	private void Update()
	{
		bool flag = _IsFloatVisiable();
		if (!_IsLocking())
		{
			if (!flag)
			{
				return;
			}
			_SetLocking(true);
		}
		else if (!flag)
		{
			_SetLocking(false);
			return;
		}
		Vector2 vector = fishingFloat.transform.position;
		Vector2 vector2 = _GetEyePosition();
		float deltaTime = Time.deltaTime;
		Vector2 vector3 = vector - vector2;
		lookToFront.SetLookDirection(vector3);
		float magnitude = vector3.magnitude;
		if (((Vector2)fish.GetHeadTransform().position - vector).sqrMagnitude < pickLength * pickLength)
		{
			fishingPoint.FishHit(fish);
		}
		base.transform.localPosition += (Vector3)(vector3 * (pickSpeed / magnitude * deltaTime));
	}

	private Vector3 _GetEyePosition()
	{
		return base.transform.position;
	}
}
