using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_StepLadder : CharacterState_DecopartsBase
{
	private StepLadder m_Deco;

	private StepLadder.RoutineParam m_Param;

	private Vector3 m_BasePos;

	private Vector3 m_EntryPos;

	private Vector3 m_ActionPos;

	private Vector3 m_SitPos;

	public CharacterState_Decoparts_StepLadder(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_StepLadder)
	{
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		RunAsyncAndBlockedResume(base.OnDecopartsMoving());
		playing = false;
		RestoreShadow();
		yield return null;
	}

	public override void OnFinished()
	{
		base.OnFinished();
		RestoreShadow();
		if (m_Deco != null)
		{
			m_Deco.Finish();
		}
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		m_Deco = (StepLadder)decoparts;
		m_Param = (StepLadder.RoutineParam)param_;
		m_BasePos = decoparts.transform.localPosition;
		m_EntryPos = m_BasePos + m_Param.entryPoint;
		m_ActionPos = m_BasePos + m_Param.stepPoint;
		m_SitPos = m_BasePos + m_Param.sitPoint;
		SetDirection();
		animeManager.SetActiveShadow(false);
		playing = true;
		RunAsyncAndBlockedResume(_JumpTo());
		yield return null;
		RunAsyncAndBlockedResume(_MainRoutine());
		yield return null;
		RunAsyncAndBlockedResume(_JumpFrom());
		yield return null;
		playing = false;
		animeManager.SetActiveShadow(true);
		GotoWalkLinerNoNormalize(m_EntryPos);
		yield return null;
	}

	private IEnumerator _MainRoutine()
	{
		PlayLoop(CharaAnime.Wait);
		yield return null;
		WaitForSecondWithRequestingAbort(1f);
		yield return null;
		PlayAnimeAsync(CharaAnime.GladMute, 2);
		yield return null;
		if (Random.value >= m_Param.sitParsent)
		{
			SetDirection(true);
			Character.DIRECTION sitDirection = (Character.DIRECTION)(((m_EntryPos.x < m_ActionPos.x) ? 1 : 0) | 0);
			character.Direction = sitDirection;
			PlayAnimeAndMoveAsync(CharaAnime.Sitdown, m_SitPos, -1f);
			yield return null;
			WaitForSecondWithRequestingAbort(Random.Range(m_Param.minSitTime, m_Param.maxSitTime));
			yield return null;
			PlayAnimeAndMoveAsync(CharaAnime.Situp, m_ActionPos, -1f);
			yield return null;
		}
		else
		{
			float lookAroundTime = Random.Range(m_Param.lookAroundMinTime, m_Param.lookAroundMaxTime);
			LookAround(lookAroundTime, true, 1f);
			yield return null;
			PlayLoop(CharaAnime.Wait);
			yield return null;
			WaitForSecond(0.5f);
			yield return null;
			PlayAnimeAsync(CharaAnime.FarmCare, 2);
			yield return null;
		}
	}

	private IEnumerator _JumpTo()
	{
		Bezier2 bezier = new Bezier2(m_EntryPos, (m_EntryPos + m_ActionPos) * 0.5f + Character.JumpVector * 2f, m_ActionPos);
		if (m_Deco.IsTurned())
		{
			character.Direction = (Character.DIRECTION)(((!(m_EntryPos.x > m_ActionPos.x)) ? 1 : 0) | ((m_EntryPos.x > m_ActionPos.x) ? 2 : 0));
		}
		else
		{
			character.Direction = (Character.DIRECTION)(((m_EntryPos.x < m_ActionPos.x) ? 1 : 0) | ((m_EntryPos.x < m_ActionPos.x) ? 2 : 0));
		}
		PlayAnimeAsync(CharaAnime.Jump1);
		yield return null;
		if (m_Deco.IsTurned())
		{
			character.Direction = (Character.DIRECTION)(((!(m_EntryPos.x > m_ActionPos.x)) ? 1 : 0) | ((m_EntryPos.x > m_ActionPos.x) ? 2 : 0));
		}
		else
		{
			character.Direction = (Character.DIRECTION)(((m_EntryPos.x < m_ActionPos.x) ? 1 : 0) | ((m_EntryPos.x < m_ActionPos.x) ? 2 : 0));
		}
		animeManager.Play(CharaAnime.Jump2);
		float limit = animeManager.GetAnimeLength(CharaAnime.Jump2);
		float now = 0f;
		while (now < limit)
		{
			SetPosition(bezier.GetPointAtTime(now / limit));
			now += Time.deltaTime;
			yield return null;
		}
		SetPosition(bezier.GetPointAtTime(1f));
		yield return null;
		animeManager.PlayLoop(CharaAnime.HalfSitting);
		yield return null;
		WaitForSecond(0.2f);
		yield return null;
	}

	private IEnumerator _JumpFrom()
	{
		Bezier2 bezier = new Bezier2(m_ActionPos, (m_ActionPos + m_EntryPos) * 0.5f + Character.JumpVector * 2f, m_EntryPos);
		if (m_Deco.IsTurned())
		{
			character.Direction = (Character.DIRECTION)(((m_EntryPos.x > m_ActionPos.x) ? 1 : 0) | ((!(m_EntryPos.x > m_ActionPos.x)) ? 2 : 0));
		}
		else
		{
			character.Direction = (Character.DIRECTION)(((!(m_EntryPos.x < m_ActionPos.x)) ? 1 : 0) | ((!(m_EntryPos.x < m_ActionPos.x)) ? 2 : 0));
		}
		PlayAnimeAsync(CharaAnime.Jump1);
		yield return null;
		if (m_Deco.IsTurned())
		{
			character.Direction = (Character.DIRECTION)(((m_EntryPos.x > m_ActionPos.x) ? 1 : 0) | ((!(m_EntryPos.x > m_ActionPos.x)) ? 2 : 0));
		}
		else
		{
			character.Direction = (Character.DIRECTION)(((!(m_EntryPos.x < m_ActionPos.x)) ? 1 : 0) | ((!(m_EntryPos.x < m_ActionPos.x)) ? 2 : 0));
		}
		animeManager.Play(CharaAnime.Jump2);
		float limit = animeManager.GetAnimeLength(CharaAnime.Jump2);
		float now = 0f;
		while (now < limit)
		{
			SetPosition(bezier.GetPointAtTime(now / limit));
			now += Time.deltaTime;
			yield return null;
		}
		SetPosition(m_EntryPos);
		PlayAnimeAsync(CharaAnime.Jump3);
		yield return null;
	}
}
