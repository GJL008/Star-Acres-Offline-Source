using System.Collections.Generic;
using UnityEngine;

public class BallTossGameTarget : MonoBehaviour
{
	[SerializeField]
	private BallTossGame m_Decoparts;

	[SerializeField]
	private List<Vector3> m_Poses;

	private Transform m_CachedTranf;

	private void Awake()
	{
		m_Poses = new List<Vector3>();
		for (int i = 0; i < base.transform.childCount; i++)
		{
			m_Poses.Add(base.transform.Find("Target" + i).localPosition);
		}
	}

	private void Update()
	{
		if (m_CachedTranf == null)
		{
			m_CachedTranf = base.transform;
		}
		if (m_Decoparts.m_SuccessBallPool == null)
		{
			m_CachedTranf.localPosition = m_Poses[0];
		}
		else if (m_Decoparts.m_SuccessBallPool.transform.childCount < m_Poses.Count)
		{
			m_CachedTranf.localPosition = m_Poses[m_Decoparts.m_SuccessBallPool.transform.childCount];
		}
		else
		{
			m_CachedTranf.localPosition = m_Poses[m_Poses.Count - 1];
		}
	}
}
