using UnityEngine;

public class DecoMultiTouch : MonoBehaviour
{
	private Vector3 m_TouchPosition;

	private ObjectManager m_ObjectManager;

	private void Awake()
	{
		if (m_ObjectManager == null)
		{
			m_ObjectManager = base.transform.GetComponent<ObjectManager>();
		}
	}

	public void SetTouchPosition(Vector3 touchPosition)
	{
		Debug.Log("@@@ Point " + touchPosition);
		Debug.Log("@@@ Trans " + base.transform.localPosition);
		m_TouchPosition = touchPosition;
	}

	public bool IsTouchLeft()
	{
		if (m_ObjectManager.TurnFlag)
		{
			if (base.transform.localPosition.x < m_TouchPosition.x)
			{
				Debug.Log("@@@ Left Object. " + m_ObjectManager.TurnFlag);
				return true;
			}
			Debug.Log("@@@ Right Object. " + m_ObjectManager.TurnFlag);
			return false;
		}
		if (m_TouchPosition.x < base.transform.localPosition.x)
		{
			Debug.Log("@@@ Left Object. " + m_ObjectManager.TurnFlag);
			return true;
		}
		Debug.Log("@@@ Right Object. " + m_ObjectManager.TurnFlag);
		return false;
	}
}
