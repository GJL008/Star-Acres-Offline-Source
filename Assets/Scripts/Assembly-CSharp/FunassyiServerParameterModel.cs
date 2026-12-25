using System;
using System.Collections.Generic;

[Serializable]
public class FunassyiServerParameterModel
{
	private bool m_IsEnable;

	public FunassyiPearEventModel FUNASSYI_PEAR_EVENT;

	public float PEARTREE_BEAR_PEARFUNASSYI_RATE;

	public List<DropPerItemModel> PEARTREE_BEAR_PEARFUNASSYI_TYPE_RATE;

	public float FUNASSYIMOLE_APPER_RATE;

	public int MAX_FUNASSYIMOLE_COUNT;

	public int MAX_FUNASSYIMOLE_COUNT_IN_TERM;

	public int FUNASSYIMOLE_REAPPER_TIME;

	public float FUNASSYIMOLE_DROP_PEARFUNASSYI_RATE;

	public List<DropPerItemModel> FUNASSYIMOLE_DROP_PEARFUNASSYI_TYPE_RATE;

	public float FUNASSYIBIGMOLE_APPER_RATE;

	public int FUNASSYIBIGMOLE_PEARFUNASSYI_RATIO;

	public int FUNASSYIBIGMOLE_MAX_COUNT;

	public List<DropPerItemModel> FUNASSYIBIGMOLE_DROP_PEARFUNASSYI_TYPE_RATE;

	public float ORDER_PEARFUNASSYI_RATE;

	public List<DropPerItemModel> ORDER_PEARFUNASSYI_TYPE_RATE;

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

	public void SetServerFunassyiParameters(ServerParameterModel param = null)
	{
		if (param == null)
		{
			Debug.LogError("SetServerFunassyiParameters FAILURE");
			IsEnable = false;
			return;
		}
		Debug.Log("SetServerFunassyiParameters SUCCESS");
		IsEnable = true;
		FUNASSYI_PEAR_EVENT = param.FUNASSYI_PEAR_EVENT;
		PEARTREE_BEAR_PEARFUNASSYI_RATE = param.PEARTREE_BEAR_PEARFUNASSYI_RATE;
		PEARTREE_BEAR_PEARFUNASSYI_TYPE_RATE = param.PEARTREE_BEAR_PEARFUNASSYI_TYPE_RATE;
		FUNASSYIMOLE_APPER_RATE = param.FUNASSYIMOLE_APPER_RATE;
		MAX_FUNASSYIMOLE_COUNT = param.MAX_FUNASSYIMOLE_COUNT;
		MAX_FUNASSYIMOLE_COUNT_IN_TERM = param.MAX_FUNASSYIMOLE_COUNT_IN_TERM;
		FUNASSYIMOLE_REAPPER_TIME = param.FUNASSYIMOLE_REAPPER_TIME;
		FUNASSYIMOLE_DROP_PEARFUNASSYI_RATE = param.FUNASSYIMOLE_DROP_PEARFUNASSYI_RATE;
		FUNASSYIMOLE_DROP_PEARFUNASSYI_TYPE_RATE = param.FUNASSYIMOLE_DROP_PEARFUNASSYI_TYPE_RATE;
		FUNASSYIBIGMOLE_PEARFUNASSYI_RATIO = param.FUNASSYIBIGMOLE_PEARFUNASSYI_RATIO;
		FUNASSYIBIGMOLE_MAX_COUNT = param.FUNASSYIBIGMOLE_MAX_COUNT;
		FUNASSYIBIGMOLE_APPER_RATE = param.FUNASSYIBIGMOLE_APPER_RATE;
		FUNASSYIBIGMOLE_DROP_PEARFUNASSYI_TYPE_RATE = param.FUNASSYIBIGMOLE_DROP_PEARFUNASSYI_TYPE_RATE;
		ORDER_PEARFUNASSYI_RATE = param.ORDER_PEARFUNASSYI_RATE;
		ORDER_PEARFUNASSYI_TYPE_RATE = param.ORDER_PEARFUNASSYI_TYPE_RATE;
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

	public void SetFunassyiParameters()
	{
		if (IsEnable)
		{
			FunassyiParameterModel.IsEnable = true;
			EventController.FUNASSYI_PEAR_EVENT = FUNASSYI_PEAR_EVENT;
			FunassyiParameterModel.PEARTREE_BEAR_PEARFUNASSYI_RATE = PEARTREE_BEAR_PEARFUNASSYI_RATE;
			FunassyiParameterModel.PEARTREE_BEAR_PEARFUNASSYI_TYPE_RATE = _SetDropPerItemList(PEARTREE_BEAR_PEARFUNASSYI_TYPE_RATE);
			FunassyiParameterModel.FUNASSYIMOLE_APPER_RATE = FUNASSYIMOLE_APPER_RATE;
			FunassyiParameterModel.MAX_FUNASSYIMOLE_COUNT = MAX_FUNASSYIMOLE_COUNT;
			FunassyiParameterModel.MAX_FUNASSYIMOLE_COUNT_IN_TERM = MAX_FUNASSYIMOLE_COUNT_IN_TERM;
			FunassyiParameterModel.FUNASSYIMOLE_REAPPER_TIME = FUNASSYIMOLE_REAPPER_TIME;
			FunassyiParameterModel.FUNASSYIMOLE_DROP_PEARFUNASSYI_RATE = FUNASSYIMOLE_DROP_PEARFUNASSYI_RATE;
			FunassyiParameterModel.FUNASSYIMOLE_DROP_PEARFUNASSYI_TYPE_RATE = _SetDropPerItemList(FUNASSYIMOLE_DROP_PEARFUNASSYI_TYPE_RATE);
			FunassyiParameterModel.FUNASSYIBIGMOLE_PEARFUNASSYI_RATIO = FUNASSYIBIGMOLE_PEARFUNASSYI_RATIO;
			FunassyiParameterModel.FUNASSYIBIGMOLE_MAX_COUNT = FUNASSYIBIGMOLE_MAX_COUNT;
			FunassyiParameterModel.FUNASSYIBIGMOLE_APPER_RATE = FUNASSYIBIGMOLE_APPER_RATE;
			FunassyiParameterModel.FUNASSYIBIGMOLE_DROP_PEARFUNASSYI_TYPE_RATE = _SetDropPerItemList(FUNASSYIBIGMOLE_DROP_PEARFUNASSYI_TYPE_RATE);
			FunassyiParameterModel.ORDER_PEARFUNASSYI_RATE = ORDER_PEARFUNASSYI_RATE;
			FunassyiParameterModel.ORDER_PEARFUNASSYI_TYPE_RATE = _SetDropPerItemList(ORDER_PEARFUNASSYI_TYPE_RATE);
		}
	}
}
