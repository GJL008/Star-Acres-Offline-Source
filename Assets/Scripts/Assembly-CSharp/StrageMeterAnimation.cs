using UnityEngine;

public class StrageMeterAnimation : MonoBehaviour
{
	private bool m_AnimationFlag;

	private float m_DeltaTime;

	private float m_MeterGoalPoint;

	private static readonly float m_MaxMeterPoint = 420f;

	private float m_Rate = 1f;

	private float m_AddTimer = 0.015f;

	public exSprite m_Sprite;

	private void Start()
	{
	}

	private void Update()
	{
		if (m_AnimationFlag)
		{
			Animate();
		}
	}

	public void SetParam(int itemCount, int maxCount)
	{
		m_MeterGoalPoint = (float)itemCount / (float)maxCount * m_MaxMeterPoint;
		m_AnimationFlag = true;
	}

	private void Animate()
	{
		if (m_DeltaTime > 0.6f)
		{
			m_Rate = 0.97f;
		}
		m_AddTimer *= m_Rate;
		m_DeltaTime += m_AddTimer;
		m_Sprite.offset = Vector2.Lerp(Vector2.zero, new Vector2(m_MeterGoalPoint, 0f), m_DeltaTime);
		if (m_DeltaTime > 1f)
		{
			m_Rate = 1f;
			m_DeltaTime = 0f;
			m_AddTimer = 0.015f;
			m_AnimationFlag = false;
		}
	}
}
