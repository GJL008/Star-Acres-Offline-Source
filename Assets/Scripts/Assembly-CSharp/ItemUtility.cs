using System.Linq;

public static class ItemUtility
{
	public static ItemList GetItemListById(int itemId)
	{
		ItemListParam.InnerClass itemParamByObjectId = GameController.GetItemParamByObjectId(itemId);
		if (itemParamByObjectId == null)
		{
			return ItemList.NONE;
		}
		return itemParamByObjectId.ObjectName;
	}

	public static void AddItem(ItemList item, int count)
	{
		if (item == ItemList.COIN)
		{
			PlayerController.AddMoney(count);
		}
		else if (IsDecopart(item))
		{
			PlayerController.AddBoxItemList(item, count);
		}
		else
		{
			PlayerController.AddItemCount(item, count);
		}
	}

	public static bool IsDecopart(ItemList item)
	{
		return GameController.sInstance.m_ItemList.Param.Any((ItemListParam.InnerClass c) => c.ObjectName == item && (c.ShopType == ShopType.DECORATION || c.ShopType == ShopType.SEASON || c.ShopType == ShopType.NONSEASON));
	}

	public static bool IsAccessories(ItemList item)
	{
		return GameController.sInstance.m_ItemList.Param.Any((ItemListParam.InnerClass c) => c.ObjectName == item && (c.ShopType == ShopType.ACCESSORIES_BUYABLE || c.ShopType == ShopType.ACCESSORIES_NONBUYABLE));
	}
}
