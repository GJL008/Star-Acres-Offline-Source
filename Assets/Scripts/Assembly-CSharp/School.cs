using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class School : DecopartsManager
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
		public int pointIndex;

		public Vector3 entryPoint;

		public Vector3[] inPoints;

		public Vector3 actionWaitPoint;

		public Vector3 actionPoint;

		public Vector3[] outPoints;

		public Vector3 exitPoint;

		public CharaAnime anime;

		public float minActionTime;

		public float maxActionTime;
	}

	[SerializeField]
	private bool simultaneousUse;

	[SerializeField]
	private Vector3[] entryPoint;

	[SerializeField]
	private Vector3[] inPoints;

	[SerializeField]
	private Vector3[] outPoints;

	[SerializeField]
	private Vector3[] actionWaitPoint;

	[SerializeField]
	private Vector3[] actionPoint;

	[SerializeField]
	private Vector3[] exitPoint;

	[SerializeField]
	private CharaAnime[] charaAnime;

	[SerializeField]
	private float minActionTime;

	[SerializeField]
	private float maxActionTime;

	[SerializeField]
	private CharacterState changeState = CharacterState.Decoparts_School;

	[SerializeField]
	private GameObject door_close;

	[SerializeField]
	private GameObject door_open;

	[SerializeField]
	private GameObject window_close;

	[SerializeField]
	private GameObject window_open;

	[SerializeField]
	private Clock[] clocks;

	[SerializeField]
	private SoundManager.SE timeSignalSE;

	[SerializeField]
	private float timeSignalInterval;

	private List<bool> isEntry = new List<bool>();

	private int enteringCount;

	private int openingDoorCount;

	private int actionCount;

	private Quaternion eyeRotateLeft;

	private Quaternion eyeRotateRight;

	private int beforeMinute = -1;

	public override Vector3[] GetEntryPoints()
	{
		return RevisionTurn(entryPoint);
	}

	public override bool IsBusy()
	{
		if (simultaneousUse)
		{
			return IsAllBusy();
		}
		return enteringCount > 0;
	}

	public override bool IsAllBusy()
	{
		return enteringCount >= attracts;
	}

	public override bool IsBusyByEntryPoint(int entryPointIndex)
	{
		if (simultaneousUse)
		{
			return isEntry[entryPointIndex];
		}
		return IsBusy();
	}

	public override bool IsPlayingAnimation()
	{
		return IsAllBusy();
	}

	public void Finish(int index)
	{
		enteringCount--;
		if (enteringCount < 0)
		{
			enteringCount = 0;
		}
		isEntry[index] = false;
	}

	public void Finish()
	{
		enteringCount = 0;
		for (int i = 0; i < attracts; i++)
		{
			isEntry[i] = false;
		}
		openingDoorCount = 0;
		actionCount = 0;
		CloseDoor();
		CloseWindow();
	}

	protected override void Awake()
	{
		base.Awake();
		enteringCount = 0;
		for (int i = 0; i < attracts; i++)
		{
			isEntry.Add(false);
		}
		CloseDoor();
		CloseWindow();
	}

	public bool IsAnimating()
	{
		return GetComponent<Animation>().isPlaying;
	}

	protected override Param IsUsable(Character chara)
	{
		if (!simultaneousUse && IsBusy())
		{
			return null;
		}
		Vector3 vector = chara.transform.localPosition - base.transform.localPosition;
		for (int i = 0; i < attracts; i++)
		{
			if (isEntry[i])
			{
				continue;
			}
			Vector3 vector2 = GetEntryPoints()[i];
			Vector3 vector3 = RevisionTurn(actionWaitPoint[i]);
			Vector3 vector4 = RevisionTurn(actionPoint[i]);
			Vector3 vector5 = RevisionTurn(exitPoint[i]);
			if (!((vector2 - vector).sqrMagnitude > 0.2f))
			{
				enteringCount++;
				isEntry[i] = true;
				RoutineParam routineParam = new RoutineParam();
				routineParam.pointIndex = i;
				routineParam.entryPoint = vector2;
				routineParam.inPoints = RevisionTurn(inPoints);
				routineParam.actionWaitPoint = vector3;
				routineParam.actionPoint = vector4;
				routineParam.outPoints = RevisionTurn(outPoints);
				routineParam.exitPoint = vector5;
				if (charaAnime != null)
				{
					routineParam.anime = charaAnime[UnityEngine.Random.Range(0, charaAnime.Length)];
				}
				else
				{
					routineParam.anime = CharaAnime.Wait;
				}
				routineParam.minActionTime = minActionTime;
				routineParam.maxActionTime = maxActionTime;
				return CreateParam(changeState, routineParam);
			}
		}
		return null;
	}

	public void OpenDoor()
	{
		openingDoorCount++;
		door_close.SetActive(false);
		door_open.SetActive(true);
	}

	public void CloseDoor()
	{
		openingDoorCount--;
		if (openingDoorCount <= 0)
		{
			door_close.SetActive(true);
			door_open.SetActive(false);
			openingDoorCount = 0;
		}
	}

	public void OpenWindow()
	{
		actionCount++;
		window_close.SetActive(false);
		window_open.SetActive(true);
	}

	public void CloseWindow()
	{
		actionCount--;
		if (actionCount <= 0)
		{
			window_close.SetActive(true);
			window_open.SetActive(false);
			actionCount = 0;
		}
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
