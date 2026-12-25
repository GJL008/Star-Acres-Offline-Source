using UnityEngine;

public class ShakeFontAnimation : MonoBehaviour
{
	private int m_AddNumberCounter;

	private Vector2 m_FontDefScale;

	private Vector2 m_FontDefOffset;

	private Color m_FontDefColor;

	private bool m_AnimateFlag;

	private bool m_ShakeVectorSwitcher;

	private float m_AnimationDeltaTime;

	private float m_DisableTimer;

	private bool m_DisableWaitFlag;

	private void Start()
	{
		base.gameObject.SetActive(false);
	}

	private void Update()
	{
		if (m_AnimateFlag)
		{
			Animate();
		}
		else if (m_DisableWaitFlag)
		{
			DisableWait();
		}
	}

	private void Animate()
	{
		m_AnimationDeltaTime += (m_ShakeVectorSwitcher ? (-0.5f) : 0.5f);
		if (!m_ShakeVectorSwitcher && m_AnimationDeltaTime >= 1f)
		{
			m_ShakeVectorSwitcher = true;
		}
		else if (m_ShakeVectorSwitcher && m_AnimationDeltaTime <= 0f)
		{
			m_ShakeVectorSwitcher = false;
			m_AnimationDeltaTime = 0f;
			m_DisableWaitFlag = true;
			m_AnimateFlag = false;
		}
	}

	private void DisableWait()
	{
		m_DisableTimer += 0.05f;
		if (m_DisableTimer >= 3f)
		{
			m_DisableTimer = 0f;
			m_AddNumberCounter = 0;
			m_DisableWaitFlag = false;
			base.gameObject.SetActive(false);
		}
		else if (!(m_DisableTimer >= 2f))
		{
		}
	}

	public void StartShakeAnimation(int count)
	{
		base.gameObject.SetActive(true);
		m_DisableTimer = 0f;
		m_AddNumberCounter += count;
		m_AnimateFlag = true;
	}
}
