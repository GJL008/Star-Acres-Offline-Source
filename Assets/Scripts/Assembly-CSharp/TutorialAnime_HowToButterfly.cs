using System.Collections;
using UnityEngine;

public class TutorialAnime_HowToButterfly : TutorialAnimeBase
{
	[SerializeField]
	private Transform hand;

	[SerializeField]
	private Animation[] tutorialSeeds;

	[SerializeField]
	private float seedTimeDistance = 0.2f;

	protected override void Awake()
	{
		base.Awake();
	}

	protected override void ResetAnimation()
	{
		base.ResetAnimation();
	}

	public void ActiveFlowerSeeds()
	{
		StartCoroutine(_ActiveFlowerSeeds());
	}

	public IEnumerator _ActiveFlowerSeeds()
	{
		tutorialSeeds[0].gameObject.SetActive(true);
		tutorialSeeds[1].gameObject.SetActive(true);
		tutorialSeeds[2].gameObject.SetActive(true);
		tutorialSeeds[3].gameObject.SetActive(true);
		tutorialSeeds[4].gameObject.SetActive(true);
		tutorialSeeds[0].Play("ApperFlowerSeed1");
		tutorialSeeds[1].Play("ApperFlowerSeed2");
		tutorialSeeds[2].Play("ApperFlowerSeed3");
		tutorialSeeds[3].Play("ApperFlowerSeed4");
		tutorialSeeds[4].Play("ApperFlowerSeed5");
		yield return new WaitForSeconds(seedTimeDistance);
		tutorialSeeds[0].gameObject.SetActive(false);
		tutorialSeeds[1].gameObject.SetActive(false);
		tutorialSeeds[2].gameObject.SetActive(false);
		tutorialSeeds[3].gameObject.SetActive(false);
		tutorialSeeds[4].gameObject.SetActive(false);
	}
}
