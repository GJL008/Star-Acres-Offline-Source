using System;
using System.Collections.Generic;
using UnityEngine;

public class ProcessingFacilityUI2 : MonoBehaviour
{
	public enum UIState
	{
		NONE = -1,
		STARTOPEN = 0,
		OPEN = 1,
		OPENED = 2,
		TURNBOARD = 3,
		TURNEND = 4,
		CLOSE = 5
	}

	public enum FacilityUIBoardState
	{
		NONE = -1,
		FRONT = 0,
		BACK = 1
	}

	[Serializable]
	public class Informations
	{
		public GameObject m_GoodsInfromation;

		public ItemIconSprite[] m_Material;

		public FlowerColorPalette[] m_ColorPalettes;

		public TextMeshHelper m_TargetName;

		public TextMeshHelper m_TargetTime;

		public TextMeshHelper m_CookButtonText;
	}

	private static Vector3 RESERVE_ITEM_MAIN_POS = new Vector3(0f, 70f, -2f);

	private static Vector3 RESERVE_ITEM_SUB_POS = new Vector3(0f, 35f, -2f);

	private static readonly int MAX_MATERIAL_NUMBER = 4;

	private Color[] bgColors = new Color[8]
	{
		new Color(1f, 0.57f, 0.55f, 1f),
		new Color(1f, 0.78f, 0.24f, 1f),
		new Color(0.38f, 0.8f, 1f, 1f),
		new Color(0.86f, 1f, 0.38f, 1f),
		new Color(0.93f, 0.72f, 1f, 1f),
		new Color(1f, 0.57f, 0.55f, 1f),
		new Color(1f, 0.78f, 0.24f, 1f),
		new Color(0.38f, 0.8f, 1f, 1f)
	};

	private static ProcessingFacilityUI2 _sInstance;

	public FacilityReserveAnimation m_ReserveAnimation;

	public exSpriteBorder m_BgWaku;

	public exSpriteBorder m_BgBase;

	public exSprite m_BgTile;

	public exSprite m_ArrowSprite;

	public TextMesh m_AccountText;

	public GameObject m_FrontPage;

	public GameObject[] m_MenuItemButton;

	private GameObject m_SelectButton;

	public GameObject m_AddPageButton;

	public GameObject m_DegPageButton;

	public List<Informations> m_Infos;

	public GameObject m_UseItemUISprite;

	public GameObject[] m_ReserveFrameList;

	public exSprite[] m_ReserveItemList;

	public exSpriteBorder m_ReserveGrowMeter;

	public TextMeshHelper m_ReserveGrowTimerFont;

	public GameObject m_ReserveShortTimeBtn;

	public TextMeshHelper m_ReserveShortTimeRubyFont;

	public GameObject m_ReserveEffect;

	public GameObject m_ReserveAddSpace;

	public TextMeshHelper m_ReserveAddSpaceRubyFont;

	public GameObject m_ReserveTopLine;

	public GameObject m_ReserveBottomLine;

	public ProcessingFacilityManager m_FacilityManager;

	private UIState m_UIState;

	private FacilityUIBoardState m_UIBoardState;

	private int[] m_NeedItemCount = new int[4];

	private List<GameObject> m_UseItemObjList = new List<GameObject>();

	private float m_TurnDeltaTime;

	private bool m_TurnAnimFlag;

	private float m_CloseDelayDeltaTime;

	private float m_CloseDelayEndTime = 5f;

	private int m_ReserveAddSpaceRubyCount;

	private int m_ReserveShortTimeRubyCount;

	private int m_Page;

	public ItemList m_TargetItem;

	private List<exSprite> m_UpdateSprites = new List<exSprite>();

	private bool debug_flag = true;

	public static ProcessingFacilityUI2 sInstance
	{
		get
		{
			if (_sInstance == null)
			{
				GameObject gameObject = GameObject.Find("UI");
				if (gameObject == null)
				{
					return null;
				}
				UnityEngine.Object obj = Resources.Load("Dialog/FacilityPopUp");
				if (obj == null)
				{
					return null;
				}
				GameObject gameObject2 = UnityEngine.Object.Instantiate(obj) as GameObject;
				if (gameObject2 == null)
				{
					return null;
				}
				Vector3 localPosition = gameObject2.transform.localPosition;
				gameObject2.transform.parent = gameObject.transform;
				gameObject2.transform.localPosition = localPosition;
				gameObject2.name = "FacilityPopUp";
				_sInstance = gameObject2.GetComponent<ProcessingFacilityUI2>();
			}
			return _sInstance;
		}
	}

	public void ButtonPressed(ButtonManager iButton)
	{
		for (int i = 0; i < m_MenuItemButton.Length; i++)
		{
			if (iButton.name == m_MenuItemButton[i].name)
			{
				if (m_Page > 0)
				{
					SetTargetItem(m_FacilityManager.m_ItemMenuList[i + m_Page * m_MenuItemButton.Length], i, m_FacilityManager.m_ProcessingFacilityId);
				}
				else
				{
					SetTargetItem(m_FacilityManager.m_ItemMenuList[i], i, m_FacilityManager.m_ProcessingFacilityId);
				}
				TutorialController.OnTapPopupItem(iButton.name);
				break;
			}
		}
		switch (iButton.name)
		{
		case "CookButton":
			CookButtonAnimationManager.sInstance.StopAnimate();
			break;
		}
	}

	public void ButtonMoved(ButtonManager iButton)
	{
		switch (iButton.name)
		{
		case "CookButton":
			CookButtonAnimationManager.sInstance.StartAnimate();
			break;
		}
	}

	public void ButtonReleased(ButtonManager iButton)
	{
		switch (iButton.name)
		{
		case "CloseButton":
			OnEscape();
			break;
		case "AddSpace":
			UIController.OpenUseRubyDialog(m_ReserveAddSpaceRubyCount, base.gameObject, "extend");
			break;
		case "ShortTimeBtn":
			UIController.OpenUseRubyDialog(m_ReserveShortTimeRubyCount, base.gameObject, "skiptime");
			break;
		case "ReturnButton":
			if (m_UIState == UIState.OPEN)
			{
				Transform[] sortFrames = ShutterParentManager.sInstance.m_SortFrames;
				foreach (Transform transform in sortFrames)
				{
					transform.gameObject.SetActive(false);
				}
				ShutterNormalManager.sInstance.SetInnerShutter();
			}
			TutorialController.OnTapButton(Tutorial.ButtonType.FACILITY_RETURN);
			break;
		case "CookButton":
			if (m_FacilityManager.GetCompletionItemCount() == m_FacilityManager.m_CompletionItem.Length)
			{
				CloseUI();
				break;
			}
			StartMakeItem();
			CookButtonAnimationManager.sInstance.StartAnimate();
			break;
		case "AddPage":
			AddPage();
			break;
		case "DegPage":
			DegPage();
			break;
		}
	}

	public static bool isActive(bool force = false)
	{
		if (_sInstance != null && (_sInstance.gameObject.activeSelf || force))
		{
			return true;
		}
		return false;
	}

	private void FixedUpdate()
	{
		SpriteUtility.RendererEnabledIfLoadCompleted(m_UpdateSprites);
	}

	private void Update()
	{
		if (m_FacilityManager.m_WaitTimeList.Count > 0)
		{
			SetTimer();
		}
		if (Input.GetKeyDown(KeyCode.Escape))
		{
			OnEscape();
		}
	}

