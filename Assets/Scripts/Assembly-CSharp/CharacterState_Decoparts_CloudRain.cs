using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_CloudRain : CharacterState_DecopartsBase
{
	private CloudRain.RoutineParam m_Param;

	public CharacterState_Decoparts_CloudRain(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_CloudRain)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		if (decoparts != null)
		{
			((CloudRain)decoparts).Finish(m_Param.useMask);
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
			((CloudRain)decoparts).StopParticle();
		}
		RunAsyncAndBlockedResume(base.OnDecopartsMoving());
		yield return null;
	}

	protected override IEnumerator DecopartsRoutine(object _param, bool resumed)
	{
		m_Param = (CloudRain.RoutineParam)_param;
		Vector3 decopartsPos = decoparts.transform.localPosition;
		Vector3 entryPos = decopartsPos + m_Param.entryPoint;
		Vector3 pourPos = decopartsPos + m_Param.pourPoint;
		CloudRain cloudRain = (CloudRain)decoparts;
		character.SetFront();
		SetLookDirectionLR(decopartsPos);
		GotoRunningLiner(pourPos);
		yield return null;
		character.SetBack();
		animeManager.PlayLoop(CharaAnime.Wait);
		yield return null;
		WaitForSecond(0.5f);
		yield return null;
		cloudRain.StartParticle();
		WaitForSecond(0.5f);
		yield return null;
		if (Random.Range(0, 100) < m_Param.surprisePercent)
		{
			character.SetFront();
			if (Random.Range(0, 2) == 1)
			{
				character.SetLeft();
			}
			else
			{
				character.SetRight();
			}
			animeManager.PlayLoop(CharaAnime.Surprise);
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
			if (Random.Range(0, 2) == 1)
			{
				character.SetLeft();
			}
			else
			{
				character.SetRight();
			}
			WaitForSecond(1f);
			yield return null;
			PlayAnimeAsync(CharaAnime.Glad, 2);
			yield return null;
		}
		animeManager.PlayLoop(CharaAnime.Wait);
		float diffTime = 0f;
		float actionTime = Random.Range(m_Param.minActionTime, m_Param.maxActionTime);
		character.SetFront();
		if (Random.Range(0, 2) == 1)
		{
			character.SetLeft();
		}
		else
		{
			character.SetRight();
		}
		while (diffTime <= actionTime)
		{
			float startTime = Time.time;
			int rand = Random.Range(0, 100);
			if (rand < 33)
			{
				animeManager.PlayLoop(CharaAnime.Surprise);
			}
			else if (rand < 66)
			{
				animeManager.PlayLoop(CharaAnime.FarmCare);
			}
			else
			{
				animeManager.PlayLoop(CharaAnime.Glad);
			}
			diffTime += Time.deltaTime;
			yield return null;
			float waitTime = Random.Range(2.5f, 6.5f);
			WaitForSecond(waitTime);
			diffTime += waitTime;
			yield return null;
		}
		PlayAnimeAsync(CharaAnime.FarmCare);
		yield return null;
		cloudRain.SlowlyStopParticle();
		animeManager.PlayLoop(CharaAnime.Wait);
		WaitForSecond(1f);
		yield return null;
		GotoWalkLiner(entryPos);
		yield return null;
		cloudRain.StopParticle();
	}
}
