using System.Collections;
using UnityEngine;

public class Tester : MonoBehaviour
{
	public static Tester sInstance;

	public int m_MapColumn;

	public int m_MapRow;

	public Vector2[] m_MapPoint;

	private GameObject[] m_BgList;

	public GameObject m_Bg;

	public GameObject m_MapDirectory;

	private void Awake()
	{
		sInstance = this;
	}

	private void Start()
	{
		Application.targetFrameRate = 30;
		m_MapPoint = new Vector2[m_MapColumn * m_MapRow];
		m_BgList = new GameObject[m_MapColumn * m_MapRow];
		MapPointCreate();
	}

	private void Update()
	{
	}

	public void MapPointCreate()
	{
		for (int i = 0; i < m_MapColumn; i++)
		{
			for (int j = 0; j < m_MapRow; j++)
			{
				if (i == 1 || j == 1 || i == m_MapColumn - 2 || j == m_MapColumn - 2)
				{
					float x = (float)(i + j) * Mathf.Sqrt(3f) / 2f;
					float y = (float)(i - j) * 0.5f;
					m_MapPoint[j + i * m_MapRow] = new Vector2(x, y);
					StartCoroutine(Test2(i, j));
				}
			}
		}
	}

	public static void CharaRandomWake()
	{
	}

	private IEnumerator Test2(int i, int j)
	{
		yield return new WaitForSeconds(1f);
		m_BgList[j + i * m_MapRow] = Object.Instantiate(m_Bg);
		m_BgList[j + i * m_MapRow].transform.localPosition = new Vector3(m_MapPoint[j + i * m_MapRow].x, m_MapPoint[j + i * m_MapRow].y, 0f);
		m_BgList[j + i * m_MapRow].transform.parent = m_MapDirectory.transform;
		m_BgList[j + i * m_MapRow].transform.name = "MapChip" + (j + i * m_MapRow);
	}
}
