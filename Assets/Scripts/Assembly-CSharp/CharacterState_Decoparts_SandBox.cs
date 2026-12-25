using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_SandBox : CharacterState_DecopartsBase
{
	private SandBox.RoutineParam routineParam;

	public CharacterState_Decoparts_SandBox(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_SandBox)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		RestoreShadow();
		if (decoparts != null)
		{
			((SandBox)decoparts).Finish(routineParam.useFlag);
		}
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		routineParam = (SandBox.RoutineParam)param_;
		SandBox SandBox = decoparts.GetComponent<SandBox>();
		Vector3 basePosition = decoparts.transform.localPosition;
		Vector3 entryPosition = decoparts.transform.localPosition + routineParam.entryPoint;
		Vector3 jumpPosition = decoparts.transform.localPosition + routineParam.actionPoint;
		Transform shadowTransform = animeManager.shadow.transform;
		exSprite sprite = shadowTransform.GetComponent<exSprite>();
		bool shadowActived = shadowTransform.gameObject.activeSelf;
		Vector3 beginShadow = character.transform.position + CharacterStateBase.DEFAULT_SHADOW_LOCALPOSITION;
		Vector3 endShadow = beginShadow - entryPosition + jumpPosition;
		bool TumbleFlag = Random.Range(1, 99) < routineParam.ProbabilityWillTumble;
		bool isAlreadyEmitParticle = false;
		bool isTumble = false;
		KeepGotoNoNormalize(entryPosition);
		yield return null;
		playing = true;
		character.Direction = (Character.DIRECTION)(((entryPosition.x < jumpPosition.x) ? 1 : 0) | 2);
		animeManager.Play(CharaAnime.Jump1);
		while (animeManager.IsPlaying())
		{
			yield return null;
		}
		Bezier2 bezier = generateBezier(entryPosition, jumpPosition, (!TumbleFlag) ? 2f : 0.35f);
		animeManager.Play(CharaAnime.Jump2);
		float totalTime = ((!TumbleFlag) ? animeManager.GetAnimeLength(CharaAnime.Jump2) : 1.1f);
		for (float t = 0f; t <= totalTime; t += Time.deltaTime)
		{
			float a = Mathf.Clamp01(t / totalTime);
			SetPosition(bezier.GetPointAtTime(a));
			bool active = false;
			if (a < 0.2f)
			{
				active = true;
				sprite.color = new Color(1f, 1f, 1f, 1f - a / 0.2f);
			}
			else if (a > 0.8f)
			{
				active = true;
				sprite.color = new Color(1f, 1f, 1f, (a - 1f + 0.2f) / 0.2f);
			}
			else
			{
				active = false;
			}
			if (shadowActived != active)
			{
				shadowActived = active;
				shadowTransform.gameObject.SetActive(active);
			}
			shadowTransform.position = Vector3.Lerp(beginShadow, endShadow, a);
			if (!isTumble && a > 0.3f && TumbleFlag)
			{
				isTumble = true;
				animeManager.Play(CharaAnime.Tumble1);
			}
			if (!isAlreadyEmitParticle && a > 0.6f && TumbleFlag)
			{
				isAlreadyEmitParticle = true;
				SandBox.EmitDustParticle(SandBox.DustMode.Tumble, entryPosition.x < jumpPosition.x);
			}
			yield return null;
		}
		if (TumbleFlag)
		{
			animeManager.Play(CharaAnime.Tumble2);
		}
		else
		{
			if (!routineParam.jumpMoveFlag)
			{
				SandBox.EmitDustParticle(SandBox.DustMode.None, entryPosition.x < jumpPosition.x);
			}
			animeManager.Play(CharaAnime.Jump3);
		}
		while (animeManager.IsPlaying())
		{
			yield return null;
		}
		RestoreShadow();
		character.Direction = (Character.DIRECTION)(((entryPosition.x < jumpPosition.x) ? 1 : 0) | 0);
		for (int index = 0; index < routineParam.actionType.Length; index++)
		{
			switch (routineParam.actionType[index])
			{
			case SandBox.ActionType.Glad:
				RunAsyncAndBlockedResume(_GladAnimation(3, entryPosition, jumpPosition));
				yield return null;
				break;
			case SandBox.ActionType.Look:
				RunAsyncAndBlockedResume(_LookingAnimation());
				yield return null;
				break;
			case SandBox.ActionType.Play:
				RunAsyncAndBlockedResume(_KumadeAnimation());
				yield return null;
				break;
			case SandBox.ActionType.Build:
				RunAsyncAndBlockedResume(_BuildingAnimation(3, entryPosition, jumpPosition));
				yield return null;
				break;
			case SandBox.ActionType.Sleep:
				RunAsyncAndBlockedResume(_SleepingAnimation());
				yield return null;
				break;
			case SandBox.ActionType.JumpMove:
				RunAsyncAndBlockedResume(_JumpAroundAnimation(basePosition));
				yield return null;
				break;
			}
		}
		SetLookDirectionLR(entryPosition);
		if (!routineParam.jumpMoveFlag)
		{
			Jump(entryPosition, 2f);
			yield return null;
		}
		else
		{
			RunAsyncAndBlockedResume(_GladAnimation(3, entryPosition, jumpPosition, false));
			yield return null;
		}
		playing = false;
	}

	private Bezier2 generateBezier(Vector3 from, Vector3 to, float jumpHeight)
	{
		return new Bezier2(from, (from + to) * 0.5f + Character.JumpVector * jumpHeight, to);
	}

	private IEnumerator _KumadeAnimation()
	{
		animeManager.PlayLoop(CharaAnime.Crouch);
		WaitForSecondWithRequestingAbort(Random.Range(0.3f, 0.8f));
		yield return null;
		float totalTime = 0f;
		while (totalTime < Random.Range(routineParam.minActionTime, routineParam.maxActionTime))
		{
			int repeatNum = Random.Range(1, 4);
			animeManager.Play(CharaAnime.Gathering, repeatNum);
			for (float t = 0f; t <= animeManager.GetAnimeLength(CharaAnime.Gathering) * (float)repeatNum; t += Time.deltaTime)
			{
				totalTime += Time.deltaTime;
				yield return null;
			}
			animeManager.Play(CharaAnime.GatheringFast, 3);
			for (float t2 = 0f; t2 <= animeManager.GetAnimeLength(CharaAnime.GatheringFast) * 3f + 0.1f; t2 += Time.deltaTime)
			{
				totalTime += Time.deltaTime;
				yield return null;
			}
		}
		animeManager.Play(CharaAnime.FarmCare);
		for (float t3 = 0f; t3 <= animeManager.GetAnimeLength(CharaAnime.FarmCare); t3 += Time.deltaTime)
		{
			totalTime += Time.deltaTime;
			yield return null;
		}
	}

	private IEnumerator _LookingAnimation()
	{
		animeManager.PlayLoop(CharaAnime.Crouch);
		WaitForSecondWithRequestingAbort(Random.Range(routineParam.minActionTime, routineParam.minActionTime + 2f));
		yield return null;
	}

	private IEnumerator _SleepingAnimation()
	{
		animeManager.Play(CharaAnime.SleepBegin);
		for (float t = 0f; t <= animeManager.GetAnimeLength(CharaAnime.SleepBegin); t += Time.deltaTime)
		{
			yield return null;
		}
		animeManager.PlayLoop(CharaAnime.Sleeping);
		WaitForSecondWithRequestingAbort(Random.Range(3, 5));
		yield return null;
		animeManager.Play(CharaAnime.SleepEnd);
		for (float t2 = 0f; t2 <= animeManager.GetAnimeLength(CharaAnime.SleepEnd); t2 += Time.deltaTime)
		{
			yield return null;
		}
	}

	private IEnumerator _BuildingAnimation(int MaxGladCount, Vector3 entryPosition, Vector3 jumpPosition)
	{
		SandBox SandBox = decoparts.GetComponent<SandBox>();
		int count = 0;
		while (count < MaxGladCount)
		{
			animeManager.PlayLoop(CharaAnime.HammerNoTool);
			exSpriteAnimation anime = animeManager.exSpriteAnime;
			while (animeManager.IsPlaying())
			{
				if (anime.GetCurFrameIndex() % 3 == 2)
				{
					SandBox.EmitDustParticle(SandBox.DustMode.Build, entryPosition.x < jumpPosition.x);
				}
				yield return null;
			}
			count++;
			yield return null;
		}
	}

	private IEnumerator _GladAnimation(int MaxGladCount, Vector3 entryPosition, Vector3 jumpPosition, bool WithParticle = true)
	{
		SandBox SandBox = decoparts.GetComponent<SandBox>();
		animeManager.PlayLoop(CharaAnime.Wait);
		WaitForSecondWithRequestingAbort(Random.Range(0.5f, 1.5f));
		yield return null;
		int count = 0;
		while (count < MaxGladCount)
		{
			animeManager.PlayLoop(CharaAnime.GladMute);
			exSpriteAnimation anime = animeManager.exSpriteAnime;
			while (animeManager.IsPlaying())
			{
				if (anime.GetCurFrameIndex() == 6 && WithParticle)
				{
					SandBox.EmitDustParticle(SandBox.DustMode.Glad, entryPosition.x < jumpPosition.x);
				}
				yield return null;
			}
			count++;
			yield return null;
		}
	}

	private IEnumerator _JumpAroundAnimation(Vector3 basePosition)
	{
		for (int i = 0; i < routineParam.JumpingPoints.Length; i++)
		{
			if (routineParam.JumpingPoints.Length / 2 <= i)
			{
				character.SetFront();
			}
			else
			{
				character.SetBack();
			}
			PlayJumpMotionAsync(routineParam.JumpingPoints[i] + basePosition, 7.2f, 1.5f);
			yield return null;
		}
	}
}
