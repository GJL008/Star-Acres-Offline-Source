using UnityEngine;

public class AnimalPopUp : MonoBehaviour
{
	public DomesticAnimalManager m_DomesticAnimalManager;

	public bool IsSameObject(DomesticAnimalManager manager)
	{
		if (m_DomesticAnimalManager.m_AnimalType == manager.m_AnimalType && m_DomesticAnimalManager.m_DomesticAnimalId == manager.m_DomesticAnimalId && m_DomesticAnimalManager.m_DomesticAnimalProperId == manager.m_DomesticAnimalProperId)
		{
			return true;
		}
		return false;
	}
}
