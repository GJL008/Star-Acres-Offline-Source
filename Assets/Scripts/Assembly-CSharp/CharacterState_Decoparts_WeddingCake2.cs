using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_WeddingCake2 : CharacterState_DecopartsBase
{
	private WeddingCake2.RoutineParam param;

	public CharacterState_Decoparts_WeddingCake2(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_WeddingCake2)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		if (decoparts != null)
		{
			((WeddingCake2)decoparts).Finish(param.useMask);
		}
	}

	protected override IEnumerator DecopartsRoutine(object _param, bool resumed)
	{
		param = (WeddingCake2.RoutineParam)_param;
		Vector3 basePosition = decoparts.transform.localPosition;
		Vector3 lookPoint = basePosition + param.lookPoint;
		Vector3 entryPoint = basePosition + param.entryPoint;
		Vector3 actionPoint = basePosition + param.actionPoint;
		GotoRunningLinerNoNormalize(actionPoint);
		yield return null;
		SetLookDirection(lookPoint);
		animeManager.PlayLoop(CharaAnime.Wait);
		yield return null;
		yield return new WaitForSeconds(0.5f);
		((WeddingCake2)decoparts).RequestHeartAnimation(param.index);
		PlayAnimeAsync(CharaAnime.Glad, 4);
		yield return null;
		animeManager.PlayLoop(CharaAnime.Wait);
		yield return new WaitForSeconds(1f);
		((WeddingCake2)decoparts).RequestHeartAnimation(param.index);
		PlayAnimeAsync(CharaAnime.Glad, 4);
		yield return null;
		GotoWalkLiner(entryPoint);
		yield return null;
	}
}
