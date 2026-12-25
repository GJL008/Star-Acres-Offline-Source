using System;
using System.Collections;
using UnityEngine;

public class ClockTower : DecopartsManager
{
	[Serializable]
	private class Clock
	{
		public exSprite minuteHand;

		public exSprite hourHand;
	}

	[SerializeField]
	private SoundManager.SE timeSignalSE;

	[SerializeField]
	private float timeSignalInterval;

	[SerializeField]
	private Clock[] clocks;

	private Quaternion eyeRotateLeft;

	private Quaternion eyeRotateRight;

	private int beforeMinute = -1;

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
