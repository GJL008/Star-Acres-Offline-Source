public class FisheryBoatParamSettingsModel
{
	public string Name;

	public int UnlockFishingLevel;

	public int MaxUseCount;

	public int RepairTime;

	public int MinResultCount;

	public int MaxResultCount;

	public int Rich1;

	public int Rich2;

	public int Rich3;

	public FisheryBoatParamSettingsModel()
	{
	}

	public FisheryBoatParamSettingsModel(string Name, int UnlockFishingLevel, int MaxUseCount, int RepairTime, int MinResultCount, int MaxResultCount, int Rich1, int Rich2, int Rich3)
	{
		this.Name = Name;
		this.UnlockFishingLevel = UnlockFishingLevel;
		this.MaxUseCount = MaxUseCount;
		this.RepairTime = RepairTime;
		this.MinResultCount = MinResultCount;
		this.MaxResultCount = MaxResultCount;
		this.Rich1 = Rich1;
		this.Rich2 = Rich2;
		this.Rich3 = Rich3;
	}
}
