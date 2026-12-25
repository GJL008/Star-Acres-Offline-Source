using UnityEngine;

public class HarvestStarManager : MonoBehaviour
{
	private float m_CheckAnimationTime;

	private float m_LastAnimatedTime;

	private float m_StarAnimationTime;

	private LegacyParticleEmitter m_StarEmitter;

	public float m_ParticleRate = 0.5f;

	private void Start()
	{
		m_StarEmitter = GetComponent<LegacyParticleEmitter>();
	}

	private void Update()
	{
		if (!m_StarEmitter.emit)
		{
			Animate();
		}
		else
		{
			EmitterTimer();
		}
	}

	public void Animate()
	{
		if (PrefsAccessor.GetEasyDraw())
		{
			return;
		}
		m_CheckAnimationTime += Time.deltaTime;
		if ((int)m_CheckAnimationTime % 2 == 0 && m_LastAnimatedTime != (float)(int)m_CheckAnimationTime)
		{
			m_LastAnimatedTime = (int)m_CheckAnimationTime;
			float value = Random.value;
			if (value < m_ParticleRate)
			{
				m_StarEmitter.emit = true;
			}
		}
	}

	public void EmitterTimer()
	{
		if (!PrefsAccessor.GetEasyDraw())
		{
			m_StarAnimationTime += Time.deltaTime;
			if (m_StarAnimationTime >= 3f)
			{
				m_StarAnimationTime = 0f;
				m_StarEmitter.emit = false;
			}
		}
		else if (m_StarEmitter.emit)
		{
			m_StarAnimationTime = 0f;
			m_StarEmitter.emit = false;
		}
	}
}
