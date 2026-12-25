using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_BabyCarriage : CharacterState_DecopartsBase
{
	private BabyCarriage carriage;

	public CharacterState_Decoparts_BabyCarriage(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_BabyCarriage)
	{
	}

	public override void OnFinished()
	{
		animeManager.SetActiveShadow(true);
		RestoreShadow();
		carriage.CloseBlind();
		base.OnFinished();
		((BabyCarriage)decoparts).Finish();
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		animeManager.SetActiveShadow(true);
		RestoreShadow();
		carriage.CloseBlind();
		return base.OnDecopartsMoving();
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		BabyCarriage.RoutineParam routineParam = (BabyCarriage.RoutineParam)param_;
		carriage = (BabyCarriage)decoparts;
		Vector3 basePosition = decoparts.transform.localPosition;
		Vector3 fromPosition = basePosition + routineParam.entryPoint;
		Vector3 toPosition = basePosition + routineParam.sitPoint;
		Vector3 actionPosition = basePosition + routineParam.sleepPoint;
		carriage.OpenBlind();
		character.Direction = ((!(fromPosition.x < toPosition.x)) ? Character.DIRECTION.Back : Character.DIRECTION.BackRight);
		PlayJumpMotionAsync(toPosition);
		yield return null;
		playing = true;
		carriage.CloseBlind();
		SetDirection();
		SetPosition(basePosition + routineParam.sleepPoint);
		PlayAnimeAsync(CharaAnime.SleepChairBegin);
		yield return null;
		animeManager.Play(CharaAnime.Sleeping);
		float sleepTime = Random.Range(carriage.minSleepTime, carriage.maxSleepTime);
		WaitForSecondWithRequestingAbort(sleepTime);
		yield return null;
		PlayAnimeAsync(CharaAnime.SleepChairEnd);
		yield return null;
		playing = false;
		carriage.OpenBlind();
		character.Direction = ((!(fromPosition.x < toPosition.x)) ? Character.DIRECTION.Right : Character.DIRECTION.Left);
		PlayJumpMotionAsync(fromPosition);
		yield return null;
	}
}
