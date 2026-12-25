using UnityEngine;

public class CookButtonAnimationManager : MonoBehaviour
{
	public static CookButtonAnimationManager sInstance;

	public bool m_AnimateFlag;

	public exSprite m_ButtonSprite;

	public exSprite m_CookIconSprite;

	public Transform m_ButtonText;

	private Vector2 m_ButtonDefScale;

	private Vector2 m_IconDefScale;

	private Vector3 m_ButtonTextDefScale;

	private float m_Timer;

	private float[] m_Key = new float[6] { 1f, 1.2f, 1.4f, 1.6f, 1.8f, 2f };

	private void Awake()
	{
		sInstance = this;
	}

	private void Start()
	{
		m_ButtonDefScale = m_ButtonSprite.scale;
		if (m_CookIconSprite != null)
		{
			m_IconDefScale = m_CookIconSprite.scale;
		}
		m_ButtonTextDefScale = Vector3.one;
		m_AnimateFlag = true;
	}

	private void Update()
	{
		if (m_AnimateFlag)
		{
			Animate();
		}
	}

	private void Animate()
	{
		m_Timer += Time.deltaTime;
		if (m_Timer < m_Key[0])
		{
			return;
		}
		if (m_Timer < m_Key[1])
		{
			m_ButtonSprite.scale = Vector2.Lerp(m_ButtonDefScale, m_ButtonDefScale * 1.1f, (m_Timer - m_Key[0]) / (m_Key[1] - m_Key[0]));
			if (m_CookIconSprite != null)
			{
				m_CookIconSprite.scale = Vector2.Lerp(m_IconDefScale, m_IconDefScale * 1.1f, (m_Timer - m_Key[0]) / (m_Key[1] - m_Key[0]));
			}
			if (m_ButtonText != null)
			{
				m_ButtonText.localScale = Vector3.Lerp(m_ButtonTextDefScale, new Vector3(m_ButtonTextDefScale.x * 1.1f, m_ButtonTextDefScale.y * 1.1f, 1f), (m_Timer - m_Key[0]) / (m_Key[1] - m_Key[0]));
			}
		}
		else if (m_Timer < m_Key[2])
		{
			m_ButtonSprite.scale = Vector2.Lerp(m_ButtonDefScale * 1.1f, m_ButtonDefScale, (m_Timer - m_Key[1]) / (m_Key[2] - m_Key[1]));
			if (m_CookIconSprite != null)
			{
				m_CookIconSprite.scale = Vector2.Lerp(m_IconDefScale * 1.1f, m_IconDefScale, (m_Timer - m_Key[1]) / (m_Key[2] - m_Key[1]));
			}
			if (m_ButtonText != null)
			{
				m_ButtonText.localScale = Vector3.Lerp(new Vector3(m_ButtonTextDefScale.x * 1.1f, m_ButtonTextDefScale.y * 1.1f, 1f), m_ButtonTextDefScale, (m_Timer - m_Key[1]) / (m_Key[2] - m_Key[1]));
			}
		}
		else if (m_Timer < m_Key[3])
		{
			m_ButtonSprite.scale = Vector2.Lerp(m_ButtonDefScale, m_ButtonDefScale * 1.1f, (m_Timer - m_Key[2]) / (m_Key[3] - m_Key[2]));
			if (m_CookIconSprite != null)
			{
				m_CookIconSprite.scale = Vector2.Lerp(m_IconDefScale, m_IconDefScale * 1.1f, (m_Timer - m_Key[2]) / (m_Key[3] - m_Key[2]));
			}
			if (m_ButtonText != null)
			{
				m_ButtonText.localScale = Vector3.Lerp(m_ButtonTextDefScale, new Vector3(m_ButtonTextDefScale.x * 1.1f, m_ButtonTextDefScale.y * 1.1f, 1f), (m_Timer - m_Key[2]) / (m_Key[3] - m_Key[2]));
			}
		}
		else if (m_Timer < m_Key[4])
		{
			m_ButtonSprite.scale = Vector2.Lerp(m_ButtonDefScale * 1.1f, m_ButtonDefScale, (m_Timer - m_Key[3]) / (m_Key[4] - m_Key[3]));
			if (m_CookIconSprite != null)
			{
				m_CookIconSprite.scale = Vector2.Lerp(m_IconDefScale * 1.1f, m_IconDefScale, (m_Timer - m_Key[3]) / (m_Key[4] - m_Key[3]));
			}
			if (m_ButtonText != null)
			{
				m_ButtonText.localScale = Vector3.Lerp(new Vector3(m_ButtonTextDefScale.x * 1.1f, m_ButtonTextDefScale.y * 1.1f, 1f), m_ButtonTextDefScale, (m_Timer - m_Key[3]) / (m_Key[4] - m_Key[3]));
			}
		}
		else if (!(m_Timer < m_Key[5]))
		{
			m_Timer = 0f;
		}
	}

	public void StartAnimate()
	{
		m_AnimateFlag = true;
		m_Timer = 0f;
		m_ButtonSprite.scale = m_ButtonDefScale;
		if (m_CookIconSprite != null)
		{
			m_CookIconSprite.scale = m_IconDefScale;
		}
		if (m_ButtonText != null)
		{
			m_ButtonText.localScale = m_ButtonTextDefScale;
		}
	}

	public void StopAnimate()
	{
		m_AnimateFlag = false;
		m_Timer = 0f;
		m_ButtonSprite.scale = m_ButtonDefScale;
		if (m_CookIconSprite != null)
		{
			m_CookIconSprite.scale = m_IconDefScale;
		}
		if (m_ButtonText != null)
		{
			m_ButtonText.localScale = m_ButtonTextDefScale;
		}
	}
}