	public void OpenUI(ProcessingFacilityManager facility)
	{
		m_UpdateSprites.Clear();
		m_FacilityManager = facility;
		if (m_AccountText != null)
		{
			m_AccountText.gameObject.SetActive(false);
		}
		if (m_FacilityManager.IsBaitFactory())
		{
			if (m_AccountText != null)
			{
				m_AccountText.gameObject.SetActive(true);
			}
			UIController.SetFishingUI(true, true);
		}
		m_AddPageButton.SetActive(false);
		m_DegPageButton.SetActive(false);
		if (m_FacilityManager.m_ItemMenuList.Count >= m_MenuItemButton.Length)
		{
			int num = 0;
			for (int i = 0; i < m_FacilityManager.m_ItemMenuList.Count; i++)
			{
				if (FishingController.IsUnlockBait(m_FacilityManager.m_ItemMenuList[i]))
				{
					num++;
				}
			}
			int num2 = m_MenuItemButton.Length;
			if (num > num2 || (num % num2 == 0 && m_FacilityManager.m_ItemMenuList.Count != num))
			{
				m_AddPageButton.SetActive(true);
			}
		}
		ItemListParam itemList = GameController.sInstance.m_ItemList;
		m_BgWaku.scale = Vector2.one;
		m_BgBase.scale = new Vector2(2f, 2f);
		m_BgTile.scale = new Vector2(12f, 8f);
		bool flag = false;
		int num3 = 0;
		m_Page = 0;
		m_UpdateSprites.Clear();
		for (int j = 0; j < m_MenuItemButton.Length; j++)
		{
			if (j < m_FacilityManager.m_ItemMenuList.Count)
			{
				ItemList itemList2 = m_FacilityManager.m_ItemMenuList[j];
				GetFacilityInfoInFacilityId getFacilityInfoInFacilityId = new GetFacilityInfoInFacilityId(m_FacilityManager.m_ProcessingFacilityId);
				if ((getFacilityInfoInFacilityId.GetItemList() != ItemList.FISHBAITFACTORY && itemList.Param[(int)itemList2].IsUnlockedLevel) || (getFacilityInfoInFacilityId.GetItemList() == ItemList.FISHBAITFACTORY && FishingController.IsUnlockBait(itemList2)))
				{
					m_MenuItemButton[j].SetActive(true);
					m_MenuItemButton[j].GetComponent<BoxCollider>().enabled = true;
					m_MenuItemButton[j].GetComponent<exSpriteBorder>().color = Color.white;
					foreach (Transform item in m_MenuItemButton[j].transform)
					{
						switch (item.name)
						{
						case "Item":
						{
							exSprite component = item.GetComponent<exSprite>();
							component.CancelLoad();
							SpriteUtility.SetItemDynamicSprite(component, itemList2);
							component.LoadDynamicSprite();
							component.gameObject.SetActive(false);
							m_UpdateSprites.Add(component);
							component.color = Color.white;
							break;
						}
						case "Key":
							item.gameObject.SetActive(false);
							break;
						case "ItemCount":
						{
							int facilityItemCount = itemList.Param[(int)itemList2].FacilityItemCount;
							if (facilityItemCount > 1)
							{
								item.gameObject.SetActive(true);
								item.GetComponent<TextMeshHelper>().SetText(string.Format(GameString.GetString("SHOP_HOLD_TEXT"), facilityItemCount.ToString()));
							}
							else
							{
								item.gameObject.SetActive(false);
							}
							break;
						}
						}
					}
					m_MenuItemButton[j].transform.Find("Key").gameObject.SetActive(false);
					num3++;
				}
				else if (!flag)
				{
					flag = true;
					m_MenuItemButton[j].SetActive(true);
					m_MenuItemButton[j].GetComponent<BoxCollider>().enabled = false;
					m_MenuItemButton[j].GetComponent<exSpriteBorder>().color = Color.gray;
					foreach (Transform item2 in m_MenuItemButton[j].transform)
					{
						switch (item2.name)
						{
						case "Item":
						{
							exSprite component2 = item2.GetComponent<exSprite>();
							component2.CancelLoad();
							SpriteUtility.SetItemDynamicSprite(component2, itemList2);
							component2.LoadDynamicSprite();
							component2.gameObject.SetActive(false);
							m_UpdateSprites.Add(component2);
							component2.color = Color.gray;
							break;
						}
						case "Key":
							item2.gameObject.SetActive(true);
							if (itemList.Param[(int)itemList2].UnLockFishingLevel > 0 && getFacilityInfoInFacilityId.GetItemList() != ItemList.FISHBAITFACTORY)
							{
								item2.Find("Star").gameObject.SetActive(true);
								item2.Find("Star/Level").GetComponent<TextMeshHelper>().SetText(itemList.Param[(int)itemList2].UnLockLevel.ToString());
								item2.Find("Fish").gameObject.SetActive(true);
								item2.Find("Fish/Level").GetComponent<TextMeshHelper>().SetText(itemList.Param[(int)itemList2].UnLockFishingLevel.ToString());
							}
							else if (getFacilityInfoInFacilityId.GetItemList() != ItemList.FISHBAITFACTORY)
							{
								item2.Find("Star").gameObject.SetActive(true);
								item2.Find("Star/Level").GetComponent<TextMeshHelper>().SetText(itemList.Param[(int)itemList2].UnLockLevel.ToString());
								item2.Find("Fish").gameObject.SetActive(false);
							}
							else
							{
								item2.Find("Fish").gameObject.SetActive(true);
								item2.Find("Fish/Level").GetComponent<TextMeshHelper>().SetText(FishingController.GetBaitParam(itemList2.ToString()).UnlockLevel.ToString());
								item2.Find("Star").gameObject.SetActive(false);
							}
							break;
						case "ItemCount":
							item2.gameObject.SetActive(false);
							break;
						}
					}
					num3++;
				}
				else
				{
					m_MenuItemButton[j].SetActive(false);
					m_MenuItemButton[j].GetComponent<BoxCollider>().enabled = false;
				}
			}
			else
			{
				m_MenuItemButton[j].SetActive(false);
				m_MenuItemButton[j].GetComponent<BoxCollider>().enabled = false;
			}
		}
		Vector2 scale = new Vector2(1.5f, 1.5f);
		Vector3 localPosition = new Vector3(-25f, 52f, -2f);
		Vector3 localPosition2 = new Vector3(57f, -95f, -1f);
		Vector3 localPosition3 = new Vector3(-5f, -95f, -1f);
		Vector3 localPosition4 = new Vector3(40f, -50f, -3f);
		Vector3 localScale = Vector3.one;
		Vector3[] array = new Vector3[8]
		{
			new Vector3(-200f, 300f, 0f),
			new Vector3(-70f, 300f, 0f),
			new Vector3(60f, 300f, 0f),
			new Vector3(190f, 300f, 0f),
			new Vector3(-200f, 140f, 0f),
			new Vector3(-70f, 140f, 0f),
			new Vector3(60f, 140f, 0f),
			new Vector3(190f, 140f, 0f)
		};
		switch (num3)
		{
		case 2:
			localPosition = new Vector3(-40f, 80f, -2f);
			localPosition2 = new Vector3(80f, -140f, -1f);
			localPosition3 = new Vector3(5.4f, -140f, -1f);
			localScale = new Vector3(1.5f, 1.5f, 1f);
			localPosition4 = new Vector3(55f, -60f, -3f);
			scale = new Vector2(2f, 2f);
			array[0] = new Vector3(-125f, 215f, 0f);
			array[1] = new Vector3(125f, 215f, 0f);
			break;
		case 3:
			localPosition = new Vector3(-40f, 80f, -2f);
			localPosition2 = new Vector3(80f, -140f, -1f);
			localPosition3 = new Vector3(5.4f, -140f, -1f);
			localScale = new Vector3(1.5f, 1.5f, 1f);
			localPosition4 = new Vector3(55f, -60f, -3f);
			scale = new Vector2(2f, 2f);
			array[0] = new Vector3(-175f, 215f, 0f);
			array[1] = new Vector3(0f, 215f, 0f);
			array[2] = new Vector3(175f, 215f, 0f);
			break;
		case 4:
			scale = new Vector2(1.5f, 1.5f);
			array[0] = new Vector3(-200f, 215f, 0f);
			array[1] = new Vector3(-70f, 215f, 0f);
			array[2] = new Vector3(60f, 215f, 0f);
			array[3] = new Vector3(190f, 215f, 0f);
			break;
		}
		for (int k = 0; k < num3; k++)
		{
			m_MenuItemButton[k].transform.localPosition = array[k];
			m_MenuItemButton[k].transform.localScale = Vector3.one;
			m_MenuItemButton[k].transform.localEulerAngles = Vector3.zero;
			m_MenuItemButton[k].GetComponent<exSpriteBorder>().scale = scale;
			m_MenuItemButton[k].GetComponent<FacilityButton>().SetDefaultPos();
			ItemList itemList3 = m_FacilityManager.m_ItemMenuList[k];
			ItemListParam.InnerClass innerClass = GameController.sInstance.m_ItemList.Param[(int)itemList3];
			foreach (Transform item3 in m_MenuItemButton[k].transform)
			{
				switch (item3.name)
				{
				case "Bg":
				{
					exSpriteBorder component3 = item3.GetComponent<exSpriteBorder>();
					component3.scale = scale;
					if (k == num3 - 1 && flag)
					{
						component3.color = new Color(0.5f, 0.5f, 0.5f, 1f);
					}
					else
					{
						component3.color = bgColors[k];
					}
					break;
				}
				case "Item":
					item3.GetComponent<exSprite>().scale = scale;
					break;
				case "Key":
				{
					item3.localPosition = localPosition;
					item3.Find("Star").localPosition = localPosition2;
					Transform transform4 = item3.Find("Fish");
					if (itemList.Param[(int)itemList3].UnLockFishingLevel > 0)
					{
						transform4.localPosition = localPosition3;
					}
					else
					{
						transform4.localPosition = localPosition2;
					}
					break;
				}
				case "ItemCount":
					item3.localPosition = localPosition4;
					item3.localScale = localScale;
					break;
				}
			}
		}
		SetReserveSpace(m_FacilityManager.GetWaitItemList());
		m_ReserveAnimation.StartOpen();
		base.gameObject.SetActive(true);
		if (!TutorialController.IsTutorialEnd("Florist") && m_FacilityManager.m_ProcessingFacilityId == 23)
		{
			Tutorial_Florist.HasOpenFloristMenu = true;
		}
		m_ReserveShortTimeRubyFont.GetComponent<Transform>().localPosition = new Vector3(12.03516f, 2.180169f, -1f);
		m_ReserveAddSpaceRubyFont.GetComponent<Transform>().localPosition = new Vector3(37f, 1.471191f, -1f);
		m_Infos[0].m_TargetTime.GetComponent<Transform>().localPosition = new Vector3(20f, -0.9785156f, 0f);
		m_Infos[1].m_TargetTime.GetComponent<Transform>().localPosition = new Vector3(20f, -0.9785156f, 0f);
	}

