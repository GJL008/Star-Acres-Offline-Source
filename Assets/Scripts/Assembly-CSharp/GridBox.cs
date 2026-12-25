using UnityEngine;

public class GridBox : MonoBehaviour
{
	[SerializeField]
	private GameObject mapGridParts;

	[SerializeField]
	private int width = 30;

	[SerializeField]
	private int height = 63;

	private int DEFAULT_START_POS_X = -60;

	private int DEFAULT_START_POS_Y;

	private int m_WidthWeight = 2;

	private int m_HeightWeight = -1;

	public void GenerateGrid()
	{
		int num = 0;
		for (int i = 0; i < height; i++)
		{
			Vector2 vector = new Vector2(DEFAULT_START_POS_X + i * m_WidthWeight, DEFAULT_START_POS_Y + i * m_HeightWeight * -1);
			for (int j = 0; j < width; j++)
			{
				GameObject gameObject = Object.Instantiate(mapGridParts);
				gameObject.transform.parent = base.transform;
				gameObject.transform.localPosition = new Vector3(vector.x + (float)(m_WidthWeight * j), vector.y + (float)(m_HeightWeight * j), (float)num / 100f);
				MapGridParts component = gameObject.GetComponent<MapGridParts>();
				component.SetText(num.ToString());
				num++;
			}
		}
	}
}
