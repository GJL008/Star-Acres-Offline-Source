using UnityEngine;

public class QuizPanel : DialogBase
{
	private enum Page
	{
		None = 0,
		Question = 1,
		Correct = 2,
		Incorrect = 3,
		Incentive = 4
	}

	public new static QuizPanel sInstance;

	[SerializeField]
	private ItemIconSprite QuestionItem;

	[SerializeField]
	private TextMeshHelper QuestionText;

	[SerializeField]
	private QuizSelectButton[] SelectButton4;

	[SerializeField]
	private TextMeshHelper CorrectText;

	[SerializeField]
	private TextMeshHelper IncentiveItemText;

	[SerializeField]
	private GameObject questionPage;

	[SerializeField]
	private GameObject correctPage;

	[SerializeField]
	private GameObject incorrectPage;

	[SerializeField]
	private GameObject incentivePage;

	[SerializeField]
	private GameObject nextButton;

	private Page currentPage = Page.Question;

	private Page beforePage;

	private QuizWindow window;

	[SerializeField]
	private ItemList incentiveItem;

	[SerializeField]
	private int incentiveParam;

	private new void Awake()
	{
		sInstance = this;
	}

	protected override void StartOpen()
	{
		currentPage = Page.Question;
		_SetPageUI(Page.Question);
	}

	protected override void FinishClose()
	{
		window.CloseBalloon();
		window = null;
	}

	private void _SetPageUI(Page page)
	{
		bool active = false;
		bool active2 = false;
		bool active3 = false;
		bool active4 = false;
		bool active5 = false;
		switch (page)
		{
		case Page.Question:
			active = true;
			break;
		case Page.Correct:
			active2 = true;
			break;
		case Page.Incorrect:
			active3 = true;
			active5 = true;
			break;
		case Page.Incentive:
			IncentiveItemText.SetTextByKeyString(incentiveItem.ToString(), true, string.Empty);
			active4 = true;
			active5 = true;
			break;
		}
		questionPage.SetActive(active);
		correctPage.SetActive(active2);
		incorrectPage.SetActive(active3);
		incentivePage.SetActive(active4);
		nextButton.SetActive(active5);
	}

	protected override void Opened()
	{
		if (currentPage != beforePage)
		{
			_SetPageUI(currentPage);
			beforePage = currentPage;
		}
		CheckTouch();
	}

	public static void SetQuiz(QuizWindow window, QuizList.Quiz quiz, ItemList incentiveItem, int incentiveParam)
	{
		if (sInstance != null)
		{
			sInstance._SetQuiz(window, quiz, incentiveItem, incentiveParam);
		}
	}

	private void _SetQuiz(QuizWindow window, QuizList.Quiz quiz, ItemList incentiveItem, int incentiveParam)
	{
		this.window = window;
		this.incentiveItem = incentiveItem;
		this.incentiveParam = incentiveParam;
		ItemList[] array = new ItemList[SelectButton4.Length];
		array[0] = quiz.Answer;
		for (int i = 1; i < array.Length; i++)
		{
			ItemList itemList;
			while (true)
			{
				IL_0034:
				itemList = quiz.Mistakes[Random.Range(0, quiz.Mistakes.Length)];
				for (int j = 0; j < i; j++)
				{
					if (array[j] == itemList)
					{
						goto IL_0034;
					}
				}
				break;
			}
			array[i] = itemList;
		}
		for (int k = 0; k < array.Length - 1; k++)
		{
			int num = Random.Range(k, array.Length);
			ItemList itemList2 = array[k];
			array[k] = array[num];
			array[num] = itemList2;
		}
		for (int l = 0; l < SelectButton4.Length; l++)
		{
			SelectButton4[l].SetParam((array[l] != quiz.Answer) ? QuizController.Answer.Incorrect : QuizController.Answer.Correct, array[l]);
		}
		QuestionItem.SetSprite(quiz.Question);
		QuestionText.text = _CreateQuestionText(quiz);
	}

	private string _CreateQuestionText(QuizList.Quiz quiz)
	{
		string iID = "QUIZ" + (int)(quiz.Type - 1 + 1);
		string iID2 = quiz.Question.ToString() + "_r";
		return string.Format(GameString.GetString(iID), GameString.GetStringInSentence(iID2));
	}

	private void _Select(QuizSelectButton button)
	{
		window.Answer(button.Answer);
		if (button.Answer == QuizController.Answer.Correct)
		{
			EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.QuizCorrect);
			currentPage = Page.Correct;
		}
		else
		{
			EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.QuizUncorrect);
			currentPage = Page.Incorrect;
		}
	}

	public override void ButtonReleased(ButtonManager iButton)
	{
		if (iButton.name.IndexOf("Select") == 0)
		{
			_Select(iButton.GetComponent<QuizSelectButton>());
			return;
		}
		switch (iButton.name)
		{
		case "Bg":
			if (currentPage != Page.Question)
			{
				UIController.CloseDialog("QuizPanel");
			}
			break;
		case "Next":
			break;
		case "CloseButton":
			UIController.CloseDialog("QuizPanel");
			break;
		}
	}

	public override bool IsMoneyEnable()
	{
		return false;
	}
}
