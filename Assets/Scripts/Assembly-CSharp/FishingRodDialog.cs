using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DynamicAtlas;
using UnityEngine;

public class FishingRodDialog : MonoBehaviour
{
	private enum DetailInfoMode
	{
		NORMAL = 0,
		BROKEN = 1,
		REPAIRING = 2
	}

	public static FishingRodDialog _sInstance;

	private FacilityButton m_SelectingButton;

	private FishingModel.RodInfo m_SelectingRod;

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

	private List<exSprite> m_SpriteList = new List<exSprite>();

	public static FishingRodDialog sInstance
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
				Object obj = Resources.Load("Dialog/FishingRodPopUp");
				if (obj == null)
				{
					return null;
				}
				GameObject gameObject2 = Object.Instantiate(obj) as GameObject;
				if (gameObject2 == null)
				{
					return null;
				}
				Vector3 localPosition = gameObject2.transform.localPosition;
				gameObject2.transform.parent = gameObject.transform;
				gameObject2.transform.localPosition = localPosition;
				gameObject2.name = "FishingRodPopUp";
				_sInstance = gameObject2.GetComponent<FishingRodDialog>();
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
		for (int i = 0; i < m_SpriteList.Count; i++)
		{
			exSprite exSprite2 = m_SpriteList[i];
			if (exSprite2.IsLoadComplete())
			{
				DynamicSpriteManager.NotifyBlitComplete(exSprite2);
				exSprite2.GetComponent<Renderer>().enabled = true;
				m_SpriteList.Remove(exSprite2);
				i--;
			}
			else
			{
				exSprite2.GetComponent<Renderer>().enabled = false;
			}
		}
		if (m_SelectingButton != null)
		{
			if (FishingController.IsRodRepairing(m_SelectingButton.GetItem().ToString()))
			{
				UpdateRepairTime();
				return;
			}
			ItemList selectedRod = GetSelectedRod();
			if (FishingController.GetRodCount(selectedRod.ToString()) > 0)
			{
				SetUpDetailInfo(DetailInfoMode.NORMAL);
			}
			else
			{
				SetUpDetailInfo(DetailInfoMode.BROKEN);
			}
			SetDialog(false);
		}
		else
		{
			SetDialog(false);
		}
	}

	public void ButtonPressed(ButtonManager iButton)
	{
		FacilityButton component = iButton.GetComponent<FacilityButton>();
		if (component != null)
		{
			_TapRodButton(component);
		}
	}

	public void ButtonReleased(ButtonManager iButton)
	{
		switch (iButton.name)
		{
		case "CloseButton":
			CloseUI();
			break;
		case "EquipButton":
			Tutorial_FishingEquipRod.OnTapEquipRod();
			_TapEquipButton();
			StartCoroutine(WaitCloseUI());
			if (!FishingController.sInstance.m_FishingPoint.HasCatSummoned())
			{
				FishingController.sInstance.m_FishingPoint.OpenBaitPopUp();
			}
			break;
		case "RepairButton":
			Tutorial_FishingRepairRod.OnTapRepairButton();
			Tutorial_FishingBuyRod.OnNeedAnotherRod();
			_TapRepairButton();
			break;
		case "ShortTimeBtn":
			UIController.OpenUseRubyDialog(m_ShortageRubyCount, base.gameObject, "skiptime");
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
		if (!base.gameObject.activeSelf)
		{
			return;
		}
		foreach (Transform item in sInstance.transform.Find("Menu/FrontPage"))
		{
			item.GetComponent<FacilityButton>().ResetButtonStyle();
		}
		base.gameObject.SetActive(false);
		if (!FishingPoint.IsActive)
		{
			UIController.SetFishingUI(false);
		}
	}

	private void AddPage()
	{
		if (FishingController.sInstance.m_RodList.Count < m_AllButtonCount * (m_Page + 1))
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
			m_Page = FishingController.sInstance.m_RodList.Count % m_AllButtonCount - 1;
		}
		else
		{
			m_Page--;
		}
		SetDialog();
	}

	public void SetDialog(bool resetUIStyle = true)
	{
		base.gameObject.SetActive(true);
		Transform transform = sInstance.transform.Find("Info");
		if (resetUIStyle)
		{
			transform.localScale = new Vector3(0f, 0f, 1f);
			m_SelectingButton = null;
			m_SelectingRod = null;
		}
		Transform transform2 = sInstance.transform.Find("Menu");
		transform2.Find("DegPage").gameObject.SetActive(m_Page > 0);
		transform2.Find("AddPage").gameObject.SetActive(false);
		int num = 0;
		int num2 = m_Page * m_AllButtonCount;
		foreach (KeyValuePair<string, FishingModel.RodInfo> item in FishingController.sInstance.m_RodListIndexSorted)
		{
			if (item.Value.isBuy)
			{
				if (num2 <= 0)
				{
					if (num >= m_AllButtonCount)
					{
						transform2.Find("AddPage").gameObject.SetActive(true);
						break;
					}
					ItemList itemNameByName = GameController.GetItemNameByName(item.Key);
					Transform transform3 = transform2.Find("FrontPage/Button_" + num);
					transform3.Find("Check").gameObject.SetActive(itemNameByName == FishingController.sInstance.m_UsingRod);
					bool flag = item.Value.count <= 0;
					Color defaultColor = transform3.GetComponent<FacilityButton>().DefaultColor;
					transform3.Find("Batsu").gameObject.SetActive(flag);
					transform3.Find("Bg").GetComponent<exSpriteBorder>().color = ((!flag) ? defaultColor : Color.gray);
					if (FishingController.sInstance.m_UsingRod == ItemList.NONE && FishingController.sInstance.m_RodList.Count != 0)
					{
						FishingController.EquipRod(GameController.GetItemNameByName(FishingController.sInstance.m_RodList.First().Key));
					}
					if (item.Value.hasTapped || itemNameByName == FishingController.sInstance.m_UsingRod)
					{
						transform3.Find("New").gameObject.SetActive(false);
						FishingController.sInstance.m_RodList[FishingController.sInstance.m_UsingRod.ToString()].hasTapped = true;
					}
					else
					{
						transform3.Find("New").gameObject.SetActive(true);
					}
					ItemIconSprite component = transform3.Find("Item").GetComponent<ItemIconSprite>();
					exSprite component2 = component.GetComponent<exSprite>();
					FishingRodParam.Param rodParam = FishingController.GetRodParam(itemNameByName);
					ItemListParam.InnerClass itemParam = GameController.GetItemParam(itemNameByName);
					if (flag)
					{
						component.SetColor(new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, 155));
						component._SetupSprite2();
						if (component2 != null)
						{
							if (m_SpriteList.Contains(component2))
							{
								m_SpriteList.Remove(component2);
							}
							SpriteUtility.SetSpriteFromName(component2, rodParam.BreakImageKey);
							component2.GetComponent<Renderer>().enabled = true;
						}
					}
					else
					{
						component.SetColor(new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue));
						component._SetupSprite2();
						if (component2 != null && !component2.textureName.Equals("Item" + string.Format("{0:D4}", itemParam.ObjectId)))
						{
							component2.CancelLoad();
							SpriteUtility.SetItemSprite(component2, itemNameByName);
							component2.LoadDynamicSprite();
							component2.GetComponent<Renderer>().enabled = false;
							if (!m_SpriteList.Contains(component2))
							{
								m_SpriteList.Add(component2);
							}
						}
					}
					if (resetUIStyle)
					{
						transform3.GetComponent<FacilityButton>().SetItem(itemNameByName);
					}
					num++;
				}
				else
				{
					num2--;
				}
			}
			if (!FishingPoint.IsActive)
			{
				UIController.SetFishingUI(true, true);
			}
		}
		if (resetUIStyle)
		{
			for (int i = 0; i < m_AllButtonCount; i++)
			{
				Transform transform4 = transform2.Find("FrontPage/Button_" + i);
				if (transform4 != null)
				{
					transform4.GetComponent<FacilityButton>().SetDefaultPos(num, i);
					SetButtonOptionPosition(transform4, num);
					transform4.gameObject.SetActive(i < num);
				}
			}
		}
		if (resetUIStyle && base.transform.localScale != new Vector3(1f, 1f, 1f))
		{
			base.transform.Find("Menu").GetComponent<Animation>()["OpenPopUp"].time = 0f;
			base.transform.Find("Menu").GetComponent<Animation>().Play("OpenPopUp");
		}
	}

	private void SetButtonOptionPosition(Transform button, int count)
	{
		button.Find("New").localPosition = ((count < 2) ? new Vector3(60f, -70f, -2f) : ((count >= 4) ? new Vector3(30f, -40f, -2f) : new Vector3(50f, -60f, -2f)));
		button.Find("Check").localPosition = ((count < 2) ? new Vector3(60f, -70f, -2f) : ((count >= 4) ? new Vector3(30f, -40f, -2f) : new Vector3(50f, -60f, -2f)));
		button.Find("Batsu").localPosition = ((count < 2) ? new Vector3(-60f, 90f, -2f) : ((count >= 4) ? new Vector3(-40f, 60f, -2f) : new Vector3(-50f, 80f, -2f)));
	}

	private void _TapRodButton(FacilityButton button)
	{
		Tutorial_FishingEquipRod.OnTapRod();
		Tutorial_FishingRepairRod.OnTapRod(button.GetItem());
		FishingController.sInstance.m_RodList[button.GetItem().ToString()].hasTapped = true;
		button.transform.Find("New").gameObject.SetActive(false);
		if (m_SelectingButton == null)
		{
			button.ButtonSelect();
			m_SelectingButton = button;
			m_SelectingRod = FishingController.sInstance.m_RodList[button.GetItem().ToString()];
		}
		else if (m_SelectingButton == button)
		{
			button.ButtonUnSelect();
			m_SelectingButton = null;
			m_SelectingRod = null;
		}
		else
		{
			button.ButtonSelect();
			m_SelectingButton.ButtonUnSelect();
			m_SelectingButton = button;
			m_SelectingRod = FishingController.sInstance.m_RodList[button.GetItem().ToString()];
		}
		SetInfoDialog();
	}

	private void _TapEquipButton()
	{
		ItemList selectedRod = GetSelectedRod();
		if (selectedRod == ItemList.NONE)
		{
			return;
		}
		FishingController.EquipRod(selectedRod);
		foreach (Transform item in sInstance.transform.Find("Menu/FrontPage"))
		{
			item.Find("Check").gameObject.SetActive(false);
		}
		m_SelectingButton.transform.Find("Check").gameObject.SetActive(true);
		m_SelectingButton.transform.Find("Check").GetComponent<Animation>().Play("OpenPopUp");
	}

	private void _TapRepairButton()
	{
		ItemList selectedRod = GetSelectedRod();
		if (FishingController.IsRepairingRodExist())
		{
			UIController.OpenCautionDialogOfExistRepair(selectedRod, FishingController.GetRepairingRod());
		}
		else if (FishingRodBox.SummonCat())
		{
			FishingController.StartRepairRod(selectedRod);
			SetInfoDialog();
		}
	}

	private void SetInfoDialog()
	{
		Transform transform = sInstance.transform.Find("Info");
		bool flag = Vector3.Distance(transform.localScale, new Vector3(0f, 0f, 1f)) < 0.1f;
		if (m_SelectingButton != null)
		{
			string rodName = GetSelectedRod().ToString();
			int rodCount = FishingController.GetRodCount(rodName);
			bool flag2 = FishingController.IsRodBroken(rodName);
			bool flag3 = FishingController.IsRodRepairing(rodName);
			TextMeshHelper component = transform.Find("Name").GetComponent<TextMeshHelper>();
			component.SetTextByKeyString(m_SelectingButton.GetItem().ToString(), true, string.Empty);
			if (!flag2 && !flag3)
			{
				SetUpDetailInfo(DetailInfoMode.NORMAL);
			}
			else if (flag2 && !flag3)
			{
				SetUpDetailInfo(DetailInfoMode.BROKEN);
			}
			else if (flag2 && flag3)
			{
				SetUpDetailInfo(DetailInfoMode.REPAIRING);
			}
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

	private void SetUpDetailInfo(DetailInfoMode mode)
	{
		Transform transform = sInstance.transform.Find("Info/EquipButton");
		Transform transform2 = sInstance.transform.Find("Info/RepairButton");
		Transform transform3 = sInstance.transform.Find("Info/Status");
		Transform transform4 = sInstance.transform.Find("Info/BrokenText");
		Transform transform5 = sInstance.transform.Find("Info/TimeMeter");
		Transform transform6 = sInstance.transform.Find("Info/Count");
		Transform transform7 = sInstance.transform.Find("Info/RepairTime");
		switch (mode)
		{
		case DetailInfoMode.NORMAL:
		{
			transform.gameObject.SetActive(true);
			transform2.gameObject.SetActive(false);
			transform3.gameObject.SetActive(true);
			transform4.gameObject.SetActive(false);
			transform5.gameObject.SetActive(false);
			transform6.gameObject.SetActive(true);
			transform7.gameObject.SetActive(false);
			Transform transform8 = sInstance.transform.Find("Info/EquipButton/Text");
			transform8.localPosition = new Vector3(0f, -35f, -1f);
			RodStatus component = transform3.GetComponent<RodStatus>();
			component.Init(FishingController.GetRodParam(GetSelectedRod()));
			SetRodCountFont(GetSelectedRod().ToString());
			break;
		}
		case DetailInfoMode.BROKEN:
			transform.gameObject.SetActive(false);
			transform2.gameObject.SetActive(true);
			transform3.gameObject.SetActive(false);
			transform4.gameObject.SetActive(true);
			transform5.gameObject.SetActive(false);
			transform6.gameObject.SetActive(false);
			transform7.gameObject.SetActive(true);
			SetRepairTimeFont(GetSelectedRod());
			break;
		case DetailInfoMode.REPAIRING:
			transform.gameObject.SetActive(false);
			transform2.gameObject.SetActive(false);
			transform3.gameObject.SetActive(false);
			transform4.gameObject.SetActive(false);
			transform5.gameObject.SetActive(true);
			transform6.gameObject.SetActive(false);
			transform7.gameObject.SetActive(true);
			SetRepairTimeFont(GetSelectedRod());
			SetTimer(GetSelectedRod().ToString());
			break;
		}
	}

	private void SetRodCountFont(string selectingRod)
	{
		TextMeshHelper component = base.transform.Find("Info/Count/CounterFont").GetComponent<TextMeshHelper>();
		string text = FishingController.GetRodCount(selectingRod).ToString();
		string text2 = string.Format(GameString.GetString("FISHINGROD_DIALOG_COUNTER"), "<color='#ff0000'>" + text + "</color>");
		component.SetText(text2);
	}

	private void SetRepairTimeFont(ItemList rodItem)
	{
		TextMeshHelper component = base.transform.Find("Info/RepairTime/CounterFont").GetComponent<TextMeshHelper>();
		ItemListParam.InnerClass innerClass = GameController.sInstance.m_ItemList.Param.FirstOrDefault((ItemListParam.InnerClass c) => c.ObjectName == rodItem);
		string text = UIUtility.ConvertTime((int)innerClass.WaitTime, true);
		component.SetText(text);
	}

	private void SetTimer(string rodName)
	{
		m_FinishTime = long.Parse(FishingController.sInstance.m_RodList[rodName].time);
		ItemListParam.InnerClass innerClass = GameController.sInstance.m_ItemList.Param.FirstOrDefault((ItemListParam.InnerClass c) => c.ObjectName == GameController.GetItemNameByName(rodName));
		m_RodRepairFullTime = (long)innerClass.WaitTime;
		m_ShortageRubyCount = GameController.getShortageRubyCount(GameController.GetDiffTime(m_FinishTime));
		m_ShortageRubyCountText.SetText(m_ShortageRubyCount.ToString());
	}

	private void UpdateRepairTime()
	{
		long num = -GameController.GetDiffTime(m_FinishTime);
		m_TimeCounter.SetText(UIUtility.ConvertTime((int)num));
		m_TimerMeter.scale = new Vector2(1f - (float)num / (float)m_RodRepairFullTime, 1f);
		m_ShortageRubyCount = GameController.getShortageRubyCount(num);
		m_ShortageRubyCountText.SetText(m_ShortageRubyCount.ToString());
	}

	public long GetDiffTime()
	{
		return -GameController.GetDiffTime(m_FinishTime);
	}

	public long GetRepairFullTime()
	{
		return m_RodRepairFullTime;
	}

	public void SkipTime(ItemList rod)
	{
		FishingController.SkipRepairTime(rod);
	}

	public void SendSkipTimeActionLog(bool isSkipAll, string useRuby, ItemList rod)
	{
		int count = 1;
		string itemName = rod.ToString();
		WebRequest.sInstance.sendSkiptimeActionLog(UseRubyType.skiptime_fishingrod.ToString(), itemName, string.Empty, count, useRuby);
	}

	public ItemList GetSelectedRod()
	{
		return m_SelectingButton.GetItem();
	}
}
