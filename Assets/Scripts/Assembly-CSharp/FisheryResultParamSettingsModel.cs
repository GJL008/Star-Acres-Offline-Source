public class FisheryResultParamSettingsModel
{
	public int Id;

	public string Name;

	public string FishName;

	public float Rate;

	public int Sea;

	public FisheryResultParamSettingsModel()
	{
	}

	public FisheryResultParamSettingsModel(int Id, string Name, string FishName, float Rate, int Sea)
	{
		this.Id = Id;
		this.Name = Name;
		this.FishName = FishName;
		this.Rate = Rate;
		this.Sea = Sea;
	}
}
