using System;
using UnityEngine;

public class FishMover7 : MonoBehaviour
{
	private static float[] cosTable;

	private static float[] sinTable;

	private Fish fish;

	private LookToFront lookToFront;

	private FishingCircleController circle;

	private float minRippleEmission;

	private float maxRippleEmission;

	private Vector2 positionOffset;

	public FishFightParam.Param fightParam;

	private FishingPoint point;

	private Character cat;

	private CharacterState_Fishing2 fishingCat;

	private Vector2 catToCircle;

	[SerializeField]
	private iTween.EaseType easeType = iTween.EaseType.linear;

	private Tween.EasingFunctionVector3 easeFunction = Tween.linear;

	[SerializeField]
	private float offsetRadiusScale = 1f;

	[SerializeField]
	private float curveCosineLimit = 0.2f;

	public Vector2 toPosition;

	private int beforeLevel = -1;

	[SerializeField]
	private int loopCount = 20;

	[SerializeField]
	private float maxLimitSpeedFromAngleGap = 0.3f;

	[SerializeField]
	private float maxGapAngle = 30f;

	[SerializeField]
	private Vector2 pathScale = new Vector2(0.5f, 0.5f);

	[SerializeField]
	private float moveSpeed = 4f;

	[SerializeField]
	private float limitNextMoveDistance = 0.5f;

	private float moveSpeedSpanUpdateTimer;

	[SerializeField]
	private float moveSpeedSpan;

	[SerializeField]
	private float minMoveSpeedSpan = 0.8f;

	[SerializeField]
	private float maxMoveSpeedSpan = 2f;

	[SerializeField]
	private float minMoveSpeed = 2f;

	[SerializeField]
	private float maxMoveSpeed = 6f;

	[SerializeField]
	private iTween.EaseType moveEaseType = iTween.EaseType.linear;

	[SerializeField]
	private LegacyParticleEmitter rippleParticle;

	[SerializeField]
	private float minMoveLength = 2f;

	private float moveTime;

	public float minSpeed;

	[SerializeField]
	private float slowSpeedLimit = 0.1f;

	[SerializeField]
	private float slowSpeedMultiplier = 0.25f;

	[SerializeField]
	private float pullTimer = 2f;

	[SerializeField]
	private float pullInterval = 2f;

	[SerializeField]
	private float catPullPowerMultipier = 2f;

	private float quickTurnTimer;

	private bool forceQuickTurn;

	[SerializeField]
	private float catPower;

	[SerializeField]
	private float rotateLimit = 180f;

	private FishMover7()
	{
		int num = 1024;
		cosTable = new float[num];
		sinTable = new float[num];
		for (int i = 0; i < num; i++)
		{
			float f = (float)Math.PI * 2f * (float)i / (float)num;
			cosTable[i] = Mathf.Cos(f);
			sinTable[i] = Mathf.Sin(f);
		}
	}

	private void Awake()
	{
		fish = GetComponent<Fish>();
		lookToFront = GetComponent<LookToFront>();
		minRippleEmission = rippleParticle.minEmission;
		maxRippleEmission = rippleParticle.maxEmission;
	}

	public void Setup(FishingPoint point, FishingCircleController fishingCircle, string[] fightTypes, Character cat, FishingRod rod)
	{
		this.point = point;
		this.cat = cat;
		fishingCat = cat.GetStateClass<CharacterState_Fishing2>();
		lookToFront.enabled = false;
		circle = fishingCircle;
		fightParam = FishingController.GetFishFightParam(fightTypes[0]);
		_NormalizePosition();
		positionOffset = base.transform.position - circle.transform.position;
		Fish component = GetComponent<Fish>();
		minMoveSpeed = component.m_FishInfo.MinSpeed;
		maxMoveSpeed = component.m_FishInfo.MaxSpeed;
		_SetFightParam(rod);
		_ResetMoveParam();
		catToCircle = ((Vector2)(circle.transform.position - cat.transform.position)).normalized;
	}

	private void _NormalizePosition()
	{
		Vector3 localPosition = base.transform.localPosition;
		localPosition.z = localPosition.y + point.zOffset;
		base.transform.localPosition = localPosition;
	}

	private void _ResetMoveParam(bool collideBlock = false)
	{
		Vector2 vector = Vector2.zero;
		Vector2 lhs = base.transform.localRotation * Vector2.up;
		bool flag = false;
		int i = 0;
		do
		{
			for (int num = UnityEngine.Random.Range(0, fightParam.SumRatio); num >= fightParam.Ratio[i]; i++)
			{
				num -= fightParam.Ratio[i];
			}
		}
		while (beforeLevel == 0 && i == 0);
		flag = beforeLevel == 0 || i == 0;
		beforeLevel = i;
		float num2 = 0f;
		if (i > 0)
		{
			num2 = circle.GetRadius(i - 1) + offsetRadiusScale;
		}
		num2 *= fightParam.MoveRadiusScale;
		Vector2 vector2 = positionOffset;
		Vector2 normalized = vector2.normalized;
		for (int j = 0; j < loopCount; j++)
		{
			int num3 = UnityEngine.Random.Range(0, cosTable.Length);
			vector = new Vector2(cosTable[num3], sinTable[num3] * 0.5f) * num2;
			Vector2 rhs = vector - vector2;
			float magnitude = rhs.magnitude;
			if ((!collideBlock || !(Vector2.Dot(normalized, rhs) > -0.3f * magnitude)) && magnitude >= minMoveLength && (collideBlock || Vector2.Dot(lhs, rhs) > curveCosineLimit * magnitude) && (flag || !(UnityEngine.Random.value <= fightParam.DodgeCenter) || !_IsThroughCenter(vector, vector2)))
			{
				break;
			}
		}
		toPosition = vector;
	}

