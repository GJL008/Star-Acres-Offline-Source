using UnityEngine;

public class FlowerBedConnectFence2 : MonoBehaviour
{
	[SerializeField]
	private Transform m_RU;

	[SerializeField]
	private Transform m_LU;

	[SerializeField]
	private Transform m_RD;

	[SerializeField]
	private Transform m_LD;

	[SerializeField]
	private Transform m_SoilRD;

	[SerializeField]
	private Transform m_SoilLD;

	[SerializeField]
	private Transform m_SoilCenter;

	[SerializeField]
	private Transform m_SoilRU;

	[SerializeField]
	private Transform m_SoilLU;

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
				m_SoilLD.gameObject.SetActive(false);
				m_SoilRD.gameObject.SetActive(false);
				m_SoilRU.gameObject.SetActive(true);
				m_SoilLU.gameObject.SetActive(true);
				m_SoilCenter.gameObject.SetActive(false);
				break;
			case DIRECTION.LEFT_UP:
				m_LU.gameObject.SetActive(false);
				m_LD.gameObject.SetActive(true);
				m_RU.gameObject.SetActive(true);
				m_RD.gameObject.SetActive(true);
				m_SoilRU.gameObject.SetActive(false);
				m_SoilLU.gameObject.SetActive(true);
				m_SoilLD.gameObject.SetActive(false);
				m_SoilRD.gameObject.SetActive(false);
				m_SoilCenter.gameObject.SetActive(false);
				break;
			case DIRECTION.LEFT_DOWN:
				m_LU.gameObject.SetActive(true);
				m_LD.gameObject.SetActive(false);
				m_RU.gameObject.SetActive(true);
				m_RD.gameObject.SetActive(true);
				m_SoilRU.gameObject.SetActive(false);
				m_SoilLU.gameObject.SetActive(false);
				m_SoilLD.gameObject.SetActive(true);
				m_SoilRD.gameObject.SetActive(false);
				m_SoilCenter.gameObject.SetActive(false);
				break;
			case DIRECTION.RIGHT_UP:
				m_LU.gameObject.SetActive(true);
				m_LD.gameObject.SetActive(true);
				m_RU.gameObject.SetActive(false);
				m_RD.gameObject.SetActive(true);
				m_SoilRU.gameObject.SetActive(true);
				m_SoilLU.gameObject.SetActive(false);
				m_SoilLD.gameObject.SetActive(false);
				m_SoilRD.gameObject.SetActive(false);
				m_SoilCenter.gameObject.SetActive(false);
				break;
			case DIRECTION.RIGHT_DOWN:
				m_LU.gameObject.SetActive(true);
				m_LD.gameObject.SetActive(true);
				m_RU.gameObject.SetActive(true);
				m_RD.gameObject.SetActive(false);
				m_SoilRU.gameObject.SetActive(false);
				m_SoilLU.gameObject.SetActive(false);
				m_SoilLD.gameObject.SetActive(false);
				m_SoilRD.gameObject.SetActive(true);
				m_SoilCenter.gameObject.SetActive(false);
				break;
			case DIRECTION.LEFT_ALL:
				m_LU.gameObject.SetActive(false);
				m_LD.gameObject.SetActive(false);
				m_RU.gameObject.SetActive(true);
				m_RD.gameObject.SetActive(true);
				m_SoilRU.gameObject.SetActive(false);
				m_SoilLU.gameObject.SetActive(true);
				m_SoilLD.gameObject.SetActive(true);
				m_SoilRD.gameObject.SetActive(false);
				m_SoilCenter.gameObject.SetActive(false);
				break;
			case DIRECTION.UP_ALL:
				m_LU.gameObject.SetActive(false);
				m_LD.gameObject.SetActive(true);
				m_RU.gameObject.SetActive(false);
				m_RD.gameObject.SetActive(true);
				m_SoilRU.gameObject.SetActive(true);
				m_SoilLU.gameObject.SetActive(true);
				m_SoilLD.gameObject.SetActive(false);
				m_SoilRD.gameObject.SetActive(false);
				m_SoilCenter.gameObject.SetActive(false);
				break;
			case DIRECTION.LEFT_UP_SYM:
				m_LU.gameObject.SetActive(false);
				m_LD.gameObject.SetActive(true);
				m_RU.gameObject.SetActive(true);
				m_RD.gameObject.SetActive(false);
				m_SoilRU.gameObject.SetActive(false);
				m_SoilLU.gameObject.SetActive(true);
				m_SoilLD.gameObject.SetActive(false);
				m_SoilRD.gameObject.SetActive(true);
				m_SoilCenter.gameObject.SetActive(false);
				break;
			case DIRECTION.RIGHT_UP_SYM:
				m_LU.gameObject.SetActive(true);
				m_LD.gameObject.SetActive(false);
				m_RU.gameObject.SetActive(false);
				m_RD.gameObject.SetActive(true);
				m_SoilRU.gameObject.SetActive(false);
				m_SoilLU.gameObject.SetActive(true);
				m_SoilLD.gameObject.SetActive(true);
				m_SoilRD.gameObject.SetActive(false);
				m_SoilCenter.gameObject.SetActive(false);
				break;
			case DIRECTION.DOWN_ALL:
				m_LU.gameObject.SetActive(true);
				m_LD.gameObject.SetActive(false);
				m_RU.gameObject.SetActive(true);
				m_RD.gameObject.SetActive(false);
				m_SoilRU.gameObject.SetActive(true);
				m_SoilLU.gameObject.SetActive(true);
				m_SoilLD.gameObject.SetActive(true);
				m_SoilRD.gameObject.SetActive(true);
				if (MapController.IsSameObjectTypeUnder(m_ObjectManager.m_MapId, m_ObjectManager.m_ObjectType))
				{
					m_SoilCenter.gameObject.SetActive(true);
				}
				else
				{
					m_SoilCenter.gameObject.SetActive(false);
				}
				break;
			case DIRECTION.RIGHT_ALL:
				m_LU.gameObject.SetActive(true);
				m_LD.gameObject.SetActive(true);
				m_RU.gameObject.SetActive(false);
				m_RD.gameObject.SetActive(false);
				m_SoilRU.gameObject.SetActive(false);
				m_SoilLU.gameObject.SetActive(true);
				m_SoilLD.gameObject.SetActive(false);
				m_SoilRD.gameObject.SetActive(true);
				m_SoilCenter.gameObject.SetActive(false);
				break;
			case DIRECTION.NON_LEFT_UP:
				m_LU.gameObject.SetActive(true);
				m_LD.gameObject.SetActive(false);
				m_RU.gameObject.SetActive(false);
				m_RD.gameObject.SetActive(false);
				m_SoilRU.gameObject.SetActive(false);
				m_SoilLU.gameObject.SetActive(true);
				m_SoilLD.gameObject.SetActive(true);
				m_SoilRD.gameObject.SetActive(true);
				if (MapController.IsSameObjectTypeUnder(m_ObjectManager.m_MapId, m_ObjectManager.m_ObjectType))
				{
					m_SoilCenter.gameObject.SetActive(true);
				}
				else
				{
					m_SoilCenter.gameObject.SetActive(false);
				}
				break;
			case DIRECTION.NON_LEFT_DOWN:
				m_LU.gameObject.SetActive(false);
				m_LD.gameObject.SetActive(true);
				m_RU.gameObject.SetActive(false);
				m_RD.gameObject.SetActive(false);
				m_SoilRU.gameObject.SetActive(false);
				m_SoilLU.gameObject.SetActive(false);
				m_SoilLD.gameObject.SetActive(false);
				m_SoilRD.gameObject.SetActive(true);
				m_SoilCenter.gameObject.SetActive(false);
				break;
			case DIRECTION.NON_RIGH_UP:
				m_LU.gameObject.SetActive(false);
				m_LD.gameObject.SetActive(false);
				m_RU.gameObject.SetActive(true);
				m_RD.gameObject.SetActive(false);
				m_SoilRU.gameObject.SetActive(true);
				m_SoilLU.gameObject.SetActive(false);
				m_SoilLD.gameObject.SetActive(true);
				m_SoilRD.gameObject.SetActive(true);
				if (MapController.IsSameObjectTypeUnder(m_ObjectManager.m_MapId, m_ObjectManager.m_ObjectType))
				{
					m_SoilCenter.gameObject.SetActive(true);
				}
				else
				{
					m_SoilCenter.gameObject.SetActive(false);
				}
				break;
			case DIRECTION.NON_RIGH_DOWN:
				m_LU.gameObject.SetActive(false);
				m_LD.gameObject.SetActive(false);
				m_RU.gameObject.SetActive(false);
				m_RD.gameObject.SetActive(true);
				m_SoilRU.gameObject.SetActive(false);
				m_SoilLU.gameObject.SetActive(false);
				m_SoilLD.gameObject.SetActive(true);
				m_SoilRD.gameObject.SetActive(false);
				m_SoilCenter.gameObject.SetActive(false);
				break;
			case DIRECTION.ALL:
				AllDisable();
				m_SoilLD.gameObject.SetActive(true);
				m_SoilRD.gameObject.SetActive(true);
				m_SoilRU.gameObject.SetActive(false);
				m_SoilLU.gameObject.SetActive(false);
				if (MapController.IsSameObjectTypeUnder(m_ObjectManager.m_MapId, m_ObjectManager.m_ObjectType))
				{
					m_SoilCenter.gameObject.SetActive(true);
				}
				else
				{
					m_SoilCenter.gameObject.SetActive(false);
				}
				break;
			}
			m_CachedDirection = sameMapIdForDecoparts;
		}
		else
		{
			AllEnable();
			m_SoilLD.gameObject.SetActive(false);
			m_SoilRD.gameObject.SetActive(false);
			m_SoilRU.gameObject.SetActive(true);
			m_SoilLU.gameObject.SetActive(true);
			m_SoilCenter.gameObject.SetActive(false);
			m_CachedDirection = DIRECTION.NONE;
		}
	}

	private void AllEnable()
	{
		m_LU.gameObject.SetActive(true);
		m_LD.gameObject.SetActive(true);
		m_RU.gameObject.SetActive(true);
		m_RD.gameObject.SetActive(true);
	}

	private void AllDisable()
	{
		m_LU.gameObject.SetActive(false);
		m_LD.gameObject.SetActive(false);
		m_RU.gameObject.SetActive(false);
		m_RD.gameObject.SetActive(false);
	}
}
