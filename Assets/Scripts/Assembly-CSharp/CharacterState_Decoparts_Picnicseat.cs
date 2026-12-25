using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_Picnicseat : CharacterState_DecopartsBase
{
	private int sleepIndex = -1;

	public CharacterState_Decoparts_Picnicseat(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_Picnicseat)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		((Picnicseat)decoparts).Finish(sleepIndex);
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		Picnicseat.RoutineParam routineParam = (Picnicseat.RoutineParam)param_;
		Vector3 basePosition = decoparts.transform.localPosition;
		sleepIndex = routineParam.index;
		Vector3 revision = new Vector3(0f, 0f, -0.5f);
		Vector3 fromPosition = basePosition + routineParam.entryPoint;
		Vector3 toPosition = basePosition + routineParam.sleepPoint + revision;
		SetPosition(CharacterStateBase.NormalizePosition(GetPosition()) + revision);
		KeepGotoNoNormalize(toPosition);
		yield return null;
		SetDirection(Random.value < 0.5f);
		playing = true;
		PlayAnimeAsync(CharaAnime.SleepBegin);
		yield return null;
		PlaySleepingAnimeWithRequestingAbort(Random.Range(routineParam.minSleepTime, routineParam.maxSleepTime));
		yield return null;
		PlayAnimeAsync(CharaAnime.SleepEnd);
		yield return null;
		playing = false;
		GotoWalkLinerNoNormalize(fromPosition);
		yield return null;
	}
}
