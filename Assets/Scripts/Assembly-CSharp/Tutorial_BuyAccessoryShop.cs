using UnityEngine;

public class Tutorial_BuyAccessoryShop : TutorialBase2<Tutorial_BuyAccessoryShop>
{
	public enum StateList
	{
		WAIT_UNLOCK_FUNCTION = 0,
		AKINDOSPEECH43 = 1,
		OPEN_SHOP0 = 2,
		OPEN_SHOP1 = 3,
		WAIT_PURCHASE_AMUSE = 4,
		WAIT_BUILD_START_AMUSE = 5,
		WAIT_BUILD_END_AMUSE = 6,
		WAIT_BUILD_PARTICLE = 7,
		AKINDOSPEECH44 = 8,
		WAIT_TAP_AMUSE = 9,
		TAILORSPEECH1 = 10,
		WAIT_SELECT_ACCESSORY = 11,
		WAIT_TAP_OK_BUTTON = 12,
		WAIT_AFTER_PURCHASE = 13,
		TAILORSPEECH2 = 14,
		SHOW_PANEL = 15
	}

	public static ItemList TARGET_ITEM = ItemList.CLBODYAPRON1BLUE;

	public static float TUTORIAL_SCROLL_OFFSET;

	private AmuseBuildingManager m_TargetAmuse;

	private ObjectManager m_TargetAmuseObjectManager;

	private bool m_HasArrowedTarget;

	private AccessoryDialogBase m_ShopDialog;

	private static ItemList m_CurrentSelectingWear = ItemList.NONE;

	public static bool m_IsAutoScrollRequest;

	public static bool HasTappedAmuse { get; set; }

	public void WAIT_UNLOCK_FUNCTION()
	{
	}

	public void AKINDOSPEECH43()
	{
		SaveProgress();
		Speech(Tutorial.SpeechCatType.AKINDO, 43);
	}

	public void OPEN_SHOP0()
	{
		SaveProgress();
		SetArrowOnShopButtonAndWait(ShopType.BUILDING);
	}

	public void OPEN_SHOP1()
	{
		SetArrowOnShopItemAndWait("ACCESSORYSHOP");
	}

	public void WAIT_PURCHASE_AMUSE()
	{
		WaitPurchaseObjectIfEndForceDisposition("ACCESSORYSHOP");
	}

	public void WAIT_BUILD_START_AMUSE()
	{
		SaveProgress();
	}

	public void WAIT_BUILD_END_AMUSE()
	{
		SaveProgress();
	}

	public void WAIT_BUILD_PARTICLE()
	{
		SaveProgress();
		NextTutorial(2f);
		m_IsAutoScrollRequest = true;
	}

	public void AKINDOSPEECH44()
	{
		SaveProgress();
		Speech(Tutorial.SpeechCatType.AKINDO, 44);
		m_IsAutoScrollRequest = true;
	}

	public void WAIT_TAP_AMUSE()
	{
		line.ActiveGameArrow(new Vector3(0f, 30f, -3f), m_TargetAmuse.transform);
	}

	public void TAILORSPEECH1()
	{
		SaveProgress();
		Speech(Tutorial.SpeechCatType.TAILOR, 1, 0f, false);
	}

	public void WAIT_SELECT_ACCESSORY()
	{
		SaveProgress();
	}

	public void WAIT_TAP_OK_BUTTON()
	{
	}

	public void WAIT_AFTER_PURCHASE()
	{
		NextTutorial(3f);
	}

	public void TAILORSPEECH2()
	{
		SaveProgress();
		Speech(Tutorial.SpeechCatType.TAILOR, 2);
	}

	public void SHOW_PANEL()
	{
		OpenDialog("ACCESSORYTUTORIALTITLE1", "ACCESSORYTUTORIALCOMMENT1", line.Controller.m_animeLongTapNyankoPrefab, "Tutorial_LongTapNyanko");
	}

