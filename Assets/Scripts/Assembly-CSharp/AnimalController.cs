using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class AnimalController : MonoBehaviour
{
	public static AnimalController sInstance;

	public MoleAnimationManager m_Mole;

	public MoleAnimationManager m_BigMole;

	public CrabAnimationManager m_Crab;

	public CrabAnimationManager m_BigCrab;

	public ButterflyAnimationManager m_Butterfly;

	public FunassyiMoleAnimationManager m_FunassyiMole;

	public FunassyiMoleAnimationManager m_BigFunassyiMole;

	public Transform m_BeachBg;

	public Transform m_GrassSeaBg;

	public Transform m_FlowerBedBox;

	public float m_ButterFlyLastSpawnTime;

	public float m_FunassyiMoleLastSpawnTime;

	private float m_DeltaTime;

	private float m_MoleSpawnTime = 60f;

	private float m_CrabSpawnTime = 180f;

	private int m_MolePoolCount;

	private int m_CrabPoolCount;

	private int m_FunassyiMolePoolCount;

	private int m_PoolLimit = 5;

	private int m_MoleAddCount;

	private int m_CrabAddCount;

	private int m_FunassyiMoleAddCount;

	public Transform m_MoleBox;

	public Transform m_CrabBox;

	public Transform m_ButterflyBox;

	public Transform m_FunassyiMoleBox;

	private float m_BigMoleRate = 0.1f;

	private float m_BigCrabRate = 0.1f;

	private List<int> m_MoleMapIds = new List<int>();

	private List<int> m_FunassyiMoleMapIds = new List<int>();

	private void Awake()
	{
		sInstance = this;
	}

	private void Update()
	{
		if (PlayerController.GetLevel() <= 4 || FriendIslandController.In())
		{
			return;
		}
		m_DeltaTime += Time.deltaTime;
		if (m_DeltaTime > 1f)
		{
			if (Random.value < 0.1f)
			{
				AppearMole();
			}
			if (Random.value < 0.1f)
			{
				AppearCrab();
			}
			if (IsApperButterflyEnable())
			{
				AppearButterfly();
			}
			if (IsApperFunassyiMoleEnable())
			{
				AppearFunassyiMole();
			}
			m_DeltaTime = 0f;
		}
		if ((int)(Time.time / m_MoleSpawnTime) > m_MoleAddCount)
		{
			m_MoleAddCount++;
			if (m_MolePoolCount < m_PoolLimit)
			{
				m_MolePoolCount++;
			}
		}
		if ((int)(Time.time / m_CrabSpawnTime) > m_CrabAddCount)
		{
			m_CrabAddCount++;
			if (m_CrabPoolCount < m_PoolLimit)
			{
				m_CrabPoolCount++;
			}
		}
		if ((int)(Time.time / (float)FunassyiSettings.FUNASSYIMOLE_REAPPER_TIME) > m_FunassyiMoleAddCount)
		{
			m_FunassyiMoleAddCount++;
			if (m_FunassyiMolePoolCount < FunassyiSettings.MAX_FUNASSYIMOLE_COUNT)
			{
				m_FunassyiMolePoolCount++;
			}
		}
	}

	public void AppearMole()
	{
		int childCount = m_MoleBox.childCount;
		if (childCount < m_MolePoolCount)
		{
			bool flag = Random.value < m_BigMoleRate && PlayerController.GetLevel() >= 10 && m_MoleBox.Find("BigMole(Clone)") == null;
			List<int> emptyMapId = MapController.GetEmptyMapId();
			List<int> collection = emptyMapId.Except(m_FunassyiMoleMapIds).ToList();
			List<int> list = emptyMapId.Except(m_MoleMapIds).ToList();
			list.AddRange(collection);
			if (list.Count > 0)
			{
				MoleAnimationManager moleAnimationManager = Object.Instantiate((!flag) ? m_Mole : m_BigMole);
				moleAnimationManager.transform.parent = m_MoleBox;
				int num = list[Random.Range(0, list.Count)];
				m_MoleMapIds.Add(num);
				Vector3 positionByMapID = MapController.GetPositionByMapID(num);
				moleAnimationManager.transform.localPosition = positionByMapID + new Vector3(0f, (!flag) ? (-0.3f) : (-0.8f), positionByMapID.y + 0.1f);
				moleAnimationManager.m_MapId = num;
			}
		}
	}

	private bool IsApperFunassyiMoleEnable()
	{
		if (!EventController.IsFunassyiPearEventEnable())
		{
			return false;
		}
		if (FunassyiSettings.MAX_FUNASSYIMOLE_COUNT <= m_FunassyiMoleBox.childCount)
		{
			return false;
		}
		if (Time.time - m_FunassyiMoleLastSpawnTime < (float)FunassyiSettings.FUNASSYIMOLE_REAPPER_TIME)
		{
			return false;
		}
		if (FunassyiSettings.MAX_FUNASSYIMOLE_COUNT_IN_TERM <= FunassyiSettings.I.GetFunassyiMoleDayCount())
		{
			return false;
		}
		if (Random.value < FunassyiSettings.FUNASSYIMOLE_APPER_RATE)
		{
			return true;
		}
		return false;
	}

	public void AppearFunassyiMole()
	{
		int childCount = m_FunassyiMoleBox.childCount;
		if (childCount < m_FunassyiMolePoolCount)
		{
			bool flag = Random.value < FunassyiSettings.FUNASSYIBIGMOLE_APPER_RATE && PlayerController.GetLevel() >= 10 && m_FunassyiMoleBox.Find("BigFunassyiMole(Clone)") == null;
			List<int> emptyMapId = MapController.GetEmptyMapId();
			List<int> collection = emptyMapId.Except(m_MoleMapIds).ToList();
			List<int> list = emptyMapId.Except(m_FunassyiMoleMapIds).ToList();
			list.AddRange(collection);
			if (list.Count > 0)
			{
				FunassyiMoleAnimationManager funassyiMoleAnimationManager = Object.Instantiate((!flag) ? m_FunassyiMole : m_BigFunassyiMole);
				funassyiMoleAnimationManager.transform.parent = m_FunassyiMoleBox;
				int num = list[Random.Range(0, list.Count)];
				m_FunassyiMoleMapIds.Add(num);
				Vector3 positionByMapID = MapController.GetPositionByMapID(num);
				funassyiMoleAnimationManager.transform.localPosition = positionByMapID + new Vector3(0f, (!flag) ? (-0.3f) : (-0.8f), positionByMapID.y + 0.1f);
				funassyiMoleAnimationManager.m_MapId = num;
			}
		}
	}

	public void DeleteFunassyiMoleMapId(int id)
	{
		m_FunassyiMoleMapIds = m_FunassyiMoleMapIds.Where((int c) => c != id).ToList();
	}

	public void DecrementFunassyiMoleCount()
	{
		m_FunassyiMolePoolCount--;
	}

	private bool IsApperButterflyEnable()
	{
		if (!TutorialController.IsTutorialEnd("SearchSeed"))
		{
			return false;
		}
		if (FlowerBedSettings.MAX_BUTTERFLY_COUNT <= m_ButterflyBox.childCount)
		{
			return false;
		}
		if (Time.time - m_ButterFlyLastSpawnTime < (float)FlowerBedSettings.BUTTERFLY_REAPPER_TIME)
		{
			return false;
		}
		if (FlowerBedSettings.MAX_BUTTERFLY_COUNT_IN_TERM <= FlowerBedSettingsUtil.I.GetButterflyDayCount())
		{
			return false;
		}
		if (PlayerController.GetSeedCount() <= FlowerBedSettings.BUTTERFLY_APPER_SEED_COUNT)
		{
			return true;
		}
		if (Random.value < FlowerBedSettings.BUTTERFLY_APPER_RATE)
		{
			return true;
		}
		return false;
	}

	private void AppearButterfly()
	{
		List<ObjectManager> list = new List<ObjectManager>();
		foreach (Transform item in m_FlowerBedBox.transform)
		{
			list.Add(item.GetComponent<ObjectManager>());
		}
		if (list.Count != 0)
		{
			ButterflyAnimationManager butterflyAnimationManager = Object.Instantiate(m_Butterfly);
			butterflyAnimationManager.transform.parent = m_ButterflyBox;
			ObjectManager objectManager = list[Random.Range(0, list.Count)];
			butterflyAnimationManager.m_MapId = objectManager.m_MapId;
			butterflyAnimationManager.transform.position = objectManager.transform.position + Vector3.up * 2.5f;
		}
	}

	public ButterflyAnimationManager AppearButterflyInFriendIsland()
	{
		List<ObjectManager> list = new List<ObjectManager>();
		foreach (Transform item in m_FlowerBedBox.transform)
		{
			list.Add(item.GetComponent<ObjectManager>());
		}
		if (list.Count == 0)
		{
			return null;
		}
		ButterflyAnimationManager butterflyAnimationManager = Object.Instantiate(m_Butterfly);
		butterflyAnimationManager.transform.parent = m_ButterflyBox;
		ObjectManager objectManager = list[Random.Range(0, list.Count)];
		butterflyAnimationManager.m_MapId = objectManager.m_MapId;
		butterflyAnimationManager.transform.position = objectManager.transform.position + Vector3.up * 2.5f;
		butterflyAnimationManager.SetMinMoveCount(int.MaxValue);
		return butterflyAnimationManager;
	}

	public ButterflyAnimationManager AppearButterflyForTutorial(FlowerBedManager flowerbed)
	{
		ObjectManager component = flowerbed.GetComponent<ObjectManager>();
		ButterflyAnimationManager butterflyAnimationManager = Object.Instantiate(m_Butterfly);
		butterflyAnimationManager.transform.parent = m_ButterflyBox;
		butterflyAnimationManager.m_MapId = component.m_MapId;
		butterflyAnimationManager.transform.position = component.transform.position + Vector3.up * 2.5f;
		butterflyAnimationManager.SetMinMoveCount(int.MaxValue);
		return butterflyAnimationManager;
	}

	public void DeleteMoleMapId(int id)
	{
		m_MoleMapIds = m_MoleMapIds.Where((int c) => c != id).ToList();
	}

	public void DecrementMoleCount()
	{
		m_MolePoolCount--;
	}

	public void AppearCrab()
	{
		int childCount = m_CrabBox.childCount;
		if (childCount < m_CrabPoolCount)
		{
			CrabAnimationManager crabAnimationManager = Object.Instantiate((!(Random.value < m_BigCrabRate) || PlayerController.GetLevel() < 10 || !(m_MoleBox.Find("BigCrab(Clone)") == null)) ? m_Crab : m_BigCrab);
			crabAnimationManager.transform.parent = m_CrabBox;
			float num = Random.Range(20f, 40f);
			float num2 = 0f - (num + 2f) * 2f;
			crabAnimationManager.transform.position = new Vector3(m_BeachBg.position.x + num2, m_BeachBg.position.y + num, m_BeachBg.position.z - 5f);
		}
	}

	public void DecrementCrabCount()
	{
		m_CrabPoolCount--;
	}
}
