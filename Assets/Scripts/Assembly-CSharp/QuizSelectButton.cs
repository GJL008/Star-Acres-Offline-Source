using UnityEngine;

public class QuizSelectButton : MonoBehaviour
{
	[SerializeField]
	private ItemIconSprite icon;

	[SerializeField]
	private new TextMeshHelper name;

	public QuizController.Answer Answer;

	public void SetParam(QuizController.Answer answer, ItemList item)
	{
		icon.SetSprite(item);
		name.SetTextByKeyString(item.ToString(), true, string.Empty);
		Answer = answer;
	}
}
