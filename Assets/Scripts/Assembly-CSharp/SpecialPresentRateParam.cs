using System;
using System.Collections.Generic;
using UnityEngine;

public class SpecialPresentRateParam : DataClassBase
{
	[Serializable]
	public class InnerClass
	{
		[SerializeField]
		private ItemList m_ItemName = ItemList.NONE;

		[SerializeField]
		private List<float> m_RateList;

		[SerializeField]
		private List<float> m_MinCountList;

		[SerializeField]
		private List<float> m_MaxCountList;

		public ItemList ItemName
		{
			get
			{
				return m_ItemName;
			}
			set
			{
				m_ItemName = value;
			}
		}

		public List<float> RateList
		{
			get
			{
				return m_RateList;
			}
			set
			{
				m_RateList = value;
			}
		}

		public List<float> MinCountList
		{
			get
			{
				return m_MinCountList;
			}
			set
			{
				m_MinCountList = value;
			}
		}

		public List<float> MaxCountList
		{
			get
			{
				return m_MaxCountList;
			}
			set
			{
				m_MaxCountList = value;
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
