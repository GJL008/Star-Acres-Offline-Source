using System;
using System.Collections.Generic;

[Serializable]
public class RockstarMasterModel : BaseModel<RockstarMasterModel>
{
	public int maxStarNum;

	public int interval;

	public List<RockstarItemModel> itemList;
}
