using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_WhiteGhost : CharacterState_DecopartsBase
{
	private WhiteGhost.RoutineParam routineParam;

	public CharacterState_Decoparts_WhiteGhost(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_WhiteGhost)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		if (Random.Range(0, 100) < 70)
		{
			animeManager.PlayLoop(CharaAnime.Wait);
			SetLookDirection(decoparts.GetCenter());
			WaitForSecond(0.5f);
			yield return null;
		}
		Shudder();
		yield return null;
		Escape(decoparts.GetCenter());
		yield return null;
		if (Random.Range(0, 100) < 30)
		{
			PlayAnimeAsync(CharaAnime.FarmCare);
			yield return null;
		}
	}
}
