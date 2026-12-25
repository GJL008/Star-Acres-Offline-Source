using System;

public class GetFacilityInfoInName
{
	public int facilityId;

	public string facilityName;

	public ItemList facilityItemList;

	public GetFacilityInfoInName(string name)
	{
		facilityName = name;
		FacilityList facilityList = (FacilityList)(int)Enum.Parse(typeof(FacilityList), facilityName);
		facilityItemList = (ItemList)(int)Enum.Parse(typeof(ItemList), facilityName);
		facilityId = (int)facilityList;
	}

	public int GetFacilityId()
	{
		return facilityId;
	}

	public ItemList GetItemList()
	{
		return facilityItemList;
	}
}
