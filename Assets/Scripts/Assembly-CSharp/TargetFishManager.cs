using UnityEngine;

public class TargetFishManager : MonoBehaviour
{
	public enum FishStatus
	{
		NONE = -1,
		ESCAPE = 0
	}

	public static FishStatus m_FishStatus;

	private void Start()
	{
	}

	private void Update()
	{
		if (m_FishStatus == FishStatus.ESCAPE)
		{
			Escape();
		}
	}

	public void SetState()
	{
	}

	private void Escape()
	{
		base.gameObject.SetActive(true);
	}
}
