using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_Fujisan : CharacterState_DecopartsBase
{
	private Fujisan m_Decoparts;

	private Fujisan.RoutineParam m_Param;

	private Vector3 m_EntryPosition;

	private Vector3 m_ActionPosition;

	private Vector3 m_MiddlePosition;

	public CharacterState_Decoparts_Fujisan(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_Fujisan)
	{
	}

	public override void OnFinished()
	{
		RestoreShadow();
		base.OnFinished();
		if (m_Decoparts != null)
		{
			m_Decoparts.Finish(m_Param.useFlag);
		}
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		RestoreShadow();
		if (m_Decoparts != null)
		{
			m_Decoparts.transform.localScale = Vector3.one;
			m_Decoparts.transform.localRotation = Quaternion.Euler(Vector3.zero);
			m_Decoparts.OnDecopartsMoving();
		}
		RunAsyncAndBlockedResume(base.OnDecopartsMoving());
		yield return null;
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		m_Decoparts = decoparts.GetComponent<Fujisan>();
		m_Param = (Fujisan.RoutineParam)param_;
		m_EntryPosition = m_Param.entryPoint;
		m_ActionPosition = m_Param.actionPoint;
		playing = true;
		GotoWalkLinerNoNormalize(m_ActionPosition);
		yield return null;
		SetPosition(m_ActionPosition);
		bool isAmanoIwato = Random.Range(0, 3) == 0;
		float now = 0f;
		float limit = m_Param.waitAppearTime;
		bool hasAnimationRequested = false;
		if (isAmanoIwato)
		{
			character.SetFront();
			PlayLoop(CharaAnime.DrumNoTool);
			while (!m_Decoparts.HasSunAppeared())
			{
				now += Time.deltaTime;
				if ((int)now != 0)
				{
					if ((int)now % 2 == 0)
					{
						character.SetLeft();
					}
					else
					{
						character.SetRight();
					}
				}
				if (m_Param.waitAppearTime < now)
				{
					m_Decoparts.RequestAppearSunlize();
				}
				yield return null;
			}
		}
		else
		{
			SetLookDirection(decoparts.transform.localPosition);
			character.SetBack();
			PlayLoop(CharaAnime.Wait);
			while (!m_Decoparts.HasSunAppeared())
			{
				now += Time.deltaTime;
				if (m_Param.waitAppearTime < now)
				{
					m_Decoparts.RequestAppearSunlize();
				}
				yield return null;
			}
		}
		character.SetFront();
		SetLookDirection(decoparts.transform.localPosition);
		PlayLoop(CharaAnime.Glad);
		yield return null;
		float now2 = 0f;
		float limit2 = m_Param.waitHideTime;
		while (m_Decoparts.HasSunAppeared())
		{
			now2 += Time.deltaTime;
			if (limit2 < now2)
			{
				break;
			}
			yield return null;
		}
		m_Decoparts.RequestHideSunlize();
		while (m_Decoparts.HasSunAppeared())
		{
			yield return null;
		}
		PlayAnimeAsync(CharaAnime.GladMute);
		yield return null;
		if (Random.Range(0, 2) == 0)
		{
			PlayAnimeAsync(CharaAnime.FarmCare);
		}
		GotoWalkLinerNoNormalize(m_EntryPosition);
		yield return null;
	}
}
