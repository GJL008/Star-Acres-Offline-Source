using System;
using System.Collections.Generic;
using UnityEngine;

public class BushGenerator : MonoBehaviour
{
	public enum Type
	{
		WEEDS4 = 0,
		WEEDS5 = 1
	}

	[Serializable]
	public class BushWeeds
	{
		public List<Type> type;

		public List<Vector3> position;

		public List<Vector3> rotation;
	}

	private static string PREFAB_NAME = "BushGenerator";

	private static int LEFT_LINE_COUNT = 5;

	private static int RIGHT_LINE_COUNT = 4;

	private static int HEIGHT_OFFSET = 1;

	private static int WIDTH_OFFSET = 2;

	private static List<int> ROCK = new List<int>
	{
		963, 969, 991, 994, 1025, 1088, 1116, 1171, 1179, 1266,
		1299, 1353, 1380, 1384, 1387, 1471, 1503, 1506, 1530, 1534,
		1562, 1599, 1625, 1651, 1658, 1009, 1032, 1124, 1187, 1190,
		1211, 1271, 1309, 1362, 1395, 1399, 1451, 1458, 1513, 1575,
		1632, 1637, 980, 986, 1014, 1048, 1102, 1135, 1138, 1164,
		1227, 1281, 1314, 1348, 1376, 1402, 1434, 1438, 1496, 1522,
		1527, 1554, 1585, 1588, 1641, 1644, 1677
	};

	private static List<int> TREE1 = new List<int>
	{
		984, 999, 1011, 1018, 1038, 1055, 1104, 1108, 1165, 1204,
		1206, 1389, 1391, 1397, 1436, 1459, 1462, 1528, 1551, 1569,
		1572, 1610, 1634, 1636, 1650, 1661, 1671, 1676
	};

	private static List<int> TREE2 = new List<int>
	{
		961, 972, 993, 995, 1016, 1027, 1061, 1110, 1143, 1156,
		1160, 1192, 1197, 1249, 1310, 1378, 1382, 1385, 1404, 1424,
		1507, 1524, 1535, 1548, 1556, 1617, 1652
	};

	private static List<int> TREE3 = new List<int>
	{
		1072, 1082, 1094, 1117, 1149, 1209, 1231, 1245, 1254, 1258,
		1272, 1335, 1350, 1357, 1372, 1470, 1473, 1482, 1509, 1515,
		1561, 1595, 1614, 1657
	};

	[SerializeField]
	private int m_Height = 24;

	[SerializeField]
	private int m_LeftStartIndex = 25;

	[SerializeField]
	private int m_RightStartIndex = 30;

	[SerializeField]
	private Vector2 m_StartPosLeft = Vector2.zero;

	[SerializeField]
	private Vector2 m_StartPosRight = Vector2.zero;

	[SerializeField]
	private GameObject m_Bush1;

	[SerializeField]
	private GameObject m_Bush2;

	[SerializeField]
	private GameObject m_Bush3;

	[SerializeField]
	private GameObject m_FieldRock;

	[SerializeField]
	private GameObject m_FieldTree1;

	[SerializeField]
	private GameObject m_FieldTree2;

	[SerializeField]
	private GameObject m_FieldTree3;

	[SerializeField]
	private GameObject m_Collider;

	[SerializeField]
	private BoxCollider m_ColliderBox;

	[SerializeField]
	private GameObject m_BushListLastLeft;

	[SerializeField]
	private Vector3 m_BushListLastLeftPos;

	[SerializeField]
	private GameObject m_BushListLastRight;

	[SerializeField]
	private Vector3 m_BushListLastRightPos;

	[SerializeField]
	private GameObject m_BushWeeds4;

	[SerializeField]
	private GameObject m_BushWeeds5;

	[SerializeField]
	private List<BushWeeds> m_BushWeeds = new List<BushWeeds>();

	public void GenerateBush()
	{
		GenerateLeft();
		GenerateRight();
	}

