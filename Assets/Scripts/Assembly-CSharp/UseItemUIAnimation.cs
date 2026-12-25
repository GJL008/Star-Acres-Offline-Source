using UnityEngine;

public class UseItemUIAnimation : MonoBehaviour
{
	private float m_DeltaTime;

	private exSprite m_Sprite;

	private Vector3 m_FirstPos = new Vector3(1f, 100f, -1f);

	private Vector3 m_LastPos = new Vector3(1f, 0f, -1f);

	private void Start()
	{
		m_Sprite = GetComponent<exSprite>();
		EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.Seeding);
	}

	private void Update()
	{
		Animate();
	}

	private void Animate()
	{
		m_DeltaTime += 0.03f;
		m_Sprite.color = Color.Lerp(Color.white, new Color(1f, 1f, 1f, 0f), m_DeltaTime);
		base.transform.localPosition = Vector3.Lerp(m_FirstPos, m_LastPos, m_DeltaTime);
		if (m_DeltaTime > 1f)
		{
			Object.Destroy(base.gameObject);
		}
	}
}
