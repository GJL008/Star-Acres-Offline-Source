using System;

[Serializable]
public class MyExtModel
{
	public int gold;

	public int friCnt;

	public string inviteCode;

	public string customInviteCode;

	public bool mpass;

	public bool isAgeAuthenticated;

	public bool is13thOver;

	public bool isAdvancedUser;

	public bool isAdvancedUserGoogle;

	public bool isSetGooglePassword;

	public string advancedUserMail;

	public static readonly int RECOVER_GOLD_NUM = 1;

	public static readonly int COST_TO_CHANGEC_CHARACTER = 5;

	public static readonly int BOX_EXTEND_GEM_COUNT = 1;

	public static readonly int BOX_EXTEND_BOX_COUNT = 5;
}
