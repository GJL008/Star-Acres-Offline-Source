using System;
using UnityEngine;

public class RandomIslandNameList : DataClassBase
{
	[Serializable]
	public class InnerClass
	{
		[SerializeField]
		private int m_KeyIndex;

		[SerializeField]
		private string m_StringKey = string.Empty;

		public int KeyIndex
		{
			get
			{
				return m_KeyIndex;
			}
			set
			{
				m_KeyIndex = value;
			}
		}

		public string StringKey
		{
			get
			{
				return m_StringKey;
			}
			set
			{
				m_StringKey = value;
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
