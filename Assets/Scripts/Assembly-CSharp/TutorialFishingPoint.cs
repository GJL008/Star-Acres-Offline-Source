using UnityEngine;

public class TutorialFishingPoint : MonoBehaviour
{
	[SerializeField]
	public Vector3[] Routes;

	[SerializeField]
	public Float fishingFloat;

	[SerializeField]
	public FishingRod rod;

	[SerializeField]
	public FishingLine line;

	[SerializeField]
	public Character cat;

	[SerializeField]
	public Vector3 fishingPoint;

	public void Awake()
	{
		cat.SetStartState(CharacterState.TutorialFishing, this);
	}

	public void SummonCat()
	{
		CharacterState_TutorialFishing stateClass = cat.GetStateClass<CharacterState_TutorialFishing>();
		if (stateClass != null)
		{
			stateClass.Reset();
		}
		cat.Restart();
	}

	public void StartFishing()
	{
		cat.GetStateClass<CharacterState_TutorialFishing>().StartFishing();
	}

	public void Reset()
	{
		fishingFloat.gameObject.SetActive(false);
		line.gameObject.SetActive(false);
		cat.Stop();
	}

	private void OnDestroy()
	{
		cat.Destroy();
	}
}
