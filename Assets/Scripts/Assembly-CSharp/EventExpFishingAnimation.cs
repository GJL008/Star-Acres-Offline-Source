using UnityEngine;

public class EventExpFishingAnimation : MonoBehaviour
{
	private float m_DeltaTime;

	private float m_AddTime = 0.001f;

	private float m_AddTimeLimit;

	private Vector3 m_UIStarFirstPos;

	private Vector3 m_UIStarGoalPos;

	private bool m_DisableFlag;

	[SerializeField]
	private float m_Speed = 0.2f;

	private Transform m_Target;

	public LegacyParticleEmitter m_Spark1;

	private void Start()
	{
		m_UIStarFirstPos = base.transform.position;
		Debug.Log("StartPos" + m_UIStarFirstPos);
		m_AddTimeLimit = 0.02f;
		if (m_Spark1 != null && PrefsAccessor.GetEasyDraw())
		{
			m_Spark1.emit = false;
		}
	}

	private void Update()
	{
		StarAnimation();
	}

	public void StarAnimation()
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
		Vector3 vector = Vector3.Slerp(m_UIStarFirstPos, m_UIStarGoalPos, m_DeltaTime);
		base.transform.position = new Vector3(vector.x, vector.y, -550f);
		if (m_DeltaTime > 1f && !m_DisableFlag)
		{
			m_DisableFlag = true;
			GetComponent<exSprite>().color = Color.clear;
			EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.ExperienceEnter);
			if (m_Target != null && !m_Target.GetComponent<Animation>().IsPlaying("FishingSignboradLoop"))
			{
				m_Target.GetComponent<Animation>().Play("FishingSignborad");
			}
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

	public void SetGoalPosition(Vector3 pos, Transform target)
	{
		m_UIStarGoalPos = pos;
		m_Target = target;
	}
}
