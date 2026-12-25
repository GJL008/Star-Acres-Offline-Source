using UnityEngine;

public class QuizWindow : MonoBehaviour
{
	[SerializeField]
	private GameObject balloon;

	[SerializeField]
	private Collider collider;

	private QuizController controller;

	private QuizList.Quiz quiz;

	private ItemList incentiveItem;

	private int incentiveParam;

	public string QuizDifficuly { get; private set; }

	private void Awake()
	{
		balloon.SetActive(false);
		collider.enabled = false;
	}

	public static void CheckTap(GameObject obj)
	{
		QuizWindow component = obj.GetComponent<QuizWindow>();
		if ((bool)component)
		{
			component._Tap();
		}
	}

	private void _Tap()
	{
		QuizPanel.SetQuiz(this, quiz, incentiveItem, incentiveParam);
		UIController.OpenDialog("QuizPanel");
	}

	public void SetQuestion(QuizController controller, string difficuly, QuizList.Quiz quiz, ItemList incentive, int incentiveParam)
	{
		this.quiz = quiz;
		this.controller = controller;
		QuizDifficuly = difficuly;
		incentiveItem = incentive;
		this.incentiveParam = incentiveParam;
		_OpenBalloon();
	}

	private void _OpenBalloon()
	{
		collider.enabled = true;
		balloon.SetActive(true);
	}

	public void Answer(QuizController.Answer answer)
	{
		controller.Release(this, answer);
		quiz = null;
	}

	public void CloseBalloon()
	{
		collider.enabled = false;
		balloon.SetActive(false);
	}

	private void OnEnable()
	{
		QuizController.RegisterWindow(this);
	}

	private void OnDisable()
	{
		if (quiz != null)
		{
			controller.Release(this, QuizController.Answer.Cancel);
		}
		QuizController.UnregisterWindow(this);
	}
}
