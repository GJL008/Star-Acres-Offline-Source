using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_SpiralSlide : CharacterState_DecopartsBase
{
	private SpiralSlide.RoutineParam m_RoutineParam;

	private SpiralSlide m_Decoparts;

	private SpiralSlide.MoveState m_NowState;

	public bool m_Exit;

	public bool m_GoReversePath;

	public bool m_ReverseSuccess;

	private int catIndex;

	public CharacterState_Decoparts_SpiralSlide(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_SpiralSlide)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		RestoreShadow();
		SetRotate(0f);
		if (m_Decoparts != null)
		{
			m_Decoparts.Finish();
			m_Decoparts.SetNotUsingIndex(catIndex);
		}
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		RestoreShadow();
		SetRotate(0f);
		m_Decoparts.SetResetIsUsingIndex();
		animeManager.SetActiveShadow(true);
		return base.OnDecopartsMoving();
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		m_Decoparts = (SpiralSlide)decoparts;
		m_RoutineParam = (SpiralSlide.RoutineParam)param_;
		m_NowState = SpiralSlide.MoveState.GO_LANDING_POINT;
		catIndex = m_Decoparts.getCatIndex();
		m_RoutineParam.index = catIndex;
		do
		{
			switch (m_NowState)
			{
			case SpiralSlide.MoveState.GO_LANDING_POINT:
				RunAsyncAndBlockedResume(_GoLandingPoint());
				yield return null;
				break;
			case SpiralSlide.MoveState.WAIT_LANDING_POINT:
				RunAsyncAndBlockedResume(_WaitLandingPoint());
				yield return null;
				break;
			case SpiralSlide.MoveState.GO_TOP_POINT_3:
				RunAsyncAndBlockedResume(_GoTopPoint3());
				yield return null;
				break;
			case SpiralSlide.MoveState.WAIT_TOP_POINT_3:
				RunAsyncAndBlockedResume(_WaitTopPoint3());
				yield return null;
				break;
			case SpiralSlide.MoveState.GO_TOP_POINT_2:
				RunAsyncAndBlockedResume(_GoTopPoint2());
				yield return null;
				break;
			case SpiralSlide.MoveState.WAIT_TOP_POINT_2:
				RunAsyncAndBlockedResume(_WaitTopPoint2());
				yield return null;
				break;
			case SpiralSlide.MoveState.GO_TOP_POINT_1:
				RunAsyncAndBlockedResume(_GoTopPoint1());
				yield return null;
				break;
			case SpiralSlide.MoveState.WAIT_TOP_POINT_1:
				RunAsyncAndBlockedResume(_WaitTopPoint1());
				yield return null;
				break;
			case SpiralSlide.MoveState.FINISH:
				RunAsyncAndBlockedResume(_Finish());
				yield return null;
				break;
			case SpiralSlide.MoveState.SLIDING:
				RunAsyncAndBlockedResume(_Sliding());
				yield return null;
				break;
			default:
				Debug.Log("@@@ In default.");
				yield return null;
				break;
			}
		}
		while (m_NowState != SpiralSlide.MoveState.ABORT);
		GotoRunningLinerNoNormalize(m_RoutineParam.exitPoint);
		yield return null;
	}

	private IEnumerator _GoLandingPoint()
	{
		GotoRunningLinerNoNormalize(m_RoutineParam.goLandingPoints.ToArray());
		yield return null;
		m_NowState = SpiralSlide.MoveState.GO_TOP_POINT_3;
		yield return null;
	}

	private IEnumerator _WaitLandingPoint()
	{
		m_NowState = SpiralSlide.MoveState.GO_TOP_POINT_3;
		yield return null;
	}

	private IEnumerator _GoTopPoint3()
	{
		GotoRunningLinerNoNormalize(m_RoutineParam.goTop3Points.ToArray());
		yield return null;
		m_NowState = SpiralSlide.MoveState.GO_TOP_POINT_2;
		yield return null;
	}

	private IEnumerator _WaitTopPoint3()
	{
		m_NowState = SpiralSlide.MoveState.GO_TOP_POINT_2;
		yield return null;
	}

	private IEnumerator _GoTopPoint2()
	{
		GotoRunningLinerNoNormalize(m_RoutineParam.goTop2Points.ToArray());
		yield return null;
		m_NowState = SpiralSlide.MoveState.GO_TOP_POINT_1;
		yield return null;
	}

	private IEnumerator _WaitTopPoint2()
	{
		m_NowState = SpiralSlide.MoveState.GO_TOP_POINT_1;
		yield return null;
	}

	private IEnumerator _GoTopPoint1()
	{
		GotoRunningLinerNoNormalize(m_RoutineParam.goTop1Points.ToArray());
		yield return null;
		m_NowState = SpiralSlide.MoveState.WAIT_TOP_POINT_1;
		yield return null;
	}

	private IEnumerator _WaitTopPoint1()
	{
		animeManager.PlayLoop(CharaAnime.Wait);
		float waitTime = 0f;
		float direction = 0f;
		while (waitTime < 0.1f)
		{
			waitTime += Time.deltaTime;
			direction += Time.deltaTime;
			if (1f < direction)
			{
				Character.DIRECTION beforeDirection = character.Direction;
				direction = 0f;
				character.SetLeftOrRight(Random.Range(0, 2) == 0);
				character.SetFrontOrBack(Random.Range(0, 2) == 0);
				if (character.Direction != beforeDirection)
				{
					animeManager.UpdateImage();
				}
			}
			yield return null;
		}
		m_NowState = SpiralSlide.MoveState.SLIDING;
		yield return null;
	}

	private IEnumerator _Sliding()
	{
		HideShadow();
		int count = 0;
		foreach (SpiralSlide.Route route in m_RoutineParam.slidingPoints)
		{
			Vector3 fromPosition = GetPosition();
			Vector3 toPosition = route.p + m_Decoparts.baseOffset * m_RoutineParam.index;
			float charaRotate = ((!m_Decoparts.IsTurned()) ? route.charaRotate : (0f - route.charaRotate));
			Character.DIRECTION beforeDirection = character.Direction;
			character.SetLeftOrRight((fromPosition.x > toPosition.x) ^ route.reverseLR);
			character.SetFrontOrBack(route.isFront);
			Character.DIRECTION currentDirection = character.Direction;
			Debug.Log("@@@ " + count + " " + ((Vector2)(toPosition - fromPosition)).magnitude / (((Vector2)(toPosition - fromPosition)).magnitude / route.slideSpeed));
			count++;
			PlayAnimeAndTransformAsync(CharaAnime.Sit2, toPosition + m_Decoparts.RevisionTurn(m_Decoparts.sitdownOffset), charaRotate, ((Vector2)(toPosition - fromPosition)).magnitude / route.slideSpeed);
			yield return null;
		}
		m_NowState = SpiralSlide.MoveState.FINISH;
		yield return null;
	}

	private IEnumerator _Finish()
	{
		Vector3 currentPos = GetPosition();
		Vector3 charaOffset = new Vector3(0.2f, -0.2f, -0.015f) * m_RoutineParam.index;
		SetPosition(currentPos + charaOffset);
		yield return null;
		switch (Random.Range(0, 2))
		{
		case 0:
			PlayAnimeAsync(CharaAnime.Glad, 3);
			yield return null;
			break;
		case 1:
			PlayAnimeAsync(CharaAnime.FarmCare);
			yield return null;
			break;
		}
		m_NowState = SpiralSlide.MoveState.ABORT;
		yield return null;
	}
}
