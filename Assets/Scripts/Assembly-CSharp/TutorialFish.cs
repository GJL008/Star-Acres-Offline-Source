using UnityEngine;

public class TutorialFish : MonoBehaviour
{
	[SerializeField]
	public FishShadow shadow;

	private void Start()
	{
		shadow.Setup();
		shadow.SetAnime(FishShadow.AnimeType.stay);
	}
}
