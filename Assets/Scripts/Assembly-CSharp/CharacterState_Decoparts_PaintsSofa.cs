using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_PaintsSofa : CharacterState_DecopartsBase
{
	private PaintsSofa.RoutineParam routineParam;

	public CharacterState_Decoparts_PaintsSofa(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_PaintsSofa)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		if (decoparts != null)
		{
			((PaintsSofa)decoparts).Finish(routineParam.useFlag);
		}
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		OnFinished();
		return base.OnDecopartsMoving();
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		routineParam = (PaintsSofa.RoutineParam)param_;
		Vector3 basePosition = decoparts.transform.localPosition;
		PaintsSofa paintsSofa = decoparts.GetComponent<PaintsSofa>();
		Vector3 fromPosition = basePosition + routineParam.entryPoint;
		Vector3 toPosition = basePosition + routineParam.actionPoint;
		Vector3 middlePosition = Vector3.Lerp(fromPosition, toPosition, routineParam.actionStartTiming);
		KeepGotoNoNormalize(middlePosition);
		yield return null;
		if (routineParam.actionType == PaintsSofa.ActionType.Sit)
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
			paintsSofa.PlayOpenCapAnimation();
			paintsSofa.PlayPaintsParticle();
		}
		SetPosition(toPosition);
		WaitForSecondWithRequestingAbort(Random.Range(routineParam.minSitTime, routineParam.maxSitTime));
		yield return null;
		SetLookDirectionLR(fromPosition);
		animeManager.Play(CharaAnime.Situp);
		float t2 = 0f;
		float time2 = routineParam.situpTime;
		while (t2 < time2)
		{
			t2 += Time.deltaTime;
			SetPosition(Vector3.Lerp(toPosition, middlePosition, t2 / time2));
			yield return null;
		}
		SetPosition(middlePosition);
		GotoWalkLinerNoNormalize(fromPosition);
		yield return null;
	}
}
