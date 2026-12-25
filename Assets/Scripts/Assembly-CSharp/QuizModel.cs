using System;
using System.Collections.Generic;

[Serializable]
public class QuizModel
{
	[Serializable]
	public class QuestionDefine : IComparable<QuestionDefine>
	{
		public int NextQuestionTimeHigh;

		public int NextQuestionTimeLow;

		public string Difficulty = string.Empty;

		public long NextQuestionTime
		{
			get
			{
				return ((long)NextQuestionTimeHigh << 32) + (uint)NextQuestionTimeLow;
			}
			set
			{
				NextQuestionTimeLow = (int)(value & 0xFFFFFFFFu);
				NextQuestionTimeHigh = (int)(value >> 32);
			}
		}

		public int CompareTo(QuestionDefine right)
		{
			long num = NextQuestionTime - right.NextQuestionTime;
			return (num != 0L) ? ((num >= 0) ? 1 : (-1)) : 0;
		}
	}

	public List<QuestionDefine> DefList;
}
