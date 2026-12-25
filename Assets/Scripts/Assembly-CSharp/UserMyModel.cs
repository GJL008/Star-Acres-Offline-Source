using System;

[Serializable]
public class UserMyModel : BaseModel<UserMyModel>
{
	public MyModel my;

	public UserMyModel(MyModel my)
	{
		this.my = my;
	}

	public UserMyModel()
	{
	}
}