	protected override void Update()
	{
		base.Update();
		if (m_ShopDialog == null)
		{
			GameObject gameObject = UIController._GetDialog("DialogAccessoryShop");
			if (gameObject != null)
			{
				m_ShopDialog = gameObject.GetComponent<AccessoryDialogBase>();
			}
		}
		if (m_TargetAmuse == null)
		{
			Transform transform = GameController.sInstance.AmuseBox.transform.Find("ACCESSORYSHOP");
			if (transform != null)
			{
				m_TargetAmuse = transform.GetComponent<AmuseBuildingManager>();
				m_TargetAmuseObjectManager = transform.GetComponent<ObjectManager>();
			}
		}
		switch (base.Progress)
		{
		case 0:
			NextTutorial();
			break;
		case 2:
		case 3:
		case 4:
			if (HasBoughtAccessoryShop())
			{
				NextTutorial();
			}
			break;
		case 5:
			if (m_TargetAmuse != null && m_TargetAmuseObjectManager.IsFixed() && m_TargetAmuse.IsBuilding)
			{
				NextTutorial();
			}
			break;
		case 6:
			if (m_TargetAmuse != null && m_TargetAmuseObjectManager.IsFixed() && !m_TargetAmuse.IsBuilding && !m_TargetAmuse.HasBuildingCompletion)
			{
				NextTutorial();
			}
			break;
		case 9:
			if (!m_HasArrowedTarget && m_TargetAmuse != null)
			{
				m_HasArrowedTarget = true;
				line.ActiveGameArrow(new Vector3(0f, 10f, -3f), m_TargetAmuse.transform);
			}
			if (HasTappedAmuse)
			{
				NextTutorial();
			}
			break;
		case 11:
			if (!m_IsAutoScrollRequest)
			{
				m_IsAutoScrollRequest = true;
			}
			if (m_CurrentSelectingWear != TARGET_ITEM)
			{
				if (m_ShopDialog != null && m_ShopDialog.GetMannequinForTutorial(TARGET_ITEM) != null)
				{
					Quaternion tutorialArrowQuaternion = m_ShopDialog.GetTutorialArrowQuaternion(TARGET_ITEM);
					Vector3 tutorialArrowOffset = m_ShopDialog.GetTutorialArrowOffset(TARGET_ITEM);
					line.ActiveUIArrow(tutorialArrowOffset, tutorialArrowQuaternion, m_ShopDialog.m_ScrollObj.transform);
				}
			}
			else
			{
				NextTutorial();
			}
			break;
		case 12:
			if (HasAnyAccessory())
			{
				NextTutorial();
			}
			else if (m_ShopDialog != null)
			{
				line.ActiveUIArrow(new Vector3(0f, 100f, -0.5f), m_ShopDialog.GetOKButton().transform);
			}
			break;
		case 1:
		case 7:
		case 8:
		case 10:
			break;
		}
	}

	private bool HasBoughtAccessoryShop()
	{
		return GameController.GetAmuseTransform(ItemList.ACCESSORYSHOP.ToString()) != null;
	}

	public static bool HasAnyAccessory()
	{
		ItemListParam.InnerClass[] param = GameController.sInstance.m_ItemList.Param;
		foreach (ItemListParam.InnerClass innerClass in param)
		{
			if ((innerClass.ShopType == ShopType.ACCESSORIES_BUYABLE || innerClass.ShopType == ShopType.ACCESSORIES_NONBUYABLE) && 0 < PlayerController.sInstance.m_ItemCount[(int)innerClass.ObjectName])
			{
				return true;
			}
		}
		return false;
	}

	public static void OnTapAccessoryMannequin(WearAccessoryInfo wearAccessoryInfo)
	{
		m_CurrentSelectingWear = GameController.GetItemNameByName(wearAccessoryInfo.name);
	}

	public override void OnTutorialSkipFromServer()
	{
		base.OnTutorialSkipFromServer();
	}
}