	private void SetPagingUI()
	{
		m_UpdateSprites.Clear();
		Debug.LogError("E-3");
		if (m_AccountText != null)
		{
			m_AccountText.gameObject.SetActive(false);
		}
		if (m_FacilityManager.IsBaitFactory())
		{
			if (m_AccountText != null)
			{
				m_AccountText.gameObject.SetActive(true);
			}
			UIController.SetFishingUI(true, true);
		}
		ItemListParam itemList = GameController.sInstance.m_ItemList;
		m_BgWaku.scale = Vector2.one;
		m_BgBase.scale = new Vector2(2f, 2f);
		m_BgTile.scale = new Vector2(12f, 8f);
		bool flag = false;
		int num = 0;
		int num2 = m_Page * m_MenuItemButton.Length;
		int num3 = num2;
		m_DegPageButton.SetActive(m_Page > 0);
		m_AddPageButton.SetActive(m_Page == 0);
		m_UpdateSprites.Clear();
		Debug.LogError("E-5");
		for (int i = 0; i < m_MenuItemButton.Length; i++)
		{
			if (i < m_FacilityManager.m_ItemMenuList.Count && i + num3 < m_FacilityManager.m_ItemMenuList.Count)
			{
				ItemList itemList2 = ((m_Page <= 0) ? m_FacilityManager.m_ItemMenuList[i] : m_FacilityManager.m_ItemMenuList[i + num3]);
				GetFacilityInfoInFacilityId getFacilityInfoInFacilityId = new GetFacilityInfoInFacilityId(m_FacilityManager.m_ProcessingFacilityId);
				if ((getFacilityInfoInFacilityId.GetItemList() != ItemList.FISHBAITFACTORY && itemList.Param[(int)itemList2].IsUnlockedLevel) || (getFacilityInfoInFacilityId.GetItemList() == ItemList.FISHBAITFACTORY && FishingController.IsUnlockBait(itemList2)))
				{
					m_MenuItemButton[i].SetActive(true);
					m_MenuItemButton[i].GetComponent<BoxCollider>().enabled = true;
					m_MenuItemButton[i].GetComponent<exSpriteBorder>().color = Color.white;
					foreach (Transform item in m_MenuItemButton[i].transform)
					{
						switch (item.name)
						{
						case "Item":
						{
							exSprite component = item.GetComponent<exSprite>();
							component.CancelLoad();
							SpriteUtility.SetItemDynamicSprite(component, itemList2);
							component.LoadDynamicSprite();
							component.gameObject.SetActive(false);
							m_UpdateSprites.Add(component);
							component.color = Color.white;
							break;
						}
						case "Key":
							item.gameObject.SetActive(false);
							break;
						case "ItemCount":
						{
							int facilityItemCount = itemList.Param[(int)itemList2].FacilityItemCount;
							if (facilityItemCount > 1)
							{
								item.gameObject.SetActive(true);
								item.GetComponent<TextMeshHelper>().SetText(string.Format(GameString.GetString("SHOP_HOLD_TEXT"), facilityItemCount.ToString()));
							}
							else
							{
								item.gameObject.SetActive(false);
							}
							break;
						}
						}
					}
					m_MenuItemButton[i].transform.Find("Key").gameObject.SetActive(false);
					num++;
				}
				else if (!flag)
				{
					flag = true;
					m_MenuItemButton[i].SetActive(true);
					m_MenuItemButton[i].GetComponent<BoxCollider>().enabled = false;
					m_MenuItemButton[i].GetComponent<exSpriteBorder>().color = Color.gray;
					foreach (Transform item2 in m_MenuItemButton[i].transform)
					{
						switch (item2.name)
						{
						case "Item":
						{
							exSprite component2 = item2.GetComponent<exSprite>();
							component2.CancelLoad();
							SpriteUtility.SetItemDynamicSprite(component2, itemList2);
							component2.LoadDynamicSprite();
							component2.gameObject.SetActive(false);
							m_UpdateSprites.Add(component2);
							component2.color = Color.gray;
							break;
						}
						case "Key":
							item2.gameObject.SetActive(true);
							if (getFacilityInfoInFacilityId.GetItemList() != ItemList.FISHBAITFACTORY && itemList.Param[(int)itemList2].UnLockFishingLevel > 0)
							{
								item2.Find("Star").gameObject.SetActive(true);
								item2.Find("Star/Level").GetComponent<TextMeshHelper>().SetText(itemList.Param[(int)itemList2].UnLockLevel.ToString());
								item2.Find("Fish").gameObject.SetActive(true);
								item2.Find("Fish/Level").GetComponent<TextMeshHelper>().SetText(itemList.Param[(int)itemList2].UnLockFishingLevel.ToString());
							}
							else if (getFacilityInfoInFacilityId.GetItemList() != ItemList.FISHBAITFACTORY)
							{
								item2.Find("Star").gameObject.SetActive(true);
								item2.Find("Star/Level").GetComponent<TextMeshHelper>().SetText(itemList.Param[(int)itemList2].UnLockLevel.ToString());
								item2.Find("Fish").gameObject.SetActive(false);
							}
							else
							{
								item2.Find("Fish").gameObject.SetActive(true);
								item2.Find("Fish/Level").GetComponent<TextMeshHelper>().SetText(FishingController.GetBaitParam(itemList2.ToString()).UnlockLevel.ToString());
								item2.Find("Star").gameObject.SetActive(false);
							}
							break;
						case "ItemCount":
							item2.gameObject.SetActive(false);
							break;
						}
					}
					num++;
				}
				else
				{
					m_MenuItemButton[i].SetActive(false);
					m_MenuItemButton[i].GetComponent<BoxCollider>().enabled = false;
				}
			}
			else
			{
				m_MenuItemButton[i].SetActive(false);
				m_MenuItemButton[i].GetComponent<BoxCollider>().enabled = false;
			}
		}
		Vector2 scale = new Vector2(1.5f, 1.5f);
		Vector3 localPosition = new Vector3(-25f, 52f, -2f);
		Vector3 localPosition2 = new Vector3(57f, -95f, -1f);
		Vector3 localPosition3 = new Vector3(-5f, -95f, -1f);
		Vector3 localPosition4 = new Vector3(40f, -50f, -3f);
		Vector3 localScale = Vector3.one;
		Vector3[] array = new Vector3[8]
		{
			new Vector3(-200f, 300f, 0f),
			new Vector3(-70f, 300f, 0f),
			new Vector3(60f, 300f, 0f),
			new Vector3(190f, 300f, 0f),
			new Vector3(-200f, 140f, 0f),
			new Vector3(-70f, 140f, 0f),
			new Vector3(60f, 140f, 0f),
			new Vector3(190f, 140f, 0f)
		};
		switch (num)
		{
		case 2:
			localPosition = new Vector3(-40f, 80f, -2f);
			localPosition2 = new Vector3(80f, -140f, -1f);
			localPosition3 = new Vector3(5.4f, -140f, -1f);
			localScale = new Vector3(1.5f, 1.5f, 1f);
			localPosition4 = new Vector3(55f, -60f, -3f);
			scale = new Vector2(2f, 2f);
			array[0] = new Vector3(-125f, 215f, 0f);
			array[1] = new Vector3(125f, 215f, 0f);
			break;
		case 3:
			localPosition = new Vector3(-40f, 80f, -2f);
			localPosition2 = new Vector3(80f, -140f, -1f);
			localPosition3 = new Vector3(5.4f, -140f, -1f);
			localScale = new Vector3(1.5f, 1.5f, 1f);
			localPosition4 = new Vector3(55f, -60f, -3f);
			scale = new Vector2(2f, 2f);
			array[0] = new Vector3(-175f, 215f, 0f);
			array[1] = new Vector3(0f, 215f, 0f);
			array[2] = new Vector3(175f, 215f, 0f);
			break;
		case 4:
			scale = new Vector2(1.5f, 1.5f);
			array[0] = new Vector3(-200f, 215f, 0f);
			array[1] = new Vector3(-70f, 215f, 0f);
			array[2] = new Vector3(60f, 215f, 0f);
			array[3] = new Vector3(190f, 215f, 0f);
			break;
		}
		for (int j = 0; j < num; j++)
		{
			m_MenuItemButton[j].transform.localPosition = array[j];
			m_MenuItemButton[j].transform.localScale = Vector3.one;
			m_MenuItemButton[j].transform.localEulerAngles = Vector3.zero;
			m_MenuItemButton[j].GetComponent<exSpriteBorder>().scale = scale;
			m_MenuItemButton[j].GetComponent<FacilityButton>().SetDefaultPos();
			ItemList itemList3 = m_FacilityManager.m_ItemMenuList[j];
			ItemListParam.InnerClass innerClass = GameController.sInstance.m_ItemList.Param[(int)itemList3];
			foreach (Transform item3 in m_MenuItemButton[j].transform)
			{
				switch (item3.name)
				{
				case "Bg":
				{
					exSpriteBorder component3 = item3.GetComponent<exSpriteBorder>();
					component3.scale = scale;
					if (j == num - 1 && flag)
					{
						component3.color = new Color(0.5f, 0.5f, 0.5f, 1f);
					}
					else
					{
						component3.color = bgColors[j];
					}
					break;
				}
				case "Item":
					item3.GetComponent<exSprite>().scale = scale;
					break;
				case "Key":
				{
					item3.localPosition = localPosition;
					item3.Find("Star").localPosition = localPosition2;
					Transform transform4 = item3.Find("Fish");
					if (itemList.Param[(int)itemList3].UnLockFishingLevel > 0)
					{
						transform4.localPosition = localPosition3;
					}
					else
					{
						transform4.localPosition = localPosition2;
					}
					break;
				}
				case "ItemCount":
					item3.localPosition = localPosition4;
					item3.localScale = localScale;
					break;
				}
			}
		}
		SetReserveSpace(m_FacilityManager.GetWaitItemList());
		m_ReserveAnimation.StartOpen();
		base.gameObject.SetActive(true);
	}

