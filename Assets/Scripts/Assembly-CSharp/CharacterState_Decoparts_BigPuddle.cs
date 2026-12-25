using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_BigPuddle : CharacterState_DecopartsBase
{
	private BigPuddle puddle;

	private BigPuddle.RoutineParam routineParam;

	private Vector3 fromPosition;

	private Vector3 middlePosition;

	private Vector3 actionPosition;

	private GameObject rippleEffect;

	private Vector3 ripplePosition;

	private Vector3 ripplePosition1;

	public CharacterState_Decoparts_BigPuddle(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_BigPuddle)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		RestoreShadow();
		if (puddle != null)
		{
			puddle.Finish(routineParam.useFlag);
		}
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		if (puddle != null)
		{
			RestoreShadow();
			puddle.Finish(routineParam.useFlag);
		}
		RunAsyncAndBlockedResume(base.OnDecopartsMoving());
		yield return null;
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		puddle = (BigPuddle)decoparts;
		routineParam = (BigPuddle.RoutineParam)param_;
		Vector3 basePosition = decoparts.transform.localPosition;
		fromPosition = basePosition + routineParam.entryPoint;
		middlePosition = basePosition + routineParam.middlePoint;
		actionPosition = basePosition + routineParam.actionPoint;
		rippleEffect = routineParam.ripple;
		switch (routineParam.index)
		{
		case 0:
			ripplePosition = basePosition + routineParam.ripplePoint;
			ripplePosition1 = basePosition + routineParam.ripplePoint1;
			break;
		case 1:
			ripplePosition = basePosition + routineParam.ripplePoint2;
			ripplePosition1 = basePosition + routineParam.ripplePoint3;
			break;
		case 2:
			ripplePosition = basePosition + routineParam.ripplePoint4;
			ripplePosition = basePosition + routineParam.ripplePoint5;
			break;
		}
		animeManager.SetActiveShadow(false);
		RunAsyncAndBlockedResume(_JumpTo());
		yield return null;
		int animNum = Random.Range(0, 6);
		float actionTime = Random.Range(routineParam.minActionTime, routineParam.maxActionTime);
		RunAsyncAndBlockedResume(_GladAction());
		yield return null;
		SetLookDirection(actionPosition);
		animeManager.SetActiveShadow(false);
		puddle.StopRippleAnimation(routineParam.index);
		PlayJumpMotionAsync(actionPosition);
		yield return null;
	}

	private IEnumerator _GladAction()
	{
		int term_count = 0;
		int term_playCount = Random.Range(3, 3);
		while (term_count < term_playCount && !RequestingAbort())
		{
			int count = 0;
			int lastRippleCount = -1;
			int playCount = Random.Range(3, 3);
			while (count < playCount && !RequestingAbort())
			{
				character.Direction = ((fromPosition.x < middlePosition.x) ? Character.DIRECTION.Right : Character.DIRECTION.Left);
				animeManager.Play(CharaAnime.GladMute);
				exSpriteAnimation anime = animeManager.exSpriteAnime;
				while (animeManager.IsPlaying())
				{
					if (anime.GetCurFrameIndex() == 6 && lastRippleCount != count)
					{
						GameObject ripple = Object.Instantiate(rippleEffect);
						GameObject ripple2 = Object.Instantiate(rippleEffect);
						ripple.SetParent(decoparts.transform);
						ripple2.SetParent(decoparts.transform);
						ripple.transform.position = ripplePosition;
						ripple2.transform.position = ripplePosition1;
						EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.Ripple);
						lastRippleCount = count;
					}
					yield return null;
				}
				count++;
				yield return null;
			}
			animeManager.Play(CharaAnime.Wait);
			while (animeManager.IsPlaying())
			{
				yield return null;
			}
			term_count++;
			yield return null;
		}
	}

	private IEnumerator _JumpTo()
	{
		Bezier2 bezier = new Bezier2(fromPosition, (fromPosition + middlePosition) * 0.5f + Character.JumpVector * 2f, middlePosition);
		SetLookDirection(middlePosition);
		animeManager.Play(CharaAnime.Jump1);
		while (animeManager.IsPlaying())
		{
			yield return null;
		}
		animeManager.Play(CharaAnime.Jump2);
		float time = animeManager.GetAnimeLength(CharaAnime.Jump2);
		float t = 0f;
		while (animeManager.IsPlaying())
		{
			float a = Mathf.Clamp01(t / time);
			SetPosition(bezier.GetPointAtTime(a));
			t += Time.deltaTime;
			yield return null;
		}
		puddle.PlayRippleAnimation(routineParam.index);
		GameObject ripple = Object.Instantiate(rippleEffect);
		GameObject ripple2 = Object.Instantiate(rippleEffect);
		ripple.SetParent(decoparts.transform);
		ripple2.SetParent(decoparts.transform);
		ripple.transform.position = ripplePosition;
		ripple2.transform.position = ripplePosition1;
		EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.Ripple);
		character.Direction = ((fromPosition.x < middlePosition.x) ? Character.DIRECTION.Right : Character.DIRECTION.Left);
		SetPosition(middlePosition);
		animeManager.Play(CharaAnime.Jump3);
		while (animeManager.IsPlaying())
		{
			yield return null;
		}
	}
}
