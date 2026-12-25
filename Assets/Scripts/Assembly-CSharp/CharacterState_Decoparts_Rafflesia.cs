using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_Rafflesia : CharacterState_DecopartsBase
{
	private Rafflesia.RoutineParam routineParam;

	private Vector3? fromPosition;

	public CharacterState_Decoparts_Rafflesia(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_Rafflesia)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		if (decoparts != null)
		{
			((Flower)decoparts).Finish();
		}
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		routineParam = (Rafflesia.RoutineParam)param_;
		Vector3 basePosition = decoparts.transform.localPosition;
		fromPosition = basePosition + routineParam.entryPoint;
		Vector3 toPosition = basePosition + routineParam.wateringPoint;
		KeepGotoNoNormalize(toPosition);
		yield return null;
		int i = 0;
		for (int loop = Random.Range(2, 4); i < loop; i++)
		{
			RunAsyncAndBlockedResume(Watering(objManager));
			yield return null;
		}
		GotoWalkLinerNoNormalize(fromPosition.Value);
		yield return null;
	}
}
