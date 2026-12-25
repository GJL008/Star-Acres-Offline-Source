using System;
using UnityEngine;

public class RandomNyankoNameList : DataClassBase
{
	[Serializable]
	public class InnerClass
	{
		[SerializeField]
		private string m_WearNameKey = string.Empty;

		public string StringKey
		{
			get
			{
				return m_WearNameKey;
			}
			set
			{
				m_WearNameKey = value;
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
