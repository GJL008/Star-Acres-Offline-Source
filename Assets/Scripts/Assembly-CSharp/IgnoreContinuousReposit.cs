using System.Collections.Generic;

public class IgnoreContinuousReposit
{
	private static readonly HashSet<ItemList> IgnoreContinuousRepositDecoList = new HashSet<ItemList>
	{
		ItemList.PKIDSGACHATILE,
		ItemList.PKIDSMUKKUTILE,
		ItemList.PKIDSGACHAFENCE,
		ItemList.PKIDSMUKKUFENCE
	};

	public bool IsIgnoreContinuousBuy(ItemList item)
	{
		foreach (ItemList ignoreContinuousRepositDeco in IgnoreContinuousRepositDecoList)
		{
			if (ignoreContinuousRepositDeco == item)
			{
				return true;
			}
		}
		return false;
	}
}
