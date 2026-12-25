using System;
using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_StarFesCastle : CharacterState_DecopartsBase
{
	private StarFesCastle.RoutineParam param;

	public CharacterState_Decoparts_StarFesCastle(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_StarFesCastle)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		if (decoparts != null)
		{
			((StarFesCastle)decoparts).Finish(param.useMask);
		}
	}

	protected override IEnumerator DecopartsRoutine(object _param, bool resumed)
	{
		param = (StarFesCastle.RoutineParam)_param;
		Vector3 basePosition = decoparts.transform.localPosition;
		Vector3 entryPoint = basePosition + param.entryPoint;
		character.SetFront();
		SetDirection();
		SetPosition(entryPoint);
		WaitForSecondWithRequestingAbort(0.5f);
		switch (param.type)
		{
		case StarFesCastle.ActionType.ENTER:
			RunAsyncAndBlockedResume(OnEnterCastle(param));
			yield return null;
			GotoWalkLinerNoNormalize(entryPoint);
			yield return null;
			break;
		case StarFesCastle.ActionType.CLIMB:
			RunAsyncAndBlockedResume(OnClimbCastle(param));
			yield return null;
			break;
		default:
			Debug.LogError("Unknown Action Type!! type = " + param.type);
			break;
		}
	}

	private IEnumerator OnEnterCastle(StarFesCastle.RoutineParam param)
	{
		Vector3 basePos = decoparts.transform.localPosition;
		StarFesCastle deco = decoparts as StarFesCastle;
		GotoWalkLinerNoNormalize(param.inPoints[0] + basePos);
		yield return null;
		SetDirection(true);
		WaitForSecondWithRequestingAbort(0.8f);
		yield return null;
		deco.OpenDoor();
		WaitForSecondWithRequestingAbort(0.2f);
		yield return null;
		GotoWalkLinerNoNormalize(param.inPoints[1] + basePos, null, 1.5f);
		yield return null;
		GotoWalkLinerNoNormalize(param.inPoints[2] + basePos, null, 1.5f);
		yield return null;
		deco.CloseDoor();
		SetPosition(param.inPoints[3] + basePos);
		RunAsyncAndBlockedResume(OnLighting(param.waitTime, 1f, 0f));
		yield return null;
		SetPosition(param.outPoints[0] + basePos);
		yield return null;
		deco.OpenDoor();
		GotoWalkLinerNoNormalize(param.outPoints[1] + basePos);
		yield return null;
		SetPosition(param.outPoints[2] + basePos);
		GotoWalkLinerNoNormalize(param.outPoints[3] + basePos);
		yield return null;
		deco.CloseDoor();
	}

	private IEnumerator OnClimbCastle(StarFesCastle.RoutineParam param)
	{
		Vector3 basePos = decoparts.transform.localPosition;
		GotoWalkLinerNoNormalize(param.inPoints[0] + basePos);
		yield return null;
		StarFesCastle.RoutineParam param2 = default(StarFesCastle.RoutineParam);
		RunAsyncAndBlockedResume(JumpToPoint(param.inPoints[1] + basePos, false, null, () =>
		{
			Vector3 position = GetPosition();
			SetPosition(new Vector3(position.x, position.y, param2.inPoints[1].z + basePos.z));
		}));
		yield return null;
		SetPosition(param.inPoints[2] + basePos);
		character.SetFront();
		animeManager.PlayLoop(CharaAnime.Glad);
		WaitForSecondWithRequestingAbort(animeManager.GetAnimeLength(CharaAnime.Glad));
		yield return null;
		GotoWalkLinerNoNormalize(param.inPoints[3] + basePos);
		yield return null;
		animeManager.PlayLoop(CharaAnime.Wait);
		WaitForSecondWithRequestingAbort(2f);
		yield return null;
		animeManager.PlayLoop(CharaAnime.Sing);
		WaitForSecondWithRequestingAbort(param.waitTime);
		yield return null;
		RunAsyncAndBlockedResume(JumpToPoint(param.outPoints[0] + basePos, true, null, () =>
		{
			Vector3 position = GetPosition();
			SetPosition(new Vector3(position.x, position.y, param2.outPoints[0].z + basePos.z));
		}));
		yield return null;
	}

	private IEnumerator OnLighting(float totalTime, float startTime, float endTime)
	{
		StarFesCastle deco = decoparts as StarFesCastle;
		if (startTime > 0f)
		{
			WaitForSecondWithRequestingAbort(startTime);
			yield return null;
		}
		float time = totalTime - (startTime + endTime);
		float dt = 0f;
		float alpha = 0f;
		float st = 0.5f;
		float et = 0.5f;
		float wt = 2f;
		int cnt = (int)(time / (st + et + wt * 2f));
		int mode = 0;
		deco.SetLump(true);
		while (time > 0f)
		{
			if (cnt > 0)
			{
				switch (mode)
				{
				case 0:
					alpha = 1f / st * dt;
					if (dt >= st)
					{
						alpha = 1f;
						mode = 1;
						dt = 0f;
					}
					deco.SetLumpAlpha(alpha);
					break;
				case 1:
					if (dt >= wt)
					{
						mode = ((alpha > 0f) ? 2 : 0);
						dt = 0f;
					}
					break;
				case 2:
					alpha = 1f - 1f / et * dt;
					if (dt >= et)
					{
						alpha = 0f;
						mode = 1;
						dt = 0f;
						cnt--;
					}
					deco.SetLumpAlpha(alpha);
					break;
				}
			}
			yield return null;
			time -= Time.deltaTime;
			dt += Time.deltaTime;
		}
		deco.SetLump(false);
		if (endTime >= 0f)
		{
			WaitForSecondWithRequestingAbort(endTime);
			yield return null;
		}
	}

	private IEnumerator JumpToPoint(Vector3 pos, bool isFront = true, Action _onJump = null, Action _onReverseY = null, Action _onLand = null)
	{
		SetDirection();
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
		SetDirection();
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
		bool isFirst = true;
		Vector3 prevMove = Vector3.zero;
		Vector3 prevPos = GetPosition();
		while (animeManager.IsPlaying())
		{
			Vector3 curPos = bezier.GetPointAtTime(Mathf.Clamp01(t / time));
			Vector3 curMove = curPos - prevPos;
			SetPosition(new Vector3(curPos.x, curPos.y, GetPosition().z));
			if (isFirst)
			{
				isFirst = false;
			}
			else if (GetSign(curMove.y) != GetSign(prevMove.y) && _onReverseY != null)
			{
				_onReverseY();
			}
			prevPos = curPos;
			prevMove = curMove;
			yield return null;
			t += Time.deltaTime;
		}
		SetPosition(bezier.GetPointAtTime(1f));
		if (_onLand != null)
		{
			_onLand();
		}
		animeManager.SetActiveShadow(true);
		SetDirection();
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

	private int GetSign(float val)
	{
		return Convert.ToInt32(val > 0f) - Convert.ToInt32(val < 0f);
	}
}
