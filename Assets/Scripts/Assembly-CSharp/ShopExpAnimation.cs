using System;
using UnityEngine;

public class ShopExpAnimation : MonoBehaviour
{
	private float m_DeltaTime;

	public float m_AddTime;

	public float m_AddTimeLimit;

	private Vector3 m_FirstPos;

	private Vector3 m_GoalPos;

	private bool m_DisableFlag;

	private float m_RandomY;

	public float m_Speed;

	private Action m_AfterAct;

	private bool m_WaitAnimationFlag;

	private void Start()
	{
		m_FirstPos = base.transform.localPosition;
		m_RandomY = UnityEngine.Random.Range(-0.1f, 0.1f);
		m_GoalPos = new Vector3(0f, 5f + m_RandomY, 0f);
	}

	private void Update()
	{
		Animate();
	}

	public void Animate()
	{
		if (m_DeltaTime > 0.1f)
		{
			m_AddTime *= 1.3f;
		}
		if (m_AddTime > m_AddTimeLimit)
		{
			m_AddTime = m_AddTimeLimit;
		}
		m_DeltaTime += Time.deltaTime * m_Speed + m_AddTime;
		base.transform.localPosition = Vector3.Slerp(m_FirstPos, m_GoalPos, m_DeltaTime);
		if (m_DeltaTime > 1f && !m_DisableFlag)
		{
			m_DisableFlag = true;
			foreach (Transform item in base.transform)
			{
				LegacyParticleEmitter component = item.GetComponent<LegacyParticleEmitter>();
				if (component != null)
				{
					component.emit = false;
				}
			}
			if (m_AfterAct != null)
			{
				m_AfterAct();
			}
			EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.ShopExperience);
		}
		else if (m_DeltaTime > 5f)
		{
			m_DeltaTime = 0f;
			DestroyThis();
		}
	}

	private void DestroyThis()
	{
		UnityEngine.Object.Destroy(base.gameObject);
	}

	public void SetCallback(Action afterAct)
	{
		m_AfterAct = afterAct;
	}
}