	public static int NeedRubyCountAtAddSpace(int count)
	{
		switch (count)
		{
		case 1:
			return 2;
		case 2:
			return 3;
		case 3:
			return 5;
		case 4:
			return 20;
		case 5:
			return 50;
		case 6:
			return 100;
		case 7:
			return 150;
		case 8:
			return 200;
		case 9:
			return 999;
		default:
			return 999;
		}
	}

	public void SetReserveSpace(List<ItemList> reservedItems)
	{
		foreach (Informations info in m_Infos)
		{
			info.m_CookButtonText.SetTextByKeyString((reservedItems.Count <= 0) ? "FACILITY_BUTTON_COOK" : "FACILITY_BUTTON_RESERVE", true, string.Empty);
		}
		if (m_FacilityManager == null)
		{
			return;
		}
		int facilityReservableCount = m_FacilityManager.GetFacilityReservableCount();
		if (facilityReservableCount < 5)
		{
			m_ReserveBottomLine.SetActive(false);
			m_ReserveTopLine.transform.localPosition = new Vector3(55f, 5f, 0f);
			m_ReserveAddSpace.SetActive(true);
		}
		else
		{
			m_ReserveBottomLine.SetActive(true);
			m_ReserveTopLine.transform.localPosition = new Vector3(55f, 81f, 0f);
			if (facilityReservableCount == m_ReserveFrameList.Length)
			{
				m_ReserveAddSpace.SetActive(false);
			}
			else
			{
				m_ReserveAddSpace.SetActive(true);
			}
		}
		for (int i = 0; i < m_ReserveFrameList.Length; i++)
		{
			if (i < facilityReservableCount)
			{
				m_ReserveFrameList[i].SetActive(true);
			}
			else if (i == facilityReservableCount)
			{
				m_ReserveAddSpace.transform.parent = m_ReserveFrameList[i].transform;
				m_ReserveAddSpace.transform.localPosition = new Vector3(0f, 35f, -3f);
				m_ReserveAddSpaceRubyCount = NeedRubyCountAtAddSpace(facilityReservableCount);
				m_ReserveAddSpaceRubyFont.SetText(m_ReserveAddSpaceRubyCount.ToString());
				m_ReserveAddSpaceRubyFont.transform.parent.GetComponent<exSpriteBorder>().width = ((m_ReserveAddSpaceRubyCount >= 100) ? 110 : 90);
				m_ReserveAddSpace.GetComponent<BoxCollider>().enabled = true;
				m_ReserveFrameList[i].SetActive(true);
			}
			else
			{
				m_ReserveFrameList[i].SetActive(false);
			}
		}
		if (reservedItems.Count == 0)
		{
			m_ReserveShortTimeBtn.SetActive(false);
			m_ReserveGrowMeter.transform.parent.gameObject.SetActive(false);
		}
		else
		{
			m_ReserveShortTimeBtn.SetActive(true);
			m_ReserveGrowMeter.transform.parent.gameObject.SetActive(true);
		}
		for (int j = 0; j < m_ReserveFrameList.Length; j++)
		{
			exSprite exSprite2 = m_ReserveItemList[j];
			if (j < reservedItems.Count && reservedItems[j] != ItemList.NONE)
			{
				ItemList item = reservedItems[j];
				exSprite2.transform.localPosition = ((j != 0) ? RESERVE_ITEM_SUB_POS : RESERVE_ITEM_MAIN_POS);
				exSprite2.CancelLoad();
				SpriteUtility.SetItemDynamicSprite(exSprite2, item);
				exSprite2.LoadDynamicSprite();
				exSprite2.gameObject.SetActive(false);
				m_UpdateSprites.Add(exSprite2);
			}
			else
			{
				exSprite2.gameObject.SetActive(false);
			}
		}
	}

