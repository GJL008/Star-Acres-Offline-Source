using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_Joyanokane : CharacterState_DecopartsBase
{
	private Joyanokane.RoutineParam routineParam;

	public CharacterState_Decoparts_Joyanokane(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_Joyanokane)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		if (decoparts != null)
		{
			((Joyanokane)decoparts).Finish(routineParam.useFlag);
		}
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		if (decoparts != null)
		{
			((Joyanokane)decoparts).Finish(routineParam.useFlag);
		}
		return base.OnDecopartsMoving();
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		Joyanokane Joyanokane = decoparts.GetComponent<Joyanokane>();
		routineParam = Joyanokane.Assign(character);
		Vector3 basePosition = decoparts.transform.localPosition;
		Vector3 fromPosition = basePosition + routineParam.entryPoint;
		Vector3 middlePosition = basePosition + routineParam.middlePoint;
		Vector3 toPosition = basePosition + routineParam.actionPoint;
		GotoRunningLinerNoNormalize(middlePosition);
		yield return null;
		GotoRunningLinerNoNormalize(toPosition);
		yield return null;
		PlayAnimeAsync(CharaAnime.SwingWoodenHammerBegin);
		yield return null;
		if (Random.Range(1, 100) < 95)
		{
			for (int i = 0; i < 2; i++)
			{
				Joyanokane.PlayPreAnimationSync();
				PlayAnimeAsync(CharaAnime.SwingWoodenHammer);
				yield return null;
			}
		}
		Joyanokane.PlayAnimationSync();
		PlayAnimeAsync(CharaAnime.SwingWoodenHammerAct);
		yield return null;
		animeManager.PlayLoop(CharaAnime.Wait);
		for (float t = 0f; t < 2f; t += Time.deltaTime)
		{
			yield return null;
		}
		GotoRunningLinerNoNormalize(middlePosition);
		yield return null;
		if (Random.Range(0, 100) < 65)
		{
			for (int j = 0; j < 3; j++)
			{
				PlayAnimeAsync(CharaAnime.Glad);
				yield return null;
			}
		}
		else
		{
			PlayAnimeAsync(CharaAnime.FarmCare);
			yield return null;
		}
		playing = false;
		GotoWalkLinerNoNormalize(fromPosition);
		yield return null;
	}
}
