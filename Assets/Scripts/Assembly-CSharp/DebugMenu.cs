using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public class DebugMenu : MonoBehaviour
{
	private bool openDebugMenu;

	private string countString = string.Empty;

	private string orderID = string.Empty;

	private Vector2 m_ItemScrollViewVector = Vector2.zero;

	private int m_ItemSelected;

	private string[] m_ItemTexts;

	private Vector2 m_AccessoryScrollViewVector = Vector2.zero;

	private int m_AccessorySelected;

	private string[] m_AllAccessoryTexts;

	private string[] m_HeadAccessoryTexts;

	private string[] m_BodyAccessoryTexts;

	private int m_CachedPlayerLevel;

	private int m_CachedBuyableNyankoCount;

	private Vector2 debugMenuScroll;

	public static int InputEnabled;

	public static bool IsFishNamePlateEnabled;

	private int screenshotCount;

	private bool enableScreenShotButton;

	private string followUID = string.Empty;

	private string friendUID = string.Empty;

	private string URL = string.Empty;

	[SerializeField]
	private Vector2 ssButtonPosition = new Vector2(510f, 100f);

	[SerializeField]
	private Vector2 ssButtonSize = new Vector2(100f, 150f);

	private bool show = true;

	private float skipTime;

	private float beforeTimeScale = 1f;

	private void Awake()
	{
		if (!Property.debugMenu)
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	public static void ResetStaticValues()
	{
		InputEnabled = 0;
	}

	private bool ButtonAndCloseMenu(string label)
	{
		bool flag = GUILayout.Button(label);
		if (flag)
		{
			openDebugMenu = false;
			InputEnabled--;
		}
		return flag;
	}

	public static void SetEnabledInput()
	{
		bool flag = InputEnabled <= 0;
		if (!(GameController.sInstance == null))
		{
			TouchController touchController = GameController.sInstance.m_TouchController;
			if (!(touchController == null))
			{
				_SetEnableBoxCollider(touchController.m_UICamera, !flag);
				_SetEnableBoxCollider(touchController.m_GameCamera, !flag);
			}
		}
	}

	private static void _SetEnableBoxCollider(Camera camera, bool enable)
	{
		if (!(camera == null))
		{
			BoxCollider componentInChildren = camera.GetComponentInChildren<BoxCollider>();
			if ((bool)componentInChildren)
			{
				componentInChildren.enabled = enable;
			}
		}
	}

	private void _ScreenShot()
	{
		string text = "Screenshot_" + DateTime.Now.ToString("yyyy-MM-dd-HH-mm-ss") + ".png";
		int width = Screen.width;
		int height = Screen.height;
		Texture2D texture2D = new Texture2D(width, height, TextureFormat.ARGB32, false);
		texture2D.ReadPixels(new Rect(0f, 0f, width, height), 0, 0);
		texture2D.Apply();
		byte[] array = texture2D.EncodeToPNG();
		string path = "/sdcard/Pictures/Screenshots/" + text;
		using (FileStream fileStream = File.OpenWrite(path))
		{
			fileStream.Write(array, 0, array.Length);
		}
	}

	private void OnGUI()
	{
		float num = (float)Screen.height / 320f;
		GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(num, num, 1f));
		Vector3 position = GameCamera.Position;
		if (position.x < -50f && position.y < -25f)
		{
			if (GUI.Button(new Rect(0f, 270f, 50f, 50f), string.Empty))
			{
				show ^= true;
			}
			if (GUI.Button(new Rect(0f, 220f, 50f, 50f), string.Empty))
			{
				GameObject gameObject = UICamera.Get().gameObject;
				gameObject.SetActive(!gameObject.activeSelf);
			}
		}
		if (!show)
		{
			return;
		}
		SetEnabledInput();
		if (screenshotCount > 0)
		{
			screenshotCount--;
			if (screenshotCount == 5)
			{
				_ScreenShot();
			}
			return;
		}
		Rect rect = new Rect(216.666f, 0f, 100f, 20f);
		if (enableScreenShotButton)
		{
			Rect position2 = new Rect(ssButtonPosition.x, ssButtonPosition.y, ssButtonSize.x, ssButtonSize.y);
			if (GUI.Button(position2, "SS") || Input.GetKeyDown("space"))
			{
				screenshotCount = 10;
				return;
			}
		}
		if (skipTime > 0f)
		{
			skipTime -= Time.deltaTime;
			if (skipTime <= 0f)
			{
				Time.timeScale = beforeTimeScale;
			}
		}
		float num2 = 75f;
		if (openDebugMenu)
		{
			if (GUI.Button(rect, "Close"))
			{
				openDebugMenu = false;
				InputEnabled--;
			}
			float num3 = Camera.main.pixelWidth / Camera.main.pixelHeight;
			float num4 = 10f;
			Rect screenRect = new Rect(num4, 30f, 420f * num3 - num4 - num4, 270f);
			Rect position3 = new Rect(screenRect.x - 10f, screenRect.y - 10f, screenRect.width + 20f, screenRect.height + 20f);
			GUI.Box(position3, string.Empty);
			GUI.Box(position3, string.Empty);
			GUILayout.BeginArea(screenRect);
			debugMenuScroll = GUILayout.BeginScrollView(debugMenuScroll, GUILayout.Width(screenRect.width), GUILayout.Height(screenRect.height));
			GUILayout.BeginHorizontal();
			GUILayout.Label("Time", GUILayout.MaxWidth(num2));
			long num5 = 0L;
			if (ButtonAndCloseMenu("+1m"))
			{
				num5 = 60L;
			}
			if (ButtonAndCloseMenu("+10m"))
			{
				num5 = 600L;
			}
			if (ButtonAndCloseMenu("+1h"))
			{
				num5 = 3600L;
			}
			if (ButtonAndCloseMenu("+10h"))
			{
				num5 = 36000L;
			}
			if (ButtonAndCloseMenu("+1d"))
			{
				num5 = 86400L;
			}
			if (ButtonAndCloseMenu("+2d"))
			{
				num5 = 172800L;
			}
			if (num5 > 0)
			{
				GameController.sInstance.m_DeltaTime += num5 * 1000 * 1000 * 10;
			}
			GUILayout.EndHorizontal();
			GUILayout.BeginHorizontal();
			GUILayout.Label("TimeScale", GUILayout.MaxWidth(num2));
			if (ButtonAndCloseMenu("x0.1"))
			{
				Time.timeScale = 0.1f;
			}
			if (ButtonAndCloseMenu("x1"))
			{
				Time.timeScale = 1f;
			}
			if (ButtonAndCloseMenu("x10"))
			{
				Time.timeScale = 10f;
			}
			if (ButtonAndCloseMenu("x100"))
			{
				Time.timeScale = 100f;
			}
			if (ButtonAndCloseMenu("+"))
			{
				Time.timeScale++;
			}
			if (ButtonAndCloseMenu("-"))
			{
				Time.timeScale--;
			}
			GUILayout.EndHorizontal();
			GUILayout.BeginHorizontal();
			GUILayout.Label("Money", GUILayout.MaxWidth(num2));
			int num6 = 0;
			if (ButtonAndCloseMenu("=0"))
			{
				num6 = -PlayerController.GetMoney();
			}
			if (ButtonAndCloseMenu("1000"))
			{
				num6 = 1000;
			}
			if (ButtonAndCloseMenu("10000"))
			{
				num6 = 10000;
			}
			if (ButtonAndCloseMenu("100000000"))
			{
				num6 = 100000000;
			}
			if (num6 != 0)
			{
				PlayerController.AddMoney(num6);
				PlayerController.AddDummyMoney(num6);
			}
			GUILayout.EndHorizontal();
			GUILayout.BeginHorizontal();
			GUILayout.Label("Ruby", GUILayout.MaxWidth(num2));
			if (ButtonAndCloseMenu("=0"))
			{
				PlayerController.GetRuby();
				WebRequest.sInstance.CheckRuby(UseRubyType.buy_money.ToString(), PlayerController.GetRuby().ToString());
			}
			if (ButtonAndCloseMenu("10"))
			{
				WebRequest.sInstance.AddRuby("10", false);
			}
			if (ButtonAndCloseMenu("1000"))
			{
				WebRequest.sInstance.AddRuby("1000", false);
			}
			if (ButtonAndCloseMenu("100000"))
			{
				WebRequest.sInstance.AddRuby("100000", false);
			}
			GUILayout.EndHorizontal();
			GUILayout.BeginHorizontal();
			GUILayout.Label("Level", GUILayout.MaxWidth(num2));
			int num7 = -1;
			if (ButtonAndCloseMenu("+1"))
			{
				num7 = 1;
			}
			if (ButtonAndCloseMenu("+3"))
			{
				num7 = 3;
			}
			if (ButtonAndCloseMenu("+5"))
			{
				num7 = 5;
			}
			if (ButtonAndCloseMenu("+10"))
			{
				num7 = 10;
			}
			if (ButtonAndCloseMenu("+30"))
			{
				num7 = 30;
			}
			if (ButtonAndCloseMenu("+40"))
			{
				num7 = 40;
			}
			if (ButtonAndCloseMenu("+100"))
			{
				num7 = 100;
			}
			if (num7 > 0)
			{
				GameController.DeBugAddLevel(num7);
			}
			GUILayout.EndHorizontal();
			GUILayout.BeginHorizontal();
			GUILayout.Label("ShopLevel", GUILayout.MaxWidth(num2));
			int num8 = -1;
			if (ButtonAndCloseMenu("+1"))
			{
				num8 = 1;
			}
			if (num8 > 0)
			{
				ShopLevelController.DebugAddShopLevel();
			}
			GUILayout.EndHorizontal();
			GUILayout.BeginHorizontal();
			GUILayout.Label("FacilityCheck", GUILayout.MaxWidth(num2));
			int num9 = -1;
			if (ButtonAndCloseMenu("+1"))
			{
				GetFacilityInfoInFacilityId getFacilityInfoInFacilityId = new GetFacilityInfoInFacilityId(12);
				Debug.Log(getFacilityInfoInFacilityId.GetItemList());
				Debug.Log(getFacilityInfoInFacilityId.GetName());
				GetFacilityInfoInItemList getFacilityInfoInItemList = new GetFacilityInfoInItemList(ItemList.TOFUFACTORY);
				Debug.Log(getFacilityInfoInItemList.GetFacilityId());
				Debug.Log(getFacilityInfoInItemList.GetName());
				GetFacilityInfoInName getFacilityInfoInName = new GetFacilityInfoInName("TOFUFACTORY");
				Debug.Log(getFacilityInfoInName.GetItemList());
				Debug.Log(getFacilityInfoInName.GetFacilityId());
			}
			GUILayout.EndHorizontal();
			GUILayout.BeginHorizontal();
			GUILayout.Label("Exp", GUILayout.MaxWidth(num2));
			if (ButtonAndCloseMenu("+100"))
			{
				PlayerController.AddExperience(100);
				PlayerController.AddDummyExperience(100);
			}
			if (ButtonAndCloseMenu("+500"))
			{
				PlayerController.AddExperience(500);
				PlayerController.AddDummyExperience(500);
			}
			if (ButtonAndCloseMenu("+1000"))
			{
				PlayerController.AddExperience(1000);
				PlayerController.AddDummyExperience(1000);
			}
			if (ButtonAndCloseMenu("+next-1"))
			{
				PlayerController.AddExperience(PlayerController.GetNextLevelExperience() - PlayerController.GetExperience() - 1);
				PlayerController.AddDummyExperience(PlayerController.GetDummyNextLevelExperience() - PlayerController.GetDummyExperience() - 1);
			}
			GUILayout.EndHorizontal();
			GUILayout.BeginHorizontal();
			GUILayout.Label("FishingExp", GUILayout.MaxWidth(num2));
			if (ButtonAndCloseMenu("Next"))
			{
				int exp = FishingController.GetFishingLevelParam(FishingController.GetLevel()).Exp;
				int exp2 = FishingController.GetExp();
				FishingController.sInstance.AddExpWithUpdateUI(exp - exp2);
				UIController.OpenFishingLevelUpDialog(() =>
				{
				});
			}
			if (ButtonAndCloseMenu("Next-1"))
			{
				int exp3 = FishingController.GetFishingLevelParam(FishingController.GetLevel()).Exp;
				int exp4 = FishingController.GetExp();
				FishingController.sInstance.AddExpWithUpdateUI(exp3 - exp4 - 1);
			}
			if (ButtonAndCloseMenu("6"))
			{
				ChangeFishingLevel(6);
			}
			if (ButtonAndCloseMenu("7"))
			{
				ChangeFishingLevel(7);
			}
			if (ButtonAndCloseMenu("10"))
			{
				ChangeFishingLevel(10);
			}
			if (ButtonAndCloseMenu("14"))
			{
				ChangeFishingLevel(14);
			}
			if (ButtonAndCloseMenu("15"))
			{
				ChangeFishingLevel(15);
			}
			if (ButtonAndCloseMenu("16"))
			{
				ChangeFishingLevel(16);
			}
			if (ButtonAndCloseMenu("Max"))
			{
				int num10 = FishingController.GetLevel();
				int num11 = 0;
				while (true)
				{
					FishingLevelParam.Param fishingLevelParam = FishingController.GetFishingLevelParam(num10);
					if (fishingLevelParam == null)
					{
						break;
					}
					num11 += fishingLevelParam.Exp;
					num10++;
				}
				FishingController.sInstance.AddExpWithUpdateUI(num11);
				UIController.OpenFishingLevelUpDialog(() =>
				{
				});
			}
			GUILayout.EndHorizontal();
			GUILayout.BeginHorizontal();
			GUILayout.Label("Rod All", GUILayout.MaxWidth(num2));
			if (ButtonAndCloseMenu("Break"))
			{
				foreach (KeyValuePair<string, FishingModel.RodInfo> rod in FishingController.sInstance.m_RodList)
				{
					int count = rod.Value.count;
					for (int num12 = 0; num12 < count; num12++)
					{
						FishingController.UseFishingRod(rod.Key);
					}
				}
			}
			if (ButtonAndCloseMenu("Break-1"))
			{
				foreach (KeyValuePair<string, FishingModel.RodInfo> rod2 in FishingController.sInstance.m_RodList)
				{
					int count2 = rod2.Value.count;
					for (int num13 = 0; num13 < count2 - 1; num13++)
					{
						FishingController.UseFishingRod(rod2.Key);
					}
				}
			}
			if (ButtonAndCloseMenu("Repair"))
			{
				FishingRodParam.Param[] array = FishingController.sInstance.fishRodParam.Params;
				foreach (FishingRodParam.Param param in array)
				{
					if (FishingController.sInstance.m_RodList.ContainsKey(param.Name.ToString()))
					{
						FishingController.sInstance.m_RodList[param.Name.ToString()].count = param.MaxCount;
					}
				}
			}
			if (ButtonAndCloseMenu("Buy All"))
			{
				FishingRodParam.Param[] array2 = FishingController.sInstance.fishRodParam.Params;
				foreach (FishingRodParam.Param param2 in array2)
				{
					string text = param2.Name.ToString();
					if (!FishingController.sInstance.m_RodList.ContainsKey(text))
					{
						FishingController.BuyRod(text);
					}
				}
			}
			GUILayout.EndHorizontal();
			GUILayout.BeginHorizontal();
			GUILayout.Label("Bait All", GUILayout.MaxWidth(num2));
			if (ButtonAndCloseMenu("+99"))
			{
				FishingBaitParam.Param[] array3 = FishingController.sInstance.fishBaitParam.Params;
				foreach (FishingBaitParam.Param param3 in array3)
				{
					string text2 = param3.Name.ToString();
					ItemList itemNameByName = GameController.GetItemNameByName(text2);
					PlayerController.AddItemCount(itemNameByName, 99);
				}
			}
			if (ButtonAndCloseMenu("Lost"))
			{
				FishingBaitParam.Param[] array4 = FishingController.sInstance.fishBaitParam.Params;
				foreach (FishingBaitParam.Param param4 in array4)
				{
					string text3 = param4.Name.ToString();
					ItemList itemNameByName2 = GameController.GetItemNameByName(text3);
					PlayerController.AddItemCount(itemNameByName2, PlayerController.GetItemCount(itemNameByName2) * -1);
				}
			}
			if (ButtonAndCloseMenu("Name Plate"))
			{
				if (IsFishNamePlateEnabled)
				{
					IsFishNamePlateEnabled = false;
				}
				else
				{
					IsFishNamePlateEnabled = true;
				}
			}
			GUILayout.EndHorizontal();
			if (EventController.IS_FISHING_CAMPAIGN)
			{
				GUILayout.BeginHorizontal();
				GUILayout.Label("Fish cm", GUILayout.MaxWidth(num2));
				bool flag = false;
				int num18 = 0;
				if (ButtonAndCloseMenu("+999"))
				{
					flag = true;
					num18 = 999;
				}
				if (ButtonAndCloseMenu("+1000"))
				{
					flag = true;
					num18 = 1000;
				}
				if (ButtonAndCloseMenu("+5000"))
				{
					flag = true;
					num18 = 5000;
				}
				if (ButtonAndCloseMenu("+10000"))
				{
					flag = true;
					num18 = 10000;
				}
				if (flag)
				{
					flag = false;
					FishingModel.Event fishingEventModel = FishingController.GetFishingEventModel();
					fishingEventModel.length += num18;
					FishingController.SetFishingEventModel(fishingEventModel);
				}
				GUILayout.EndHorizontal();
			}
			GUILayout.BeginHorizontal();
			GUILayout.Label("FishDictionary", GUILayout.MaxWidth(num2));
			if (ButtonAndCloseMenu("Delete"))
			{
				FishingController.sInstance.m_FishRecordList = new Dictionary<string, FishingModel.FishRecord>();
			}
			if (ButtonAndCloseMenu("Fish Compleate"))
			{
				FishingController.sInstance.m_FishRecordList = new Dictionary<string, FishingModel.FishRecord>();
				List<ItemListParam.InnerClass> itemsByShopType = GameController.GetItemsByShopType(ShopType.FISH);
				foreach (ItemListParam.InnerClass item in itemsByShopType)
				{
					FishingModel.FishRecord fishRecord = new FishingModel.FishRecord();
					fishRecord.size = 10f;
					fishRecord.count = 1;
					fishRecord.isNew = true;
					FishingModel.FishRecord value = fishRecord;
					FishingController.sInstance.m_FishRecordList[item.ObjectName.ToString()] = value;
				}
			}
			if (ButtonAndCloseMenu("Achieve Compleate"))
			{
				FishingController.sInstance.m_FishRecordList = new Dictionary<string, FishingModel.FishRecord>();
				List<ItemListParam.InnerClass> itemsByShopType2 = GameController.GetItemsByShopType(ShopType.FISH);
				foreach (ItemListParam.InnerClass item2 in itemsByShopType2)
				{
					FishingModel.FishRecord fishRecord = new FishingModel.FishRecord();
					fishRecord.size = 10f;
					fishRecord.count = 1;
					fishRecord.achieve1_state = 1;
					fishRecord.achieve2_state = 1;
					fishRecord.achieve3_state = 1;
					fishRecord.isNew = true;
					FishingModel.FishRecord value2 = fishRecord;
					FishingController.sInstance.m_FishRecordList[item2.ObjectName.ToString()] = value2;
				}
			}
			GUILayout.EndHorizontal();
			GUILayout.BeginHorizontal();
			GUILayout.Label("Fishery", GUILayout.MaxWidth(num2));
			if (ButtonAndCloseMenu("BreakBoat") && FisheryManager.sInstance.m_FisheryState == FisheryManager.FisheryState.NONE)
			{
				FisheryController.sInstance.m_BoatList[FisheryController.sInstance.m_UsingBoat.ToString()].count = 0;
				FisheryController.sInstance.GetUsingBoatObject().GetComponent<FisheryBoat>().SetActiveBrokenTexture(true);
			}
			if (ButtonAndCloseMenu("BreakBoat-1"))
			{
				FisheryController.sInstance.m_BoatList[FisheryController.sInstance.m_UsingBoat.ToString()].count = 1;
			}
			GUILayout.EndHorizontal();
			if (EventController.IS_SNOOPY_COIN_CAMPAIGN)
			{
				GUILayout.BeginHorizontal();
				GUILayout.Label("Snoopy C", GUILayout.MaxWidth(num2));
				bool flag2 = false;
				int num19 = 0;
				if (ButtonAndCloseMenu("=0"))
				{
					flag2 = true;
					num19 = 0;
				}
				if (ButtonAndCloseMenu("+99"))
				{
					flag2 = true;
					num19 = 99;
				}
				if (ButtonAndCloseMenu("+100"))
				{
					flag2 = true;
					num19 = 100;
				}
				if (ButtonAndCloseMenu("+99999"))
				{
					flag2 = true;
					num19 = 99999;
				}
				if (flag2)
				{
					flag2 = false;
					int eventId = GameController.GetEventId(ItemList.SNOOPYFOUNTAIN);
					if (num19 == 0)
					{
						EventController.AddEventCurrency(eventId, -EventController.GetEventCurrency(eventId));
					}
					else
					{
						EventController.AddEventCurrency(eventId, num19);
					}
				}
				GUILayout.EndHorizontal();
			}
			if (EventController.IsFlowerPointEventEnable())
			{
				GUILayout.BeginHorizontal();
				GUILayout.Label("Flower P", GUILayout.MaxWidth(num2));
				bool flag3 = false;
				int num20 = 0;
				if (ButtonAndCloseMenu("0"))
				{
					flag3 = true;
					num20 = 0;
				}
				if (ButtonAndCloseMenu("+1"))
				{
					flag3 = true;
					num20 = 1;
				}
				if (ButtonAndCloseMenu("+99"))
				{
					flag3 = true;
					num20 = 99;
				}
				if (ButtonAndCloseMenu("+100"))
				{
					flag3 = true;
					num20 = 100;
				}
				if (ButtonAndCloseMenu("+200"))
				{
					flag3 = true;
					num20 = 200;
				}
				if (ButtonAndCloseMenu("+300"))
				{
					flag3 = true;
					num20 = 300;
				}
				if (ButtonAndCloseMenu("+500"))
				{
					flag3 = true;
					num20 = 500;
				}
				if (ButtonAndCloseMenu("+1000"))
				{
					flag3 = true;
					num20 = 1000;
				}
				if (flag3)
				{
					flag3 = false;
					if (num20 == 0)
					{
						FlowerPointEventController.I.Initialize(EventController.FLOWER_POINT_EVENT.key);
					}
					else
					{
						FlowerPointEventController.I.m_SaveData.point += num20;
						FlowerPointEventController.I.m_SaveData.count++;
						EventCurrencyCounterManager.sInstance.SetEventCurrencyText(FlowerPointEventController.I.m_SaveData.point.ToString());
					}
				}
				GUILayout.EndHorizontal();
			}
			if (EventController.IsExplorerPointEventEnable())
			{
				GUILayout.BeginHorizontal();
				GUILayout.Label("Explorer P", GUILayout.MaxWidth(num2));
				bool flag4 = false;
				int num21 = 0;
				if (ButtonAndCloseMenu("0"))
				{
					flag4 = true;
					num21 = 0;
				}
				if (ButtonAndCloseMenu("+1"))
				{
					flag4 = true;
					num21 = 1;
				}
				if (ButtonAndCloseMenu("+99"))
				{
					flag4 = true;
					num21 = 99;
				}
				if (ButtonAndCloseMenu("+100"))
				{
					flag4 = true;
					num21 = 100;
				}
				if (ButtonAndCloseMenu("+200"))
				{
					flag4 = true;
					num21 = 200;
				}
				if (ButtonAndCloseMenu("+300"))
				{
					flag4 = true;
					num21 = 300;
				}
				if (ButtonAndCloseMenu("+500"))
				{
					flag4 = true;
					num21 = 500;
				}
				if (ButtonAndCloseMenu("+1000"))
				{
					flag4 = true;
					num21 = 1000;
				}
				if (flag4)
				{
					flag4 = false;
					if (num21 == 0)
					{
						ExplorerPointEventController.I.Initialize(EventController.EXPLORER_POINT_EVENT.key);
					}
					else
					{
						ExplorerPointEventController.I.m_SaveData.point += num21;
						ExplorerPointEventController.I.m_SaveData.count++;
						EventCurrencyCounterManager.sInstance.SetEventCurrencyText(ExplorerPointEventController.I.m_SaveData.point.ToString());
					}
				}
				GUILayout.EndHorizontal();
			}
			if (EventController.IsFunassyiPearEventEnable())
			{
				GUILayout.BeginHorizontal();
				GUILayout.Label("Funashi C", GUILayout.MaxWidth(num2));
				bool flag5 = false;
				int num22 = 0;
				if (ButtonAndCloseMenu("=0"))
				{
					flag5 = true;
					num22 = 0;
				}
				if (ButtonAndCloseMenu("+99"))
				{
					flag5 = true;
					num22 = 99;
				}
				if (ButtonAndCloseMenu("+100"))
				{
					flag5 = true;
					num22 = 100;
				}
				if (ButtonAndCloseMenu("+99999"))
				{
					flag5 = true;
					num22 = 99999;
				}
				if (flag5)
				{
					flag5 = false;
					int eventId2 = GameController.GetEventId(ItemList.PEARFUNASSYI);
					if (num22 == 0)
					{
						PlayerController.AddItemCount(ItemList.PEARFUNASSYI, -PlayerController.GetItemCount(ItemList.PEARFUNASSYI));
					}
					else
					{
						PlayerController.AddItemCount(ItemList.PEARFUNASSYI, num22);
						PlayerController.AddItemCount(ItemList.PEARFUNASSYITOTAL, num22);
					}
					EventCurrencyCounterManager.sInstance.SetEventCurrencyText(PlayerController.GetItemCount(ItemList.PEARFUNASSYI).ToString());
				}
				GUILayout.EndHorizontal();
			}
			if (EventController.IsPKidsCoinTradeEnable())
			{
				GUILayout.BeginHorizontal();
				GUILayout.Label("PKids C", GUILayout.MaxWidth(num2));
				bool flag6 = false;
				int num23 = 0;
				if (ButtonAndCloseMenu("=0"))
				{
					flag6 = true;
					num23 = 0;
				}
				if (ButtonAndCloseMenu("+99"))
				{
					flag6 = true;
					num23 = 99;
				}
				if (ButtonAndCloseMenu("+100"))
				{
					flag6 = true;
					num23 = 100;
				}
				if (ButtonAndCloseMenu("+99999"))
				{
					flag6 = true;
					num23 = 99999;
				}
				if (flag6)
				{
					flag6 = false;
					int eventId3 = GameController.GetEventId(ItemList.PKIDSCOIN);
					if (num23 == 0)
					{
						PlayerController.AddItemCount(ItemList.PKIDSCOIN, -PlayerController.GetItemCount(ItemList.PKIDSCOIN));
					}
					else
					{
						PlayerController.AddItemCount(ItemList.PKIDSCOIN, num23);
						PlayerController.AddItemCount(ItemList.PKIDSCOINTOTAL, num23);
					}
					EventCurrencyCounterManager.sInstance.SetEventCurrencyText(PlayerController.GetItemCount(ItemList.PKIDSCOIN).ToString());
				}
				GUILayout.EndHorizontal();
			}
			GUILayout.BeginHorizontal();
			GUILayout.Label("Summon Order", GUILayout.MaxWidth(num2));
			orderID = GUILayout.TextField(orderID);
			if (ButtonAndCloseMenu("Summon"))
			{
				ShopLineManager.sInstance.SetVisitor(int.Parse(orderID));
			}
			GUILayout.EndHorizontal();
			GUILayout.BeginVertical();
			GUILayout.BeginHorizontal();
			GUILayout.Label("Cat", GUILayout.MaxWidth(num2));
			int num24 = 0;
			if (m_CachedPlayerLevel != PlayerController.GetLevel())
			{
				m_CachedPlayerLevel = PlayerController.GetLevel();
				m_CachedBuyableNyankoCount = UIController.GetDialog<ShopDialog>("DialogSHOP").GetBuyableNyankoCount();
			}
			if (ButtonAndCloseMenu("+1"))
			{
				num24 = 1;
			}
			if (ButtonAndCloseMenu("+10"))
			{
				num24 = 10;
			}
			if (ButtonAndCloseMenu("+50"))
			{
				num24 = 50;
			}
			if (ButtonAndCloseMenu("MAX"))
			{
				num24 = m_CachedBuyableNyankoCount - PlayerController.GetAllCatCount();
			}
			Vector3 localPosition = CharacterStateBase.NormalizePosition(GameCamera.Position);
			for (int num25 = 0; num25 < num24; num25++)
			{
				Character character = CatController.PurchaseNewCat();
				character.transform.localPosition = localPosition;
			}
			if (PlayerController.GetWarkingCatCount() == 0 && ButtonAndCloseMenu("Remove"))
			{
				CatController.DebugRemoveNeetCat();
			}
			GUILayout.EndHorizontal();
			GUILayout.BeginHorizontal();
			GUILayout.Label("Cat Jump To Center");
			int num26 = 0;
			if (ButtonAndCloseMenu("x1"))
			{
				num26 = 1;
			}
			if (ButtonAndCloseMenu("x5"))
			{
				num26 = 5;
			}
			if (ButtonAndCloseMenu("xAllFreeCat"))
			{
				num26 = -1;
			}
			if (num26 != 0)
			{
				CatController.JumpFreeCat(num26, GameCamera.Position);
			}
			GUILayout.EndHorizontal();
			GUILayout.EndVertical();
			GUILayout.BeginVertical();
			GUILayout.BeginHorizontal();
			GUILayout.Label("Other");
			if (ButtonAndCloseMenu("Deco +100"))
			{
				ItemList itemList = ItemList.SUNFLOWERSHOWER;
				string prefabName = ItemList.SUNFLOWERSHOWER.ToString();
				GameObject itemPrefab = GameController.sInstance.GetItemPrefab(prefabName);
				for (int num27 = 0; num27 < 100; num27++)
				{
					GameObject gameObject2 = UnityEngine.Object.Instantiate(itemPrefab);
					gameObject2.transform.name = gameObject2.transform.name.Replace("(Clone)", string.Empty);
					int num28 = MapController.GetEmptyMapId().FirstOrDefault();
					if (num28 == 0)
					{
						break;
					}
					int num29 = num28;
					gameObject2.transform.parent = GameObject.Find("Game").transform;
					ObjectManager component = gameObject2.GetComponent<ObjectManager>();
					if (component != null)
					{
						component.m_MapId = num29;
						component.m_Item = itemList;
						component.m_ObjectType = (int)itemList;
						component.m_OldMapId = -1;
						component.SetOnMap(num29);
						MapController.SetEmptyMapId();
					}
				}
			}
			if (ButtonAndCloseMenu("Field + 100"))
			{
				ItemList itemList2 = ItemList.FIELD;
				string prefabName2 = ItemList.FIELD.ToString();
				GameObject itemPrefab2 = GameController.sInstance.GetItemPrefab(prefabName2);
				for (int num30 = 0; num30 < 100; num30++)
				{
					GameObject gameObject3 = UnityEngine.Object.Instantiate(itemPrefab2);
					gameObject3.transform.name = gameObject3.transform.name.Replace("(Clone)", string.Empty);
					int num31 = MapController.GetEmptyMapId().FirstOrDefault();
					if (num31 == 0)
					{
						break;
					}
					int num32 = num31;
					gameObject3.transform.parent = GameObject.Find("Game").transform;
					ObjectManager component2 = gameObject3.GetComponent<ObjectManager>();
					if (component2 != null)
					{
						component2.m_MapId = num32;
						component2.m_Item = itemList2;
						component2.m_ObjectType = (int)itemList2;
						component2.m_OldMapId = -1;
						component2.SetOnMap(num32);
						MapController.SetEmptyMapId();
					}
				}
			}
			if (ButtonAndCloseMenu("All Extend"))
			{
				ExtendFieldManager component3 = GameObject.Find("BackGround").transform.Find("BrokenBridgeBase").GetComponent<ExtendFieldManager>();
				if (component3.gameObject.activeInHierarchy)
				{
					component3.StartExtend();
					component3.SkipTime();
				}
				ExtendFieldManager component4 = GameObject.Find("BackGround").transform.Find("BrokenStaircaseBase").GetComponent<ExtendFieldManager>();
				if (component4.gameObject.activeInHierarchy)
				{
					component4.StartExtend();
					component4.SkipTime();
				}
				for (int num33 = 0; num33 < 6; num33++)
				{
					string text4 = "Kanban_" + num33;
					ExtendFieldManager component5 = GameObject.Find("Game").transform.Find("BushBox/" + text4).GetComponent<ExtendFieldManager>();
					while (component5.gameObject.activeInHierarchy)
					{
						component5.StartExtend();
						component5.SkipTime();
					}
				}
				BrokenFishingObject component6 = GameObject.Find("Game").transform.Find("FishingPointLocater/BrokenFishingPoint").GetComponent<BrokenFishingObject>();
				ExtendBuildingObject component7 = component6.GetComponent<ExtendBuildingObject>();
				component7.StartExtend();
				component7.SkipTime();
			}
			if (ButtonAndCloseMenu("Tree Rock"))
			{
				Transform transform = GameObject.Find("Game").transform.Find("TreeBox");
				foreach (Transform item3 in transform)
				{
					ObstacleTreeManager component8 = item3.GetComponent<ObstacleTreeManager>();
					component8.DestroyReserve();
					component8.SetChopAction();
					component8.SetFallsDownAction(true);
				}
				Transform transform3 = GameObject.Find("Game").transform.Find("RockBox");
				foreach (Transform item4 in transform3)
				{
					RockManager component9 = item4.GetComponent<RockManager>();
					component9.DestroyReserve();
					component9.CreateParticle();
					component9.DestroyStart();
				}
			}
			if (ButtonAndCloseMenu("All Cat ByeBye!"))
			{
				ShopLineManager.sInstance.ByeByeAllCat();
				GameController.sInstance.m_DeltaTime += 6000000000L;
			}
			GUILayout.EndHorizontal();
			GUILayout.EndVertical();
			GUILayout.BeginHorizontal();
			GUILayout.Label("Friend Island");
			followUID = GUILayout.TextField(followUID);
			if (GUILayout.Button("Follow"))
			{
				int num34 = int.Parse(followUID);
			}
			if (GUILayout.Button("be Followed"))
			{
				int targetUserId = int.Parse(followUID);
				WebRequest.sInstance.FriendForceFollow(targetUserId, (FriendFollowModel model) =>
				{
					Debug.Log("Force Follow Success");
				}, (FriendFollowModel model) =>
				{
					Debug.Log("Force Follow Error");
				});
			}
			GUILayout.EndHorizontal();
			GUILayout.BeginHorizontal();
			GUILayout.Label("Item");
			m_ItemScrollViewVector = GUILayout.BeginScrollView(m_ItemScrollViewVector, GUILayout.Width(200f), GUILayout.Height(150f));
			m_ItemSelected = GUILayout.SelectionGrid(m_ItemSelected, m_ItemTexts, 1);
			GUILayout.EndScrollView();
			GUILayout.BeginVertical();
			countString = GUILayout.TextField(countString);
			if (GUILayout.Button("+5"))
			{
				ItemList itemList3 = (ItemList)(int)Enum.Parse(typeof(ItemList), m_ItemTexts[m_ItemSelected]);
				PlayerController.AddItemCount(itemList3, 5);
				if (GameController.sInstance.m_ItemList.Param[(int)itemList3].ShopType == ShopType.DECORATION || GameController.sInstance.m_ItemList.Param[(int)itemList3].ShopType == ShopType.NONSEASON || GameController.sInstance.m_ItemList.Param[(int)itemList3].ShopType == ShopType.SEASON)
				{
					PlayerController.AddBoxItemList(itemList3, 5);
				}
			}
			if (GUILayout.Button("+10"))
			{
				ItemList itemList4 = (ItemList)(int)Enum.Parse(typeof(ItemList), m_ItemTexts[m_ItemSelected]);
				PlayerController.AddItemCount(itemList4, 10);
				if (GameController.sInstance.m_ItemList.Param[(int)itemList4].ShopType == ShopType.DECORATION || GameController.sInstance.m_ItemList.Param[(int)itemList4].ShopType == ShopType.NONSEASON || GameController.sInstance.m_ItemList.Param[(int)itemList4].ShopType == ShopType.SEASON)
				{
					PlayerController.AddBoxItemList(itemList4, 10);
				}
			}
			GUILayout.EndVertical();
			GUILayout.BeginVertical();
			if (GUILayout.Button("ADD"))
			{
				int addItemCount = int.Parse(countString);
				ItemList itemList5 = (ItemList)(int)Enum.Parse(typeof(ItemList), m_ItemTexts[m_ItemSelected]);
				PlayerController.AddItemCount(itemList5, addItemCount);
				if (GameController.sInstance.m_ItemList.Param[(int)itemList5].ShopType == ShopType.DECORATION || GameController.sInstance.m_ItemList.Param[(int)itemList5].ShopType == ShopType.NONSEASON || GameController.sInstance.m_ItemList.Param[(int)itemList5].ShopType == ShopType.SEASON)
				{
					PlayerController.AddBoxItemList(itemList5);
				}
			}
			if (ButtonAndCloseMenu("All Item +99"))
			{
				foreach (int value5 in Enum.GetValues(typeof(ItemList)))
				{
					if (value5 != -1)
					{
						if (GameController.sInstance.m_ItemList.Param[value5].ShopType == ShopType.READYDECORATION)
						{
							GameController.sInstance.m_ItemList.Param[value5].ShopType = ShopType.NONSEASON;
						}
						PlayerController.AddItemCount((ItemList)value5, 99);
						if (GameController.sInstance.m_ItemList.Param[value5].ShopType == ShopType.DECORATION || GameController.sInstance.m_ItemList.Param[value5].ShopType == ShopType.SEASON || GameController.sInstance.m_ItemList.Param[value5].ShopType == ShopType.NONSEASON)
						{
							PlayerController.AddBoxItemList((ItemList)value5, 99);
						}
					}
				}
			}
			if (ButtonAndCloseMenu("All Item Delete"))
			{
				foreach (int value6 in Enum.GetValues(typeof(ItemList)))
				{
					if (value6 != -1)
					{
						int itemCount = PlayerController.GetItemCount((ItemList)value6);
						PlayerController.AddItemCount((ItemList)value6, -itemCount);
						if (GameController.sInstance.m_ItemList.Param[value6].ShopType == ShopType.DECORATION || GameController.sInstance.m_ItemList.Param[value6].ShopType == ShopType.SEASON || GameController.sInstance.m_ItemList.Param[value6].ShopType == ShopType.NONSEASON)
						{
							PlayerController.GetBox().Remove((ItemList)value6);
						}
					}
				}
			}
			if (ButtonAndCloseMenu("TOOL 999"))
			{
				PlayerController.AddItemCount(ItemList.PICKAX, 999);
				PlayerController.AddItemCount(ItemList.AX, 999);
				PlayerController.AddItemCount(ItemList.FLORISTSEEDSPRINGNORMAL, 99);
				PlayerController.AddItemCount(ItemList.FLORISTSEEDSPRINGGOOD, 99);
				PlayerController.AddItemCount(ItemList.FLORISTSEEDSPRINGBEST, 99);
				PlayerController.AddItemCount(ItemList.EXPLORERSCOOP, 999);
				PlayerController.AddItemCount(ItemList.EXPLORERSCOOPGOOD, 999);
				PlayerController.AddItemCount(ItemList.EXPLORERSCOOPBEST, 999);
			}
			GUILayout.EndVertical();
			GUILayout.EndHorizontal();
			GUILayout.BeginHorizontal();
			GUILayout.Label(string.Empty);
			m_AccessoryScrollViewVector = GUILayout.BeginScrollView(m_AccessoryScrollViewVector, GUILayout.Width(200f), GUILayout.Height(150f));
			m_AccessorySelected = GUILayout.SelectionGrid(m_AccessorySelected, m_AllAccessoryTexts, 1);
			GUILayout.EndScrollView();
			GUILayout.BeginVertical();
			if (ButtonAndCloseMenu("Set"))
			{
				GameObject accessoryResource = AccessoryResourceHolder.I.GetAccessoryResource(m_AllAccessoryTexts[m_AccessorySelected]);
				WearAccessoryInfo component10 = accessoryResource.GetComponent<WearAccessoryInfo>();
				foreach (Character item5 in CatController.GetAllCat())
				{
					item5.m_AccessoryManager.UnSetSamePart(component10);
					item5.m_AccessoryManager.SetWearAccessory(m_AllAccessoryTexts[m_AccessorySelected]);
				}
			}
			if (ButtonAndCloseMenu("Unset"))
			{
				foreach (Character item6 in CatController.GetAllCat())
				{
					item6.m_AccessoryManager.UnSetAccessoryAll();
				}
			}
			if (ButtonAndCloseMenu("Random"))
			{
				foreach (Character item7 in CatController.GetAllCat())
				{
					item7.m_AccessoryManager.UnSetAccessoryAll();
					item7.m_AccessoryManager.SetWearAccessory(m_HeadAccessoryTexts[UnityEngine.Random.Range(0, m_HeadAccessoryTexts.Count() - 1)]);
					item7.m_AccessoryManager.SetWearAccessory(m_BodyAccessoryTexts[UnityEngine.Random.Range(0, m_BodyAccessoryTexts.Count() - 1)]);
				}
			}
			if (ButtonAndCloseMenu("Get"))
			{
				ItemListParam.InnerClass[] param5 = GameController.sInstance.m_ItemList.Param;
				foreach (ItemListParam.InnerClass innerClass in param5)
				{
					if ((innerClass.ShopType == ShopType.ACCESSORIES_BUYABLE || innerClass.ShopType == ShopType.ACCESSORIES_NONBUYABLE) && PlayerController.GetItemCount(innerClass.ObjectName) == 0)
					{
						PlayerController.AddItemCount(innerClass.ObjectName, 1);
					}
				}
			}
			if (ButtonAndCloseMenu("Remove"))
			{
				ItemListParam.InnerClass[] param6 = GameController.sInstance.m_ItemList.Param;
				foreach (ItemListParam.InnerClass innerClass2 in param6)
				{
					if ((innerClass2.ShopType == ShopType.ACCESSORIES_BUYABLE || innerClass2.ShopType == ShopType.ACCESSORIES_NONBUYABLE) && 0 < PlayerController.GetItemCount(innerClass2.ObjectName))
					{
						int itemCount2 = PlayerController.GetItemCount(innerClass2.ObjectName);
						PlayerController.AddItemCount(innerClass2.ObjectName, itemCount2 * -1);
					}
				}
			}
			GUILayout.EndVertical();
			GUILayout.EndHorizontal();
			GUILayout.BeginHorizontal();
			GUILayout.Label("MapPoint", GUILayout.MaxWidth(num2));
			MapGridController[] mapGrid = MapController.m_MapGrid;
			if (ButtonAndCloseMenu("Start"))
			{
				foreach (KeyValuePair<int, int> item8 in MapDefaultTypes.m_FirstGround)
				{
					int objectId = UnityEngine.Random.Range(-2147483647, int.MaxValue);
					mapGrid[item8.Key].m_ObjectType = 442;
					mapGrid[item8.Key].m_ObjectId = objectId;
				}
				foreach (KeyValuePair<int, int> item9 in MapDefaultTypes.m_SecondGround)
				{
					int objectId2 = UnityEngine.Random.Range(-2147483647, int.MaxValue);
					mapGrid[item9.Key].m_ObjectType = 1133;
					mapGrid[item9.Key].m_ObjectId = objectId2;
				}
				foreach (KeyValuePair<int, int> item10 in MapDefaultTypes.m_ThirdGround)
				{
					int objectId3 = UnityEngine.Random.Range(-2147483647, int.MaxValue);
					mapGrid[item10.Key].m_ObjectType = 1173;
					mapGrid[item10.Key].m_ObjectId = objectId3;
				}
			}
			GUILayout.EndHorizontal();
			int num37 = (int)Time.time;
			int num38 = num37 / 3600;
			int num39 = (num37 - num38 * 3600) / 60;
			int num40 = num37 - num38 * 3600 - num39 * 60;
			GUILayout.BeginHorizontal();
			GUILayout.Label("Time");
			GUILayout.Label(num38 + "h  " + num39 + "m  " + num40 + "s");
			GUILayout.EndHorizontal();
			GUILayout.BeginHorizontal();
			GUILayout.Label("Web");
			if (GUILayout.Button("My"))
			{
				WebRequest.sInstance.GetUserData(null, null);
			}
			if (GUILayout.Button("Age"))
			{
				WebRequest.sInstance.GetUserAge((UserAgeMyModel UserAgeMyModel) =>
				{
					Debug.Log("success");
				}, () =>
				{
					Debug.Log("failed");
				});
			}
			if (GUILayout.Button("SetAge"))
			{
				WebRequest.sInstance.UpdateUserAge(1990, 1, (UserAgeUpdateBirthdayModel UserAgeUpdateBirthdayModel) =>
				{
					Debug.Log("success");
				}, () =>
				{
					Debug.Log("failed");
				});
			}
			if (GUILayout.Button("WebView"))
			{
				UIController.OpenWebView("/help/terms");
			}
			GUILayout.EndHorizontal();
			GUILayout.BeginHorizontal();
			GUILayout.Label("Web2");
			if (GUILayout.Button("ErrorCookie"))
			{
				WebRequest.sInstance.ErrorCookie();
			}
			if (GUILayout.Button("Advanced"))
			{
				WebRequest.sInstance.GetAdvancedStatus(null);
			}
			if (GUILayout.Button("SetIslandDeco"))
			{
				WebRequest.sInstance.SetIslandDeco(1, "1000", 0);
			}
			if (GUILayout.Button("IslandName"))
			{
				WebRequest.sInstance.ChangeIslandName("test:" + UnityEngine.Random.Range(0, 1000));
			}
			if (GUILayout.Button("getisland"))
			{
				WebRequest.sInstance.GetFriendIslandData(150, (FriendIslandFromUserIdModel result) =>
				{
				}, () =>
				{
				});
			}
			GUILayout.EndHorizontal();
			GUILayout.BeginHorizontal();
			GUILayout.Label("UserId:" + PlayerController.GetUserId());
			GUILayout.EndHorizontal();
			GUILayout.BeginHorizontal();
			GUILayout.Label("Cookie:" + CookieManager.GetCookie().ToString());
			GUILayout.EndHorizontal();
			GUILayout.BeginHorizontal();
			GUILayout.Label("SendLINEMessage");
			if (GUILayout.Button("LINE"))
			{
				Encryption.EncryptionCheck("takeshikobayashi");
				Debug.Log(LINEMatching.GetInvitationUrl("123456789"));
				Native.PostLine(LINEMatching.GetInvitationUrl("123456789") + "------http://s.colo.pl/r/h/e/");
			}
			if (GUILayout.Button("BootInLine"))
			{
				int num41 = UnityEngine.Random.Range(1, PlayerController.GetUserId());
				Debug.Log("random_int:" + num41);
				Encryption.EncryptionCheck(num41.ToString());
				string value3 = Encryption.EncryptRJ256("467710");
				PlayerPrefs.SetString("lt", value3);
			}
			if (GUILayout.Button("BootInLineMyIsland"))
			{
				string value4 = Encryption.EncryptRJ256(PlayerController.GetUserId().ToString());
				PlayerPrefs.SetString("lt", value4);
			}
			GUILayout.EndHorizontal();
			GUILayout.BeginHorizontal();
			GUILayout.Label("URLCheck");
			URL = GUILayout.TextField(URL);
			if (GUILayout.Button("Check"))
			{
				Debug.Log("URL:" + URL);
				string text5 = Encryption.DecryptRJ256(URL);
				Debug.Log("UserId:" + text5);
			}
			if (GUILayout.Button("Boot"))
			{
				Debug.Log("URL:" + URL);
				PlayerPrefs.SetString("lt", URL);
			}
			GUILayout.EndHorizontal();
			GUILayout.BeginHorizontal();
			GUILayout.Label("ShowLoginBonus", GUILayout.MaxWidth(num2));
			if (ButtonAndCloseMenu("ShowLoginBonus"))
			{
				WebRequest.sInstance.StartLoginBonus("1", false);
			}
			GUILayout.EndHorizontal();
			GUILayout.BeginHorizontal();
			GUILayout.Label("ScreenShotButton", GUILayout.Width(num2));
			if (enableScreenShotButton)
			{
				if (GUILayout.Button("  OFF  "))
				{
					enableScreenShotButton ^= true;
				}
			}
			else if (GUILayout.Button("   ON  "))
			{
				enableScreenShotButton ^= true;
			}
			GUILayout.EndHorizontal();
			GUILayout.BeginHorizontal();
			GUILayout.Label("Move Island");
			friendUID = GUILayout.TextField(friendUID);
			if (GUILayout.Button("Move"))
			{
				FriendListDetailModel friendListDetailModel = new FriendListDetailModel();
				friendListDetailModel.userId = int.Parse(friendUID);
				friendListDetailModel.name = "Sample";
				friendListDetailModel.likeCount = 0;
				friendListDetailModel.lv = 100;
				friendListDetailModel.shopLv = 5;
				friendListDetailModel.extendFieldLv = 6;
				friendListDetailModel.address = string.Empty;
				FriendIslandController.MoveIsland(friendUID, friendListDetailModel);
			}
			GUILayout.EndHorizontal();
			GUILayout.EndScrollView();
			GUILayout.EndArea();
			return;
		}
		if (GUI.Button(rect, "DebugMenu"))
		{
			openDebugMenu = true;
			InputEnabled++;
			SetItemList();
			SetAccessoryList();
		}
		Rect position4 = rect;
		position4.x += position4.width;
		position4.width = 50f;
		if (GUI.Button(position4, "Skip"))
		{
			if (skipTime <= 0f)
			{
				skipTime = 30f;
				beforeTimeScale = Time.timeScale;
				Time.timeScale = 100f;
			}
			else
			{
				skipTime += 30f;
			}
		}
	}

	private void SetItemList()
	{
		ItemListParam itemList = GameController.sInstance.m_ItemList;
		m_ItemTexts = new string[itemList.Param.Length];
		for (int i = 0; i < itemList.Param.Length; i++)
		{
			m_ItemTexts[i] = itemList.Param[i].ObjectName.ToString();
		}
		Array.Sort(m_ItemTexts);
	}

	private void SetAccessoryList()
	{
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		List<string> list3 = new List<string>();
		foreach (WearAccessoryInfo item in EL_Singleton<AccessoryManager>.GetInstance().m_PartPrefabs.Head)
		{
			list.Add(item.gameObject.name.ToString());
			list2.Add(item.gameObject.name.ToString());
		}
		foreach (WearAccessoryInfo item2 in EL_Singleton<AccessoryManager>.GetInstance().m_PartPrefabs.Eye)
		{
			list.Add(item2.gameObject.name.ToString());
		}
		foreach (WearAccessoryInfo item3 in EL_Singleton<AccessoryManager>.GetInstance().m_PartPrefabs.Mouth)
		{
			list.Add(item3.gameObject.name.ToString());
		}
		foreach (WearAccessoryInfo item4 in EL_Singleton<AccessoryManager>.GetInstance().m_PartPrefabs.BodyUp)
		{
			list.Add(item4.gameObject.name.ToString());
			list3.Add(item4.gameObject.name.ToString());
		}
		foreach (WearAccessoryInfo item5 in EL_Singleton<AccessoryManager>.GetInstance().m_PartPrefabs.BodyDown)
		{
			list.Add(item5.gameObject.name.ToString());
			list3.Add(item5.gameObject.name.ToString());
		}
		m_AllAccessoryTexts = list.ToArray();
		m_HeadAccessoryTexts = list2.ToArray();
		m_BodyAccessoryTexts = list3.ToArray();
		Array.Sort(m_AllAccessoryTexts);
	}

	private void ChangeFishingLevel(int toLevel)
	{
		for (int i = FishingController.GetLevel(); i < toLevel; i++)
		{
			NextFishingLevel();
		}
		UIController.OpenFishingLevelUpDialog(() =>
		{
		});
	}

	private void NextFishingLevel()
	{
		int exp = FishingController.GetFishingLevelParam(FishingController.GetLevel()).Exp;
		int exp2 = FishingController.GetExp();
		FishingController.sInstance.AddExpWithUpdateUI(exp - exp2);
	}
}
