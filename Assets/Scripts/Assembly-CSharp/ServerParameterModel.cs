using System;
using System.Collections.Generic;

[Serializable]
public class ServerParameterModel : BaseModel<ServerParameterModel>
{
	public class LotItem
	{
		public int itemId;

		public int count;

		public float rate;
	}

	public int RareFishInterval;

	public List<LotItem> LotItemList;

	public float LotRate_1;

	public float LotRate_2;

	public bool IS_CAMPAIGN;

	public float TIME_REMAINING;

	public float LEVEL_ENABLE_TO_PARTICIPATE_CAMPAIGN = 10f;

	public float MIN_RATE;

	public float MAX_RATE;

	public bool IS_FISHING_CAMPAIGN;

	public int FISHING_EVENT_VERSION = 1;

	public float FISHING_EVENT_TIME_REMAINING;

	public int[] FISHING_EVENT_AIM_VALUE_ARRAY = new int[5] { 1000000000, 0, 0, 0, 0 };

	public bool IS_ACTIVE_NEW_YEAR_DECOPARTS;

	public bool IS_ACTIVE_SNOOPY_DECOPARTS;

	public float SNOOPY_DECOPARTS_TIME_REMAINING;

	public string SNOOPY_DECOPARTS_END_DATE = string.Empty;

	public List<CampaignDecoPartsModel> SNOOPY_DECOPARTS_ITEM_LIST;

	public bool IS_SNOOPY_COIN_CAMPAIGN;

	public int SNOOPY_COIN_CAMPAIGN_ID;

	public float SNOOPY_COIN_CAMPAIGN_TIME_REMAINING;

	public List<CampaignDecoPartsModel> SNOOPY_COIN_CAMPAIGN_ITEM_LIST;

	public bool IS_ACTIVE_FUNASSYI_DECOPARTS;

	public float FUNASSYI_DECOPARTS_TIME_REMAINING;

	public string FUNASSYI_DECOPARTS_END_DATE = string.Empty;

	public List<CampaignDecoPartsModel> FUNASSYI_DECOPARTS_ITEM_LIST;

	public bool IS_ACTIVE_CAMPAIGN_DECOPARTS;

	public string CAMPAIGN_DECOPARTS_NAME = string.Empty;

	public float CAMPAIGN_DECOPARTS_TIME_REMAINING;

	public List<ShopDecoPartsModel> CAMPAIGN_DECOPARTS_ITEM_LIST;

	public float PEARTREE_BEAR_PEARFUNASSYI_RATE;

	public List<DropPerItemModel> PEARTREE_BEAR_PEARFUNASSYI_TYPE_RATE;

	public float FUNASSYIMOLE_APPER_RATE;

	public int MAX_FUNASSYIMOLE_COUNT;

	public int MAX_FUNASSYIMOLE_COUNT_IN_TERM;

	public int FUNASSYIMOLE_REAPPER_TIME;

	public float FUNASSYIMOLE_DROP_PEARFUNASSYI_RATE;

	public List<DropPerItemModel> FUNASSYIMOLE_DROP_PEARFUNASSYI_TYPE_RATE;

	public float FUNASSYIBIGMOLE_APPER_RATE;

	public int FUNASSYIBIGMOLE_PEARFUNASSYI_RATIO;

	public int FUNASSYIBIGMOLE_MAX_COUNT;

	public List<DropPerItemModel> FUNASSYIBIGMOLE_DROP_PEARFUNASSYI_TYPE_RATE;

	public float ORDER_PEARFUNASSYI_RATE;

	public List<DropPerItemModel> ORDER_PEARFUNASSYI_TYPE_RATE;

	public bool IS_ORDER_REWARD_BONUS_EVENT;

	public float ORDER_REWARD_BONUS_EVENT_REMAINING;

	public List<OrderItemModel> ORDER_REWARD_BONUS_TARGET_ITEMS;

	public float ORDER_SEED_RATE = FlowerBedSettings.ORDER_SEED_RATE;

	public List<DropPerItemModel> ORDER_SEED_TYPE_RATE;

	public float NORMAL_MOLE_SEED_RATE = FlowerBedSettings.NORMAL_MOLE_SEED_RATE;

	public List<DropPerItemModel> NORMAL_MOLE_PARAM;

	public int BIG_MOLE_SEED_RATIO = FlowerBedSettings.BIG_MOLE_SEED_RATIO;

	public int BIG_MOLE_MAX_COUNT = FlowerBedSettings.BIG_MOLE_MAX_COUNT;

	public List<DropPerItemModel> BIG_MOLE_PARAM;

	public float NORMAL_CRAB_SEED_RATE = FlowerBedSettings.NORMAL_CRAB_SEED_RATE;

	public List<DropPerItemModel> NORMAL_CRAB_PARAM;

	public int BIG_CRAB_SEED_RATIO = FlowerBedSettings.BIG_CRAB_SEED_RATIO;

	public int BIG_CRAB_MAX_COUNT = FlowerBedSettings.BIG_CRAB_MAX_COUNT;

	public List<DropPerItemModel> BIG_CRAB_PARAM;

	public float BUTTERFLY_APPER_RATE = FlowerBedSettings.BUTTERFLY_APPER_RATE;

