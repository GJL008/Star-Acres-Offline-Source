using UnityEngine;

public class FacilityReserveAnimation : MonoBehaviour
{
	public enum UIState
	{
		NONE = -1,
		STARTOPEN = 0,
		OPEN = 1,
		CLOSE = 2
	}

	private UIState m_UIState;

	private Vector3 m_ClosedPosition;

	private Vector3 m_OpenedPosition;

	private float m_DeltaTime;

	private void Start()
	{
		// Move the entire queue, including both rows and their hit targets.
		m_OpenedPosition = base.transform.localPosition + Vector3.up * 20f;
		m_ClosedPosition = new Vector3(m_OpenedPosition.x, m_OpenedPosition.y - 180f, m_OpenedPosition.z);
	}

	private void Update()
	{
		switch (m_UIState)
		{
		case UIState.STARTOPEN:
			OpenUIAnimation();
			break;
		case UIState.OPEN:
			break;
		case UIState.CLOSE:
			break;
		}
	}

	public void StartOpen()
	{
		m_UIState = UIState.STARTOPEN;
	}

	public void OpenUIAnimation()
	{
		m_DeltaTime += Time.deltaTime * 4f;
		base.transform.localPosition = Vector3.Lerp(m_ClosedPosition, m_OpenedPosition, m_DeltaTime);
		if (m_DeltaTime >= 1f)
		{
			m_DeltaTime = 0f;
			m_UIState = UIState.OPEN;
		}
	}

	public void Close()
	{
		m_UIState = UIState.CLOSE;
		m_DeltaTime = 0f;
		base.transform.localPosition = m_ClosedPosition;
	}
}
