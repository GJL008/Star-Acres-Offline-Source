using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_PancakeCushion : CharacterState_DecopartsBase
{
	private PancakeCushion.RoutineParam routineParam;

	public CharacterState_Decoparts_PancakeCushion(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_PancakeCushion)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		RestoreShadow();
		if (decoparts != null)
		{
			((PancakeCushion)decoparts).Finish(routineParam.useFlag);
		}
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		routineParam = (PancakeCushion.RoutineParam)param_;
		Vector3 basePosition = decoparts.transform.localPosition;
		PancakeCushion cushion = decoparts.GetComponent<PancakeCushion>();
		Vector3 fromPosition = basePosition + routineParam.entryPoint;
		Vector3 toPosition = basePosition + routineParam.actionPoint;
		Vector3 middlePosition = Vector3.Lerp(fromPosition, toPosition, routineParam.actionStartTiming);
		KeepGotoNoNormalize(middlePosition);
		yield return null;
		if (routineParam.actionType == PancakeCushion.ActionType.Sit)
		{
			Character.DIRECTION sitDirection = (Character.DIRECTION)(((!(fromPosition.x < toPosition.x)) ? 1 : 0) | 0);
			character.Direction = sitDirection;
			animeManager.Play(CharaAnime.Sitdown);
			float t = 0f;
			float time = routineParam.actionTime;
			while (t < time)
			{
				t += Time.deltaTime;
				SetPosition(Vector3.Lerp(middlePosition, toPosition, t / time));
				yield return null;
			}
			animeManager.PlayLoop(CharaAnime.Sit);
		}
		else
		{
			SetLookDirection(toPosition);
			Bezier2 bezier = new Bezier2(middlePosition, (toPosition + middlePosition) * 0.5f + Character.JumpVector * routineParam.diveJumpHeight, toPosition);
			PlayAnimeAsync(CharaAnime.Jump1);
			yield return null;
			animeManager.Play(CharaAnime.Jump2);
			float t2 = 0f;
			float time2 = routineParam.actionTime;
			bool switchAnime = false;
			while (t2 < time2)
			{
				t2 += Time.deltaTime;
				float a = Mathf.Clamp01(t2 / time2);
				if (!switchAnime && a > routineParam.action2StartTiming)
				{
					animeManager.Play(CharaAnime.Dive);
					switchAnime = true;
				}
				SetPosition(bezier.GetPointAtTime(a));
				yield return null;
			}
			if (cushion != null)
			{
				cushion.EmmitDustParticle();
			}
			middlePosition = fromPosition + routineParam.diveLandingOffset;
		}
		SetPosition(toPosition);
		Debug.LogError("[pancake]minSitTime" + routineParam.minSitTime);
		Debug.LogError("[pancake]maxSitTime" + routineParam.maxSitTime);
		WaitForSecondWithRequestingAbort(Random.Range(routineParam.minSitTime, routineParam.maxSitTime));
		yield return null;
		if (routineParam.actionType == PancakeCushion.ActionType.Sit)
		{
			animeManager.Play(CharaAnime.Situp);
			float t3 = 0f;
			float time3 = routineParam.situpTime;
			while (t3 < time3)
			{
				t3 += Time.deltaTime;
				SetPosition(Vector3.Lerp(toPosition, middlePosition, t3 / time3));
				yield return null;
			}
			SetPosition(middlePosition);
			GotoWalkLinerNoNormalize(middlePosition);
		}
		else
		{
			PlayAnimeAsync(CharaAnime.Tumble2);
			yield return null;
			SetLookDirection(fromPosition);
			PlayJumpMotionAsync(fromPosition);
		}
		yield return null;
	}
}
