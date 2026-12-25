using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_ClimbMt : CharacterState_DecopartsBase
{
	private Fujisan2 m_Decoparts;

	private Fujisan2.RoutineParam m_Param;

	private Vector3 m_EntryPosition;

	private Vector3[] m_ToActionPositions;

	private Vector3 m_ActionPosition;

	private Vector3[] m_ToExitPositions;

	private Vector3 m_StartSlidePosition;

	private Vector3 m_ExitPosition;

	private Fujisan2 slide;

	private Fujisan2.MoveType beforeMoveType;

	public CharacterState_Decoparts_ClimbMt(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_ClimbMt)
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
		m_Decoparts = decoparts.GetComponent<Fujisan2>();
		slide = (Fujisan2)decoparts;
		m_Param = (Fujisan2.RoutineParam)param_;
		m_EntryPosition = m_Param.entryPoint;
		m_ToActionPositions = m_Param.toActionPoints;
		m_ActionPosition = m_Param.actionPoint;
		m_StartSlidePosition = m_Param.startSlidePoint;
		m_ExitPosition = m_Param.exitPoint;
		playing = true;
		int index = 0;
		Vector3[] toActionPositions = m_ToActionPositions;
		foreach (Vector3 p in toActionPositions)
		{
			if (index < m_Param.climbTiredCount)
			{
				GotoRunningLinerNoNormalize(p);
			}
			else
			{
				GotoWalkLinerNoNormalize(p);
			}
			index++;
			yield return null;
		}
		GotoWalkLinerNoNormalize(m_ActionPosition);
		yield return null;
		SetPosition(m_ActionPosition);
		PlayAnimeAndWaitTime(CharaAnime.SigPoseReserve);
		yield return null;
		animeManager.PlayLoop(CharaAnime.SigPose);
		WaitForSecondWithRequestingAbort(2f);
		yield return null;
		PlayAnimeAndWaitTime(CharaAnime.SigPoseReserve);
		yield return null;
		GotoWalkLinerNoNormalize(m_StartSlidePosition);
		yield return null;
		PlayLoop(CharaAnime.Wait);
		yield return null;
		WaitForSecondWithRequestingAbort(1f);
		yield return null;
		RunAsyncAndBlockedResume(_Sliding(m_Param.slide));
		yield return null;
		PlayAnimeAsync(CharaAnime.FarmCare);
		yield return null;
		playing = false;
		GotoRunningLinerNoNormalize(m_ExitPosition);
		yield return null;
		SetPosition(m_ExitPosition);
		yield return null;
	}

	private IEnumerator _Sliding(Fujisan2.Route[] routes, bool reverse = false)
	{
		Fujisan2.MoveType slideConvertTo = Fujisan2.MoveType.Slide;
		HideShadow();
		foreach (Fujisan2.Route route in routes)
		{
			Vector3 fromPosition = GetPosition();
			Vector3 toPosition = route.p;
			float charaRotate = ((!decoparts.IsTurned()) ? route.charaRotate : (0f - route.charaRotate));
			float moveSpeed = character.WalkSpeed;
			CharaAnime animeType = CharaAnime.Walk;
			Character.DIRECTION beforeDirection = character.Direction;
			character.SetLeftOrRight((fromPosition.x > toPosition.x) ^ route.reverseLR);
			character.SetFrontOrBack(route.front);
			Character.DIRECTION currentDirection = character.Direction;
			Fujisan2.MoveType moveType = route.moveType;
			if (moveType == Fujisan2.MoveType.Slide)
			{
				moveType = slideConvertTo;
			}
			if (moveType == Fujisan2.MoveType.Slide)
			{
				if (beforeMoveType != Fujisan2.MoveType.Slide)
				{
					character.Direction = beforeDirection;
					animeManager.SetActiveShadow(false);
					PlayAnimeAndTransformAsync(CharaAnime.Sitdown, fromPosition + slide.RevisionTurn(slide.sitdownOffset), charaRotate, slide.sitdownTime);
					yield return null;
					character.Direction = currentDirection;
				}
				PlayAnimeAndTransformAsync(CharaAnime.Sit, toPosition + slide.RevisionTurn(slide.sitdownOffset), charaRotate, ((Vector2)(toPosition - fromPosition)).magnitude / route.slideSpeed);
				yield return null;
			}
			if (route.end)
			{
				break;
			}
			beforeMoveType = moveType;
		}
		RestoreShadow();
		animeManager.SetActiveShadow(true);
	}
}
