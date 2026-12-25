using UnityEngine;

public class Fireworks : MonoBehaviour
{
	[SerializeField]
	private Transform sparkParent;

	[SerializeField]
	private GameObject body;

	[SerializeField]
	private TrailRenderer trail;

	[SerializeField]
	private float minInterval = 0.5f;

	[SerializeField]
	private float maxInterval = 1f;

	[SerializeField]
	private float reviewInterval = 1f;

	[SerializeField]
	public float sparkTime = 2f;

	[SerializeField]
	private float sparkDrag;

	[SerializeField]
	public float sparkFadeoutTime = 0.3f;

	[SerializeField]
	private float gravityMultiplier = 0.5f;

	[SerializeField]
	private float sparkTrailTime = 0.5f;

	[SerializeField]
	private float emitRadius = 0.5f;

	[SerializeField]
	private float minBlurWidthTime = 0.1f;

	[SerializeField]
	private float maxBlurWidthTime = 0.2f;

	[SerializeField]
	private float openTime = 1f;

	[SerializeField]
	private float flowerEmitLimitSpeed = 0.05f;

	[SerializeField]
	private Vector3 velocity = Vector3.up;

	[SerializeField]
	private Vector3 blurVelocity = Vector3.left;

	private bool reviewMode;

	private Vector3 beginLocalPosition;

	private Vector3 beginVelocity;

	private float extraInterval;

	private float interval;

	private float blurTime;

	private bool blurDirection;

	[SerializeField]
	private Color[] sparkColors = new Color[3]
	{
		Color.white,
		Color.yellow,
		Color.blue
	};

	[SerializeField]
	private Color[] sparkTrailColors = new Color[2]
	{
		Color.white,
		Color.yellow
	};

	[SerializeField]
	public bool enableChangeScaleFromLimit;

	[SerializeField]
	private AnimationCurve sparkBodySizeScaleCurve;

	[HideInInspector]
	public float sparkBodySizeScale = 1f;

	private Spark[] sparks;

	private Vector3[] beginSparkVelocity;

	private bool stop;

	private bool disableTrail;

	private Vector3 scale = Vector3.one;

	private int activeSparks;

	private bool alreadyFlowerEmit;

	private float sparkTimeCount;

	private bool shooting;

	private bool playMeowMeowSE;

	public void SetExtraShootingInterval(float t)
	{
		extraInterval = t;
	}

	public void SetReviewMode()
	{
		reviewMode = true;
	}

	public void DisableTrail()
	{
		if (trail != null)
		{
			trail.enabled = false;
			disableTrail = false;
		}
		if (sparks != null)
		{
			Spark[] array = sparks;
			foreach (Spark spark in array)
			{
				spark.DisableTrail();
			}
		}
	}

	public void Stop()
	{
		stop = true;
	}

	private void Start()
	{
		beginLocalPosition = base.transform.localPosition;
		beginVelocity = velocity;
		sparks = sparkParent.GetComponentsInChildren<Spark>(true);
		beginSparkVelocity = new Vector3[sparks.Length];
		float fixedDeltaTime = Time.fixedDeltaTime;
		float num = openTime;
		Vector3 vector = Physics.gravity * (gravityMultiplier * num * num * 0.5f);
		float num2 = 0f;
		float num3 = 1f;
		int i = 0;
		for (int num4 = Mathf.CeilToInt(num / fixedDeltaTime); i < num4; i++)
		{
			num3 *= sparkDrag;
			num2 += num3 * fixedDeltaTime;
		}
		num2 = 1f / num2;
		for (int j = 0; j < sparks.Length; j++)
		{
			Spark spark = sparks[j];
			Vector3 localPosition = spark.transform.localPosition;
			beginSparkVelocity[j] = (localPosition - vector) * num2;
			spark.gameObject.SetActive(false);
		}
		if (base.transform.parent != null)
		{
			scale = base.transform.parent.localScale;
			float x = scale.x;
			trail.startWidth *= x;
			trail.endWidth *= x;
		}
		if (trail != null && trail.enabled)
		{
			trail.enabled = false;
			disableTrail = true;
		}
		_ResetInterval();
	}

