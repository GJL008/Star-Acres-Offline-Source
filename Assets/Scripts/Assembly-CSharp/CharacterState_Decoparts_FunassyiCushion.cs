using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_FunassyiCushion : CharacterState_DecopartsBase
{
	private FunassyiCushion.RoutineParam routineParam;

	public CharacterState_Decoparts_FunassyiCushion(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_FunassyiCushion)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		RestoreShadow();
		if (decoparts != null)
		{
			((FunassyiCushion)decoparts).Finish(routineParam.useFlag);
		}
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		routineParam = (FunassyiCushion.RoutineParam)param_;
		Vector3 basePosition = decoparts.transform.localPosition;
		FunassyiCushion cushion = decoparts.GetComponent<FunassyiCushion>();
		Vector3 fromPosition = basePosition + routineParam.entryPoint;
		Vector3 toPosition = basePosition + routineParam.actionPoint;
		Vector3 middlePosition = Vector3.Lerp(fromPosition, toPosition, routineParam.actionStartTiming);
		KeepGotoNoNormalize(middlePosition);
		yield return null;
		SetLookDirection(toPosition);
		Bezier2 bezier = new Bezier2(middlePosition, (toPosition + middlePosition) * 0.5f + Character.JumpVector * routineParam.diveJumpHeight, toPosition);
		PlayAnimeAsync(CharaAnime.Jump1);
		yield return null;
		animeManager.Play(CharaAnime.Jump2);
		float t = 0f;
		float time = routineParam.actionTime;
		bool switchAnime = false;
		while (t < time)
		{
			t += Time.deltaTime;
			float a = Mathf.Clamp01(t / time);
			if (!switchAnime && a > routineParam.action2StartTiming)
			{
				animeManager.Play(CharaAnime.Dive);
				switchAnime = true;
			}
			SetPosition(bezier.GetPointAtTime(a));
			yield return null;
		}
		cushion.PlaySE();
		if (cushion != null)
		{
			cushion.EmmitDustParticle();
		}
		middlePosition = fromPosition + routineParam.diveLandingOffset;
		SetPosition(toPosition);
		WaitForSecondWithRequestingAbort(Random.Range(routineParam.minSitTime, routineParam.maxSitTime));
		yield return null;
		PlayAnimeAsync(CharaAnime.Tumble2);
		yield return null;
		SetLookDirection(fromPosition);
		PlayJumpMotionAsync(fromPosition);
		yield return null;
	}
}
