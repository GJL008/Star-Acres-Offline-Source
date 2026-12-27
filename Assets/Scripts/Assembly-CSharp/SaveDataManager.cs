using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Nyanko;
using UnityEngine;

public class SaveDataManager : MonoBehaviour
{
	private const string PATH = "savedata.txt";

	public const string SAVE_DATA_KEY = "savedata";

	public const string BACKUP_SAVE_DATA_KEY = "savedata_backup";

	public static bool LoadFinishFlag;

	public static bool GetLoadFinishFlag()
	{
		return LoadFinishFlag;
	}

	public static void SetDirty()
	{
		string current = GetSaveData();
		string backup = PlayerPrefs.GetString(BACKUP_SAVE_DATA_KEY, "");
		if (string.IsNullOrEmpty(backup) || backup == current || !ValidLocalData(backup)) return;
		if (!string.IsNullOrEmpty(current)) PlayerPrefs.SetString("savedata_recovery", current);
		PlayerPrefs.SetString(SAVE_DATA_KEY, backup);
		PlayerPrefs.Save();
	}

	public static void Backup(string jsonData, Action<bool> onFinished = null, bool nonseed = false)
	{
		bool ok = !FriendIslandController.In() && ValidLocalData(jsonData);
		if (ok)
		{
			PlayerPrefs.SetString(BACKUP_SAVE_DATA_KEY, jsonData);
			PlayerPrefs.Save();
		}
		onFinished?.Invoke(ok);
	}

	private static bool ValidLocalData(string data)
	{
		if (string.IsNullOrEmpty(data)) return false;
		try
		{
			SaveDataModel save = Nyanko.JSONSerializer.Deserialize<SaveDataModel>(data);
			return save != null && save.version > 0 && save.user != null && save.map != null
				&& save.nyanko != null && save.nyanko.options != null && save.nyanko.workInfoTable != null;
		}
		catch (Exception) { return false; }
	}

	public static string GetSaveData()
	{
		return PlayerPrefs.GetString("savedata");
	}

	private void Start()
	{
	}

	public static void write(SaveDataModel data)
	{
		string value = Nyanko.JSONSerializer.Serialize(data);
		PlayerPrefs.SetString("savedata", value);
	}

	internal static void ReportProgress(string op, SaveDataModel data)
    {
        if (data == null || data.user == null || data.tutorial == null || data.tutorial.progress == null) return;
        TutorialModel.Progress progress;
        string stage = data.tutorial.progress.TryGetValue("TutorialListA.param", out progress) && progress != null ? progress.name + "/" + progress.subState : "intro";
        var items = data.user.itemcount;
        int n = data.field != null && data.field.map_id != null ? data.field.map_id.Count : 0;
        UnityEngine.Debug.Log("Offline " + op + " stage=" + stage + " lv=" + data.user.lv + " coins=" + data.user.money
            + " rubies=" + data.user.rubies + " bread=" + (items != null && items.Length > (int)ItemList.BREAD ? items[(int)ItemList.BREAD] : 0)
            + " xp=" + data.user.exp + " grain=" + (items != null && items.Length > 0 ? items[0] : 0)
            + " eggs=" + (items != null && items.Length > (int)ItemList.EGG ? items[(int)ItemList.EGG] : 0) + " fields=" + n);
    }

    public static SaveDataModel read()
	{
		string json = PlayerPrefs.GetString("savedata", string.Empty);
		return Nyanko.JSONSerializer.Deserialize<SaveDataModel>(json);
	}

	public static void DebugMethod()
	{
		SaveDataModel saveDataModel = new SaveDataModel();
		UserModel userModel = new UserModel();
		MapModel map = new MapModel();
		OrderShopModel ordershop = new OrderShopModel();
		AkindoShopModel akindoshop = new AkindoShopModel();
		userModel.id = 1;
		userModel.lv = 1;
		userModel.money = 100;
		userModel.name = "TEST";
		saveDataModel.user = userModel;
		saveDataModel.map = map;
		saveDataModel.ordershop = ordershop;
		saveDataModel.akindoshop = akindoshop;
		saveDataModel.version = Property.SAVE_DATA_VERSION;
		write(saveDataModel);
		SaveDataModel saveDataModel2 = read();
		Debug.Log("USERID : " + saveDataModel2.user.id);
		Debug.Log("USERLV : " + saveDataModel2.user.lv);
		Debug.Log("USERNAME : " + saveDataModel2.user.name);
		Debug.Log("USERMONEY : " + saveDataModel2.user.money);
	}

	public static MapGridsSaveData CreateGridSaveData()
	{
		MapGridsSaveData mapGridsSaveData = new MapGridsSaveData();
		for (int i = 0; i < MapController.m_MapGrid.Length; i++)
		{
			MapGridController mapGridController = MapController.m_MapGrid[i];
			int objectType = mapGridController.m_ObjectType;
			int mapId = mapGridController.m_MapId;
			bool isExtended = mapGridController.m_IsExtended;
			if (objectType != -1 && objectType != -1004 && (objectType >= 0 || MAP_ID.IsKeepOut(objectType)))
			{
				mapGridsSaveData.mapIdAndExtended.Add((!isExtended) ? (-mapId) : mapId);
				mapGridsSaveData.type.Add(objectType);
			}
		}
		for (int j = 0; j < MapController.m_MapGrid.Length; j++)
		{
			MapGridController mapGridController2 = MapController.m_MapGrid[j];
			int tileType = mapGridController2.m_TileType;
			int mapId2 = mapGridController2.m_MapId;
			bool isExtended2 = mapGridController2.m_IsExtended;
			if (tileType != -1)
			{
				mapGridsSaveData.tilemapIdAndExtended.Add((!isExtended2) ? (-mapId2) : mapId2);
				mapGridsSaveData.tiletype.Add(tileType);
			}
		}
		return mapGridsSaveData;
	}

