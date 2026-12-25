using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_TeaPartyTableForThree : CharacterState_DecopartsBase
{
	private TeaPartyTableForThree.RoutineParam m_Param;

	private Vector3 m_BasePosition = Vector3.zero;

	private Vector3 m_EntryPosition = Vector3.zero;

	private Vector3 m_SitPosition = Vector3.zero;

	private Vector3 m_SitStartPosition = Vector3.zero;

	private TeaPartyTableForThree m_Decoparts;

	public CharacterState_Decoparts_TeaPartyTableForThree(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_TeaPartyTableForThree)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		if (decoparts != null)
		{
			((TeaPartyTableForThree)decoparts).Finish(m_Param.useMask, m_Param.isCenter);
		}
	}

	protected override IEnumerator DecopartsRoutine(object _param, bool resumed)
	{
		m_Param = (TeaPartyTableForThree.RoutineParam)_param;
		m_BasePosition = decoparts.transform.localPosition;
		m_EntryPosition = m_BasePosition + m_Param.entryPoint;
		m_SitStartPosition = m_BasePosition + m_Param.sitStartPoint;
		m_SitPosition = m_BasePosition + m_Param.sitPoint;
		m_Decoparts = (TeaPartyTableForThree)decoparts;
		GotoWalkLinerNoNormalize(m_SitStartPosition);
		yield return null;
		SetDirection();
		if (m_Param.isCenter)
		{
			RunAsyncAndBlockedResume(SitDownAnimation(m_SitStartPosition, m_SitPosition, m_Param.sitSpeedTime));
			yield return null;
			animeManager.PlayLoop(CharaAnime.Sit);
			WaitForSecondWithRequestingAbort(2f);
			yield return null;
			PlayAnimeAsync(CharaAnime.TeaPourBegin);
			m_Decoparts.PotAnimationBegin();
			yield return null;
			animeManager.PlayLoop(CharaAnime.TeaPourMiddle);
			m_Decoparts.TeaAnimationBegin();
			yield return null;
			WaitForSecondWithRequestingAbort(m_Param.teaWaitTime);
			yield return null;
			PlayAnimeAsync(CharaAnime.TeaPourEnd);
			m_Decoparts.PotAnimationEnd();
			yield return null;
			while (IsContinuance(m_Param.continuancePercent))
			{
				int percent = Random.Range(0, 100);
				if (percent < 30)
				{
					animeManager.PlayLoop(CharaAnime.Sit);
					WaitForSecondWithRequestingAbort(Random.Range(m_Param.minSittingTime, m_Param.maxSittingTime));
					yield return null;
				}
				else if (percent < 70)
				{
					PlayAnimeAsync(CharaAnime.SitShake, 2);
					yield return null;
				}
				else
				{
					PlayAnimeAsync(CharaAnime.SitShake, 4);
					yield return null;
				}
				animeManager.PlayLoop(CharaAnime.Sit);
				WaitForSecondWithRequestingAbort(2f);
				yield return null;
			}
			RunAsyncAndBlockedResume(SitUpAnimation(m_SitPosition, m_SitStartPosition, m_Param.sitSpeedTime));
			yield return null;
			GotoWalkLinerNoNormalize(m_EntryPosition);
			m_Decoparts.TeaAnimationEnd();
			yield return null;
			yield break;
		}
		RunAsyncAndBlockedResume(SitDownAnimation(m_SitStartPosition, m_SitPosition, m_Param.sitSpeedTime));
		yield return null;
		while (IsContinuance(m_Param.continuancePercent))
		{
			int percent2 = Random.Range(0, 100);
			if (percent2 < 30)
			{
				animeManager.PlayLoop(CharaAnime.Sit);
				WaitForSecondWithRequestingAbort(Random.Range(m_Param.minSittingTime, m_Param.maxSittingTime));
				yield return null;
			}
			else if (percent2 < 70)
			{
				PlayAnimeAsync(CharaAnime.SitShake, 2);
				yield return null;
			}
			else
			{
				PlayAnimeAsync(CharaAnime.SitShake, 4);
				yield return null;
			}
			animeManager.PlayLoop(CharaAnime.Sit);
			WaitForSecondWithRequestingAbort(2f);
			yield return null;
		}
		RunAsyncAndBlockedResume(SitUpAnimation(m_SitPosition, m_SitStartPosition, m_Param.sitSpeedTime));
		yield return null;
		GotoWalkLinerNoNormalize(m_EntryPosition);
		yield return null;
	}

	private bool IsContinuance(int percent)
	{
		return Random.Range(0, 100) < percent && !RequestingAbort();
	}

	private IEnumerator SitDownAnimation(Vector3 fromPos, Vector3 toPos, float limit)
	{
		float now = 0f;
		animeManager.Play(CharaAnime.Sitdown);
		while (now < limit)
		{
			now += Time.deltaTime;
			SetPosition(Vector3.Lerp(fromPos, toPos, now / limit));
			yield return null;
		}
		SetPosition(toPos);
	}

	private IEnumerator SitUpAnimation(Vector3 fromPos, Vector3 toPos, float limit)
	{
		float now = 0f;
		animeManager.Play(CharaAnime.Situp);
		while (now < limit)
		{
			now += Time.deltaTime;
			SetPosition(Vector3.Lerp(fromPos, toPos, now / limit));
			yield return null;
		}
		SetPosition(toPos);
	}
}
