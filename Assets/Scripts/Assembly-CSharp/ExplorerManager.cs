using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExplorerManager : MonoBehaviour
{
	public enum ExplorerState
	{
		NONE = -1,
		EXPLORING = 0,
		FINISH = 1
	}

	[Serializable]
	public class TruckParam
	{
		public Vector3 entryPoint;

		public Vector3 jumpPoint;

		public Vector3 ridePoint;

		public Vector3 middlePoint;

		public Vector3 throwPoint;

		public Vector3 offset;
	}

	public ExplorerState m_ExplorerState = ExplorerState.NONE;

	public ItemList m_ExplorerItem = ItemList.NONE;

	public List<ItemList> m_DeliverableItems;

	public exSprite[] m_Deliverables;

	public float m_ExplorerTime;

	public long m_StartExplorerTime;

	public float m_ElapsedTime;

	public long m_FinishExplorerTime;

	public GameObject m_GetItem;

	public GameObject m_SandbagParent;

	public int m_EntryGrid = 822;

	[HideInInspector]
	public Character m_Cat;

	private CharacterState_Explorer m_ExplorerCat;

	private bool m_ExplorerFlag;

	private bool m_IsWorkingCat;

	private bool m_GetItemEnable;

	private float m_DeltaTime;

	[SerializeField]
	public TruckParam m_TruckParam;

	public bool IsWorkingCat { get; set; }

	private void Start()
	{
		IsWorkingCat = false;
		if (m_StartExplorerTime != 0L && m_ExplorerItem != ItemList.NONE)
		{
			m_ExplorerTime = ExplorerParameterSettingsUtil.I.SetExploringTime(m_ExplorerItem);
			m_ExplorerFlag = true;
			m_ExplorerState = ExplorerState.EXPLORING;
		}
	}

	private void Update()
	{
		if (m_ExplorerFlag)
		{
			Exploring();
		}
		if (m_ExplorerState == ExplorerState.FINISH)
		{
			PlaySandbagAnimation(false);
		}
	}

	public int GetSideDiamond()
	{
		return GameController.GetDiamondSide(ItemList.EXPLORERCAVE);
	}

	public void OnTap()
	{
		if (m_ExplorerState == ExplorerState.FINISH && Singleton<DialogManager>.I.ForefrontPanel == null && m_GetItemEnable)
		{
			StartCoroutine(GetDeliverables());
		}
	}

	public bool IsGetItemEnable()
	{
		return m_GetItemEnable;
	}

	public void StartExploring(string toolName)
	{
		if (m_ExplorerState == ExplorerState.NONE)
		{
			ItemListParam itemList = GameController.sInstance.m_ItemList;
			m_ExplorerState = ExplorerState.EXPLORING;
			m_ExplorerItem = (ItemList)(int)Enum.Parse(typeof(ItemList), toolName);
			PlayerController.AddItemCount(m_ExplorerItem, -1);
			UIController.SetExplorerToolItemCount(m_ExplorerItem);
			m_ExplorerTime = ExplorerParameterSettingsUtil.I.SetExploringTime(m_ExplorerItem);
			m_ExplorerFlag = true;
			m_StartExplorerTime = GameController.GetNowTime();
			m_FinishExplorerTime = 0L;
			m_Cat = CatController.Explorer(this);
			IsWorkingCat = true;
			if (!TutorialController.IsTutorialEnd("LetsExplorer"))
			{
				Tutorial_LetsExplorer.OnTapUseScoop();
			}
		}
	}

	public void FinishExploring()
	{
		m_ExplorerFlag = false;
		m_ExplorerState = ExplorerState.FINISH;
		m_GetItemEnable = true;
		m_DeltaTime = 0f;
		m_StartExplorerTime = 0L;
		m_FinishExplorerTime = GameController.GetNowTime();
		SetDeverables();
		m_Cat = null;
		if (!TutorialController.IsTutorialEnd("LetsExplorer"))
		{
			Tutorial_LetsExplorer.OnFinishExploring();
		}
	}

	public void Exploring()
	{
		if (!m_ExplorerFlag)
		{
			m_ExplorerFlag = true;
		}
		m_DeltaTime = GameController.GetDiffTime(m_StartExplorerTime);
		m_ElapsedTime = GameController.GetDiffTime(m_StartExplorerTime);
		if (m_DeltaTime < 0f)
		{
			m_StartExplorerTime = GameController.GetNowTime();
		}
		if (!(m_DeltaTime > m_ExplorerTime))
		{
			return;
		}
		if (!TutorialController.IsTutorialEnd("LetsExplorer") && !Tutorial_LetsExplorer.IsFinishExploring())
		{
			m_DeliverableItems.Add(ItemList.EXPLORERSILVER);
			m_DeliverableItems.Add(ItemList.EXPLORERSILVER);
			m_DeliverableItems.Add(ItemList.EXPLORERSILVER);
			m_DeliverableItems.Add(ItemList.EXPLORERSILVER);
			m_DeliverableItems.Add(ItemList.EXPLORERGOLD);
			m_DeliverableItems.Add(ItemList.EXPLORERGOLD);
		}
		else
		{
			int num = UnityEngine.Random.Range(ExplorerParameterSettingsUtil.I.SetExploringMinDeliverablesAtOneTime(m_ExplorerItem), ExplorerParameterSettingsUtil.I.SetExploringMaxDeliverablesAtOneTime(m_ExplorerItem) + 1);
			Debug.LogError("Count: " + num);
			for (int i = 0; i < num; i++)
			{
				m_DeliverableItems.Add(ExplorerParameterSettingsUtil.I.LotMineral(m_ExplorerItem));
			}
		}
		FinishExploring();
	}

	public IEnumerator GetDeliverables()
	{
		m_GetItemEnable = false;
		Dictionary<ItemList, int> getItems = new Dictionary<ItemList, int>();
		foreach (ItemList getItem in m_DeliverableItems)
		{
			ItemListParam.InnerClass itemParam = GameController.sInstance.m_ItemList.Param[(int)getItem];
			int itemCount = ((itemParam.FacilityItemCount <= 1) ? 1 : itemParam.FacilityItemCount);
			switch (itemParam.ShopType)
			{
			case ShopType.DECORATION:
			case ShopType.SEASON:
			case ShopType.NONSEASON:
				PlayerController.AddBoxItemList(getItem, itemCount);
				break;
			default:
				PlayerController.AddItemCount(getItem, itemCount);
				break;
			}
			if (getItems.ContainsKey(getItem))
			{
				Dictionary<ItemList, int> dictionary2;
				Dictionary<ItemList, int> dictionary = (dictionary2 = getItems);
				ItemList key2;
				ItemList key = (key2 = getItem);
				int num = dictionary2[key2];
				dictionary[key] = num + itemCount;
			}
			else
			{
				getItems.Add(getItem, itemCount);
			}
		}
		yield return null;
		if (TutorialController.IsTutorialEnd("LetsExplorer"))
		{
			ExplorerController.sInstance.sendExploringRubyRequest();
		}
		yield return null;
		StartCoroutine(UIController.OpenExplorerItemDialog(this));
		if (TutorialController.IsTutorialEnd("LetsExplorer"))
		{
			while (!ExplorerController.GetRequestFinished())
			{
				yield return null;
			}
		}
		m_DeliverableItems.Clear();
		m_SandbagParent.SetActive(false);
		yield return null;
		SetDeverables();
	}

	public void SetDeverables()
	{
		for (int i = 0; i < m_Deliverables.Length; i++)
		{
			m_Deliverables[i].gameObject.SetActive(false);
		}
		m_SandbagParent.SetActive(true);
		if (GetDeverabelsCount() == 0)
		{
			m_ExplorerState = ExplorerState.NONE;
			m_ExplorerItem = ItemList.NONE;
			m_SandbagParent.SetActive(false);
		}
	}

	public void PlaySandbagAnimation(bool working)
	{
		m_SandbagParent.SetActive(true);
		if (working)
		{
			m_SandbagParent.GetComponent<Animation>().Play(m_SandbagParent.name + "_Working");
		}
		else
		{
			m_SandbagParent.GetComponent<Animation>().Play(m_SandbagParent.name + "_Finish");
		}
	}

	private IEnumerator CreateGetItem(ItemList itemName, int count)
	{
		for (int i = 0; i < count; i++)
		{
			GameObject item = UnityEngine.Object.Instantiate(m_GetItem);
			item.transform.parent = UIController.sInstance.m_ShutterIcon;
			Vector3 screenPos = GameController.sInstance.m_MainCamera.WorldToScreenPoint(m_Deliverables[0].transform.position);
			item.transform.position = UIController.sInstance.m_UICamera.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, 0f));
			item.transform.localPosition = new Vector3(item.transform.localPosition.x, item.transform.localPosition.y, 1f);
			item.GetComponent<UIGetItemAnimation>().SetItemSprite(itemName);
			yield return new WaitForSeconds(0.5f);
		}
	}

	public int GetDeverabelsCount()
	{
		return m_DeliverableItems.Count;
	}

	public void SkipTime()
	{
		if (m_ExplorerFlag)
		{
			m_StartExplorerTime = GameController.GetNowTime() - (long)m_ExplorerTime * 10000000;
		}
	}

	public void SendSkipTimeActionLog(bool isSkipAll, string useRuby, UseRubyType useRubyType)
	{
		if (m_ExplorerFlag)
		{
			SendLog(m_ExplorerItem, useRuby, 1, useRubyType);
		}
	}

	private void SendLog(ItemList itemList, string useRuby, int count, UseRubyType useRubyType)
	{
		string empty = string.Empty;
		string facility = string.Empty;
		if (itemList != ItemList.NONE)
		{
			empty = itemList.ToString();
			facility = base.transform.parent.name.ToString();
		}
		else
		{
			empty = base.name;
		}
		WebRequest.sInstance.sendSkiptimeActionLog(useRubyType.ToString(), empty, facility, count, useRuby);
	}
}