	public List<DropPerItemModel> NORMAL_BUTTERFLY_PARAM;

	public int BUTTERFLY_APPER_SEED_COUNT = FlowerBedSettings.BUTTERFLY_APPER_SEED_COUNT;

	public int MAX_BUTTERFLY_COUNT = FlowerBedSettings.MAX_BUTTERFLY_COUNT;

	public int MAX_BUTTERFLY_COUNT_IN_TERM = FlowerBedSettings.MAX_BUTTERFLY_COUNT_IN_TERM;

	public int BUTTERFLY_REAPPER_TIME = FlowerBedSettings.BUTTERFLY_REAPPER_TIME;

	public List<FlowerPopRateModel> FLOWER_POP_RATE;

	public int DROP_TIMBER_COUNT = ExplorerParameterSettings.DROP_TIMBER_COUNT;

	public List<ExplorerParameterServerModel> EXPLORING_MIN_DELIVERABLES_AT_ONE_TIME;

	public List<ExplorerParameterServerModel> EXPLORING_MAX_DELIVERABLES_AT_ONE_TIME;

	public List<ExplorerParameterServerModel> EXPLORING_TIME;

	public List<MineralPopRateModel> MINERAL_POP_RATE;

	public float ORDER_SCOOP_RATE = ExplorerParameterSettings.ORDER_SCOOP_RATE;

	public List<DropPerItemModel> ORDER_SCOOP_TYPE_RATE;

	public float FISHERY_RICH_RATE = FisherySettings.FISHERY_RICH_RATE;

	public float FISHERY_RICH_RATE_1 = FisherySettings.FISHERY_RICH_RATE_1;

	public float FISHERY_RICH_RATE_2 = FisherySettings.FISHERY_RICH_RATE_2;

	public float FISHERY_RICH_RATE_3 = FisherySettings.FISHERY_RICH_RATE_3;

	public float FISHERY_EXP_RATE = FisherySettings.FISHERY_EXP_RATE;

	public List<FisheryBoatParamSettingsModel> FISHERY_BOAT_PARAMS;

	public List<FisheryRouteParamSettingsModel> FISHERY_ROUTE_PARAMS;

	public List<FisheryResultParamSettingsModel> FISHERY_RESULT_PARAMS;

	public float ORDER_PKIDSCOIN_RATE;

	public List<DropPerItemModel> ORDER_PKIDSCOIN_TYPE_RATE;

	public List<ShopDecoPartsModel> SHOP_DECOPARTS;

	public List<BuyableAccessoryListModel> SHOP_ACCESSORY;

	public List<AccessoryRecommendShelfModel> ACCESSORY_RECOMMEND_SPACE;

	public List<AccessoryHeadShelfModel> ACCESSORY_HEAD_SPACE;

	public List<AccessoryBodyShelfModel> ACCESSORY_BODY_SPACE;

	public bool IS_SHOW_ACCESSORY_NEWS;

	public FlowerPointEventModel FLOWER_POINT_EVENT = new FlowerPointEventModel();

	public ExplorerPointEventModel EXPLORER_POINT_EVENT = new ExplorerPointEventModel();

	public FunassyiOrderEventModel FUNASSYI_ORDER_EVENT = new FunassyiOrderEventModel();

	public FunassyiPearEventModel FUNASSYI_PEAR_EVENT = new FunassyiPearEventModel();

	public PKidsOrderEventModel PKIDS_ORDER_EVENT = new PKidsOrderEventModel();

	public PKidsCoinEventModel PKIDS_COIN_EVENT = new PKidsCoinEventModel();

	public bool IS_EVENT_BOARD_ENABLE;

	public bool IS_EVENT_BALLOON_ENABLE;

	public static List<LotItem> GetDefaultItemList()
	{
		List<LotItem> list = new List<LotItem>();
		list.Add(new LotItem
		{
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 1,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 2,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 3,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 4,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 5,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 6,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 7,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 8,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 9,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 403,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 404,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 500,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 501,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 502,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 503,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 504,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 505,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 506,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 511,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 512,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 513,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 514,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 515,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 516,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 517,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 518,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 519,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 520,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 521,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 522,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 523,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 524,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 525,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 526,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 527,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 528,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 529,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 530,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 531,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 532,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 533,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 534,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 535,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 536,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 537,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 538,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 539,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 540,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 541,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 542,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 543,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 544,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 545,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 546,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 547,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 548,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 549,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 550,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 551,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 552,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 553,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 554,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 555,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 556,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 557,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 558,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 559,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 560,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 561,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 820,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 821,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 822,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 823,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 830,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 831,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 832,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 837,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 838,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 839,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 840,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 841,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 848,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 849,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 850,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 851,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 852,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 853,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 856,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 857,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 858,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 859,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 895,
			count = 3,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 896,
			count = 3,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 897,
			count = 3,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 898,
			count = 3,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 899,
			count = 3,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 922,
			count = 3,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 923,
			count = 3,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 924,
			count = 3,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 932,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 933,
			count = 1,
			rate = 1f
		});
		list.Add(new LotItem
		{
			itemId = 934,
			count = 1,
			rate = 1f
		});
		return list;
	}
}
