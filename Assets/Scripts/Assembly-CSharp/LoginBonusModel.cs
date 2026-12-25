using System;
using System.Collections.Generic;

[Serializable]
public class LoginBonusModel : BaseModel<LoginBonusModel>
{
	public List<ItemModel> itemList;

	public ItemModel addItem;

	public int mark;

	public bool isAdd;

	public MyModel my;

	public int latestNewsId;
}
