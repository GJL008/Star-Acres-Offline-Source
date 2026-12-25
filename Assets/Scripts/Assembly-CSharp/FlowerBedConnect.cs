using UnityEngine;

public class FlowerBedConnect : MonoBehaviour
{
	[SerializeField]
	private Transform m_LongRU;

	[SerializeField]
	private Transform m_LongLU;

	[SerializeField]
	private Transform m_LongRD;

	[SerializeField]
	private Transform m_LongLD;

	[SerializeField]
	private Transform m_ShortU;

	[SerializeField]
	private Transform m_ShortR;

	[SerializeField]
	private Transform m_ShortD;

	[SerializeField]
	private Transform m_ShortL;

	private ObjectManager m_ObjectManager;

	private DIRECTION m_CachedDirection;

	private void Awake()
	{
		m_ObjectManager = GetComponent<ObjectManager>();
	}

	private void Update()
	{
		if (m_ObjectManager.IsFixed())
		{
			DIRECTION sameMapIdForDecoparts = MapController.GetSameMapIdForDecoparts(m_ObjectManager.m_MapId, m_ObjectManager.m_ObjectType);
			switch (sameMapIdForDecoparts)
			{
			case DIRECTION.NONE:
				AllEnable();
				break;
			case DIRECTION.LEFT_UP:
				m_LongLU.gameObject.SetActive(false);
				m_LongLD.gameObject.SetActive(true);
				m_LongRU.gameObject.SetActive(true);
				m_LongRD.gameObject.SetActive(true);
				m_ShortU.gameObject.SetActive(true);
				m_ShortR.gameObject.SetActive(true);
				m_ShortD.gameObject.SetActive(true);
				m_ShortL.gameObject.SetActive(true);
				break;
			case DIRECTION.LEFT_DOWN:
				m_LongLU.gameObject.SetActive(true);
				m_LongLD.gameObject.SetActive(false);
				m_LongRU.gameObject.SetActive(true);
				m_LongRD.gameObject.SetActive(true);
				m_ShortU.gameObject.SetActive(true);
				m_ShortR.gameObject.SetActive(true);
				m_ShortD.gameObject.SetActive(true);
				m_ShortL.gameObject.SetActive(true);
				break;
			case DIRECTION.RIGHT_UP:
				m_LongLU.gameObject.SetActive(true);
				m_LongLD.gameObject.SetActive(true);
				m_LongRU.gameObject.SetActive(false);
				m_LongRD.gameObject.SetActive(true);
				m_ShortU.gameObject.SetActive(true);
				m_ShortR.gameObject.SetActive(true);
				m_ShortD.gameObject.SetActive(true);
				m_ShortL.gameObject.SetActive(true);
				break;
			case DIRECTION.RIGHT_DOWN:
				m_LongLU.gameObject.SetActive(true);
				m_LongLD.gameObject.SetActive(true);
				m_LongRU.gameObject.SetActive(true);
				m_LongRD.gameObject.SetActive(false);
				m_ShortU.gameObject.SetActive(true);
				m_ShortR.gameObject.SetActive(true);
				m_ShortD.gameObject.SetActive(true);
				m_ShortL.gameObject.SetActive(true);
				break;
			case DIRECTION.LEFT_ALL:
				m_LongLU.gameObject.SetActive(false);
				m_LongLD.gameObject.SetActive(false);
				m_LongRU.gameObject.SetActive(true);
				m_LongRD.gameObject.SetActive(true);
				m_ShortU.gameObject.SetActive(true);
				m_ShortR.gameObject.SetActive(true);
				m_ShortD.gameObject.SetActive(true);
				m_ShortL.gameObject.SetActive(false);
				break;
			case DIRECTION.UP_ALL:
				m_LongLU.gameObject.SetActive(false);
				m_LongLD.gameObject.SetActive(true);
				m_LongRU.gameObject.SetActive(false);
				m_LongRD.gameObject.SetActive(true);
				m_ShortU.gameObject.SetActive(false);
				m_ShortR.gameObject.SetActive(true);
				m_ShortD.gameObject.SetActive(true);
				m_ShortL.gameObject.SetActive(true);
				break;
			case DIRECTION.LEFT_UP_SYM:
				m_LongLU.gameObject.SetActive(false);
				m_LongLD.gameObject.SetActive(true);
				m_LongRU.gameObject.SetActive(false);
				m_LongRD.gameObject.SetActive(true);
				m_ShortU.gameObject.SetActive(true);
				m_ShortR.gameObject.SetActive(true);
				m_ShortD.gameObject.SetActive(true);
				m_ShortL.gameObject.SetActive(true);
				break;
			case DIRECTION.RIGHT_UP_SYM:
				m_LongLU.gameObject.SetActive(true);
				m_LongLD.gameObject.SetActive(false);
				m_LongRU.gameObject.SetActive(false);
				m_LongRD.gameObject.SetActive(true);
				m_ShortU.gameObject.SetActive(true);
				m_ShortR.gameObject.SetActive(true);
				m_ShortD.gameObject.SetActive(true);
				m_ShortL.gameObject.SetActive(true);
				break;
			case DIRECTION.DOWN_ALL:
				m_LongLU.gameObject.SetActive(true);
				m_LongLD.gameObject.SetActive(false);
				m_LongRU.gameObject.SetActive(true);
				m_LongRD.gameObject.SetActive(false);
				m_ShortU.gameObject.SetActive(true);
				m_ShortR.gameObject.SetActive(true);
				m_ShortD.gameObject.SetActive(false);
				m_ShortL.gameObject.SetActive(true);
				break;
			case DIRECTION.RIGHT_ALL:
				m_LongLU.gameObject.SetActive(true);
				m_LongLD.gameObject.SetActive(true);
				m_LongRU.gameObject.SetActive(false);
				m_LongRD.gameObject.SetActive(false);
				m_ShortU.gameObject.SetActive(true);
				m_ShortR.gameObject.SetActive(false);
				m_ShortD.gameObject.SetActive(true);
				m_ShortL.gameObject.SetActive(true);
				break;
			case DIRECTION.NON_LEFT_UP:
				m_LongLU.gameObject.SetActive(true);
				m_LongLD.gameObject.SetActive(false);
				m_LongRU.gameObject.SetActive(false);
				m_LongRD.gameObject.SetActive(false);
				m_ShortU.gameObject.SetActive(true);
				m_ShortR.gameObject.SetActive(false);
				m_ShortD.gameObject.SetActive(false);
				m_ShortL.gameObject.SetActive(true);
				break;
			case DIRECTION.NON_LEFT_DOWN:
				m_LongLU.gameObject.SetActive(false);
				m_LongLD.gameObject.SetActive(true);
				m_LongRU.gameObject.SetActive(false);
				m_LongRD.gameObject.SetActive(false);
				m_ShortU.gameObject.SetActive(false);
				m_ShortR.gameObject.SetActive(false);
				m_ShortD.gameObject.SetActive(true);
				m_ShortL.gameObject.SetActive(true);
				break;
			case DIRECTION.NON_RIGH_UP:
				m_LongLU.gameObject.SetActive(false);
				m_LongLD.gameObject.SetActive(false);
				m_LongRU.gameObject.SetActive(true);
				m_LongRD.gameObject.SetActive(false);
				m_ShortU.gameObject.SetActive(true);
				m_ShortR.gameObject.SetActive(true);
				m_ShortD.gameObject.SetActive(false);
				m_ShortL.gameObject.SetActive(false);
				break;
			case DIRECTION.NON_RIGH_DOWN:
				m_LongLU.gameObject.SetActive(false);
				m_LongLD.gameObject.SetActive(false);
				m_LongRU.gameObject.SetActive(false);
				m_LongRD.gameObject.SetActive(true);
				m_ShortU.gameObject.SetActive(false);
				m_ShortR.gameObject.SetActive(true);
				m_ShortD.gameObject.SetActive(true);
				m_ShortL.gameObject.SetActive(false);
				break;
			case DIRECTION.ALL:
				AllDisable();
				break;
			}
			m_CachedDirection = sameMapIdForDecoparts;
		}
		else
		{
			AllEnable();
			m_CachedDirection = DIRECTION.NONE;
		}
	}

	private void AllEnable()
	{
		m_LongLU.gameObject.SetActive(true);
		m_LongLD.gameObject.SetActive(true);
		m_LongRU.gameObject.SetActive(true);
		m_LongRD.gameObject.SetActive(true);
		m_ShortU.gameObject.SetActive(true);
		m_ShortR.gameObject.SetActive(true);
		m_ShortD.gameObject.SetActive(true);
		m_ShortL.gameObject.SetActive(true);
	}

	private void AllDisable()
	{
		m_LongLU.gameObject.SetActive(false);
		m_LongLD.gameObject.SetActive(false);
		m_LongRU.gameObject.SetActive(false);
		m_LongRD.gameObject.SetActive(false);
		m_ShortU.gameObject.SetActive(false);
		m_ShortR.gameObject.SetActive(false);
		m_ShortD.gameObject.SetActive(false);
		m_ShortL.gameObject.SetActive(false);
	}
}
