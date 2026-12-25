using System.Collections.Generic;

public class LocalRubyCounter
{
	public enum HistoryType
	{
		Decoparts = 0,
		FacilityFrame = 1
	}

	public class HistoryElement
	{
		public string text;

		public int useRuby;

		public int count;
	}

	public class Histroy
	{
		public int totalRubyCount;

		public Dictionary<HistoryType, List<HistoryElement>> histories = new Dictionary<HistoryType, List<HistoryElement>>();
	}

	private class HistoryElementCompareByUseRuby : Comparer<HistoryElement>
	{
		public override int Compare(HistoryElement x, HistoryElement y)
		{
			if (x.useRuby != y.useRuby)
			{
				return x.useRuby - y.useRuby;
			}
			int num = string.Compare(x.text, y.text);
			if (num != 0)
			{
				return num;
			}
			return x.count - y.count;
		}
	}

	public static int GetLocalRubyUsed()
	{
		return _GetLocalRubyHistory(false).totalRubyCount;
	}

	public static Histroy GetLocalRubyHistory()
	{
		return _GetLocalRubyHistory(true);
	}

	private static void UpdateHistroy(Histroy history, bool detail, ItemList item, int count, bool inbox)
	{
		ItemListParam itemList = GameController.sInstance.m_ItemList;
		ItemListParam.InnerClass[] param = itemList.Param;
		int maxItem = (int)itemList.maxItem;
		int minItem = (int)itemList.minItem;
		if ((int)item < minItem || maxItem < (int)item)
		{
			return;
		}
		int rubyPrice = GameController.GetRubyPrice(item);
		if (rubyPrice <= 0)
		{
			return;
		}
		ItemListParam.InnerClass innerClass = param[(int)item];
		if (innerClass.ShopType != ShopType.DECORATION && innerClass.ShopType != ShopType.NONSEASON && innerClass.ShopType != ShopType.SEASON)
		{
			return;
		}
		if (detail)
		{
			HistoryElement historyElement = new HistoryElement();
			string text = GameString.GetString(innerClass.ObjectName.ToString());
			if (text == null)
			{
				text = GameString.GetString(innerClass.DecoType.ToString());
			}
			string text2 = text;
			text = string.Concat(text2, "(", innerClass.ObjectName, ")");
			if (inbox)
			{
				text += " in box";
			}
			historyElement.text = text;
			historyElement.useRuby = rubyPrice;
			historyElement.count = count;
			history.histories[HistoryType.Decoparts].Add(historyElement);
		}
		history.totalRubyCount += rubyPrice * count;
	}

	private static Histroy _GetLocalRubyHistory(bool detail)
	{
		Histroy histroy = new Histroy();
		List<HistoryElement> list = new List<HistoryElement>();
		List<HistoryElement> list2 = new List<HistoryElement>();
		histroy.histories.Add(HistoryType.Decoparts, list);
		histroy.histories.Add(HistoryType.FacilityFrame, list2);
		histroy.totalRubyCount = 0;
		ItemList[] array = new ItemList[27]
		{
			ItemList.FEEDMILL,
			ItemList.BAKERY,
			ItemList.DAIRY,
			ItemList.FRYER,
			ItemList.SMOKING,
			ItemList.GRILL,
			ItemList.BLENDER,
			ItemList.POT,
			ItemList.ICECREAMMAKER,
			ItemList.KITCHEN,
			ItemList.CAKEOVEN,
			ItemList.TOFUFACTORY,
			ItemList.STEAMER,
			ItemList.HAMBURGERSHOP,
			ItemList.PANCAKESHOP,
			ItemList.SMOOTHIE,
			ItemList.FISHBAITFACTORY,
			ItemList.BREADFACTORY,
			ItemList.BBQGRILL,
			ItemList.SUSHISHOP,
			ItemList.SANDWICHFACTORY,
			ItemList.ODENSTAND,
			ItemList.CHOCOLATEFACTORY,
			ItemList.FLORIST,
			ItemList.SCOOPFACTORY,
			ItemList.JEWELRYSTUDIO,
			ItemList.RYOTEI
		};
		MapGridController[] mapGrid = MapController.m_MapGrid;
		foreach (MapGridController mapGridController in mapGrid)
		{
			UpdateHistroy(histroy, detail, (ItemList)mapGridController.m_ObjectType, 1, false);
		}
		foreach (KeyValuePair<ItemList, int> item in PlayerController.sInstance.m_BoxItemList2)
		{
			UpdateHistroy(histroy, detail, item.Key, item.Value, true);
		}
		list.Sort(new HistoryElementCompareByUseRuby());
		for (int j = 0; j < array.Length; j++)
		{
			int facilityReservableCount = PlayerController.GetFacilityReservableCount(j);
			string text = GameString.GetString(array[j].ToString());
			for (int k = 3; k < facilityReservableCount; k++)
			{
				int num = ProcessingFacilityUI2.NeedRubyCountAtAddSpace(k);
				if (detail)
				{
					HistoryElement historyElement = new HistoryElement();
					historyElement.useRuby = num;
					historyElement.text = text;
					historyElement.count = 1;
					list2.Add(historyElement);
				}
				histroy.totalRubyCount += num;
			}
		}
		return histroy;
	}
}
