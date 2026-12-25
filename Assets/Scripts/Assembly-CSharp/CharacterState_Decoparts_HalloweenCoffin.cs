using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_HalloweenCoffin : CharacterState_DecopartsBase
{
	private HalloweenCoffin.RoutineParam m_Param;

	private HalloweenCoffin m_Decoparts;

	private Vector3 m_BasePosition = Vector3.zero;

	private Vector3 m_EntryPosition = Vector3.zero;

	private Vector3 m_JumpPosition = Vector3.zero;

	private Vector3 m_SleepPosition = Vector3.zero;

	private Vector3 m_PeepPosition = Vector3.zero;

	private Vector3 m_ExitPosition = Vector3.zero;

	private Animation m_CoffinLib;

	private Animation m_CoffinParent;

	private Animation m_CoffinGhost;

	public CharacterState_Decoparts_HalloweenCoffin(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_HalloweenCoffin)
	{
	}

	public override void OnFinished()
	{
		GotoWalkLiner(m_BasePosition);
		RestoreShadow();
		base.OnFinished();
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		RunAsyncAndBlockedResume(base.OnDecopartsMoving());
		playing = false;
		if (m_CoffinLib != null)
		{
			m_CoffinLib.Stop();
		}
		if (m_CoffinParent != null)
		{
			m_CoffinParent.Stop();
		}
		if (m_CoffinGhost != null)
		{
			m_CoffinGhost.Stop();
		}
		if (decoparts != null)
		{
			((HalloweenCoffin)decoparts).Finish();
		}
		animeManager.SetActiveShadow(true);
		yield return null;
	}

	protected override IEnumerator DecopartsRoutine(object param, bool resumed)
	{
		m_Param = (HalloweenCoffin.RoutineParam)param;
		m_Decoparts = (HalloweenCoffin)decoparts;
		m_BasePosition = GetPosition();
		m_EntryPosition = decoparts.transform.localPosition + m_Param.entryPoint;
		m_JumpPosition = decoparts.transform.localPosition + m_Param.jumpPoint;
		m_SleepPosition = decoparts.transform.localPosition + m_Param.sleepPoint;
		m_PeepPosition = decoparts.transform.localPosition + m_Param.peepPoint;
		m_ExitPosition = decoparts.transform.localPosition + m_Param.exitPoint;
		m_CoffinLib = m_Param.coffinLib;
		m_CoffinParent = m_Param.parent;
		m_CoffinGhost = m_Param.ghost;
		playing = true;
		bool isEscapeEnding = false;
		UpdateCharacterDivision(true);
		m_CoffinLib.Play("CoffinLid_open");
		yield return null;
		SetDirection(true);
		character.SetBack();
		PlayJumpMotionAsync(m_JumpPosition);
		yield return null;
		int actionRate = Random.Range(0, m_Param.jumpStateRate + m_Param.openSleepStateRate + m_Param.closeSleepStateRate + m_Param.peepStateRate + m_Param.surpliseStateRate);
		if (actionRate < m_Param.jumpStateRate)
		{
			RunAsyncAndBlockedResume(_JumpMode());
		}
		else if (actionRate < m_Param.jumpStateRate + m_Param.openSleepStateRate)
		{
			RunAsyncAndBlockedResume(_OpenSleepMode());
		}
		else if (actionRate < m_Param.jumpStateRate + m_Param.openSleepStateRate + m_Param.closeSleepStateRate)
		{
			RunAsyncAndBlockedResume(_CloseSleepMode());
		}
		else if (actionRate < m_Param.jumpStateRate + m_Param.openSleepStateRate + m_Param.closeSleepStateRate + m_Param.peepStateRate)
		{
			RunAsyncAndBlockedResume(_PeepMode());
		}
		else if (actionRate < m_Param.jumpStateRate + m_Param.openSleepStateRate + m_Param.closeSleepStateRate + m_Param.peepStateRate + m_Param.surpliseStateRate)
		{
			RunAsyncAndBlockedResume(_SurpriseMode());
			isEscapeEnding = true;
		}
		yield return null;
		animeManager.SetActiveShadow(false);
		Bezier2 bezierA = new Bezier2(m_JumpPosition, (m_JumpPosition + m_ExitPosition) * 0.5f + Character.JumpVector * 2f, m_ExitPosition);
		SetDirection();
		character.SetFront();
		animeManager.Play(CharaAnime.Jump1);
		while (animeManager.IsPlaying())
		{
			yield return null;
		}
		SetDirection();
		character.SetFront();
		animeManager.Play(CharaAnime.Jump2);
		float limitA = animeManager.GetAnimeLength(CharaAnime.Jump2);
		float nowA = 0f;
		while (animeManager.IsPlaying())
		{
			float a = Mathf.Clamp01(nowA / limitA);
			SetPosition(bezierA.GetPointAtTime(a));
			nowA += Time.deltaTime;
			yield return null;
		}
		SetPosition(m_ExitPosition);
		SetDirection();
		character.SetFront();
		animeManager.Play(CharaAnime.Jump3);
		while (animeManager.IsPlaying())
		{
			yield return null;
		}
		animeManager.SetActiveShadow(true);
		yield return null;
		m_CoffinLib.Play("CoffinLid_close");
		playing = false;
		if (decoparts != null)
		{
			((HalloweenCoffin)decoparts).Finish();
		}
		if (isEscapeEnding)
		{
			BackToHomeOrEscape(m_BasePosition, 5);
		}
		else
		{
			GotoWalkLinerNoNormalize(m_ExitPosition);
		}
		yield return null;
	}

	protected IEnumerator _JumpMode()
	{
		SetPosition(m_SleepPosition);
		SetDirection(true);
		character.SetFront();
		animeManager.Play(CharaAnime.SleepBegin);
		while (animeManager.IsPlaying())
		{
			yield return null;
		}
		animeManager.PlayLoop(CharaAnime.Sleeping);
		m_CoffinLib.Play("CoffinLid_close");
		while (m_CoffinLib.IsPlaying("CoffinLid_close"))
		{
			yield return null;
		}
		float waitLimit = Random.Range(3f, 6f);
		float waitNow = 0f;
		while (waitNow < waitLimit)
		{
			waitNow += Time.deltaTime;
			yield return null;
		}
		animeManager.SetActiveShadow(false);
		m_CoffinLib.Play("CoffinLid_jump");
		SetDirection();
		character.SetFront();
		animeManager.Play(CharaAnime.Jump2);
		bool hasRequestedSleepBegin = false;
		float nyankodefaultpos = character.transform.localPosition.y;
		float timeJump = 0f;
		while (m_CoffinLib.IsPlaying("CoffinLid_jump"))
		{
			timeJump += Time.deltaTime;
			float y = Mathf.Clamp(m_CoffinLib.transform.position.y - 3.5f, nyankodefaultpos, m_CoffinLib.transform.position.y);
			Vector3 pos = new Vector3(character.transform.localPosition.x, y, character.transform.localPosition.z);
			SetPosition(pos);
			if (y == nyankodefaultpos && timeJump > 1f)
			{
				SetPosition(m_SleepPosition);
				SetDirection(true);
				character.SetFront();
				if (!hasRequestedSleepBegin)
				{
					animeManager.Play(CharaAnime.SleepBegin);
					while (animeManager.IsPlaying())
					{
						yield return null;
					}
					hasRequestedSleepBegin = true;
				}
				animeManager.PlayLoop(CharaAnime.Sleeping);
			}
			yield return null;
		}
		float yointime = Random.Range(2f, 4f);
		float yoindeltatime = 0f;
		while (yoindeltatime < yointime)
		{
			yoindeltatime += Time.deltaTime;
			yield return null;
		}
		m_CoffinLib.Play("CoffinLid_open");
		while (m_CoffinLib.isPlaying)
		{
			yield return null;
		}
		animeManager.Play(CharaAnime.SleepEnd);
		while (animeManager.IsPlaying())
		{
			yield return null;
		}
		SetDirection();
		animeManager.Play(CharaAnime.FarmCare);
		while (animeManager.IsPlaying())
		{
			yield return null;
		}
		yield return null;
	}

	protected IEnumerator _OpenSleepMode()
	{
		SetPosition(m_SleepPosition);
		SetDirection(true);
		character.SetFront();
		animeManager.Play(CharaAnime.SleepBegin);
		while (animeManager.IsPlaying())
		{
			yield return null;
		}
		animeManager.PlayLoop(CharaAnime.Sleeping);
		m_CoffinGhost.Play("CoffinGhostAppear");
		while (m_CoffinGhost.IsPlaying("CoffinGhostAppear"))
		{
			yield return null;
		}
		m_CoffinGhost.Play("CoffinGhostFloat");
		float sleepLimit = Random.Range(m_Param.closeSleepMinTime, m_Param.closeSleepMaxTime);
		float sleepNow = 0f;
		while (sleepNow < sleepLimit)
		{
			sleepNow += Time.deltaTime;
			yield return null;
		}
		m_CoffinGhost.Stop();
		m_CoffinGhost.Play("CoffinGhostDisappear");
		while (m_CoffinGhost.IsPlaying("CoffinGhostDisappear"))
		{
			yield return null;
		}
		animeManager.Play(CharaAnime.SleepEnd);
		while (animeManager.IsPlaying())
		{
			yield return null;
		}
	}

	protected IEnumerator _CloseSleepMode()
	{
		SetPosition(m_SleepPosition);
		SetDirection(true);
		character.SetFront();
		animeManager.Play(CharaAnime.SleepBegin);
		while (animeManager.IsPlaying())
		{
			yield return null;
		}
		animeManager.PlayLoop(CharaAnime.Sleeping);
		m_CoffinLib.Play("CoffinLid_close");
		m_CoffinParent.Play("HalloweenCoffin");
		m_CoffinGhost.Play("CoffinGhostAppear");
		while (m_CoffinGhost.IsPlaying("CoffinGhostAppear"))
		{
			yield return null;
		}
		m_CoffinGhost.Play("CoffinGhostFloat");
		float sleepLimit = Random.Range(m_Param.openSleepMinTime, m_Param.openSleepMaxTime);
		float sleepNow = 0f;
		while (sleepNow < sleepLimit)
		{
			sleepNow += Time.deltaTime;
			yield return null;
		}
		m_CoffinGhost.Stop();
		m_CoffinGhost.Play("CoffinGhostDisappear");
		while (m_CoffinGhost.IsPlaying("CoffinGhostDisappear"))
		{
			yield return null;
		}
		m_CoffinParent.Stop();
		m_CoffinLib.Play("CoffinLid_open");
		if (m_CoffinLib.IsPlaying("CoffinLid_open"))
		{
			yield return null;
		}
		animeManager.Play(CharaAnime.SleepEnd);
		while (animeManager.IsPlaying())
		{
			yield return null;
		}
	}

	protected IEnumerator _PeepMode()
	{
		SetPosition(m_SleepPosition);
		SetDirection(true);
		character.SetFront();
		animeManager.Play(CharaAnime.SleepBegin);
		while (animeManager.IsPlaying())
		{
			yield return null;
		}
		animeManager.PlayLoop(CharaAnime.SleepingOpenEye);
		m_CoffinLib.Play("CoffinLid_close");
		while (m_CoffinLib.IsPlaying("CoffinLid_close"))
		{
			yield return null;
		}
		float waitLimit = Random.Range(3f, 6f);
		float waitNow = 0f;
		while (waitNow < waitLimit)
		{
			waitNow += Time.deltaTime;
			yield return null;
		}
		for (int index = 0; index < Random.Range(2, 3); index++)
		{
			m_CoffinLib.Play("CoffinLid_peep");
			while (m_CoffinLib.IsPlaying("CoffinLid_peep"))
			{
				yield return null;
			}
			float intervalLimit = Random.Range(2f, 3f);
			float intervalNow = 0f;
			while (intervalNow < intervalLimit)
			{
				intervalNow += Time.deltaTime;
				yield return null;
			}
		}
		m_CoffinLib.Play("CoffinLid_open");
		while (m_CoffinLib.IsPlaying("CoffinLid_open"))
		{
			yield return null;
		}
		animeManager.Play(CharaAnime.SleepEnd);
		while (animeManager.IsPlaying())
		{
			yield return null;
		}
		yield return null;
	}

	protected IEnumerator _SurpriseMode()
	{
		animeManager.PlayLoop(CharaAnime.Crouch);
		m_CoffinGhost.Play("CoffinGhostAppear");
		while (m_CoffinGhost.IsPlaying("CoffinGhostAppear"))
		{
			yield return null;
		}
		m_CoffinGhost.Play("CoffinGhostFloat");
		for (int index = 0; index < 2; index++)
		{
			SetDirection();
			animeManager.UpdateImage();
			float waitLimit = 0.75f;
			float waitNow = 0f;
			while (waitNow < waitLimit)
			{
				waitNow += Time.deltaTime;
				yield return null;
			}
			SetDirection(true);
			animeManager.UpdateImage();
			float waitLimit2 = 1f;
			float waitNow2 = 0f;
			while (waitNow2 < waitLimit2)
			{
				waitNow2 += Time.deltaTime;
				yield return null;
			}
		}
		animeManager.PlayLoop(CharaAnime.Wait);
		float waitLimit3 = 1f;
		float waitNow3 = 0f;
		while (waitNow3 < waitLimit3)
		{
			waitNow3 += Time.deltaTime;
			yield return null;
		}
		character.SetBack();
		float waitLimit4 = 0.5f;
		float waitNow4 = 0f;
		while (waitNow4 < waitLimit4)
		{
			waitNow4 += Time.deltaTime;
			yield return null;
		}
		m_CoffinGhost.Stop();
		float waitLimit5 = 1f;
		float waitNow5 = 0f;
		while (waitNow5 < waitLimit5)
		{
			waitNow5 += Time.deltaTime;
			yield return null;
		}
		EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.CatVoice5);
		PlayAnimeAsync(CharaAnime.Jump1);
		yield return null;
		animeManager.Play(CharaAnime.Jump2);
		float waitLimit6 = animeManager.GetAnimeLength(CharaAnime.Jump2) / 2f;
		float waitNow6 = 0f;
		while (waitNow6 < waitLimit6)
		{
			waitNow6 += Time.deltaTime;
			yield return null;
		}
		PlayAnimeAsync(CharaAnime.Jump3);
		yield return null;
		animeManager.PlayLoop(CharaAnime.Wait);
		m_CoffinGhost.Play("CoffinGhostDisappear");
		while (m_CoffinGhost.IsPlaying("CoffinGhostDisappear"))
		{
			yield return null;
		}
		yield return null;
	}

	private void UpdateCharacterDivision(bool IsEnteringRoom)
	{
		if (IsEnteringRoom)
		{
			character.SetBack();
			if (objManager.TurnFlag)
			{
				character.SetRight();
			}
			else
			{
				character.SetLeft();
			}
		}
		else
		{
			character.SetFront();
			if (objManager.TurnFlag)
			{
				character.SetLeft();
			}
			else
			{
				character.SetRight();
			}
		}
	}
}
