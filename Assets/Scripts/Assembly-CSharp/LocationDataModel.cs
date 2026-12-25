using System;

[Serializable]
public class LocationDataModel : BaseModel<LocationDataModel>
{
	public string provider;

	public string lat;

	public string lon;

	public string accuracy;

	public string altitude;

	public string time;
}
