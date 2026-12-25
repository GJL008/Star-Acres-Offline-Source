using UnityEngine;

public class LoadingObjectController : MonoBehaviour
{
	[SerializeField]
	private Transform m_SideDiamond1;

	[SerializeField]
	private Transform m_SideDiamond4;

	[SerializeField]
	private Transform m_SideDiamond9;

	[SerializeField]
	private Transform m_SideDiamond16;

	public void EnableLoadingObject(int sideDiamond)
	{
		switch (sideDiamond)
		{
		case 1:
			m_SideDiamond1.gameObject.SetActive(true);
			break;
		case 4:
			m_SideDiamond4.gameObject.SetActive(true);
			break;
		case 9:
			m_SideDiamond9.gameObject.SetActive(true);
			break;
		case 16:
			m_SideDiamond16.gameObject.SetActive(true);
			break;
		}
	}

	public void DisableLoadingObject()
	{
		m_SideDiamond1.gameObject.SetActive(false);
		m_SideDiamond4.gameObject.SetActive(false);
		m_SideDiamond9.gameObject.SetActive(false);
		m_SideDiamond16.gameObject.SetActive(false);
	}
}