	public void SetTargetItem(ItemList item, int num, int facilityId)
	{
		m_TargetItem = item;
		ItemListParam itemList = GameController.sInstance.m_ItemList;
		m_NeedItemCount = new int[4];
		if (m_SelectButton != null)
		{
			m_SelectButton.GetComponent<FacilityButton>().ButtonUnSelect();
		}
		if (m_SelectButton != null && m_SelectButton == m_MenuItemButton[num])
		{
			m_MenuItemButton[num].GetComponent<FacilityButton>().ButtonUnSelect();
			if (m_FacilityManager.m_ProcessingFacilityId == 23)
			{
				m_Infos[1].m_GoodsInfromation.GetComponent<Animation>().Play("CloseDialog");
			}
			else if (m_FacilityManager.m_ProcessingFacilityId == 25)
			{
				m_Infos[2].m_GoodsInfromation.GetComponent<Animation>().Play("CloseDialog");
			}
			else if (m_FacilityManager.m_ProcessingFacilityId == 24)
			{
				m_Infos[3].m_GoodsInfromation.GetComponent<Animation>().Play("CloseDialog");
			}
			else
			{
				m_Infos[0].m_GoodsInfromation.GetComponent<Animation>().Play("CloseDialog");
			}
			Transform[] sortFrames = ShutterParentManager.sInstance.m_SortFrames;
			foreach (Transform transform in sortFrames)
			{
				transform.gameObject.SetActive(false);
			}
			ShutterNormalManager.sInstance.SetInnerShutter();
			m_SelectButton = null;
			return;
		}
		m_MenuItemButton[num].GetComponent<FacilityButton>().ButtonSelect();
		m_SelectButton = m_MenuItemButton[num];
		int facilityItemCount = itemList.Param[(int)m_TargetItem].FacilityItemCount;
		m_Infos[0].m_TargetName.SetTextByKeyString(m_TargetItem.ToString(), true, (facilityItemCount <= 1) ? string.Empty : (" " + string.Format(GameString.GetString("SHOP_HOLD_TEXT"), facilityItemCount.ToString())));
		m_Infos[1].m_TargetName.SetTextByKeyString(m_TargetItem.ToString(), true, (facilityItemCount <= 1) ? string.Empty : (" " + string.Format(GameString.GetString("SHOP_HOLD_TEXT"), facilityItemCount.ToString())));
		m_Infos[2].m_TargetName.SetTextByKeyString(m_TargetItem.ToString(), true, (facilityItemCount <= 1) ? string.Empty : (" " + string.Format(GameString.GetString("SHOP_HOLD_TEXT"), facilityItemCount.ToString())));
		m_Infos[3].m_TargetName.SetTextByKeyString(m_TargetItem.ToString(), true, (facilityItemCount <= 1) ? string.Empty : (" " + string.Format(GameString.GetString("SHOP_HOLD_TEXT"), facilityItemCount.ToString())));
		if (itemList.Param[(int)m_TargetItem].NewFacilityId == facilityId)
		{
			m_Infos[0].m_TargetTime.SetText(UIUtility.ConvertTime((int)itemList.Param[(int)m_TargetItem].NewWaitTime, true));
			m_Infos[1].m_TargetTime.SetText(UIUtility.ConvertTime((int)itemList.Param[(int)m_TargetItem].NewWaitTime, true));
			m_Infos[2].m_TargetTime.SetText(UIUtility.ConvertTime((int)itemList.Param[(int)m_TargetItem].NewWaitTime, true));
			m_Infos[3].m_TargetTime.SetText(UIUtility.ConvertTime((int)itemList.Param[(int)m_TargetItem].NewWaitTime, true));
		}
		else
		{
			m_Infos[0].m_TargetTime.SetText(UIUtility.ConvertTime((int)itemList.Param[(int)m_TargetItem].WaitTime, true));
			m_Infos[1].m_TargetTime.SetText(UIUtility.ConvertTime((int)itemList.Param[(int)m_TargetItem].WaitTime, true));
			m_Infos[2].m_TargetTime.SetText(UIUtility.ConvertTime((int)itemList.Param[(int)m_TargetItem].WaitTime, true));
			m_Infos[3].m_TargetTime.SetText(UIUtility.ConvertTime((int)itemList.Param[(int)m_TargetItem].WaitTime, true));
		}
		Dictionary<ItemList, int> dictionary = new Dictionary<ItemList, int>();
		Dictionary<ItemList, int> dictionary2 = new Dictionary<ItemList, int>();
		if (itemList.Param[(int)m_TargetItem].AnyThingShopType == ShopType.NONE)
		{
			switch (itemList.Param[(int)m_TargetItem].ShopType)
			{
			case ShopType.JEWELLERY:
			{
				for (int k = 0; k < MAX_MATERIAL_NUMBER; k++)
				{
					ItemList num5;
					switch (k)
					{
					case 0:
						num5 = itemList.Param[(int)m_TargetItem].Material_0;
						break;
					case 1:
						num5 = itemList.Param[(int)m_TargetItem].Material_1;
						break;
					case 2:
						num5 = itemList.Param[(int)m_TargetItem].Material_2;
						break;
					default:
						num5 = itemList.Param[(int)m_TargetItem].Material_3;
						break;
					}
					ItemList itemList3 = num5;
					int num6;
					switch (k)
					{
					case 0:
						num6 = itemList.Param[(int)m_TargetItem].MaterialCount_0;
						break;
					case 1:
						num6 = itemList.Param[(int)m_TargetItem].MaterialCount_1;
						break;
					case 2:
						num6 = itemList.Param[(int)m_TargetItem].MaterialCount_2;
						break;
					default:
						num6 = itemList.Param[(int)m_TargetItem].MaterialCount_3;
						break;
					}
					int num7 = num6;
					if (itemList3 != ItemList.NONE)
					{
						foreach (Transform item2 in m_Infos[2].m_Material[k].transform)
						{
							switch (item2.name)
							{
							case "Number":
								item2.GetComponent<TextMeshHelper>().SetText(num7.ToString());
								break;
							}
						}
						dictionary.Add(itemList3, num7);
						m_NeedItemCount[k] = num7;
						m_Infos[2].m_Material[k].SetSprite(itemList3);
						m_Infos[2].m_Material[k].gameObject.SetActive(true);
						m_Infos[2].m_Material[k].GetComponent<Renderer>().enabled = false;
					}
					else
					{
						m_NeedItemCount[k] = 0;
						m_Infos[2].m_Material[k].gameObject.SetActive(false);
					}
				}
				break;
			}
			case ShopType.EXPLORERTOOL:
			{
				for (int l = 0; l < MAX_MATERIAL_NUMBER; l++)
				{
					ItemList num8;
					switch (l)
					{
					case 0:
						num8 = itemList.Param[(int)m_TargetItem].Material_0;
						break;
					case 1:
						num8 = itemList.Param[(int)m_TargetItem].Material_1;
						break;
					case 2:
						num8 = itemList.Param[(int)m_TargetItem].Material_2;
						break;
					default:
						num8 = itemList.Param[(int)m_TargetItem].Material_3;
						break;
					}
					ItemList itemList4 = num8;
					int num9;
					switch (l)
					{
					case 0:
						num9 = itemList.Param[(int)m_TargetItem].MaterialCount_0;
						break;
					case 1:
						num9 = itemList.Param[(int)m_TargetItem].MaterialCount_1;
						break;
					case 2:
						num9 = itemList.Param[(int)m_TargetItem].MaterialCount_2;
						break;
					default:
						num9 = itemList.Param[(int)m_TargetItem].MaterialCount_3;
						break;
					}
					int num10 = num9;
					if (itemList4 != ItemList.NONE)
					{
						foreach (Transform item3 in m_Infos[3].m_Material[l].transform)
						{
							switch (item3.name)
							{
							case "Number":
								item3.GetComponent<TextMeshHelper>().SetText(num10.ToString());
								break;
							}
						}
						dictionary.Add(itemList4, num10);
						m_NeedItemCount[l] = num10;
						m_Infos[3].m_Material[l].SetSprite(itemList4);
						m_Infos[3].m_Material[l].gameObject.SetActive(true);
						m_Infos[3].m_Material[l].GetComponent<Renderer>().enabled = false;
					}
					else
					{
						m_NeedItemCount[l] = 0;
						m_Infos[3].m_Material[l].gameObject.SetActive(false);
					}
				}
				break;
			}
			default:
			{
				for (int j = 0; j < MAX_MATERIAL_NUMBER; j++)
				{
					ItemList num2;
					switch (j)
					{
					case 0:
						num2 = itemList.Param[(int)m_TargetItem].Material_0;
						break;
					case 1:
						num2 = itemList.Param[(int)m_TargetItem].Material_1;
						break;
					case 2:
						num2 = itemList.Param[(int)m_TargetItem].Material_2;
						break;
					default:
						num2 = itemList.Param[(int)m_TargetItem].Material_3;
						break;
					}
					ItemList itemList2 = num2;
					int num3;
					switch (j)
					{
					case 0:
						num3 = itemList.Param[(int)m_TargetItem].MaterialCount_0;
						break;
					case 1:
						num3 = itemList.Param[(int)m_TargetItem].MaterialCount_1;
						break;
					case 2:
						num3 = itemList.Param[(int)m_TargetItem].MaterialCount_2;
						break;
					default:
						num3 = itemList.Param[(int)m_TargetItem].MaterialCount_3;
						break;
					}
					int num4 = num3;
					if (itemList2 != ItemList.NONE)
					{
						foreach (Transform item4 in m_Infos[0].m_Material[j].transform)
						{
							switch (item4.name)
							{
							case "Number":
								item4.GetComponent<TextMeshHelper>().SetText(num4.ToString());
								break;
							}
						}
						dictionary.Add(itemList2, num4);
						m_NeedItemCount[j] = num4;
						m_Infos[0].m_Material[j].SetSprite(itemList2);
						m_Infos[0].m_Material[j].gameObject.SetActive(true);
						m_Infos[0].m_Material[j].GetComponent<Renderer>().enabled = false;
					}
					else
					{
						m_NeedItemCount[j] = 0;
						m_Infos[0].m_Material[j].gameObject.SetActive(false);
					}
				}
				break;
			}
			}
		}
		else if (itemList.Param[(int)m_TargetItem].AnyThingShopType == ShopType.FLOWER)
		{
			Dictionary<ItemList, int> dictionary3 = FlowerBedSettingsUtil.I.LotFloristGoods(m_TargetItem);
			FlowerBedSettingsUtil.I.SaveLotFloristGoods(m_TargetItem, dictionary3);
			List<FlowerBedSettingsBase.GoodsMaterial> list = FlowerBedSettings.FLORIST_GOODS_MATERIAL[m_TargetItem];
			for (int m = 0; m < MAX_MATERIAL_NUMBER; m++)
			{
				FlowerBedSettingsBase.VARIETY variety = list[m].Variety;
				int count = list[m].Count;
				if (variety == FlowerBedSettingsBase.VARIETY.NONE)
				{
					m_NeedItemCount[m] = 0;
					m_Infos[1].m_Material[m].gameObject.SetActive(false);
					continue;
				}
				foreach (Transform item5 in m_Infos[1].m_Material[m].transform)
				{
					switch (item5.name)
					{
					case "Number":
						item5.GetComponent<TextMeshHelper>().SetText(count.ToString());
						break;
					}
				}
				m_NeedItemCount[m] = count;
				m_Infos[1].m_Material[m].SetImage(FlowerBedUtil.I.GetFacilitySprite(variety));
				m_Infos[1].m_Material[m].gameObject.SetActive(true);
			}
			foreach (KeyValuePair<ItemList, int> item6 in dictionary3)
			{
				if (item6.Key != ItemList.NONE)
				{
					dictionary.Add(item6.Key, item6.Value);
				}
			}
		}
		for (int n = 0; n < m_FacilityManager.m_ItemMenuList.Count; n++)
		{
			if (itemList.Param[(int)m_FacilityManager.m_ItemMenuList[n]].IsUnlockedLevel && FishingController.IsUnlockBait(m_FacilityManager.m_ItemMenuList[n]))
			{
				dictionary2.Add(m_FacilityManager.m_ItemMenuList[n], PlayerController.GetItemCount(m_FacilityManager.m_ItemMenuList[n]));
			}
		}
		ShutterParentManager.sInstance.SetStepSort(true, dictionary, dictionary2);
		ShutterParentManager.sInstance.AutoOpen(false, ShutterParentManager.ShutterType.NORMAL, dictionary, dictionary2);
		OpenGoodsInformation();
		if (m_FacilityManager.IsBaitFactory() && m_AccountText != null)
		{
			m_AccountText.text = GameString.GetString(m_TargetItem.ToString() + "_TIPS");
		}
	}

