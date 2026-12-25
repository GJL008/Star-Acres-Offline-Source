using System;
using UnityEngine;

public class ItemPriceList : DataClassBase
{
	[Serializable]
	public class InnerClass
	{
		[SerializeField]
		private int m_ObjectId;

		[SerializeField]
		private ItemList m_ObjectName;

		[SerializeField]
		private bool m_EnablePhasePrice;

		[SerializeField]
		private int m_EnablePriceCount;

		[SerializeField]
		private int[] m_Coin;

		[SerializeField]
		private int[] m_Ruby;

		[SerializeField]
		private int[] m_EventCurrency;

		public int ObjectId
		{
			get
			{
				return m_ObjectId;
			}
			set
			{
				m_ObjectId = value;
			}
		}

		public ItemList ObjectName
		{
			get
			{
				return m_ObjectName;
			}
			set
			{
				m_ObjectName = value;
			}
		}

		public bool EnablePhasePrice
		{
			get
			{
				return m_EnablePhasePrice;
			}
			set
			{
				m_EnablePhasePrice = value;
			}
		}

		public int EnablePriceCount
		{
			get
			{
				return m_EnablePriceCount;
			}
			set
			{
				m_EnablePriceCount = value;
			}
		}

		public int[] Coin
		{
			get
			{
				return m_Coin;
			}
			set
			{
				m_Coin = value;
			}
		}

		public int[] Ruby
		{
			get
			{
				return m_Ruby;
			}
			set
			{
				m_Ruby = value;
			}
		}

		public int[] EventCurrency
		{
			get
			{
				return m_EventCurrency;
			}
			set
			{
				m_EventCurrency = value;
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
}
