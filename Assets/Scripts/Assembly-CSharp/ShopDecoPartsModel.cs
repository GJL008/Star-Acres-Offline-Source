using System;

[Serializable]
public class ShopDecoPartsModel
{
	public int id;

	public bool isSeason;

	public ShopDecoPartsModel()
	{
	}

	public ShopDecoPartsModel(int id, bool isSeason)
	{
		this.id = id;
		this.isSeason = isSeason;
	}
}
