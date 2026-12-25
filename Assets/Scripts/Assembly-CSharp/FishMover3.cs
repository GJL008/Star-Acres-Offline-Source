using System;
using UnityEngine;

public class FishMover3 : MonoBehaviour
{
	private enum Mode
	{
		Pick = 0,
		BackPick = 1
	}

	private FishingCircle2 circle;

	private Fish fish;

	private FishMover2 mover2;

	private StartCircle startCircle;

	private LookToFront lookToFront;

	[SerializeField]
	private float discoveryRadius;

	[SerializeField]
	private float discoveryDegree;

	private float discoveryRadianCos;

	private bool near;

	private bool locking;

	[SerializeField]
	private Vector3 eyePosition = new Vector3(0f, -0.5f, 0f);

	[SerializeField]
	private int minFeintCount = 2;

	[SerializeField]
	private int maxFeintCount = 4;

	private int feintCount;

	[SerializeField]
	private Mode mode;

	[SerializeField]
	private float pickSpeed = 2f;

	[SerializeField]
	private float backPickSpeed = 3f;

	[SerializeField]
	private float pickLength = 0.5f;

	[SerializeField]
	private float backPickLength = 2f;

	private void Awake()
	{
		discoveryRadianCos = Mathf.Cos(discoveryDegree * ((float)Math.PI / 180f));
		mover2 = GetComponent<FishMover2>();
		lookToFront = GetComponent<LookToFront>();
		fish = GetComponent<Fish>();
		feintCount = UnityEngine.Random.Range(minFeintCount, maxFeintCount + 1);
	}

	public void SetNearFloat(bool near, StartCircle startCircle, FishingCircle2 circle)
	{
		this.near = near;
		this.circle = circle;
		this.startCircle = startCircle;
		if (!near)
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
		lookToFront.enabled = !active;
		if (!active)
		{
			circle = null;
			fish.SetAnime(FishShadow.AnimeType.stay);
		}
		else
		{
			fish.SetAnime(FishShadow.AnimeType.swim);
		}
		mode = Mode.Pick;
	}

	private bool _IsFloatVisiable()
	{
		if (circle == null)
		{
			return false;
		}
		Vector3 vector = base.transform.position + base.transform.localRotation * eyePosition;
		Vector3 position = circle.transform.position;
		vector.z = 0f;
		position.z = 0f;
		Vector3 rhs = position - vector;
		float magnitude = rhs.magnitude;
		if (magnitude > discoveryRadius)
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
			mode = Mode.Pick;
		}
		else if (!flag)
		{
			_SetLocking(false);
			return;
		}
		Vector2 vector = circle.transform.position;
		Vector2 vector2 = base.transform.position;
		float deltaTime = Time.deltaTime;
		Vector2 vector3 = vector - vector2;
		lookToFront.SetLookDirectionWithLimit(vector3, 90f * deltaTime);
		float magnitude = vector3.magnitude;
		if (mode == Mode.Pick)
		{
			if (magnitude < pickLength)
			{
				mode = Mode.BackPick;
				if (feintCount-- > 0)
				{
					circle.HitFeint();
				}
				else
				{
					FishingCircle2 fishingCircle = circle;
					startCircle.UnregisterFish();
					fishingCircle.HitStart(GetComponent<Fish>());
				}
			}
		}
		else if (mode == Mode.BackPick && backPickLength < magnitude)
		{
			mode = Mode.Pick;
		}
		switch (mode)
		{
		case Mode.Pick:
			base.transform.localPosition += (Vector3)(vector3 * (pickSpeed / magnitude * deltaTime));
			break;
		case Mode.BackPick:
			base.transform.localPosition -= (Vector3)(vector3 * (backPickSpeed / magnitude * deltaTime));
			break;
		}
	}
}
