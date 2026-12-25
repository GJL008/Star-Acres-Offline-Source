using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_SteppingStone : CharacterState_DecopartsBase
{
	public CharacterState_Decoparts_SteppingStone(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_SteppingStone)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		((SteppingStone)decoparts).Finish();
		RestoreShadow();
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		SteppingStone.RoutineParam routineParam = (SteppingStone.RoutineParam)param_;
		if (routineParam.runningPath == null)
		{
			SetLookDirection(routineParam.endPoint);
			PlayJumpMotionAsync(routineParam.jumpPoint);
			yield return null;
			PlayJumpMotionAsync(routineParam.endPoint);
			yield return null;
		}
		else
		{
			Vector3[] path = routineParam.runningPath;
			SetLookDirection(routineParam.endPoint);
			for (int runningPointIndex = 0; runningPointIndex < path.Length; runningPointIndex++)
			{
				PlayAnimeAndMoveAsync(time: (GetPosition() - path[runningPointIndex]).magnitude / character.RunningSpeed, anime: CharaAnime.Run, toPosition: path[runningPointIndex]);
				yield return null;
			}
			GotoRunningLinerNoNormalize(routineParam.endPoint);
			yield return null;
		}
		character.ForceTryUseDcopartsFrame = 3;
	}
}
