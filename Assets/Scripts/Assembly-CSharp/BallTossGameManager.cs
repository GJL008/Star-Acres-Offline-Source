using System.Collections.Generic;
using UnityEngine;

public class BallTossGameManager : Singleton<BallTossGameManager>
{
	public BallTossGameManagerState m_State;

	[SerializeField]
	private int m_GameSetCount = 20;

	[SerializeField]
	private float m_AcceptCountDown;

	[SerializeField]
	private float m_AcceptCountDownLimit = 10f;

	[SerializeField]
	private float m_StartCountDown;

	[SerializeField]
	private float m_StartCountDownLimit = 10f;

	[SerializeField]
	private float m_ResultingCountDown;

	[SerializeField]
	private float m_ResultingCountDownLimit = 3f;

	[SerializeField]
	private List<BallTossGame> m_Entered;

	private BallTossGame m_Most;

	protected override void Initialize()
	{
		m_State = BallTossGameManagerState.ACCEPTING;
		m_AcceptCountDown = 0f;
		m_StartCountDown = 0f;
		m_ResultingCountDown = 0f;
	}

	public void EntryToGame(BallTossGame ballTossGame)
	{
		lock (this)
		{
			if (m_State == BallTossGameManagerState.ACCEPTING_NEVER)
			{
				m_AcceptCountDown = m_AcceptCountDownLimit;
				m_State = BallTossGameManagerState.ACCEPTING;
			}
			if (!m_Entered.Contains(ballTossGame))
			{
				m_Entered.Add(ballTossGame);
			}
		}
	}

	public int GetCountDown()
	{
		return Mathf.FloorToInt(m_StartCountDown);
	}

	public bool AbstentionGame(BallTossGame ballTossGame)
	{
		lock (this)
		{
			if (m_Entered.Contains(ballTossGame))
			{
				m_Entered.Remove(ballTossGame);
				return true;
			}
			return false;
		}
	}

	public bool IsMost(BallTossGame ballTossGame)
	{
		if (m_Most == null)
		{
			return false;
		}
		return m_Most == ballTossGame;
	}

	private void Update()
	{
		if (m_Entered.Count == 0 && (m_State == BallTossGameManagerState.WAIT_ALL_READY || m_State == BallTossGameManagerState.GAMING || m_State == BallTossGameManagerState.RESULTING))
		{
			m_State = BallTossGameManagerState.ACCEPTING_NEVER;
		}
		if (m_State == BallTossGameManagerState.ACCEPTING_NEVER)
		{
		}
		if (m_State == BallTossGameManagerState.ACCEPTING)
		{
			m_AcceptCountDown -= Time.deltaTime;
			if (m_AcceptCountDown <= 0f)
			{
				m_State = BallTossGameManagerState.WAIT_ALL_READY;
			}
		}
		if (m_State == BallTossGameManagerState.WAIT_ALL_READY)
		{
			bool flag = true;
			foreach (BallTossGame item in m_Entered)
			{
				if (item.m_State != BallTossGameState.WAIT_READY)
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				m_StartCountDown = m_StartCountDownLimit;
				m_State = BallTossGameManagerState.COUNTDOWN;
			}
		}
		if (m_State == BallTossGameManagerState.COUNTDOWN)
		{
			m_StartCountDown -= Time.deltaTime;
			if (m_StartCountDown <= 0f)
			{
				m_State = BallTossGameManagerState.GAMING;
			}
		}
		if (m_State == BallTossGameManagerState.GAMING && IsGameEnd())
		{
			m_ResultingCountDown = m_ResultingCountDownLimit;
			m_State = BallTossGameManagerState.RESULTING;
			m_Most = Judge1st();
		}
		if (m_State == BallTossGameManagerState.RESULTING)
		{
			m_ResultingCountDown -= Time.deltaTime;
			if (m_ResultingCountDown <= 0f)
			{
				m_State = BallTossGameManagerState.ACCEPTING_NEVER;
				m_Entered.Clear();
			}
		}
	}

	private bool IsGameEnd()
	{
		if (m_Entered.Count == 0)
		{
			return true;
		}
		foreach (BallTossGame item in m_Entered)
		{
			if (item.m_SuccessBallPool != null && m_GameSetCount <= item.m_SuccessBallPool.transform.childCount)
			{
				return true;
			}
		}
		return false;
	}

	private BallTossGame Judge1st()
	{
		BallTossGame ballTossGame = null;
		foreach (BallTossGame item in m_Entered)
		{
			if (ballTossGame == null && item.m_SuccessBallPool != null)
			{
				ballTossGame = item;
			}
			else if (item.m_SuccessBallPool != null && ballTossGame.m_SuccessBallPool.transform.childCount <= item.m_SuccessBallPool.transform.childCount)
			{
				ballTossGame = item;
			}
		}
		return ballTossGame;
	}
}
