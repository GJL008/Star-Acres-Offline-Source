using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_HalloweenPan : CharacterState_DecopartsBase
{
	private HalloweenPan.RoutineParam routineParam;

	public CharacterState_Decoparts_HalloweenPan(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_HalloweenPan)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		RestoreShadow();
		if (decoparts != null)
		{
			((HalloweenPan)decoparts).SetActiveBox(false);
			((HalloweenPan)decoparts).SetActiveRod(true);
			((HalloweenPan)decoparts).Finish(routineParam.useFlag);
		}
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		routineParam = (HalloweenPan.RoutineParam)param_;
		HalloweenPan HalloweenPan = decoparts.GetComponent<HalloweenPan>();
		Vector3 basePosition = decoparts.transform.localPosition;
		Vector3 entryPosition = basePosition + routineParam.entryPoint;
		Vector3 LandingPosition = basePosition + routineParam.LandingPoint;
		Vector3 actionPosition = basePosition + routineParam.actionPoint;
		KeepGotoNoNormalize(entryPosition);
		yield return null;
		playing = true;
		character.Direction = ((!(entryPosition.x > actionPosition.x)) ? Character.DIRECTION.Right : Character.DIRECTION.Left);
		PlayJumpMotionAsync(LandingPosition, 10.8f, 1.5f);
		HalloweenPan.SetActiveBox(true);
		yield return null;
		HalloweenPan.SetActiveRod(false);
		SetPosition(actionPosition);
		character.Direction = ((!(entryPosition.x > actionPosition.x)) ? Character.DIRECTION.Right : Character.DIRECTION.Left);
		animeManager.Play(CharaAnime.HalloweenPan);
		WaitForSecondWithRequestingAbort(Random.Range(routineParam.minActionTime, routineParam.maxActionTime));
		yield return null;
		SetPosition(LandingPosition);
		SetLookDirectionLR(entryPosition);
		HalloweenPan.SetActiveRod(true);
		PlayJumpMotionAsync(entryPosition, 10.8f, 1.5f);
		yield return null;
		playing = false;
		HalloweenPan.SetActiveBox(false);
	}
}
