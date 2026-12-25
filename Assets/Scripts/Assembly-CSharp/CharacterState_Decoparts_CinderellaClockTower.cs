using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_CinderellaClockTower : CharacterState_DecopartsBase
{
	private Vector3 defaultPosition = Vector3.zero;

	private CinderellaClockTower.RoutineParam routineParam;

	public CharacterState_Decoparts_CinderellaClockTower(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_CinderellaClockTower)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		if (decoparts != null)
		{
			((CinderellaClockTower)decoparts).Finish(routineParam.useFlag);
			if (!routineParam.isTop)
			{
				routineParam.doorClose.SetActive(true);
				routineParam.doorOpen.SetActive(false);
			}
		}
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		RunAsyncAndBlockedResume(base.OnDecopartsMoving());
		playing = false;
		if (decoparts != null)
		{
			((CinderellaClockTower)decoparts).Finish(routineParam.useFlag);
		}
		yield return null;
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		routineParam = (CinderellaClockTower.RoutineParam)param_;
		CinderellaClockTower bigpond = (CinderellaClockTower)decoparts;
		defaultPosition = GetPosition();
		Vector3 entryPosition = decoparts.transform.localPosition + routineParam.entryPoint;
		Vector3[] routes = new Vector3[routineParam.routes.Length];
		for (int i = 0; i < routineParam.routes.Length; i++)
		{
			routes[i] = decoparts.transform.localPosition + routineParam.routes[i];
		}
		Vector3 actionPosition = decoparts.transform.localPosition + routineParam.actionPoint;
		Vector3 exitPosition = decoparts.transform.localPosition + routineParam.exitPoint;
		Vector3 landingPosition = decoparts.transform.localPosition + routineParam.landingPoint;
		Vector3[] array = routes;
		foreach (Vector3 route in array)
		{
			GotoRunningLinerNoNormalize(route);
			yield return null;
		}
		if (routineParam.isTop)
		{
			Vector3 jumpStartPoint = routes[routes.Length - 1];
			Bezier2 bezier = new Bezier2(jumpStartPoint, (jumpStartPoint + actionPosition) * 0.5f + Character.JumpVector * 3f, actionPosition);
			SetDirection(true);
			character.SetBack();
			animeManager.Play(CharaAnime.Jump1);
			while (animeManager.IsPlaying())
			{
				yield return null;
			}
			SetDirection(true);
			character.SetBack();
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
			SetDirection(true);
			character.SetBack();
			animeManager.Play(CharaAnime.Jump3);
			while (animeManager.IsPlaying())
			{
				yield return null;
			}
			SetDirection(true);
			character.SetFront();
			int animNum = Random.Range(0, 4);
			float actionTime = Random.Range(routineParam.minActionTime, routineParam.maxActionTime);
			switch (animNum)
			{
			case 0:
				animeManager.PlayLoop(CharaAnime.Wait);
				WaitForSecondWithRequestingAbort(actionTime);
				yield return null;
				break;
			case 1:
				animeManager.PlayLoop(CharaAnime.Turn);
				WaitForSecondWithRequestingAbort(actionTime);
				yield return null;
				break;
			case 2:
				animeManager.PlayLoop(CharaAnime.Sing);
				WaitForSecondWithRequestingAbort(actionTime);
				yield return null;
				break;
			default:
				PlayAnimeAndWaitTime(CharaAnime.SigPoseReserve);
				yield return null;
				animeManager.PlayLoop(CharaAnime.SigPose);
				WaitForSecondWithRequestingAbort(actionTime / 3f);
				yield return null;
				PlayAnimeAndWaitTime(CharaAnime.SigPoseReserve);
				yield return null;
				break;
			}
			SetPosition(actionPosition);
			SetPosition(actionPosition);
			bezier = new Bezier2(actionPosition, (actionPosition + landingPosition) * 0.5f + Character.JumpVector * 4f, landingPosition);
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
			SetDirection(true);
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
			SetPosition(actionPosition);
			SetDirection(true);
			SetDirection(true);
			character.SetFront();
			animeManager.Play(CharaAnime.Wait);
			routineParam.doorClose.SetActive(false);
			routineParam.doorOpen.SetActive(true);
			animeManager.SetActiveShadow(false);
			float time_sit = Random.Range(routineParam.minActionTime, routineParam.maxActionTime);
			float t_sit = 0f;
			while (time_sit > t_sit)
			{
				t_sit += Time.deltaTime;
				yield return null;
			}
			routineParam.doorClose.SetActive(true);
			routineParam.doorOpen.SetActive(false);
			animeManager.SetActiveShadow(true);
			SetPosition(routes[routes.Length - 1]);
			for (int i2 = routes.Length - 2; i2 >= 0; i2--)
			{
				GotoRunningLinerNoNormalize(routes[i2]);
				yield return null;
			}
			GotoRunningLinerNoNormalize(exitPosition);
			yield return null;
		}
		GotoWalkLinerNoNormalize(exitPosition);
	}
}
