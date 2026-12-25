using System;
using System.Collections.Generic;

[Serializable]
public class PKidsParameterModel
{
	private static bool m_IsEnable;

	public static float ORDER_PKIDSCOIN_RATE;

	public static List<DropPerItem> ORDER_PKIDSCOIN_TYPE_RATE;

	public static bool IsEnable
	{
		get
		{
			return m_IsEnable;
		}
		set
		{
			m_IsEnable = value;
		}
	}

	public static void SetServerPKidsParameters(ServerParameterModel param = null, bool boot = false)
	{
		if (param == null)
		{
			IsEnable = false;
		}
		else
		{
			IsEnable = true;
			ORDER_PKIDSCOIN_RATE = param.ORDER_PKIDSCOIN_RATE;
			ORDER_PKIDSCOIN_TYPE_RATE = _SetDropPerItemList(param.ORDER_PKIDSCOIN_TYPE_RATE);
		}
		PKidsSettings.I.ClearCache();
	}

	private static List<DropPerItem> _SetDropPerItemList(List<DropPerItemModel> param)
	{
		List<DropPerItem> list = new List<DropPerItem>();
		if (param != null)
		{
			foreach (DropPerItemModel item in param)
			{
				DropPerItem dropPerItem = new DropPerItem();
				dropPerItem.Per = item.per;
				dropPerItem.Item = ItemUtility.GetItemListById(item.item);
				dropPerItem.Qua = item.quantity;
				list.Add(dropPerItem);
			}
			return list;
		}
		IsEnable = false;
		Debug.Log("Parameter Not Found");
		return null;
	}
}
