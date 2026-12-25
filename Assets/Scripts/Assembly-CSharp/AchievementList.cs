using System;
using UnityEngine;

public class AchievementList : DataClassBase
{
	[Serializable]
	public class InnerClass
	{
		[SerializeField]
		private int m_ID;

		[SerializeField]
		private string m_AchievementName = string.Empty;

		[SerializeField]
		private bool m_IsSupportsUnlock;

		[SerializeField]
		private int m_Count;

		[SerializeField]
		private string m_AchievementID = string.Empty;

		public int ID
		{
			get
			{
				return m_ID;
			}
			set
			{
				m_ID = value;
			}
		}

		public string AchievementName
		{
			get
			{
				return m_AchievementName;
			}
			set
			{
				m_AchievementName = value;
			}
		}

		public bool IsSupportsUnlock
		{
			get
			{
				return m_IsSupportsUnlock;
			}
			set
			{
				m_IsSupportsUnlock = value;
			}
		}

		public int Count
		{
			get
			{
				return m_Count;
			}
			set
			{
				m_Count = value;
			}
		}

		public string AchievementID
		{
			get
			{
				return m_AchievementID;
			}
			set
			{
				m_AchievementID = value;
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
