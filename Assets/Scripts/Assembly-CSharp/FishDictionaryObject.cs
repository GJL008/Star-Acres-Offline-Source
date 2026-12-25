using System.Collections.Generic;
using UnityEngine;

public class FishDictionaryObject : MonoBehaviour
{
	public static FishDictionaryObject sInstance;

	private Vector3 m_DefaultPosition;

	[SerializeField]
	private LegacyParticleEmitter m_Particle;

	private void Awake()
	{
		sInstance = this;
		m_DefaultPosition = base.transform.localPosition;
	}

	private void Start()
	{
		m_DefaultPosition = base.transform.localPosition;
		Check();
	}

	private void Update()
	{
	}

	public static void Check()
	{
		if (sInstance.HasUnAcceptAchievement())
		{
			sInstance.GetComponent<Animation>().Play("DictionaryPop");
			sInstance.m_Particle.emit = true;
			return;
		}
		sInstance.GetComponent<Animation>().Stop();
		sInstance.transform.localPosition = sInstance.m_DefaultPosition;
		sInstance.transform.localEulerAngles = Vector3.zero;
		sInstance.m_Particle.emit = false;
	}

	public bool HasUnAcceptAchievement()
	{
		List<ItemListParam.InnerClass> itemsByShopType = GameController.GetItemsByShopType(ShopType.FISH);
		foreach (ItemListParam.InnerClass item in itemsByShopType)
		{
			FishingModel.FishRecord fishRecord = FishingController.GetFishRecord(item.ObjectName);
			if (fishRecord != null && (fishRecord.isNew || fishRecord.achieve1_state == 1 || fishRecord.achieve1_state == 2 || fishRecord.achieve2_state == 1 || fishRecord.achieve2_state == 2 || fishRecord.achieve3_state == 1 || fishRecord.achieve3_state == 2))
			{
				return true;
			}
		}
		return false;
	}
}
