using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterState_Decoparts_BallTossGame : CharacterState_DecopartsBase
{
	private BallTossGame.RoutineParam m_Param;

	private BallTossGame m_Decoparts;

	private Vector3 m_DefaultPos = Vector3.zero;

	private Vector3 m_BasePos = Vector3.zero;

	private Vector3 m_EntryPos = Vector3.zero;

	private List<Vector3> m_ThrowsPos = new List<Vector3>();

	private Vector3 m_ExitPos = Vector3.zero;

	private int m_Index;

	public CharacterState_Decoparts_BallTossGame(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_BallTossGame)
	{
	}

	public override void OnFinished()
	{
		GotoWalkLiner(m_DefaultPos);
		base.OnFinished();
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		RunAsyncAndBlockedResume(base.OnDecopartsMoving());
		playing = false;
		if (decoparts != null)
		{
			animeManager.SetActiveShadow(true);
			((BallTossGame)decoparts).Finish();
		}
		yield return null;
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		m_Param = (BallTossGame.RoutineParam)param_;
		m_Decoparts = (BallTossGame)decoparts;
		m_DefaultPos = GetPosition();
		m_Index = m_Param.characterIndex;
		m_BasePos = decoparts.transform.localPosition;
		m_EntryPos = m_BasePos + m_Param.entryPoint;
		if (m_Param.characterIndex == 0)
		{
			foreach (Vector3 p in m_Param.throwPointsL)
			{
				m_ThrowsPos.Add(m_BasePos + p);
			}
		}
		else
		{
			foreach (Vector3 p2 in m_Param.throwPointsR)
			{
				m_ThrowsPos.Add(m_BasePos + p2);
			}
		}
		m_ExitPos = m_BasePos + m_Param.exitPoint;
		animeManager.SetToolColor(CharaAnime.Tamaire, "TamaireTama", m_Param.ballColor);
		playing = true;
		m_Decoparts.EntryToManager();
		GotoRunningLiner(GetThrowPosition());
		yield return null;
		m_Decoparts.OnCharacterReached();
		while (!RequestingAbort())
		{
			if (m_Decoparts.m_State == BallTossGameState.NOT_ENTRY)
			{
				yield return null;
			}
			else if (m_Decoparts.m_State == BallTossGameState.WAIT_READY)
			{
				PlayAnimeAsync(CharaAnime.Wait);
				SetLookDirection(decoparts.transform.localPosition);
				character.SetFront();
				yield return null;
			}
			else if (m_Decoparts.m_State == BallTossGameState.COUNTDOWN)
			{
				PlayJumpMotionAsync(GetPosition());
				yield return null;
			}
			else if (m_Decoparts.m_State == BallTossGameState.GAMING)
			{
				RunAsyncAndBlockedResume(_GamingMode());
				yield return null;
			}
			else if (m_Decoparts.m_State == BallTossGameState.RESULTING)
			{
				if (m_Decoparts.IsMost())
				{
					PlayAnimeAsync(CharaAnime.GladMute, 4);
					yield return null;
					character.SetLeftOrRight(true);
					PlayAnimeAsync(CharaAnime.FishingSuccess, 2);
					yield return null;
					character.SetLeftOrRight(false);
					PlayAnimeAsync(CharaAnime.FishingSuccess, 2);
					yield return null;
					PlayAnimeAsync(CharaAnime.FastTurn, 1);
					yield return null;
					character.SetLeftOrRight(true);
					PlayAnimeAsync(CharaAnime.FishingSuccessWait);
					float now = 0f;
					float limit = 2f;
					while (now < limit)
					{
						now += Time.deltaTime;
						yield return null;
					}
					yield return null;
				}
				else
				{
					PlayAnimeAsync(CharaAnime.Heartbroken2, 10);
					yield return null;
				}
				break;
			}
			yield return null;
		}
		playing = false;
		if (decoparts != null)
		{
			((BallTossGame)decoparts).Finish();
		}
		GotoRunningLiner(m_ExitPos);
		yield return null;
	}

	private Vector3 GetThrowPosition()
	{
		return m_ThrowsPos[Random.Range(0, m_ThrowsPos.Count)];
	}

	protected IEnumerator _GamingMode()
	{
		bool isSuccess = Random.Range(0, 100) < 60;
		CharacterAnimeManager.CALLBACK_INFO[] callbacks = new CharacterAnimeManager.CALLBACK_INFO[1]
		{
			new CharacterAnimeManager.CALLBACK_INFO(0, () =>
			{
				if (isSuccess)
				{
					GameObject gameObject = m_Decoparts.GenerateSuccessBall();
					if (gameObject != null)
					{
						gameObject.transform.localPosition = character.transform.localPosition - m_BasePos;
						gameObject.transform.localPosition += m_Decoparts.m_HandOffsetPoint.y * Vector3.up;
						if (Character.IsLeft(character.Direction))
						{
							gameObject.transform.localPosition -= m_Decoparts.m_HandOffsetPoint.x * Vector3.right;
						}
						else
						{
							gameObject.transform.localPosition += m_Decoparts.m_HandOffsetPoint.x * Vector3.right;
						}
						Vector3 localPosition = gameObject.transform.localPosition;
						Vector3 localPosition2 = m_Decoparts.m_BallTarget.localPosition;
						Vector3 b = (localPosition + localPosition2) * 0.5f + m_Decoparts.m_MaxBallHeight * 2f;
						gameObject.GetComponent<BallTossGameBall>().SetBezier(new Bezier2(localPosition, b, localPosition2));
						iTween.ValueTo(gameObject, iTween.Hash("from", 0, "to", 1, "time", m_Decoparts.m_BallSpeed, "onupdate", "OnUpdateBallPos"));
					}
				}
				else
				{
					GameObject gameObject2 = m_Decoparts.GenerateFailedBall();
					if (gameObject2 != null)
					{
						gameObject2.transform.localPosition = character.transform.localPosition - m_BasePos;
						gameObject2.transform.localPosition += m_Decoparts.m_HandOffsetPoint.y * Vector3.up;
						if (Character.IsLeft(character.Direction))
						{
							gameObject2.transform.localPosition -= m_Decoparts.m_HandOffsetPoint.x * Vector3.right;
						}
						else
						{
							gameObject2.transform.localPosition += m_Decoparts.m_HandOffsetPoint.x * Vector3.right;
						}
						Vector3 localPosition3 = gameObject2.transform.localPosition;
						Vector3 failedPosition = m_Decoparts.GetFailedPosition(m_Index);
						Vector3 b2 = (localPosition3 + failedPosition) * 0.5f + m_Decoparts.m_MaxBallHeight * 2f;
						gameObject2.GetComponent<BallTossGameBall>().SetBezier(new Bezier2(localPosition3, b2, failedPosition));
						iTween.ValueTo(gameObject2, iTween.Hash("from", 0, "to", 1, "time", m_Decoparts.m_BallSpeed, "onupdate", "OnUpdateBallPos", "oncomplete", "OnCompleteBallPos"));
					}
				}
			})
		};
		character.SetFront();
		SetLookDirection(decoparts.transform.localPosition);
		PlayAnimeAsync(CharaAnime.Tamaire, callbacks);
		yield return null;
		PlayLoop(CharaAnime.Wait);
		float now = 0f;
		float limit = Random.Range(0f, 1f);
		while (now < limit)
		{
			now += Time.deltaTime;
			yield return null;
		}
		if (isSuccess && Random.Range(0, 100) < 33)
		{
			PlayAnimeAsync(CharaAnime.GladMute);
			yield return null;
		}
		else if (!isSuccess)
		{
			PlayAnimeAsync(CharaAnime.ShortAngry);
			yield return null;
		}
		GotoRunningLiner(GetThrowPosition());
		yield return null;
		PlayLoop(CharaAnime.Wait);
		SetLookDirection(decoparts.transform.localPosition);
		character.SetFront();
		yield return null;
	}
}
