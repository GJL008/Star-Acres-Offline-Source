using UnityEngine;

public class BalloonWagon : DecopartsManager
{
	public Animation[] ObjectAnimations = new Animation[7];

	[SerializeField]
	private float m_MaxSwing = 20f;

	[SerializeField]
	private float m_MinSwing = 10f;

	[SerializeField]
	private float m_SwingSpeed = 1f;

	private float[] m_SwingList = new float[7];

	private float[] m_DeltaTimeList = new float[7];

	private float[] m_SumDeltaTimeList = new float[7];

	private bool[] m_RFlag = new bool[7];

	private int[] m_TurnCount = new int[7];

	private void Start()
	{
		for (int i = 0; i < m_SwingList.Length; i++)
		{
			m_SwingList[i] = Random.Range(m_MinSwing, m_MaxSwing);
			m_RFlag[i] = Random.Range(0, 100) > 50;
		}
	}

	private new void Update()
	{
		for (int i = 0; i < m_DeltaTimeList.Length; i++)
		{
			m_DeltaTimeList[i] = Time.deltaTime / m_SwingSpeed;
			m_SumDeltaTimeList[i] += Time.deltaTime / m_SwingSpeed;
		}
		DefaultAction();
	}

	public override void TapAction()
	{
		for (int i = 0; i < ObjectAnimations.Length; i++)
		{
			ObjectAnimations[i].Play("BalloonWagonAnimationTap");
		}
	}

	public void DefaultAction()
	{
		for (int i = 0; i < ObjectAnimations.Length; i++)
		{
			float z = ObjectAnimations[i].transform.localEulerAngles.z;
			float num = ((!m_RFlag[i]) ? (0f - m_DeltaTimeList[i]) : m_DeltaTimeList[i]);
			ObjectAnimations[i].transform.localEulerAngles = new Vector3(0f, 0f, z + num);
			if (m_SumDeltaTimeList[i] > m_SwingList[i])
			{
				m_SumDeltaTimeList[i] = 0f;
				m_RFlag[i] = !m_RFlag[i];
				m_TurnCount[i]++;
				if (m_TurnCount[i] == 2)
				{
					m_TurnCount[i] = 0;
					m_SwingList[i] = Random.Range(m_MinSwing, m_MaxSwing);
				}
			}
		}
	}
}
