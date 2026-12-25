using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_Hearth : CharacterState_DecopartsBase
{
	private Hearth.RoutineParam routineParam;

	public CharacterState_Decoparts_Hearth(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_Hearth)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		if (decoparts != null)
		{
			((Hearth)decoparts).Finish(routineParam.useFlag);
		}
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		routineParam = (Hearth.RoutineParam)param_;
		Vector3 basePosition = decoparts.transform.localPosition;
		Hearth hearth = decoparts.GetComponent<Hearth>();
		Vector3 fromPosition = basePosition + routineParam.entryPoint;
		Vector3 middlePosition = basePosition + routineParam.middlePoint;
		Vector3 toPosition = basePosition + routineParam.actionPoint;
		bool front = false;
		if (middlePosition.y < toPosition.y)
		{
			front = true;
		}
		KeepGotoNoNormalize(middlePosition);
		yield return null;
		KeepGotoNoNormalize(toPosition);
		yield return null;
		Character.DIRECTION sitDirection = (Character.DIRECTION)(((middlePosition.x < toPosition.x) ? 1 : 0) | ((middlePosition.y < toPosition.y) ? 2 : 0));
		character.Direction = sitDirection;
		if (front)
		{
			animeManager.PlayLoop(CharaAnime.Sit2);
			SetPosition(toPosition);
			WaitForSecondWithRequestingAbort(Random.Range(routineParam.minSitTime, routineParam.maxSitTime));
			yield return null;
			SetLookDirectionLR(fromPosition);
		}
		else
		{
			animeManager.PlayLoop(CharaAnime.Sit);
			SetPosition(toPosition);
			WaitForSecondWithRequestingAbort(Random.Range(routineParam.minSitTime, routineParam.maxSitTime));
			yield return null;
			SetLookDirectionLR(fromPosition);
		}
		GotoWalkLinerNoNormalize(middlePosition);
		yield return null;
		GotoWalkLinerNoNormalize(fromPosition);
		yield return null;
	}
}