	private void _ResetInterval()
	{
		if (stop)
		{
			interval = float.MaxValue;
		}
		else if (!reviewMode)
		{
			interval = Random.Range(minInterval, maxInterval);
		}
		else
		{
			interval = reviewInterval;
		}
	}

	private void _Reset()
	{
		base.transform.localPosition = beginLocalPosition;
		velocity = beginVelocity;
		blurTime = Random.Range(minBlurWidthTime, maxBlurWidthTime);
		alreadyFlowerEmit = false;
		shooting = false;
		playMeowMeowSE = false;
		_ResetInterval();
	}

	private bool IsVisiable()
	{
		return (body != null && body.GetComponent<Renderer>() != null && body.GetComponent<Renderer>().isVisible) || (trail != null && trail.GetComponent<Renderer>() != null && trail.GetComponent<Renderer>().isVisible);
	}

	private void PlaySE(SoundManager.SE se, int random = 100)
	{
		SoundManager instance = EL_Singleton<SoundManager>.GetInstance();
		if (!(instance == null) && (random == 100 || Random.Range(0, 100) < random) && !instance.IsPlayingSE(se))
		{
			instance.Play(se);
		}
	}

	private void _FlowerEmit()
	{
		SoundManager instance = EL_Singleton<SoundManager>.GetInstance();
		PlaySE(SoundManager.SE.FireWorks2);
		sparkTimeCount = 0f;
		Color color = sparkColors[Random.Range(0, sparkColors.Length)];
		Color trailColor = sparkTrailColors[Random.Range(0, sparkTrailColors.Length)];
		for (int i = 0; i < sparks.Length; i++)
		{
			Spark spark = sparks[i];
			Vector3 onUnitSphere = Random.onUnitSphere;
			onUnitSphere *= emitRadius;
			onUnitSphere.z = 0f;
			Transform transform = spark.transform;
			transform.localScale = Vector3.one;
			spark.Reset(onUnitSphere, beginSparkVelocity[i], gravityMultiplier, sparkDrag, scale, color, trailColor, sparkTrailTime);
			activeSparks++;
		}
	}

	public void NotifySparkInactive()
	{
		activeSparks--;
	}

	private void Update()
	{
		if (enableChangeScaleFromLimit)
		{
			float value = sparkTimeCount / sparkTime;
			sparkBodySizeScale = sparkBodySizeScaleCurve.Evaluate(Mathf.Clamp01(value));
		}
	}

	private void FixedUpdate()
	{
		float fixedDeltaTime = Time.fixedDeltaTime;
		if (extraInterval > 0f)
		{
			extraInterval -= fixedDeltaTime;
			return;
		}
		interval -= fixedDeltaTime;
		if (interval > 0f)
		{
			return;
		}
		if (!shooting)
		{
			PlaySE(SoundManager.SE.FireWorks1);
			shooting = true;
		}
		if (disableTrail)
		{
			trail.enabled = true;
			disableTrail = false;
		}
		if (Vector3.Dot(velocity, Vector3.down) < flowerEmitLimitSpeed)
		{
			blurTime -= fixedDeltaTime;
			velocity += Physics.gravity * (fixedDeltaTime * gravityMultiplier);
			base.transform.localPosition += (velocity + ((!blurDirection) ? (-blurVelocity) : blurVelocity)) * fixedDeltaTime;
			if (blurTime < 0f)
			{
				blurTime = Random.Range(minBlurWidthTime, maxBlurWidthTime);
				blurDirection ^= true;
			}
			return;
		}
		if (!alreadyFlowerEmit)
		{
			alreadyFlowerEmit = true;
			body.SetActive(false);
			_FlowerEmit();
			return;
		}
		sparkTimeCount += fixedDeltaTime;
		if (!playMeowMeowSE && sparkTimeCount / sparkTime > 0.5f)
		{
			PlaySE(SoundManager.SE.MeowFireWorks, 10);
			playMeowMeowSE = true;
		}
		if (activeSparks == 0)
		{
			_Reset();
		}
	}
}
