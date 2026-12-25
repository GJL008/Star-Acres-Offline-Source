using System;

[Serializable]
public class UserSettingModel : BaseModel<UserSettingModel>
{
	public SettingModel setting;

	public bool password;

	public string result;
}
