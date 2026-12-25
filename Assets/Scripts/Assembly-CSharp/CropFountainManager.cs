using UnityEngine;

public class CropFountainManager : MonoBehaviour
{
	private float m_DeltaTime;

	private float m_AddTime = 0.1f;

	public LegacyParticleEmitter m_Emitter;

	private bool m_FountainAnimFlag;

	public GameObject[] m_StarList;

	public ItemList m_GrowItem;

	private bool[] m_StarAnimatedFlag = new bool[5];

	public int m_RandomStarCount;

	private void Start()
	{
	}

	private void Update()
	{
		if (!m_FountainAnimFlag)
		{
			Animate();
		}
		else
		{
			AfterAnimTimer();
		}
	}

	public void Animate()
	{
		m_Emitter.emit = true;
		m_DeltaTime += m_AddTime;
		if (m_DeltaTime > 1f)
		{
			GetComponent<LegacyParticleAnimator>().force = new Vector3(0f, -30f, 0f);
			m_RandomStarCount = 5;
			m_FountainAnimFlag = true;
			m_StarAnimatedFlag = new bool[5];
			m_DeltaTime = 0f;
		}
	}

	public void AfterAnimTimer()
	{
		m_DeltaTime += m_AddTime;
		if (m_DeltaTime > 0.5f && !m_StarAnimatedFlag[0])
		{
			m_StarAnimatedFlag[0] = true;
			m_StarList[0].SetActive(true);
			m_StarList[0].GetComponent<ExperienceStar>().m_GrowItem = m_GrowItem;
		}
		if (m_DeltaTime > 1f && !m_StarAnimatedFlag[1])
		{
			m_StarAnimatedFlag[1] = true;
			m_StarList[1].SetActive(true);
			m_StarList[1].GetComponent<ExperienceStar>().m_GrowItem = m_GrowItem;
		}
		if (m_DeltaTime > 1.5f && !m_StarAnimatedFlag[2])
		{
			m_StarAnimatedFlag[2] = true;
			m_StarList[2].SetActive(true);
			m_StarList[2].GetComponent<ExperienceStar>().m_GrowItem = m_GrowItem;
		}
		if (m_DeltaTime > 2f && !m_StarAnimatedFlag[3])
		{
			if (m_RandomStarCount > 3)
			{
				m_StarAnimatedFlag[3] = true;
				m_StarList[3].SetActive(true);
				m_StarList[3].GetComponent<ExperienceStar>().m_GrowItem = m_GrowItem;
			}
			else
			{
				m_Emitter.emit = false;
			}
		}
		if (m_DeltaTime > 2.5f && !m_StarAnimatedFlag[4])
		{
			if (m_RandomStarCount > 4)
			{
				m_StarAnimatedFlag[4] = true;
				m_StarList[4].SetActive(true);
				m_StarList[4].GetComponent<ExperienceStar>().m_GrowItem = m_GrowItem;
			}
			else
			{
				m_Emitter.emit = false;
			}
		}
		if (m_DeltaTime > 3f)
		{
			m_Emitter.emit = false;
		}
		if (m_DeltaTime > 8f)
		{
			GetComponent<LegacyParticleAnimator>().force = Vector3.zero;
			m_DeltaTime = 0f;
			m_FountainAnimFlag = false;
			base.gameObject.SetActive(false);
		}
	}
}
