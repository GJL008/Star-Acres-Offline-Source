using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_SchoolChairBack : CharacterState_DecopartsBase
{
	private SchoolChairBack.RoutineParam routineParam;

	public CharacterState_Decoparts_SchoolChairBack(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_SchoolChairBack)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		if (decoparts != null)
		{
			((SchoolChairBack)decoparts).Finish();
		}
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		routineParam = (SchoolChairBack.RoutineParam)param_;
		Vector3 basePosition = decoparts.transform.localPosition;
		SchoolChairBack schoolChair = decoparts.GetComponent<SchoolChairBack>();
		Vector3 fromPosition = basePosition + routineParam.entryPoint;
		Vector3 toPosition = basePosition + routineParam.actionPoint;
		Vector3 middlePosition = basePosition + routineParam.middlePoint;
		Vector3 exitPosition = basePosition + routineParam.exitPoint;
		KeepGotoNoNormalize(middlePosition);
		yield return null;
		SetLookDirection(fromPosition);
		animeManager.PlayLoop(CharaAnime.Sitdown2);
		float t = 0f;
		float time = routineParam.sitdownTime;
		while (t < time)
		{
			t += Time.deltaTime;
			SetPosition(Vector3.Lerp(middlePosition, toPosition, t / time));
			yield return null;
		}
		animeManager.PlayLoop(CharaAnime.Sit2);
		SetLookDirection(fromPosition);
		WaitForSecondWithRequestingAbort(routineParam.actionTime);
		yield return null;
		SetLookDirection(fromPosition);
		animeManager.PlayLoop(CharaAnime.Sitdown2);
		float t2 = 0f;
		float time2 = routineParam.situpTime;
		while (t2 < time2)
		{
			t2 += Time.deltaTime;
			SetPosition(Vector3.Lerp(toPosition, middlePosition, t2 / time2));
			yield return null;
		}
		SetPosition(middlePosition);
		GotoWalkLinerNoNormalize(exitPosition);
		yield return null;
	}
}
