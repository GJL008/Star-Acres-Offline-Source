using System;
using UnityEngine;

public class CircleRenderer : MonoBehaviour
{
	public int segments;

	public float m_XRadius;

	public float m_YRadius;

	public float m_StartWidth;

	public float m_EndWidth;

	public float m_StartDeg;

	public float m_Angle = 360f;

	private LineRenderer line;

	public bool m_IsAnimate;

	public float m_StartScale;

	public float m_EndScale;

	public float m_AnimateTime;

	private float m_Timer;

	private void Start()
	{
		line = base.gameObject.GetComponent<LineRenderer>();
		line.SetVertexCount(segments + 1);
		line.useWorldSpace = false;
		CreatePoints();
	}

	private void Update()
	{
		SetAnimate();
		CreatePoints();
	}

	private void CreatePoints()
	{
		float z = 0f;
		float num = m_StartDeg;
		line.SetWidth(m_StartWidth, m_EndWidth);
		for (int i = 0; i < segments + 1; i++)
		{
			float x = Mathf.Sin((float)Math.PI / 180f * num) * m_XRadius;
			float y = Mathf.Cos((float)Math.PI / 180f * num) * m_YRadius;
			line.SetPosition(i, new Vector3(x, y, z));
			num += m_Angle / (float)segments;
		}
	}

	private void SetAnimate()
	{
		if (m_IsAnimate)
		{
			m_Timer += Time.deltaTime;
			if (m_Timer > m_AnimateTime)
			{
				m_Timer = 0f;
			}
			m_YRadius = (m_XRadius = Mathf.Lerp(m_StartScale, m_EndScale, (m_AnimateTime - m_Timer) / m_AnimateTime));
		}
	}

	public void SetWidth(float sWidth, float eWidth)
	{
		m_StartWidth = sWidth;
		m_EndWidth = eWidth;
	}

	public void SetRadius(float xRad, float yRad)
	{
		m_XRadius = xRad;
		m_YRadius = yRad;
	}

	public void SetAnimationParam(float sScale, float eScale, float time)
	{
		m_IsAnimate = true;
		m_StartScale = sScale;
		m_EndScale = eScale;
		m_AnimateTime = time;
	}
}
