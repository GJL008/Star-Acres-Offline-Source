using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ShopLineManager : MonoBehaviour
{
	private const float FISH_ORDER_RATE = 0.5f;

	public static ShopLineManager sInstance;

	public ShopOrderManager m_ShopOrderManager;

	public Transform m_LineStartBox;

	public Transform m_SpownerBox;

	public Transform m_Mat;

	[SerializeField]
	private List<Vector3> m_VisitorPosition = new List<Vector3>();

	[SerializeField]
	private List<Vector3> m_VisitorPrePosition = new List<Vector3>();

	public List<OrderShopCatManager> m_AllCats;

	public List<GameObject> m_WaitCats;

	public List<GameObject> m_VisitCats;

	public List<long> m_CatWaitTimeList = new List<long>();

	[SerializeField]
	private List<Vector3> m_FunaVisitorPosition = new List<Vector3>();

	[SerializeField]
	private List<Vector3> m_FunaVisitorPrePosition = new List<Vector3>();

	public List<OrderShopFunassyiManager> m_AllFunas;

	public List<GameObject> m_WaitFunas = new List<GameObject>();

	public List<GameObject> m_VisitFunas = new List<GameObject>();

	public List<Pair<long, long>> m_FunaWaitTimeList = new List<Pair<long, long>>();

	[SerializeField]
	private List<Vector3> m_GachapinVisitorPosition = new List<Vector3>();

	[SerializeField]
	private List<Vector3> m_GachapinVisitorPrePosition = new List<Vector3>();

	public List<OrderShopGachapinManager> m_AllGachapins;

	public List<GameObject> m_WaitGachapins = new List<GameObject>();

	public List<GameObject> m_VisitGachapins = new List<GameObject>();

	public List<Pair<long, long>> m_GachapinsWaitTimeList = new List<Pair<long, long>>();

	[SerializeField]
	private List<Vector3> m_MukkuVisitorPosition = new List<Vector3>();

	[SerializeField]
	private List<Vector3> m_MukkuVisitorPrePosition = new List<Vector3>();

	public List<OrderShopMukkuManager> m_AllMukkus;

	public List<GameObject> m_WaitMukkus = new List<GameObject>();

	public List<GameObject> m_VisitMukkus = new List<GameObject>();

	public List<Pair<long, long>> m_MukkusWaitTimeList = new List<Pair<long, long>>();

	public OrderShopCharaManager m_SelectCat;

	public GameObject m_ExpObj;

	public GameObject m_MoneyObj;

	private float m_DeltaTime;

	private int m_ClearOrderId;

	private int[] m_MaxNormalVisitorCount = new int[5] { 3, 5, 7, 9, 11 };

	private void Awake()
	{
		sInstance = this;
		foreach (Transform item in base.transform)
		{
			if (item.name.IndexOf("Cat_") == 0)
			{
				m_WaitCats.Add(item.gameObject);
				m_AllCats.Add(item.GetComponent<OrderShopCatManager>());
			}
			else if (item.name.IndexOf("Event_") == 0)
			{
				switch (item.name)
				{
				case "Event_0":
					m_WaitFunas.Add(item.gameObject);
					m_AllFunas.Add(item.GetComponent<OrderShopFunassyiManager>());
					break;
				case "Event_1":
					m_WaitGachapins.Add(item.gameObject);
					m_AllGachapins.Add(item.GetComponent<OrderShopGachapinManager>());
					break;
				case "Event_2":
					m_WaitMukkus.Add(item.gameObject);
					m_AllMukkus.Add(item.GetComponent<OrderShopMukkuManager>());
					break;
				}
			}
		}
	}

	private void Update()
	{
		m_DeltaTime += Time.deltaTime;
		if (1f < m_DeltaTime)
		{
			m_DeltaTime = 0f;
			OneSecTimerAction();
		}
	}

	public static int MaxVisitorCount()
	{
		if (TutorialController.IsTutorialEnd("FishingOrderComplete") || 4 <= FishingController.GetLevel())
		{
			return sInstance.m_MaxNormalVisitorCount[ShopLevelController.GetShopLevel()] + FishingController.GetFishingOrderLimit();
		}
		return sInstance.m_MaxNormalVisitorCount[ShopLevelController.GetShopLevel()];
	}

	private bool _HasVisitorUnlocked()
	{
		return PlayerController.GetLevel() >= 5 && ShopLevelController.GetShopLevel() >= 0;
	}

	private void OneSecTimerAction()
	{
		if (_HasVisitorUnlocked() && m_VisitCats.Count < MaxVisitorCount())
		{
			int num = MaxVisitorCount() - m_VisitCats.Count;
			if (num == m_CatWaitTimeList.Count)
			{
				for (int i = 0; i < m_CatWaitTimeList.Count; i++)
				{
					if (GameController.GetDiffTime(m_CatWaitTimeList[i]) > 0)
					{
						SetVisitor();
						return;
					}
				}
			}
			else if (num > m_CatWaitTimeList.Count)
			{
				for (int j = m_CatWaitTimeList.Count; j < num; j++)
				{
					m_CatWaitTimeList.Add(GameController.GetAfterTime(3L * (long)j));
				}
			}
			else
			{
				int num2 = 0;
				while (num < m_CatWaitTimeList.Count)
				{
					m_CatWaitTimeList.RemoveAt(m_CatWaitTimeList.Count - 1);
					num2++;
					if (num2 > m_AllCats.Count)
					{
						break;
					}
				}
			}
		}
		if (EventController.IsFunassyiOrderEventEnable())
		{
			for (int k = 0; k < m_AllFunas.Count; k++)
			{
				m_AllFunas[k].gameObject.SetActive(true);
			}
			if (m_VisitFunas.Count < 1)
			{
				int num3 = 1 - m_VisitFunas.Count;
				if (num3 == m_FunaWaitTimeList.Count)
				{
					for (int l = 0; l < m_FunaWaitTimeList.Count; l++)
					{
						if (0 < GameController.GetDiffTime(m_FunaWaitTimeList[l].Key))
						{
							_SetUpFunassyManager(null);
							break;
						}
					}
				}
				else if (m_FunaWaitTimeList.Count < num3)
				{
					for (int m = m_FunaWaitTimeList.Count; m < num3; m++)
					{
						long time = FunassyiSettings.I.GetClearTime();
						long v = FunassyiSettings.I.GetClearTime();
						m_FunaWaitTimeList.Add(new Pair<long, long>(GameController.GetAfterTime(time), v));
					}
				}
				else
				{
					int num4 = 0;
					while (num3 < m_FunaWaitTimeList.Count)
					{
						m_FunaWaitTimeList.RemoveAt(m_FunaWaitTimeList.Count - 1);
						num4++;
						if (num4 > m_AllFunas.Count)
						{
							break;
						}
					}
				}
			}
		}
		else
		{
			if (EventController.IsFunassyiOrderEventTimeUp())
			{
				List<Vector3> list = new List<Vector3>();
				list.Add(m_SpownerBox.localPosition);
				foreach (OrderShopFunassyiManager allFuna in m_AllFunas)
				{
					if (allFuna != null)
					{
						allFuna.m_CharaState = OrderShopCharaManager.State.WAITDEFAULT;
						allFuna.transform.localPosition = list[0];
						if (m_VisitFunas.Contains(allFuna.gameObject))
						{
							m_VisitFunas.Remove(allFuna.gameObject);
							m_WaitFunas.Add(allFuna.gameObject);
						}
					}
				}
			}
			for (int n = 0; n < m_AllFunas.Count; n++)
			{
				if (m_AllFunas[n] != null)
				{
					m_AllFunas[n].gameObject.SetActive(false);
				}
			}
		}
		if (EventController.IsPKidsOrderEventEnable())
		{
			for (int num5 = 0; num5 < m_AllGachapins.Count; num5++)
			{
				m_AllGachapins[num5].gameObject.SetActive(true);
			}
			if (m_VisitGachapins.Count < 1 && GachapinSettings.I.CanAppearEventCharacter())
			{
				int num6 = 1 - m_VisitGachapins.Count;
				if (num6 == m_GachapinsWaitTimeList.Count)
				{
					for (int num7 = 0; num7 < m_GachapinsWaitTimeList.Count; num7++)
					{
						if (0 < GameController.GetDiffTime(m_GachapinsWaitTimeList[num7].Key))
						{
							_SetUpGachapinManager(null);
							return;
						}
					}
				}
				else if (m_GachapinsWaitTimeList.Count < num6)
				{
					for (int num8 = m_GachapinsWaitTimeList.Count; num8 < num6; num8++)
					{
						long time2 = GachapinSettings.I.GetClearTime();
						long v2 = GachapinSettings.I.GetClearTime();
						m_GachapinsWaitTimeList.Add(new Pair<long, long>(GameController.GetAfterTime(time2), v2));
					}
				}
				else
				{
					int num9 = 0;
					while (num6 < m_GachapinsWaitTimeList.Count)
					{
						m_GachapinsWaitTimeList.RemoveAt(m_GachapinsWaitTimeList.Count - 1);
						num9++;
						if (num9 > m_AllGachapins.Count)
						{
							break;
						}
					}
				}
			}
		}
		else
		{
			if (EventController.IsPKidsOrderEventTimeUp())
			{
				List<Vector3> list2 = new List<Vector3>();
				list2.Add(m_SpownerBox.localPosition);
				foreach (OrderShopGachapinManager allGachapin in m_AllGachapins)
				{
					allGachapin.m_CharaState = OrderShopCharaManager.State.WAITDEFAULT;
					allGachapin.transform.localPosition = list2[0];
					if (m_VisitGachapins.Contains(allGachapin.gameObject))
					{
						m_VisitGachapins.Remove(allGachapin.gameObject);
						m_WaitGachapins.Add(allGachapin.gameObject);
					}
				}
			}
			for (int num10 = 0; num10 < m_AllGachapins.Count; num10++)
			{
				m_AllGachapins[num10].gameObject.SetActive(false);
			}
		}
		if (EventController.IsPKidsOrderEventEnable())
		{
			for (int num11 = 0; num11 < m_AllMukkus.Count; num11++)
			{
				m_AllMukkus[num11].gameObject.SetActive(true);
			}
			if (m_VisitMukkus.Count >= 1 || !MukkuSettings.I.CanAppearEventCharacter())
			{
				return;
			}
			int num12 = 1 - m_VisitMukkus.Count;
			if (num12 == m_MukkusWaitTimeList.Count)
			{
				for (int num13 = 0; num13 < m_MukkusWaitTimeList.Count; num13++)
				{
					if (0 < GameController.GetDiffTime(m_MukkusWaitTimeList[num13].Key))
					{
						_SetUpMukkuManager(null);
						break;
					}
				}
				return;
			}
			if (m_MukkusWaitTimeList.Count < num12)
			{
				for (int num14 = m_MukkusWaitTimeList.Count; num14 < num12; num14++)
				{
					long time3 = MukkuSettings.I.GetClearTime();
					long v3 = MukkuSettings.I.GetClearTime();
					m_MukkusWaitTimeList.Add(new Pair<long, long>(GameController.GetAfterTime(time3), v3));
				}
				return;
			}
			int num15 = 0;
			while (num12 < m_MukkusWaitTimeList.Count)
			{
				m_MukkusWaitTimeList.RemoveAt(m_MukkusWaitTimeList.Count - 1);
				num15++;
				if (num15 > m_AllMukkus.Count)
				{
					break;
				}
			}
			return;
		}
		if (EventController.IsPKidsOrderEventTimeUp())
		{
			List<Vector3> list3 = new List<Vector3>();
			list3.Add(m_SpownerBox.localPosition);
			foreach (OrderShopMukkuManager allMukku in m_AllMukkus)
			{
				allMukku.m_CharaState = OrderShopCharaManager.State.WAITDEFAULT;
				allMukku.transform.localPosition = list3[0];
				if (m_VisitMukkus.Contains(allMukku.gameObject))
				{
					m_VisitMukkus.Remove(allMukku.gameObject);
					m_WaitMukkus.Add(allMukku.gameObject);
				}
			}
		}
		for (int num16 = 0; num16 < m_AllMukkus.Count; num16++)
		{
			m_AllMukkus[num16].gameObject.SetActive(false);
		}
	}

	private OrderShopCatManager _SetVisitor(Vector3? startPos, int orderId = -1, bool skipLineStart = false, CatLooks looks = null, List<OrderShopModel.SpecialPresent> specialPresents = null)
	{
		if (m_VisitorPosition.Count <= m_VisitCats.Count)
		{
			return null;
		}
		foreach (GameObject waitCat in m_WaitCats)
		{
			OrderShopCatManager component = waitCat.GetComponent<OrderShopCatManager>();
			if (component == null || component.CharaState != OrderShopCharaManager.State.WAITDEFAULT)
			{
				continue;
			}
			m_VisitCats.Add(waitCat);
			m_WaitCats.Remove(waitCat);
			if (startPos.HasValue)
			{
				waitCat.transform.localPosition = startPos.Value;
			}
			List<Vector3> list = new List<Vector3>();
			list.Add(waitCat.transform.localPosition);
			if (!skipLineStart)
			{
				list.Add(m_LineStartBox.localPosition);
			}
			list.Add(m_VisitorPrePosition[m_VisitCats.Count - 1]);
			list.Add(m_VisitorPosition[m_VisitCats.Count - 1]);
			if (orderId > -1)
			{
				component.SetCatParam(orderId, OrderShopCharaManager.State.MOVESTART, list, looks, specialPresents);
			}
			else if (IsFishingOrder())
			{
				component.SetCatParam(m_ShopOrderManager.GetFishOrderId(), OrderShopCharaManager.State.MOVESTART, list, looks, specialPresents);
			}
			else if (IsFlowerBedOrder())
			{
				component.SetCatParam(m_ShopOrderManager.GetReceptionFlowerBedOrderId(), OrderShopCharaManager.State.MOVESTART, list, looks, specialPresents);
			}
			else
			{
				component.SetCatParam(m_ShopOrderManager.GetOrderId(), OrderShopCharaManager.State.MOVESTART, list, looks, specialPresents);
			}
			if (0 < m_CatWaitTimeList.Count)
			{
				m_CatWaitTimeList = m_CatWaitTimeList.Where((long c) => c != m_CatWaitTimeList.Min()).ToList();
			}
			return component;
		}
		return null;
	}

	public OrderShopCatManager SetVisitor()
	{
		return _SetVisitor(null);
	}

	public OrderShopCatManager SetVisitor(Vector3 startPos)
	{
		return _SetVisitor(startPos);
	}

	public OrderShopCatManager SetVisitor(int orderId)
	{
		return _SetVisitor(null, orderId);
	}

	public OrderShopCatManager SetVisitor(Vector3 startPos, int orderId)
	{
		return _SetVisitor(startPos, orderId);
	}

	public OrderShopCatManager SetVisitor(Vector3 startPos, int orderId, bool skipLineStart, CatLooks looks, List<OrderShopModel.SpecialPresent> specialPresents)
	{
		return _SetVisitor(startPos, orderId, skipLineStart, looks, specialPresents);
	}

	public OrderShopFunassyiManager SetFunassy(Vector3 startPos, int orderId, bool skipLineStart, List<OrderShopModel.SpecialPresent> specialPresents)
	{
		return _SetUpFunassyManager(startPos, orderId, skipLineStart, specialPresents);
	}

	private OrderShopFunassyiManager _SetUpFunassyManager(Vector3? startPos, int orderId = -1, bool skipLineStart = false, List<OrderShopModel.SpecialPresent> specialPresents = null)
	{
		foreach (GameObject waitFuna in m_WaitFunas)
		{
			OrderShopFunassyiManager component = waitFuna.GetComponent<OrderShopFunassyiManager>();
			if (component == null || component.CharaState != OrderShopCharaManager.State.WAITDEFAULT)
			{
				continue;
			}
			m_VisitFunas.Add(waitFuna);
			m_WaitFunas.Remove(waitFuna);
			if (startPos.HasValue)
			{
				waitFuna.transform.localPosition = startPos.Value;
			}
			List<Vector3> list = new List<Vector3>();
			list.Add(waitFuna.transform.localPosition);
			if (!skipLineStart)
			{
				list.Add(m_LineStartBox.localPosition);
			}
			list.Add(m_FunaVisitorPrePosition[m_VisitFunas.Count - 1]);
			list.Add(m_FunaVisitorPosition[m_VisitFunas.Count - 1]);
			if (orderId == -1)
			{
				orderId = m_ShopOrderManager.GetRandomEventOrderId(FunassyiSettings.I.GetEventID());
			}
			component.SetFunaParam(orderId, OrderShopCharaManager.State.MOVESTART, list, specialPresents);
			if (0 < m_FunaWaitTimeList.Count)
			{
				m_FunaWaitTimeList = m_FunaWaitTimeList.Where((Pair<long, long> c) => c != m_FunaWaitTimeList.Min()).ToList();
			}
			return component;
		}
		return null;
	}

	public OrderShopGachapinManager SetGachapin(Vector3 startPos, int orderId, bool skipLineStart, List<OrderShopModel.SpecialPresent> specialPresents)
	{
		return _SetUpGachapinManager(startPos, orderId, skipLineStart, specialPresents);
	}

	private OrderShopGachapinManager _SetUpGachapinManager(Vector3? startPos, int orderId = -1, bool skippLineStart = false, List<OrderShopModel.SpecialPresent> specialPresents = null)
	{
		foreach (GameObject waitGachapin in m_WaitGachapins)
		{
			OrderShopGachapinManager component = waitGachapin.GetComponent<OrderShopGachapinManager>();
			if (component == null || component.CharaState != OrderShopCharaManager.State.WAITDEFAULT)
			{
				continue;
			}
			m_VisitGachapins.Add(waitGachapin);
			m_WaitGachapins.Remove(waitGachapin);
			if (startPos.HasValue)
			{
				waitGachapin.transform.localPosition = startPos.Value;
			}
			List<Vector3> list = new List<Vector3>();
			list.Add(waitGachapin.transform.localPosition);
			if (!skippLineStart)
			{
				list.Add(m_LineStartBox.localPosition);
			}
			list.Add(m_GachapinVisitorPrePosition[m_VisitGachapins.Count - 1]);
			list.Add(m_GachapinVisitorPosition[m_VisitGachapins.Count - 1]);
			if (orderId == -1)
			{
				orderId = m_ShopOrderManager.GetOrderId();
			}
			component.SetEventCharaParam(orderId, OrderShopCharaManager.State.MOVESTART, list, specialPresents);
			if (0 < m_GachapinsWaitTimeList.Count)
			{
				m_GachapinsWaitTimeList = m_GachapinsWaitTimeList.Where((Pair<long, long> c) => c != m_GachapinsWaitTimeList.Min()).ToList();
			}
			return component;
		}
		return null;
	}

	public OrderShopMukkuManager SetMukku(Vector3 startPos, int orderId, bool skipLineStart, List<OrderShopModel.SpecialPresent> specialPresents)
	{
		return _SetUpMukkuManager(startPos, orderId, skipLineStart, specialPresents);
	}

	private OrderShopMukkuManager _SetUpMukkuManager(Vector3? startPos, int orderId = -1, bool skippLineStart = false, List<OrderShopModel.SpecialPresent> specialPresents = null)
	{
		foreach (GameObject waitMukku in m_WaitMukkus)
		{
			OrderShopMukkuManager component = waitMukku.GetComponent<OrderShopMukkuManager>();
			if (component == null || component.CharaState != OrderShopCharaManager.State.WAITDEFAULT)
			{
				continue;
			}
			m_VisitMukkus.Add(waitMukku);
			m_WaitMukkus.Remove(waitMukku);
			if (startPos.HasValue)
			{
				waitMukku.transform.localPosition = startPos.Value;
			}
			List<Vector3> list = new List<Vector3>();
			list.Add(waitMukku.transform.localPosition);
			if (!skippLineStart)
			{
				list.Add(m_LineStartBox.localPosition);
			}
			list.Add(m_MukkuVisitorPrePosition[m_VisitMukkus.Count - 1]);
			list.Add(m_MukkuVisitorPosition[m_VisitMukkus.Count - 1]);
			if (orderId == -1)
			{
				orderId = m_ShopOrderManager.GetOrderId();
			}
			component.SetEventCharaParam(orderId, OrderShopCharaManager.State.MOVESTART, list, specialPresents);
			if (0 < m_MukkusWaitTimeList.Count)
			{
				m_MukkusWaitTimeList = m_MukkusWaitTimeList.Where((Pair<long, long> c) => c != m_MukkusWaitTimeList.Min()).ToList();
			}
			return component;
		}
		return null;
	}

	public void SetClearCat(int expNum, int orderId)
	{
		OrderShopCharaManager orderShopCharaManager = null;
		OrderShopCatManager orderShopCatManager = null;
		OrderShopFunassyiManager orderShopFunassyiManager = null;
		OrderShopGachapinManager orderShopGachapinManager = null;
		OrderShopMukkuManager orderShopMukkuManager = null;
		foreach (OrderShopCatManager allCat in m_AllCats)
		{
			if (allCat == m_SelectCat)
			{
				orderShopCharaManager = allCat;
				orderShopCatManager = allCat;
				break;
			}
		}
		foreach (OrderShopFunassyiManager allFuna in m_AllFunas)
		{
			if (allFuna == m_SelectCat)
			{
				orderShopCharaManager = allFuna;
				orderShopFunassyiManager = allFuna;
				break;
			}
		}
		foreach (OrderShopGachapinManager allGachapin in m_AllGachapins)
		{
			if (allGachapin == m_SelectCat)
			{
				orderShopCharaManager = allGachapin;
				orderShopGachapinManager = allGachapin;
				break;
			}
		}
		foreach (OrderShopMukkuManager allMukku in m_AllMukkus)
		{
			if (allMukku == m_SelectCat)
			{
				orderShopCharaManager = allMukku;
				orderShopMukkuManager = allMukku;
				break;
			}
		}
		if (orderShopCharaManager != null)
		{
			orderShopCharaManager.transform.localPosition = new Vector3(orderShopCharaManager.transform.localPosition.x + 1f, orderShopCharaManager.transform.localPosition.y - 1f, orderShopCharaManager.transform.localPosition.z - 1f);
			List<Vector3> list = new List<Vector3>();
			list.Add(orderShopCharaManager.transform.localPosition);
			list.Add(m_LineStartBox.localPosition);
			list.Add(m_SpownerBox.localPosition);
			orderShopCharaManager.SetCharaParam(OrderShopCharaManager.State.CLEARMOTION, list);
			m_ClearOrderId = orderId;
			CreateExp(expNum, orderShopCharaManager.transform);
		}
		UpformLine();
		if (orderShopCatManager != null)
		{
			int num = sInstance.m_VisitCats.Count + sInstance.m_CatWaitTimeList.Count;
			if (num < MaxVisitorCount())
			{
				m_CatWaitTimeList.Add(GameController.GetAfterTime(3L));
			}
		}
		if (orderShopFunassyiManager != null)
		{
			int num2 = sInstance.m_VisitFunas.Count + sInstance.m_FunaWaitTimeList.Count;
			if (num2 < 1)
			{
				long time = FunassyiSettings.I.GetClearTime();
				long v = FunassyiSettings.I.GetClearTime();
				m_FunaWaitTimeList.Add(new Pair<long, long>(GameController.GetAfterTime(time), v));
			}
		}
		if (orderShopGachapinManager != null)
		{
			int num3 = sInstance.m_VisitGachapins.Count + sInstance.m_GachapinsWaitTimeList.Count;
			if (num3 < 1)
			{
				long time2 = GachapinSettings.I.GetClearTime();
				long v2 = GachapinSettings.I.GetClearTime();
				m_GachapinsWaitTimeList.Add(new Pair<long, long>(GameController.GetAfterTime(time2), v2));
			}
		}
		if (orderShopMukkuManager != null)
		{
			int num4 = sInstance.m_VisitMukkus.Count + sInstance.m_MukkusWaitTimeList.Count;
			if (num4 < 1)
			{
				long time3 = MukkuSettings.I.GetClearTime();
				long v3 = MukkuSettings.I.GetClearTime();
				m_MukkusWaitTimeList.Add(new Pair<long, long>(GameController.GetAfterTime(time3), v3));
			}
		}
	}

	public void ClearCat()
	{
		foreach (OrderShopCatManager allCat in m_AllCats)
		{
			if (allCat == m_SelectCat)
			{
				m_WaitCats.Add(allCat.gameObject);
				m_VisitCats.Remove(allCat.gameObject);
				return;
			}
		}
		foreach (OrderShopFunassyiManager allFuna in m_AllFunas)
		{
			if (allFuna == m_SelectCat)
			{
				m_WaitFunas.Add(allFuna.gameObject);
				m_VisitFunas.Remove(allFuna.gameObject);
				return;
			}
		}
		foreach (OrderShopGachapinManager allGachapin in m_AllGachapins)
		{
			if (allGachapin == m_SelectCat)
			{
				m_WaitGachapins.Add(allGachapin.gameObject);
				m_VisitGachapins.Remove(allGachapin.gameObject);
				return;
			}
		}
		foreach (OrderShopMukkuManager allMukku in m_AllMukkus)
		{
			if (allMukku == m_SelectCat)
			{
				m_WaitMukkus.Add(allMukku.gameObject);
				m_VisitMukkus.Remove(allMukku.gameObject);
				break;
			}
		}
	}

	public void ByeBye(OrderShopCharaManager manager)
	{
		OrderShopCatManager orderShopCatManager = null;
		OrderShopFunassyiManager orderShopFunassyiManager = null;
		OrderShopGachapinManager orderShopGachapinManager = null;
		OrderShopMukkuManager orderShopMukkuManager = null;
		GameObject gameObject = null;
		foreach (OrderShopCatManager allCat in m_AllCats)
		{
			if (allCat.name == manager.name)
			{
				gameObject = allCat.gameObject;
				orderShopCatManager = allCat;
				break;
			}
		}
		foreach (OrderShopFunassyiManager allFuna in m_AllFunas)
		{
			if (allFuna.name == manager.name)
			{
				gameObject = allFuna.gameObject;
				orderShopFunassyiManager = allFuna;
				break;
			}
		}
		foreach (OrderShopGachapinManager allGachapin in m_AllGachapins)
		{
			if (allGachapin.name == manager.name)
			{
				gameObject = allGachapin.gameObject;
				orderShopGachapinManager = allGachapin;
				break;
			}
		}
		foreach (OrderShopMukkuManager allMukku in m_AllMukkus)
		{
			if (allMukku.name == manager.name)
			{
				gameObject = allMukku.gameObject;
				orderShopMukkuManager = allMukku;
				break;
			}
		}
		if (gameObject == null)
		{
			return;
		}
		gameObject.transform.localPosition = new Vector3(gameObject.transform.localPosition.x + 1f, gameObject.transform.localPosition.y - 1f, gameObject.transform.localPosition.z - 1f);
		List<Vector3> list = new List<Vector3>();
		list.Add(gameObject.transform.localPosition);
		list.Add(m_LineStartBox.localPosition);
		list.Add(m_SpownerBox.localPosition);
		manager.SetCharaParam(OrderShopCharaManager.State.BYEBYEMOTION, list);
		if (orderShopCatManager != null)
		{
			m_WaitCats.Add(gameObject);
			m_VisitCats.Remove(gameObject);
			int num = sInstance.m_VisitCats.Count + sInstance.m_CatWaitTimeList.Count;
			if (num < MaxVisitorCount())
			{
				m_CatWaitTimeList.Add(GameController.GetAfterTime(300L));
			}
		}
		if (orderShopFunassyiManager != null)
		{
			m_WaitFunas.Add(gameObject);
			m_VisitFunas.Remove(gameObject);
			int num2 = sInstance.m_VisitFunas.Count + sInstance.m_FunaWaitTimeList.Count;
			if (num2 < 1)
			{
				long time = FunassyiSettings.I.GetByeByeTime();
				long v = FunassyiSettings.I.GetByeByeTime();
				m_FunaWaitTimeList.Add(new Pair<long, long>(GameController.GetAfterTime(time), v));
			}
		}
		if (orderShopGachapinManager != null)
		{
			m_WaitGachapins.Add(gameObject);
			m_VisitGachapins.Remove(gameObject);
			int num3 = sInstance.m_VisitGachapins.Count + sInstance.m_GachapinsWaitTimeList.Count;
			if (num3 < 1)
			{
				long time2 = GachapinSettings.I.GetByeByeTime();
				long v2 = GachapinSettings.I.GetByeByeTime();
				m_GachapinsWaitTimeList.Add(new Pair<long, long>(GameController.GetAfterTime(time2), v2));
			}
		}
		if (orderShopMukkuManager != null)
		{
			m_WaitMukkus.Add(gameObject);
			m_VisitMukkus.Remove(gameObject);
			int num4 = sInstance.m_VisitMukkus.Count + sInstance.m_MukkusWaitTimeList.Count;
			if (num4 < 1)
			{
				long time3 = MukkuSettings.I.GetByeByeTime();
				long v3 = MukkuSettings.I.GetByeByeTime();
				m_MukkusWaitTimeList.Add(new Pair<long, long>(GameController.GetAfterTime(time3), v3));
			}
		}
		UpformLine();
	}

	public void ByeByeAllCat()
	{
		while (0 < m_VisitCats.Count)
		{
			GameObject gameObject = m_VisitCats[0];
			ByeBye(gameObject.GetComponent<OrderShopCharaManager>());
		}
	}

	public void UpformLine()
	{
		for (int i = 0; i < m_VisitCats.Count; i++)
		{
			List<Vector3> list = new List<Vector3>();
			OrderShopCharaManager component = m_VisitCats[i].GetComponent<OrderShopCharaManager>();
			if (component.CharaState == OrderShopCharaManager.State.WAITSHOP)
			{
				if (component.transform.localPosition != m_VisitorPosition[i])
				{
					list.Add(component.transform.localPosition);
					list.Add(m_VisitorPosition[i]);
					component.SetCharaParam(OrderShopCharaManager.State.MOVESTART, list);
				}
			}
			else
			{
				component.AddTargetPos(m_VisitorPosition[i], true);
			}
		}
	}

	public void CreateExp(int num, Transform cat)
	{
		GameObject gameObject = Object.Instantiate(m_ExpObj);
		gameObject.transform.parent = UIController.sInstance.m_ExperienceGauge.transform;
		Vector3 vector = GameController.sInstance.m_MainCamera.WorldToScreenPoint(cat.position);
		gameObject.transform.position = UIController.sInstance.m_UICamera.ScreenToWorldPoint(new Vector3(vector.x, vector.y, 0f));
		gameObject.transform.localPosition = new Vector3(gameObject.transform.localPosition.x, gameObject.transform.localPosition.y, -6f);
		gameObject.GetComponent<UIExpStarAnimation>().m_AddExpPoint = num;
		gameObject.GetComponent<UIExpStarAnimation>().m_OrderFlag = true;
		gameObject.GetComponent<UIExpStarAnimation>().m_OrderId = m_ClearOrderId;
	}

	private bool IsFishingOrder()
	{
		if (!TutorialController.IsTutorialEnd("FishingOrderComplete") && FishingController.GetLevel() < 4)
		{
			return false;
		}
		int num = 0;
		foreach (GameObject visitCat in m_VisitCats)
		{
			OrderShopCharaManager component = visitCat.GetComponent<OrderShopCharaManager>();
			if (GameController.sInstance.m_OrderList.IsFishingOrder(component.m_OrderId))
			{
				num++;
				if (num >= FishingController.GetFishingOrderLimit())
				{
					return false;
				}
			}
		}
		if (num == 0)
		{
			return true;
		}
		return Random.value < 0.5f;
	}

	private bool IsFlowerBedOrder()
	{
		if (PlayerController.GetLevel() < FlowerBedSettings.ORDER_UNLOCK_MIN_LEVEL || FlowerBedSettings.ORDER_UNLOCK_MAX_LEVEL < PlayerController.GetLevel())
		{
			return false;
		}
		int num = 0;
		foreach (GameObject visitCat in m_VisitCats)
		{
			OrderShopCharaManager component = visitCat.GetComponent<OrderShopCharaManager>();
			if (GameController.sInstance.m_OrderList.IsFlowerBedOrder(component.m_OrderId))
			{
				num++;
				if (FlowerBedSettings.ORDER_MAX_CAT_COUNT <= num)
				{
					return false;
				}
			}
		}
		if (num == 0)
		{
			return true;
		}
		return Random.value < FlowerBedSettings.ORDER_RATE;
	}
}
