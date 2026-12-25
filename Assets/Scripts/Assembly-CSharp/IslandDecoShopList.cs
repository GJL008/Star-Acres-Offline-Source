using System;
using UnityEngine;

public class IslandDecoShopList : DataClassBase
{
	[Serializable]
	public class InnerClass
	{
		[SerializeField]
		private string m_DecoPrefabName = string.Empty;

		[SerializeField]
		private string m_DecoSpriteName = string.Empty;

		[SerializeField]
		private string m_NameKey = string.Empty;

		[SerializeField]
		private string m_DescriptionKey = string.Empty;

		[SerializeField]
		private int m_Price;

		[SerializeField]
		private bool m_IsRubby;

		[SerializeField]
		private int m_TimeMin;

		public string DecoPrefabName
		{
			get
			{
				return m_DecoPrefabName;
			}
			set
			{
				m_DecoPrefabName = value;
			}
		}

		public string DecoSpriteName
		{
			get
			{
				return m_DecoSpriteName;
			}
			set
			{
				m_DecoSpriteName = value;
			}
		}

		public string NameKey
		{
			get
			{
				return m_NameKey;
			}
			set
			{
				m_NameKey = value;
			}
		}

		public string DescriptionKey
		{
			get
			{
				return m_DescriptionKey;
			}
			set
			{
				m_DescriptionKey = value;
			}
		}

		public int Price
		{
			get
			{
				return m_Price;
			}
			set
			{
				m_Price = value;
			}
		}

		public bool IsRubby
		{
			get
			{
				return m_IsRubby;
			}
			set
			{
				m_IsRubby = value;
			}
		}

		public int TimeMin
		{
			get
			{
				return m_TimeMin;
			}
			set
			{
				m_TimeMin = value;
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
