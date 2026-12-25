using System;
using System.Collections.Generic;

[Serializable]
public class FriendFollowerListModel : BaseModel<FriendFollowerListModel>
{
	public List<FriendListInfoModel> friends;

	public bool hasNext;

	public int followerCount;
}
