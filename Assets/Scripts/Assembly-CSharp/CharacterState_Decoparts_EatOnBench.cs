using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_EatOnBench : CharacterState_DecopartsBase
{
	private EatOnBench m_Deco;

	private EatOnBench.RoutineParam m_Param;

	private Vector3 m_BasePos;

	private Vector3 m_EntryPos;

	private Vector3 m_ActionPos;

	private Vector3 m_ActionStartPos;

	private int m_Index;

	public CharacterState_Decoparts_EatOnBench(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_EatOnBench)
	{
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		RunAsyncAndBlockedResume(base.OnDecopartsMoving());
		playing = false;
		animeManager.SetActiveShadow(true);
		if (m_Deco != null)
		{
			m_Deco.AppearDango(m_Index);
		}
		yield return null;
	}

	public override void OnFinished()
	{
		base.OnFinished();
		animeManager.SetActiveShadow(true);
		if (m_Deco != null)
		{
			m_Deco.Finish(m_Param.useMask);
			m_Deco.AppearDango(m_Index);
		}
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		m_Deco = (EatOnBench)decoparts;
		m_Param = (EatOnBench.RoutineParam)param_;
		m_BasePos = decoparts.transform.localPosition;
		m_EntryPos = m_BasePos + m_Param.entryPoint;
		m_ActionPos = m_BasePos + m_Param.sitPoint;
		m_ActionStartPos = Vector3.Lerp(m_EntryPos, m_ActionPos, m_Param.sitStartTiming);
		m_Index = m_Param.index;
		KeepGotoNoNormalize(m_ActionStartPos);
		yield return null;
		SetDirection();
		animeManager.SetActiveShadow(false);
		playing = true;
		RunAsyncAndBlockedResume(_SitDownToPos());
		yield return null;
		RunAsyncAndBlockedResume(_MainAction());
		yield return null;
		RunAsyncAndBlockedResume(_SitUpToPos());
		yield return null;
		playing = false;
		animeManager.SetActiveShadow(true);
		GotoWalkLinerNoNormalize(m_EntryPos);
		yield return null;
	}

	private IEnumerator _SitDownToPos()
	{
		animeManager.Play(CharaAnime.Sitdown);
		float total = 0f;
		float limit = m_Param.sitTime;
		while (total < limit)
		{
			total += Time.deltaTime;
			SetPosition(Vector3.Lerp(m_ActionStartPos, m_ActionPos, total / limit));
			yield return null;
		}
		SetPosition(m_ActionPos);
		yield return null;
	}

	private IEnumerator _MainAction()
	{
		if (!RequestingAbort())
		{
			if (m_Param.isEatMode)
			{
				WaitForSecond(2f);
				yield return null;
				PlayAnimeAsync(CharaAnime.EatBegin);
				m_Deco.PlayAnime(m_Index, 0, CharaAnime.EatBegin);
				yield return null;
				PlayLoop(CharaAnime.EatWait);
				m_Deco.PlayAnime(m_Index, 0, CharaAnime.EatWait);
				yield return null;
				WaitForSecond(Random.Range(1f, 3f));
				yield return null;
				PlayAnimeAsync(CharaAnime.EatMiddle);
				m_Deco.PlayAnime(m_Index, 1, CharaAnime.EatMiddle);
				yield return null;
				PlayLoop(CharaAnime.EatWait);
				m_Deco.PlayAnime(m_Index, 0, CharaAnime.EatWait);
				yield return null;
				WaitForSecond(Random.Range(1f, 3f));
				yield return null;
				PlayAnimeAsync(CharaAnime.EatMiddle);
				m_Deco.PlayAnime(m_Index, 2, CharaAnime.EatMiddle);
				yield return null;
				PlayLoop(CharaAnime.EatWait);
				m_Deco.PlayAnime(m_Index, 0, CharaAnime.EatWait);
				yield return null;
				WaitForSecond(Random.Range(1f, 3f));
				yield return null;
				PlayAnimeAsync(CharaAnime.EatEnd);
				m_Deco.PlayAnime(m_Index, 0, CharaAnime.EatEnd);
				yield return null;
				PlayLoop(CharaAnime.Sit);
				m_Deco.VanishDangoAll(m_Index);
				yield return null;
				WaitForSecond(1f);
				yield return null;
				WaitForSecondWithRequestingAbort(m_Param.minSittingTime);
				yield return null;
			}
			else
			{
				animeManager.PlayLoop(CharaAnime.Sit);
				WaitForSecondWithRequestingAbort(Random.Range(m_Param.minSittingTime, m_Param.maxSittingTime));
				yield return null;
			}
		}
		yield return null;
	}

	private IEnumerator _SitUpToPos()
	{
		animeManager.Play(CharaAnime.Situp);
		float total = 0f;
		float limit = m_Param.sitTime;
		while (total < limit)
		{
			total += Time.deltaTime;
			SetPosition(Vector3.Lerp(m_ActionPos, m_ActionStartPos, total / limit));
			yield return null;
		}
		SetPosition(m_ActionStartPos);
		yield return null;
	}
}
