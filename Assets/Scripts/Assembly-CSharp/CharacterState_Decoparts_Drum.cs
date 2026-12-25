using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterState_Decoparts_Drum : CharacterState_DecopartsBase
{
	private DrumSet.RoutineParam m_Param;

	private DrumSet m_Decoparts;

	private Vector3? m_EntoryPos;

	private Vector3 m_WayPos = Vector3.zero;

	private Vector3 m_SitPos = Vector3.zero;

	private Vector3 m_ExitPos = Vector3.zero;

	public CharacterState_Decoparts_Drum(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_Drum)
	{
		RegisterInterrupt(base.RequestingAbort, _Abort);
	}

	private IEnumerator _Abort()
	{
		if (m_EntoryPos.HasValue)
		{
			GotoWalkLinerNoNormalize(m_EntoryPos.Value);
			yield return null;
			QuitCurrentState();
			yield return null;
		}
	}

	public override void OnFinished()
	{
		base.OnFinished();
		if (m_Decoparts != null)
		{
			m_Decoparts.Finish(m_Param.useMask);
			m_Decoparts.StopSound();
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
			((DrumSet)decoparts).StopSound();
		}
		RunAsyncAndBlockedResume(base.OnDecopartsMoving());
		yield return null;
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		m_Param = (DrumSet.RoutineParam)param_;
		m_Decoparts = (DrumSet)decoparts;
		Vector3 basePosition = decoparts.transform.localPosition;
		m_EntoryPos = basePosition + m_Param.entryPoint;
		m_WayPos = basePosition + m_Param.wayPoint;
		m_SitPos = basePosition + m_Param.sitPoint;
		m_ExitPos = basePosition + m_Param.exitPoint;
		character.SetFront();
		character.SetLeftOrRight(!decoparts.IsTurned());
		KeepGotoNoNormalize(m_WayPos);
		yield return null;
		animeManager.Play(CharaAnime.Sitdown);
		float now = 0f;
		float time = m_Param.sitDownTime;
		while (now < time)
		{
			now += Time.deltaTime;
			SetPosition(Vector3.Lerp(m_WayPos, m_SitPos, now / time));
			yield return null;
		}
		character.SetFront();
		character.SetLeftOrRight(decoparts.IsTurned());
		animeManager.PlayLoop(CharaAnime.DrumSet_Pause);
		float now2 = 0f;
		float time2 = m_Param.waitStartTime;
		while (now2 < time2)
		{
			now2 += Time.deltaTime;
			yield return null;
		}
		List<DrumSet.DrumAction> actions = m_Param.m_DrumAction;
		int roopCount = Random.Range(m_Param.minActionCount, m_Param.maxActionCount + 1);
		m_Decoparts.PlaySound(roopCount);
		for (int rc = 0; rc < roopCount; rc++)
		{
			for (int ac = 0; ac < actions.Count; ac++)
			{
				CharaAnime anime = CharaAnime.None;
				switch (actions[ac].state)
				{
				case DrumSet.DrumState.CloseHighHat:
					anime = CharaAnime.DrumSet_HH;
					m_Decoparts.BlowBass();
					break;
				case DrumSet.DrumState.HighHatSnare:
					anime = CharaAnime.DrumSet_HHSN;
					break;
				case DrumSet.DrumState.Move:
					anime = CharaAnime.DrumSet_Move;
					break;
				case DrumSet.DrumState.Fill:
					anime = CharaAnime.DrumSet_Fill;
					break;
				case DrumSet.DrumState.Flam:
					anime = CharaAnime.DrumSet_Flam;
					m_Decoparts.BlowBass();
					break;
				case DrumSet.DrumState.OpenHighHat:
					anime = CharaAnime.DrumSet_HH;
					m_Decoparts.BlowBass();
					m_Decoparts.OpenShot();
					break;
				}
				Debug.Log("[" + ac + "] " + anime);
				animeManager.PlayLoop(anime);
				float now3 = 0f;
				float limit = actions[ac].time;
				while (now3 < limit)
				{
					now3 += Time.deltaTime;
					yield return null;
				}
				yield return null;
			}
		}
		animeManager.PlayLoop(CharaAnime.DrumSet_Pause);
		yield return null;
		float now4 = 0f;
		float time3 = m_Param.waitEndTime;
		while (now4 < time3)
		{
			now4 += Time.deltaTime;
			yield return null;
		}
		character.SetFront();
		character.SetLeftOrRight(!decoparts.IsTurned());
		animeManager.Play(CharaAnime.Situp);
		float now5 = 0f;
		float time4 = m_Param.sitUpTime;
		while (now5 < time4)
		{
			now5 += Time.deltaTime;
			SetPosition(Vector3.Lerp(m_SitPos, m_WayPos, now5 / time4));
			yield return null;
		}
		PlayAnimeAsync(CharaAnime.FarmCare);
		yield return null;
		GotoWalkLinerNoNormalize(m_ExitPos);
		yield return null;
	}
}