	public static SaveDataModel CreateSaveDataModel()
	{
		ItemListParam itemList = GameController.sInstance.m_ItemList;
		SaveDataModel saveDataModel = new SaveDataModel();
		UserModel userModel = new UserModel();
		MapModel mapModel = new MapModel();
		OrderShopModel orderShopModel = new OrderShopModel();
		AkindoShopModel akindoShopModel = new AkindoShopModel();
		FieldModel fieldModel = new FieldModel();
		FlowerBedModel flowerBedModel = new FlowerBedModel();
		AnimalModel animalModel = new AnimalModel();
		AnimalShedModel animalShedModel = new AnimalShedModel();
		AmuseBuildingModel amuseBuildingModel = new AmuseBuildingModel();
		FacilityModel facilityModel = new FacilityModel();
		TreeModel treeModel = new TreeModel();
		ObjectModel objectModel = new ObjectModel();
		RockStarModel rockStarModel = new RockStarModel();
		PresentModel presentModel = new PresentModel();
		NewsModel newsModel = new NewsModel();
		FishingModel fishingModel = new FishingModel();
		EventCurrencyModel eventCurrencyModel = new EventCurrencyModel();
		FlowerPointEventSaveModel flowerPointEventSaveModel = new FlowerPointEventSaveModel();
		ExplorerModel explorerModel = new ExplorerModel();
		FisheryModel fisheryModel = new FisheryModel();
		userModel.id = PlayerController.GetUserId();
		userModel.lv = PlayerController.GetLevel();
		userModel.rubies = PlayerController.GetRuby();
		userModel.money = PlayerController.GetMoney();
		userModel.all_use_money = PlayerController.GetAllUseMoney();
		userModel.all_get_money = PlayerController.GetAllGetMoney();
		userModel.money = PlayerController.GetMoney();
		userModel.name = string.Empty;
		userModel.exp = PlayerController.GetExperience();
		userModel.next_exp = PlayerController.GetNextLevelExperience();
		userModel.all_cat = PlayerController.GetAllCatCount();
		for (int i = 0; i < userModel.itemcount.Length; i++)
		{
			if (0 <= i && i < itemList.Param.Length)
			{
				userModel.itemcount[i] = PlayerController.GetItemCount(itemList.Param[i].ObjectName);
			}
		}
		userModel.delta_time = GameController.sInstance.m_DeltaTime.ToString();
		userModel.starrock_create_time = GameController.GetStarRockTime().ToString();
		mapModel.grid = new MapGridController[0];
		mapModel.grid2 = CreateGridSaveData();
		objectModel.object_turn = new List<int>();
		foreach (ObjectManager item in ObjectManager.m_AllObject)
		{
			if (item != null)
			{
				DecoPartTile component = item.GetComponent<DecoPartTile>();
				if (item.TurnFlag && component == null)
				{
					objectModel.object_turn.Add(item.m_MapId);
				}
				else if (item.TurnFlag && component != null)
				{
					objectModel.tile_turn.Add(item.m_MapId);
				}
			}
		}
		if (GameController.sInstance != null)
		{
			foreach (int lateObjectMapID in GameController.sInstance.GetLateObjectMapIDs())
			{
				if (PlayerController.GetTurnObjectMapId().Contains(lateObjectMapID) && !objectModel.object_turn.Contains(lateObjectMapID))
				{
					objectModel.object_turn.Add(lateObjectMapID);
				}
				if (PlayerController.GetTurnTileMapId().Contains(lateObjectMapID) && !objectModel.tile_turn.Contains(lateObjectMapID))
				{
					objectModel.tile_turn.Add(lateObjectMapID);
				}
			}
		}
		mapModel.extend_area = ExtendFieldManager.m_ExtendedFieldIds;
		for (int j = 0; j < MapController.sInstance.m_KanbanList.Length; j++)
		{
			mapModel.extend_time.Add(MapController.sInstance.m_KanbanList[j].GetExtendStartTime().ToString());
		}
		mapModel.extend_bridge_time = MapController.sInstance.m_BrokenBridge.GetExtendStartTime().ToString();
		mapModel.extend_staircase_time = MapController.sInstance.m_BrokenStaircase.GetExtendStartTime().ToString();
		orderShopModel.max_shop_lv = ShopLevelController.GetMaxShopLevel();
		orderShopModel.shop_exp = ShopLevelController.GetTotalExpByOrder();
		orderShopModel.opened = ShopLevelController.IsOpened();
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		foreach (KeyValuePair<ItemList, int> yetCountItem in ShopLevelController.GetYetCountItems())
		{
			dictionary.Add(yetCountItem.Key.ToString(), yetCountItem.Value);
		}
		orderShopModel.yet_count_item2 = dictionary;
		orderShopModel.special_order_visit_date = PlayerController.GetSpecialOrderVisitDate().ToString();
		orderShopModel.wait_time_list = ShopLineManager.sInstance.m_CatWaitTimeList.Select((long num8) => num8.ToString()).ToList();
		orderShopModel.wft = ShopLineManager.sInstance.m_FunaWaitTimeList.Select((Pair<long, long> pair) => pair.Key.ToString()).ToList();
		orderShopModel.wfm = ShopLineManager.sInstance.m_FunaWaitTimeList.Select((Pair<long, long> pair) => pair.Value.ToString()).ToList();
		orderShopModel.wgt = ShopLineManager.sInstance.m_GachapinsWaitTimeList.Select((Pair<long, long> pair) => pair.Key.ToString()).ToList();
		orderShopModel.wgm = ShopLineManager.sInstance.m_GachapinsWaitTimeList.Select((Pair<long, long> pair) => pair.Value.ToString()).ToList();
		orderShopModel.wmt = ShopLineManager.sInstance.m_MukkusWaitTimeList.Select((Pair<long, long> pair) => pair.Key.ToString()).ToList();
		orderShopModel.wmm = ShopLineManager.sInstance.m_MukkusWaitTimeList.Select((Pair<long, long> pair) => pair.Value.ToString()).ToList();
		List<OrderShopModel.VisitorData> list = new List<OrderShopModel.VisitorData>();
		foreach (GameObject visitCat in ShopLineManager.sInstance.m_VisitCats)
		{
			list.Add(visitCat.GetComponent<OrderShopCatManager>().GetSaveData());
		}
		orderShopModel.visitor_data = list;
		List<OrderShopModel.Funa> list2 = new List<OrderShopModel.Funa>();
		foreach (GameObject visitFuna in ShopLineManager.sInstance.m_VisitFunas)
		{
			OrderShopFunassyiManager component2 = visitFuna.GetComponent<OrderShopFunassyiManager>();
			if (component2 != null)
			{
				list2.Add(component2.GetSaveData());
			}
		}
		orderShopModel.funa = list2;
		List<OrderShopModel.EventVisitor> list3 = new List<OrderShopModel.EventVisitor>();
		foreach (GameObject visitGachapin in ShopLineManager.sInstance.m_VisitGachapins)
		{
			OrderShopGachapinManager component3 = visitGachapin.GetComponent<OrderShopGachapinManager>();
			if (component3 != null)
			{
				list3.Add(component3.GetSaveData());
			}
		}
		orderShopModel.gacha = list3;
		List<OrderShopModel.EventVisitor> list4 = new List<OrderShopModel.EventVisitor>();
		foreach (GameObject visitMukku in ShopLineManager.sInstance.m_VisitMukkus)
		{
			OrderShopMukkuManager component4 = visitMukku.GetComponent<OrderShopMukkuManager>();
			if (component4 != null)
			{
				list4.Add(component4.GetSaveData());
			}
		}
		orderShopModel.mukku = list4;
		akindoShopModel.box_item_list = null;
		akindoShopModel.box_item_list2 = null;
		Dictionary<string, int> dictionary2 = new Dictionary<string, int>();
		foreach (KeyValuePair<ItemList, int> item2 in PlayerController.GetBox())
		{
			dictionary2.Add(item2.Key.ToString(), item2.Value);
		}
		akindoShopModel.box_item_list3 = dictionary2;
		akindoShopModel.unlocked_shop_item_list = new List<int>();
		foreach (ItemList unlockedShopLineItem in PlayerController.GetUnlockedShopLineItemList())
		{
			akindoShopModel.unlocked_shop_item_list.Add((int)unlockedShopLineItem);
		}
		akindoShopModel.new_shop_item_list = new List<int>();
		foreach (ItemList newShopItem in PlayerController.GetNewShopItemList())
		{
			akindoShopModel.new_shop_item_list.Add((int)newShopItem);
		}
		fieldModel.map_id = new List<int>();
		fieldModel.time = new List<string>();
		fieldModel.item = new List<int>();
		foreach (Transform item3 in GameController.sInstance.m_FieldBox.transform)
		{
			ObjectManager component5 = item3.GetComponent<ObjectManager>();
			FieldManager component6 = item3.GetComponent<FieldManager>();
			if (component5 != null && component6 != null)
			{
				fieldModel.map_id.Add(component5.m_MapId);
				fieldModel.time.Add(component6.m_PlantTime.ToString());
				fieldModel.item.Add((int)component6.m_GrowItem);
			}
		}
		flowerBedModel.map_id = new List<int>();
		flowerBedModel.time = new List<string>();
		flowerBedModel.item = new List<int>();
		flowerBedModel.rese = new List<int>();
		foreach (Transform item4 in GameController.sInstance.m_FlowerBedBox.transform)
		{
			ObjectManager component7 = item4.GetComponent<ObjectManager>();
			FlowerBedManager component8 = item4.GetComponent<FlowerBedManager>();
			if (component7 != null && component8 != null)
			{
				flowerBedModel.map_id.Add(component7.m_MapId);
				flowerBedModel.time.Add(component8.m_PlantTime.ToString());
				flowerBedModel.item.Add((int)component8.m_GrowItem);
				flowerBedModel.rese.Add((int)component8.m_ReserveItem);
			}
		}
		FlowerBedController.I.ConvertRecord();
		flowerBedModel.record = FlowerBedController.I.Record;
		flowerBedModel.n_record = FlowerBedController.I.NEW_Recoard;
		animalModel.time = new List<string>();
		Transform transform3 = null;
		Transform transform4 = null;
		for (int num = 0; num < 4; num++)
		{
			switch (num)
			{
			case 0:
				transform3 = GameController.sInstance.m_ChickenCoopBox.transform;
				break;
			case 1:
				transform3 = GameController.sInstance.m_ApiaryBox.transform;
				break;
			case 2:
				transform3 = GameController.sInstance.m_CowPastureBox.transform;
				break;
			case 3:
				transform3 = GameController.sInstance.m_PigPenBox.transform;
				break;
			}
			foreach (Transform item5 in transform3)
			{
				DomesticAnimalManager component9 = item5.GetComponent<DomesticAnimalManager>();
				if (!(component9 != null))
				{
					continue;
				}
				transform4 = component9.m_AnimalsObject.transform;
				AnimalManager animalManager = null;
				foreach (Transform item6 in transform4)
				{
					animalManager = item6.GetComponent<AnimalManager>();
					if (animalManager != null)
					{
						if (animalManager.gameObject.activeSelf)
						{
							animalModel.time.Add(num + "," + component9.m_DomesticAnimalProperId + "," + animalManager.m_ProperId + ",1," + animalManager.m_CareTime);
						}
						else
						{
							animalModel.time.Add(num + "," + component9.m_DomesticAnimalProperId + "," + animalManager.m_ProperId + ",0," + animalManager.m_CareTime);
						}
					}
				}
			}
		}
		animalShedModel.map_id = new List<int>();
		animalShedModel.id = new List<int>();
		animalShedModel.proper_id = new List<int>();
		Transform transform7 = null;
		for (int num2 = 0; num2 < 4; num2++)
		{
			switch (num2)
			{
			case 0:
				transform7 = GameController.sInstance.m_ChickenCoopBox.transform;
				break;
			case 1:
				transform7 = GameController.sInstance.m_ApiaryBox.transform;
				break;
			case 2:
				transform7 = GameController.sInstance.m_CowPastureBox.transform;
				break;
			case 3:
				transform7 = GameController.sInstance.m_PigPenBox.transform;
				break;
			}
			foreach (Transform item7 in transform7)
			{
				DomesticAnimalManager component10 = item7.GetComponent<DomesticAnimalManager>();
				ObjectManager component11 = item7.GetComponent<ObjectManager>();
				if (component10 != null && component11 != null)
				{
					animalShedModel.map_id.Add(component11.m_MapId);
					animalShedModel.id.Add(component10.m_DomesticAnimalId);
					animalShedModel.proper_id.Add(component10.m_DomesticAnimalProperId);
				}
			}
		}
		amuseBuildingModel.data = new List<string>();
		foreach (Transform amuseTransform in GameController.GetAmuseTransforms())
		{
			AmuseBuildingManager component12 = amuseTransform.GetComponent<AmuseBuildingManager>();
			ObjectManager component13 = amuseTransform.GetComponent<ObjectManager>();
			if ((!(component13 != null) || !(component13 == ObjectManager.m_MovingObject)) && component12 != null)
			{
				amuseBuildingModel.data.Add(new StringBuilder().Append((int)component12.m_AmuseBuildingID).Append(",").Append(component12.m_HasBuildingCompletion ? 1 : 0)
					.Append(",")
					.Append(component12.m_BuildingStartTime)
					.ToString());
			}
		}
		facilityModel.time = new List<string>();
		facilityModel.item = new List<string>();
		facilityModel.completion_item = new List<string>();
		ProcessingFacilityManager processingFacilityManager = null;
		ObjectManager objectManager = null;
		foreach (Transform facilityTransform in GameController.GetFacilityTransforms())
		{
			processingFacilityManager = facilityTransform.GetComponent<ProcessingFacilityManager>();
			objectManager = facilityTransform.GetComponent<ObjectManager>();
			if ((objectManager != null && objectManager == ObjectManager.m_MovingObject) || !(processingFacilityManager != null))
			{
				continue;
			}
			int num3;
			if (processingFacilityManager.IsBuilding)
			{
				num3 = 1;
				facilityModel.time.Add(processingFacilityManager.m_ProcessingFacilityId + "," + num3 + "," + processingFacilityManager.GetBuildingCompletionFlag() + "," + processingFacilityManager.m_BuildingStartTime);
				continue;
			}
			num3 = 0;
			facilityModel.time.Add(processingFacilityManager.m_ProcessingFacilityId + "," + num3 + "," + processingFacilityManager.GetBuildingCompletionFlag() + "," + processingFacilityManager.m_CookingStartTime);
			for (int num4 = 0; num4 < processingFacilityManager.GetWaitItemList().Count; num4++)
			{
				facilityModel.item.Add(processingFacilityManager.m_ProcessingFacilityId + "," + num4 + "," + (int)processingFacilityManager.GetWaitItemList()[num4]);
			}
			for (int num5 = 0; num5 < processingFacilityManager.GetCompletionItemList().Count; num5++)
			{
				facilityModel.completion_item.Add(processingFacilityManager.m_ProcessingFacilityId + "," + (int)processingFacilityManager.GetCompletionItemList()[num5]);
			}
		}
		for (int num6 = 0; num6 < facilityModel.frame_count.Length; num6++)
		{
			facilityModel.frame_count[num6] = PlayerController.GetFacilityReservableCount(num6);
		}
		treeModel.tree_time = new List<string>();
		TreeManager treeManager = null;
		Transform transform9 = null;
		int[] array = new int[8];
		string empty = string.Empty;
		foreach (Transform item8 in GameController.sInstance.m_ValuableTreeBox.transform)
		{
			empty = string.Empty;
			treeManager = item8.GetComponent<TreeManager>();
			if (treeManager != null)
			{
				int harvestCount = treeManager.m_HarvestCount;
				array = treeManager.m_RemainingFruits;
				for (int num7 = 0; num7 < array.Length; num7++)
				{
					empty += array[num7];
					empty += ",";
				}
				empty = empty.TrimEnd(',');
				string text = treeManager.m_PlantTime.ToString();
				int eventFruitCount = treeManager.m_EventFruitCount;
				treeModel.tree_time.Add(treeManager.m_ThisObjectManager.m_MapId + "," + harvestCount + "," + text + "," + empty + "," + eventFruitCount);
			}
		}
		rockStarModel.rock_star_unique_id = GameController.sInstance.m_RockStarUniqueId;
		RockManager rockManager = null;
		ObjectManager objectManager2 = null;
		foreach (Transform item9 in GameController.sInstance.m_StarRockBox.transform)
		{
			rockManager = item9.GetComponent<RockManager>();
			objectManager2 = item9.GetComponent<ObjectManager>();
			if (rockManager != null && objectManager2 != null)
			{
				rockStarModel.rock_star_list.Add(new RockStarModel.RockStarData
				{
					id = rockManager.m_RockStarId,
					mapId = objectManager2.m_MapId,
					isBroken = rockManager.m_IsBroken,
					isPresent = rockManager.m_IsNetworkPresent,
					itemId = (int)rockManager.m_RockStarItem,
					itemCount = rockManager.m_RockStarItemCount
				});
			}
		}
		presentModel.presentIds = PlayerController.GetPresentIds();
		newsModel.latestNewsId = PlayerController.GetLatestNewsId();
		fishingModel.rod = new Dictionary<string, FishingModel.RodInfo>(FishingController.sInstance.m_RodList);
		fishingModel.level = FishingController.sInstance.m_FishingLevel;
		fishingModel.exp = FishingController.sInstance.m_FishingExp;
		fishingModel.useRod = FishingController.sInstance.m_UsingRod.ToString();
		fishingModel.brokenInfo = FishingController.sInstance.GetBrokenInfo();
		fishingModel.rareFishLastTime = FishingController.sInstance.RAREFISH_LATEST_GET_TIME;
		fishingModel.record = FishingController.sInstance.m_FishRecordList;
		fishingModel.fishevent = FishingController.GetFishingEventModel();
		explorerModel.exploringInfo = ExplorerController.sInstance.GetExploringInfo();
		explorerModel.brokenInfo = ExplorerController.sInstance.GetBrokenInfo();
		fisheryModel.fishingInfo = FisheryController.sInstance.GetFishingInfo();
		fisheryModel.brokenInfo = FisheryController.sInstance.GetBrokenInfo();
		fisheryModel.boat = FisheryController.sInstance.GetBoatInfo();
		fisheryModel.route = FisheryController.sInstance.GetRouteInfo();
		saveDataModel.user = userModel;
		saveDataModel.map = mapModel;
		saveDataModel.ordershop = orderShopModel;
		saveDataModel.akindoshop = akindoShopModel;
		saveDataModel.field = fieldModel;
		saveDataModel.flowerBed = flowerBedModel;
		saveDataModel.animal = animalModel;
		saveDataModel.animalShed = animalShedModel;
		saveDataModel.amuse = amuseBuildingModel;
		saveDataModel.facility = facilityModel;
		saveDataModel.tree = treeModel;
		saveDataModel.obj = objectModel;
		saveDataModel.rockstar = rockStarModel;
		saveDataModel.present = presentModel;
		saveDataModel.quitForceDisposition = ForceDispositionManager.IsEnded;
		saveDataModel.tutorial = TutorialSaveManager.GetSaveData();
		saveDataModel.news = newsModel;
		saveDataModel.friendIsland = FriendIslandController.GetFriendIslandSaveData();
		saveDataModel.achievement = AchievementController.GetSaveData();
		saveDataModel.gameService = Singleton<GameService>.I.GetSaveData();
		saveDataModel.version = Property.SAVE_DATA_VERSION;
		saveDataModel.fishing = fishingModel;
		EventController.ConvertRecord();
		saveDataModel.eventCurrency = EventController.GetEventCurrencyModel();
		saveDataModel.newEventCurrency = EventController.GetNewEventCurrencyModel();
		saveDataModel.flowerPointEvent = FlowerPointEventController.I.m_SaveData;
		saveDataModel.explorerPointEvent = ExplorerPointEventController.I.m_SaveData;
		saveDataModel.eventObjects = EventObjectsController.I.m_SaveData;
		saveDataModel.explorer = explorerModel;
		saveDataModel.fishery = fisheryModel;
		saveDataModel.functionNote = FunctionController.I.m_FunctionNoteSaveData;
		saveDataModel.nyanko = CatController.CreateSaveData();
		return saveDataModel;
	}

