using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class CharacterState_Decoparts_StarFesPond : CharacterState_DecopartsBase
{
	private StarFesPond.RoutineParam param;

	public CharacterState_Decoparts_StarFesPond(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_StarFesPond)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		if (decoparts != null)
		{
			((StarFesPond)decoparts).Finish(param.useMask);
		}
	}

	protected override IEnumerator DecopartsRoutine(object _param, bool resumed)
	{
		param = (StarFesPond.RoutineParam)_param;
		Vector3 basePosition = decoparts.transform.localPosition;
		Vector3 entryPoint = basePosition + param.entryPoint;
		for (int i = 0; i < param.jumpPoints.Count; i++)
		{
			List<Vector3> jumpPoints;
			List<Vector3> list = (jumpPoints = param.jumpPoints);
			int index2;
			int index = (index2 = i);
			Vector3 vector = jumpPoints[index2];
			list[index] = vector + basePosition;
		}
		if (param.jumpPoints.Count <= 1 || param.jumpWaitTimes.Length <= 1)
		{
			Debug.LogError("jumpPoints.Count <= 1");
			yield break;
		}
		character.SetFront();
		SetDirection();
		GotoWalkLinerNoNormalize(param.jumpPoints[0]);
		yield return null;
		if (param.jumpWaitTimes[0] > 0f)
		{
			WaitForSecondWithRequestingAbort(param.jumpWaitTimes[0]);
		}
		switch (param.actionType)
		{
		case StarFesPond.ActionType.BOAT:
			RunAsyncAndBlockedResume(OnActBoat(param));
			yield return null;
			break;
		case StarFesPond.ActionType.STEP_EDGE:
			RunAsyncAndBlockedResume(OnActEdge(param));
			yield return null;
			break;
		default:
			Debug.LogError("Unknown Action Type! type = " + param.actionType);
			break;
		}
	}

	private IEnumerator OnActBoat(StarFesPond.RoutineParam param)
	{
		float t = 0f;
		StarFesPond pond = decoparts as StarFesPond;
		RunAsyncAndBlockedResume(JumpToPoint(param.jumpPoints.ElementAtOrDefault(1), true, true, null, () =>
		{
			pond.PlayBoatAnim(StarFesPond.BoatAnimType.LANDING);
			pond.PlaySplash();
			animeManager.SetActiveShadow(false);
		}));
		yield return null;
		SetDirection();
		animeManager.Play(CharaAnime.Sitdown);
		float sitTime = animeManager.GetAnimeLength(CharaAnime.Sitdown);
		Vector3 basePos = GetPosition();
		for (; t < sitTime; t += Time.deltaTime)
		{
			SetPosition(basePos - Vector3.up * (t / sitTime) * 0.5f);
			yield return null;
		}
		animeManager.Play(CharaAnime.Sit);
		SetPosition(basePos - Vector3.up * 0.5f);
		yield return null;
		Vector3 boatBasePos = pond.GetBoatTrans().localPosition;
		Vector3 charaBasePos = GetPosition();
		pond.StopBoatAnim();
		pond.PlayBoatAnim(StarFesPond.BoatAnimType.STAY);
		for (float waitTime = param.jumpWaitTimes.ElementAtOrDefault(1); waitTime > 0f; waitTime -= Time.deltaTime)
		{
			SetPosition(charaBasePos + (pond.GetBoatTrans().localPosition - boatBasePos));
			yield return null;
		}
		pond.StopBoatAnim();
		SetPosition(GetPosition() + Vector3.up * 0.5f);
		RunAsyncAndBlockedResume(JumpToPoint(param.jumpPoints.ElementAtOrDefault(2), false, false, () =>
		{
			pond.PlayBoatAnim(StarFesPond.BoatAnimType.LANDING);
			pond.PlaySplash();
		}));
		yield return null;
	}

	private IEnumerator OnActEdge(StarFesPond.RoutineParam param)
	{
		for (int i = 1; i < param.jumpPoints.Count; i++)
		{
			Vector3 pos = param.jumpPoints.ElementAtOrDefault(i);
			RunAsyncAndBlockedResume(JumpToPoint(pos));
			yield return null;
			float waitTime = param.jumpWaitTimes.ElementAtOrDefault(i);
			if (waitTime > 0f)
			{
				WaitForSecondWithRequestingAbort(waitTime);
				yield return null;
			}
		}
	}

	private IEnumerator JumpToPoint(Vector3 pos, bool isFront = true, bool isReverse = false, Action _onJump = null, Action _onLand = null)
	{
		SetDirection(isReverse);
		if (isFront)
		{
			character.SetFront();
		}
		else
		{
			character.SetBack();
		}
		animeManager.Play(CharaAnime.Jump1);
		while (animeManager.IsPlaying())
		{
			yield return null;
		}
		if (_onJump != null)
		{
			_onJump();
		}
		Bezier2 bezier = new Bezier2(GetPosition(), (GetPosition() + pos) * 0.5f + Character.JumpVector * 2f, pos);
		animeManager.SetActiveShadow(false);
		SetDirection(isReverse);
		if (isFront)
		{
			character.SetFront();
		}
		else
		{
			character.SetBack();
		}
		animeManager.Play(CharaAnime.Jump2);
		float time = animeManager.GetAnimeLength(CharaAnime.Jump2);
		float t = 0f;
		while (animeManager.IsPlaying())
		{
			SetPosition(bezier.GetPointAtTime(Mathf.Clamp01(t / time)));
			yield return null;
			t += Time.deltaTime;
		}
		SetPosition(bezier.GetPointAtTime(1f));
		animeManager.SetActiveShadow(true);
		if (_onLand != null)
		{
			_onLand();
		}
		SetDirection(isReverse);
		if (isFront)
		{
			character.SetFront();
		}
		else
		{
			character.SetBack();
		}
		animeManager.Play(CharaAnime.Jump3);
		while (animeManager.IsPlaying())
		{
			yield return null;
		}
	}
}
