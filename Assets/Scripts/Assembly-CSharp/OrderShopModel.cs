using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class OrderShopModel
{
	[Serializable]
	public class VisitorData
	{
		public int OrderId;

		public float x;

		public float y;

		public float z;

		public Color CatColor = default(Color);

		public List<string> OptionList = new List<string>();

		public Color FlowerColor = default(Color);

		public List<SpecialPresent> SpecialItems = new List<SpecialPresent>();
	}

	[Serializable]
	public class SpecialPresent
	{
		public int ItemId;

		public int ItemCount;

		public bool HideIcon;
	}

	[Serializable]
	public class Funa
	{
		public int id;

		public float x;

		public float y;

		public float z;

		public List<SpecialPresent> specialItems = new List<SpecialPresent>();
	}

	[Serializable]
	public class EventVisitor
	{
		public int OrderId;

		public float x;

		public float y;

		public float z;

		public List<SpecialPresent> SpecialItems = new List<SpecialPresent>();
	}

	public int max_shop_lv = -1;

	public int shop_exp;

	public bool opened;

	public Dictionary<int, int> yet_count_item = new Dictionary<int, int>();

	public Dictionary<string, int> yet_count_item2 = new Dictionary<string, int>();

	public string special_order_visit_date = string.Empty;

	public List<string> wait_time_list = new List<string>();

	public List<string> wft = new List<string>();

	public List<string> wfm = new List<string>();

	public List<string> wgt = new List<string>();

	public List<string> wgm = new List<string>();

	public List<string> wmt = new List<string>();

	public List<string> wmm = new List<string>();

	public List<VisitorData> visitor_data = new List<VisitorData>();

	public List<Funa> funa = new List<Funa>();

	public List<EventVisitor> gacha = new List<EventVisitor>();

	public List<EventVisitor> mukku = new List<EventVisitor>();
}
