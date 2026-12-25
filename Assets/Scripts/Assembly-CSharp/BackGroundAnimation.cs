using UnityEngine;

public class BackGroundAnimation : MonoBehaviour
{
	public static BackGroundAnimation sInstance;

	[SerializeField]
	private exSpriteBorder m_BackGround;

	private float m_SpeedRate = 2f;

	private bool m_IsDark;

	private bool m_SetBgFlag;

	private float m_AlphaTimer;

	private void Awake()
	{
		if (sInstance != null)
		{
			Object.Destroy(base.gameObject);
			return;
		}
		sInstance = this;
		base.gameObject.SetActive(false);
	}

	private void Start()
	{
		GetComponent<MeshRenderer>().enabled = true;
	}

	private void Update()
	{
		if (m_SetBgFlag)
		{
			Animate();
		}
	}

	public void SetBg(bool isDark)
	{
		if (UIController.sInstance != null)
		{
			m_BackGround.renderCamera = UIController.sInstance.m_UICamera;
		}
		else
		{
			GameObject gameObject = GameObject.Find("TitleCamera");
			if (gameObject != null)
			{
				m_BackGround.renderCamera = GameObject.Find("TitleCamera").GetComponent<Camera>();
			}
		}
		m_IsDark = isDark;
		m_SetBgFlag = true;
		m_AlphaTimer = 0f;
		base.gameObject.SetActive(true);
		if (!m_IsDark)
		{
			ResetPosition();
		}
		ResetColor(m_IsDark);
	}

	public void Reposition(DialogBase manager)
	{
		m_BackGround.transform.position = new Vector3(m_BackGround.transform.position.x, m_BackGround.transform.position.y, manager.transform.position.z + 3f);
	}

	public void ClearColor()
	{
		m_BackGround.color = Color.clear;
	}

	public void ResetPosition()
	{
		base.transform.localPosition = new Vector3(0f, 0f, 440f);
	}

	private void ResetColor(bool isDark)
	{
		m_BackGround.color = new Color(0f, 0f, 0f, (!isDark) ? 0.5f : 0f);
	}

	private void Animate()
	{
		m_AlphaTimer += Time.deltaTime * m_SpeedRate;
		Color a = ((!m_IsDark) ? new Color(0f, 0f, 0f, 0.5f) : Color.clear);
		Color b = ((!m_IsDark) ? Color.clear : new Color(0f, 0f, 0f, 0.5f));
		m_BackGround.color = Color.Lerp(a, b, m_AlphaTimer);
		m_BackGround.GetComponent<BoxCollider>().enabled = m_IsDark;
		if (m_AlphaTimer >= 1f)
		{
			m_SetBgFlag = false;
			m_AlphaTimer = 0f;
			m_BackGround.gameObject.SetActive(m_IsDark);
		}
		else if (m_IsDark)
		{
			m_BackGround.gameObject.SetActive(m_IsDark);
		}
	}
}
