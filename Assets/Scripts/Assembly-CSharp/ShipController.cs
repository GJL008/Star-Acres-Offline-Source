using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShipController : Singleton<ShipController>
{
	private enum ShipState
	{
		HIDE = 0,
		ANCHORAGE = 1,
		ENTER_PORT = 2,
		START_VOYAGE = 3
	}

	public delegate void OnPushShipCallback();

	private static Dictionary<string, OnPushShipCallback> sm_OnPushShips;

	private Vector3 HIDE_POSITION = new Vector3(-4f, -44f, -30f);

	private Vector3 ANCHORAGE_POSITION = new Vector3(-43f, -19f, -30f);

	private string[] AnimationName = new string[4]
	{
		string.Empty,
		string.Empty,
		"ShipEnterPort",
		"ShipStartVoyage"
	};

	[SerializeField]
	private GameObject m_ShipObject;

	[SerializeField]
	private SailorCatLoopAnimation m_SailorCat;

	[SerializeField]
	private Transform m_CameraAnchor;

	private Transform m_CachedTrans;

	private Transform m_ShipCachedTrans;

	private ShipState m_CurrentState;

	private Action m_OnFinishEnterPort;

	private Action m_OnReachRelayPointVoyage;

	private Action m_OnFinishVoyage;

	[SerializeField]
	private Vector3[] WaveMotion = new Vector3[2]
	{
		new Vector3(0f, -0.25f, 0f),
		new Vector3(0f, -0.5f, 0f)
	};

	protected override void Initialize()
	{
	}

	private void Awake()
	{
		base.transform.localPosition = HIDE_POSITION;
		m_CachedTrans = base.transform;
		m_ShipCachedTrans = m_ShipObject.transform;
		sm_OnPushShips = new Dictionary<string, OnPushShipCallback>();
		sm_OnPushShips.Clear();
	}

	private void Start()
	{
		StartBobbing();
	}

	private void Update()
	{
		switch (m_CurrentState)
		{
		case ShipState.ANCHORAGE:
		case ShipState.ENTER_PORT:
		case ShipState.START_VOYAGE:
			if (GetComponent<Animation>().IsPlaying(AnimationName[2]))
			{
				m_CurrentState = ShipState.ENTER_PORT;
				break;
			}
			if (GetComponent<Animation>().IsPlaying(AnimationName[3]))
			{
				m_CurrentState = ShipState.START_VOYAGE;
				break;
			}
			m_CurrentState = ShipState.ANCHORAGE;
			m_CachedTrans.localPosition = ANCHORAGE_POSITION;
			break;
		case ShipState.HIDE:
			break;
		}
	}

	public static void RegisterOnPushShip(string key, OnPushShipCallback callback)
	{
		sm_OnPushShips.Add(key, callback);
	}

	public static void UnregisterOnPushShip(string key)
	{
		sm_OnPushShips.Remove(key);
	}

	public void SetEnableShip(bool isEnable)
	{
		if (isEnable)
		{
			m_CurrentState = ShipState.ANCHORAGE;
			m_CachedTrans.localPosition = ANCHORAGE_POSITION;
			m_SailorCat.StartWaitFront();
		}
		else
		{
			m_CurrentState = ShipState.HIDE;
			m_SailorCat.StartStayBack();
		}
	}

	public void StartVoyage(Action onReachRelayPoint, Action onFinish)
	{
		if (m_CurrentState == ShipState.ANCHORAGE)
		{
			FishingController.AbortFishing();
			m_CurrentState = ShipState.START_VOYAGE;
			m_OnReachRelayPointVoyage = onReachRelayPoint;
			m_OnFinishVoyage = onFinish;
			GetComponent<Animation>().Play(AnimationName[3]);
			m_SailorCat.StartGladBackLoop();
		}
	}

	public void OnReachRelayPointVoyage()
	{
		if (m_OnReachRelayPointVoyage != null)
		{
			m_OnReachRelayPointVoyage();
			m_OnReachRelayPointVoyage = null;
		}
	}

	public void OnFinishStartVoyage()
	{
		if (m_OnFinishVoyage != null)
		{
			m_OnFinishVoyage();
			m_OnFinishVoyage = null;
		}
		m_SailorCat.StartWaitFront();
	}

	public void StartEnterPort(Action onFinish)
	{
		if (m_CurrentState == ShipState.HIDE)
		{
			m_CurrentState = ShipState.ENTER_PORT;
			m_OnFinishEnterPort = onFinish;
			GetComponent<Animation>().Play(AnimationName[2]);
			m_SailorCat.StartGladBack();
		}
	}

	public void OnFinishEnterPort()
	{
		if (m_OnFinishEnterPort != null)
		{
			m_OnFinishEnterPort();
			m_OnFinishEnterPort = null;
		}
		m_SailorCat.StartWaitFront();
	}

	public void OnPushShip()
	{
		if (m_CurrentState != ShipState.ANCHORAGE)
		{
			return;
		}
		bool flag = FriendIslandController.In();
		Tutorial_InputIslandName tutorial_InputIslandName = null;
		if (!flag && !FriendIslandController.HasRegisterFinished)
		{
			tutorial_InputIslandName = TutorialController.GetTutorial<Tutorial_InputIslandName>();
			if (tutorial_InputIslandName == null)
			{
				FriendIslandController.HasRegisterFinished = true;
				AutoSave.SaveWhenNextFrame();
			}
		}
		if (FriendIslandController.HasRegisterFinished || flag)
		{
			if (flag)
			{
				Tutorial_InFriendIsland.OnTapShip();
				UIController.OpenDialog("DialogMoveFriendIsland");
			}
			else
			{
				MoveFriendIslandDialog.ClearRecommendIsland();
				EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.EnterPort);
				TouchController.m_TouchableFlag = false;
				GameCamera.StartTrackingHighSpeed(m_CameraAnchor, new Vector2(0f, 0f));
				StartVoyage(() =>
				{
					UIController.OpenDialog("DialogMoveFriendIsland");
					TouchController.m_TouchableFlag = true;
				}, () =>
				{
					GameCamera.StopTracking();
					GameCamera.InstantMove(GameCamera.POSITION_SEASIDE);
				});
			}
		}
		else
		{
			tutorial_InputIslandName.ResumeInputIslandName();
		}
		List<OnPushShipCallback> list = new List<OnPushShipCallback>(sm_OnPushShips.Values);
		for (int num = 0; num < list.Count; num++)
		{
			list[num]();
		}
	}

	private IEnumerator _BackToMyIsland()
	{
		yield return new WaitForSeconds(0.25f);
		FriendIslandController.BackToHome();
	}

	private void StartBobbing()
	{
		iTween.ValueTo(base.gameObject, iTween.Hash("from", 0f, "to", 1f, "time", 1.5f, "easetype", "easeInQuad", "looptype", iTween.LoopType.pingPong, "onupdate", "_Bobbing"));
	}

	private void _Bobbing(float value)
	{
		m_ShipCachedTrans.localPosition = Vector3.Lerp(WaveMotion[0], WaveMotion[1], value);
	}
}
