using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterState_AccessoryPose : CharacterStateBase
{
	public CharacterState_AccessoryPose(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.AccessoryPose, CharacterStateType.Play)
	{
		CharacterState_AccessoryPose characterState_AccessoryPose = this;
		RoutineTraits = Character.ROUTINE_TRAITS.DelayMovedState;
		DefaultTapReaction = TapReactionContext.CreateImmediate(() =>
		{
			if (!chara.IsNextStateWorking())
			{
				characterState_AccessoryPose.ChangeState(CharacterState.Focus);
			}
		});
		RegisterInterrupt(base.IsNotMovableLight, base.JumpToSpaceRoutine);
	}

	public override IEnumerator Routine(object param, bool resumed)
	{
		List<WearAccessoryInfo> specialMotions = character.m_AccessoryManager.GetSpecialMotions();
		WearAccessoryInfo targetMotion = specialMotions[Random.Range(0, specialMotions.Count)];
		if (targetMotion.SpecialMotion == CharaAnime.CatPlay)
		{
			PlaySleep(targetMotion.SpecialMotion, Random.Range(2, 3));
			yield return null;
		}
		else
		{
			if (targetMotion.SpecialMotion == CharaAnime.RainCoat)
			{
				animeManager.SetToolColor(CharaAnime.RainCoat, "RAINCOAT0", targetMotion.SpecialMotionColor);
			}
			PlayAnimeAsync(targetMotion.SpecialMotion, Random.Range(2, 3));
			yield return null;
		}
		if (IsNotMovable())
		{
			Vector3 currentPosition = GetPosition();
			int currentGrid = MapController.Position2NearMapId(currentPosition);
			Vector3 currentGridPosition = CharacterStateBase.GetPositionByMapId(currentGrid);
			if ((currentGridPosition - currentPosition).sqrMagnitude > 0.01f)
			{
				GotoWalkLiner(currentGridPosition);
				yield return null;
			}
		}
	}
}
