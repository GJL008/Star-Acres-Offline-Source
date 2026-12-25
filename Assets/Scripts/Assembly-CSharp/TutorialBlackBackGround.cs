using UnityEngine;

public class TutorialBlackBackGround : MonoBehaviour
{
	public exSprite m_BackGround;

	private Color m_NowBgColor;

	private float m_SpeedRate = 2f;

	private bool m_IsDark;

	private bool m_OpenFlag;

	private bool m_CloseFlag;

	private float m_AlphaTimer;

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void Update()
	{
		if (m_OpenFlag)
		{
			OpenAnimate();
		}
		else if (m_CloseFlag)
		{
			CloseAnimate();
		}
	}

	public void SetOpenAnima()
	{
		m_OpenFlag = true;
		m_CloseFlag = false;
		m_NowBgColor = m_BackGround.color;
		base.gameObject.SetActive(true);
	}

	public void SetCloseAnima()
	{
		m_OpenFlag = false;
		m_CloseFlag = true;
		m_NowBgColor = m_BackGround.color;
	}

	private void OpenAnimate()
	{
		m_AlphaTimer += Time.deltaTime * m_SpeedRate;
		Color nowBgColor = m_NowBgColor;
		Color b = new Color(1f, 1f, 1f, 0.8f);
		m_BackGround.color = Color.Lerp(nowBgColor, b, m_AlphaTimer);
		if (m_AlphaTimer >= 1f)
		{
			m_OpenFlag = false;
			m_AlphaTimer = 0f;
		}
	}

	private void CloseAnimate()
	{
		m_AlphaTimer += Time.deltaTime * m_SpeedRate;
		Color nowBgColor = m_NowBgColor;
		Color b = new Color(0f, 0f, 0f, 0f);
		m_BackGround.color = Color.Lerp(nowBgColor, b, m_AlphaTimer);
		if (m_AlphaTimer >= 1f)
		{
			m_CloseFlag = false;
			m_AlphaTimer = 0f;
			base.gameObject.SetActive(false);
		}
	}
}
