using System;

[Serializable]
public class FriendInviteInfoModel : BaseModel<FriendInviteInfoModel>
{
	public bool existUserIsland;

	public string inviteCode;

	public int inviteCount;

	public int maxInviteCount;

	public bool alreadyInvite;

	public int inviteRubyCount;
}
