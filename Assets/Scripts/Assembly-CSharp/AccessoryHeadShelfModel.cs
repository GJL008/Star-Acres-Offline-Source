using System;
using System.Collections.Generic;

[Serializable]
public class AccessoryHeadShelfModel
{
	public List<int> items;

	public AccessoryHeadShelfModel()
	{
	}

	public AccessoryHeadShelfModel(List<int> items)
	{
		this.items = items;
	}
}
