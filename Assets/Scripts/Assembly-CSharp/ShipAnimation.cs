using UnityEngine;

public class ShipAnimation : MonoBehaviour
{
	public exSprite m_Ship;

	private bool m_DownFlag;

	private float m_DeltaTime;

	private void Start()
	{
	}

	private void Update()
	{
		IdlingAnimation();
	}

	private void IdlingAnimation()
	{
		if (m_DeltaTime < 1f && !m_DownFlag)
		{
			m_DeltaTime += 0.01f;
		}
		else if (m_DeltaTime > 0f)
		{
			m_DownFlag = true;
			m_DeltaTime -= 0.01f;
		}
		else
		{
			m_DownFlag = false;
		}
		m_Ship.offset = Vector2.Lerp(Vector2.zero, new Vector2(0f, 0.2f), m_DeltaTime);
	}
}
