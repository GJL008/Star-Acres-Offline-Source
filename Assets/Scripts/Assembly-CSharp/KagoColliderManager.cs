using UnityEngine;

public class KagoColliderManager : MonoBehaviour
{
	public static KagoColliderManager sInstance;

	public BoxCollider m_KagoCollider;

	private void Awake()
	{
		sInstance = this;
	}

	private void ColliderOn()
	{
		m_KagoCollider.enabled = true;
	}

	private void ColliderOff()
	{
		m_KagoCollider.enabled = false;
	}
}
