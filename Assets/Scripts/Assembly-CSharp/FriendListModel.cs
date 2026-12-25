using System;
using System.Collections.Generic;

[Serializable]
public class FriendListModel : BaseModel<FriendListModel>
{
	public List<FriendListInfoModel> friends;

	public FriendListInfoModel myIsland;
}