	private bool _IsThroughCenter(Vector2 a, Vector2 b)
	{
		a = Vector2.Scale(a, new Vector2(1f, 2f));
		b = Vector2.Scale(b, new Vector2(1f, 2f));
		Vector2 normalized = (a - b).normalized;
		Vector2 rhs = -b;
		return Vector2.Dot(normalized, rhs) > 0f && Mathf.Abs(normalized.x * rhs.y - normalized.y * rhs.x) < circle.GetRadius(0);
	}

	private void _SetFightParam(FishingRod rod)
	{
		int num = 0;
		FishingRodParam.Param param = rod.param;
		for (int i = 0; i < rod.param.Ratio.Length; i++)
		{
			int a = param.Ratio[i] + fightParam.Ratio[i];
			a = Mathf.Max(a, 1);
			fightParam.Ratio[i] = a;
			num += a;
		}
		fightParam.SumRatio = num;
		fightParam.DodgeCenter += param.DodgeCenter;
		fightParam.MinSpeedOffset += param.MinSpeedOffset;
		fightParam.MoveRadiusScale *= param.MoveRadiusScale;
		minMoveSpeed = Mathf.Max(minMoveSpeed + param.MinSpeed, FishingController.sInstance.LimitMinSpeed);
		maxMoveSpeed = Mathf.Max(maxMoveSpeed + param.MaxSpeed, FishingController.sInstance.LimitMaxSpeed);
	}

	private void _UpdateMoveSpeed()
	{
		moveSpeedSpanUpdateTimer -= Time.deltaTime;
		if (moveSpeedSpanUpdateTimer < 0f)
		{
			moveSpeedSpan = UnityEngine.Random.Range(minMoveSpeedSpan, maxMoveSpeedSpan);
			moveSpeedSpanUpdateTimer = moveSpeedSpan;
		}
		float num;
		if (moveSpeedSpan != 0f)
		{
			moveTime = (moveTime + Time.deltaTime) % moveSpeedSpan;
			num = moveTime / moveSpeedSpan;
		}
		else
		{
			moveTime = 0f;
			num = 0f;
		}
		num += num;
		if (num > 1f)
		{
			num = 2f - num;
		}
		minSpeed = Mathf.Lerp(maxMoveSpeed, minMoveSpeed, Mathf.Clamp01(positionOffset.magnitude / circle.GetMaxRadius() + fightParam.MinSpeedOffset));
		moveSpeed = Tween.GetEasingFunction(moveEaseType)(minSpeed, maxMoveSpeed, num);
		rippleParticle.maxEmission = Mathf.Lerp(minRippleEmission, maxRippleEmission, num);
	}

	private void Update()
	{
		_UpdateMoveSpeed();
		float num = Time.deltaTime;
		pullTimer -= num;
		quickTurnTimer -= num;
		if (moveSpeed < slowSpeedLimit)
		{
			num *= slowSpeedMultiplier;
		}
		float num2 = catPower;
		if (fishingCat.IsPulling() || (pullTimer < 0f && !fishingCat.IsPulling() && Vector2.Dot(base.transform.rotation * Vector2.up, catToCircle) > 0.9f))
		{
			fishingCat.PullFishingRod();
			pullTimer = pullInterval;
			num2 *= catPullPowerMultipier;
		}
		float num3 = rotateLimit;
		if (forceQuickTurn || (quickTurnTimer < 0f && moveSpeed > (minMoveSpeed + maxMoveSpeed) * 0.5f))
		{
			quickTurnTimer = fightParam.QuickTurnFreq;
			num3 *= 10f;
			forceQuickTurn = false;
		}
		if ((positionOffset - toPosition).sqrMagnitude < limitNextMoveDistance * limitNextMoveDistance)
		{
			_ResetMoveParam();
		}
		int num4 = 4;
		num /= (float)num4;
		Vector2 vector = Vector3.zero;
		Quaternion quaternion = base.transform.localRotation;
		float num5 = quaternion.eulerAngles.z;
		float num6 = 0f;
		for (int i = 0; i < num4; i++)
		{
			Vector2 vector2 = toPosition - positionOffset;
			float num7 = (Mathf.Atan2(0f - vector2.x, vector2.y) * 57.29578f + 360f) % 360f;
			if (Mathf.Abs(num7 - num5) > 180f)
			{
				num7 = Mathf.Sign(num7 - num5) * -360f;
			}
			float num8 = moveSpeed * num;
			float num9 = num8 * num3;
			float num10 = Mathf.Clamp(num7, num5 - num9, num5 + num9);
			float a = Mathf.Abs(num10 - num7);
			quaternion = Quaternion.Euler(0f, 0f, num10);
			float num11 = 1f - Mathf.Min(a, maxGapAngle) / maxGapAngle * maxLimitSpeedFromAngleGap;
			num6 += num8 * num11;
			Vector2 vector3 = quaternion * Vector2.up * (num8 * num11);
			positionOffset += vector3;
			vector += vector3;
			num5 = num10;
		}
		positionOffset += ((Vector2)(cat.transform.position - circle.transform.position) - positionOffset).normalized * (num2 * num);
		base.transform.position = circle.transform.position + (Vector3)Vector2.Scale(positionOffset, pathScale);
		base.transform.localRotation = quaternion;
		_NormalizePosition();
	}

	public void CollideBlock()
	{
		forceQuickTurn = true;
		_ResetMoveParam(true);
	}
}
