using System;
using System.Collections.Generic;

[Serializable]
public class FunassyiParameterModel
{
	private static bool m_IsEnable = false;

	public static FunassyiPearEventModel FUNASSYI_PEAR_EVENT = new FunassyiPearEventModel();

	public static float PEARTREE_BEAR_PEARFUNASSYI_RATE = FunassyiSettings.PEARTREE_BEAR_PEARFUNASSYI_RATE;

	public static List<DropPerItem> PEARTREE_BEAR_PEARFUNASSYI_TYPE_RATE = FunassyiSettings.PEARTREE_BEAR_PEARFUNASSYI_TYPE_RATE;

	public static float FUNASSYIMOLE_APPER_RATE = FunassyiSettings.FUNASSYIMOLE_APPER_RATE;

	public static int MAX_FUNASSYIMOLE_COUNT = FunassyiSettings.MAX_FUNASSYIMOLE_COUNT;

	public static int MAX_FUNASSYIMOLE_COUNT_IN_TERM = FunassyiSettings.MAX_FUNASSYIMOLE_COUNT_IN_TERM;

	public static int FUNASSYIMOLE_REAPPER_TIME = FunassyiSettings.FUNASSYIMOLE_REAPPER_TIME;

	public static float FUNASSYIMOLE_DROP_PEARFUNASSYI_RATE = FunassyiSettings.FUNASSYIMOLE_DROP_PEARFUNASSYI_RATE;

	public static List<DropPerItem> FUNASSYIMOLE_DROP_PEARFUNASSYI_TYPE_RATE = FunassyiSettings.FUNASSYIMOLE_DROP_PEARFUNASSYI_TYPE_RATE;

	public static float FUNASSYIBIGMOLE_APPER_RATE = FunassyiSettings.FUNASSYIBIGMOLE_APPER_RATE;

	public static int FUNASSYIBIGMOLE_PEARFUNASSYI_RATIO = FunassyiSettings.FUNASSYIBIGMOLE_PEARFUNASSYI_RATIO;

	public static int FUNASSYIBIGMOLE_MAX_COUNT = FunassyiSettings.FUNASSYIBIGMOLE_MAX_COUNT;

	public static List<DropPerItem> FUNASSYIBIGMOLE_DROP_PEARFUNASSYI_TYPE_RATE = FunassyiSettings.FUNASSYIBIGMOLE_DROP_PEARFUNASSYI_TYPE_RATE;

	public static float ORDER_PEARFUNASSYI_RATE = FunassyiSettings.ORDER_PEARFUNASSYI_RATE;

	public static List<DropPerItem> ORDER_PEARFUNASSYI_TYPE_RATE = FunassyiSettings.ORDER_PEARFUNASSYI_TYPE_RATE;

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

	public static void SetServerFunassyiParameters(ServerParameterModel param = null)
	{
		if (param == null)
		{
			Debug.LogError("SetFunassyiParameters FAILURE");
			IsEnable = false;
		}
		else
		{
			IsEnable = true;
			FUNASSYI_PEAR_EVENT = param.FUNASSYI_PEAR_EVENT;
			PEARTREE_BEAR_PEARFUNASSYI_RATE = param.PEARTREE_BEAR_PEARFUNASSYI_RATE;
			PEARTREE_BEAR_PEARFUNASSYI_TYPE_RATE = _SetDropPerItemList(param.PEARTREE_BEAR_PEARFUNASSYI_TYPE_RATE);
			FUNASSYIMOLE_APPER_RATE = param.FUNASSYIMOLE_APPER_RATE;
			MAX_FUNASSYIMOLE_COUNT = param.MAX_FUNASSYIMOLE_COUNT;
			MAX_FUNASSYIMOLE_COUNT_IN_TERM = param.MAX_FUNASSYIMOLE_COUNT_IN_TERM;
			FUNASSYIMOLE_REAPPER_TIME = param.FUNASSYIMOLE_REAPPER_TIME;
			FUNASSYIMOLE_DROP_PEARFUNASSYI_RATE = param.FUNASSYIMOLE_DROP_PEARFUNASSYI_RATE;
			FUNASSYIMOLE_DROP_PEARFUNASSYI_TYPE_RATE = _SetDropPerItemList(param.FUNASSYIMOLE_DROP_PEARFUNASSYI_TYPE_RATE);
			FUNASSYIBIGMOLE_PEARFUNASSYI_RATIO = param.FUNASSYIBIGMOLE_PEARFUNASSYI_RATIO;
			FUNASSYIBIGMOLE_MAX_COUNT = param.FUNASSYIBIGMOLE_MAX_COUNT;
			FUNASSYIBIGMOLE_APPER_RATE = param.FUNASSYIBIGMOLE_APPER_RATE;
			FUNASSYIBIGMOLE_DROP_PEARFUNASSYI_TYPE_RATE = _SetDropPerItemList(param.FUNASSYIBIGMOLE_DROP_PEARFUNASSYI_TYPE_RATE);
			ORDER_PEARFUNASSYI_RATE = param.ORDER_PEARFUNASSYI_RATE;
			ORDER_PEARFUNASSYI_TYPE_RATE = _SetDropPerItemList(param.ORDER_PEARFUNASSYI_TYPE_RATE);
		}
		FunassyiSettings.I.ClearCache();
	}

	public static List<DropPerItem> _SetDropPerItemList(List<DropPerItemModel> param)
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
		m_IsEnable = false;
		return null;
	}
}