	private void OpenGoodsInformation()
	{
		if (m_FacilityManager.m_ProcessingFacilityId == 23)
		{
			if (Vector3.Distance(m_Infos[1].m_GoodsInfromation.transform.localScale, Vector3.one) > 0f)
			{
				m_Infos[1].m_GoodsInfromation.GetComponent<Animation>().Play("OpenDialog");
			}
		}
		else if (m_FacilityManager.m_ProcessingFacilityId == 25)
		{
			if (Vector3.Distance(m_Infos[2].m_GoodsInfromation.transform.localScale, Vector3.one) > 0f)
			{
				m_Infos[2].m_GoodsInfromation.GetComponent<Animation>().Play("OpenDialog");
			}
		}
		else if (m_FacilityManager.m_ProcessingFacilityId == 24)
		{
			if (Vector3.Distance(m_Infos[3].m_GoodsInfromation.transform.localScale, Vector3.one) > 0f)
			{
				m_Infos[3].m_GoodsInfromation.GetComponent<Animation>().Play("OpenDialog");
			}
		}
		else if (Vector3.Distance(m_Infos[0].m_GoodsInfromation.transform.localScale, Vector3.one) > 0f)
		{
			m_Infos[0].m_GoodsInfromation.GetComponent<Animation>().Play("OpenDialog");
		}
	}

