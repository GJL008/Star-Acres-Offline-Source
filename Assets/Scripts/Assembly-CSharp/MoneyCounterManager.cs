using UnityEngine;

public class MoneyCounterManager : MonoBehaviour
{
	public static MoneyCounterManager sInstance;

	private TextMeshHelper m_MoneyFont;

	private bool m_AnimationFlag;

	private int m_LastMoneyCount;

	private int m_TargetMoneyCount;

	private float m_Timer;

	private void Awake()
	{
		sInstance = this;
	}

	private void Start()
	{
		m_MoneyFont = GetComponent<TextMeshHelper>();
		m_LastMoneyCount = PlayerController.GetMoney();
		SetMoneyText(m_LastMoneyCount.ToString());
	}

	private void Update()
	{
		if (m_AnimationFlag)
		{
			Animate();
		}
	}

	private void Animate()
	{
		m_Timer += Time.deltaTime;
		m_MoneyFont.SetText((m_LastMoneyCount + (int)((float)(m_TargetMoneyCount - m_LastMoneyCount) * m_Timer)).ToString());
		if (m_Timer > 1f)
		{
			SetMoneyText(m_TargetMoneyCount.ToString());
			m_LastMoneyCount = m_TargetMoneyCount;
			m_Timer = 0f;
			m_AnimationFlag = false;
		}
	}

	public void SetMoney(bool isAnimate = false)
	{
		m_AnimationFlag = isAnimate;
		if (m_AnimationFlag)
		{
			m_TargetMoneyCount = PlayerController.GetDummyMoney();
			return;
		}
		m_LastMoneyCount = PlayerController.GetDummyMoney();
		SetMoneyText(m_LastMoneyCount.ToString());
	}

	private void SetMoneyText(string moneyCount)
	{
		m_MoneyFont.GetComponent<TextMesh>().characterSize = ((moneyCount.Length <= 6) ? 10 : 8);
		m_MoneyFont.SetText(moneyCount);
	}
}
