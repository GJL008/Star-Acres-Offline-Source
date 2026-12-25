using System;

[Serializable]
public class UserAgeUpdateBirthdayModel : BaseModel<UserAgeUpdateBirthdayModel>
{
	public UserAgeModel userAge;

	public AgeLimitModel ageLimit;
}
