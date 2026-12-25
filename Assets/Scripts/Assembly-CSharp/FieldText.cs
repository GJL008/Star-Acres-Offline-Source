using UnityEngine;

public class FieldText : MonoBehaviour
{
	public enum IconType
	{
		LOCK = 1,
		COIN = 2,
		RUBY = 3
	}

	[SerializeField]
	private TextMeshHelper m_Text;

	[SerializeField]
	private exSprite m_LockIcon;

	[SerializeField]
	private exSprite m_CoinIcon;

	[SerializeField]
	private exSprite m_RubyIcon;

	[SerializeField]
	private Vector3 m_Offset = new Vector3(0f, 1f, 0f);

	private float m_DeltaTime;

	private Vector3 m_FirstPos = new Vector3(0f, 0f, -40f);

	private Vector3 m_LastPos = new Vector3(0f, 3f, -40f);

	private IconType m_IconType;

	private void Start()
	{
		if (m_IconType == IconType.LOCK)
		{
			EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.Seeding);
		}
	}

	private void Update()
	{
		Animate();
	}

	public void SetParam(string text, Color color, IconType iconType, Vector3 pos)
	{
		SetParam(text, color, (int)iconType, pos);
	}

	public void SetParam(string text, Color color, int iconType, Vector3 pos)
	{
		m_Text.Color = color;
		m_Text.SetText(text);
		m_LockIcon.gameObject.SetActive(iconType == 1);
		m_CoinIcon.gameObject.SetActive(iconType == 2);
		m_RubyIcon.gameObject.SetActive(iconType == 3);
		m_IconType = (IconType)iconType;
		m_FirstPos = pos + new Vector3(0f, 0f, -100f);
		m_LastPos = new Vector3(m_FirstPos.x, m_FirstPos.y + 3f * base.transform.localScale.x, m_FirstPos.z);
		if (m_IconType == IconType.COIN || m_IconType == IconType.RUBY)
		{
			m_FirstPos += m_Offset;
			m_LastPos += m_Offset;
		}
		base.transform.position = m_FirstPos;
	}

	private void Animate()
	{
		m_DeltaTime += Time.deltaTime / 3f;
		base.transform.position = Vector3.Lerp(m_FirstPos, m_LastPos, m_DeltaTime);
		if (m_DeltaTime > 0.7f)
		{
			float num = 1f - (m_DeltaTime - 0.7f) / 0.2f;
			m_Text.SetAlpha(num);
			m_LockIcon.color = new Color(1f, 1f, 1f, num);
			m_CoinIcon.color = new Color(1f, 1f, 1f, num);
			m_RubyIcon.color = new Color(1f, 1f, 1f, num);
		}
		if (m_DeltaTime > 1f)
		{
			Object.Destroy(base.gameObject);
		}
	}
}
