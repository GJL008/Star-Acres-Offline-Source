using System.Collections.Generic;

public static class FunassyiParameterBase
{
	public const float PEARTREE_BEAR_PEARFUNASSYI_RATE = 0f;

	public const float FUNASSYIMOLE_APPER_RATE = 0f;

	public const int FUNASSYIMOLE_TERM_OF_MIN = 360;

	public const int MAX_FUNASSYIMOLE_COUNT = 1;

	public const int MAX_FUNASSYIMOLE_COUNT_IN_TERM = 3;

	public const int FUNASSYIMOLE_REAPPER_TIME = 180;

	public const float FUNASSYIMOLE_DROP_PEARFUNASSYI_RATE = 0.1f;

	public const float FUNASSYIBIGMOLE_APPER_RATE = 0f;

	public const int FUNASSYIBIGMOLE_PEARFUNASSYI_RATIO = 10;

	public const int FUNASSYIBIGMOLE_MAX_COUNT = 5;

	public const float ORDER_PEARFUNASSYI_RATE = 1f;

	public static List<DropPerItem> PEARTREE_BEAR_PEARFUNASSYI_TYPE_RATE = new List<DropPerItem>
	{
		new DropPerItem(641, ItemList.PEARFUNASSYI, 0),
		new DropPerItem(180, ItemList.PEARFUNASSYI, 0),
		new DropPerItem(90, ItemList.PEARFUNASSYI, 0),
		new DropPerItem(45, ItemList.PEARFUNASSYI, 0),
		new DropPerItem(23, ItemList.PEARFUNASSYI, 0),
		new DropPerItem(11, ItemList.PEARFUNASSYI, 0),
		new DropPerItem(6, ItemList.PEARFUNASSYI, 0),
		new DropPerItem(3, ItemList.PEARFUNASSYI, 0),
		new DropPerItem(1, ItemList.PEARFUNASSYI, 0)
	};

	public static List<DropPerItem> FUNASSYIMOLE_DROP_PEARFUNASSYI_TYPE_RATE = new List<DropPerItem>
	{
		new DropPerItem(1, ItemList.PEARFUNASSYI, 1)
	};

	public static List<DropPerItem> FUNASSYIBIGMOLE_DROP_PEARFUNASSYI_TYPE_RATE = new List<DropPerItem>
	{
		new DropPerItem(1, ItemList.PEARFUNASSYI, 1)
	};

	public static List<DropPerItem> ORDER_PEARFUNASSYI_TYPE_RATE = new List<DropPerItem>
	{
		new DropPerItem(5, ItemList.PEARFUNASSYI, 9),
		new DropPerItem(10, ItemList.PEARFUNASSYI, 10),
		new DropPerItem(15, ItemList.PEARFUNASSYI, 12),
		new DropPerItem(10, ItemList.PEARFUNASSYI, 14),
		new DropPerItem(20, ItemList.PEARFUNASSYI, 15),
		new DropPerItem(10, ItemList.PEARFUNASSYI, 16),
		new DropPerItem(15, ItemList.PEARFUNASSYI, 18),
		new DropPerItem(10, ItemList.PEARFUNASSYI, 19),
		new DropPerItem(5, ItemList.PEARFUNASSYI, 20)
	};
}
