using System;

[Serializable]
public class SaveDataModel
{
	public UserModel user = new UserModel();

	public MapModel map = new MapModel();

	public OrderShopModel ordershop = new OrderShopModel();

	public AkindoShopModel akindoshop = new AkindoShopModel();

	public FieldModel field = new FieldModel();

	public FlowerBedModel flowerBed = new FlowerBedModel();

	public AnimalModel animal = new AnimalModel();

	public AnimalShedModel animalShed = new AnimalShedModel();

	public FacilityModel facility = new FacilityModel();

	public AmuseBuildingModel amuse = new AmuseBuildingModel();

	public TreeModel tree = new TreeModel();

	public ObjectModel obj = new ObjectModel();

	public RockStarModel rockstar = new RockStarModel();

	public bool quitForceDisposition;

	public TutorialModel tutorial = new TutorialModel();

	public PresentModel present = new PresentModel();

	public NewsModel news = new NewsModel();

	public FriendIslandModel friendIsland = new FriendIslandModel();

	public FishingModel fishing = new FishingModel();

	public AchievementSaveData achievement = new AchievementSaveData();

	public GameServiceModel gameService = new GameServiceModel();

	public NyankoModel nyanko = new NyankoModel();

	public int version;

	public EventCurrencyModel eventCurrency = new EventCurrencyModel();

	public NewEventCurrencyModel newEventCurrency = new NewEventCurrencyModel();

	public FlowerPointEventSaveModel flowerPointEvent = new FlowerPointEventSaveModel();

	public ExplorerPointEventSaveModel explorerPointEvent = new ExplorerPointEventSaveModel();

	public EventObjectsSaveModel eventObjects = new EventObjectsSaveModel();

	public ExplorerModel explorer = new ExplorerModel();

	public FisheryModel fishery = new FisheryModel();

	public FunctionNoteSaveModel functionNote = new FunctionNoteSaveModel();
}
