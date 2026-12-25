using System.Collections.Generic;

public class PKidsParameterBase
{
	public const float ORDER_PKIDSCOIN_RATE = 1f;

	public static List<DropPerItem> ORDER_PKIDSCOIN_TYPE_RATE = new List<DropPerItem>
	{
		new DropPerItem(5, ItemList.PKIDSCOIN, 9),
		new DropPerItem(10, ItemList.PKIDSCOIN, 10),
		new DropPerItem(15, ItemList.PKIDSCOIN, 12),
		new DropPerItem(10, ItemList.PKIDSCOIN, 14),
		new DropPerItem(20, ItemList.PKIDSCOIN, 15),
		new DropPerItem(10, ItemList.PKIDSCOIN, 16),
		new DropPerItem(15, ItemList.PKIDSCOIN, 18),
		new DropPerItem(10, ItemList.PKIDSCOIN, 19),
		new DropPerItem(5, ItemList.PKIDSCOIN, 20)
	};
}
