using System;
using System.Collections;
using System.Linq;
using UnityEngine;

public class CharacterState_Decoparts_RopeClimbing : CharacterState_DecopartsBase
{
	private RopeClimbing m_Decoparts;

	private RopeClimbing.RoutineParam m_Param;

	private Vector3 m_EntryPosition;

	private Vector3[] m_ToActionPositions;

	private Vector3 m_ActionPosition;

	private Vector3[] m_ToExitPositions;

	private Vector3 m_StartSlidePosition;

	private Vector3 m_ExitPosition;

	public CharacterState_Decoparts_RopeClimbing(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_RopeClimbing)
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
		m_Decoparts = decoparts as RopeClimbing;
		m_Param = (RopeClimbing.RoutineParam)param_;
		m_EntryPosition = m_Param.entryPoint;
		m_ToActionPositions = m_Param.toActionPoints;
		m_ActionPosition = m_Param.actionPoint;
		m_StartSlidePosition = m_Param.startSlidePoint;
		m_ExitPosition = m_Param.exitPoint;
		RopeClimbing.CLIMBING_DIRECTION m_direction = m_Param.direction;
		playing = true;
		bool climbed = false;
		int index = 0;
		if (m_direction == RopeClimbing.CLIMBING_DIRECTION.LEFT)
		{
			if (!m_Decoparts.IsTurned())
			{
				character.Direction = Character.DIRECTION.BackRight;
			}
			else
			{
				character.Direction = Character.DIRECTION.Back;
			}
		}
		else if (!m_Decoparts.IsTurned())
		{
			character.Direction = Character.DIRECTION.Back;
		}
		else
		{
			character.Direction = Character.DIRECTION.BackRight;
		}
		Action<Vector3> climbSuccess = (Vector3 x) =>
		{
			GotoLinerAssignedCharaAnime(x, CharaAnime.RopeClimbing, false, true);
		};
		Action<Vector3> climbFailed = (Vector3 x) =>
		{
			GotoLinerAssignedCharaAnime(x, CharaAnime.FunassyiWaitBack, false, true);
		};
		GotoRunningLiner(m_ToActionPositions[index]);
		yield return null;
		index++;
		Action<Vector3> action = climbSuccess;
		while (!climbed)
		{
			Vector3 charaTrans = character.transform.localPosition - decoparts.transform.localPosition;
			Vector3 pos = m_ToActionPositions.ElementAtOrDefault(index);
			if (pos != default(Vector3))
			{
				pos.z -= charaTrans.y * 0.1f;
				action(pos);
				yield return null;
			}
			else
			{
				climbed = true;
			}
			if (index >= m_ToActionPositions.Length - 1)
			{
				climbed = true;
			}
			if (UnityEngine.Random.Range(0f, 100f) < 30f && index > 1)
			{
				action = climbFailed;
				index--;
			}
			else
			{
				action = climbSuccess;
				index++;
			}
		}
		Vector3 offset = new Vector3(0f, 0.3f, 0f);
		SetPosition(GetPosition() + offset);
		GotoWalkLinerNoNormalize(m_ActionPosition);
		yield return null;
		SetPosition(m_ActionPosition);
		PlayAnimeAndWaitTime(CharaAnime.SigPoseReserve);
		yield return null;
		EL_Singleton<SoundManager>.GetInstance().Play(m_Decoparts.m_actionSE);
		animeManager.PlayLoop(CharaAnime.GachaMukPose);
		WaitForSecond(animeManager.GetAnimeLength(CharaAnime.GachaMukPose));
		yield return null;
		character.SetFront();
		animeManager.PlayLoop(CharaAnime.Wait);
		WaitForSecond(5f);
		yield return null;
		if (UnityEngine.Random.Range(0f, 100f) < 50f)
		{
			EL_Singleton<SoundManager>.GetInstance().Play(m_Decoparts.m_actionSE);
			animeManager.PlayLoop(CharaAnime.GachaMukPose);
			WaitForSecond(animeManager.GetAnimeLength(CharaAnime.GachaMukPose));
			yield return null;
		}
		WaitForSecondWithRequestingAbort(2f);
		yield return null;
		RunAsyncAndBlockedResume(_JumpFrom());
		yield return null;
	}

	private IEnumerator _JumpFrom()
	{
		HideShadow();
		SetPosition(m_ActionPosition);
		Bezier2 bezier = new Bezier2(m_ActionPosition, (m_ActionPosition + m_EntryPosition) * 0.5f + Character.JumpVector * 3f, m_EntryPosition);
		if (m_Decoparts.IsTurned())
		{
			character.Direction = (Character.DIRECTION)(((m_EntryPosition.x > m_EntryPosition.x) ? 1 : 0) | 0);
		}
		else
		{
			character.Direction = (Character.DIRECTION)(((!(m_EntryPosition.x < m_ActionPosition.x)) ? 1 : 0) | 0);
		}
		PlayAnimeAsync(CharaAnime.Jump1);
		yield return null;
		if (m_Decoparts.IsTurned())
		{
			character.Direction = (Character.DIRECTION)(((m_EntryPosition.x > m_ActionPosition.x) ? 1 : 0) | 0);
		}
		else
		{
			character.Direction = (Character.DIRECTION)(((!(m_EntryPosition.x < m_ActionPosition.x)) ? 1 : 0) | 0);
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
		SetPosition(m_EntryPosition);
		RestoreShadow();
		PlayAnimeAsync(CharaAnime.Jump3);
		yield return null;
	}
}
