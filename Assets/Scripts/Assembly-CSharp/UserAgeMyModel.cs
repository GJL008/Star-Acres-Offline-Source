using System;

[Serializable]
public class UserAgeMyModel : BaseModel<UserAgeMyModel>
{
	public UserAgeModel userAge;

	public AgeLimitModel ageLimit;

	public bool noPayment;

	public int thisMonthYen;

	public bool unlockLimit;

	public int unlockLimitYen;
}
