using UnityEngine;

public class ObjectOnOffTimer : MonoBehaviour
{
	[SerializeField]
	private GameObject[] m_TargetObject;

	[SerializeField]
	private float m_Time;

	private float m_DeltTime;

	private void Start()
	{
	}

	private void Update()
	{
		m_DeltTime += Time.deltaTime;
		if (m_DeltTime > m_Time)
		{
			TargetObjectActiveSelf();
			m_DeltTime = 0f;
		}
	}

	private void TargetObjectActiveSelf()
	{
		for (int i = 0; i < m_TargetObject.Length; i++)
		{
			if (m_TargetObject != null)
			{
				m_TargetObject[i].SetActive(!m_TargetObject[i].activeSelf);
			}
		}
	}
}
