using System;
using System.Collections.Generic;

[Serializable]
public class AccessoryRecommendShelfModel
{
	public List<int> items;

	public AccessoryRecommendShelfModel()
	{
	}

	public AccessoryRecommendShelfModel(List<int> items)
	{
		this.items = items;
	}
}
