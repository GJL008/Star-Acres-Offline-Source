using System;

[Serializable]
public class OrderItemModel
{
	public int id;

	public OrderItemModel()
	{
	}

	public OrderItemModel(int id)
	{
		this.id = id;
	}
}
