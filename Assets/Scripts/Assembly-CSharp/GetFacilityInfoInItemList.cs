using System;

public class GetFacilityInfoInItemList
{
	public int facilityId;

	public string facilityName;

	public ItemList facilityItemList;

	public GetFacilityInfoInItemList(ItemList itemlist)
	{
		facilityItemList = itemlist;
		facilityName = itemlist.ToString();
		FacilityList facilityList = (FacilityList)(int)Enum.Parse(typeof(FacilityList), facilityName);
		facilityId = (int)facilityList;
	}

	public int GetFacilityId()
	{
		return facilityId;
	}

	public string GetName()
	{
		return facilityName;
	}
}
