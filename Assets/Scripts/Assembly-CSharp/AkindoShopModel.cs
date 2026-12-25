using System;
using System.Collections.Generic;

[Serializable]
public class AkindoShopModel
{
	public List<int> box_item_list = new List<int>();

	public Dictionary<int, int> box_item_list2 = new Dictionary<int, int>();

	public Dictionary<string, int> box_item_list3 = new Dictionary<string, int>();

	public List<int> unlocked_shop_item_list = new List<int>();

	public List<int> new_shop_item_list = new List<int>();
}
