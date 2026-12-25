using UnityEngine;

public class TutorialAnime_HowToFishing : TutorialAnimeBase
{
	[SerializeField]
	private Transform hand;

	[SerializeField]
	private TutorialFishingPoint tutorialFishingPoint;

	[SerializeField]
	private GameObject[] tutorialFishes;

	protected override void Awake()
	{
		base.Awake();
	}

	protected override void ResetAnimation()
	{
		base.ResetAnimation();
		tutorialFishingPoint.Reset();
		GameObject[] array = tutorialFishes;
		foreach (GameObject gameObject in array)
		{
			gameObject.SetActive(true);
		}
	}

	public void SummonCat()
	{
		tutorialFishingPoint.SummonCat();
	}

	public void StartFishing()
	{
		tutorialFishingPoint.StartFishing();
	}
}
