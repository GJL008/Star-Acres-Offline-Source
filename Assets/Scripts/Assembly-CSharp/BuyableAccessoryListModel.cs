using System;

[Serializable]
public class BuyableAccessoryListModel
{
	public int id;

	public bool isBuyable;

	public float rem;

	public BuyableAccessoryListModel()
	{
	}

	public BuyableAccessoryListModel(int id, bool isBuyable, float rem)
	{
		this.id = id;
		this.isBuyable = isBuyable;
		this.rem = rem;
	}
}
