using UnityEngine;

public class TutorialAnime_HowToGoddess : TutorialAnimeBase
{
	[SerializeField]
	private Transform hand;

	[SerializeField]
	private TextMeshHelper m_CounterHelper;

	[SerializeField]
	private TextMesh m_CounterMesh;

	private int m_TapLimitCount = 10;

	private int m_TouchCount;

	protected override void Awake()
	{
		base.Awake();
	}

	protected override void ResetAnimation()
	{
		base.ResetAnimation();
		m_TouchCount = 0;
		m_CounterHelper.gameObject.SetActive(false);
	}

	public void CountDown()
	{
		m_TouchCount++;
		m_CounterMesh.characterSize = 0.2f;
		m_CounterHelper.Color = Color.white;
		m_CounterHelper.SetText((m_TapLimitCount - m_TouchCount).ToString());
		m_CounterHelper.GetComponent<Animation>().Play("Counter");
		m_CounterHelper.gameObject.SetActive(true);
	}
}
