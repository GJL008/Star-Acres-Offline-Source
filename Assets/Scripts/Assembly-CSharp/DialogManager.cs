using System.Collections.Generic;
using UnityEngine;

public class DialogManager : Singleton<DialogManager>
{
	private Transform m_RubyPrefab;

	private Transform m_CoinPrefab;

	private Transform m_EventCurrencyPrefab;

	private int MONEY_DEFAULT_Z_ORDER = 490;

	private int MONEY_WEIGHT_Z_ORDER = -35;

	private int EVENT_CURRENCY_DEFAULT_Z_ORDER = 455;

	private int EVENT_CURRENCY_Z_ORDER;

	private int DIALOG_DEFAULT_Z_ORDER = -600;

	private int DIALOG_WEIGHT_Z_ORDER = -40;

	private DialogBase m_ForefrontPanel;

	private Stack<DialogBase> m_StackPanelManager = new Stack<DialogBase>();

	private int ___StackCount;

	private DialogBase[] ___Stack;

	public DialogBase ForefrontPanel
	{
		get
		{
			return m_ForefrontPanel;
		}
		set
		{
			m_ForefrontPanel = value;
		}
	}

	protected override void Initialize()
	{
	}

	private void Awake()
	{
	}

	public bool IsForefront(DialogBase manager)
	{
		return manager == m_ForefrontPanel;
	}

	public bool IsShowingDialog()
	{
		return m_ForefrontPanel != null;
	}

	public bool HasOpenedDialog(DialogBase manager)
	{
		return m_StackPanelManager.Contains(manager);
	}

	public void ClearStack()
	{
		m_StackPanelManager.Clear();
	}

	public void ResetStaticValues()
	{
		m_StackPanelManager.Clear();
		m_ForefrontPanel = null;
	}

	public void Open(DialogBase nextOpenPanel)
	{
		if (m_ForefrontPanel != null)
		{
			if (m_ForefrontPanel.IsPanelStackEnable)
			{
				m_StackPanelManager.Push(m_ForefrontPanel);
			}
			else
			{
				m_ForefrontPanel.transform.localPosition += Vector3.forward * DIALOG_WEIGHT_Z_ORDER;
			}
		}
		m_ForefrontPanel = nextOpenPanel;
	}

	public void ReplaceOpen(DialogBase nextOpenPanel)
	{
		m_ForefrontPanel = nextOpenPanel;
	}

	public void StartOpenDialog(bool isPriceVisible, bool isBackgroundVisible)
	{
		if (m_ForefrontPanel.m_TutorialFlag)
		{
			return;
		}
		m_ForefrontPanel.transform.position = new Vector3(m_ForefrontPanel.transform.position.x, m_ForefrontPanel.transform.position.y, DIALOG_DEFAULT_Z_ORDER + m_StackPanelManager.Count * DIALOG_WEIGHT_Z_ORDER);
		BackGroundAnimation.sInstance.Reposition(Singleton<DialogManager>.I.ForefrontPanel);
		BackGroundAnimation.sInstance.ClearColor();
		BackGroundAnimation.sInstance.SetBg(isBackgroundVisible);
		if (isPriceVisible && m_RubyPrefab != null && m_CoinPrefab != null)
		{
			m_RubyPrefab.localPosition = new Vector3(m_RubyPrefab.localPosition.x, m_RubyPrefab.localPosition.y, m_ForefrontPanel.transform.localPosition.z + (float)MONEY_WEIGHT_Z_ORDER);
			m_CoinPrefab.localPosition = new Vector3(m_CoinPrefab.localPosition.x, m_CoinPrefab.localPosition.y, m_ForefrontPanel.transform.localPosition.z + (float)MONEY_WEIGHT_Z_ORDER);
			if (EventController.IsPKidsCoinTradeEnable())
			{
				m_EventCurrencyPrefab.localPosition = new Vector3(m_EventCurrencyPrefab.localPosition.x, m_EventCurrencyPrefab.localPosition.y, m_ForefrontPanel.transform.localPosition.z + (float)EVENT_CURRENCY_Z_ORDER);
			}
		}
	}

