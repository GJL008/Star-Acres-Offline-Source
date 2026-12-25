using UnityEngine;

public class InviteDialogManager : MonoBehaviour
{
	private bool m_IsInvitedFlag;

	private string m_InviteCode;

	private int m_FriendUserId = -1;

	private FriendInviteInfoModel m_FriendInviteInfoModel;

	public void setIsInvitedFlag(bool flag)
	{
		m_IsInvitedFlag = flag;
	}

	public bool getIsInvitedFlag()
	{
		return m_IsInvitedFlag;
	}

	public void setFriendInviteInfoModel(FriendInviteInfoModel model)
	{
		m_FriendInviteInfoModel = model;
	}

	public FriendInviteInfoModel getFriendInviteInfoModel()
	{
		return m_FriendInviteInfoModel;
	}

	public int getRestInviteCount()
	{
		return m_FriendInviteInfoModel.maxInviteCount - m_FriendInviteInfoModel.inviteCount;
	}

	public string getInviteCode()
	{
		return m_InviteCode;
	}

	public void setInviteCode(string str)
	{
		m_InviteCode = str;
	}

	public bool IsAlreadyInputSerialCode()
	{
		return m_FriendInviteInfoModel.alreadyInvite;
	}

	public void SetFriendUserid(int id)
	{
		m_FriendUserId = id;
		Debug.Log("FriendId:" + id);
	}

	public bool GetExistUserIsland()
	{
		return m_FriendInviteInfoModel != null && m_FriendInviteInfoModel.existUserIsland;
	}

	public int GetFriendUserId()
	{
		return m_FriendUserId;
	}
}
