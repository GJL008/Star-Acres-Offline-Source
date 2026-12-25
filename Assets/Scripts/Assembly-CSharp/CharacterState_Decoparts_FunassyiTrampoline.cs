using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_FunassyiTrampoline : CharacterState_DecopartsBase
{
	private FunassyiTrampoline.RoutineParam routineParam;

	private Transform charaTransform;

	private Transform shadow;

	private Vector3 shadowLocalPosition;

	private Vector3 jumpPosition = Vector3.zero;

	private Vector3 beginPosition = Vector3.zero;

	private FunassyiTrampoline trampoline;

	private Vector3 shadowBeginPositon;

	private Vector3 shadowEndPosition;

	public static bool Used;

	private float velocity;

	private float positionY;

	private Vector3 basePositon = Vector3.zero;

	public CharacterState_Decoparts_FunassyiTrampoline(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_FunassyiTrampoline)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		if (decoparts != null)
		{
			((FunassyiTrampoline)decoparts).Finish();
		}
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		SetPosition(beginPosition);
		if (decoparts != null)
		{
			decoparts.transform.localScale = Vector3.one;
		}
		if (shadow != null)
		{
			shadow.localPosition = shadowLocalPosition;
		}
		RestoreShadow();
		RunAsyncAndBlockedResume(base.OnDecopartsMoving());
		yield return null;
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		routineParam = (FunassyiTrampoline.RoutineParam)param_;
		Vector3 basePosition = decoparts.transform.localPosition;
		beginPosition = GetPosition();
		trampoline = (FunassyiTrampoline)decoparts;
		charaTransform = character.transform;
		shadow = character.transform.Find("Shadow");
		animeManager.SetActiveShadow(false);
		jumpPosition = basePosition + routineParam.jumpPosition;
		shadowLocalPosition = shadow.localPosition;
		RunAsyncAndBlockedResume(_FirstJump());
		yield return null;
		basePositon = GetPosition();
		positionY = 0f;
		velocity = 0f;
		character.SetFront();
		playing = true;
		trampoline.Jumping = true;
		int jumpCount = Random.Range(4, 10);
		while (jumpCount > 0 && !RequestingAbort())
		{
			RunAsyncAndBlockedResume(_Jump());
			yield return null;
			jumpCount--;
		}
		playing = false;
		decoparts.transform.localScale = new Vector3(1f, 1f, 1f);
		RunAsyncAndBlockedResume(_LastJump(basePosition + routineParam.exitPoint[Random.Range(0, routineParam.exitPoint.Length)]));
		yield return null;
		animeManager.SetActiveShadow(true);
		trampoline.Jumping = false;
		if (!FriendIslandController.In())
		{
			Used = true;
		}
		if (!RequestingAbort())
		{
			GladAndQuit();
			yield return null;
		}
	}

	protected IEnumerator _Jump()
	{
		trampoline.PlaySE();
		bool quit1 = false;
		bool quit2 = false;
		float param2 = trampoline.param2 * Random.Range(0.9f, 1.1f);
		float param3 = trampoline.param3 * Random.Range(0.9f, 1.1f);
		float minVelocity = 0f;
		float dt = Time.deltaTime;
		while (true)
		{
			Vector3 position = GetPosition();
			int partition = 16;
			float dt2 = dt / (float)partition;
			for (int d = 0; d < partition; d++)
			{
				if (positionY > 0f)
				{
					velocity += trampoline.param1 * dt2;
					quit1 = true;
					if (quit2)
					{
						yield break;
					}
				}
				else if (velocity <= 0f)
				{
					velocity += (trampoline.param1 + positionY * param2) * dt2;
				}
				else
				{
					velocity += param3 * dt2;
					if (quit1)
					{
						quit2 = true;
					}
				}
				positionY += velocity * dt2;
			}
			Vector3 jump = Character.JumpVector;
			if (positionY > 0f)
			{
				decoparts.transform.localScale = Vector3.one;
			}
			else
			{
				float r = Mathf.Min(positionY / trampoline.param4, trampoline.param5);
				decoparts.transform.localScale = new Vector3(1f - r * trampoline.param6, 1f - r, 1f);
				jump.z = 0f;
			}
			Vector3 pos = jump * positionY;
			SetPosition(pos + basePositon);
			shadow.localPosition = shadowLocalPosition - pos;
			yield return null;
		}
	}

	private void _ResetShadowParam(Vector3 target)
	{
		shadowBeginPositon = character.transform.position + shadowLocalPosition;
		shadowEndPosition = character.transform.position + (target - charaTransform.localPosition) + shadowLocalPosition;
	}

	private void _ShadowLeap(float a)
	{
		shadow.position = Vector3.Lerp(shadowBeginPositon, shadowEndPosition, a);
	}

	private IEnumerator _FirstJump()
	{
		Vector3 fromPosition = charaTransform.localPosition;
		character.Direction = character.GetDirectionByVector(_GetCenter() - fromPosition);
		animeManager.PlayLoop(CharaAnime.Jump1, true);
		yield return null;
		RunAsyncAndBlockedResume(_Jump(fromPosition, jumpPosition));
		yield return null;
	}

	private Vector3 _GetCenter()
	{
		return decoparts.transform.localPosition + Vector3.up;
	}

	private IEnumerator _LastJump(Vector3 target)
	{
		character.Direction = character.GetDirectionByVector(target - _GetCenter());
		RunAsyncAndBlockedResume(_Jump(jumpPosition, target));
		yield return null;
		animeManager.PlayLoop(CharaAnime.Jump3, true);
		yield return null;
	}

	private IEnumerator _Jump(Vector3 from, Vector3 target)
	{
		_ResetShadowParam(target);
		animeManager.PlayLoop(CharaAnime.FunassyiJumpNyankoSequence, true);
		float time = animeManager.GetAnimeLength(CharaAnime.FunassyiJumpNyankoSequence);
		Bezier2 bezier = new Bezier2(from, (from + target) * 0.5f + Character.JumpVector * character.JumpHeight, target);
		for (float t = 0f; t <= time; t += Time.deltaTime)
		{
			float a = Mathf.Clamp01(t / time);
			charaTransform.localPosition = bezier.GetPointAtTime(a);
			shadow.position = Vector3.Lerp(shadowBeginPositon, shadowEndPosition, a);
			yield return null;
		}
		shadow.localPosition = shadowLocalPosition;
		charaTransform.localPosition = target;
	}
}
