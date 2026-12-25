using System;
using System.Collections;
using UnityEngine;

public class WeatherCock : MonoBehaviour
{
	public enum WindVelocity
	{
		NONE = 1,
		FLIP = 2,
		SOFT = 3,
		TYPHOON = 4
	}

	[SerializeField]
	private float DEFAULT_WAIT_TIME = 20f;

	[SerializeField]
	private float SOFT_BREEZE_TIME = 10f;

	[SerializeField]
	private float FLIP_TIME = 8f;

	[SerializeField]
	private float TYPHOON_TIME = 4f;

	[SerializeField]
	private float m_dTheta = 0.5f;

	[SerializeField]
	private float F_flip = 1f;

	[SerializeField]
	private float F_soft = 3f;

	[SerializeField]
	private float F_typhoon = 6f;

	private WindVelocity type;

	private float freq;

	private void Start()
	{
		StartCoroutine("RandomRotation");
	}

	private void Update()
	{
	}

	private IEnumerator RandomRotation()
	{
		float t = 0f;
		while (true)
		{
			type = GetWindType();
			float WAIT_TIME = GetWaitTime(type);
			t = 0f;
			while (t < WAIT_TIME)
			{
				freq = GetWindVelocity(type, t, Time.deltaTime);
				Vector3 rot = base.transform.rotation.eulerAngles;
				rot.y += freq;
				base.transform.rotation = Quaternion.Euler(rot);
				t += Time.deltaTime;
				yield return null;
			}
			t = 0f;
			type = WindVelocity.NONE;
			while (t < UnityEngine.Random.Range(DEFAULT_WAIT_TIME * 0.5f, DEFAULT_WAIT_TIME))
			{
				t += Time.deltaTime;
				yield return null;
			}
			yield return null;
		}
	}

	private WindVelocity GetWindType()
	{
		int num = UnityEngine.Random.Range(0, 99);
		if (num < 50)
		{
			return WindVelocity.SOFT;
		}
		if (num < 80)
		{
			return WindVelocity.FLIP;
		}
		return WindVelocity.TYPHOON;
	}

	private float GetWaitTime(WindVelocity type)
	{
		switch (type)
		{
		case WindVelocity.FLIP:
			return FLIP_TIME;
		case WindVelocity.SOFT:
			return SOFT_BREEZE_TIME;
		default:
			return TYPHOON_TIME;
		}
	}

	private float GetWindVelocity(WindVelocity type, float time, float dt)
	{
		float num = 0f;
		switch (type)
		{
		case WindVelocity.NONE:
			return 0f;
		case WindVelocity.SOFT:
			return 360f * m_dTheta * dt * calcQuadraticFunction(F_soft, SOFT_BREEZE_TIME / 2f, time);
		case WindVelocity.FLIP:
			return 360f * m_dTheta * dt * Mathf.Sin((float)Math.PI * 2f * F_flip * time);
		case WindVelocity.TYPHOON:
			return num = 360f * m_dTheta * dt * calcQuadraticFunction(10f, TYPHOON_TIME / 2f, time, true, F_typhoon);
		default:
			return 0f;
		}
	}

	private float Gaussian(float a, float t, float T, bool Normalize = false)
	{
		if (a <= 0f || t < 0f || T <= 0f)
		{
			return 0f;
		}
		float num = 3f;
		float num2 = 1f;
		if (Normalize)
		{
			a *= 3f;
		}
		float num3 = t / T * 6f;
		return a / Mathf.Sqrt((float)Math.PI * 2f * num2) + Mathf.Exp((0f - Mathf.Pow(num3 - num, 2f)) / num2);
	}

	private float getHalfSin(float a, float t, float T)
	{
		return a * Mathf.Sin((float)Math.PI * t / T);
	}

	private float calcQuadraticFunction(float q, float p, float t, bool compress = false, float threshould = 0f)
	{
		if (p <= 0f || q <= 0f)
		{
			return 0f;
		}
		float num = q / Mathf.Pow(p, 2f);
		float num2 = (0f - num) * Mathf.Pow(t - p, 2f) + q;
		if (compress && threshould < num2)
		{
			return threshould;
		}
		return (!(num2 < 0f)) ? num2 : 0f;
	}

	private float FM_omega(float Fc, float Fs, float m, float t)
	{
		return (float)Math.PI * 2f * Fc * t + m * Mathf.Cos((float)Math.PI * 2f * Fs * t);
	}

	private float FM_freq(float Fc, float Fs, float m, float t)
	{
		return FM_omega(Fc, Fs, m, t) * 180f / (float)Math.PI;
	}
}
