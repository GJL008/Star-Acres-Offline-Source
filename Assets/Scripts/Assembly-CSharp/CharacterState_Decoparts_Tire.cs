using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_Tire : CharacterState_DecopartsBase
{
	public CharacterState_Decoparts_Tire(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_Tire)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		((Tire)decoparts).Finish();
		RestoreShadow();
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		Tire.RoutineParam routineParam = (Tire.RoutineParam)param_;
		if (routineParam.runningPath == null)
		{
			SetLookDirection(routineParam.endPoint);
			if (Random.Range(0, 2) == 0)
			{
				PlayJumpMotionAsync(routineParam.jumpPoint);
				yield return null;
				int random = Random.Range(0, 100);
				if (random < 50)
				{
					PlayAnimeAsync(CharaAnime.Wait);
					yield return null;
				}
				else if (random < 70)
				{
					PlayAnimeAsync(CharaAnime.Glad, 2);
					yield return null;
				}
				else
				{
					PlayAnimeAsync(CharaAnime.FarmCare);
					yield return null;
				}
				PlayJumpMotionAsync(routineParam.endPoint);
				yield return null;
			}
			else
			{
				PlayJumpMotionAsync(routineParam.endPoint);
				yield return null;
			}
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
