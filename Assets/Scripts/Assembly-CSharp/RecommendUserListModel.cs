using System;
using System.Collections.Generic;

[Serializable]
public class RecommendUserListModel : BaseModel<RecommendUserListModel>
{
	public List<FriendListInfoModel> randomUsers;

	public List<FriendListInfoModel> topUsers;
}
