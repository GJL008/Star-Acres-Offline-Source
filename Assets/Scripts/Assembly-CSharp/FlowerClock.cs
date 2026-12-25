using System;
using System.Collections;
using UnityEngine;

public class FlowerClock : DecopartsManager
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

	[SerializeField]
	private float m_MaxScale;

	[SerializeField]
	private float m_MinScale;

	private Quaternion eyeRotateLeft;

	private Quaternion eyeRotateRight;

	private int beforeMinute = -1;

	private void Start()
	{
		eyeRotateLeft = Quaternion.Euler(30f, 0f, 0f) * Quaternion.Euler(0f, 0f, 0f);
		eyeRotateRight = Quaternion.Euler(30f, 0f, 0f) * Quaternion.Euler(0f, 0f, 0f);
	}

	private Quaternion _CalculateHandRotate(float angle, bool left)
	{
		return ((!left) ? eyeRotateRight : eyeRotateLeft) * Quaternion.AngleAxis(angle, new Vector3(0f, 0f, 1f));
	}

	private void _UpdateClockAngle(float hAngle, float mAngle, Clock clock)
	{
		bool left = true;
		clock.hourHand.transform.localPosition = Vector3.zero;
		clock.hourHand.transform.localRotation = _CalculateHandRotate(0f - hAngle, left);
		clock.minuteHand.transform.localPosition = Vector3.zero;
		clock.minuteHand.transform.localRotation = _CalculateHandRotate(0f - mAngle, left);
	}

	private void _UpdateClockScale(int hour, int minute, Clock clock)
	{
		int num = hour * 60 + minute;
		if (num == 0)
		{
			clock.hourHand.scale = new Vector2(m_MinScale, m_MinScale);
		}
		else if (num == 360)
		{
			clock.hourHand.scale = new Vector2(m_MaxScale, m_MaxScale);
		}
		else if (num < 360)
		{
			float t = (360f - (float)num) / 360f;
			float num2 = Mathf.Lerp(m_MaxScale, m_MinScale, t);
			clock.hourHand.scale = new Vector2(num2, num2);
		}
		else
		{
			float t2 = ((float)num - 360f) / 360f;
			float num3 = Mathf.Lerp(m_MaxScale, m_MinScale, t2);
			clock.hourHand.scale = new Vector2(num3, num3);
		}
		if (minute == 0)
		{
			clock.minuteHand.scale = new Vector2(m_MinScale, m_MinScale);
		}
		else if (minute == 30)
		{
			clock.minuteHand.scale = new Vector2(m_MaxScale, m_MaxScale);
		}
		else if (minute < 30)
		{
			float t3 = (30f - (float)minute) / 30f;
			float num4 = Mathf.Lerp(m_MaxScale, m_MinScale, t3);
			clock.minuteHand.scale = new Vector2(num4, num4);
		}
		else
		{
			float t4 = ((float)minute - 30f) / 30f;
			float num5 = Mathf.Lerp(m_MaxScale, m_MinScale, t4);
			clock.minuteHand.scale = new Vector2(num5, num5);
		}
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
			_UpdateClockAngle(hAngle, mAngle, clock);
			_UpdateClockScale(hour, minute, clock);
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
