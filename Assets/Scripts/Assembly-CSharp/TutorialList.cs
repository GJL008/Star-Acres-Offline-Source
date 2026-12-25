using System;
using UnityEngine;

public class TutorialList : DataClassBase
{
	[Serializable]
	public class InnerClass
	{
		public string Name;

		public int UnlockLevel;

		public int UnlockShopLevel;

		public float Delay;

		public int AkindoShopOpen;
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