	public void StartMakeItem()
	{
		ItemListParam itemList = GameController.sInstance.m_ItemList;
		Dictionary<ItemList, int> dictionary = new Dictionary<ItemList, int>();
		if (itemList.Param[(int)m_TargetItem].AnyThingShopType == ShopType.FLOWER)
		{
			Dictionary<ItemList, int> dictionary2 = FlowerBedSettingsUtil.I.LoadLotFloristGoods(m_TargetItem);
			foreach (KeyValuePair<ItemList, int> item in dictionary2)
			{
				ItemList key = item.Key;
				int value = item.Value;
				if (key != ItemList.NONE && PlayerController.GetItemCount(key) < value)
				{
					dictionary.Add(key, value - PlayerController.GetItemCount(key));
				}
			}
		}
		else
		{
			for (int i = 0; i < MAX_MATERIAL_NUMBER; i++)
			{
				ItemList num;
				switch (i)
				{
				case 0:
					num = itemList.Param[(int)m_TargetItem].Material_0;
					break;
				case 1:
					num = itemList.Param[(int)m_TargetItem].Material_1;
					break;
				case 2:
					num = itemList.Param[(int)m_TargetItem].Material_2;
					break;
				default:
					num = itemList.Param[(int)m_TargetItem].Material_3;
					break;
				}
				ItemList itemList2 = num;
				int num2;
				switch (i)
				{
				case 0:
					num2 = itemList.Param[(int)m_TargetItem].MaterialCount_0;
					break;
				case 1:
					num2 = itemList.Param[(int)m_TargetItem].MaterialCount_1;
					break;
				case 2:
					num2 = itemList.Param[(int)m_TargetItem].MaterialCount_2;
					break;
				default:
					num2 = itemList.Param[(int)m_TargetItem].MaterialCount_3;
					break;
				}
				int num3 = num2;
				if (itemList2 != ItemList.NONE && PlayerController.GetItemCount(itemList2) < num3)
				{
					dictionary.Add(itemList2, num3 - PlayerController.GetItemCount(itemList2));
				}
			}
		}
		if (m_FacilityManager.GetFacilityReservableCount() > m_FacilityManager.m_WaitTimeList.Count)
		{
			bool flag = CatController.IsAlreadyWorking(m_FacilityManager.gameObject);
			if (PlayerController.GetFreeCatCount() > 0 || flag)
			{
				if (dictionary.Count == 0)
				{
					if (m_FacilityManager.SetItem((int)m_TargetItem))
					{
						TouchController.sInstance.GoCat(m_FacilityManager.name);
						List<ItemList> waitItemList = m_FacilityManager.GetWaitItemList();
						GameObject gameObject = UnityEngine.Object.Instantiate(m_ReserveEffect);
						gameObject.transform.parent = m_ReserveFrameList[waitItemList.Count - 1].transform;
						gameObject.transform.localPosition = new Vector3(0f, 35f, -5f);
						string animation = ((waitItemList.Count != 1) ? "ReserveCropChildAnimation" : "ReserveCropAnimation");
						m_ReserveItemList[waitItemList.Count - 1].GetComponent<Animation>().Play(animation);
					}
					TutorialController.OnTapButton(Tutorial.ButtonType.FACILITY_COOK);
					return;
				}
				int num4 = 0;
				Dictionary<string, int> dictionary3 = new Dictionary<string, int>();
				foreach (ItemList key2 in dictionary.Keys)
				{
					dictionary3.Add("Item_" + num4, (int)key2);
					dictionary3.Add("ShortageCountItem_" + num4, dictionary[key2]);
					num4++;
				}
				UIController.OpenCautionDialog(CautionDialog.CautionType.SHORTAGE_FACILITY_ITEM, dictionary3);
			}
			else if (PlayerController.GetFreeCatCount() < 1 && !flag)
			{
				UIController.OpenCatEmptyDialog();
			}
		}
		else
		{
			SetUIState(UIState.CLOSE);
			Dictionary<string, int> dictionary4 = new Dictionary<string, int>();
			dictionary4.Add("FacilityId", m_FacilityManager.m_ProcessingFacilityId);
			dictionary4.Add("isFullExtend", (m_ReserveFrameList.Length == m_FacilityManager.GetFacilityReservableCount()) ? 1 : 0);
			UIController.OpenCautionDialog(CautionDialog.CautionType.FULL_FACILITY, dictionary4);
		}
	}

