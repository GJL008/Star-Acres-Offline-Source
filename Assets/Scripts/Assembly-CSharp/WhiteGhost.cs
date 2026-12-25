using UnityEngine;

public class WhiteGhost : DecopartsManager
{
	public class RoutineParam
	{
		public Vector3 entryPoint;
	}

	private enum VisiableState
	{
		Visiable = 0,
		Invisiable = 1
	}

	[SerializeField]
	private Vector3 entryPoint;

	[SerializeField]
	private CharacterState changeState = CharacterState.Decoparts_WhiteGhost;

	[SerializeField]
	private bool EnableInvisiable;

	[SerializeField]
	private exSprite[] invisiableSprites;

	[SerializeField]
	private float disappearTime = 1f;

	[SerializeField]
	private float disappearAlpha = 0.15f;

	[SerializeField]
	private float minInvisiableTime = 2f;

	[SerializeField]
	private float maxInvisiableTime = 5f;

	[SerializeField]
	private float minVisiableTime = 10f;

	[SerializeField]
	private float maxVisiableTime = 15f;

	public float time;

	private VisiableState state;

	private Vector2[] defaultScale;

	private Vector2[] targetScale;

	private Color[] defaultColor;

	private Color[] targetColor;

	public override Vector3[] GetEntryPoints()
	{
		return RevisionTurn(new Vector3[1] { entryPoint });
	}

	private void Start()
	{
		time = Random.Range(minVisiableTime, maxVisiableTime);
		defaultColor = new Color[invisiableSprites.Length];
		targetColor = new Color[invisiableSprites.Length];
		defaultScale = new Vector2[invisiableSprites.Length];
		targetScale = new Vector2[invisiableSprites.Length];
		for (int i = 0; i < invisiableSprites.Length; i++)
		{
			exSprite exSprite2 = invisiableSprites[i];
			Vector2 vector = RevisionTurn(exSprite2.scale);
			defaultScale[i] = vector;
			targetScale[i] = vector * 1.25f;
			Color color = exSprite2.color;
			defaultColor[i] = color;
			color.a *= disappearAlpha;
			targetColor[i] = color;
		}
	}

	protected override void Update()
	{
		base.Update();
		if (!EnableInvisiable || invisiableSprites.Length == 0)
		{
			return;
		}
		if (!objManager.IsFixed())
		{
			_SetDefaultColor();
			state = VisiableState.Visiable;
			time = Random.Range(minVisiableTime, maxVisiableTime);
			return;
		}
		time -= Time.deltaTime;
		if (time > 0f)
		{
			return;
		}
		float num = 0f;
		num = ((state != VisiableState.Visiable) ? ((0f - time) / disappearTime) : ((disappearTime + time) / disappearTime));
		num = Mathf.Clamp01(num);
		_SetColor(num);
		if (0f - time > disappearTime)
		{
			if (state == VisiableState.Visiable)
			{
				state = VisiableState.Invisiable;
				time = Random.Range(minInvisiableTime, maxInvisiableTime);
			}
			else
			{
				state = VisiableState.Visiable;
				time = Random.Range(minVisiableTime, maxVisiableTime);
			}
		}
	}

	private void _SetDefaultColor()
	{
		for (int i = 0; i < invisiableSprites.Length; i++)
		{
			exSprite exSprite2 = invisiableSprites[i];
			exSprite2.color = defaultColor[i];
			exSprite2.scale = RevisionTurn(defaultScale[i]);
		}
	}

	private void _SetColor(float a)
	{
		for (int i = 0; i < invisiableSprites.Length; i++)
		{
			exSprite exSprite2 = invisiableSprites[i];
			exSprite2.color = Color.Lerp(targetColor[i], defaultColor[i], a);
			Vector2 vector = Vector2.Lerp(targetScale[i], defaultScale[i], a);
			exSprite2.scale = RevisionTurn(vector);
		}
	}

	protected override Param IsUsable(Character chara)
	{
		if (state == VisiableState.Invisiable && time > 0f)
		{
			time = Mathf.Min(time, 1f);
			return null;
		}
		Vector3 vector = chara.transform.localPosition - base.transform.localPosition;
		Vector3 vector2 = RevisionTurn(entryPoint);
		RoutineParam routineParam = new RoutineParam();
		routineParam.entryPoint = vector2;
		return CreateParam(changeState, routineParam);
	}
}
