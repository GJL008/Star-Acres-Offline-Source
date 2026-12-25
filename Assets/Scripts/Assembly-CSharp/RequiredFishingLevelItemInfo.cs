using System.Collections.Generic;

public class RequiredFishingLevelItemInfo
{
	private static Dictionary<ItemList, ItemList> itemListDict = new Dictionary<ItemList, ItemList> { 
	{
		ItemList.RYOTEI,
		ItemList.ODENSTAND
	} };

	private static HashSet<FunctionType> itemListFunctionType = new HashSet<FunctionType>
	{
		FunctionType.RYOTEI,
		FunctionType.SUSHI
	};

	public static ItemList GetBeforeUnlockedItem(ItemList item)
	{
		ItemList value = ItemList.NONE;
		if (itemListDict.TryGetValue(item, out value))
		{
			return value;
		}
		return ItemList.NONE;
	}

	public static HashSet<FunctionType> GetItemListFunctionType()
	{
		return itemListFunctionType;
	}
}