	private void SetTimer()
	{
		float num = m_FacilityManager.m_WaitTime - m_FacilityManager.m_DeltaTime;
		m_ReserveGrowTimerFont.SetText(UIUtility.ConvertTime((int)num));
		m_ReserveGrowMeter.scale = new Vector2(1f - num / m_FacilityManager.m_WaitTime, 1f);
		m_ReserveShortTimeRubyCount = GameController.getShortageRubyCount((long)num);
		m_ReserveShortTimeRubyFont.SetText(m_ReserveShortTimeRubyCount.ToString());
	}

	public void TurnUI()
	{
		if (debug_flag)
		{
			SetUIState(UIState.TURNEND);
			return;
		}
		m_TurnDeltaTime += ((!m_TurnAnimFlag) ? 0.2f : (-0.2f));
		m_BgWaku.scale = Vector2.Lerp(Vector2.one, new Vector2(0f, 1f), m_TurnDeltaTime);
		m_BgBase.scale = Vector2.Lerp(new Vector2(2f, 2f), new Vector2(0f, 2f), m_TurnDeltaTime);
		m_BgTile.scale = Vector2.Lerp(new Vector2(15f, 7.5f), new Vector2(0f, 7.5f), m_TurnDeltaTime);
		m_ArrowSprite.scale = Vector2.Lerp(Vector2.one, new Vector2(0f, 1f), m_TurnDeltaTime);
		if (m_TurnDeltaTime >= 1f && !m_TurnAnimFlag)
		{
			m_TurnAnimFlag = true;
		}
		else if (m_TurnDeltaTime <= 0f && m_TurnAnimFlag)
		{
			m_TurnDeltaTime = 0f;
			m_TurnAnimFlag = false;
			SetUIState(UIState.TURNEND);
		}
	}

	public void CloseUI()
	{
		for (int i = 0; i < m_UpdateSprites.Count; i++)
		{
			m_UpdateSprites[i].CancelLoad();
			Renderer component = m_UpdateSprites[i].GetComponent<Renderer>();
			m_UpdateSprites[i].gameObject.SetActive(false);
		}
		m_UpdateSprites.Clear();
		Transform[] sortFrames = ShutterParentManager.sInstance.m_SortFrames;
		foreach (Transform transform in sortFrames)
		{
			transform.gameObject.SetActive(false);
		}
		foreach (GameObject useItemObj in m_UseItemObjList)
		{
			UnityEngine.Object.Destroy(useItemObj);
		}
		m_UseItemObjList.Clear();
		m_CloseDelayDeltaTime = 0f;
		m_SelectButton = null;
		m_ReserveAnimation.Close();
		m_Infos[0].m_GoodsInfromation.transform.localScale = new Vector3(0f, 0f, 1f);
		m_Infos[1].m_GoodsInfromation.transform.localScale = new Vector3(0f, 0f, 1f);
		m_Infos[2].m_GoodsInfromation.transform.localScale = new Vector3(0f, 0f, 1f);
		m_Infos[3].m_GoodsInfromation.transform.localScale = new Vector3(0f, 0f, 1f);
		base.gameObject.SetActive(false);
		UIController.CloseShutter();
		if (m_FacilityManager != null && m_FacilityManager.IsBaitFactory() && !FishingPoint.IsActive)
		{
			UIController.SetFishingUI(false, true);
		}
		TutorialController.OnPopUpClose(Tutorial.PopupType.FACILITY);
	}

	public void CloseUIDelay()
	{
		m_CloseDelayDeltaTime += 0.1f;
		if (m_CloseDelayDeltaTime >= m_CloseDelayEndTime)
		{
			SetUIState(UIState.CLOSE);
		}
	}

	public void CloseUIDelay(float delay)
	{
		m_CloseDelayDeltaTime += 0.1f;
		if (m_CloseDelayDeltaTime >= delay)
		{
			SetUIState(UIState.CLOSE);
		}
	}

	public void SetUIState(UIState state)
	{
		switch (state)
		{
		case UIState.TURNBOARD:
			m_FrontPage.SetActive(false);
			break;
		case UIState.CLOSE:
		{
			Transform[] sortFrames = ShutterParentManager.sInstance.m_SortFrames;
			foreach (Transform transform in sortFrames)
			{
				transform.gameObject.SetActive(false);
			}
			break;
		}
		}
		m_UIState = state;
	}

	public UIState GetUIState()
	{
		return m_UIState;
	}

	public FacilityUIBoardState GetUIBoardState()
	{
		return m_UIBoardState;
	}

	public void AddSpace()
	{
		m_FacilityManager.AddFacilityCount();
		SetReserveSpace(m_FacilityManager.GetWaitItemList());
	}

	public void SendAddSpaceActionLog(string useRuby)
	{
		m_FacilityManager.SendAddFacilityCountActionLog(useRuby);
	}

	public void SkipTime()
	{
		m_FacilityManager.SetShortTimeFlag();
	}

	public void SkipTimeAll()
	{
		m_FacilityManager.SetShortTimeAllFlag();
	}

	public void SendSkipTimeActionLog(bool isSkipAll, string useRuby, UseRubyType useRubyType)
	{
		if (m_FacilityManager != null)
		{
			m_FacilityManager.SendSkipTimeActionLog(isSkipAll, useRuby, useRubyType);
		}
	}

	private string ConvertTimer(int time, bool languageFlag = false)
	{
		int num = time / 3600;
		int num2 = (time - num * 3600) / 60;
		int num3 = time - num * 3600 - num2 * 60;
		string text = string.Empty;
		if (languageFlag)
		{
			if (num > 0)
			{
				text = text + num + GameString.GetString("HOUR");
			}
			if (num2 > 0)
			{
				text = text + num2 + GetMinutesType(num2);
			}
			if (num3 > 0)
			{
				text = text + num3 + GameString.GetString("SECOND");
			}
		}
		else
		{
			if (num > 0)
			{
				text = text + ZeroCheck(num) + ":";
			}
			text = text + ZeroCheck(num2) + ":";
			text += ZeroCheck(num3);
		}
		return text;
	}

	private string ZeroCheck(int num)
	{
		if (num < 10)
		{
			return "0" + num;
		}
		return num.ToString();
	}

	private string GetMinutesType(int m)
	{
		switch (m - m / 10 * 10)
		{
		case 2:
		case 5:
		case 7:
		case 9:
			return GameString.GetString("MINUTES1");
		default:
			return GameString.GetString("MINUTES2");
		}
	}

	public void OnEscape()
	{
		if (!(Singleton<DialogManager>.I.ForefrontPanel == null))
		{
			return;
		}
		TutorialController.OnTapButton(Tutorial.ButtonType.FACILITY_CLOSE);
		CloseUI();
		if (!TutorialController.IsTutorialEnd("LetsExplorer"))
		{
			Tutorial_LetsExplorer.OnColseJewelryStudio();
			if (Tutorial_LetsExplorer.IsExistJewelryItem())
			{
				Tutorial_LetsExplorer.OnTutorialSkip();
			}
		}
	}

	private void AddPage()
	{
		if (m_FacilityManager.m_ItemMenuList.Count < m_MenuItemButton.Length * (m_Page + 1))
		{
			m_Page = 0;
		}
		else
		{
			m_Page++;
		}
		SetPagingUI();
	}

	private void DegPage()
	{
		if (m_Page - 1 < 0)
		{
			m_Page = m_FacilityManager.m_ItemMenuList.Count % m_MenuItemButton.Length - 1;
		}
		else
		{
			m_Page--;
		}
		SetPagingUI();
	}
}
