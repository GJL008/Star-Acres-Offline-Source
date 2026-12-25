using System;
using System.Linq;

[Serializable]
public class FlowerSeedGetItemModel : BaseModel<FlowerSeedGetItemModel>
{
	public int type;

	public int itemId;

	public int count;

	public ItemList GetItemType()
	{
		if (type == 1)
		{
			return ItemList.RUBY;
		}
		if (type == 2)
		{
			return ItemList.COIN;
		}
		ItemListParam.InnerClass innerClass = GameController.sInstance.m_ItemList.Param.FirstOrDefault((ItemListParam.InnerClass c) => c.ObjectId == itemId);
		return innerClass.ObjectName;
	}
}
