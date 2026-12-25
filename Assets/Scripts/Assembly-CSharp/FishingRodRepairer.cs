using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class FishingRodRepairer : MonoBehaviour
{
	private float CHECK_INTERVAL_TIME_SEC = 1f;

	private float m_AccumulatedTime;

	private ItemList m_RepairingRod = ItemList.NONE;

	private void Update()
	{
		m_AccumulatedTime += Time.deltaTime;
		if (m_RepairingRod != ItemList.NONE && m_AccumulatedTime > CHECK_INTERVAL_TIME_SEC)
		{
			m_AccumulatedTime = 0f;
			CheckRepairingRod(m_RepairingRod);
		}
	}

	public void ResumeRepair()
	{
		foreach (KeyValuePair<string, FishingModel.RodInfo> rodInfo in GetRodInfos())
		{
			if (rodInfo.Value.time != string.Empty)
			{
				m_RepairingRod = GameController.GetItemNameByName(rodInfo.Key);
				break;
			}
		}
	}

	public void StartRepair(ItemList rodItem)
	{
		FishingModel.RodInfo rodInfo = GetRodInfo(rodItem);
		ItemListParam.InnerClass innerClass = GameController.sInstance.m_ItemList.Param.FirstOrDefault((ItemListParam.InnerClass c) => c.ObjectName == rodItem);
		rodInfo.time = GameController.GetAfterTime((long)innerClass.WaitTime).ToString();
		m_RepairingRod = rodItem;
	}

	public string GetRepairFinishTime(ItemList rodItem)
	{
		return GetRodInfo(rodItem).time;
	}

	public bool IsRepairering(ItemList rodItem)
	{
		FishingModel.RodInfo rodInfo = GetRodInfo(rodItem);
		return rodInfo.time != string.Empty;
	}

	public bool IsExistRepairingRod()
	{
		return m_RepairingRod != ItemList.NONE;
	}

	public bool IsRodBroken(ItemList rodItem)
	{
		FishingModel.RodInfo rodInfo = GetRodInfo(rodItem);
		return rodInfo.count <= 0;
	}

	public ItemList GetRepairingRod()
	{
		return m_RepairingRod;
	}

	public void FinishRepairRod(ItemList rodItem)
	{
		FishingRodParam.Param rodParam = FishingController.GetRodParam(rodItem);
		GetRodInfo(rodItem).time = string.Empty;
		GetRodInfo(rodItem).count = rodParam.MaxCount;
		m_RepairingRod = ItemList.NONE;
	}

	private void CheckRepairingRod(ItemList rodItem)
	{
		FishingModel.RodInfo rodInfo = GetRodInfo(rodItem);
		if (GameController.GetDiffTime(long.Parse(rodInfo.time)) >= 0)
		{
			FinishRepairRod(rodItem);
			FishingController.sInstance.OnFinishRepairingRod(rodItem);
		}
	}

	private SortedDictionary<string, FishingModel.RodInfo> GetRodInfos()
	{
		return FishingController.sInstance.m_RodList;
	}

	private FishingModel.RodInfo GetRodInfo(ItemList rod)
	{
		SortedDictionary<string, FishingModel.RodInfo> rodList = FishingController.sInstance.m_RodList;
		if (rodList.ContainsKey(rod.ToString()))
		{
			return rodList[rod.ToString()];
		}
		return null;
	}
}
