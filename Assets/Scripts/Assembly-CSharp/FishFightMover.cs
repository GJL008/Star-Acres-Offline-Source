using UnityEngine;

public class FishFightMover : MonoBehaviour
{
	private FishingCircle2 m_FishingCircle;

	public float m_NextWeight;

	public Character character;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void SetUp(FishingCircle2 fishingCircle)
	{
		m_FishingCircle = fishingCircle;
		base.transform.Find("Ripple").gameObject.SetActive(true);
		base.enabled = true;
	}

	public void FishingWin()
	{
	}

	private void _DestroyFish()
	{
		if (FishingController.m_TargetFish != null)
		{
			Object.Destroy(FishingController.m_TargetFish.gameObject);
		}
		FishingController.m_TargetFish = null;
	}

	public void FishingLose()
	{
		NotifyEscapeFish();
		base.transform.Find("Ripple").GetComponent<LegacyParticleEmitter>().emit = false;
		_DestroyFish();
	}

	public void NotifyCatchFish()
	{
		CharacterState_Fishing stateClass = character.GetStateClass<CharacterState_Fishing>();
		if (stateClass != null)
		{
			stateClass.CatchFish();
		}
	}

	private void NotifyEscapeFish()
	{
		CharacterState_Fishing stateClass = character.GetStateClass<CharacterState_Fishing>();
		if (stateClass != null)
		{
			stateClass.EscapeFish();
		}
	}
}
