using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_StarFesBigBamboo : CharacterState_DecopartsBase
{
	private StarFesBigBamboo.RoutineParam param;

	public CharacterState_Decoparts_StarFesBigBamboo(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_StarFesBigBamboo)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		if (decoparts != null)
		{
			((StarFesBigBamboo)decoparts).Finish(param.useMask);
		}
	}

	protected override IEnumerator DecopartsRoutine(object _param, bool resumed)
	{
		param = (StarFesBigBamboo.RoutineParam)_param;
		Vector3 basePosition = decoparts.transform.localPosition;
		Vector3 entryPoint = basePosition + param.entryPoint;
		Vector3 paintEndPoint = basePosition + param.paintPoint;
		character.SetFront();
		SetDirection();
		GotoWalkLinerNoNormalize(paintEndPoint, null, 1.5f);
		yield return null;
		SetDirection(param.isReverse);
		animeManager.PlayLoop(CharaAnime.Paint);
		WaitForSecondWithRequestingAbort(Random.Range(param.minActionTime, param.maxActionTime));
		yield return null;
		animeManager.PlayLoop(CharaAnime.Glad);
		WaitForSecondWithRequestingAbort(3f);
		yield return null;
		GotoWalkLiner(entryPoint);
		yield return null;
	}
}