	private void GenerateLeft()
	{
		for (int i = 0; i < LEFT_LINE_COUNT; i++)
		{
			GameObject gameObject = new GameObject();
			gameObject.name = "BushList" + (i + m_LeftStartIndex);
			gameObject.transform.parent = base.transform;
			gameObject.transform.localPosition = Vector3.zero;
			for (int j = 0; j < m_Height; j++)
			{
				GameObject gameObject2 = null;
				int item = 969 + i * -2 + j * 30;
				gameObject2 = ((!ROCK.Contains(item)) ? ((!TREE1.Contains(item)) ? ((!TREE2.Contains(item)) ? ((!TREE3.Contains(item)) ? _GenerateBush(i) : _GenerateFieldTree3(i)) : _GenerateFieldTree2(i)) : _GenerateFieldTree1(i)) : _GenerateFieldRock(i));
				gameObject2.transform.parent = gameObject.transform;
				float x = m_StartPosLeft.x + (float)(i * -2 * WIDTH_OFFSET) + (float)(j * WIDTH_OFFSET);
				float num = m_StartPosLeft.y + (float)(i * 2 * HEIGHT_OFFSET) + (float)(j * HEIGHT_OFFSET);
				float z = num + 1f;
				gameObject2.transform.localPosition = new Vector3(x, num, z);
				gameObject2.name = gameObject2.name.Replace("(Clone)", string.Empty);
			}
			for (int k = 0; k < m_Height; k++)
			{
				GameObject gameObject3 = null;
				int item2 = 968 + i * -2 + k * 30;
				gameObject3 = ((!ROCK.Contains(item2)) ? ((!TREE1.Contains(item2)) ? ((!TREE2.Contains(item2)) ? ((!TREE3.Contains(item2)) ? _GenerateBush(i) : _GenerateFieldTree3(i)) : _GenerateFieldTree2(i)) : _GenerateFieldTree1(i)) : _GenerateFieldRock(i));
				gameObject3.transform.parent = gameObject.transform;
				float x2 = m_StartPosLeft.x + (float)((i * -2 - 1) * WIDTH_OFFSET) + (float)(k * WIDTH_OFFSET);
				float num2 = m_StartPosLeft.y + (float)((i * 2 + 1) * HEIGHT_OFFSET) + (float)(k * HEIGHT_OFFSET);
				float z2 = num2 + 1f;
				gameObject3.transform.localPosition = new Vector3(x2, num2, z2);
				gameObject3.name = gameObject3.name.Replace("(Clone)", string.Empty);
			}
			GameObject gameObject4 = UnityEngine.Object.Instantiate(m_Collider);
			gameObject4.transform.parent = gameObject.transform;
			float x3 = m_StartPosLeft.x + (float)m_Height + (float)(i * -2 * WIDTH_OFFSET);
			float y = m_StartPosLeft.y + (float)(m_Height / 2 + HEIGHT_OFFSET * 2) + (float)(i * 2 * HEIGHT_OFFSET);
			gameObject4.transform.localPosition = new Vector3(x3, y, 0f);
			gameObject4.name = gameObject4.name.Replace("(Clone)", string.Empty);
			BoxCollider component = gameObject4.GetComponent<BoxCollider>();
			component.size = new Vector3((float)m_Height * 2.33f, 4f, 10f);
			if (i == LEFT_LINE_COUNT - 1)
			{
				GameObject gameObject5 = UnityEngine.Object.Instantiate(m_BushListLastLeft);
				gameObject5.transform.parent = gameObject.transform;
				gameObject5.transform.localPosition = m_BushListLastLeftPos;
				gameObject5.name = "BushListLast";
			}
			BushWeeds bushWeeds = m_BushWeeds[i];
			for (int l = 0; l < bushWeeds.type.Count; l++)
			{
				GameObject gameObject6 = null;
				switch (bushWeeds.type[l])
				{
				case Type.WEEDS4:
					gameObject6 = UnityEngine.Object.Instantiate(m_BushWeeds4);
					break;
				case Type.WEEDS5:
					gameObject6 = UnityEngine.Object.Instantiate(m_BushWeeds5);
					break;
				}
				gameObject6.transform.parent = gameObject.transform;
				gameObject6.transform.localPosition = bushWeeds.position[l];
				gameObject6.transform.localRotation = Quaternion.Euler(bushWeeds.rotation[l]);
				gameObject6.transform.name = "BushWeeds";
			}
		}
	}

