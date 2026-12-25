using System.Collections.Generic;
using UnityEngine;

public class AnimalAction : MonoBehaviour
{
	private enum State
	{
		None = 0,
		Hungry = 1,
		Walk = 2
	}

	[SerializeField]
	private float walkSpeed = 2f;

	[SerializeField]
	private float waitActionFreq = 2f;

	protected exSprite sprite;

	protected exSpriteAnimation spriteAnimation;

	protected AnimalManager animalManager;

	protected string lowerName;

	protected DomesticAnimalManager domesticAnimalManage;

	private State beforeState;

	[SerializeField]
	private float JumpTime = 1f / 3f;

	private float jumpTimeCount = -1f;

	private Vector3 jumpStartPosition = Vector3.zero;

	private Vector3 jumpTopPosition = Vector3.zero;

	private int movePointIndex = -1;

	private Vector3 fromPosition;

	private Vector3 toPosition;

	private float moveTime;

	private float moveTimeCount;

	private float waitTimeCountdown = float.MaxValue;

	private int waitCount = -1;

	protected virtual void Awake()
	{
		sprite = GetComponent<exSprite>();
		spriteAnimation = GetComponent<exSpriteAnimation>();
		animalManager = GetComponent<AnimalManager>();
		lowerName = base.transform.name.ToLower();
		domesticAnimalManage = animalManager.m_Parent.GetComponent<DomesticAnimalManager>();
		base.transform.localPosition = NormalizePosition(base.transform.localPosition);
	}

	private static State ConvertState(AnimalManager.AnimalState state)
	{
		switch (state)
		{
		case AnimalManager.AnimalState.NONE:
		case AnimalManager.AnimalState.FINISH:
			return State.Hungry;
		case AnimalManager.AnimalState.GROWING:
			return State.Walk;
		default:
			return State.None;
		}
	}

	public void Jump()
	{
		Vector3 vector = new Vector3(0f, 1f, -0.57735056f);
		if (spriteAnimation != null)
		{
			spriteAnimation.Play(lowerName + "_walk");
		}
		jumpTimeCount = 0f;
		jumpStartPosition = base.transform.localPosition;
		jumpTopPosition = jumpStartPosition + vector;
	}

	private void UpdateJump()
	{
		jumpTimeCount += Time.deltaTime;
		float num = Mathf.Clamp01(jumpTimeCount / JumpTime);
		if (num < 0.5f)
		{
			num += num;
			base.transform.localPosition = Vector3.Lerp(jumpStartPosition, jumpTopPosition, num);
		}
		else
		{
			num = num + num - 1f;
			base.transform.localPosition = Vector3.Lerp(jumpTopPosition, jumpStartPosition, num);
		}
		if (jumpTimeCount >= JumpTime)
		{
			base.transform.localPosition = jumpStartPosition;
			jumpTimeCount = -1f;
		}
	}

	private void _Start(State state)
	{
		switch (state)
		{
		case State.Hungry:
			StartHungry();
			break;
		case State.Walk:
			StartWalk();
			break;
		}
	}

	private void _Update(State state)
	{
		switch (state)
		{
		case State.Hungry:
			UpdateHungry();
			break;
		case State.Walk:
			UpdateWalk();
			break;
		}
	}

	private void _End(State state)
	{
		switch (state)
		{
		case State.Hungry:
			EndHungry();
			break;
		case State.Walk:
			EndWalk();
			break;
		}
	}

	private void Update()
	{
		if (jumpTimeCount >= 0f)
		{
			UpdateJump();
			return;
		}
		State state = ConvertState(animalManager.m_State);
		if (beforeState != state)
		{
			_End(beforeState);
			_Start(state);
			beforeState = state;
		}
		_Update(state);
	}

	public void SetStart()
	{
		State state = ConvertState(animalManager.m_State);
		_Start(state);
	}

	protected virtual void StartHungry()
	{
		if (spriteAnimation != null)
		{
			spriteAnimation.Play(lowerName + "_hungry");
		}
	}

	protected virtual void EndHungry()
	{
	}

	protected virtual void UpdateHungry()
	{
		if (!(spriteAnimation == null))
		{
			string text = lowerName + "_hungry";
			if (!spriteAnimation.IsPlaying(text))
			{
				spriteAnimation.Play(text);
			}
		}
	}

	protected virtual void StartWalk()
	{
		waitTimeCountdown = Random.value * waitActionFreq;
		waitCount = -1;
		_SetNextMovePoint();
	}

	protected virtual void EndWalk()
	{
		domesticAnimalManage.ResetMovePoint(movePointIndex);
	}

	protected void _SetNextMovePoint()
	{
		string text = lowerName + "_walk";
		if (!spriteAnimation.IsPlaying(text))
		{
			spriteAnimation.Play(text);
		}
		KeyValuePair<Vector3, int> movePoint = domesticAnimalManage.GetMovePoint(movePointIndex);
		fromPosition = NormalizePosition(base.transform.localPosition);
		toPosition = NormalizePosition(movePoint.Key);
		movePointIndex = movePoint.Value;
		moveTime = (toPosition - fromPosition).magnitude / (Random.Range(0.9f, 1.1f) * walkSpeed);
		moveTimeCount = 0f;
	}

	protected virtual void UpdateWalk()
	{
		float deltaTime = Time.deltaTime;
		waitTimeCountdown -= deltaTime;
		if (waitTimeCountdown <= 0f)
		{
			if (waitCount < 0)
			{
				waitCount = Random.Range(2, 5);
			}
			if (waitCount > 0)
			{
				string text = lowerName + "_wait";
				if (!spriteAnimation.IsPlaying(text))
				{
					waitCount--;
					spriteAnimation.Play(text);
				}
				return;
			}
			waitTimeCountdown = Random.Range(0.8f, 1.2f) * waitActionFreq;
			waitCount--;
			spriteAnimation.Play(lowerName + "_walk");
		}
		moveTimeCount += deltaTime;
		float t = Mathf.Clamp01(moveTimeCount / moveTime);
		base.transform.localPosition = Vector3.Lerp(fromPosition, toPosition, t);
		_SetSpriteDirection(fromPosition.x < toPosition.x);
		if (moveTimeCount >= moveTime)
		{
			waitTimeCountdown -= 2f;
			_SetNextMovePoint();
		}
	}

	private void _SetSpriteDirection(bool left)
	{
		Vector2 scale = sprite.scale;
		scale.x = ((!left) ? (0f - Mathf.Abs(scale.x)) : Mathf.Abs(scale.x));
		sprite.scale = scale;
	}

	private static Vector3 NormalizePosition(Vector3 p)
	{
		p.z = p.y / 750f;
		return p;
	}
}
