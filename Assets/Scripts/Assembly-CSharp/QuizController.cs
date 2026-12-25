using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class QuizController : MonoBehaviour
{
	public enum Answer
	{
		Correct = 0,
		Incorrect = 1,
		Cancel = 2
	}

	[SerializeField]
	private QuizPanel quizPanel;

	[SerializeField]
	private QuizList quizList;

	[SerializeField]
	private QuizDefine quizDefine;

	[SerializeField]
	private int minIntervalSecond = 5;

	[SerializeField]
	private int maxIntervalSecond = 20;

	private static QuizController sInstance;

	private List<QuizModel.QuestionDefine> waitDefs = new List<QuizModel.QuestionDefine>();

	private Dictionary<string, QuizModel.QuestionDefine> questioningDefs = new Dictionary<string, QuizModel.QuestionDefine>();

	private Dictionary<string, QuizDefine.Param> difficulty2param = new Dictionary<string, QuizDefine.Param>();

	private Dictionary<string, int> unlockQuestionsTable = new Dictionary<string, int>();

	private static HashSet<QuizWindow> activeWindows = new HashSet<QuizWindow>();

	private static HashSet<QuizWindow> questioningWindows = new HashSet<QuizWindow>();

	private static QuizModel saveData = null;

	private bool initialized;

	private void Awake()
	{
		sInstance = this;
		QuizPanel.sInstance = quizPanel;
	}

	private void Start()
	{
		StartCoroutine(_SetQuestion());
	}

	private int _CountUnlockQuestion(int level, QuizList.Quiz[] questions)
	{
		int num = questions.Length;
		int num2 = 0;
		while (num > 0)
		{
			int num3 = num >> 1;
			int num4 = num2 + num3;
			if (level < questions[num4].UnlockLevel)
			{
				num = num3;
				continue;
			}
			num2 = num4 + 1;
			num = num - num3 - 1;
		}
		return num2;
	}

	private QuizList.Quiz[] _GetAllQuestions(string difficulty)
	{
		return quizList.QuizSetEachDifficulty[Array.BinarySearch(quizList.Difficulty, difficulty)].Quizzes;
	}

	private void _UpdateQuizDefine()
	{
		int level = PlayerController.GetLevel();
		difficulty2param.Clear();
		QuizDefine.Param[] array = quizDefine.Params;
		foreach (QuizDefine.Param param in array)
		{
			if (level >= param.StartLevel && param.StopLevel > level)
			{
				QuizList.Quiz[] questions = _GetAllQuestions(param.Difficulty);
				int num = _CountUnlockQuestion(level, questions);
				if (num != 0)
				{
					param.UnlockQuestionCount = num;
					difficulty2param.Add(param.Difficulty, param);
				}
			}
		}
		HashSet<string> hashSet = new HashSet<string>();
		int num2 = 0;
		while (num2 < waitDefs.Count())
		{
			string difficulty = waitDefs[num2].Difficulty;
			if (!difficulty2param.ContainsKey(difficulty))
			{
				waitDefs.RemoveAt(num2);
				continue;
			}
			hashSet.Add(difficulty);
			num2++;
		}
		foreach (KeyValuePair<string, QuizDefine.Param> item in difficulty2param)
		{
			if (!hashSet.Contains(item.Key))
			{
				QuizModel.QuestionDefine questionDefine = new QuizModel.QuestionDefine();
				questionDefine.Difficulty = item.Key;
				questionDefine.NextQuestionTime = GameController.GetAfterTime(UnityEngine.Random.Range(minIntervalSecond, maxIntervalSecond));
				waitDefs.Add(questionDefine);
			}
		}
		waitDefs.Sort();
	}

	private void OnDestroy()
	{
		sInstance = null;
	}

	public void Release(QuizWindow window, Answer result)
	{
		string quizDifficuly = window.QuizDifficuly;
		questioningWindows.Remove(window);
		activeWindows.Add(window);
		QuizModel.QuestionDefine value;
		if (!questioningDefs.TryGetValue(quizDifficuly, out value))
		{
			return;
		}
		questioningDefs.Remove(quizDifficuly);
		QuizDefine.Param value2;
		if (difficulty2param.TryGetValue(quizDifficuly, out value2))
		{
			long nextQuestionTime = 0L;
			switch (result)
			{
			case Answer.Correct:
			case Answer.Incorrect:
				nextQuestionTime = GameController.GetAfterTime((long)value2.Freq * 60L);
				break;
			case Answer.Cancel:
				nextQuestionTime = GameController.GetAfterTime(UnityEngine.Random.Range(minIntervalSecond, maxIntervalSecond));
				break;
			}
			value.NextQuestionTime = nextQuestionTime;
			waitDefs.Add(value);
			waitDefs.Sort();
		}
	}

	public static void RegisterWindow(QuizWindow window)
	{
		activeWindows.Add(window);
	}

	public static void UnregisterWindow(QuizWindow window)
	{
		if (!activeWindows.Remove(window))
		{
			questioningWindows.Remove(window);
		}
	}

	private IEnumerator _SetQuestion()
	{
		yield return new WaitForSeconds(0.5f);
		while (true)
		{
			if (activeWindows.Count > 0)
			{
				QuizList.Quiz quiz;
				string difficuly;
				QuizList.Quiz question = (quiz = _GetQuestion(out difficuly));
				if (quiz != null)
				{
					QuizWindow window = activeWindows.ElementAt(UnityEngine.Random.Range(0, activeWindows.Count));
					activeWindows.Remove(window);
					ItemList incentiveItem;
					int incentiveParam;
					_SetIncentive(difficuly, out incentiveItem, out incentiveParam);
					window.SetQuestion(this, difficuly, question, incentiveItem, incentiveParam);
					questioningWindows.Add(window);
					continue;
				}
			}
			yield return new WaitForSeconds(1f);
		}
	}

	private void _SetIncentive(string difficuly, out ItemList item, out int incentiveParam)
	{
		QuizDefine.Param param = difficulty2param[difficuly];
		int num = UnityEngine.Random.Range(0, param.TotalRatio);
		int num2 = 0;
		for (num2 = 0; num2 < param.Ratio.Length - 1 && num >= param.Ratio[num2]; num2++)
		{
		}
		item = ItemList.WHEAT;
		incentiveParam = 0;
	}

	private QuizList.Quiz _GetQuestion(out string difficuly)
	{
		difficuly = null;
		if (!_IfInitialize())
		{
			return null;
		}
		long nowTime = GameController.GetNowTime();
		if (waitDefs.Count <= 0 || waitDefs[0].NextQuestionTime > nowTime)
		{
			return null;
		}
		QuizModel.QuestionDefine questionDefine = waitDefs[0];
		waitDefs.RemoveAt(0);
		QuizDefine.Param value;
		if (!difficulty2param.TryGetValue(questionDefine.Difficulty, out value))
		{
			return null;
		}
		if (value.UnlockQuestionCount == 0)
		{
			return null;
		}
		questioningDefs.Add(questionDefine.Difficulty, questionDefine);
		difficuly = questionDefine.Difficulty;
		QuizList.Quiz[] array = _GetAllQuestions(questionDefine.Difficulty);
		return array[UnityEngine.Random.Range(0, value.UnlockQuestionCount)];
	}

	public static void OnLevelUp()
	{
		if (!(sInstance == null))
		{
			sInstance._UpdateQuizDefine();
		}
	}

	public static QuizModel GetDefaultSaveData()
	{
		QuizModel quizModel = new QuizModel();
		quizModel.DefList = new List<QuizModel.QuestionDefine>();
		return quizModel;
	}

	public static QuizModel GetSaveData()
	{
		if (sInstance == null)
		{
			if (saveData != null)
			{
				return saveData;
			}
			return GetDefaultSaveData();
		}
		List<QuizModel.QuestionDefine> list = new List<QuizModel.QuestionDefine>();
		list.AddRange(sInstance.waitDefs);
		list.AddRange(sInstance.questioningDefs.Values);
		saveData.DefList = list;
		return saveData;
	}

	public static void LoadSaveData(QuizModel data)
	{
		if (data == null)
		{
			data = GetDefaultSaveData();
		}
		saveData = data;
	}

	private bool _IfInitialize()
	{
		if (initialized)
		{
			return true;
		}
		if (saveData == null)
		{
			return false;
		}
		waitDefs = new List<QuizModel.QuestionDefine>(saveData.DefList);
		waitDefs.Sort();
		_UpdateQuizDefine();
		initialized = true;
		return true;
	}
}
