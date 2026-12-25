using UnityEngine;

public class TutorialAnime_Feedstuff : TutorialAnimeBase
{
	public exSpriteAnimation[] chickens;

	public GameObject wheatIcon;

	public TextMesh counter1;

	public TextMesh counter2;

	public GameObject popupIcon;

	private int counter = 8;

	private readonly string hungry = "chicken_hungry";

	private readonly string wait = "chicken_wait";

	protected override void Awake()
	{
		for (int i = 0; i < chickens.Length; i++)
		{
			AddAnimalJumpTarget(chickens[i].gameObject);
		}
	}

	protected override void ResetAnimation()
	{
		base.ResetAnimation();
		counter = 4;
		TextMesh textMesh = counter1;
		string text = "4";
		counter2.text = text;
		textMesh.text = text;
		chickens[0].Play(wait);
		for (int i = 1; i < chickens.Length; i++)
		{
			chickens[i].Play(hungry);
		}
		wheatIcon.SetActive(false);
		popupIcon.SetActive(true);
	}

	private void Action(int i)
	{
		chickens[i].Play(wait);
		JumpAnimal(i);
		TextMesh textMesh = counter1;
		string text = string.Empty + --counter;
		counter2.text = text;
		textMesh.text = text;
		CreateUseItemAnimation(chickens[i].transform.position, ItemList.WHEAT, base.transform);
	}

	private void ActiveWheatIcon()
	{
		popupIcon.SetActive(false);
		wheatIcon.SetActive(true);
		EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.PopUpTap);
	}
}
