using UnityEngine;

public class StrageIconAnimation : MonoBehaviour
{
	public exSprite m_Sprite;

	public GameObject m_Batsu;

	private bool m_IsShake;

	private float m_DeltaTime;

	private bool m_ReturnFlag;

	private void Start()
	{
	}

	private void Update()
	{
		if (m_IsShake)
		{
			ShakeAnimation();
		}
	}

	public void StartShake()
	{
		if (!m_IsShake)
		{
			m_IsShake = true;
		}
	}

	private void ShakeAnimation()
	{
		m_DeltaTime += ((!m_ReturnFlag) ? 0.5f : (-0.5f));
		m_Sprite.scale = Vector2.Lerp(new Vector2(1.2f, 1.2f), new Vector2(2f, 2f), m_DeltaTime);
		if (m_DeltaTime >= 1f && !m_ReturnFlag)
		{
			m_ReturnFlag = true;
		}
		else if (m_ReturnFlag && m_DeltaTime <= 0f)
		{
			m_DeltaTime = 0f;
			m_ReturnFlag = false;
			m_IsShake = false;
		}
	}

	public void SetIconType(float rate)
	{
		if (rate >= 1f)
		{
			m_Batsu.SetActive(true);
		}
		else
		{
			m_Batsu.SetActive(false);
		}
	}
}
