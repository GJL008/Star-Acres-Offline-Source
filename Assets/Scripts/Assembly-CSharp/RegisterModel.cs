using System;

[Serializable]
public class RegisterModel : BaseModel<RegisterModel>
{
	public string result;

	public int userId;

	public bool isRecommendedAdvancedUser;
}
