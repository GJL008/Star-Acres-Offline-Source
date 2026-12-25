using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CinderellaClockTower : DecopartsManager
{
	[Serializable]
	private class Clock
	{
		public exSprite minuteHand;

		public exSprite hourHand;
	}

	[Serializable]
	private class CharacterRoutes
	{
		public Vector3[] route;
	}

	public class RoutineParam
	{
		public Vector3 entryPoint;

		public Vector3[] routes;

		public Vector3 actionPoint;

		public Vector3 landingPoint = default(Vector3);

		public Vector3 exitPoint;

		public float minActionTime;

		public float maxActionTime;

		public int useFlag;

		public bool isTop;

		public GameObject doorClose;

		public GameObject doorOpen;
	}

	[SerializeField]
	private SoundManager.SE timeSignalSE;

	[SerializeField]
	private float timeSignalInterval;

	[SerializeField]
	private Clock[] clocks;

	[SerializeField]
	private GameObject door_close;

	[SerializeField]
	private GameObject door_open;

	[SerializeField]
	private bool simultaneousUse;

	[SerializeField]
	private Vector3[] entryPoint;

	[SerializeField]
	private CharacterRoutes[] routePoints;

	[SerializeField]
	private Vector3[] actionPoint;

	[SerializeField]
	private Vector3[] landingPoint;

	[SerializeField]
	private Vector3[] exitPoint;

	[SerializeField]
	private float minActionTime;

	[SerializeField]
	private float maxActionTime;

	[SerializeField]
	private CharacterState changeState = CharacterState.Decoparts_CinderellaClockTower;

	private List<bool> entry = new List<bool>();

	private int used;

	private Quaternion eyeRotateLeft;

	private Quaternion eyeRotateRight;

	private int beforeMinute = -1;

	public override Vector3[] GetEntryPoints()
	{
		return RevisionTurn(entryPoint);
	}

	public override bool IsBusy()
	{
		return used != 0;
	}

	public override bool IsAllBusy()
	{
		return (!simultaneousUse && used != 0) || (simultaneousUse && used == (1 << entryPoint.Length) - 1);
	}

	public override bool IsBusyByEntryPoint(int entryPointIndex)
	{
		if (simultaneousUse)
		{
			return ((1 << entryPointIndex) & used) != 0;
		}
		return used != 0;
	}

	public override bool IsPlayingAnimation()
	{
		return IsAllBusy();
	}

	public void Finish(int useFlag)
	{
		used &= ~useFlag;
	}

	protected override void Awake()
	{
		base.Awake();
		used = 0;
	}

	protected override Param IsUsable(Character chara)
	{
		if (!simultaneousUse && used != 0)
		{
			return null;
		}
		Vector3 vector = chara.transform.localPosition - base.transform.localPosition;
		for (int i = 0; i < entryPoint.Length; i++)
		{
			Vector3 vector2 = GetEntryPoints()[i];
			Vector3 vector3 = RevisionTurn(actionPoint[i]);
			Vector3 vector4 = RevisionTurn(landingPoint[i]);
			Vector3 vector5 = RevisionTurn(exitPoint[i]);
			int num = 1 << i;
			if ((num & used) == 0 && !((vector2 - vector).sqrMagnitude > 0.2f))
			{
				used |= num;
				RoutineParam routineParam = new RoutineParam();
				routineParam.entryPoint = vector2;
				routineParam.routes = new Vector3[routePoints[i].route.Length];
				for (int j = 0; j < routePoints[i].route.Length; j++)
				{
					routineParam.routes[j] = RevisionTurn(routePoints[i].route[j]);
				}
				routineParam.actionPoint = vector3;
				routineParam.landingPoint = vector4;
				routineParam.exitPoint = vector5;
				routineParam.minActionTime = minActionTime;
				routineParam.maxActionTime = maxActionTime;
				routineParam.useFlag = num;
				routineParam.isTop = i == 0;
				routineParam.doorClose = door_close;
				routineParam.doorOpen = door_open;
				return CreateParam(changeState, routineParam);
			}
		}
		return null;
	}

	public bool IsAnimating()
	{
		return GetComponent<Animation>().isPlaying;
	}

	private void Start()
	{
		eyeRotateLeft = Quaternion.Euler(30f, 0f, 0f) * Quaternion.Euler(0f, -45f, 0f);
		eyeRotateRight = Quaternion.Euler(30f, 0f, 0f) * Quaternion.Euler(0f, 45f, 0f);
	}

	private Quaternion _CalculateHandRotate(float angle, bool left)
	{
		return ((!left) ? eyeRotateRight : eyeRotateLeft) * Quaternion.AngleAxis(angle, new Vector3(0f, 0f, 1f));
	}

	private void _UpdateClock(float hAngle, float mAngle, Clock clock)
	{
		bool left = clock.hourHand.transform.parent.localPosition.x < 0f;
		clock.hourHand.transform.localPosition = Vector3.zero;
		clock.hourHand.transform.localRotation = _CalculateHandRotate(0f - hAngle, left);
		clock.minuteHand.transform.localPosition = Vector3.zero;
		clock.minuteHand.transform.localRotation = _CalculateHandRotate(0f - mAngle, left);
	}

	private IEnumerator _PlaySE(int count)
	{
		if (count == 0)
		{
			count = 12;
		}
		for (int i = 0; i < count; i++)
		{
			EL_Singleton<SoundManager>.GetInstance().Play(timeSignalSE, 0.8f, Time.frameCount);
			yield return new WaitForSeconds(timeSignalInterval);
		}
	}

	private void _UpdateClock()
	{
		DateTimeOffset dateTimeOffset = DateTime.Now;
		int hour = dateTimeOffset.Hour;
		int minute = dateTimeOffset.Minute;
		int second = dateTimeOffset.Second;
		float hAngle = (hour * 60 + minute) / 2;
		float mAngle = (float)(minute * 6) + (float)second / 10f;
		if (beforeMinute == 59 && minute == 0)
		{
			StartCoroutine(_PlaySE(hour % 12));
		}
		beforeMinute = minute;
		Clock[] array = clocks;
		foreach (Clock clock in array)
		{
			_UpdateClock(hAngle, mAngle, clock);
		}
	}

	protected override void Update()
	{
		base.Update();
		if (Time.frameCount % 5 == 0)
		{
			_UpdateClock();
		}
	}
}
