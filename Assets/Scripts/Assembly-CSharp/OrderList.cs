using System;
using UnityEngine;

public class OrderList : DataClassBase
{
	[Serializable]
	public class InnerClass
	{
		[SerializeField]
		private int m_OrderId;

		[SerializeField]
		private int m_OrderMinLevel;

		[SerializeField]
		private int m_OrderMaxLevel;

		[SerializeField]
		private int m_OrderFishMinLevel;

		[SerializeField]
		private int m_OrderFishMaxLevel;

		[SerializeField]
		private int m_OrderFlowerBedMinLevel;

		[SerializeField]
		private int m_OrderFlowerBedMaxLevel;

		[SerializeField]
		private int m_EventID;

		[SerializeField]
		private int m_ExperiencePoint;

		[SerializeField]
		private int m_Money;

		[SerializeField]
		private int m_Difficulty;

		[SerializeField]
		private ItemList m_Order_0;

		[SerializeField]
		private int m_OrderCount_0;

		[SerializeField]
		private ItemList m_Order_1;

		[SerializeField]
		private int m_OrderCount_1;

		[SerializeField]
		private ItemList m_Order_2;

		[SerializeField]
		private int m_OrderCount_2;

		[SerializeField]
		private ItemList m_Order_3;

		[SerializeField]
		private int m_OrderCount_3;

		[SerializeField]
		private ItemList m_Order_4;

		[SerializeField]
		private int m_OrderCount_4;

		[SerializeField]
		private ItemList m_Order_5;

		[SerializeField]
		private int m_OrderCount_5;

		public int OrderId
		{
			get
			{
				return m_OrderId;
			}
			set
			{
				m_OrderId = value;
			}
		}

		public int OrderMinLevel
		{
			get
			{
				return m_OrderMinLevel;
			}
			set
			{
				m_OrderMinLevel = value;
			}
		}

		public int OrderMaxLevel
		{
			get
			{
				return m_OrderMaxLevel;
			}
			set
			{
				m_OrderMaxLevel = value;
			}
		}

		public int OrderFishMinLevel
		{
			get
			{
				return m_OrderFishMinLevel;
			}
			set
			{
				m_OrderFishMinLevel = value;
			}
		}

		public int OrderFishMaxLevel
		{
			get
			{
				return m_OrderFishMaxLevel;
			}
			set
			{
				m_OrderFishMaxLevel = value;
			}
		}

		public int OrderFlowerBedMinLevel
		{
			get
			{
				return m_OrderFlowerBedMinLevel;
			}
			set
			{
				m_OrderFlowerBedMinLevel = value;
			}
		}

		public int OrderFlowerBedMaxLevel
		{
			get
			{
				return m_OrderFlowerBedMaxLevel;
			}
			set
			{
				m_OrderFlowerBedMaxLevel = value;
			}
		}

		public int EventId
		{
			get
			{
				return m_EventID;
			}
			set
			{
				m_EventID = value;
			}
		}

		public int ExperiencePoint
		{
			get
			{
				return m_ExperiencePoint;
			}
			set
			{
				m_ExperiencePoint = value;
			}
		}

		public int Money
		{
			get
			{
				return m_Money;
			}
			set
			{
				m_Money = value;
			}
		}

		public int Difficulty
		{
			get
			{
				return m_Difficulty;
			}
			set
			{
				m_Difficulty = value;
			}
		}

		public ItemList Order_0
		{
			get
			{
				return m_Order_0;
			}
			set
			{
				m_Order_0 = value;
			}
		}

		public int OrderCount_0
		{
			get
			{
				return m_OrderCount_0;
			}
			set
			{
				m_OrderCount_0 = value;
			}
		}

		public ItemList Order_1
		{
			get
			{
				return m_Order_1;
			}
			set
			{
				m_Order_1 = value;
			}
		}

		public int OrderCount_1
		{
			get
			{
				return m_OrderCount_1;
			}
			set
			{
				m_OrderCount_1 = value;
			}
		}

		public ItemList Order_2
		{
			get
			{
				return m_Order_2;
			}
			set
			{
				m_Order_2 = value;
			}
		}

		public int OrderCount_2
		{
			get
			{
				return m_OrderCount_2;
			}
			set
			{
				m_OrderCount_2 = value;
			}
		}

		public ItemList Order_3
		{
			get
			{
				return m_Order_3;
			}
			set
			{
				m_Order_3 = value;
			}
		}

		public int OrderCount_3
		{
			get
			{
				return m_OrderCount_3;
			}
			set
			{
				m_OrderCount_3 = value;
			}
		}

		public ItemList Order_4
		{
			get
			{
				return m_Order_4;
			}
			set
			{
				m_Order_4 = value;
			}
		}

		public int OrderCount_4
		{
			get
			{
				return m_OrderCount_4;
			}
			set
			{
				m_OrderCount_4 = value;
			}
		}

		public ItemList Order_5
		{
			get
			{
				return m_Order_5;
			}
			set
			{
				m_Order_5 = value;
			}
		}

		public int OrderCount_5
		{
			get
			{
				return m_OrderCount_5;
			}
			set
			{
				m_OrderCount_5 = value;
			}
		}
	}

	[SerializeField]
	private InnerClass[] m_Param;

	public InnerClass[] Param
	{
		get
		{
			return m_Param;
		}
	}

	public bool IsFishingOrder(int orderId)
	{
		InnerClass[] param = m_Param;
		foreach (InnerClass innerClass in param)
		{
			if (innerClass.OrderId == orderId)
			{
				return innerClass.OrderFishMinLevel > 0;
			}
		}
		return false;
	}

	public bool IsFlowerBedOrder(int orderId)
	{
		InnerClass[] param = m_Param;
		foreach (InnerClass innerClass in param)
		{
			if (innerClass.OrderId == orderId)
			{
				return 0 < innerClass.OrderFlowerBedMinLevel;
			}
		}
		return false;
	}
}
