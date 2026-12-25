using System;
using System.Collections.Generic;
using UnityEngine;

public class CharaAnimeOptionParam : DataClassBase
{
	[Serializable]
	public class InnerClass
	{
		[SerializeField]
		private string m_AnimeName;

		[SerializeField]
		private List<OptionParts> m_OptionParts = new List<OptionParts>();

		public string AnimeName
		{
			get
			{
				return m_AnimeName;
			}
			set
			{
				m_AnimeName = value;
			}
		}

		public List<OptionParts> OptionParts
		{
			get
			{
				return m_OptionParts;
			}
			set
			{
				m_OptionParts = value;
			}
		}
	}

	[Serializable]
	public class OptionParts
	{
		[SerializeField]
		private string m_OptionName;

		[SerializeField]
		private int m_OptionOrderIndex;

		public string OptionName
		{
			get
			{
				return m_OptionName;
			}
			set
			{
				m_OptionName = value;
			}
		}

		public int OptionOrderIndex
		{
			get
			{
				return m_OptionOrderIndex;
			}
			set
			{
				m_OptionOrderIndex = value;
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
