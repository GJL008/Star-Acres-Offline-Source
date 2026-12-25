using System;

public class GetFacilityInfoInFacilityId
{
	public int facilityId;

	public string facilityName;

	public ItemList facilityItemList;

	public GetFacilityInfoInFacilityId(int id)
	{
		facilityId = id;
		facilityName = ((FacilityList)id).ToString();
		facilityItemList = (ItemList)(int)Enum.Parse(typeof(ItemList), facilityName);
	}

	public ItemList GetItemList()
	{
		return facilityItemList;
	}

	public string GetName()
	{
		return facilityName;
	}
}
