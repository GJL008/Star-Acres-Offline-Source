using System;
using UnityEngine;

public class DynamicLabelList : DataClassBase
{
	[Serializable]
	public class InnerClass
	{
		[SerializeField]
		private string m_TextureName = string.Empty;

		[SerializeField]
		private string[] m_LabelName = new string[13];

		[SerializeField]
		private bool m_PreInstall;

		public string TextureName
		{
			get
			{
				return m_TextureName;
			}
			set
			{
				m_TextureName = value;
			}
		}

		public string[] LabelNames
		{
			get
			{
				return m_LabelName;
			}
			set
			{
				m_LabelName = value;
			}
		}

		public bool IsPreInstall
		{
			get
			{
				return m_PreInstall;
			}
			set
			{
				m_PreInstall = value;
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
