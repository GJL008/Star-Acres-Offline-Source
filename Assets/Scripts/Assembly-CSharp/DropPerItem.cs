public class DropPerItem
{
	private int per;

	private ItemList item;

	private int quantity;

	public int Per
	{
		get
		{
			return per;
		}
		set
		{
			per = value;
		}
	}

	public ItemList Item
	{
		get
		{
			return item;
		}
		set
		{
			item = value;
		}
	}

	public int Qua
	{
		get
		{
			return quantity;
		}
		set
		{
			quantity = value;
		}
	}

	public DropPerItem()
	{
	}

	public DropPerItem(int per, ItemList item, int quantity)
	{
		this.per = per;
		this.item = item;
		this.quantity = quantity;
	}
}
