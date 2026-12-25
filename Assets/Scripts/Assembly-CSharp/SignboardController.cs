using UnityEngine;

public class SignboardController : MonoBehaviour
{
	public static SignboardController sInstance;

	[SerializeField]
	public GameObject m_Collider;

	[SerializeField]
	public GameObject m_Signboard;

	[SerializeField]
	public GameObject m_Particle;

	[SerializeField]
	public GameObject m_Hand;

	private Vector3 defaultPosition = new Vector3(0f, 0f, 0f);

	private Vector3 defaultScale = new Vector3(1f, 1f, 1f);

	public int NextAim = 20;

	private void Awake()
	{
		sInstance = this;
	}

	private void Update()
	{
		if (!EventController.IS_FISHING_CAMPAIGN)
		{
			SetEnabledAllChildren(false);
		}
	}

	public void SetEnabledAllChildren(bool enabled = true)
	{
		m_Collider.SetActive(enabled);
		m_Signboard.SetActive(enabled);
		SetEnabledParticle(enabled);
		SetHand(enabled);
	}

	public void SetEnableAchievementObject(bool enabled)
	{
		if (enabled)
		{
			SetEnabledParticle();
			GetComponent<Animation>().Play("FishingSignboradLoop");
		}
		else
		{
			SetEnabledParticle(false);
			GetComponent<Animation>().Stop("FishingSignboradLoop");
			SetSignBoardDefault();
		}
	}

	public void SetEnabledParticle(bool enabled = true)
	{
		m_Particle.SetActive(enabled);
	}

	public void SetHand(bool enabled = true)
	{
		if (enabled)
		{
			m_Hand.SetActive(!FishingController.GetFishingEventModel().finishTutorialTouch);
		}
	}

	public void TapAction()
	{
		FishingController.FinishEventTouchSignBoard();
		FishingController.FinishEventCameraMove();
		SetHand();
		if (GetComponent<Animation>().IsPlaying("FishingSignboradLoop"))
		{
			GetComponent<Animation>().Stop();
			SetEnabledParticle(false);
		}
		SetSignBoardDefault();
		FishingModel.Event fishingEventModel = FishingController.GetFishingEventModel();
		Debug.Log("Version:" + fishingEventModel.number + ", length:" + fishingEventModel.length + ", count:" + fishingEventModel.count);
		EventNewsDialog dialog = UIController.GetDialog<EventNewsDialog>("DialogEventNews");
		WebRequest.sInstance.setFishingEventParameters(dialog, fishingEventModel.number, Mathf.FloorToInt(fishingEventModel.length), fishingEventModel.count, (FishingEventModel result) =>
		{
			dialog.EnableLoadWebPage();
			Debug.Log("Success Request");
		}, () =>
		{
			Debug.Log("Failed Request");
		});
		UIController.sInstance.OpenEventNewsDialog();
	}

	public void SetSignBoardDefault()
	{
		m_Signboard.transform.localPosition = defaultPosition;
		m_Signboard.transform.localScale = defaultScale;
	}
}
