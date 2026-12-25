using UnityEngine;

[ExecuteInEditMode]
public class ScreenPlacement : MonoBehaviour
{
	public enum HORIZONTAL_ALIGN
	{
		NONE = 0,
		SCREEN_LEFT = 1,
		SCREEN_RIGHT = 2,
		SCREEN_CENTER = 3
	}

	public enum VERTICAL_ALIGN
	{
		NONE = 0,
		SCREEN_TOP = 1,
		SCREEN_BOTTOM = 2,
		SCREEN_CENTER = 3
	}

	public Camera m_Camera;

	public HORIZONTAL_ALIGN m_HorizontalState;

	public VERTICAL_ALIGN m_VerticalState;

	public Vector3 m_ScreenPosition;

	public bool m_UICameraFlag;

	public Vector3 m_DefaultPosition;

	private Vector2 m_ScreenSize;

	private Vector3 m_ViewportPosition;

	private Vector3 m_WorldPosition;

	[SerializeField]
	private bool enabledZ = true;

	[SerializeField]
	private bool updateAlways;

	protected void Awake()
	{
		Reposition();
	}

	public void Reposition()
	{
		float x = 0f;
		float y = 0f;
		switch (m_HorizontalState)
		{
		case HORIZONTAL_ALIGN.SCREEN_RIGHT:
			x = 1f;
			break;
		case HORIZONTAL_ALIGN.SCREEN_CENTER:
			x = 0.5f;
			break;
		case HORIZONTAL_ALIGN.SCREEN_LEFT:
			x = 0f;
			break;
		}
		switch (m_VerticalState)
		{
		case VERTICAL_ALIGN.SCREEN_TOP:
			y = 1f;
			break;
		case VERTICAL_ALIGN.SCREEN_CENTER:
			y = 0.5f;
			break;
		case VERTICAL_ALIGN.SCREEN_BOTTOM:
			y = 0f;
			break;
		}
		if (m_Camera == null)
		{
			if (!m_UICameraFlag)
			{
				return;
			}
			m_Camera = GameObject.Find("UICamera").GetComponent<Camera>();
			if (m_Camera == null)
			{
				return;
			}
		}
		m_ViewportPosition = new Vector3(x, y, 0f);
		m_WorldPosition = m_Camera.ViewportToWorldPoint(m_ViewportPosition);
		if (enabledZ)
		{
			m_DefaultPosition = new Vector3(m_WorldPosition.x + m_ScreenPosition.x, m_WorldPosition.y + m_ScreenPosition.y, m_ScreenPosition.z - 500f);
		}
		else
		{
			m_DefaultPosition = new Vector3(m_WorldPosition.x + m_ScreenPosition.x, m_WorldPosition.y + m_ScreenPosition.y, base.transform.position.z);
		}
		base.transform.position = m_DefaultPosition;
	}

	protected void Update()
	{
		if (!Application.isPlaying || updateAlways)
		{
			Reposition();
		}
	}
}
