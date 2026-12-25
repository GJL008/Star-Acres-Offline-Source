using System;
using System.Collections.Generic;

[Serializable]
public class PKidsServerParameterModel
{
	private bool m_IsEnable;

	public PKidsCoinEventModel PKIDS_COIN_EVENT;

	public float ORDER_PKIDSCOIN_RATE;

	public List<DropPerItemModel> ORDER_PKIDSCOIN_TYPE_RATE;

	public bool IsEnable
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

	public void SetServerPKidsParameters(ServerParameterModel param = null, bool boot = false)
	{
		if (param == null)
		{
			IsEnable = false;
			return;
		}
		IsEnable = true;
		PKIDS_COIN_EVENT = param.PKIDS_COIN_EVENT;
		ORDER_PKIDSCOIN_RATE = param.ORDER_PKIDSCOIN_RATE;
		ORDER_PKIDSCOIN_TYPE_RATE = param.ORDER_PKIDSCOIN_TYPE_RATE;
	}

	public void SetPKidsParameters()
	{
		if (IsEnable)
		{
			EventController.PKIDS_COIN_EVENT = PKIDS_COIN_EVENT;
			PKidsParameterModel.ORDER_PKIDSCOIN_RATE = ORDER_PKIDSCOIN_RATE;
			PKidsParameterModel.ORDER_PKIDSCOIN_TYPE_RATE = _SetDropPerItemList(ORDER_PKIDSCOIN_TYPE_RATE);
		}
	}

	public List<DropPerItem> _SetDropPerItemList(List<DropPerItemModel> param)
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
