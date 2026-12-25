using System;
using UnityEngine;

public class QuizDefine : DataClassBase
{
	[Serializable]
	public class Param
	{
		public string Difficulty;

		public int StartLevel;

		public int StopLevel;

		public int Freq;

		public int TotalRatio;

		public int[] Ratio;

		public ItemList[] SpecificItems;

		public int UnlockQuestionCount;
	}

	[SerializeField]
	private Param[] m_Param;

	public Param[] Params
	{
		get
		{
			return m_Param;
		}
	}
}
