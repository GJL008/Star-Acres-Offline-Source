using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class OrderTool : MonoBehaviour
{
	private class FacilityInfo
	{
		public ItemListParam.InnerClass self;

		public HashSet<ItemListParam.InnerClass> items = new HashSet<ItemListParam.InnerClass>();
	}

	[SerializeField]
	private ItemListParam itemListParam;

	public int level;

	public string[] facilities;

	public bool[] facilityEnabled;

	private Dictionary<string, float> createTime = new Dictionary<string, float>();

	private ItemListParam.InnerClass _GetItemParam(int index)
	{
		return itemListParam.Param[index];
	}

	public void AddList()
	{
		if (facilities == null || facilities.Length <= 0)
		{
			facilities = new string[25]
			{
				"FEEDMILL", "BAKERY", "DAIRY", "FRYER", "SMOKING", "GRILL", "BLENDER", "POT", "ICECREAMMAKER", "KITCHEN",
				"CAKEOVEN", "TOFUFACTORY", "STEAMER", "HAMBURGERSHOP", "PANCAKESHOP", "SMOOTHIE", "BAITFACTORY", "BREADFACTORY", "BBQGRILL", "SUSHISHOP",
				"SANDWICHFACTORY", "ODENSTAND", "CHOCOLATEFACTORY", "FLORIST", "RYOTEI"
			};
			facilityEnabled = new bool[facilities.Length];
			for (int i = 0; i < facilityEnabled.Length; i++)
			{
				facilityEnabled[i] = true;
			}
		}
	}

	public void CreateList()
	{
		FacilityInfo[] array = new FacilityInfo[facilities.Length];
		createTime.Clear();
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = new FacilityInfo();
		}
		ItemListParam.InnerClass[] param = itemListParam.Param;
		foreach (ItemListParam.InnerClass innerClass in param)
		{
			int num = 0;
			createTime.Add(innerClass.ObjectName.ToString(), innerClass.WaitTime);
			if (innerClass.ShopType == ShopType.BUILDING && (num = Array.IndexOf(facilities, innerClass.ObjectName.ToString())) != -1)
			{
				FacilityInfo facilityInfo = array[num];
				facilityInfo.self = innerClass;
				continue;
			}
			int facilityId = innerClass.FacilityId;
			if (facilityId >= 0 && array.Length > facilityId)
			{
				array[facilityId].items.Add(innerClass);
			}
		}
		StringBuilder stringBuilder = new StringBuilder();
		for (int k = 0; k < array.Length - 1; k++)
		{
			FacilityInfo facilityInfo2 = array[k];
			if (facilityInfo2.self == null || level < facilityInfo2.self.UnLockLevel || !facilityEnabled[k])
			{
				continue;
			}
			for (int l = k + 1; l < array.Length; l++)
			{
				FacilityInfo facilityInfo3 = array[l];
				if (facilityInfo3.self == null || level < facilityInfo3.self.UnLockLevel || !facilityEnabled[l])
				{
					continue;
				}
				foreach (ItemListParam.InnerClass item in facilityInfo2.items)
				{
					foreach (ItemListParam.InnerClass item2 in facilityInfo3.items)
					{
						int num2 = Mathf.Max(item.UnLockLevel, item2.UnLockLevel);
						if (num2 <= level)
						{
							float num3 = Mathf.Max(createTime[item.ObjectName.ToString()], createTime[item2.ObjectName.ToString()]);
							stringBuilder.AppendLine(string.Concat("\t", num2, "\t", level, "\t0\t0\t1\t", item.ObjectName, "\t1\t", item2.ObjectName, "\t1\tNONE\t0\tNONE\t0\tNONE\t0\t\t", num3, "\t", num2));
						}
					}
				}
			}
		}
		for (int m = 0; m < array.Length - 2; m++)
		{
			FacilityInfo facilityInfo4 = array[m];
			if (facilityInfo4.self == null || level < facilityInfo4.self.UnLockLevel || !facilityEnabled[m])
			{
				continue;
			}
			for (int n = m + 1; n < array.Length - 1; n++)
			{
				FacilityInfo facilityInfo5 = array[n];
				if (facilityInfo5.self == null || level < facilityInfo5.self.UnLockLevel || !facilityEnabled[n])
				{
					continue;
				}
				for (int num4 = n + 1; num4 < array.Length; num4++)
				{
					FacilityInfo facilityInfo6 = array[num4];
					if (facilityInfo6.self == null || level < facilityInfo6.self.UnLockLevel || !facilityEnabled[num4])
					{
						continue;
					}
					foreach (ItemListParam.InnerClass item3 in facilityInfo4.items)
					{
						foreach (ItemListParam.InnerClass item4 in facilityInfo5.items)
						{
							foreach (ItemListParam.InnerClass item5 in facilityInfo6.items)
							{
								int num5 = Mathf.Max(item3.UnLockLevel, item4.UnLockLevel, item5.UnLockLevel);
								if (num5 <= level)
								{
									float num6 = Mathf.Max(createTime[item3.ObjectName.ToString()], createTime[item4.ObjectName.ToString()], createTime[item5.ObjectName.ToString()]);
									stringBuilder.AppendLine(string.Concat("\t", num5, "\t", level, "\t0\t0\t1\t", item3.ObjectName, "\t1\t", item4.ObjectName, "\t1\t", item5.ObjectName, "\t0\tNONE\t0\tNONE\t0\t\t", num6, "\t", num5));
								}
							}
						}
					}
				}
			}
		}
		UnityEngine.Debug.Log(stringBuilder.ToString());
	}
}
