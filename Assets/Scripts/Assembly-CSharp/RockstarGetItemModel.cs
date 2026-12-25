using System;

[Serializable]
public class RockstarGetItemModel : BaseModel<RockstarGetItemModel>
{
	public int type;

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
		return ItemList.NONE;
	}
}
