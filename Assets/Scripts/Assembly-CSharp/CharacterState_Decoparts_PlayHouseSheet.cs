using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_PlayHouseSheet : CharacterState_DecopartsBase
{
	private Hearth.RoutineParam routineParam;

	public CharacterState_Decoparts_PlayHouseSheet(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_PlayHouseSheet)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		animeManager.SetActiveShadow(true);
		RestoreShadow();
		if (decoparts != null)
		{
			((Hearth)decoparts).Finish(routineParam.useFlag);
		}
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		animeManager.SetActiveShadow(true);
		RestoreShadow();
		return base.OnDecopartsMoving();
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
		animeManager.SetActiveShadow(false);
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
			do
			{
				if (Random.Range(0, 100) > 25)
				{
					int repeat2 = Random.Range(1, 5);
					PlayAnimeAsync(CharaAnime.SitShake, repeat2);
					yield return null;
				}
				else
				{
					PlayLoop(CharaAnime.Sit2);
					float sitTime2 = Random.Range(2f, 10f);
					WaitForSecondWithRequestingAbort(sitTime2);
					yield return null;
				}
			}
			while (Random.Range(0, 100) > 10 && !RequestingAbort());
			PlayLoop(CharaAnime.Sit2);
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
