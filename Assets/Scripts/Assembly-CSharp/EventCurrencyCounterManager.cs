using UnityEngine;

public class EventCurrencyCounterManager : MonoBehaviour
{
	public enum EventId
	{
		NONE = 0,
		SNOOPYCOIN = 1,
		PEARFUNASSYI = 2,
		PKIDSCOIN = 3
	}

	public static EventCurrencyCounterManager sInstance;

	private TextMeshHelper m_CurrencyCount;

	private bool m_AnimationFlag;

	private int m_LastCurrencyCount;

	private int m_TargetCurrencyCount;

	private float m_Timer;

	private void Awake()
	{
		sInstance = this;
	}

	private void Start()
	{
		m_CurrencyCount = GetComponent<TextMeshHelper>();
	}

	private void Update()
	{
		if (m_AnimationFlag)
		{
			Animate();
		}
		if (sInstance != null && EventController.IS_SNOOPY_COIN_CAMPAIGN)
		{
			SetEventCurrencyText(EventController.GetEventCurrency(EventController.TICKET_EVENT_ID).ToString());
		}
	}

	private void Animate()
	{
		m_Timer += Time.deltaTime;
		m_CurrencyCount.SetText((m_LastCurrencyCount + (int)((float)(m_TargetCurrencyCount - m_LastCurrencyCount) * m_Timer)).ToString());
		if (m_Timer > 1f)
		{
			SetEventCurrencyText(m_TargetCurrencyCount.ToString());
			m_LastCurrencyCount = m_TargetCurrencyCount;
			m_Timer = 0f;
			m_AnimationFlag = false;
		}
	}

	public void SetEventCurrency(int id, bool isAnimate = false)
	{
		m_AnimationFlag = isAnimate;
		switch (id)
		{
		case 1:
			if (m_AnimationFlag)
			{
				m_TargetCurrencyCount = EventController.GetEventCurrency(id);
				break;
			}
			m_LastCurrencyCount = EventController.GetEventCurrency(id);
			SetEventCurrencyText(m_LastCurrencyCount.ToString());
			break;
		case 2:
			if (m_AnimationFlag)
			{
				m_TargetCurrencyCount = PlayerController.GetItemCount(ItemList.PEARFUNASSYI);
				break;
			}
			m_LastCurrencyCount = PlayerController.GetItemCount(ItemList.PEARFUNASSYI);
			SetEventCurrencyText(m_LastCurrencyCount.ToString());
			break;
		case 3:
			if (m_AnimationFlag)
			{
				m_TargetCurrencyCount = PlayerController.GetItemCount(ItemList.PKIDSCOIN);
				break;
			}
			m_LastCurrencyCount = PlayerController.GetItemCount(ItemList.PKIDSCOIN);
			SetEventCurrencyText(m_LastCurrencyCount.ToString());
			break;
		}
	}

	public void SetLastCurrencyCount(int id)
	{
		switch (id)
		{
		case 1:
			m_LastCurrencyCount = EventController.GetEventCurrency(id);
			break;
		case 2:
			m_LastCurrencyCount = PlayerController.GetItemCount(ItemList.PEARFUNASSYI);
			break;
		case 3:
			m_LastCurrencyCount = PlayerController.GetItemCount(ItemList.PKIDSCOIN);
			break;
		}
	}

	public void SetEventCurrencyText(string count)
	{
		if (m_CurrencyCount != null)
		{
			m_CurrencyCount.GetComponent<TextMesh>().characterSize = ((count.Length <= 6) ? 10 : 8);
			m_CurrencyCount.SetText(count);
		}
	}
}
