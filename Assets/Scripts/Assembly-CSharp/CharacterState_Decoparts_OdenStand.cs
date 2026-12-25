using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_OdenStand : CharacterState_DecopartsBase
{
	private OdenStand.RoutineParam routineParam;

	private OdenStand odenStand;

	public CharacterState_Decoparts_OdenStand(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_OdenStand)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		if (decoparts != null)
		{
			((OdenStand)decoparts).Finish(routineParam.useMask);
		}
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		routineParam = (OdenStand.RoutineParam)param_;
		odenStand = (OdenStand)decoparts;
		Vector3 basePosition = decoparts.transform.localPosition;
		Vector3 fromPosition = basePosition + routineParam.entryPoint;
		Vector3 toPosition = basePosition + routineParam.sitPoint;
		Vector3 middlePosition = Vector3.Lerp(fromPosition, toPosition, routineParam.sitStartTiming);
		if (odenStand.closeOdenStand)
		{
			PlayAnimeAsync(CharaAnime.Angry);
			yield return null;
			odenStand.closeOdenStand = false;
			yield break;
		}
		KeepGotoNoNormalize(middlePosition);
		yield return null;
		SetLookDirection(fromPosition);
		PlayAnimeAndMoveAsync(CharaAnime.Sitdown2, toPosition, routineParam.sitTime);
		yield return null;
		SetPosition(toPosition);
		SetLookDirection(decoparts.GetCenter());
		animeManager.PlayLoop(CharaAnime.Sit2);
		float t = Random.Range(routineParam.minActionTime, routineParam.maxActionTime);
		float deltaTime = 0f;
		while (!RequestingAbort() && routineParam.facility.m_CookingStartTime > 0 && routineParam.facility.GetWaitItemList().Count > 0 && t > deltaTime)
		{
			deltaTime += Time.deltaTime;
			yield return null;
		}
		SetLookDirection(fromPosition);
		PlayAnimeAndMoveAsync(CharaAnime.Situp2, middlePosition, routineParam.sitTime);
		yield return null;
		SetPosition(middlePosition);
		GotoWalkLinerNoNormalize(fromPosition);
		yield return null;
	}
}
