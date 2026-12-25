using System;

[Serializable]
public class OneTimePassInfoModel : BaseModel<OneTimePassInfoModel>
{
	public string inviteCode;

	public int lifeTime;

	public string expiredTime;
}
