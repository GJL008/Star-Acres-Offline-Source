using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_Shower : CharacterState_DecopartsBase
{
	private SunFlowerShower.RoutineParam m_Param;

	public CharacterState_Decoparts_Shower(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_Shower)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		if (decoparts != null)
		{
			((SunFlowerShower)decoparts).Finish(m_Param.useMask);
		}
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		if (m_Param != null)
		{
			Vector3 basePosition = decoparts.transform.localPosition;
			SetPosition(basePosition + m_Param.entryPoint);
		}
		if (decoparts != null)
		{
			((SunFlowerShower)decoparts).StopParticle();
		}
		RunAsyncAndBlockedResume(base.OnDecopartsMoving());
		yield return null;
	}

	protected override IEnumerator DecopartsRoutine(object _param, bool resumed)
	{
		m_Param = (SunFlowerShower.RoutineParam)_param;
		Vector3 decopartsPos = decoparts.transform.localPosition;
		Vector3 entryPos = decopartsPos + m_Param.entryPoint;
		Vector3 pourPos = decopartsPos + m_Param.pourPoint;
		SunFlowerShower sunFlowerShower = (SunFlowerShower)decoparts;
		character.SetFront();
		SetLookDirectionLR(decopartsPos);
		GotoRunningLiner(pourPos);
		yield return null;
		character.SetBack();
		animeManager.PlayLoop(CharaAnime.Wait);
		yield return null;
		WaitForSecond(0.5f);
		yield return null;
		sunFlowerShower.StartParticle();
		WaitForSecond(0.5f);
		yield return null;
		if (Random.Range(0, 100) < m_Param.surprisePercent)
		{
			character.SetFront();
			PlayAnimeAsync(CharaAnime.Surprise, 1);
			yield return null;
			animeManager.PlayLoop(CharaAnime.Wait);
			yield return null;
			character.SetFront();
			WaitForSecond(1f);
			yield return null;
		}
		else
		{
			character.SetFront();
			WaitForSecond(1f);
			yield return null;
			PlayAnimeAsync(CharaAnime.Glad, 2);
			yield return null;
		}
		animeManager.PlayLoop(CharaAnime.Wait);
		WaitForSecondWithRequestingAbort(Random.Range(m_Param.minActionTime, m_Param.maxActionTime));
		yield return null;
		PlayAnimeAsync(CharaAnime.FarmCare);
		yield return null;
		sunFlowerShower.SlowlyStopParticle();
		animeManager.PlayLoop(CharaAnime.Wait);
		WaitForSecond(1f);
		yield return null;
		GotoWalkLiner(entryPos);
		yield return null;
		sunFlowerShower.StopParticle();
	}
}
