using System;
using System.Collections.Generic;

[Serializable]
public class FriendFollowListModel : BaseModel<FriendFollowListModel>
{
	public List<FriendListInfoModel> friends;

	public FriendListInfoModel myIsland;
}
