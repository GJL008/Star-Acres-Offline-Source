using UnityEngine;

public class BackLightAnimation : MonoBehaviour
{
	private float m_DeltaTime;

	private float m_SpeedRate = 0.3f;

	private void Start()
	{
	}

	private void Update()
	{
		Animate();
	}

	private void Animate()
	{
		m_DeltaTime += Time.deltaTime * m_SpeedRate;
		base.transform.localEulerAngles = Vector3.Lerp(Vector3.zero, new Vector3(0f, 0f, 360f), m_DeltaTime);
		if (m_DeltaTime >= 1f)
		{
			m_DeltaTime = 0f;
		}
	}

	public void SetSpeedRate(float rate)
	{
		m_SpeedRate = rate;
	}
}