	private void GenerateRight()
	{
		for (int i = 0; i < RIGHT_LINE_COUNT; i++)
		{
			GameObject gameObject = new GameObject();
			gameObject.name = "BushList" + (i + m_RightStartIndex);
			gameObject.transform.parent = base.transform;
			gameObject.transform.localPosition = Vector3.zero;
			for (int j = 0; j < m_Height; j++)
			{
				GameObject gameObject2 = null;
				int item = 981 + i * 2 + j * 30;
				gameObject2 = ((!ROCK.Contains(item)) ? ((!TREE1.Contains(item)) ? ((!TREE2.Contains(item)) ? ((!TREE3.Contains(item)) ? _GenerateBush(i) : _GenerateFieldTree3(i)) : _GenerateFieldTree2(i)) : _GenerateFieldTree1(i)) : _GenerateFieldRock(i));
				gameObject2.transform.parent = gameObject.transform;
				float x = m_StartPosRight.x + (float)(i * 2 * WIDTH_OFFSET) + (float)(j * WIDTH_OFFSET);
				float num = m_StartPosRight.y + (float)(i * -2 * HEIGHT_OFFSET) + (float)(j * HEIGHT_OFFSET);
				float z = num + 1f;
				gameObject2.transform.localPosition = new Vector3(x, num, z);
				gameObject2.name = gameObject2.name.Replace("(Clone)", string.Empty);
			}
			for (int k = 0; k < m_Height; k++)
			{
				GameObject gameObject3 = null;
				int item2 = 982 + i * 2 + k * 30;
				gameObject3 = ((!ROCK.Contains(item2)) ? ((!TREE1.Contains(item2)) ? ((!TREE2.Contains(item2)) ? ((!TREE3.Contains(item2)) ? _GenerateBush(i) : _GenerateFieldTree3(i)) : _GenerateFieldTree2(i)) : _GenerateFieldTree1(i)) : _GenerateFieldRock(i));
				gameObject3.transform.parent = gameObject.transform;
				float num2 = m_StartPosRight.x + (float)((i * 2 + 1) * WIDTH_OFFSET) + (float)(k * WIDTH_OFFSET);
				float num3 = m_StartPosRight.y + (float)((i * -2 - 1) * HEIGHT_OFFSET) + (float)(k * HEIGHT_OFFSET);
				float z2 = num3 + 1f;
				Debug.Log(num2 + " " + num3);
				gameObject3.transform.localPosition = new Vector3(num2, num3, z2);
				gameObject3.name = gameObject3.name.Replace("(Clone)", string.Empty);
			}
			GameObject gameObject4 = UnityEngine.Object.Instantiate(m_Collider);
			gameObject4.transform.parent = gameObject.transform;
			float x2 = m_StartPosRight.x + (float)m_Height + (float)(i * 2 * WIDTH_OFFSET) + (float)WIDTH_OFFSET;
			float y = m_StartPosRight.y + (float)(m_Height / 2 + HEIGHT_OFFSET * 2) + (float)(i * -2 * HEIGHT_OFFSET) - (float)HEIGHT_OFFSET;
			gameObject4.transform.localPosition = new Vector3(x2, y, 0f);
			gameObject4.name = gameObject4.name.Replace("(Clone)", string.Empty);
			BoxCollider component = gameObject4.GetComponent<BoxCollider>();
			component.size = new Vector3((float)m_Height * 2.33f, 4f, 10f);
			if (i == RIGHT_LINE_COUNT - 1)
			{
				GameObject gameObject5 = UnityEngine.Object.Instantiate(m_BushListLastRight);
				gameObject5.transform.parent = gameObject.transform;
				gameObject5.transform.localPosition = m_BushListLastRightPos;
				gameObject5.name = "BushListLast";
			}
			BushWeeds bushWeeds = m_BushWeeds[i + LEFT_LINE_COUNT];
			for (int l = 0; l < bushWeeds.type.Count; l++)
			{
				GameObject gameObject6 = null;
				switch (bushWeeds.type[l])
				{
				case Type.WEEDS4:
					gameObject6 = UnityEngine.Object.Instantiate(m_BushWeeds4);
					break;
				case Type.WEEDS5:
					gameObject6 = UnityEngine.Object.Instantiate(m_BushWeeds5);
					break;
				}
				gameObject6.transform.parent = gameObject.transform;
				gameObject6.transform.localPosition = bushWeeds.position[l];
				gameObject6.transform.localRotation = Quaternion.Euler(bushWeeds.rotation[l]);
				gameObject6.transform.name = "BushWeeds";
			}
		}
	}

	private GameObject _GenerateBush(int index)
	{
		GameObject gameObject = null;
		switch (UnityEngine.Random.Range(0, 3))
		{
		case 0:
			gameObject = UnityEngine.Object.Instantiate(m_Bush1);
			break;
		case 1:
			gameObject = UnityEngine.Object.Instantiate(m_Bush2);
			break;
		case 2:
			gameObject = UnityEngine.Object.Instantiate(m_Bush3);
			break;
		}
		if (index == 0)
		{
			exSprite component = gameObject.GetComponent<exSprite>();
			component.color = Color.white;
		}
		return gameObject;
	}

	private GameObject GenerateTree()
	{
		GameObject result = null;
		switch (UnityEngine.Random.Range(0, 3))
		{
		case 0:
			result = UnityEngine.Object.Instantiate(m_FieldTree1);
			break;
		case 1:
			result = UnityEngine.Object.Instantiate(m_FieldTree2);
			break;
		case 2:
			result = UnityEngine.Object.Instantiate(m_FieldTree3);
			break;
		}
		return result;
	}

	private GameObject _GenerateFieldRock(int index)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(m_FieldRock);
		if (index == 0)
		{
			foreach (Transform item in gameObject.transform)
			{
				exSprite component = item.GetComponent<exSprite>();
				component.color = Color.white;
			}
		}
		return gameObject;
	}

	private GameObject _GenerateFieldTree1(int index)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(m_FieldTree1);
		if (index == 0)
		{
			foreach (Transform item in gameObject.transform)
			{
				exSprite component = item.GetComponent<exSprite>();
				component.color = Color.white;
			}
		}
		return gameObject;
	}

	private GameObject _GenerateFieldTree2(int index)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(m_FieldTree2);
		if (index == 0)
		{
			foreach (Transform item in gameObject.transform)
			{
				exSprite component = item.GetComponent<exSprite>();
				component.color = Color.white;
			}
		}
		return gameObject;
	}

	private GameObject _GenerateFieldTree3(int index)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(m_FieldTree3);
		if (index == 0)
		{
			foreach (Transform item in gameObject.transform)
			{
				exSprite component = item.GetComponent<exSprite>();
				component.color = Color.white;
			}
		}
		return gameObject;
	}
}
