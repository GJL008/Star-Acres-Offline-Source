using UnityEngine;

public class FishAnimationManager : MonoBehaviour
{
	public exSprite m_FishSprite;

	public bool m_IsBigAnimal;

	private float m_Timer;

	private bool m_IsTouched;

	[SerializeField]
	private float m_minSpeed;

	[SerializeField]
	private float m_maxSpeed;

	[SerializeField]
	private float m_fadeTime;

	[SerializeField]
	private float m_aliveTime;

	[SerializeField]
	private exSprite m_shadow;

	[SerializeField]
	private GameObject m_fish;

	private FishAnimalController m_fishController;

	private Vector3 beforePosition = Vector3.zero;

	public void Setup(FishAnimalController controller)
	{
		m_fishController = controller;
	}

	private void Awake()
	{
		m_shadow.color = new Color(1f, 1f, 1f, 0f);
		m_fish.gameObject.SetActive(false);
	}

	private void Start()
	{
		float num = Random.Range(m_minSpeed, m_maxSpeed);
		float moveLength = m_aliveTime * num;
		Vector3[] path = m_fishController.GetPath(moveLength);
		beforePosition = path[0] + path[0] - path[1];
		base.transform.position = path[0];
		iTween.MoveTo(base.gameObject, iTween.Hash("path", path, "speed", num, "easetype", iTween.EaseType.linear, "looptype", iTween.LoopType.loop));
	}

	private void Update()
	{
		m_Timer += Time.deltaTime;
		_SetShadow();
	}

	private void _SetShadow()
	{
		if (m_shadow.gameObject.activeSelf)
		{
			if (m_Timer < m_fadeTime)
			{
				float t = Mathf.Clamp01(m_Timer / m_fadeTime);
				m_shadow.color = Color.Lerp(new Color(1f, 1f, 1f, 0f), Color.white, t);
			}
			else if (m_Timer < m_aliveTime - m_fadeTime)
			{
				m_shadow.color = Color.white;
			}
			else
			{
				float num = m_aliveTime - m_fadeTime;
				float t2 = Mathf.Clamp01((m_Timer - num) / m_fadeTime);
				m_shadow.color = Color.Lerp(Color.white, new Color(1f, 1f, 1f, 0f), t2);
			}
			Vector3 vector = base.transform.position - beforePosition;
			base.transform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(vector.y, vector.x) * 57.29578f - 90f);
			beforePosition = base.transform.position;
			if (m_Timer > m_aliveTime && !m_IsTouched)
			{
				Object.Destroy(base.gameObject);
			}
		}
	}

	public void TouchAnimal()
	{
	}
}
