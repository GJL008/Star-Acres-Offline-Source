using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FisheryBoat : MonoBehaviour
{
	public enum AnimState
	{
		WALK = 0,
		JUMP = 1
	}

	public enum ActionType
	{
		WAIT = 0,
		SIT = 1,
		SLEEP = 2,
		GLAD = 3,
		SITSHAKE = 4,
		DRUMNOTOOL = 5,
		SITSIDESHAKE = 6,
		SING = 7
	}

	[Serializable]
	public class PointData
	{
		public Vector3 Point;

		public AnimState anime;

		public bool isStep;

		public PointData(Vector3 Point, AnimState anim, bool isStep)
		{
			this.Point = Point;
			anime = anim;
			this.isStep = isStep;
		}
	}

	[Serializable]
	public class CharaAnimeData
	{
		public ActionType anime;

		public Vector3 offset;

		public float minActionTime;

		public float maxActionTime;

		public bool isLookBack;

		public bool isLookLeft;
	}

	[Serializable]
	public class RouteParamChild
	{
		public Vector3 landingPoint;

		public List<PointData> middlePoint = new List<PointData>();

		public Vector3 actionPoint;

		public List<PointData> returnPoint = new List<PointData>();

		public List<CharaAnimeData> actionAnime;

		public List<CharaAnimeData> resultAnime;
	}

	public class CompleteRouteParam
	{
		public Vector3 entryPoint;

		public List<Vector3> middlePoint;

		public Vector3 lastPoint;

		public Vector3 offset;

		public Vector3 boatLandingPoint;

		public List<PointData> boatMiddlePoint = new List<PointData>();

		public Vector3 boatActionPoint;

		public List<PointData> boatReturnPoint = new List<PointData>();

		public List<CharaAnimeData> actionAnime;

		public List<CharaAnimeData> resultAnime;

		public int number;

		public Vector3 boatOffset;

		public float jumpMoveSpeed;
	}

	public enum RepairActionType
	{
		Route = 0,
		REPAIR = 1
	}

	[Serializable]
	public class RepairPointData
	{
		public Vector3 Point;

		public RepairActionType type;

		public bool isStep;

		public RepairPointData(Vector3 Point, RepairActionType type, bool isStep)
		{
			this.Point = Point;
			this.type = type;
			this.isStep = isStep;
		}
	}

	[Serializable]
	public class RepairRouteParamChild
	{
		public Vector3 landingPoint;

		public List<RepairPointData> actionPoint;
	}

	public class RepairRouteParam
	{
		public Vector3 landingPoint;

		public List<RepairPointData> actionPoint;

		public Vector3 boatOffset;

		public float jumpMoveSpeed;
	}

	[SerializeField]
	public GameObject m_Boat;

	[SerializeField]
	public Vector3 m_PopupOffset = new Vector3(0f, 5f, 0f);

	[SerializeField]
	public GameObject m_Rope;

	[SerializeField]
	public SoundManager.SE m_DepartureSE;

	[SerializeField]
	public GameObject m_Mask;

	[SerializeField]
	public GameObject m_BrokenMask;

	[SerializeField]
	public GameObject m_SandbagParent;

	[SerializeField]
	public GameObject m_Flag;

	[SerializeField]
	public GameObject m_RichFlag;

	[SerializeField]
	public GameObject m_Fish;

	[SerializeField]
	public GameObject m_RichFish;

	[SerializeField]
	public Vector3 m_OriginPosition;

	[SerializeField]
	public Vector3 m_OutSidePosition;

	[SerializeField]
	public float m_MoveTime = 10f;

	[SerializeField]
	public float m_MoveSpeed = 3f;

	[SerializeField]
	private GameObject m_FrontSeaSplay;

	[SerializeField]
	private GameObject m_BackSeaSplay;

	[SerializeField]
	private Vector3[] WaveMotion = new Vector3[2]
	{
		new Vector3(0f, -0.25f, 0f),
		new Vector3(0f, -0.35f, 0f)
	};

	public int m_RidingCat;

	public int m_NeedCat;

	private List<Character> m_CatList;

	private int m_WaitCatCount;

	[SerializeField]
	private bool DrawFisheryRoute;

	public List<RouteParamChild> m_Route = new List<RouteParamChild>();

	public Vector3 offset = default(Vector3);

	public float jumpMoveSpeed = 7.2f;

	[SerializeField]
	private bool DrawRepairRoute;

	public RepairRouteParamChild m_RepairRoute = new RepairRouteParamChild();

	private int MaxRideCat
	{
		get
		{
			return m_Route.Count;
		}
	}

	public List<CompleteRouteParam> m_BoatRouteList
	{
		get
		{
			List<CompleteRouteParam> list = new List<CompleteRouteParam>();
			Vector3 boatOffset = offset;
			if (FisheryManager.sInstance.m_BoatRouteParam != null)
			{
				foreach (RouteParamChild item in m_Route)
				{
					CompleteRouteParam completeRouteParam = new CompleteRouteParam();
					completeRouteParam.entryPoint = FisheryManager.sInstance.m_BoatRouteParam.entryPoint;
					completeRouteParam.middlePoint = FisheryManager.sInstance.m_BoatRouteParam.middlePoint;
					completeRouteParam.lastPoint = FisheryManager.sInstance.m_BoatRouteParam.lastPoint;
					completeRouteParam.offset = FisheryManager.sInstance.m_BoatRouteParam.offset;
					completeRouteParam.boatLandingPoint = item.landingPoint;
					completeRouteParam.boatMiddlePoint = item.middlePoint;
					completeRouteParam.boatActionPoint = item.actionPoint;
					completeRouteParam.boatReturnPoint = item.returnPoint;
					completeRouteParam.actionAnime = item.actionAnime;
					completeRouteParam.resultAnime = item.resultAnime;
					completeRouteParam.number = 0;
					completeRouteParam.boatOffset = boatOffset;
					completeRouteParam.jumpMoveSpeed = jumpMoveSpeed;
					list.Add(completeRouteParam);
				}
			}
			return list;
		}
	}

	public RepairRouteParam RepairRoute
	{
		get
		{
			RepairRouteParam repairRouteParam = new RepairRouteParam();
			repairRouteParam.landingPoint = m_RepairRoute.landingPoint;
			repairRouteParam.actionPoint = m_RepairRoute.actionPoint;
			repairRouteParam.boatOffset = offset;
			repairRouteParam.jumpMoveSpeed = jumpMoveSpeed;
			return repairRouteParam;
		}
	}

	private void Start()
	{
		if (m_FrontSeaSplay != null)
		{
			m_FrontSeaSplay.SetActive(false);
		}
		if (m_BackSeaSplay != null)
		{
			m_BackSeaSplay.SetActive(false);
		}
		StartBobbing();
	}

	private void StartBobbing()
	{
		iTween.ValueTo(base.gameObject, iTween.Hash("from", 0f, "to", 1f, "time", 1.5f, "easetype", "easeInQuad", "looptype", iTween.LoopType.pingPong, "onupdate", "_Bobbing"));
	}

	private void _Bobbing(float value)
	{
		if (m_Boat != null)
		{
			m_Boat.transform.localPosition = Vector3.Lerp(WaveMotion[0], WaveMotion[1], value);
			return;
		}
		Transform transform = base.transform.Find("Boat");
		if (transform != null)
		{
			m_Boat = base.transform.Find("Boat").gameObject;
		}
	}

	private void PlayDepartureSE(float waitTime)
	{
		StartCoroutine(_PlayDepartureSE(waitTime));
	}

	private IEnumerator _PlayDepartureSE(float waitTime)
	{
		yield return new WaitForSeconds(waitTime);
		EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.Departure1);
		if (m_DepartureSE != SoundManager.SE.Departure1)
		{
			EL_Singleton<SoundManager>.GetInstance().Play(m_DepartureSE);
		}
	}

	public List<Character> AddCatController(int peopleNum)
	{
		if (peopleNum > m_Route.Count)
		{
			return null;
		}
		m_NeedCat = peopleNum;
		List<Character> list = new List<Character>();
		List<CompleteRouteParam> boatRouteList = m_BoatRouteList;
		for (int i = 0; i < peopleNum; i++)
		{
			boatRouteList[i].number = i;
			list.Add(CatController.Fishery(boatRouteList[i]));
		}
		m_CatList = list;
		return list;
	}

	public List<Character> ResumeAddCatController(int peopleNum)
	{
		if (FisheryManager.sInstance.m_Cats.Count >= m_Route.Count)
		{
			return null;
		}
		m_NeedCat = peopleNum;
		m_RidingCat = peopleNum;
		List<Character> list = new List<Character>();
		List<CompleteRouteParam> boatRouteList = m_BoatRouteList;
		for (int i = 0; i < peopleNum; i++)
		{
			boatRouteList[i].number = i;
			list.Add(CatController.ResumeFishery(boatRouteList[i]));
		}
		m_CatList = list;
		return list;
	}

	public void SetActiveSandbag(bool isActive)
	{
		if (m_SandbagParent != null)
		{
			m_SandbagParent.SetActive(isActive);
		}
	}

	public void SetRichFlag(bool forceDisable = false)
	{
		if (forceDisable)
		{
			m_Flag.SetActive(true);
			m_Fish.SetActive(false);
			m_RichFlag.SetActive(false);
			m_RichFish.SetActive(false);
		}
		else
		{
			if (!(m_RichFlag != null))
			{
				return;
			}
			m_Flag.SetActive(FisheryManager.sInstance.m_richLevel <= 0);
			m_Fish.SetActive(FisheryManager.sInstance.m_richLevel <= 0);
			m_RichFlag.SetActive(FisheryManager.sInstance.m_richLevel > 0);
			m_RichFish.SetActive(FisheryManager.sInstance.m_richLevel > 0);
			if (FisheryManager.sInstance.m_richLevel > 0)
			{
				Animation[] componentsInChildren = m_RichFish.GetComponentsInChildren<Animation>();
				Animation[] array = componentsInChildren;
				foreach (Animation animation in array)
				{
					animation.Stop();
					StartCoroutine(_WaitForSecond(UnityEngine.Random.Range(0.1f, 2.5f)));
					animation.Play();
				}
			}
		}
	}

	public void AddWaitCatCount()
	{
		m_WaitCatCount++;
	}

	public void ResetWaitCatCount()
	{
		m_WaitCatCount = 0;
	}

	public int GetWaitCatCount()
	{
		return m_WaitCatCount;
	}

	public bool IsAllCatRiding()
	{
		return m_RidingCat >= m_NeedCat;
	}

	public void AddRidingCat()
	{
		if (FisheryManager.sInstance.m_FisheryState == FisheryManager.FisheryState.RIDING)
		{
			m_RidingCat++;
			if (IsAllCatRiding())
			{
				m_WaitCatCount = 0;
				PlayDepartureSE(3f);
				FisheryManager.sInstance.SetState(FisheryManager.FisheryState.FISHING);
				StartCoroutine(MoveBoat(m_OutSidePosition, m_MoveSpeed, FisheryManager.FisheryState.OUTFISHING));
			}
		}
	}

	public void TakeRidingCat()
	{
		if (FisheryManager.sInstance.m_FisheryState != FisheryManager.FisheryState.END)
		{
			return;
		}
		m_RidingCat--;
		if (m_RidingCat > 0)
		{
			return;
		}
		m_WaitCatCount = 0;
		FisheryManager.sInstance.SetState(FisheryManager.FisheryState.NONE);
		FisheryManager.sInstance.IsWorkingCat = false;
		FisheryController.sInstance.ChangeUsingBoat();
		if (FisheryManager.IsBrokenUsingBoat())
		{
			SetActiveBrokenTexture(true);
			EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.BoatBroken);
			if (!TutorialController.IsTutorialEnd("RepairFishery"))
			{
				Tutorial_RepairFishery.OnBrokenBoat();
			}
			UIController.sInstance.OpenFisheryBoatBrokenDialog();
		}
		else
		{
			SetActiveBrokenTexture(false);
		}
	}

	public void ResetRidingCat()
	{
		m_RidingCat = 0;
	}

	public void SetActiveBrokenTexture(bool isActive)
	{
		if (m_BrokenMask != null)
		{
			m_BrokenMask.SetActive(isActive);
		}
		if (m_Mask != null)
		{
			m_Mask.SetActive(!isActive);
		}
	}

	public void SetPositionOutSide()
	{
		base.transform.localPosition = m_OutSidePosition;
	}

	public IEnumerator MoveBoat(Vector3 toPosition, float moveSpeed, FisheryManager.FisheryState state, bool isForward = true)
	{
		if (m_FrontSeaSplay != null)
		{
			m_FrontSeaSplay.SetActive(false);
		}
		if (m_BackSeaSplay != null)
		{
			m_FrontSeaSplay.SetActive(false);
		}
		if (state == FisheryManager.FisheryState.FINISH && GetComponent<Collider>() != null)
		{
			GetComponent<Collider>().enabled = false;
		}
		GameObject splayParent = null;
		GameObject frontSplay = null;
		GameObject backSplay = null;
		splayParent = ((!isForward) ? m_BackSeaSplay : m_FrontSeaSplay);
		if (splayParent != null)
		{
			splayParent.SetActive(true);
			Transform temp = splayParent.transform.Find("Front");
			if (temp != null)
			{
				frontSplay = temp.gameObject;
			}
			temp = splayParent.transform.Find("Back");
			if (temp != null)
			{
				backSplay = temp.gameObject;
			}
		}
		if (frontSplay != null)
		{
			frontSplay.SetActive(true);
			SetIsEmit(frontSplay, true);
		}
		if (backSplay != null)
		{
			backSplay.SetActive(true);
			SetIsEmit(backSplay, false);
		}
		float s = 1.5f;
		while (s > 0f)
		{
			s -= Time.deltaTime;
			yield return null;
		}
		if (frontSplay != null)
		{
			SetIsEmit(frontSplay, false);
		}
		if (backSplay != null)
		{
			SetIsEmit(backSplay, true);
		}
		float timeCount = 0f;
		Vector3 fromPosition = base.transform.localPosition;
		float time = Vector3.Distance(fromPosition, toPosition) / moveSpeed;
		float value = 0f;
		while (timeCount <= time && fromPosition != toPosition)
		{
			float t = timeCount / time;
			value = t * t * (3f - 2f * t);
			base.transform.localPosition = Vector3.Lerp(fromPosition, toPosition, value);
			timeCount += Time.deltaTime;
			yield return null;
		}
		base.transform.localPosition = toPosition;
		FisheryManager.sInstance.SetState(state);
		if (frontSplay != null)
		{
			SetIsEmit(frontSplay, false);
		}
		if (backSplay != null)
		{
			SetIsEmit(backSplay, false);
		}
		if (state == FisheryManager.FisheryState.FINISH && GetComponent<Collider>() != null)
		{
			GetComponent<Collider>().enabled = true;
		}
	}

	private void SetIsEmit(GameObject particle, bool isEmit)
	{
		LegacyParticleEmitter[] componentsInChildren = particle.transform.GetComponentsInChildren<LegacyParticleEmitter>();
		LegacyParticleEmitter[] array = componentsInChildren;
		foreach (LegacyParticleEmitter particleEmitter in array)
		{
			particleEmitter.emit = isEmit;
		}
	}

	private IEnumerator _WaitForSecond(float s)
	{
		while (s > 0f)
		{
			s -= Time.deltaTime;
			yield return null;
		}
	}
}
