using System;

[Serializable]
public class UserMyExtModel : BaseModel<UserMyExtModel>
{
	public MyExtModel myExt;

	public UserMyExtModel()
	{
	}

	public UserMyExtModel(MyExtModel myExt)
	{
		this.myExt = myExt;
	}
}
