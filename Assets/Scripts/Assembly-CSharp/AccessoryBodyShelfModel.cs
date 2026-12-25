using System;
using System.Collections.Generic;

[Serializable]
public class AccessoryBodyShelfModel
{
	public List<int> items;

	public AccessoryBodyShelfModel()
	{
	}

	public AccessoryBodyShelfModel(List<int> items)
	{
		this.items = items;
	}
}
