using UnityEngine;

public class EventBoard : MonoBehaviour
{
	private const string ANIMATION_NAME = "EventBoardLoop";

	[SerializeField]
	private GameObject m_EventBoardSprites;

	[SerializeField]
	private GameObject m_SignBoard;

	[SerializeField]
	private GameObject m_Images;

	[SerializeField]
	private GameObject m_Collider;

	[SerializeField]
	private GameObject m_Particle;

	[SerializeField]
	private GameObject m_Hand;

	private Vector3 m_DefaultPosition = Vector3.zero;

	private Vector3 m_DefaultScale = Vector3.one;

	private bool m_IsParticleEnable;

	private void Update()
	{
		if (!FriendIslandController.In() && EventController.IS_EVENT_BOARD_ENABLE && (EventController.IsFlowerPointEventBoardEnable() || EventController.IsExplorerPointEventBoardEnable()))
		{
			EnabledAll();
		}
		else
		{
			DisableAll();
		}
	}

	public void EnableAchieveAction()
	{
		m_IsParticleEnable = true;
		m_Particle.SetActive(true);
		GetComponent<Animation>().Play("EventBoardLoop");
	}

	public void TapAction()
	{
		GameCamera.Move(base.transform.position);
		EventObjectsController.I.DisableBoardHand();
		EventObjectsController.I.HideBalloon();
		DisableAchieveAction();
		ExplorerPointEventSaveModel saveData = ExplorerPointEventController.I.m_SaveData;
		Debug.Log("@@@ Key : " + saveData.key + " Point : " + saveData.point + " Count : " + saveData.count);
		EventNewsDialog dialog = UIController.GetDialog<EventNewsDialog>("DialogEventNews");
		WebRequest.sInstance.setExplorerPointEventParameters(dialog, saveData.key, saveData.point, saveData.count, (ExplorerPointEventRecvModel result) =>
		{
			dialog.EnableLoadWebPage();
			Debug.Log("Success Request");
		}, () =>
		{
			Debug.Log("Failed Request");
		});
		UIController.sInstance.OpenEventNewsDialog(EventController.EXPLORER_POINT_EVENT.url);
	}

	public void DisableAchieveAction()
	{
		m_IsParticleEnable = false;
		m_Particle.SetActive(false);
		GetComponent<Animation>().Stop("EventBoardLoop");
		m_EventBoardSprites.transform.localPosition = m_DefaultPosition;
		m_EventBoardSprites.transform.localScale = m_DefaultScale;
	}

	private void EnabledAll()
	{
		m_SignBoard.SetActive(true);
		m_Images.SetActive(true);
		m_Collider.SetActive(true);
		m_Particle.SetActive(m_IsParticleEnable);
		m_Hand.SetActive(EventObjectsController.I.IsBoardHandEnable());
	}

	private void DisableAll()
	{
		m_SignBoard.SetActive(false);
		m_Images.SetActive(false);
		m_Collider.SetActive(false);
		m_Particle.SetActive(false);
		m_Hand.SetActive(false);
	}
}
