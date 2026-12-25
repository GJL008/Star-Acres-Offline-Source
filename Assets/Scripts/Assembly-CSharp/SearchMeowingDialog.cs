using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public class SearchMeowingDialog : DialogBase
{
	[Serializable]
	internal class CState
	{
		internal enum SearchMeowingState
		{
			Search = 0,
			ShowList = 1,
			Request = 2,
			LocationError = 3,
			Max = 4
		}

		[SerializeField]
		private List<GameObject> m_ChangeGameObject;

		[SerializeField]
		private CCloseButton m_CloseButton;

		[SerializeField]
		private CRequestingName m_RequestName;

		private SearchMeowingState m_SearchMeowingState;

		internal SearchMeowingState STATE
		{
			get
			{
				return m_SearchMeowingState;
			}
		}

		internal void Init()
		{
			ChangeDialogState(SearchMeowingState.Search);
		}

		private void Reset()
		{
			foreach (GameObject item in m_ChangeGameObject)
			{
				item.SetActive(false);
			}
		}

		internal SearchMeowingState ChangeDialogState(SearchMeowingState type)
		{
			Reset();
			m_SearchMeowingState = type;
			int searchMeowingState = (int)m_SearchMeowingState;
			m_ChangeGameObject[searchMeowingState].SetActive(true);
			m_CloseButton.On();
			m_RequestName.ResetName();
			return m_SearchMeowingState;
		}

		internal void ChangeRequestState(string friendName)
		{
			ChangeDialogState(SearchMeowingState.Request);
			m_CloseButton.Off();
			m_RequestName.SetName(friendName);
		}

		internal void ChangeLocation()
		{
			EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.MeowConnectFailed);
			ChangeDialogState(SearchMeowingState.LocationError);
			m_CloseButton.Off();
		}

		internal void ChangeLocationError()
		{
			EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.MeowConnectFailed);
			ChangeDialogState(SearchMeowingState.LocationError);
			m_CloseButton.Off();
		}
	}

	[Serializable]
	internal class CCloseButton
	{
		[SerializeField]
		private GameObject m_CloseButton;

		public void On()
		{
			if (!m_CloseButton.activeInHierarchy)
			{
				m_CloseButton.SetActive(true);
			}
		}

		public void Off()
		{
			m_CloseButton.SetActive(false);
		}
	}

	[Serializable]
	internal class CRequestingName
	{
		[SerializeField]
		private TextMeshHelper m_MyName;

		[SerializeField]
		private TextMeshHelper m_FriendName;

		public void SetName(string friendName)
		{
			m_FriendName.SetText(friendName);
			string name = PlayerController.sInstance.m_MyIslandInfo.friendDetail.name;
			m_MyName.SetText(name);
		}

		public void ResetName()
		{
			m_MyName.SetText(string.Empty);
			m_FriendName.SetText(string.Empty);
		}
	}

	[Serializable]
	internal class CCreatelist
	{
		private const float startX = -210f;

		private const float startY = 90f;

		private const float startZ = -2f;

		private const float deltaY = -75f;

		[SerializeField]
		private Transform m_listRoot;

		[SerializeField]
		private UnityEngine.Object m_PrefabCell;

		private int index;

		private Vector3 mVec = Vector3.zero;

		internal void Init()
		{
			for (int i = 0; i < m_listRoot.childCount; i++)
			{
				Transform child = m_listRoot.GetChild(i);
				UnityEngine.Object.Destroy(child.gameObject);
			}
		}

		internal void Create(List<FriendListInfoModel> list)
		{
			mVec = new Vector3(-210f, 90f, -2f);
			index = 0;
			foreach (FriendListInfoModel item in list)
			{
				GameObject gameObject = CreateGameObject();
				gameObject.GetComponent<MeowingFriendList>().SetParam(item);
				NextPos();
			}
		}

		private GameObject CreateGameObject()
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(m_PrefabCell) as GameObject;
			gameObject.SetParent(m_listRoot);
			gameObject.SetlocalPosition(mVec);
			gameObject.name = gameObject.name.Replace("(Clone)", "_" + index);
			return gameObject;
		}

		private void NextPos()
		{
			mVec.x *= -1f;
			mVec.y = ((++index % 2 != 0) ? mVec.y : (mVec.y + -75f));
		}
	}

	[Serializable]
	internal class CMeowingButtonEffect
	{
		[SerializeField]
		private Transform m_Root;

		[SerializeField]
		private UnityEngine.Object m_PrefabMeowing;

		[SerializeField]
		private List<Color> m_Colors;

		[SerializeField]
		private Animation m_Pointer;

		private int m_SEIdx;

		private Stopwatch m_StopWatch = new Stopwatch();

		private List<SoundManager.SE> m_SEList = new List<SoundManager.SE>();

		internal void Init()
		{
			m_SEIdx = 0;
			m_SEList.Clear();
			m_SEList.Add(SoundManager.SE.MeowConnect1);
			m_SEList.Add(SoundManager.SE.MeowConnect2);
			m_SEList.Add(SoundManager.SE.MeowConnect3);
			m_SEList.Add(SoundManager.SE.MeowConnect4);
			m_SEList.Add(SoundManager.SE.MeowConnect5);
			m_StopWatch.Start();
			InitPointerZ();
		}

		private void InitPointerZ()
		{
			Transform parent = m_Pointer.transform.parent;
			Vector3 localPosition = parent.localPosition;
			localPosition.z = -5f;
			parent.localPosition = localPosition;
		}

		internal void Destroy()
		{
			m_StopWatch.Stop();
		}

		internal void CreateEffect()
		{
			EL_Singleton<SoundManager>.GetInstance().Play(SetSE());
			CreateMeowingEffect();
		}

		private SoundManager.SE SetSE()
		{
			if (m_SEList == null || m_SEList.Count == 0)
			{
				return SoundManager.SE.MeowConnect1;
			}
			m_StopWatch.Stop();
			m_SEIdx = ((m_StopWatch.ElapsedMilliseconds <= 3000) ? m_SEIdx : 0);
			m_StopWatch.Reset();
			m_StopWatch.Start();
			int sEIdx = m_SEIdx;
			m_SEIdx++;
			m_SEIdx %= m_SEList.Count;
			return m_SEList[sEIdx];
		}

		private void CreateMeowingEffect()
		{
			if (!(m_PrefabMeowing == null))
			{
				GameObject gameObject = UnityEngine.Object.Instantiate(m_PrefabMeowing) as GameObject;
				gameObject.SetParent(m_Root);
				gameObject.SetlocalOneScale();
				gameObject.SetlocalPosition(new Vector3(0f, 0f, -9f));
				gameObject.GetComponent<MeowingEffect>().SetData(SetColor());
			}
		}

		private Color SetColor()
		{
			if (m_Colors == null || m_Colors.Count == 0)
			{
				return Color.white;
			}
			int index = UnityEngine.Random.Range(0, m_Colors.Count);
			return m_Colors[index];
		}
	}

	private const string m_cSearchButton = "Button_Search";

	private const string m_cCloseButton = "CloseButton";

	private const string m_cCellButton = "Cell_";

	[SerializeField]
	private UnityEngine.Object m_PrefabLocationManager;

	[SerializeField]
	private CState m_CState = new CState();

	[SerializeField]
	private CCreatelist m_List = new CCreatelist();

	[SerializeField]
	private CMeowingButtonEffect m_MeowingButton = new CMeowingButtonEffect();

	private bool m_bSearchFlag;

	private bool m_LoopSEStop;

	private Dictionary<LocationManager.STATUS, Action> m_AfterSearching;

	private Vector3 InitPos
	{
		get
		{
			return new Vector3(0f, 0f, -380f);
		}
	}

	private new void Awake()
	{
		base.transform.localPosition = InitPos;
	}

	protected override void StartOpen()
	{
		RegistSeachingAfter();
		StateInit();
		CreateLocationManager();
		m_MeowingButton.Init();
	}

	private void StateInit()
	{
		m_CState.Init();
		m_List.Init();
		StartCoroutine(SoundEffectLoop());
	}

	private void RegistSeachingAfter()
	{
		if (m_AfterSearching == null)
		{
			m_AfterSearching = new Dictionary<LocationManager.STATUS, Action>();
		}
		m_AfterSearching.Clear();
		m_AfterSearching[LocationManager.STATUS.FAILED] = m_CState.ChangeLocationError;
		m_AfterSearching[LocationManager.STATUS.TIME_OUT] = m_CState.ChangeLocationError;
		m_AfterSearching[LocationManager.STATUS.COMPLETE] = GEORequest;
		m_bSearchFlag = false;
	}

	private void CreateLocationManager()
	{
		if (Singleton<LocationManager>.I == null)
		{
			UnityEngine.Object.Instantiate(m_PrefabLocationManager, Vector3.zero, Quaternion.identity);
		}
		Singleton<LocationManager>.I.InitStatus();
	}

	protected override void Opened()
	{
		CheckTouch();
	}

	public override void ButtonReleased(ButtonManager iButton)
	{
		base.ButtonReleased(iButton);
		if (iButton.name.Contains("Cell_"))
		{
			FriendRequest(iButton.gameObject);
			return;
		}
		switch (iButton.name)
		{
		case "Button_Search":
			GPSSearch();
			break;
		case "CloseButton":
			CloseDialog();
			break;
		}
	}

	private void GPSSearch()
	{
		m_MeowingButton.CreateEffect();
		if (!m_bSearchFlag && Singleton<LocationManager>.I.CurrentStatus != LocationManager.STATUS.COMPLETE)
		{
			m_bSearchFlag = true;
			StartCoroutine(Singleton<LocationManager>.I.StartAcquiringLocation());
			StartCoroutine(Searching());
		}
	}

	private void GPSSearchTimeOut()
	{
		m_bSearchFlag = false;
	}

	private IEnumerator Searching()
	{
		yield return Singleton<LocationManager>.I.IsCompleted();
		m_bSearchFlag = false;
		if (m_AfterSearching.ContainsKey(Singleton<LocationManager>.I.CurrentStatus))
		{
			m_AfterSearching[Singleton<LocationManager>.I.CurrentStatus]();
		}
	}

	private void GEORequest()
	{
		WebRequest.sInstance.createGeoHash(Singleton<LocationManager>.I.Latitude, Singleton<LocationManager>.I.Longitude, Singleton<LocationManager>.I.GenerateLocationDataHash(), OnSuccessGEORequest);
	}

	private void OnSuccessGEORequest(GeoCreateFriendModel result)
	{
		if (result.GetErrorCode() == ErrorCode.NON_ERROR && result.success)
		{
			StartCoroutine(ChangeListWaitTimer());
		}
	}

	private IEnumerator ChangeListWaitTimer()
	{
		for (float timer = 0f; timer < 1f; timer += Time.deltaTime)
		{
			yield return null;
		}
		WebRequest.sInstance.searchGeoHash(Singleton<LocationManager>.I.Latitude, Singleton<LocationManager>.I.Longitude, Singleton<LocationManager>.I.GenerateLocationDataHash(), OnSuccessNearList);
	}

	private void OnSuccessNearList(GeoSearchFriendModel result)
	{
		if (result.GetErrorCode() == ErrorCode.NON_ERROR && result.userList != null && result.userList.Count != 0)
		{
			m_List.Create(result.userList);
			ShowList();
		}
	}

	private void ShowList()
	{
		m_LoopSEStop = true;
		m_CState.ChangeDialogState(CState.SearchMeowingState.ShowList);
	}

	private void FriendRequest(GameObject button)
	{
		MeowingFriendList component = button.GetComponent<MeowingFriendList>();
		FriendIslandController.MoveIsland(component.FriendModel.friendDetail.userId.ToString(), component.FriendModel.friendDetail);
	}

	private IEnumerator SoundEffectLoop()
	{
		float timer = 0f;
		m_LoopSEStop = false;
		while (!m_LoopSEStop)
		{
			yield return null;
			timer += Time.deltaTime;
			if (timer > 2f)
			{
				timer = 0f;
				EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.MeowConnect);
			}
		}
	}

	private void CloseDialog()
	{
		Singleton<LocationManager>.I.StopAllCoroutines();
		StopAllCoroutines();
		UIController.CloseDialog(base.name);
		m_MeowingButton.Destroy();
		if (Singleton<LocationManager>.I.CurrentStatus == LocationManager.STATUS.FAILED)
		{
			Native.openLocationSettings();
		}
	}

	protected override void FinishClose()
	{
		base.gameObject.SetActive(false);
	}

	public override bool IsMoneyEnable()
	{
		return false;
	}
}
