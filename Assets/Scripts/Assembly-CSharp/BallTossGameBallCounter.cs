using UnityEngine;

public class BallTossGameBallCounter : MonoBehaviour
{
	[SerializeField]
	private BallTossGame m_Decoparts;

	[SerializeField]
	private TextMesh m_CounterMesh;

	[SerializeField]
	private TextMeshHelper m_CounterHelper;

	private int m_CachedCounter;

	private void Update()
	{
		switch (m_Decoparts.m_State)
		{
		case BallTossGameState.WAIT_READY:
		{
			int countDown = Singleton<BallTossGameManager>.I.GetCountDown();
			if (countDown == 1 || countDown == 2 || countDown == 3)
			{
				if (m_CachedCounter != countDown)
				{
					m_CachedCounter = countDown;
					m_CounterHelper.text = countDown.ToString();
					m_CounterMesh.characterSize = 0.2f;
					m_CounterHelper.Color = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
					m_CounterHelper.GetComponent<Animation>().Play("Counter");
				}
			}
			else
			{
				m_CachedCounter = 0;
				m_CounterHelper.text = string.Empty;
			}
			break;
		}
		case BallTossGameState.GAMING:
		case BallTossGameState.RESULTING:
		{
			if (m_Decoparts.m_SuccessBallPool == null)
			{
				m_CounterHelper.text = string.Empty;
				break;
			}
			int insertedCount = GetInsertedCount();
			if (m_CachedCounter != insertedCount)
			{
				m_CachedCounter = insertedCount;
				if (m_Decoparts.IsRed())
				{
					m_CounterHelper.Color = new Color32(230, 35, 35, byte.MaxValue);
				}
				if (m_Decoparts.IsWhite())
				{
					m_CounterHelper.Color = new Color32(252, 246, 206, byte.MaxValue);
				}
				m_CounterHelper.text = insertedCount.ToString();
				m_CounterHelper.GetComponent<Animation>().Play("Counter");
			}
			break;
		}
		default:
			m_CachedCounter = 0;
			m_CounterHelper.text = string.Empty;
			break;
		}
	}

	private int GetInsertedCount()
	{
		return 0;
	}
}
