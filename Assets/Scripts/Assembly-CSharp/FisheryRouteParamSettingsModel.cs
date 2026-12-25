public class FisheryRouteParamSettingsModel
{
	public int Id;

	public string Name;

	public string BoatName;

	public int NeedPeople;

	public int FisheryTime;

	public FisheryRouteParamSettingsModel()
	{
	}

	public FisheryRouteParamSettingsModel(int Id, string Name, string BoatName, int NeedPeople, int FisheryTime)
	{
		this.Id = Id;
		this.Name = Name;
		this.BoatName = BoatName;
		this.NeedPeople = NeedPeople;
		this.FisheryTime = FisheryTime;
	}
}
