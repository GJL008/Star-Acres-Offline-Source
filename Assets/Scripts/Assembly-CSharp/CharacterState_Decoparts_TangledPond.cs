using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_TangledPond : CharacterState_DecopartsBase
{
	private Vector3 defaultPosition = Vector3.zero;

	private TangledPond.RoutineParam routineParam;

	public CharacterState_Decoparts_TangledPond(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_TangledPond)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		if (decoparts != null)
		{
			((TangledPond)decoparts).Finish(routineParam.useFlag);
		}
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		RunAsyncAndBlockedResume(base.OnDecopartsMoving());
		playing = false;
		if (decoparts != null)
		{
			((TangledPond)decoparts).Finish(routineParam.useFlag);
		}
		yield return null;
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		routineParam = (TangledPond.RoutineParam)param_;
		TangledPond bigpond = (TangledPond)decoparts;
		defaultPosition = GetPosition();
		Vector3 entryPosition = decoparts.transform.localPosition + routineParam.entryPoint;
		Vector3 jumpStartPoint = decoparts.transform.localPosition + routineParam.jumpStartPoint;
		Vector3[] jumpPoint = new Vector3[3]
		{
			decoparts.transform.localPosition + routineParam.jumpPoint[0],
			decoparts.transform.localPosition + routineParam.jumpPoint[1],
			decoparts.transform.localPosition + routineParam.jumpPoint[2]
		};
		Vector3 jumpFinishPoint = decoparts.transform.localPosition + routineParam.jumpFinishPoint;
		Vector3 exitPosition = decoparts.transform.localPosition + routineParam.exitPoint;
		Vector3 sitPosition = decoparts.transform.localPosition + routineParam.sitPoint;
		Vector3 landingPosition = decoparts.transform.localPosition + routineParam.landingPoint;
		playing = true;
		GotoRunningLinerNoNormalize(jumpStartPoint);
		yield return null;
		if (routineParam.isSit)
		{
			Bezier2 bezier = new Bezier2(jumpStartPoint, (jumpStartPoint + landingPosition) * 0.5f + Character.JumpVector * 2f, landingPosition);
			SetDirection();
			character.SetFront();
			animeManager.Play(CharaAnime.Jump1);
			while (animeManager.IsPlaying())
			{
				yield return null;
			}
			SetDirection();
			character.SetFront();
			animeManager.SetActiveShadow(false);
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
			SetPosition(bezier.GetPointAtTime(1f));
			bigpond.LandingAnimation();
			bigpond.PlayRipple();
			SetDirection();
			character.SetFront();
			animeManager.Play(CharaAnime.Jump3);
			while (animeManager.IsPlaying())
			{
				yield return null;
			}
			animeManager.PlayLoop(CharaAnime.Sit);
			SetPosition(sitPosition);
			float time_sit = Random.Range(routineParam.minSitTime, routineParam.maxSitTime);
			float t_sit = 0f;
			while (time_sit > t_sit)
			{
				t_sit += Time.deltaTime;
				yield return null;
			}
			SetPosition(landingPosition);
			bezier = new Bezier2(landingPosition, (landingPosition + jumpFinishPoint) * 0.5f + Character.JumpVector * 2f, jumpFinishPoint);
			SetDirection();
			character.SetFront();
			animeManager.Play(CharaAnime.Jump1);
			while (animeManager.IsPlaying())
			{
				yield return null;
			}
			bigpond.LandingAnimation();
			SetDirection();
			character.SetFront();
			animeManager.Play(CharaAnime.Jump2);
			time = animeManager.GetAnimeLength(CharaAnime.Jump2);
			t = 0f;
			while (animeManager.IsPlaying())
			{
				float a2 = Mathf.Clamp01(t / time);
				SetPosition(bezier.GetPointAtTime(a2));
				t += Time.deltaTime;
				yield return null;
			}
			SetPosition(bezier.GetPointAtTime(1f));
			SetDirection();
			character.SetFront();
			animeManager.SetActiveShadow(true);
			animeManager.Play(CharaAnime.Jump3);
			while (animeManager.IsPlaying())
			{
				yield return null;
			}
		}
		else
		{
			Bezier2 bezier2 = new Bezier2(jumpStartPoint, (jumpStartPoint + jumpPoint[0]) * 0.5f + Character.JumpVector * 2f, jumpPoint[0]);
			SetDirection(true);
			character.SetFront();
			animeManager.Play(CharaAnime.Jump1);
			while (animeManager.IsPlaying())
			{
				yield return null;
			}
			SetDirection(true);
			character.SetFront();
			animeManager.SetActiveShadow(false);
			animeManager.Play(CharaAnime.Jump2);
			float time2 = animeManager.GetAnimeLength(CharaAnime.Jump2);
			float t2 = 0f;
			while (animeManager.IsPlaying())
			{
				float a3 = Mathf.Clamp01(t2 / time2);
				SetPosition(bezier2.GetPointAtTime(a3));
				t2 += Time.deltaTime;
				yield return null;
			}
			SetPosition(bezier2.GetPointAtTime(1f));
			SetDirection(true);
			character.SetFront();
			animeManager.Play(CharaAnime.Jump3);
			while (animeManager.IsPlaying())
			{
				yield return null;
			}
			bezier2 = new Bezier2(jumpPoint[0], (jumpPoint[0] + jumpPoint[1]) * 0.5f + Character.JumpVector * 2f, jumpPoint[1]);
			SetDirection(true);
			character.SetFront();
			animeManager.Play(CharaAnime.Jump1);
			while (animeManager.IsPlaying())
			{
				yield return null;
			}
			SetDirection(true);
			character.SetFront();
			animeManager.Play(CharaAnime.Jump2);
			time2 = animeManager.GetAnimeLength(CharaAnime.Jump2);
			t2 = 0f;
			while (animeManager.IsPlaying())
			{
				float a4 = Mathf.Clamp01(t2 / time2);
				SetPosition(bezier2.GetPointAtTime(a4));
				t2 += Time.deltaTime;
				yield return null;
			}
			SetPosition(bezier2.GetPointAtTime(1f));
			SetDirection(true);
			character.SetFront();
			animeManager.Play(CharaAnime.Jump3);
			while (animeManager.IsPlaying())
			{
				yield return null;
			}
			bezier2 = new Bezier2(jumpPoint[1], (jumpPoint[1] + jumpPoint[2]) * 0.5f + Character.JumpVector * 2f, jumpPoint[2]);
			SetDirection(true);
			character.SetFront();
			animeManager.Play(CharaAnime.Jump1);
			while (animeManager.IsPlaying())
			{
				yield return null;
			}
			SetDirection(true);
			character.SetFront();
			animeManager.Play(CharaAnime.Jump2);
			time2 = animeManager.GetAnimeLength(CharaAnime.Jump2);
			t2 = 0f;
			while (animeManager.IsPlaying())
			{
				float a5 = Mathf.Clamp01(t2 / time2);
				SetPosition(bezier2.GetPointAtTime(a5));
				t2 += Time.deltaTime;
				yield return null;
			}
			SetPosition(bezier2.GetPointAtTime(1f));
			SetDirection(true);
			character.SetFront();
			animeManager.Play(CharaAnime.Jump3);
			while (animeManager.IsPlaying())
			{
				yield return null;
			}
			bezier2 = new Bezier2(jumpPoint[2], (jumpPoint[2] + jumpFinishPoint) * 0.5f + Character.JumpVector * 2f, jumpFinishPoint);
			SetDirection(true);
			character.SetFront();
			animeManager.Play(CharaAnime.Jump1);
			while (animeManager.IsPlaying())
			{
				yield return null;
			}
			SetDirection(true);
			character.SetFront();
			animeManager.Play(CharaAnime.Jump2);
			time2 = animeManager.GetAnimeLength(CharaAnime.Jump2);
			t2 = 0f;
			while (animeManager.IsPlaying())
			{
				float a6 = Mathf.Clamp01(t2 / time2);
				SetPosition(bezier2.GetPointAtTime(a6));
				t2 += Time.deltaTime;
				yield return null;
			}
			SetPosition(bezier2.GetPointAtTime(1f));
			SetDirection(true);
			character.SetFront();
			animeManager.SetActiveShadow(true);
			animeManager.Play(CharaAnime.Jump3);
			while (animeManager.IsPlaying())
			{
				yield return null;
			}
		}
		GotoWalkLinerNoNormalize(exitPosition);
	}
}
