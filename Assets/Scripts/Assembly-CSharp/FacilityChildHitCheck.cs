using UnityEngine;

public class FacilityChildHitCheck : MonoBehaviour
{
	public ProcessingFacilityUI2 m_FacilityUI;

	public ItemList m_Item;

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void OnTriggerStay(Collider other)
	{
		if (other != null)
		{
			ShutterItemHitCheck component = other.GetComponent<ShutterItemHitCheck>();
			if (component != null && component.m_Item == m_Item && GetComponent<exSprite>().color != Color.white)
			{
				component.DecrementCount();
			}
		}
	}
}