	public void StartCloseDialog()
	{
		if (m_ForefrontPanel.m_TutorialFlag)
		{
			return;
		}
		if (m_StackPanelManager.Count > 0)
		{
			DialogBase manager = m_StackPanelManager.Peek();
			BackGroundAnimation.sInstance.Reposition(manager);
			if (!(m_RubyPrefab != null) || !(m_CoinPrefab != null))
			{
				return;
			}
			Vector3 localPosition = new Vector3(m_RubyPrefab.localPosition.x, m_RubyPrefab.localPosition.y, MONEY_DEFAULT_Z_ORDER);
			Vector3 localPosition2 = new Vector3(m_CoinPrefab.localPosition.x, m_CoinPrefab.localPosition.y, MONEY_DEFAULT_Z_ORDER);
			Vector3 localPosition3 = new Vector3(m_EventCurrencyPrefab.localPosition.x, m_EventCurrencyPrefab.localPosition.y, EVENT_CURRENCY_DEFAULT_Z_ORDER);
			foreach (DialogBase item in m_StackPanelManager)
			{
				if (item.IsMoneyEnable())
				{
					localPosition = new Vector3(m_RubyPrefab.localPosition.x, m_RubyPrefab.localPosition.y, item.transform.localPosition.z + (float)MONEY_WEIGHT_Z_ORDER);
					localPosition2 = new Vector3(m_CoinPrefab.localPosition.x, m_CoinPrefab.localPosition.y, item.transform.localPosition.z + (float)MONEY_WEIGHT_Z_ORDER);
					if (EventController.IsPKidsCoinTradeEnable())
					{
						localPosition3 = new Vector3(m_EventCurrencyPrefab.localPosition.x, m_EventCurrencyPrefab.localPosition.y, item.transform.localPosition.z + (float)EVENT_CURRENCY_Z_ORDER);
					}
					break;
				}
			}
			m_RubyPrefab.localPosition = localPosition;
			m_CoinPrefab.localPosition = localPosition2;
			if (EventController.IsPKidsCoinTradeEnable())
			{
				m_EventCurrencyPrefab.localPosition = localPosition3;
			}
			return;
		}
		BackGroundAnimation.sInstance.ResetPosition();
		BackGroundAnimation.sInstance.SetBg(false);
		if (m_RubyPrefab != null && m_CoinPrefab != null)
		{
			m_RubyPrefab.localPosition = new Vector3(m_RubyPrefab.localPosition.x, m_RubyPrefab.localPosition.y, MONEY_DEFAULT_Z_ORDER);
			m_CoinPrefab.localPosition = new Vector3(m_CoinPrefab.localPosition.x, m_CoinPrefab.localPosition.y, MONEY_DEFAULT_Z_ORDER);
			if (EventController.IsPKidsCoinTradeEnable())
			{
				m_EventCurrencyPrefab.localPosition = new Vector3(m_EventCurrencyPrefab.localPosition.x, m_EventCurrencyPrefab.localPosition.y, EVENT_CURRENCY_DEFAULT_Z_ORDER);
			}
		}
	}

	public void FinishCloseDialog()
	{
		m_ForefrontPanel = null;
		if (m_StackPanelManager.Count > 0)
		{
			TouchController.m_TouchableFlag = false;
			m_ForefrontPanel = m_StackPanelManager.Pop();
			if (m_ForefrontPanel.name == "DialogLoginBonus")
			{
				m_ForefrontPanel.SetState(PanelState.OPENED);
			}
		}
	}

	public void RepositionMoneyUI(bool isVisible)
	{
		if (m_RubyPrefab == null || m_CoinPrefab == null)
		{
			return;
		}
		if (isVisible)
		{
			m_RubyPrefab.localPosition = new Vector3(m_RubyPrefab.localPosition.x, m_RubyPrefab.localPosition.y, m_ForefrontPanel.transform.localPosition.z + (float)MONEY_WEIGHT_Z_ORDER);
			m_CoinPrefab.localPosition = new Vector3(m_CoinPrefab.localPosition.x, m_CoinPrefab.localPosition.y, m_ForefrontPanel.transform.localPosition.z + (float)MONEY_WEIGHT_Z_ORDER);
			if (EventController.IsPKidsCoinTradeEnable())
			{
				m_EventCurrencyPrefab.localPosition = new Vector3(m_EventCurrencyPrefab.localPosition.x, m_EventCurrencyPrefab.localPosition.y, m_ForefrontPanel.transform.localPosition.z + (float)MONEY_WEIGHT_Z_ORDER);
			}
		}
		else
		{
			m_RubyPrefab.localPosition = new Vector3(m_RubyPrefab.localPosition.x, m_RubyPrefab.localPosition.y, MONEY_DEFAULT_Z_ORDER);
			m_CoinPrefab.localPosition = new Vector3(m_CoinPrefab.localPosition.x, m_CoinPrefab.localPosition.y, MONEY_DEFAULT_Z_ORDER);
			if (EventController.IsPKidsCoinTradeEnable())
			{
				m_EventCurrencyPrefab.localPosition = new Vector3(m_EventCurrencyPrefab.localPosition.x, m_EventCurrencyPrefab.localPosition.y, EVENT_CURRENCY_DEFAULT_Z_ORDER);
			}
		}
	}

	private void Update()
	{
		if (___StackCount != m_StackPanelManager.Count)
		{
			___StackCount = m_StackPanelManager.Count;
			___Stack = m_StackPanelManager.ToArray();
		}
		if (m_RubyPrefab == null || m_CoinPrefab == null || m_EventCurrencyPrefab == null)
		{
			GameObject gameObject = GameObject.Find("UI");
			if (gameObject != null)
			{
				m_RubyPrefab = gameObject.transform.Find("Ruby").transform;
				m_CoinPrefab = gameObject.transform.Find("Money").transform;
				m_EventCurrencyPrefab = gameObject.transform.Find("EventCurrency").transform;
			}
		}
	}
}
