using System;
using System.Collections.Generic;
using UnityEngine;

public class RecommendWearList : DataClassBase
{
	[Serializable]
	public class InnerClass
	{
		[SerializeField]
		private string m_NameKey = string.Empty;

		[SerializeField]
		private List<WearAccessoryInfo> m_WearList = new List<WearAccessoryInfo>();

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

		public List<WearAccessoryInfo> WearList
		{
			get
			{
				return m_WearList;
			}
			set
			{
				m_WearList = value;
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