	public static SaveDataModel Save()
	{
		SaveDataModel saveDataModel;
		if (!FriendIslandController.In())
		{
			saveDataModel = CreateSaveDataModel();
			Save(saveDataModel);
		}
		else
		{
			saveDataModel = FriendIslandController.SaveMyIsland();
		}
		return saveDataModel;
	}

	public static void Save(SaveDataModel saveData)
	{
		write(saveData);
	}

	public static void Load()
	{
		ItemListParam itemList = GameController.sInstance.m_ItemList;
		SaveDataModel saveDataModel = (FriendIslandController.In() ? FriendIslandController.GetFriendIslandData() : read());
		int num = 0;
		NyankoModel.Option[] options = saveDataModel.nyanko.options;
		foreach (NyankoModel.Option option in options)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("@@@@ Load Options NyankoID[").Append(num).Append("] Fuku");
			if (option == null)
			{
				Debug.LogError("@@@@ Invalid savedata.");
				continue;
			}
			int[] ac = option.ac;
			foreach (int num2 in ac)
			{
				stringBuilder.Append(" [" + num2 + "]");
			}
			stringBuilder.Append("\n");
			num++;
		}
		StringBuilder stringBuilder2 = new StringBuilder();
		foreach (KeyValuePair<string, int> item3 in saveDataModel.nyanko.workInfoTable)
		{
		}
		Debug.Log(stringBuilder2.ToString());
		CatController.Load(saveDataModel.nyanko);
		if (saveDataModel.akindoshop != null)
		{
			if (saveDataModel.akindoshop.box_item_list != null && saveDataModel.akindoshop.box_item_list.Count > 0)
			{
				foreach (int item4 in saveDataModel.akindoshop.box_item_list)
				{
					if (0 <= item4 && item4 < itemList.Param.Length)
					{
						PlayerController.AddBoxItemList(itemList.Param[item4].ObjectName);
					}
				}
			}
			else if (saveDataModel.akindoshop.box_item_list2 != null && saveDataModel.akindoshop.box_item_list2.Count > 0)
			{
				foreach (KeyValuePair<int, int> item5 in saveDataModel.akindoshop.box_item_list2)
				{
					int key = item5.Key;
					if (0 <= key && key < itemList.Param.Length)
					{
						ItemList objectName = itemList.Param[key].ObjectName;
						PlayerController.AddBoxItemList(objectName, item5.Value);
					}
				}
			}
			else if (saveDataModel.akindoshop.box_item_list3 != null)
			{
				foreach (KeyValuePair<string, int> item6 in saveDataModel.akindoshop.box_item_list3)
				{
					try
					{
						ItemList item = (ItemList)(int)Enum.Parse(typeof(ItemList), item6.Key);
						PlayerController.AddBoxItemList(item, item6.Value);
					}
					catch (Exception)
					{
					}
				}
			}
			foreach (int item7 in saveDataModel.akindoshop.unlocked_shop_item_list)
			{
				if (0 <= item7 && item7 < itemList.Param.Length)
				{
					PlayerController.AddShopLineItemList(itemList.Param[item7].ObjectName);
				}
			}
			foreach (int item8 in saveDataModel.akindoshop.new_shop_item_list)
			{
				if (0 <= item8 && item8 < itemList.Param.Length)
				{
					PlayerController.AddNewShopItemList(itemList.Param[item8].ObjectName);
				}
			}
		}
		PlayerController.SetUserId(saveDataModel.user.id);
		PlayerController.SetLevel(saveDataModel.user.lv);
		if (saveDataModel.user.rubies < 0)
		{
			saveDataModel.user.rubies = PlayerController.StartingRubies(saveDataModel.user.lv);
		}
		PlayerController.UpdateRuby(saveDataModel.user.rubies, false);
		int money = (FriendIslandController.In() ? FriendIslandController.GetMoneyFromMyIsland() : saveDataModel.user.money);
		PlayerController.SetItemCount(saveDataModel.user.itemcount);
		PlayerController.SetMoney(money);
		PlayerController.SetDummyMoney(money, false);
		PlayerController.SetAllGetMoney(saveDataModel.user.all_get_money);
		PlayerController.SetAllUseMoney(saveDataModel.user.all_use_money);
		PlayerController.SetExperience(saveDataModel.user.exp);
		PlayerController.SetDummyExperience(saveDataModel.user.exp);
		PlayerController.SetNextLevelExperience(saveDataModel.user.next_exp);
		PlayerController.SetAllCatCount(saveDataModel.user.all_cat);
		PlayerController.SetLatestNewsId(saveDataModel.news.latestNewsId);
		GameController.sInstance.m_DeltaTime = long.Parse(saveDataModel.user.delta_time);
		GameController.SetStarRockTime(long.Parse(saveDataModel.user.starrock_create_time));
		if (saveDataModel.map.grid != null && saveDataModel.map.grid.Length > 0)
		{
			for (int k = 0; k < saveDataModel.map.grid.Length; k++)
			{
				MapController.m_MapGrid[k] = saveDataModel.map.grid[k];
			}
		}
		else
		{
			MapGridsSaveData grid = saveDataModel.map.grid2;
			for (int l = 0; l < grid.mapIdAndExtended.Count; l++)
			{
				int num3 = grid.mapIdAndExtended[l];
				bool isExtended = num3 > 0;
				num3 = Mathf.Abs(num3);
				int objectType = grid.type[l];
				MapGridController mapGridController = MapController.m_MapGrid[num3];
				mapGridController.m_ObjectType = objectType;
				mapGridController.m_IsExtended = isExtended;
			}
			int m = 0;
			int num4 = 0;
			for (; m < MapController.m_MapGrid.Length; m++)
			{
				if (num4 < grid.mapIdAndExtended.Count && Mathf.Abs(grid.mapIdAndExtended[num4]) == m)
				{
					num4++;
				}
				else
				{
					MapController.m_MapGrid[m].m_IsExtended = true;
				}
			}
			for (int n = 0; n < grid.tilemapIdAndExtended.Count; n++)
			{
				int num5 = grid.tilemapIdAndExtended[n];
				bool flag = num5 > 0;
				num5 = Mathf.Abs(num5);
				int tileType = grid.tiletype[n];
				MapGridController mapGridController2 = MapController.m_MapGrid[num5];
				mapGridController2.m_TileType = tileType;
			}
		}
		bool flag2 = MapController.IsNecessaryExtension();
		if (flag2)
		{
			MapController.InitCliffTop();
			MapController.PlantCliffTop();
			MapController.SetGoddessStatues();
			MapController.SetSlope();
			MapController.SetNotGrid();
		}
		try
		{
			HashSet<int> hashSet = new HashSet<int>();
			for (int num6 = 0; num6 < saveDataModel.obj.object_turn.Count; num6++)
			{
				hashSet.Add(saveDataModel.obj.object_turn[num6]);
			}
			if (flag2)
			{
				hashSet.Add(GameController.GODDESSSTATUES_MAP_ID);
			}
			PlayerController.SetTurnObjectMapId(hashSet);
			HashSet<int> hashSet2 = new HashSet<int>();
			for (int num7 = 0; num7 < saveDataModel.obj.tile_turn.Count; num7++)
			{
				hashSet2.Add(saveDataModel.obj.tile_turn[num7]);
			}
			PlayerController.SetTurnTileMapId(hashSet2);
		}
		catch (Exception message)
		{
			PlayerController.SetTurnObjectMapId(new HashSet<int>());
			PlayerController.SetTurnTileMapId(new HashSet<int>());
			Debug.LogError(message);
		}
		ExtendFieldManager.m_ExtendedFieldIds = saveDataModel.map.extend_area;
		MapController.SetExtendView();
		int[] array = new int[3] { 0, 10, 20 };
		int[] array2 = new int[3] { 0, 2, 4 };
		for (int num8 = 0; num8 < array.Length; num8++)
		{
			int num9 = array[num8];
			int num10 = array2[num8];
			int num11 = 0;
			for (int num12 = num9; num12 < num9 + 5; num12++)
			{
				if (saveDataModel.map.extend_area.Contains(num12))
				{
					num11++;
				}
			}
			List<string> extend_time = saveDataModel.map.extend_time;
			if (num11 == 5 && extend_time != null && extend_time.Count > num10 + 1 && extend_time[num10] != "0" && extend_time[num10 + 1] == "0")
			{
				extend_time[num10 + 1] = extend_time[num10];
				extend_time[num10] = "0";
			}
		}
		for (int num13 = 0; num13 < saveDataModel.map.extend_time.Count; num13++)
		{
			MapController.sInstance.m_KanbanList[num13].SetExtendStartTime(long.Parse(saveDataModel.map.extend_time[num13]));
		}
		MapController.sInstance.m_BrokenBridge.SetExtendStartTime(long.Parse(saveDataModel.map.extend_bridge_time));
		MapController.sInstance.m_BrokenStaircase.SetExtendStartTime(long.Parse(saveDataModel.map.extend_staircase_time));
		ForceDispositionManager.Init(saveDataModel.quitForceDisposition);
		Dictionary<int, KeyValuePair<int, int>> dictionary = new Dictionary<int, KeyValuePair<int, int>>();
		GameController.sInstance.MapSet(saveDataModel.animalShed);
		ShopLevelController.Initialize(saveDataModel.ordershop.max_shop_lv, saveDataModel.ordershop.opened, saveDataModel.ordershop.shop_exp, saveDataModel.ordershop.yet_count_item, saveDataModel.ordershop.yet_count_item2);
		PlayerController.SetSpecialOrderVisitDate(long.Parse(saveDataModel.ordershop.special_order_visit_date));
		ShopLineManager.sInstance.m_CatWaitTimeList = saveDataModel.ordershop.wait_time_list.ConvertAll((string s) => long.Parse(s));
		List<long> list = saveDataModel.ordershop.wft.ConvertAll((string s) => long.Parse(s));
		List<long> list2 = saveDataModel.ordershop.wfm.ConvertAll((string s) => long.Parse(s));
		ShopLineManager.sInstance.m_FunaWaitTimeList = new List<Pair<long, long>>();
		for (int num14 = 0; num14 < list.Count; num14++)
		{
			ShopLineManager.sInstance.m_FunaWaitTimeList.Add(new Pair<long, long>(list[num14], list2[num14]));
		}
		List<long> list3 = saveDataModel.ordershop.wgt.ConvertAll((string s) => long.Parse(s));
		List<long> list4 = saveDataModel.ordershop.wgm.ConvertAll((string s) => long.Parse(s));
		ShopLineManager.sInstance.m_GachapinsWaitTimeList = new List<Pair<long, long>>();
		for (int num15 = 0; num15 < list3.Count; num15++)
		{
			ShopLineManager.sInstance.m_GachapinsWaitTimeList.Add(new Pair<long, long>(list3[num15], list4[num15]));
		}
		List<long> list5 = saveDataModel.ordershop.wmt.ConvertAll((string s) => long.Parse(s));
		List<long> list6 = saveDataModel.ordershop.wmm.ConvertAll((string s) => long.Parse(s));
		ShopLineManager.sInstance.m_MukkusWaitTimeList = new List<Pair<long, long>>();
		for (int num16 = 0; num16 < list5.Count; num16++)
		{
			ShopLineManager.sInstance.m_MukkusWaitTimeList.Add(new Pair<long, long>(list5[num16], list6[num16]));
		}
		foreach (OrderShopModel.VisitorData visitor_datum in saveDataModel.ordershop.visitor_data)
		{
			if (visitor_datum.OrderId >= 0 && GameController.sInstance.m_OrderList.Param.Length > visitor_datum.OrderId)
			{
				if (visitor_datum.CatColor.a <= 0.0001f)
				{
					Color randomCatColor = CatLooks.GetRandomCatColor();
					visitor_datum.CatColor = new Color(randomCatColor.r, randomCatColor.g, randomCatColor.b, randomCatColor.a);
				}
				ShopLineManager.sInstance.SetVisitor(new Vector3(visitor_datum.x, visitor_datum.y, visitor_datum.z), visitor_datum.OrderId, true, new CatLooks(visitor_datum.CatColor, visitor_datum.OptionList, visitor_datum.FlowerColor), visitor_datum.SpecialItems);
			}
		}
		foreach (OrderShopModel.Funa item9 in saveDataModel.ordershop.funa)
		{
			if (item9.id >= 0 && GameController.sInstance.m_OrderList.Param.Length > item9.id)
			{
				ShopLineManager.sInstance.SetFunassy(new Vector3(item9.x, item9.y, item9.z), item9.id, true, item9.specialItems);
			}
		}
		foreach (OrderShopModel.EventVisitor item10 in saveDataModel.ordershop.gacha)
		{
			if (item10.OrderId >= 0 && GameController.sInstance.m_OrderList.Param.Length > item10.OrderId)
			{
				ShopLineManager.sInstance.SetGachapin(new Vector3(item10.x, item10.y, item10.z), item10.OrderId, true, item10.SpecialItems);
			}
		}
		foreach (OrderShopModel.EventVisitor item11 in saveDataModel.ordershop.mukku)
		{
			if (item11.OrderId >= 0 && GameController.sInstance.m_OrderList.Param.Length > item11.OrderId)
			{
				ShopLineManager.sInstance.SetMukku(new Vector3(item11.x, item11.y, item11.z), item11.OrderId, true, item11.SpecialItems);
			}
		}
		foreach (Transform item12 in GameController.sInstance.m_FieldBox.transform)
		{
			ObjectManager component = item12.GetComponent<ObjectManager>();
			FieldManager component2 = item12.GetComponent<FieldManager>();
			if (!(component != null) || !(component2 != null))
			{
				continue;
			}
			for (int num17 = 0; num17 < saveDataModel.field.map_id.Count; num17++)
			{
				if (component.m_MapId != saveDataModel.field.map_id[num17])
				{
					continue;
				}
				component2.m_FieldId = num17;
				try
				{
					if (long.Parse(saveDataModel.field.time[num17]) != 0L && saveDataModel.field.item[num17] != -1)
					{
						component2.m_PlantTime = long.Parse(saveDataModel.field.time[num17]);
						int num18 = saveDataModel.field.item[num17];
						if (num18 < 0 || itemList.Param.Length <= num18)
						{
							num18 = 0;
						}
						ItemListParam.InnerClass innerClass = itemList.Param[num18];
						component2.m_GrowItem = innerClass.ObjectName;
					}
				}
				catch (Exception)
				{
					component2.m_PlantTime = 0L;
					component2.m_GrowItem = ItemList.NONE;
				}
			}
		}
		FieldManager.ReloadFieldList();
		foreach (Transform item13 in GameController.sInstance.m_FlowerBedBox.transform)
		{
			ObjectManager component3 = item13.GetComponent<ObjectManager>();
			FlowerBedManager component4 = item13.GetComponent<FlowerBedManager>();
			if (!(component3 != null) || !(component4 != null))
			{
				continue;
			}
			for (int num19 = 0; num19 < saveDataModel.flowerBed.map_id.Count; num19++)
			{
				if (component3.m_MapId != saveDataModel.flowerBed.map_id[num19])
				{
					continue;
				}
				component4.m_FieldId = num19;
				try
				{
					if (long.Parse(saveDataModel.flowerBed.time[num19]) != 0L && saveDataModel.flowerBed.item[num19] != -1)
					{
						component4.m_PlantTime = long.Parse(saveDataModel.flowerBed.time[num19]);
						int num20 = saveDataModel.flowerBed.item[num19];
						if (num20 < 0 || itemList.Param.Length <= num20)
						{
							num20 = 1141;
						}
						ItemListParam.InnerClass innerClass2 = itemList.Param[num20];
						component4.m_GrowItem = innerClass2.ObjectName;
						int num21 = saveDataModel.flowerBed.rese[num19];
						if (num21 != -1)
						{
							component4.m_ReserveItem = itemList.Param[num21].ObjectName;
						}
					}
				}
				catch (Exception)
				{
					component4.m_PlantTime = 0L;
					component4.m_GrowItem = ItemList.NONE;
					component4.m_ReserveItem = ItemList.NONE;
				}
			}
		}
		FlowerBedManager.ReloadFieldList();
		FlowerBedController.I.Record = saveDataModel.flowerBed.record;
		FlowerBedController.I.NEW_Recoard = saveDataModel.flowerBed.n_record;
		FlowerBedController.I.ConvertRecord();
		Transform transform3 = null;
		for (int num22 = 0; num22 < 4; num22++)
		{
			switch (num22)
			{
			case 0:
				transform3 = GameController.sInstance.m_ChickenCoopBox.transform;
				break;
			case 1:
				transform3 = GameController.sInstance.m_ApiaryBox.transform;
				break;
			case 2:
				transform3 = GameController.sInstance.m_CowPastureBox.transform;
				break;
			case 3:
				transform3 = GameController.sInstance.m_PigPenBox.transform;
				break;
			}
			foreach (Transform item14 in transform3)
			{
				DomesticAnimalManager component5 = item14.GetComponent<DomesticAnimalManager>();
				ObjectManager component6 = item14.GetComponent<ObjectManager>();
				for (int num23 = 0; num23 < saveDataModel.animalShed.id.Count; num23++)
				{
					if (num22 == saveDataModel.animalShed.id[num23] && component6.m_MapId == saveDataModel.animalShed.map_id[num23])
					{
						component5.m_DomesticAnimalProperId = saveDataModel.animalShed.proper_id[num23];
					}
				}
			}
		}
		HashSet<GameObject> hashSet3 = new HashSet<GameObject>();
		Transform transform5 = null;
		Transform transform6 = null;
		foreach (string item15 in saveDataModel.animal.time)
		{
			string[] array3 = item15.Split(',');
			switch (int.Parse(array3[0]))
			{
			case 0:
				transform5 = GameController.sInstance.m_ChickenCoopBox.transform;
				break;
			case 1:
				transform5 = GameController.sInstance.m_ApiaryBox.transform;
				break;
			case 2:
				transform5 = GameController.sInstance.m_CowPastureBox.transform;
				break;
			case 3:
				transform5 = GameController.sInstance.m_PigPenBox.transform;
				break;
			}
			foreach (Transform item16 in transform5)
			{
				DomesticAnimalManager component7 = item16.GetComponent<DomesticAnimalManager>();
				bool flag3 = false;
				if (!(component7 != null) || component7.m_DomesticAnimalProperId != int.Parse(array3[1]))
				{
					continue;
				}
				transform6 = component7.m_AnimalsObject.transform;
				AnimalManager animalManager = null;
				foreach (Transform item17 in transform6)
				{
					animalManager = item17.GetComponent<AnimalManager>();
					if (!(animalManager != null) || animalManager.m_ProperId != int.Parse(array3[2]))
					{
						continue;
					}
					if (int.Parse(array3[3]) == 1)
					{
						animalManager.gameObject.SetActive(true);
						animalManager.m_CareTime = long.Parse(array3[4]);
						if ((float)GameController.GetDiffTime(animalManager.m_CareTime) < animalManager.GrowTime)
						{
							hashSet3.Add(component7.gameObject);
						}
					}
					else
					{
						animalManager.gameObject.SetActive(false);
						animalManager.m_CareTime = long.Parse(array3[4]);
					}
				}
			}
		}
		foreach (GameObject item18 in hashSet3)
		{
			CatController.ResumeAnimal(item18);
		}
		foreach (string datum in saveDataModel.amuse.data)
		{
			string[] array4 = datum.Split(',');
			int num24 = int.Parse(array4[0]);
			if (num24 == 0 || num24 >= Enum.GetNames(typeof(AMUSE_BUILDING_ID)).Length)
			{
				continue;
			}
			AMUSE_BUILDING_ID aMUSE_BUILDING_ID = (AMUSE_BUILDING_ID)num24;
			Transform amuseTransform = GameController.GetAmuseTransform(aMUSE_BUILDING_ID.ToString());
			if (!(amuseTransform == null))
			{
				AmuseBuildingManager component8 = amuseTransform.GetComponent<AmuseBuildingManager>();
				if (!(component8 == null))
				{
					component8.m_HasBuildingCompletion = int.Parse(array4[1]) == 1;
					component8.m_BuildingStartTime = long.Parse(array4[2]);
					component8.StartSet();
				}
			}
		}
		ProcessingFacilityManager processingFacilityManager = null;
		string item2 = string.Empty;
		HashSet<string> hashSet4 = new HashSet<string>();
		foreach (string item19 in saveDataModel.facility.time)
		{
			string[] array5 = item19.Split(',');
			switch (int.Parse(array5[0]))
			{
			case 1:
				item2 = "BAKERY";
				break;
			case 2:
				item2 = "DAIRY";
				break;
			case 3:
				item2 = "FRYER";
				break;
			case 4:
				item2 = "SMOKING";
				break;
			case 5:
				item2 = "GRILL";
				break;
			case 6:
				item2 = "BLENDER";
				break;
			case 7:
				item2 = "POT";
				break;
			case 8:
				item2 = "ICECREAMMAKER";
				break;
			case 9:
				item2 = "KITCHEN";
				break;
			case 10:
				item2 = "CAKEOVEN";
				break;
			case 11:
				item2 = "TOFUFACTORY";
				break;
			case 12:
				item2 = "STEAMER";
				break;
			case 13:
				item2 = "HAMBURGERSHOP";
				break;
			case 14:
				item2 = "PANCAKESHOP";
				break;
			case 15:
				item2 = "SMOOTHIE";
				break;
			case 16:
				item2 = "FISHBAITFACTORY";
				break;
			case 17:
				item2 = "BREADFACTORY";
				break;
			case 18:
				item2 = "BBQGRILL";
				break;
			case 19:
				item2 = "SUSHISHOP";
				break;
			case 20:
				item2 = "SANDWICHFACTORY";
				break;
			case 21:
				item2 = "ODENSTAND";
				break;
			case 22:
				item2 = "CHOCOLATEFACTORY";
				break;
			case 23:
				item2 = "FLORIST";
				break;
			case 24:
				item2 = "SCOOPFACTORY";
				break;
			case 25:
				item2 = "JEWELRYSTUDIO";
				break;
			case 26:
				item2 = "RYOTEI";
				break;
			}
			if (hashSet4.Contains(item2))
			{
				continue;
			}
			hashSet4.Add(item2);
			Transform facilityTransform = GameController.GetFacilityTransform(item2);
			if (facilityTransform == null)
			{
				continue;
			}
			processingFacilityManager = facilityTransform.GetComponent<ProcessingFacilityManager>();
			if (!(processingFacilityManager != null))
			{
				continue;
			}
			try
			{
				if (int.Parse(array5[1]) == 0)
				{
					processingFacilityManager.m_CookingStartTime = long.Parse(array5[3]);
					processingFacilityManager.SetBuildingCompletionFlag(bool.Parse(array5[2]));
					foreach (string item20 in saveDataModel.facility.item)
					{
						string[] array6 = item20.Split(',');
						if (int.Parse(array6[0]) == processingFacilityManager.m_ProcessingFacilityId)
						{
							int num25 = int.Parse(array6[2]);
							if (0 <= num25 && num25 < itemList.Param.Length)
							{
								processingFacilityManager.AddWaitItemList(int.Parse(array6[1]), itemList.Param[num25].ObjectName);
							}
						}
					}
					foreach (string item21 in saveDataModel.facility.completion_item)
					{
						string[] array7 = item21.Split(',');
						if (int.Parse(array7[0]) != processingFacilityManager.m_ProcessingFacilityId)
						{
							continue;
						}
						for (int num26 = 0; num26 < array7.Length - 1; num26++)
						{
							int num27 = int.Parse(array7[1 + num26]);
							if (0 <= num27 && num27 < itemList.Param.Length)
							{
								processingFacilityManager.SetCompletionItem(itemList.Param[num27].ObjectName);
							}
						}
					}
				}
				else
				{
					processingFacilityManager.m_BuildingStartTime = long.Parse(array5[3]);
				}
			}
			catch (Exception)
			{
				processingFacilityManager.m_CookingStartTime = 0L;
				processingFacilityManager.SetBuildingCompletionFlag(true);
			}
			processingFacilityManager.StartSet();
		}
		PlayerController.SetFacilityCount(saveDataModel.facility.frame_count);
		try
		{
			Dictionary<int, TreeManager> dictionary2 = new Dictionary<int, TreeManager>();
			foreach (Transform item22 in GameController.sInstance.m_ValuableTreeBox.transform)
			{
				TreeManager component9 = item22.GetComponent<TreeManager>();
				dictionary2.Add(component9.m_ThisObjectManager.m_MapId, component9);
			}
			foreach (string item23 in saveDataModel.tree.tree_time)
			{
				TreeManager value = null;
				try
				{
					string[] array8 = item23.Split(',');
					int key2 = int.Parse(array8[0]);
					if (!dictionary2.TryGetValue(key2, out value))
					{
						continue;
					}
					value.m_HarvestCount = int.Parse(array8[1]);
					value.m_PlantTime = long.Parse(array8[2]);
					value.m_RemainingFruits = new int[8];
					if (array8.Length >= 11)
					{
						for (int num28 = 0; num28 < value.m_RemainingFruits.Length; num28++)
						{
							value.m_RemainingFruits[num28] = int.Parse(array8[3 + num28]);
						}
					}
					if (array8.Length >= 12)
					{
						value.m_EventFruitCount = int.Parse(array8[11]);
					}
				}
				catch (Exception message2)
				{
					if (value != null)
					{
						value.m_HarvestCount = 0;
						value.m_PlantTime = GameController.GetNowTime();
						value.m_RemainingFruits = new int[8];
						value.m_EventFruitCount = 0;
					}
					Debug.LogError(message2);
				}
			}
		}
		catch (Exception message3)
		{
			Debug.LogError(message3);
		}
		try
		{
			TreeManager.ReloadTreeList();
		}
		catch (Exception message4)
		{
			Debug.LogError(message4);
		}
		GameController.sInstance.m_RockStarUniqueId = saveDataModel.rockstar.rock_star_unique_id;
		foreach (Transform item24 in GameController.sInstance.m_StarRockBox.transform)
		{
			RockManager component10 = item24.GetComponent<RockManager>();
			ObjectManager obj = item24.GetComponent<ObjectManager>();
			if (!(component10 != null) || !(obj != null) || component10.m_RockType != RockManager.RockType.STAR)
			{
				continue;
			}
			IEnumerable<RockStarModel.RockStarData> enumerable = saveDataModel.rockstar.rock_star_list.Where((RockStarModel.RockStarData c) => c.mapId == obj.m_MapId).OfType<RockStarModel.RockStarData>();
			foreach (RockStarModel.RockStarData item25 in enumerable)
			{
				component10.m_RockStarId = item25.id;
				component10.m_IsBroken = item25.isBroken;
				component10.m_IsNetworkPresent = item25.isPresent;
				component10.m_RockStarItem = (ItemList)(int)Enum.ToObject(typeof(ItemList), item25.itemId);
				component10.m_RockStarItemCount = item25.itemCount;
			}
			component10.SettingRockStar();
		}
		foreach (int presentId in saveDataModel.present.presentIds)
		{
			PlayerController.AddPresentId(presentId);
		}
		FishingController.sInstance.m_RodList = new SortedDictionary<string, FishingModel.RodInfo>(saveDataModel.fishing.rod);
		FishingController.sInstance.m_FishingLevel = saveDataModel.fishing.level;
		FishingController.sInstance.m_FishingExp = saveDataModel.fishing.exp;
		if (GameController.IsExistItem(saveDataModel.fishing.useRod))
		{
			FishingController.sInstance.m_UsingRod = GameController.GetItemNameByName(saveDataModel.fishing.useRod);
		}
		else
		{
			FishingController.sInstance.m_UsingRod = ItemList.NONE;
		}
		FishingController.sInstance.SetSaveDataToBroken(long.Parse(saveDataModel.fishing.brokenInfo.extendStartTime), saveDataModel.fishing.brokenInfo.hasExtended);
		FishingController.ResumeRodRepaier();
		if (FishingController.IsRepairingRodExist())
		{
			FishingRodBox.SummonCat(true);
		}
		FishingController.sInstance.RAREFISH_LATEST_GET_TIME = saveDataModel.fishing.rareFishLastTime;
		FishingController.sInstance.m_FishRecordList = saveDataModel.fishing.record;
		FishingController.SetFishingEventModel(saveDataModel.fishing.fishevent);
		try
		{
			TutorialSaveManager.SetSaveData(saveDataModel.tutorial);
		}
		catch (Exception message5)
		{
			Debug.LogError(message5);
		}
		FriendIslandController.SetFriendIslandSaveData(saveDataModel.friendIsland);
		AchievementController.SetSaveData(saveDataModel.achievement);
		Singleton<GameService>.I.SetSaveData(saveDataModel.gameService);
		EventController.SetEventCurrencyModel(saveDataModel.eventCurrency);
		EventController.SetNewEventCurrencyModel(saveDataModel.newEventCurrency);
		EventController.ConvertRecord();
		FlowerPointEventController.I.m_SaveData = saveDataModel.flowerPointEvent;
		ExplorerPointEventController.I.m_SaveData = saveDataModel.explorerPointEvent;
		EventObjectsController.I.m_SaveData = saveDataModel.eventObjects;
		FunctionController.I.m_FunctionNoteSaveData = saveDataModel.functionNote;
		try
		{
			ExplorerController.sInstance.SetSaveDataToBroken(long.Parse(saveDataModel.explorer.brokenInfo.extendStartTime), saveDataModel.explorer.brokenInfo.hasExtended);
			ExplorerController.sInstance.SetSaveDataToExploring(saveDataModel.explorer.exploringInfo.item, saveDataModel.explorer.exploringInfo.time, saveDataModel.explorer.exploringInfo.deliverables, saveDataModel.explorer.exploringInfo.isExploring);
		}
		catch (Exception message6)
		{
			Debug.LogError(message6);
		}
		try
		{
			FisheryController.sInstance.SetSaveDataToBrokenInfo(long.Parse(saveDataModel.fishery.brokenInfo.extendStartTime), saveDataModel.fishery.brokenInfo.hasExtended);
			FisheryController.sInstance.SetSaveDataToBoatInfo(saveDataModel.fishery.fishingInfo.boat, new Dictionary<string, FisheryModel.BoatInfo>(saveDataModel.fishery.boat));
			FisheryController.sInstance.SetSaveDataToRouteInfo(new Dictionary<string, FisheryModel.RouteInfo>(saveDataModel.fishery.route));
			FisheryController.sInstance.SetSaveDataToFishing(saveDataModel.fishery.fishingInfo.boat, saveDataModel.fishery.fishingInfo.route, saveDataModel.fishery.fishingInfo.isFishing, saveDataModel.fishery.fishingInfo.startTime, saveDataModel.fishery.fishingInfo.richLevel);
		}
		catch (Exception message7)
		{
			Debug.LogError(message7);
		}
		ReportProgress("load",saveDataModel);
		LoadFinishFlag = true;
	}

	public static void Default()
	{
		SaveDataModel saveDataModel = new SaveDataModel();
		UserModel userModel = new UserModel();
		MapModel mapModel = new MapModel();
		OrderShopModel orderShopModel = new OrderShopModel();
		AkindoShopModel akindoShopModel = new AkindoShopModel();
		FieldModel fieldModel = new FieldModel();
		FlowerBedModel flowerBedModel = new FlowerBedModel();
		AnimalModel animalModel = new AnimalModel();
		AnimalShedModel animalShedModel = new AnimalShedModel();
		AmuseBuildingModel amuseBuildingModel = new AmuseBuildingModel();
		FacilityModel facilityModel = new FacilityModel();
		TreeModel treeModel = new TreeModel();
		ObjectModel objectModel = new ObjectModel();
		RockStarModel rockStarModel = new RockStarModel();
		PresentModel presentModel = new PresentModel();
		FishingModel fishingModel = new FishingModel();
		NewsModel newsModel = new NewsModel();
		EventCurrencyModel eventCurrencyModel = new EventCurrencyModel();
		NewEventCurrencyModel newEventCurrencyModel = new NewEventCurrencyModel();
		ExplorerModel explorerModel = new ExplorerModel();
		FisheryModel fisheryModel = new FisheryModel();
		userModel.id = -1;
		userModel.lv = 1;
		userModel.money = 500;
		userModel.rubies = PlayerController.StartingRubies(userModel.lv);
		userModel.name = string.Empty;
		userModel.exp = 0;
		userModel.next_exp = 0;
		userModel.all_cat = 3;
		for (int i = 0; i < userModel.itemcount.Length; i++)
		{
			userModel.itemcount[i] = 0;
		}
		userModel.delta_time = "0";
		userModel.starrock_create_time = "0";
		MapController.SetUpDefaultMap();
		for (int j = 0; j < MapController.m_MapGrid.Length; j++)
		{
			if (MapController.m_MapGrid[j].m_ObjectType == 0)
			{
				MapController.m_MapGrid[j].m_ObjectType = -1;
			}
		}
		mapModel.grid = new MapGridController[0];
		mapModel.grid2 = CreateGridSaveData();
		mapModel.extend_area = new List<int>();
		mapModel.extend_time = new List<string>();
		orderShopModel.max_shop_lv = -1;
		orderShopModel.special_order_visit_date = "-1";
		orderShopModel.wait_time_list = new List<string>();
		orderShopModel.visitor_data = new List<OrderShopModel.VisitorData>();
		orderShopModel.wft = new List<string>();
		orderShopModel.wfm = new List<string>();
		orderShopModel.funa = new List<OrderShopModel.Funa>();
		orderShopModel.wgt = new List<string>();
		orderShopModel.wgm = new List<string>();
		orderShopModel.gacha = new List<OrderShopModel.EventVisitor>();
		orderShopModel.wmt = new List<string>();
		orderShopModel.wmm = new List<string>();
		orderShopModel.mukku = new List<OrderShopModel.EventVisitor>();
		akindoShopModel.box_item_list = null;
		akindoShopModel.box_item_list2 = new Dictionary<int, int>();
		akindoShopModel.unlocked_shop_item_list = new List<int>();
		akindoShopModel.new_shop_item_list = new List<int>();
		fieldModel.map_id = new List<int>();
		fieldModel.time = new List<string>();
		fieldModel.item = new List<int>();
		flowerBedModel.map_id = new List<int>();
		flowerBedModel.time = new List<string>();
		flowerBedModel.item = new List<int>();
		flowerBedModel.rese = new List<int>();
		animalModel.time = new List<string>();
		animalShedModel.map_id = new List<int>();
		animalShedModel.id = new List<int>();
		animalShedModel.proper_id = new List<int>();
		amuseBuildingModel.data = new List<string>();
		facilityModel.time = new List<string>();
		facilityModel.item = new List<string>();
		for (int k = 0; k < facilityModel.frame_count.Length; k++)
		{
			facilityModel.frame_count[k] = 3;
		}
		treeModel.tree_time = new List<string>();
		objectModel.object_turn = new List<int>();
		objectModel.tile_turn = new List<int>();
		rockStarModel.rock_star_unique_id = 1;
		rockStarModel.rock_star_list = new List<RockStarModel.RockStarData>();
		presentModel.presentIds = new List<int>();
		newsModel.latestNewsId = 0;
		eventCurrencyModel.data = new Dictionary<int, int>();
		newEventCurrencyModel.data = new Dictionary<string, int>();
		fishingModel.rod = new Dictionary<string, FishingModel.RodInfo>();
		fishingModel.level = 1;
		fishingModel.exp = 0;
		fishingModel.useRod = string.Empty;
		fishingModel.brokenInfo = new FishingModel.BrokenInfo();
		fishingModel.rareFishLastTime = 0L;
		fishingModel.record = new Dictionary<string, FishingModel.FishRecord>();
		fishingModel.fishevent = new FishingModel.Event();
		explorerModel.exploringInfo = new ExplorerModel.ExploringInfo();
		explorerModel.brokenInfo = new ExplorerModel.BrokenInfo();
		fisheryModel.fishingInfo = new FisheryModel.FishingInfo();
		fisheryModel.brokenInfo = new FisheryModel.BrokenInfo();
		fisheryModel.boat = new Dictionary<string, FisheryModel.BoatInfo>();
		fisheryModel.route = new Dictionary<string, FisheryModel.RouteInfo>();
		saveDataModel.user = userModel;
		saveDataModel.map = mapModel;
		saveDataModel.ordershop = orderShopModel;
		saveDataModel.akindoshop = akindoShopModel;
		saveDataModel.field = fieldModel;
		saveDataModel.flowerBed = flowerBedModel;
		saveDataModel.animal = animalModel;
		saveDataModel.animalShed = animalShedModel;
		saveDataModel.facility = facilityModel;
		saveDataModel.tree = treeModel;
		saveDataModel.obj = objectModel;
		saveDataModel.rockstar = rockStarModel;
		saveDataModel.present = presentModel;
		saveDataModel.fishing = fishingModel;
		saveDataModel.friendIsland = new FriendIslandModel();
		saveDataModel.achievement = new AchievementSaveData();
		saveDataModel.gameService = new GameServiceModel();
		saveDataModel.version = Property.SAVE_DATA_VERSION;
		saveDataModel.eventCurrency = eventCurrencyModel;
		saveDataModel.newEventCurrency = newEventCurrencyModel;
		saveDataModel.flowerPointEvent = new FlowerPointEventSaveModel();
		saveDataModel.explorerPointEvent = new ExplorerPointEventSaveModel();
		saveDataModel.eventObjects = new EventObjectsSaveModel();
		saveDataModel.explorer = explorerModel;
		saveDataModel.functionNote = new FunctionNoteSaveModel();
		write(saveDataModel);
	}
}
