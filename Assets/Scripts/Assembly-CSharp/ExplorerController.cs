using System.Collections.Generic;
using UnityEngine;

public class ExplorerController : MonoBehaviour
{
	private const FunctionType m_MyFunctionType = FunctionType.EXPLORER;

	public static ExplorerController sInstance;

	[SerializeField]
	private GameObject m_ExplorerLocater;

	[SerializeField]
	public GameObject m_ExplorerCave;

	[SerializeField]
	public ExtendBuildingObject m_BrokenExplorerCave;

	[SerializeField]
	public ExplorerManager m_ExplorerManager;

	private static bool m_GetRuby;

	private static int m_GetRubyCount;

	private static bool m_RequestFinished;

	private ExplorerController()
	{
	}

	private void Awake()
	{
		sInstance = this;
	}

	private void UnlockExplorer()
	{
		m_ExplorerLocater.SetActive(true);
	}

	public void OnFunctionInfoLoaded()
	{
		UnlockExplorer();
	}

	public void OnFriendFunctionInfoLoaded()
	{
		UnlockExplorer();
	}

	public static void SetLetteryRubyResult(bool result)
	{
		m_GetRuby = result;
	}

	public static bool GetLotteryRubyResult()
	{
		return m_GetRuby;
	}

	public static int GetLotteryRubyCount()
	{
		return m_GetRubyCount;
	}

	public static bool GetRequestFinished()
	{
		return m_RequestFinished;
	}

	public static Transform GetScoopFactory()
	{
		return GameObject.Find("Game").transform.Find("ExplorerLocater/ExplorerCave/SCOOPFACTORY");
	}

	public void SetSaveDataToBroken(long startTime, bool hasExtended)
	{
		m_BrokenExplorerCave.SetSaveData(startTime, hasExtended);
		if (hasExtended)
		{
			UnlockExploring();
		}
		else
		{
			LockExploring();
		}
	}

	public ExplorerModel.BrokenInfo GetBrokenInfo()
	{
		ExplorerModel.BrokenInfo brokenInfo = new ExplorerModel.BrokenInfo();
		brokenInfo.extendStartTime = m_BrokenExplorerCave.GetExtendStartTime().ToString();
		brokenInfo.hasExtended = m_BrokenExplorerCave.HasExtended();
		return brokenInfo;
	}

	public void LockExploring()
	{
		m_BrokenExplorerCave.gameObject.SetActive(true);
		m_ExplorerCave.gameObject.SetActive(false);
	}

	public void UnlockExploring()
	{
		m_BrokenExplorerCave.gameObject.SetActive(false);
		m_ExplorerCave.gameObject.SetActive(true);
	}

	public bool HasExtended()
	{
		return m_BrokenExplorerCave.HasExtended();
	}

	public void SetSaveDataToExploring(string item, string time, List<string> deliverables, bool isExploring)
	{
		if (string.IsNullOrEmpty(item) || ItemList.NONE.ToString() == item)
		{
			return;
		}
		m_ExplorerManager.m_ExplorerItem = GameController.GetItemNameByName(item);
		m_ExplorerManager.m_ExplorerTime = ExplorerParameterSettingsUtil.I.SetExploringTime(m_ExplorerManager.m_ExplorerItem);
		m_ExplorerManager.m_StartExplorerTime = long.Parse(time);
		foreach (string deliverable in deliverables)
		{
			m_ExplorerManager.m_DeliverableItems.Add(GameController.GetItemNameByName(deliverable));
		}
		if (m_ExplorerManager.m_DeliverableItems.Count != 0)
		{
			m_ExplorerManager.FinishExploring();
		}
		if (isExploring)
		{
			m_ExplorerManager.m_Cat = CatController.ResumeExplorer(m_ExplorerManager);
			m_ExplorerManager.Exploring();
		}
	}

	public ExplorerModel.ExploringInfo GetExploringInfo()
	{
		ExplorerModel.ExploringInfo exploringInfo = new ExplorerModel.ExploringInfo();
		exploringInfo.item = m_ExplorerManager.m_ExplorerItem.ToString();
		exploringInfo.time = m_ExplorerManager.m_StartExplorerTime.ToString();
		foreach (ItemList deliverableItem in m_ExplorerManager.m_DeliverableItems)
		{
			exploringInfo.deliverables.Add(deliverableItem.ToString());
		}
		if (m_ExplorerManager.m_ExplorerState == ExplorerManager.ExplorerState.EXPLORING)
		{
			exploringInfo.isExploring = true;
		}
		return exploringInfo;
	}

	public void sendExploringRubyRequest()
	{
		SetLetteryRubyResult(false);
		m_RequestFinished = false;
		m_GetRubyCount = 0;
		Singleton<HTTPRequest2>.I.RequestAPI("/explorer/rubylottery", (ExplorerRubyLotteryModel result) =>
		{
			if (result != null)
			{
				Debug.Log("[exploringRuby]" + result.IS_WIN);
				Debug.Log("[exploringRubyCount]" + result.RUBY_COUNT);
				SetLetteryRubyResult(result.IS_WIN);
				m_RequestFinished = true;
				if (result.IS_WIN)
				{
					m_GetRubyCount = result.RUBY_COUNT;
				}
				else
				{
					m_GetRubyCount = 0;
				}
			}
			else
			{
				SetLetteryRubyResult(false);
				m_RequestFinished = true;
				m_GetRubyCount = 0;
			}
			SetConnectionIcon(true);
		}, () =>
		{
			Debug.Log("[exploringRuby]network error");
			SetLetteryRubyResult(false);
			m_RequestFinished = true;
			m_GetRubyCount = 0;
			SetConnectionIcon(true);
		});
	}

	private void SetConnectionIcon(bool flag)
	{
		WebRequest.sInstance.m_VisibleConnectingPanel = flag;
	}
}
