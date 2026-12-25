using UnityEngine;

public class FishAnimationAssistant : MonoBehaviour
{
	public GameObject m_StartRipple;

	public GameObject m_EndRipple;

	private Color[] m_FishColorList = new Color[6]
	{
		new Color(1f, 0.298f, 0.349f, 1f),
		new Color(0f, 0.611f, 1f, 1f),
		new Color(0.808f, 0.565f, 0.961f, 1f),
		new Color(1f, 0.537f, 0.745f, 1f),
		new Color(1f, 0.816f, 0.086f, 1f),
		new Color(1f, 0.184f, 0.078f, 1f)
	};

	private void Start()
	{
		GetComponent<exSprite>().color = m_FishColorList[Random.Range(0, m_FishColorList.Length - 1)];
	}

	private void Update()
	{
	}

	private void StartRipple()
	{
		m_StartRipple.SetActive(true);
	}

	private void EndRipple()
	{
		m_EndRipple.SetActive(true);
	}
}
