using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FisheryBoatDialog : MonoBehaviour
{
	private static FisheryBoatDialog _sInstance;

	public Material[] m_usedMaterial;

	private FacilityButtonExtend m_SelectingButton;

	private FisheryModel.RouteInfo m_SelectingRoute;

	private exSpriteBorder m_TimerMeter;

	private TextMeshHelper m_TimeCounter;

	private long m_FinishTime;

	private long m_RodRepairFullTime;

	private int m_ShortageRubyCount;

	private TextMeshHelper m_ShortageRubyCountText;

	private int m_Page;

	private int m_AllButtonCount;

	private static float UPDATE_TIME_INTERVAL = 1f;

	private float m_IntervalCounter;

	public Vector3 m_countPopupOffset = new Vector3(0f, 5f, 0f);

	public static FisheryBoatDialog sInstance
	{
		get
		{
			if (_sInstance == null)
			{
				var ui = UIController.sInstance;
                if (ui != null && ui.m_FisheryPopUp != null)
                    _sInstance = ui.m_FisheryPopUp.GetComponent<FisheryBoatDialog>();
			}
			return _sInstance;
		}
	}

	private void Awake()
	{
		m_TimerMeter = base.transform.Find("Info/TimeMeter/MeterBtm/MeterMid").GetComponent<exSpriteBorder>();
		m_TimeCounter = base.transform.Find("Info/TimeMeter/MeterBtm/Count").GetComponent<TextMeshHelper>();
		m_ShortageRubyCountText = base.transform.Find("Info/TimeMeter/ShortTimeBtn/RubyBase/Number").GetComponent<TextMeshHelper>();
		m_AllButtonCount = base.transform.Find("Menu/FrontPage").childCount;
	}

	private void Update()
	{
		if (m_SelectingButton != null)
		{
			ItemList selectedRoute = GetSelectedRoute();
		}
	}

	public void ButtonPressed(ButtonManager iButton)
	{
		FacilityButtonExtend component = iButton.GetComponent<FacilityButtonExtend>();
		if (component != null)
		{
			_TapRouteButton(component);
		}
	}

	public void ButtonReleased(ButtonManager iButton)
	{
		switch (iButton.name)
		{
		case "CloseButton":
			CloseUI();
			break;
		case "StartButton":
			_TapStartButton();
			if (!TutorialController.IsTutorialEnd("LetsFishery"))
			{
				Tutorial_LetsFishery.OnTapStartFishery();
			}
			break;
		case "RepairButton":
			_TapRepairButton();
			break;
		case "ShortTimeBtn":
			break;
		case "AddPage":
			AddPage();
			break;
		case "DegPage":
			DegPage();
			break;
		}
	}

	private IEnumerator WaitCloseUI()
	{
		yield return new WaitForSeconds(0.5f);
		CloseUI();
	}

	public void CloseUI()
	{
		if (base.gameObject.activeSelf)
		{
			_UnloadTexture();
		}
		if (!base.gameObject.activeSelf)
		{
			return;
		}
		foreach (Transform item in sInstance.transform.Find("Menu/FrontPage"))
		{
			item.GetComponent<FacilityButtonExtend>().ResetButtonStyle();
		}
		base.gameObject.SetActive(false);
		base.transform.Find("Count").GetComponent<FisheryBoatCountPopUp>().Close();
		UIController.SetFishingUI(false);
		EL_Singleton<SoundManager>.GetInstance().FadeoutBGM(1f, () =>
		{
			EL_Singleton<SoundManager>.GetInstance().FadeinBGM(1f, BGMClips.BGM_Game_DL);
		});
	}

	private void AddPage()
	{
		if (FisheryController.sInstance.m_RouteList.Count < m_AllButtonCount * (m_Page + 1))
		{
			m_Page = 0;
		}
		else
		{
			m_Page++;
		}
		SetDialog();
	}

	private void DegPage()
	{
		if (m_Page - 1 < 0)
		{
			m_Page = FisheryController.sInstance.m_RouteList.Count % m_AllButtonCount - 1;
		}
		else
		{
			m_Page--;
		}
		SetDialog();
	}

	public void SetDialog(bool resetUIStyle = true)
	{
		GameCamera.MoveHighSpeed(FisheryController.sInstance.m_Bollard.transform.position + new Vector3(-2f, 6.5f, 0f), 8f);
		UIController.SetFishingUI(true);
		if (!FisheryManager.IsBrokenUsingBoat())
		{
			EL_Singleton<SoundManager>.GetInstance().FadeoutBGM(0.5f, () =>
			{
				EL_Singleton<SoundManager>.GetInstance().StopAllSE();
				EL_Singleton<SoundManager>.GetInstance().FadeinBGM(1f, BGMClips.BGM_Fishing_DL);
			});
		}
		base.gameObject.SetActive(true);
		_LoadTexture();
		Transform transform = sInstance.transform.Find("Info");
		Transform transform2 = sInstance.transform.Find("Count");
		if (resetUIStyle)
		{
			transform.localScale = new Vector3(0f, 0f, 1f);
			m_SelectingButton = null;
			m_SelectingRoute = null;
			transform2.localScale = new Vector3(0f, 0f, 1f);
			GameObject usingBoatObject = FisheryController.sInstance.GetUsingBoatObject();
			if (usingBoatObject != null)
			{
				FisheryBoat component = usingBoatObject.GetComponent<FisheryBoat>();
				base.transform.Find("Count").GetComponent<FisheryBoatCountPopUp>().Open(FisheryController.sInstance.GetUsingBoatObject().transform.position + component.m_PopupOffset);
			}
		}
		Transform transform3 = sInstance.transform.Find("Menu");
		transform3.Find("DegPage").gameObject.SetActive(m_Page > 0);
		transform3.Find("AddPage").gameObject.SetActive(false);
		int num = 0;
		int num2 = m_Page * m_AllButtonCount;
		if (!FisheryManager.IsBrokenUsingBoat())
		{
			foreach (KeyValuePair<string, FisheryModel.RouteInfo> item in FisheryController.sInstance.m_RouteListIndexSorted)
			{
				if (num2 <= 0)
				{
					if (num >= m_AllButtonCount)
					{
						transform3.Find("AddPage").gameObject.SetActive(true);
						break;
					}
					ItemList itemNameByName = GameController.GetItemNameByName(item.Key);
					Transform transform4 = transform3.Find("FrontPage/Button_" + num);
					ItemIconSprite component2 = transform4.Find("Item").GetComponent<ItemIconSprite>();
					component2.SetSprite(itemNameByName);
					component2.SetColor(new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue));
					Transform transform5 = transform4.Find("Batsu");
					if (transform5 != null)
					{
						transform5.gameObject.SetActive(false);
					}
					Transform transform6 = transform4.Find("Bg");
					transform6.gameObject.SetActive(false);
					if (item.Value.hasTapped || itemNameByName == FisheryController.sInstance.m_UsingRoute)
					{
						transform4.Find("New").gameObject.SetActive(false);
					}
					else
					{
						transform4.Find("New").gameObject.SetActive(true);
					}
					string keyString = FisheryController.sInstance.m_UsingBoat.ToString();
					TextMeshHelper component3 = transform.Find("Name").GetComponent<TextMeshHelper>();
					component3.SetTextByKeyString(keyString, true, string.Empty);
					TextMeshHelper component4 = transform2.Find("CounterFont").GetComponent<TextMeshHelper>();
					string text = FisheryController.GetUsingBoatCount().ToString();
					string text2 = string.Format(GameString.GetString("FISHINGROD_DIALOG_COUNTER"), "<color='#ff0000'>" + text + "</color>");
					component4.SetText(text2);
					ItemIconSprite component5 = transform2.Find("Item").GetComponent<ItemIconSprite>();
					component5.SetSprite(FisheryController.sInstance.m_UsingBoat);
					if (resetUIStyle)
					{
						transform4.GetComponent<FacilityButtonExtend>().SetItem(itemNameByName);
					}
					num++;
				}
				else
				{
					num2--;
				}
			}
		}
		else
		{
			num = 1;
			ItemList usingBoat = FisheryController.sInstance.m_UsingBoat;
			Transform transform7 = transform3.Find("FrontPage/Button_0");
			ItemIconSprite component6 = transform7.Find("Item").GetComponent<ItemIconSprite>();
			component6.SetImage(usingBoat.ToString() + "_BROKEN");
			Transform transform8 = transform7.Find("Bg");
			transform8.gameObject.SetActive(true);
			transform7.Find("New").gameObject.SetActive(false);
			TextMeshHelper component7 = transform2.Find("CounterFont").GetComponent<TextMeshHelper>();
			string text3 = FisheryController.GetUsingBoatCount().ToString();
			string text4 = string.Format(GameString.GetString("FISHINGROD_DIALOG_COUNTER"), "<color='#ff0000'>" + text3 + "</color>");
			component7.SetText(text4);
			ItemIconSprite component8 = transform2.Find("Item").GetComponent<ItemIconSprite>();
			component8.SetSprite(FisheryController.sInstance.m_UsingBoat);
			GameObject gameObject = transform7.Find("Batsu").gameObject;
			if (gameObject != null)
			{
				gameObject.SetActive(true);
			}
			if (resetUIStyle)
			{
				transform7.GetComponent<FacilityButtonExtend>().SetItem(usingBoat);
				_TapRouteButton(transform7.GetComponent<FacilityButtonExtend>());
			}
		}
		if (resetUIStyle)
		{
			for (int num3 = 0; num3 < m_AllButtonCount; num3++)
			{
				Transform transform9 = transform3.Find("FrontPage/Button_" + num3);
				if (transform9 != null)
				{
					if (!FisheryManager.IsBrokenUsingBoat())
					{
						transform9.GetComponent<FacilityButtonExtend>().SetDefaultPos(num, num3);
					}
					else
					{
						transform9.GetComponent<FacilityButtonExtend>().SetDefaultPos(num, num3, 0.8f);
					}
					SetButtonOptionPosition(transform9, num);
					transform9.gameObject.SetActive(num3 < num);
				}
			}
		}
		if (resetUIStyle && base.transform.localScale != new Vector3(1f, 1f, 1f))
		{
			base.transform.Find("Menu").GetComponent<Animation>()["OpenDialog"].time = 0f;
			base.transform.Find("Menu").GetComponent<Animation>().Play("OpenDialog");
		}
		if (!FisheryManager.IsBrokenUsingBoat())
		{
			if (!TutorialController.IsTutorialEnd("LetsFishery"))
			{
				Tutorial_LetsFishery.OnTapFisheryBoat();
			}
		}
		else if (!TutorialController.IsTutorialEnd("RepairFishery"))
		{
			Tutorial_RepairFishery.OnTapBrokenBoat();
		}
	}

	private void SetButtonOptionPosition(Transform button, int count)
	{
		button.Find("New").localPosition = ((count < 2) ? new Vector3(60f, -70f, -2f) : ((count >= 4) ? new Vector3(30f, -40f, -2f) : new Vector3(50f, -60f, -2f)));
		button.Find("Batsu").localPosition = ((count < 2) ? new Vector3(-60f, 90f, -2f) : ((count >= 4) ? new Vector3(-40f, 60f, -2f) : new Vector3(-50f, 80f, -2f)));
	}

	private void _TapRouteButton(FacilityButtonExtend button)
	{
		if (!FisheryManager.IsBrokenUsingBoat())
		{
			FisheryController.sInstance.m_RouteList[button.GetItem().ToString()].hasTapped = true;
			button.transform.Find("New").gameObject.SetActive(false);
			if (m_SelectingButton == null)
			{
				button.ButtonSelect();
				m_SelectingButton = button;
				m_SelectingRoute = FisheryController.sInstance.m_RouteList[button.GetItem().ToString()];
			}
			else if (m_SelectingButton == button)
			{
				button.ButtonUnSelect();
				m_SelectingButton = null;
				m_SelectingRoute = null;
			}
			else
			{
				button.ButtonSelect();
				m_SelectingButton.ButtonUnSelect();
				m_SelectingButton = button;
				m_SelectingRoute = FisheryController.sInstance.m_RouteList[button.GetItem().ToString()];
			}
		}
		else if (m_SelectingButton == null)
		{
			button.ButtonSelect();
			m_SelectingButton = button;
		}
		else if (m_SelectingButton == button)
		{
			button.ButtonSelect();
			m_SelectingButton = button;
		}
		else
		{
			button.ButtonSelect();
			m_SelectingButton.ButtonUnSelect();
			m_SelectingButton = button;
		}
		SetInfoDialog();
	}

	private void _TapStartButton()
	{
		if (FisheryController.sInstance.GetRouteParamByRouteName(m_SelectingButton.GetItem()).NeedPeople <= PlayerController.GetFreeCatCount())
		{
			FisheryManager.sInstance.StartFishing(m_SelectingButton.GetItem());
			StartCoroutine(WaitCloseUI());
		}
		else
		{
			UIController.OpenCatEmptyDialog();
		}
	}

	private void _TapRepairButton()
	{
		FisheryManager.StartRepairBoat();
		StartCoroutine(WaitCloseUI());
		if (!TutorialController.IsTutorialEnd("RepairFishery"))
		{
			Tutorial_RepairFishery.OnTapBrokenBoat();
		}
	}

	private void SetInfoDialog()
	{
		Transform transform = sInstance.transform.Find("Info");
		bool flag = Vector3.Distance(transform.localScale, new Vector3(0f, 0f, 1f)) < 0.1f;
		if (!FisheryManager.IsBrokenUsingBoat())
		{
			if (m_SelectingButton != null)
			{
				string text = GetSelectedRoute().ToString();
				ItemList item = m_SelectingButton.GetItem();
				FisheryRouteParam.Param routeParamByRouteName = FisheryController.sInstance.GetRouteParamByRouteName(item);
				TextMeshHelper component = transform.Find("Name").GetComponent<TextMeshHelper>();
				component.SetTextByKeyString(item.ToString(), true, string.Empty);
				Transform transform2 = transform.Find("AccountText");
				transform2.gameObject.SetActive(true);
				TextMeshHelper component2 = transform.Find("AccountText").GetComponent<TextMeshHelper>();
				component2.SetTextByKeyString(item.ToString() + "_TIPS", true, string.Empty);
				Transform transform3 = transform.Find("People");
				transform3.gameObject.SetActive(true);
				TextMeshHelper component3 = transform.Find("People/CounterFont").GetComponent<TextMeshHelper>();
				component3.gameObject.SetActive(true);
				component3.SetText("…" + routeParamByRouteName.NeedPeople);
				SetTimer(m_SelectingButton.GetItem());
				Transform transform4 = transform.Find("Materials");
				transform4.gameObject.SetActive(false);
				if (flag && !transform.GetComponent<Animation>().IsPlaying("OpenDialog"))
				{
					transform.GetComponent<Animation>().Play("OpenDialog");
				}
			}
			else if (!flag && !transform.GetComponent<Animation>().IsPlaying("CloseDialog"))
			{
				transform.GetComponent<Animation>().Play("CloseDialog");
			}
			Transform transform5 = transform.Find("StartButton");
			transform5.gameObject.SetActive(true);
			Transform transform6 = transform.Find("RepairButton");
			transform6.gameObject.SetActive(false);
			if (!TutorialController.IsTutorialEnd("LetsFishery"))
			{
				Tutorial_LetsFishery.OnTapFisheryRoute();
			}
		}
		else if (m_SelectingButton != null)
		{
			string keyString = m_SelectingButton.GetItem().ToString();
			ItemList item2 = m_SelectingButton.GetItem();
			TextMeshHelper component4 = transform.Find("Name").GetComponent<TextMeshHelper>();
			component4.SetTextByKeyString(keyString, true, string.Empty);
			Transform transform7 = transform.Find("AccountText");
			transform7.gameObject.SetActive(false);
			Transform transform8 = transform.Find("People");
			transform8.gameObject.SetActive(false);
			FisheryBoatParam.Param usingBoatParamByName = FisheryController.sInstance.GetUsingBoatParamByName();
			string text2 = UIUtility.ConvertTime(usingBoatParamByName.RepairTime, true);
			TextMeshHelper component5 = transform.Find("Time/CounterFont").GetComponent<TextMeshHelper>();
			component5.SetText(text2);
			ItemList itemList = ItemList.NONE;
			Transform transform9 = transform.Find("Materials");
			transform9.gameObject.SetActive(true);
			itemList = GameController.GetItemParam(usingBoatParamByName.Name).Material_0;
			if (itemList != ItemList.NONE)
			{
				transform9.Find("Material_0").gameObject.SetActive(true);
				ItemIconSprite component6 = transform9.Find("Material_0/Item").GetComponent<ItemIconSprite>();
				component6.SetSprite(itemList);
				component6.SetColor(new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue));
				TextMeshHelper component7 = transform9.Find("Material_0/Count").GetComponent<TextMeshHelper>();
				component7.SetText(GameController.GetItemParam(usingBoatParamByName.Name).MaterialCount_0.ToString());
			}
			else
			{
				transform9.Find("Material_0").gameObject.SetActive(false);
			}
			itemList = GameController.GetItemParam(usingBoatParamByName.Name).Material_1;
			if (itemList != ItemList.NONE)
			{
				transform9.Find("Material_1").gameObject.SetActive(true);
				ItemIconSprite component8 = transform9.Find("Material_1/Item").GetComponent<ItemIconSprite>();
				component8.SetSprite(itemList);
				component8.SetColor(new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue));
				TextMeshHelper component9 = transform9.Find("Material_1/Count").GetComponent<TextMeshHelper>();
				component9.SetText(GameController.GetItemParam(usingBoatParamByName.Name).MaterialCount_1.ToString());
			}
			else
			{
				transform9.Find("Material_1").gameObject.SetActive(false);
			}
			itemList = GameController.GetItemParam(usingBoatParamByName.Name).Material_2;
			if (itemList != ItemList.NONE)
			{
				transform9.Find("Material_2").gameObject.SetActive(true);
				ItemIconSprite component10 = transform9.Find("Material_2/Item").GetComponent<ItemIconSprite>();
				component10.SetSprite(itemList);
				component10.SetColor(new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue));
				TextMeshHelper component11 = transform9.Find("Material_2/Count").GetComponent<TextMeshHelper>();
				component11.SetText(GameController.GetItemParam(usingBoatParamByName.Name).MaterialCount_2.ToString());
			}
			else
			{
				transform9.Find("Material_2").gameObject.SetActive(false);
			}
			Transform transform10 = transform.Find("StartButton");
			transform10.gameObject.SetActive(false);
			Transform transform11 = transform.Find("RepairButton");
			transform11.gameObject.SetActive(true);
			if (flag && !transform.GetComponent<Animation>().IsPlaying("OpenDialog"))
			{
				transform.GetComponent<Animation>().Play("OpenDialog");
			}
		}
		else if (!flag && !transform.GetComponent<Animation>().IsPlaying("CloseDialog"))
		{
			transform.GetComponent<Animation>().Play("CloseDialog");
		}
	}

	private void SetTimer(ItemList item)
	{
		Transform transform = sInstance.transform.Find("Info");
		FisheryRouteParam.Param routeParamByRouteName = FisheryController.sInstance.GetRouteParamByRouteName(item);
		string text = UIUtility.ConvertTime(routeParamByRouteName.FisheryTime, true);
		TextMeshHelper component = transform.Find("Time/CounterFont").GetComponent<TextMeshHelper>();
		component.SetText(text);
	}

	public ItemList GetSelectedRoute()
	{
		return m_SelectingButton.GetItem();
	}

	protected void _LoadTexture()
	{
		Material[] usedMaterial = m_usedMaterial;
		foreach (Material material in usedMaterial)
		{
			TextureManager.Retain(material);
		}
	}

	protected void _UnloadTexture()
	{
		Material[] usedMaterial = m_usedMaterial;
		foreach (Material material in usedMaterial)
		{
			TextureManager.Release(material);
		}
	}
}
