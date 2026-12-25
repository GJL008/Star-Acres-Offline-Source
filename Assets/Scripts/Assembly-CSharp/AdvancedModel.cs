using System;

[Serializable]
public class AdvancedModel : BaseModel<AdvancedModel>
{
	public GuestUser guestUser;

	public Account account;

	public bool isNotOpen;

	public string result;
}
