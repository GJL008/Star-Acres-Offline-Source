using System;
using UnityEngine;

public class HarvestItemList : DataClassBase
{
	[Serializable]
	public class InnerClass
	{
		[SerializeField]
		private string m_ObjectName = string.Empty;

		[SerializeField]
		private int m_ExperiencePoint;

		[SerializeField]
		private int m_Money;

		[SerializeField]
		private float m_WaitTime;

		public string ObjectName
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

		public float WaitTime
		{
			get
			{
				return m_WaitTime;
			}
			set
			{
				m_WaitTime = value;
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
