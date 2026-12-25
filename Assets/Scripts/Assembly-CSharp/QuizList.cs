using System;
using UnityEngine;

public class QuizList : DataClassBase
{
	[Serializable]
	public class Quiz
	{
		public int UnlockLevel;

		public QuizType Type;

		public ItemList Question;

		public ItemList Answer;

		public ItemList[] Mistakes;
	}

	[Serializable]
	public class QuizSet
	{
		public Quiz[] Quizzes;
	}

	[SerializeField]
	public QuizSet[] QuizSetEachDifficulty;

	[SerializeField]
	public string[] Difficulty;
}
