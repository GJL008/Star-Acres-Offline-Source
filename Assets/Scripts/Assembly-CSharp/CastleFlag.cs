using UnityEngine;

public class CastleFlag : MonoBehaviour
{
	[SerializeField]
	private float m_Min_Y_Rotation = 10f;

	[SerializeField]
	private float m_Max_Y_Rotation = 40f;

	[SerializeField]
	private float m_Fast_Leach_Rotation_Time = 0.4f;

	[SerializeField]
	private float m_Slow_Leach_Rotation_Time = 0.6f;

	[SerializeField]
	private float m_Min_Interval_Time = 1f;

	[SerializeField]
	private float m_Max_Interval_Time = 2f;

	private float m_TotalTime;

	private float m_LimitTime;

	private float m_CenterTime;

	private float m_ToYRotation;

	private void Update()
	{
		if (m_TotalTime == 0f)
		{
			m_LimitTime = Random.Range(m_Min_Interval_Time, m_Max_Interval_Time);
			m_CenterTime = m_LimitTime * Random.Range(m_Fast_Leach_Rotation_Time, m_Slow_Leach_Rotation_Time);
			m_ToYRotation = Random.Range(m_Min_Y_Rotation, m_Max_Y_Rotation);
		}
		m_TotalTime += Time.deltaTime;
		if (m_LimitTime < m_TotalTime)
		{
			m_TotalTime = 0f;
			base.transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
		}
		else if (m_CenterTime < m_TotalTime)
		{
			base.transform.localRotation = Quaternion.Euler(0f, Mathf.Lerp(m_ToYRotation, 0f, (m_TotalTime - m_CenterTime) / (m_LimitTime - m_CenterTime)), 0f);
		}
		else
		{
			base.transform.localRotation = Quaternion.Euler(0f, Mathf.Lerp(0f, m_ToYRotation, m_TotalTime / m_CenterTime), 0f);
		}
	}
}
