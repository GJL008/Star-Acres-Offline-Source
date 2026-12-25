using UnityEngine;

public class UIGetRubyAnimation : MonoBehaviour
{
	private float m_DeltaTime;

	private float m_AddTime = 0.001f;

	private float m_AddTimeLimit;

	private Vector3 m_UICoinFirstPos;

	private Vector3 m_UICoinGoalPos;

	private bool m_DisableFlag;

	private float m_RandomX;

	private float m_RandomSpeed;

	public int m_AddRubyCount;

	private void Start()
	{
		m_UICoinFirstPos = base.transform.localPosition;
		m_RandomX = Random.Range(-0.8f, 0f);
		m_UICoinGoalPos = new Vector3(m_RandomX, -2f, 0f);
		m_RandomSpeed = Random.Range(0.01f, 0.03f);
		m_AddTimeLimit = 0.02f;
		switch (m_AddRubyCount)
		{
		case 100:
			GetComponent<exSprite>().scale = new Vector2(1.5f, 1.5f);
			break;
		case 10:
			GetComponent<exSprite>().scale = new Vector2(1f, 1f);
			break;
		default:
			GetComponent<exSprite>().scale = new Vector2(1f, 1f);
			break;
		}
	}

	private void Update()
	{
		CoinAnimation();
	}

	public void CoinAnimation()
	{
		if (m_DeltaTime > 0.1f)
		{
			m_AddTime *= 1.3f;
		}
		if (m_AddTime > m_AddTimeLimit)
		{
			m_AddTime = m_AddTimeLimit;
		}
		m_DeltaTime += Time.deltaTime * 1.2f + m_AddTime;
		base.transform.localPosition = Vector3.Slerp(m_UICoinFirstPos, m_UICoinGoalPos, m_DeltaTime);
		if (m_DeltaTime > 1f && !m_DisableFlag)
		{
			m_DisableFlag = true;
			GetComponent<exSprite>().color = Color.clear;
			Transform transform = UIController.sInstance.m_RubyIcon.transform;
			transform.GetComponent<Animation>().Play("CoinShake");
		}
		else if (m_DeltaTime > 2f)
		{
			m_DeltaTime = 0f;
			DestroyThis();
		}
	}

	private void DestroyThis()
	{
		Object.Destroy(base.gameObject);
	}
}
