using System.Collections;
using UnityEngine;

public class CharacterState_Sleep : CharacterStateBase
{
	private bool m_isAlreadTapped;

	private bool backToSleeping;

	public CharacterState_Sleep(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Sleep, CharacterStateType.Play)
	{
		CharacterState_Sleep characterState_Sleep = this;
		RoutineTraits = Character.ROUTINE_TRAITS.DelayMovedState;
		DefaultTapReaction = TapReactionContext.CreateImmediate(() =>
		{
			if (!chara.IsNextStateWorking() && !characterState_Sleep.m_isAlreadTapped)
			{
				characterState_Sleep.m_isAlreadTapped = true;
				characterState_Sleep.ChangeState(CharacterState.Focus);
			}
		});
		RegisterInterrupt(base.IsNotMovableLight, base.JumpToSpaceRoutine);
	}

	public override IEnumerator Routine(object param, bool resumed)
	{
		PlayAnimeAsync(CharaAnime.SleepBegin);
		yield return null;
		do
		{
			backToSleeping = false;
			PlaySleepingAnimeWithRequestingAbort(Random.Range(base.Param.MinSleepTime, base.Param.MaxSleepTime), () => backToSleeping);
			yield return null;
		}
		while (backToSleeping && !RequestingAbort());
		PlayAnimeAsync(CharaAnime.SleepEnd);
		yield return null;
		QuitCurrentState();
	}

	private IEnumerator _TapReaction()
	{
		CharaAnime currentAnime = animeManager.CurrentAnime;
		if (currentAnime != CharaAnime.SleepEnd)
		{
			if (Random.Range(0, 100) < base.Param.AngryInSleeping)
			{
				PlayAnimeAsync(CharaAnime.Angry, true);
				yield return null;
			}
			else
			{
				PlayAnimeAsync(CharaAnime.Surprise, true);
				yield return null;
			}
			if (RequestingAbort())
			{
				QuitCurrentState();
			}
			else if (Random.Range(0, 100) < base.Param.ReSleep)
			{
				PlayAnimeAsync(CharaAnime.SleepBegin);
				backToSleeping = true;
				yield return null;
			}
			else
			{
				QuitCurrentState();
				yield return null;
			}
		}
	}
}
