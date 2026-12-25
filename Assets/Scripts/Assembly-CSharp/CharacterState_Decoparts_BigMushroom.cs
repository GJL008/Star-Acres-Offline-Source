using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_BigMushroom : CharacterState_DecopartsBase
{
	private BigMushroom m_Decoparts;

	private BigMushroom.RoutineParam m_Param;

	private exSprite m_Shadow;

	private Vector3 m_DecoPos;

	private Vector3 m_EntryPos;

	public CharacterState_Decoparts_BigMushroom(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_BigMushroom)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		if (m_Decoparts != null)
		{
			m_Decoparts.Finish(m_Param.useMask);
		}
		if (m_Shadow != null)
		{
			m_Shadow.color = new Color(1f, 1f, 1f, 1f);
		}
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		if (m_Shadow != null)
		{
			m_Shadow.color = new Color(1f, 1f, 1f, 1f);
		}
		if (m_Param != null)
		{
			SetPosition(m_EntryPos);
		}
		RunAsyncAndBlockedResume(base.OnDecopartsMoving());
		yield return null;
	}

	protected override IEnumerator DecopartsRoutine(object _param, bool resumed)
	{
		m_Decoparts = (BigMushroom)decoparts;
		m_Param = (BigMushroom.RoutineParam)_param;
		m_Shadow = character.transform.Find("Shadow").GetComponent<exSprite>();
		m_DecoPos = decoparts.transform.localPosition;
		m_EntryPos = m_DecoPos + m_Param.entryPoint;
		playing = true;
		switch (m_Param.animeType)
		{
		case CharaAnime.Sit:
			m_Shadow.color = new Color(1f, 1f, 1f, 0f);
			RunAsyncAndBlockedResume(SitOn());
			yield return null;
			break;
		case CharaAnime.Sleeping:
			m_Shadow.color = new Color(1f, 1f, 1f, 0f);
			RunAsyncAndBlockedResume(SleepOn());
			yield return null;
			break;
		}
		playing = false;
	}

	private IEnumerator SitOn()
	{
		Vector3 sitPosition = m_DecoPos + m_Param.sitPoint;
		Vector3 sitLandPosition = m_DecoPos + m_Param.sitLandPoint;
		GotoWalkLinerNoNormalize(sitLandPosition);
		yield return null;
		character.Direction = (Character.DIRECTION)(((!(sitPosition.x < m_EntryPos.x)) ? 1 : 0) | 0);
		animeManager.PlayLoop(CharaAnime.HalfSitting);
		yield return null;
		WaitForSecond(0.2f);
		yield return null;
		PlayAnimeAndMoveAsync(CharaAnime.Sitdown, sitPosition, animeManager.GetAnimeLength(CharaAnime.Sitdown));
		yield return null;
		animeManager.PlayLoop(CharaAnime.Sit);
		WaitForSecondWithRequestingAbort(Random.Range(m_Param.minSitTime, m_Param.maxSitTime));
		yield return null;
		PlayAnimeAndMoveAsync(CharaAnime.Situp, sitLandPosition, animeManager.GetAnimeLength(CharaAnime.Situp));
		yield return null;
		PlayAnimeAsync(CharaAnime.Wait);
		yield return null;
		WaitForSecond(0.1f);
		yield return null;
		GotoWalkLinerNoNormalize(m_EntryPos);
		yield return null;
	}

	private IEnumerator SleepOn()
	{
		Vector3 basePosition = decoparts.transform.localPosition;
		Vector3 entryPosition = basePosition + m_Param.entryPoint;
		Vector3 sleepPosition = basePosition + m_Param.sleepPoint;
		Bezier2 bezier = new Bezier2(entryPosition, (entryPosition + sleepPosition) * 0.5f + Character.JumpVector * 2f, sleepPosition);
		character.Direction = (Character.DIRECTION)(((entryPosition.x < sleepPosition.x) ? 1 : 0) | 2);
		PlayAnimeAsync(CharaAnime.Jump1);
		yield return null;
		character.Direction = (Character.DIRECTION)(((entryPosition.x < sleepPosition.x) ? 1 : 0) | 2);
		animeManager.Play(CharaAnime.Jump2);
		float limit = animeManager.GetAnimeLength(CharaAnime.Jump2);
		float t = 0f;
		while (t < limit)
		{
			SetPosition(bezier.GetPointAtTime(t / limit));
			t += Time.deltaTime;
			yield return null;
		}
		SetPosition(bezier.GetPointAtTime(1f));
		animeManager.PlayLoop(CharaAnime.HalfSitting);
		yield return null;
		yield return new WaitForSeconds(0.2f);
		character.SetFront();
		animeManager.PlayLoop(CharaAnime.HalfSitting);
		yield return null;
		yield return new WaitForSeconds(0.2f);
		SetDirection(true);
		PlayAnimeAsync(CharaAnime.SleepBegin);
		yield return null;
		animeManager.PlayLoop(CharaAnime.Sleeping);
		float t2 = 0f;
		float limit2 = Random.Range(m_Param.minSleepTime, m_Param.maxSleepTime);
		while (t2 < limit2 && !RequestingAbort())
		{
			t2 += Time.deltaTime;
			yield return null;
		}
		PlayAnimeAsync(CharaAnime.SleepEnd);
		yield return null;
		Bezier2 bezier2 = new Bezier2(sleepPosition, (sleepPosition + entryPosition) * 0.5f + Character.JumpVector * 2f, entryPosition);
		SetDirection(true);
		character.SetFront();
		PlayAnimeAsync(CharaAnime.Jump1);
		yield return null;
		SetDirection(true);
		character.SetFront();
		animeManager.Play(CharaAnime.Jump2);
		float limit3 = animeManager.GetAnimeLength(CharaAnime.Jump2);
		float t3 = 0f;
		while (t3 < limit3)
		{
			SetPosition(bezier2.GetPointAtTime(t3 / limit3));
			t3 += Time.deltaTime;
			yield return null;
		}
		SetPosition(entryPosition);
		PlayAnimeAsync(CharaAnime.Jump3);
		yield return null;
	}
}
