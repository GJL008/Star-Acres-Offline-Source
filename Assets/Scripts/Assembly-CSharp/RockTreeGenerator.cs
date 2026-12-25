using UnityEngine;

public class RockTreeGenerator : MonoBehaviour
{
	[SerializeField]
	private GameObject m_Rock;

	[SerializeField]
	private GameObject m_Tree1;

	[SerializeField]
	private GameObject m_Tree2;

	[SerializeField]
	private GameObject m_Tree3;

	[SerializeField]
	private int m_StartIndex = 960;

	[SerializeField]
	private int m_EndIndex = 1680;

	[SerializeField]
	private int m_StartX = 4;

	[SerializeField]
	private int m_XWeight = 2;

	[SerializeField]
	private int m_StartY = 31;

	[SerializeField]
	private int m_YWeight = 1;

	[SerializeField]
	private int m_TreeCount = 10;

	[SerializeField]
	private int m_RockCount = 10;

	public void GenerateRockTree()
	{
		for (int i = 0; i < m_TreeCount; i++)
		{
			int mapId = Random.Range(m_StartIndex, m_EndIndex);
			while (IsInvalidMapID(mapId))
			{
				mapId = Random.Range(m_StartIndex, m_EndIndex);
			}
			int height = 0;
			int width = 0;
			int num = Random.Range(0, 3);
			CalculateMapIdToPos(mapId, out height, out width);
			GameObject gameObject = null;
			switch (num)
			{
			case 0:
				gameObject = Object.Instantiate(m_Tree1);
				break;
			case 1:
				gameObject = Object.Instantiate(m_Tree2);
				break;
			default:
				gameObject = Object.Instantiate(m_Tree3);
				break;
			}
			gameObject.transform.parent = base.transform;
			gameObject.transform.name = gameObject.transform.name.Replace("(Clone)", string.Empty) + "_" + i;
			gameObject.transform.localPosition = new Vector3(width, height, height + 1);
		}
		for (int j = 0; j < m_RockCount; j++)
		{
			int mapId2 = Random.Range(m_StartIndex, m_EndIndex);
			while (IsInvalidMapID(mapId2))
			{
				mapId2 = Random.Range(m_StartIndex, m_EndIndex);
			}
			int height2 = 0;
			int width2 = 0;
			CalculateMapIdToPos(mapId2, out height2, out width2);
			GameObject gameObject2 = Object.Instantiate(m_Rock);
			gameObject2.transform.parent = base.transform;
			gameObject2.transform.name = gameObject2.transform.name.Replace("(Clone)", string.Empty) + "_" + j;
			gameObject2.transform.localPosition = new Vector3(width2, height2, height2 + 1);
		}
	}

	private bool IsInvalidMapID(int mapId)
	{
		int num = mapId - m_StartIndex;
		int num2 = num % 30;
		return num2 == 29;
	}

	private void CalculateMapIdToPos(int mapId, out int height, out int width)
	{
		int num = mapId - m_StartIndex;
		int num2 = num % 30;
		int num3 = num / 30;
		width = num2 * m_XWeight + num3 * m_XWeight + m_StartX;
		height = num2 * m_YWeight * -1 + num3 * m_YWeight + m_StartY;
	}

	private void Test()
	{
		int height = 0;
		int width = 0;
		CalculateMapIdToPos(960, out height, out width);
		if (height == 4 && width == 31)
		{
			Debug.Log("Success");
		}
		else
		{
			Debug.Log("Failed");
		}
		CalculateMapIdToPos(991, out height, out width);
		if (height == 8 && width == 31)
		{
			Debug.Log("Success");
		}
		else
		{
			Debug.Log("Failed");
		}
	}
}
