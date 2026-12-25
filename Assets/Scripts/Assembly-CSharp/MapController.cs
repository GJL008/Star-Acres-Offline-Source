using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class MapController : MonoBehaviour
{
	public enum MAP_DIRECTION
	{
		NONE = 0,
		LEFT_UP = 1,
		LEFT_DOWN = 2,
		RIGHT_UP = 3,
		RIGHT_DOWN = 4
	}

	public enum AREA
	{
		NONE = 0,
		COMPLETE = 1,
		ANOTHER = 2,
		SEA_SIDE = 3,
		RIVER_SIDE = 4,
		UPPER = 5,
		NUM = 6
	}

	public const int m_MaxMapColumn = 30;

	public const int m_MaxMapRow = 57;

	private const int HEIGHT_TO_RIVER = 12;

	private const int HEIGHT_TO_OTHER_SIDE = 15;

	private const int HEIGHT_TO_PRECIPICE = 29;

	private const int HEIGHT_ON_PRECIPICE = 32;

	private const int CATWALK_LEFT = 14;

	private const int CATWALK_RIGHT = 15;

	private const int EXTEND_BORDER_LEFT = 9;

	private const int EXTEND_BORDER_RIGHT = 21;

	private const int OPEN_PANEL_NUM = 2;

	private const int ROCKSTAR_POSITION = 764;

	public const int CLEAR_OBJ_ID = int.MinValue;

	private const float adjustEps = 0.15f;

	public static MapController sInstance;

	public GameObject m_GameObj;

	public static MapGridController[] m_MapGrid;

	public static List<int> m_EmptyMapId;

	public ExtendFieldManager[] m_KanbanList;

	public GameObject m_CompleteBridge;

	public ExtendFieldManager m_BrokenBridge;

	public GameObject m_CompleteStaircase;

	public ExtendFieldManager m_BrokenStaircase;

	public GameObject m_OverBridgeField;

	public GameObject LoadingCloud;

	[SerializeField]
	private GameObject slopePrefab;

	private Vector3 m_BushLineLeftDefPos = new Vector3(-13f, 5f, 0f);

	private Vector3 m_BushLineRightDefPos = new Vector3(-29.4f, 13.3f, 8f);

	private static HashSet<ItemList> fenceObjectTable;

	private static HashSet<ItemList> highFenceObjectTable;

	private static HashSet<ItemList> notJumpFenceObjectTable;

	private static readonly Vector3[] adjustOffsets;

	private bool complete;

	public static float progress;

	public static int loadCont;

	public static AREA area;

	public static bool editorFlag;

	static MapController()
	{
		m_MapGrid = new MapGridController[1710];
		fenceObjectTable = new HashSet<ItemList>();
		highFenceObjectTable = new HashSet<ItemList>();
		notJumpFenceObjectTable = new HashSet<ItemList>();
		adjustOffsets = new Vector3[4]
		{
			new Vector3(-0.15f, 0f, 0f),
			new Vector3(0f, -0.15f, -0.15f),
			new Vector3(0.15f, 0f, 0f),
			new Vector3(0f, 0.15f, 0.15f)
		};
		progress = 0f;
		loadCont = 0;
		area = AREA.SEA_SIDE;
		editorFlag = true;
		fenceObjectTable.Add(ItemList.HEDGE);
		fenceObjectTable.Add(ItemList.SMALLHEDGE);
		fenceObjectTable.Add(ItemList.WOODFENCE);
		fenceObjectTable.Add(ItemList.BLACKFENCE);
		fenceObjectTable.Add(ItemList.BROWNFENCE);
		fenceObjectTable.Add(ItemList.REDFENCE);
		fenceObjectTable.Add(ItemList.YELLOWFENCE);
		fenceObjectTable.Add(ItemList.BLUEFENCE);
		fenceObjectTable.Add(ItemList.PINKFENCE);
		fenceObjectTable.Add(ItemList.PURPLEFENCE);
		fenceObjectTable.Add(ItemList.DARKBLUEFENCE);
		fenceObjectTable.Add(ItemList.GREENFENCE);
		fenceObjectTable.Add(ItemList.ORANGEFENCE);
		fenceObjectTable.Add(ItemList.BRICKWALL);
		fenceObjectTable.Add(ItemList.IRONFENCEWHITE);
		fenceObjectTable.Add(ItemList.IRONFENCEBLACK);
		fenceObjectTable.Add(ItemList.IRONFENCEPINK);
		fenceObjectTable.Add(ItemList.BAMBOOFENCE);
		fenceObjectTable.Add(ItemList.LOGFENCE);
		fenceObjectTable.Add(ItemList.BRICKFLOWER);
		fenceObjectTable.Add(ItemList.SUNFLOWERBED);
		fenceObjectTable.Add(ItemList.STONEWALL);
		fenceObjectTable.Add(ItemList.GROUNDCHERRYFENCE);
		fenceObjectTable.Add(ItemList.HALLOWEENFENCE);
		fenceObjectTable.Add(ItemList.GOTHICFENCEWHITE);
		fenceObjectTable.Add(ItemList.GOTHICFENCEPINK);
		fenceObjectTable.Add(ItemList.GOTHICFENCEBROWN);
		fenceObjectTable.Add(ItemList.GOTHICFENCEDDARKBROWN);
		fenceObjectTable.Add(ItemList.PARKFENCEPINK);
		fenceObjectTable.Add(ItemList.PARKFENCERED);
		fenceObjectTable.Add(ItemList.PARKFENCEPURPLE);
		fenceObjectTable.Add(ItemList.PARKFENCEBLUE);
		fenceObjectTable.Add(ItemList.PARKFENCEGREEN);
		fenceObjectTable.Add(ItemList.PARKFENCEWHITE);
		fenceObjectTable.Add(ItemList.PYLONRED);
		fenceObjectTable.Add(ItemList.PYLONBLUE);
		fenceObjectTable.Add(ItemList.PYLONYELLOW);
		fenceObjectTable.Add(ItemList.PYLONWHITE);
		fenceObjectTable.Add(ItemList.COSMOSBED);
		fenceObjectTable.Add(ItemList.PENCILPFENCE);
		fenceObjectTable.Add(ItemList.CASTLEWALL);
		fenceObjectTable.Add(ItemList.IVYCOVEREDFENCE);
		fenceObjectTable.Add(ItemList.IVYCOVEREDBRICKWALL);
		fenceObjectTable.Add(ItemList.STARFENCE);
		fenceObjectTable.Add(ItemList.ILLUMINATIONFENCE);
		fenceObjectTable.Add(ItemList.CHRISTMASFENCE);
		fenceObjectTable.Add(ItemList.CHRISTMASFENCE2);
		fenceObjectTable.Add(ItemList.SNOWCRYSTALFENCE);
		fenceObjectTable.Add(ItemList.ALICEHEDGE);
		fenceObjectTable.Add(ItemList.CHRISTMASHEDGE);
		fenceObjectTable.Add(ItemList.CHRISTMASHEDGESMALL);
		fenceObjectTable.Add(ItemList.CARDSOLDIERSFENCE);
		fenceObjectTable.Add(ItemList.REDANDWHITECURTAIN);
		fenceObjectTable.Add(ItemList.SNOWHEDGE);
		fenceObjectTable.Add(ItemList.GARLANDFENCE);
		fenceObjectTable.Add(ItemList.CHOCOLATEFENCE);
		fenceObjectTable.Add(ItemList.HEARTSWEETSFENCE);
		fenceObjectTable.Add(ItemList.CANDYFENCE);
		fenceObjectTable.Add(ItemList.HEARTFENCE);
		fenceObjectTable.Add(ItemList.HEARTFENCEHOTPINK);
		fenceObjectTable.Add(ItemList.HEARTFENCEDEEPPINK);
		fenceObjectTable.Add(ItemList.HEARTFENCEORANGE);
		fenceObjectTable.Add(ItemList.HEARTFENCEBROWN);
		fenceObjectTable.Add(ItemList.HEARTFENCEDARKBROWN);
		fenceObjectTable.Add(ItemList.CAMELLIAHEDGE);
		fenceObjectTable.Add(ItemList.BAMBOOWALL);
		fenceObjectTable.Add(ItemList.TILEFENCE);
		fenceObjectTable.Add(ItemList.IVYBRAIDFENCE);
		fenceObjectTable.Add(ItemList.SCHOOLFENCE);
		fenceObjectTable.Add(ItemList.TULIPBED);
		fenceObjectTable.Add(ItemList.PLANTINGFENCE);
		fenceObjectTable.Add(ItemList.FLOWERFENCE);
		fenceObjectTable.Add(ItemList.FLOWERFENCEBIG);
		fenceObjectTable.Add(ItemList.PANSYFENCEMIX);
		fenceObjectTable.Add(ItemList.PANSYFENCEPURPLE);
		fenceObjectTable.Add(ItemList.PANSYFENCEYELLOW);
		fenceObjectTable.Add(ItemList.CLOVERFENCE);
		fenceObjectTable.Add(ItemList.KINDERGARDENFENCE);
		fenceObjectTable.Add(ItemList.HYDRANGEABLUE);
		fenceObjectTable.Add(ItemList.HYDRANGEAPINK);
		fenceObjectTable.Add(ItemList.RAINBOWFENCE);
		fenceObjectTable.Add(ItemList.STARFESFENCE);
		fenceObjectTable.Add(ItemList.PKIDSGACHAFENCE);
		fenceObjectTable.Add(ItemList.PKIDSMUKKUFENCE);
		highFenceObjectTable.Add(ItemList.HEDGE);
		highFenceObjectTable.Add(ItemList.STONEWALL);
		highFenceObjectTable.Add(ItemList.GOTHICFENCEWHITE);
		highFenceObjectTable.Add(ItemList.GOTHICFENCEPINK);
		highFenceObjectTable.Add(ItemList.GOTHICFENCEBROWN);
		highFenceObjectTable.Add(ItemList.GOTHICFENCEDDARKBROWN);
		highFenceObjectTable.Add(ItemList.CASTLEWALL);
		highFenceObjectTable.Add(ItemList.ILLUMINATIONFENCE);
		highFenceObjectTable.Add(ItemList.SNOWCRYSTALFENCE);
		highFenceObjectTable.Add(ItemList.ALICEHEDGE);
		highFenceObjectTable.Add(ItemList.CHRISTMASHEDGE);
		highFenceObjectTable.Add(ItemList.REDANDWHITECURTAIN);
		highFenceObjectTable.Add(ItemList.HEARTFENCE);
		highFenceObjectTable.Add(ItemList.HEARTFENCEHOTPINK);
		highFenceObjectTable.Add(ItemList.HEARTFENCEDEEPPINK);
		highFenceObjectTable.Add(ItemList.HEARTFENCEORANGE);
		highFenceObjectTable.Add(ItemList.HEARTFENCEBROWN);
		highFenceObjectTable.Add(ItemList.HEARTFENCEDARKBROWN);
		highFenceObjectTable.Add(ItemList.CAMELLIAHEDGE);
		highFenceObjectTable.Add(ItemList.BAMBOOWALL);
		highFenceObjectTable.Add(ItemList.TILEFENCE);
		highFenceObjectTable.Add(ItemList.SCHOOLFENCE);
		notJumpFenceObjectTable.Add(ItemList.ALICEHEDGE);
	}

	private void Awake()
	{
		sInstance = this;
		MapPointCreate();
	}

	public void MapPointCreate()
	{
		for (int i = 0; i < 57; i++)
		{
			for (int j = 0; j < 30; j++)
			{
				int num = j + i * 30;
				m_MapGrid[num] = new MapGridController();
				m_MapGrid[num].m_MapId = num;
				m_MapGrid[num].m_ObjectType = -1;
				m_MapGrid[num].m_TileType = -1;
				float num2 = (float)((i + j) * 2) - Mathf.Floor(15f) * 4f;
				float num3 = i - j;
				m_MapGrid[num].m_MapPoint = new Vector3(num2 + m_GameObj.transform.position.x, num3 + m_GameObj.transform.position.y, 0f);
				m_MapGrid[num].m_CharaWalkPoint = new Vector3(num2 + m_GameObj.transform.position.x - 2f, num3 + m_GameObj.transform.position.y, 0f);
			}
		}
	}

	public static string GetMapItemParamsToString()
	{
		string text = string.Empty;
		MapGridController[] mapGrid = m_MapGrid;
		foreach (MapGridController mapGridController in mapGrid)
		{
			if (mapGridController.m_ObjectType != -1)
			{
				string text2 = text;
				text = text2 + mapGridController.m_MapId + ":" + mapGridController.m_ObjectType + ",";
			}
		}
		if (text.Length > 0)
		{
			return text.Substring(0, text.Length - 1);
		}
		return null;
	}

	public static void SetNotGrid()
	{
		for (int i = 0; i < 57; i++)
		{
			m_MapGrid[(i + 1) * 30 - 1].m_ObjectType = -1005;
			m_MapGrid[(i + 1) * 30 - 1].m_TileType = -1100;
		}
		for (int j = 0; j < 30; j++)
		{
			m_MapGrid[1709 - j].m_ObjectType = -1005;
			m_MapGrid[1709 - j].m_TileType = -1100;
		}
	}

	public static void SetExtendView()
	{
		for (int i = 0; i < sInstance.m_KanbanList.Length; i++)
		{
			sInstance.m_KanbanList[i].ResetExtendField();
		}
		sInstance.m_BrokenBridge.ResetExtendField();
		sInstance.m_BrokenStaircase.ResetExtendField();
	}

	public static void SetUpDefaultMap()
	{
		for (int i = 0; i < 12; i++)
		{
			for (int j = 0; j < 30; j++)
			{
				int mapId = GetMapId(i, j);
				if (j == 14 || j == 15)
				{
					m_MapGrid[mapId].m_ObjectType = -1002;
					m_MapGrid[mapId].m_TileType = -1100;
				}
				if (9 < j && j < 21)
				{
					m_MapGrid[mapId].m_IsExtended = true;
					continue;
				}
				m_MapGrid[mapId].m_ObjectType = -1000;
				m_MapGrid[mapId].m_TileType = -1100;
			}
		}
		for (int k = 12; k < 57; k++)
		{
			for (int l = 0; l < 30; l++)
			{
				m_MapGrid[GetMapId(k, l)].m_ObjectType = -1000;
				m_MapGrid[GetMapId(k, l)].m_TileType = -1100;
			}
		}
		m_MapGrid[130].m_ObjectType = -1001;
		m_MapGrid[131].m_ObjectType = -1001;
		m_MapGrid[132].m_ObjectType = -1001;
		m_MapGrid[133].m_ObjectType = -1001;
		m_MapGrid[160].m_ObjectType = -1001;
		m_MapGrid[161].m_ObjectType = -1001;
		m_MapGrid[162].m_ObjectType = -1001;
		m_MapGrid[163].m_ObjectType = -1001;
		m_MapGrid[190].m_ObjectType = -1001;
		m_MapGrid[191].m_ObjectType = -1001;
		m_MapGrid[192].m_ObjectType = -1001;
		m_MapGrid[193].m_ObjectType = -1001;
		m_MapGrid[130].m_TileType = -1100;
		m_MapGrid[131].m_TileType = -1100;
		m_MapGrid[132].m_TileType = -1100;
		m_MapGrid[133].m_TileType = -1100;
		m_MapGrid[160].m_TileType = -1100;
		m_MapGrid[161].m_TileType = -1100;
		m_MapGrid[162].m_TileType = -1100;
		m_MapGrid[163].m_TileType = -1100;
		m_MapGrid[190].m_TileType = -1100;
		m_MapGrid[191].m_TileType = -1100;
		m_MapGrid[192].m_TileType = -1100;
		m_MapGrid[193].m_TileType = -1100;
		SetNotGrid();
		SetExtendView();
	}

	private void OpenAreaCheck(int mapId)
	{
		int objectType = m_MapGrid[mapId].m_ObjectType;
		m_MapGrid[mapId].m_IsExtended = true;
		switch (objectType)
		{
		case -1000:
			m_MapGrid[mapId].m_ObjectType = -1;
			m_MapGrid[mapId].m_TileType = -1;
			break;
		case 38:
		{
			foreach (Transform item in GameController.sInstance.m_RockBox.transform)
			{
				ObjectManager component5 = item.GetComponent<ObjectManager>();
				if (component5 != null && component5.m_MapId == mapId)
				{
					item.GetComponent<MeshCollider>().enabled = true;
					break;
				}
			}
			break;
		}
		case 40:
		case 41:
		case 42:
		{
			foreach (Transform item2 in GameController.sInstance.m_TreeBox.transform)
			{
				ObjectManager component4 = item2.GetComponent<ObjectManager>();
				if (component4 != null && component4.m_MapId == mapId)
				{
					item2.GetComponent<MeshCollider>().enabled = true;
					break;
				}
			}
			break;
		}
		case 223:
		{
			foreach (Transform item3 in GameController.sInstance.m_Game.transform)
			{
				ObjectManager component2 = item3.GetComponent<ObjectManager>();
				if (component2 != null && component2.m_MapId == mapId)
				{
					item3.GetComponent<MeshCollider>().enabled = true;
					m_MapGrid[mapId].m_TileType = -1;
					break;
				}
			}
			break;
		}
		case 43:
		{
			foreach (Transform item4 in GameController.sInstance.m_StarRockBox.transform)
			{
				ObjectManager component = item4.GetComponent<ObjectManager>();
				if (component != null && component.m_MapId == mapId)
				{
					item4.GetComponent<MeshCollider>().enabled = true;
					break;
				}
			}
			break;
		}
		case 377:
		{
			Transform transform4 = GameObject.Find("Game").transform.Find("GODDESSSTATUES");
			if (transform4 != null)
			{
				ObjectManager component3 = transform4.GetComponent<ObjectManager>();
				if (component3 != null && component3.m_MapId == mapId)
				{
					transform4.GetComponent<MeshCollider>().enabled = true;
					transform4.GetComponent<RockStarGenerator>().enabled = true;
					m_MapGrid[mapId].m_TileType = -1;
				}
			}
			break;
		}
		case 411:
		{
			Transform transform = GameObject.Find("Game").transform.Find("SLOPE");
			if (transform != null)
			{
				transform.GetComponent<Slope>().enabled = true;
			}
			if (m_MapGrid[mapId].m_TileType == -1)
			{
				m_MapGrid[mapId].m_TileType = -1100;
			}
			break;
		}
		}
	}

	public static void OpenArea0(int phase)
	{
		int num = 9 - phase * 2;
		for (int i = 0; i < 12; i++)
		{
			int num2 = 9;
			while (num < num2)
			{
				sInstance.OpenAreaCheck(GetMapId(i, num2));
				num2--;
			}
		}
	}

	public static void OpenArea1(int phase)
	{
		int num = 21 + phase * 2;
		for (int i = 0; i < 12; i++)
		{
			for (int j = 21; j < num; j++)
			{
				sInstance.OpenAreaCheck(GetMapId(i, j));
			}
		}
	}

	public static void OpenArea2(int phase)
	{
		int num = 9 - phase * 2;
		for (int i = 15; i < 29; i++)
		{
			int num2 = 9;
			while (num < num2)
			{
				sInstance.OpenAreaCheck(GetMapId(i, num2));
				num2--;
			}
		}
	}

	public static void OpenArea3(int phase)
	{
		int num = 21 + phase * 2;
		for (int i = 15; i < 29; i++)
		{
			for (int j = 21; j < num; j++)
			{
				sInstance.OpenAreaCheck(GetMapId(i, j));
			}
		}
	}

	public static void OpenArea4()
	{
		for (int i = 15; i < 29; i++)
		{
			for (int j = 10; j < 21; j++)
			{
				sInstance.OpenAreaCheck(GetMapId(i, j));
			}
		}
		m_MapGrid[374].m_ObjectType = -1003;
		m_MapGrid[374].m_TileType = -1100;
		m_MapGrid[374].m_ObjectId = 0;
		m_MapGrid[374].m_IsExtended = true;
		m_MapGrid[375].m_ObjectType = -1003;
		m_MapGrid[375].m_TileType = -1100;
		m_MapGrid[375].m_ObjectId = 1;
		m_MapGrid[375].m_IsExtended = true;
		m_MapGrid[404].m_ObjectType = -1003;
		m_MapGrid[404].m_TileType = -1100;
		m_MapGrid[404].m_ObjectId = 0;
		m_MapGrid[404].m_IsExtended = true;
		m_MapGrid[405].m_ObjectType = -1003;
		m_MapGrid[405].m_TileType = -1100;
		m_MapGrid[405].m_ObjectId = 1;
		m_MapGrid[405].m_IsExtended = true;
		m_MapGrid[434].m_ObjectType = -1003;
		m_MapGrid[434].m_TileType = -1100;
		m_MapGrid[434].m_ObjectId = 0;
		m_MapGrid[434].m_IsExtended = true;
		m_MapGrid[435].m_ObjectType = -1003;
		m_MapGrid[435].m_TileType = -1100;
		m_MapGrid[435].m_ObjectId = 1;
		m_MapGrid[435].m_IsExtended = true;
		for (int k = 15; k < 29; k++)
		{
			for (int l = 14; l < 16; l++)
			{
				int mapId = GetMapId(k, l);
				if (mapId != 764)
				{
					m_MapGrid[mapId].m_ObjectType = -1002;
					m_MapGrid[mapId].m_TileType = -1100;
				}
			}
		}
	}

	public static void InitCliffTop()
	{
		for (int i = 29; i < 56; i++)
		{
			for (int j = 0; j < 30; j++)
			{
				int mapId = GetMapId(i, j);
				m_MapGrid[mapId].m_ObjectType = -1000;
				m_MapGrid[mapId].m_TileType = -1100;
				m_MapGrid[mapId].m_IsExtended = false;
			}
		}
	}

	public static void PlantCliffTop()
	{
		List<KeyValuePair<string, GameObject>> itemPrefabList = GameController.sInstance.GetItemPrefabList();
		foreach (KeyValuePair<string, GameObject> item in itemPrefabList)
		{
			GameObject value = item.Value;
			int objectType = 0;
			List<int> list = new List<int>();
			switch (value.transform.name)
			{
			case "ROCK":
				objectType = 38;
				list.AddRange(new int[67]
				{
					963, 969, 991, 994, 1025, 1088, 1116, 1171, 1179, 1266,
					1299, 1353, 1380, 1384, 1387, 1471, 1503, 1506, 1530, 1534,
					1562, 1599, 1625, 1651, 1658, 1009, 1032, 1124, 1187, 1190,
					1211, 1271, 1309, 1362, 1395, 1399, 1451, 1458, 1513, 1575,
					1632, 1637, 980, 986, 1014, 1048, 1102, 1135, 1138, 1164,
					1227, 1281, 1314, 1348, 1376, 1402, 1434, 1438, 1496, 1522,
					1527, 1554, 1585, 1588, 1641, 1644, 1677
				});
				break;
			case "TREE1":
				objectType = 40;
				list.AddRange(new int[28]
				{
					984, 999, 1011, 1018, 1038, 1055, 1104, 1108, 1165, 1204,
					1206, 1389, 1391, 1397, 1436, 1459, 1462, 1528, 1551, 1569,
					1572, 1610, 1634, 1636, 1650, 1661, 1671, 1676
				});
				break;
			case "TREE2":
				objectType = 41;
				list.AddRange(new int[27]
				{
					961, 972, 993, 995, 1016, 1027, 1061, 1110, 1143, 1156,
					1160, 1192, 1197, 1249, 1310, 1378, 1382, 1385, 1404, 1424,
					1507, 1524, 1535, 1548, 1556, 1617, 1652
				});
				break;
			case "TREE3":
				objectType = 42;
				list.AddRange(new int[24]
				{
					1072, 1082, 1094, 1117, 1149, 1209, 1231, 1245, 1254, 1258,
					1272, 1335, 1350, 1357, 1372, 1470, 1473, 1482, 1509, 1515,
					1561, 1595, 1614, 1657
				});
				break;
			case "FLOWERPINK":
				objectType = 223;
				list.AddRange(new int[4] { 1004, 1033, 1035, 1064 });
				break;
			}
			for (int i = 0; i < list.Count; i++)
			{
				MapGridController mapGridController = m_MapGrid[list[i]];
				mapGridController.m_ObjectType = objectType;
				mapGridController.m_IsExtended = false;
			}
		}
	}

	public static void SetGoddessStatues()
	{
		GameObject itemPrefab = GameController.sInstance.GetItemPrefab("GODDESSSTATUES");
		if (itemPrefab.transform.name == "GODDESSSTATUES")
		{
			MapGridController mapGridController = m_MapGrid[GameController.GODDESSSTATUES_MAP_ID];
			mapGridController.m_ObjectType = 377;
			mapGridController.m_TileType = -1100;
			mapGridController.m_IsExtended = false;
		}
	}

	public static void SetSlope()
	{
		int mapId = GetMapId(30, 15);
		m_MapGrid[mapId].m_ObjectType = 411;
		m_MapGrid[mapId].m_TileType = -1100;
		m_MapGrid[mapId].m_IsExtended = false;
	}

	public static void OpenArea5()
	{
		for (int i = 32; i < 56; i++)
		{
			for (int j = 10; j < 21; j++)
			{
				sInstance.OpenAreaCheck(GetMapId(i, j));
			}
		}
		int mapId = GetMapId(30, 15);
		m_MapGrid[mapId].m_ObjectType = 411;
		if (m_MapGrid[mapId].m_TileType == -1100)
		{
			m_MapGrid[mapId].m_TileType = -1100;
		}
		m_MapGrid[mapId].m_IsExtended = true;
		sInstance.OpenAreaCheck(mapId);
	}

	public static void OpenArea9(int phase)
	{
		int num = 9 - phase * 2;
		for (int i = 32; i < 56; i++)
		{
			int num2 = 9;
			while (num < num2)
			{
				sInstance.OpenAreaCheck(GetMapId(i, num2));
				num2--;
			}
		}
	}

	public static void OpenArea10(int phase)
	{
		int num = 21 + phase * 2;
		for (int i = 32; i < 56; i++)
		{
			for (int j = 21; j < num; j++)
			{
				sInstance.OpenAreaCheck(GetMapId(i, j));
			}
		}
	}

	public static void SetEmptyMapId()
	{
		if (m_EmptyMapId == null)
		{
			m_EmptyMapId = new List<int>();
		}
		m_EmptyMapId.Clear();
		int[] array = new int[10] { 189, 218, 219, 220, 221, 247, 248, 249, 250, 278 };
		int num = 0;
		for (int i = 0; i < m_MapGrid.Length; i++)
		{
			if (num < array.Length && array[num] == i)
			{
				num++;
			}
			else if (m_MapGrid[i].m_ObjectType == -1 && m_MapGrid[i].m_TileType == -1)
			{
				m_EmptyMapId.Add(m_MapGrid[i].m_MapId);
			}
		}
	}

	public static List<int> GetEmptyMapId()
	{
		return m_EmptyMapId;
	}

	public static List<int> GetEmptyMapIdForTile(int mapId = -1)
	{
		if (mapId == -1)
		{
			return new List<int>();
		}
		List<int> list = new List<int>();
		if (mapId + 30 < 1710 && m_MapGrid[mapId + 30].m_TileType == -1)
		{
			list.Add(mapId + 30);
		}
		if ((mapId + 1) % 30 != 0 && m_MapGrid[mapId + 1].m_TileType == -1)
		{
			list.Add(mapId + 1);
		}
		if (0 < mapId - 30 && m_MapGrid[mapId - 30].m_TileType == -1)
		{
			list.Add(mapId - 30);
		}
		if (mapId % 30 != 0 && m_MapGrid[mapId - 1].m_TileType == -1)
		{
			list.Add(mapId - 1);
		}
		return list;
	}

	public static List<int> GetEmptyMapIdForDecoparts(int mapId = -1)
	{
		if (mapId == -1)
		{
			return new List<int>();
		}
		List<int> list = new List<int>();
		if (mapId + 30 < 1710 && m_MapGrid[mapId + 30].m_ObjectType == -1)
		{
			list.Add(mapId + 30);
		}
		if ((mapId + 1) % 30 != 0 && m_MapGrid[mapId + 1].m_ObjectType == -1)
		{
			list.Add(mapId + 1);
		}
		if (0 < mapId - 30 && m_MapGrid[mapId - 30].m_ObjectType == -1)
		{
			list.Add(mapId - 30);
		}
		if (mapId % 30 != 0 && m_MapGrid[mapId - 1].m_ObjectType == -1)
		{
			list.Add(mapId - 1);
		}
		return list;
	}

	public static DIRECTION GetSameMapIdForDecoparts(int mapId, int objectType)
	{
		DIRECTION dIRECTION = DIRECTION.NONE;
		if (mapId + 30 < 1710 && m_MapGrid[mapId + 30].m_ObjectType == objectType)
		{
			dIRECTION |= DIRECTION.RIGHT_UP;
		}
		if ((mapId + 1) % 30 != 0 && m_MapGrid[mapId + 1].m_ObjectType == objectType)
		{
			dIRECTION |= DIRECTION.RIGHT_DOWN;
		}
		if (0 <= mapId - 30 && m_MapGrid[mapId - 30].m_ObjectType == objectType)
		{
			dIRECTION |= DIRECTION.LEFT_DOWN;
		}
		if (mapId % 30 != 0 && m_MapGrid[mapId - 1].m_ObjectType == objectType)
		{
			dIRECTION |= DIRECTION.LEFT_UP;
		}
		return dIRECTION;
	}

	public static bool IsSameObjectTypeUnder(int mapId, int objectType)
	{
		if (mapId % 30 <= 30 && m_MapGrid[mapId - 30 + 1].m_ObjectType == objectType)
		{
			return true;
		}
		return false;
	}

	public int GetLvOfExtendedField()
	{
		int num = 0;
		for (int i = 0; i < m_KanbanList.Length; i++)
		{
			if (m_KanbanList[i].HasAllExtended())
			{
				num++;
			}
		}
		if (m_CompleteBridge.gameObject.activeSelf)
		{
			num++;
		}
		return num;
	}

	public bool HasExtendedArea(int areaID)
	{
		return m_KanbanList[areaID].HasAllExtended();
	}

	private static int[] _GetGridOffsets()
	{
		int num = 30;
		int num2 = num + num;
		int num3 = num + num + num;
		return new int[16]
		{
			0,
			-1,
			num - 1,
			num,
			-2,
			num - 2,
			num2 - 2,
			num2 - 1,
			num2,
			-3,
			num - 3,
			num2 - 3,
			num3 - 3,
			num3 - 2,
			num3 - 1,
			num3
		};
	}

	public static void SetObjectType(int gridId, int size, int objectType, ObjectManager obj, string objName = "", ItemList item = ItemList.NONE, bool isTile = false)
	{
		int[] array = _GetGridOffsets();
		MapGridController[] mapGrid = m_MapGrid;
		bool flag = false;
		bool flag2 = false;
		if (obj != null)
		{
			isTile = obj.GetComponent<DecoPartTile>() != null;
			flag = obj.GetComponent<RockManager>() != null;
			flag2 = obj.GetComponent<ObstacleTreeManager>() != null;
			if (string.IsNullOrEmpty(objName))
			{
				objName = obj.name;
			}
			if (item == ItemList.NONE)
			{
				item = obj.m_Item;
			}
		}
		size *= size;
		if (objectType == -1)
		{
			for (int i = 0; i < size; i++)
			{
				int num = gridId + array[i];
				if (!isTile)
				{
					mapGrid[num].m_ObjectType = -1;
					mapGrid[num].m_ObjectId = int.MinValue;
					switch (objName)
					{
					case "FIELD":
					case "CHICKENCOOP":
					case "APIARY":
					case "COWPASTURE":
					case "PIGPEN":
					case "FLOWERBED":
						mapGrid[num].m_TileType = -1;
						break;
					}
					if (MapDefaultTypes.m_FirstGround.ContainsKey(num))
					{
						mapGrid[num].m_ObjectType = MapDefaultTypes.m_FirstGround[num];
					}
					if (sInstance.m_BrokenStaircase.HasOpenedBridge() && MapDefaultTypes.m_SecondGround.ContainsKey(num))
					{
						mapGrid[num].m_ObjectType = MapDefaultTypes.m_SecondGround[num];
					}
					if (sInstance.m_BrokenStaircase.HasOpenedStaircase() && MapDefaultTypes.m_ThirdGround.ContainsKey(num))
					{
						mapGrid[num].m_ObjectType = MapDefaultTypes.m_ThirdGround[num];
					}
					if (mapGrid[num].m_TileType == -1 && MAP_ID.IsSystemGrid(mapGrid[num].m_ObjectType))
					{
						mapGrid[num].m_TileType = -1100;
					}
				}
				else
				{
					mapGrid[num].m_TileType = -1;
					if (MAP_ID.IsSystemGrid(mapGrid[num].m_ObjectType))
					{
						mapGrid[num].m_TileType = -1100;
					}
				}
				if (flag || flag2)
				{
					switch (item)
					{
					case ItemList.ROCK:
					case ItemList.TREE1:
					case ItemList.TREE2:
					case ItemList.TREE3:
						mapGrid[num].m_TileType = -1;
						break;
					}
				}
			}
		}
		else if (!isTile)
		{
			int objectId = Random.Range(-2147483647, int.MaxValue);
			mapGrid[gridId].m_ObjectType = objectType;
			mapGrid[gridId].m_ObjectId = objectId;
			switch (objName)
			{
			case "FLOWERBED":
			case "FIELD":
			case "CHICKENCOOP":
			case "APIARY":
			case "COWPASTURE":
			case "PIGPEN":
				mapGrid[gridId].m_TileType = -1100;
				break;
			}
			if (flag || flag2)
			{
				switch (objName)
				{
				case "ROCK":
				case "TREE1":
				case "TREE2":
				case "TREE3":
					mapGrid[gridId].m_TileType = -1100;
					break;
				}
			}
			RemoveMole(gridId);
			for (int j = 1; j < size; j++)
			{
				int num2 = gridId + array[j];
				mapGrid[num2].m_ObjectType = -objectType;
				mapGrid[num2].m_ObjectId = objectId;
				switch (objName)
				{
				case "FIELD":
				case "CHICKENCOOP":
				case "APIARY":
				case "COWPASTURE":
				case "PIGPEN":
				case "FLOWERBED":
					mapGrid[num2].m_TileType = -1100;
					break;
				}
				RemoveMole(num2);
			}
		}
		else
		{
			mapGrid[gridId].m_TileType = objectType;
		}
	}

	public static bool IsSpaced(int gridId, int size, ObjectManager obj)
	{
		int[] array = _GetGridOffsets();
		size *= size;
		MapGridController[] mapGrid = m_MapGrid;
		DecoPartTile component = obj.GetComponent<DecoPartTile>();
		bool flag = false;
		switch (obj.name)
		{
		case "FIELD":
		case "CHICKENCOOP":
		case "APIARY":
		case "COWPASTURE":
		case "PIGPEN":
		case "FLOWERBED":
			flag = true;
			break;
		}
		if (component == null)
		{
			for (int i = 0; i < size; i++)
			{
				if (flag && mapGrid[gridId + array[i]].m_TileType != -1)
				{
					return false;
				}
				if (gridId + array[i] < 0 || mapGrid.Length < gridId + array[i] || mapGrid[gridId + array[i]].m_ObjectType != -1)
				{
					return false;
				}
			}
			return true;
		}
		for (int j = 0; j < size; j++)
		{
			if (gridId + array[j] < 0 || mapGrid.Length < gridId + array[j] || mapGrid[gridId + array[j]].m_TileType != -1)
			{
				return false;
			}
		}
		return true;
	}

	public static bool IsRoadObject(ItemList type)
	{
		return false;
	}

	public static bool IsThroughObjectType(int type)
	{
		type = Mathf.Abs(type);
		return type == Mathf.Abs(-1) || type == Mathf.Abs(-1002) || IsRoadObject((ItemList)type);
	}

	public static bool IsThroughObject(MapGridController grid)
	{
		if (!grid.m_IsExtended)
		{
			return false;
		}
		if (grid.m_ObjectType == 411)
		{
			return false;
		}
		return IsThroughObjectType(grid.m_ObjectType);
	}

	public static bool IsFenceObject(int id)
	{
		return fenceObjectTable.Contains((ItemList)id);
	}

	public static bool IsHighFenceObject(int id)
	{
		return highFenceObjectTable.Contains((ItemList)id);
	}

	public static bool IsNotJumpFenceObject(int id)
	{
		return notJumpFenceObjectTable.Contains((ItemList)id);
	}

	public static bool IsFenceObject(MapGridController grid)
	{
		return grid != null && IsFenceObject(grid.m_ObjectType);
	}

	public static bool IsHighFenceObject(MapGridController grid)
	{
		return grid != null && IsHighFenceObject(grid.m_ObjectType);
	}

	public static bool IsNotJumpFenceObject(MapGridController grid)
	{
		return grid != null && IsNotJumpFenceObject(grid.m_ObjectType);
	}

	public static bool IsThroughObject(MapGridController a, MapGridController b)
	{
		bool jump;
		bool highcost;
		return IsThroughObject(a, b, out jump, out highcost);
	}

	public static bool IsThroughObject(MapGridController a, MapGridController b, out bool jump, out bool highcost)
	{
		if (a == null && b == null)
		{
			jump = false;
			highcost = false;
			return false;
		}
		if (a != null && b != null)
		{
			int objectType = a.m_ObjectType;
			int objectType2 = b.m_ObjectType;
			if (objectType == -1003 && objectType2 == -1003)
			{
				jump = false;
				highcost = false;
				return a.m_ObjectId != b.m_ObjectId;
			}
			if ((objectType == -1003 && objectType2 == -1002) || (objectType2 == -1003 && objectType == -1002))
			{
				jump = false;
				highcost = false;
				return true;
			}
			if ((objectType == -1003 && objectType2 == -1000) || (objectType == -1000 && objectType2 == -1003))
			{
				jump = false;
				highcost = false;
				return false;
			}
			if (!a.m_IsExtended && !b.m_IsExtended)
			{
				jump = false;
				highcost = false;
				return false;
			}
			if (objectType == 411 || objectType2 == 411)
			{
				jump = false;
				highcost = false;
				return false;
			}
			int num = Mathf.Abs(objectType);
			int num2 = Mathf.Abs(objectType2);
			if (num == num2)
			{
				jump = IsFenceObject(num);
				highcost = IsNotJumpFenceObject(num);
				if (a.m_ObjectId == b.m_ObjectId && !IsThroughObjectType(num))
				{
					return false;
				}
			}
			else
			{
				jump = false;
				highcost = false;
			}
		}
		else
		{
			MapGridController mapGridController = ((a == null) ? b : a);
			jump = false;
			highcost = false;
			if (mapGridController.m_ObjectType == -1000 || !mapGridController.m_IsExtended)
			{
				return false;
			}
		}
		return true;
	}

	public static Vector2Int GetCoordinateByMapId(int mapId)
	{
		return new Vector2Int(mapId % 30, mapId / 30);
	}

	public static int GetMapId(Vector2Int p)
	{
		return p.x + p.y * 30;
	}

	public static MapGridController GetGrid(Vector2Int p)
	{
		if (!Inside(p))
		{
			return null;
		}
		return m_MapGrid[GetMapId(p)];
	}

	public static MapGridController GetGrid(Vector3 p)
	{
		int num = _GetMapId(p);
		if (num < 0)
		{
			return null;
		}
		return m_MapGrid[num];
	}

	public static bool Inside(Vector2Int v)
	{
		int num = 30;
		int num2 = 57;
		return 0 <= v.x && v.x < num && 0 <= v.y && v.y < num2;
	}

	public static Vector2 WorldPosition2GridPosition(Vector2 p)
	{
		p -= new Vector2(-62f, 0f);
		Vector2 rhs = new Vector2(0.25f, -0.5f);
		return new Vector2(y: Vector2.Dot(p, new Vector2(0.25f, 0.5f)), x: Vector2.Dot(p, rhs));
	}

	public static bool Inside(Vector2 p)
	{
		p = WorldPosition2GridPosition(p);
		float num = 0.1f;
		return 0f - num <= p.x && p.x <= 30f + num && 0f - num <= p.y && p.y <= 57f + num;
	}

	public static bool IsMovable(int cur, int next, out bool jump, out bool higtcost)
	{
		MapGridController[] mapGrid = m_MapGrid;
		int num = 30;
		int num2 = mapGrid.Length;
		if ((uint)cur >= num2 || (uint)next >= num2)
		{
			jump = false;
			higtcost = false;
			return false;
		}
		int num3 = next - cur;
		int num4 = num3 / (num - 1);
		int num5 = num3 - num4 * num;
		if ((cur % num == 0 && num5 < 0) || ((cur + 1) % num == 0 && num5 > 0))
		{
			jump = false;
			higtcost = false;
			return false;
		}
		if (Mathf.Abs(num5) + Mathf.Abs(num4) == 1)
		{
			int num6 = -num4 + num5;
			int num7 = num5 + num4;
			int num8 = cur + ((num6 < 0) ? (-1) : 0) + ((num7 < 0) ? (-num) : 0);
			int num9 = num8 - num5 * num + num4;
			MapGridController a = (((uint)num8 >= num2) ? null : mapGrid[num8]);
			MapGridController b = (((uint)num9 >= num2) ? null : mapGrid[num9]);
			if (!IsThroughObject(a, b, out jump, out higtcost))
			{
				return false;
			}
		}
		else
		{
			jump = false;
			higtcost = false;
			int num10 = ((num5 <= 0) ? (-1) : 0) + ((num4 <= 0) ? (-num) : 0);
			if (!IsThroughObject(mapGrid[cur + num10]))
			{
				return false;
			}
		}
		return true;
	}

	public static Vector3 GetPositionByMapID(int mapid)
	{
		return m_MapGrid[mapid].m_MapPoint;
	}

	public static Vector3 GetPosition(Vector2Int p)
	{
		return GetPositionByMapID(GetMapId(p));
	}

	public static Vector3 GetCharaWalkPositionByMapID(int mapid)
	{
		return CharacterStateBase.NormalizePosition(m_MapGrid[mapid].m_CharaWalkPoint);
	}

	public static int Position2NearMapId(Vector3 pos)
	{
		Vector2 lhs = pos;
		lhs -= new Vector2(-64f, 0f);
		Vector2 rhs = new Vector2(0.25f, -0.5f);
		Vector2 rhs2 = new Vector2(0.25f, 0.5f);
		int value = Mathf.FloorToInt(Vector2.Dot(lhs, rhs));
		int value2 = Mathf.FloorToInt(Vector2.Dot(lhs, rhs2));
		value = Mathf.Clamp(value, 0, 29);
		value2 = Mathf.Clamp(value2, 0, 56);
		return GetMapId(value2, value);
	}

	public static int[] GetUniqueGrid(Vector3 p, Vector3[] offsets)
	{
		List<int> list = new List<int>();
		foreach (Vector3 vector in offsets)
		{
			int item = _GetMapId(p + vector);
			if (list.IndexOf(item) == -1)
			{
				list.Add(item);
			}
		}
		return list.ToArray();
	}

	public static int[] GetAdjustGrid(Vector3 p)
	{
		return GetUniqueGrid(p, adjustOffsets);
	}

	public Dictionary<MAP_DIRECTION, int> GetNeighborEmptyMapId(bool isTile, int mapId)
	{
		List<int> list = ((!isTile) ? GetEmptyMapIdForDecoparts(mapId) : GetEmptyMapIdForTile(mapId));
		Dictionary<MAP_DIRECTION, int> dictionary = new Dictionary<MAP_DIRECTION, int>();
		if (mapId + 30 < 1710 && list.Contains(mapId + 30))
		{
			dictionary.Add(MAP_DIRECTION.RIGHT_UP, mapId + 30);
		}
		if ((mapId + 1) % 30 != 0 && list.Contains(mapId + 1))
		{
			dictionary.Add(MAP_DIRECTION.RIGHT_DOWN, mapId + 1);
		}
		if (0 < mapId - 30 && list.Contains(mapId - 30))
		{
			dictionary.Add(MAP_DIRECTION.LEFT_DOWN, mapId - 30);
		}
		if (mapId % 30 != 0 && list.Contains(mapId - 1))
		{
			dictionary.Add(MAP_DIRECTION.LEFT_UP, mapId - 1);
		}
		return dictionary;
	}

	private MAP_DIRECTION GetDirection(int beforeMapId, int currentMapId)
	{
		if (beforeMapId == currentMapId - 1)
		{
			return MAP_DIRECTION.RIGHT_DOWN;
		}
		if (beforeMapId == currentMapId + 30)
		{
			return MAP_DIRECTION.LEFT_DOWN;
		}
		if (beforeMapId == currentMapId - 30)
		{
			return MAP_DIRECTION.RIGHT_UP;
		}
		if (beforeMapId == currentMapId + 1)
		{
			return MAP_DIRECTION.LEFT_UP;
		}
		return MAP_DIRECTION.NONE;
	}

	public int GetSuccessionNextMapId(bool isTile, int beforeMapId, int currentMapId)
	{
		MAP_DIRECTION direction = GetDirection(beforeMapId, currentMapId);
		int result = -1;
		Dictionary<MAP_DIRECTION, int> neighborEmptyMapId = GetNeighborEmptyMapId(isTile, currentMapId);
		if (direction != MAP_DIRECTION.NONE && neighborEmptyMapId.ContainsKey(direction))
		{
			result = neighborEmptyMapId[direction];
		}
		else if (0 < neighborEmptyMapId.Count)
		{
			result = neighborEmptyMapId.First().Value;
		}
		return result;
	}

	private static int _GetMapId(Vector3 p)
	{
		Vector2 vector = WorldPosition2GridPosition(p);
		int num = 30;
		int num2 = Mathf.FloorToInt(vector.x);
		int num3 = Mathf.FloorToInt(vector.y);
		return (!Inside(new Vector2Int(num2, num3))) ? (-1) : (num2 + num3 * num);
	}

	public static int GetNearMapId(Vector3 p)
	{
		Vector2 vector = WorldPosition2GridPosition(p);
		int num = Mathf.Clamp(Mathf.FloorToInt(vector.x + 0.5f), 0, 29);
		int num2 = Mathf.Clamp(Mathf.FloorToInt(vector.y + 0.5f), 0, 56);
		return num + num2 * 30;
	}

	public static void RemoveMole(int mapId)
	{
		foreach (Transform item in AnimalController.sInstance.m_MoleBox)
		{
			MoleAnimationManager component = item.GetComponent<MoleAnimationManager>();
			if (component != null && component.m_MapId == mapId)
			{
				Object.Destroy(component.gameObject);
			}
		}
	}

	private static int GetMapId(int heightIndex, int widthIndex)
	{
		return widthIndex + heightIndex * 30;
	}

	public static bool IsNecessaryExtension()
	{
		return m_MapGrid[870].m_ObjectType == -1005 && m_MapGrid[899].m_ObjectType == -1005;
	}

	public static bool IsSetUp(ItemList item)
	{
		MapGridController[] mapGrid = m_MapGrid;
		foreach (MapGridController mapGridController in mapGrid)
		{
			if (mapGridController.m_ObjectType == (int)item || mapGridController.m_TileType == (int)item)
			{
				return true;
			}
		}
		return false;
	}

	public static AREA GetArea(int mapid)
	{
		if (mapid >= 0 && mapid <= 359)
		{
			return AREA.SEA_SIDE;
		}
		if (mapid >= 360 && mapid <= 869)
		{
			return AREA.RIVER_SIDE;
		}
		if (mapid >= 870 && mapid <= 1709)
		{
			return AREA.UPPER;
		}
		return AREA.ANOTHER;
	}

	private void Update()
	{
	}
}
