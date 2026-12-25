using System.Collections.Generic;
using UnityEngine;

public class PopUpPositionSetter : MonoBehaviour
{
	public exSprite[] m_Icons;

	public exSprite m_Bg;

	private static int ITEM_COUNT_OVER_THREEE_LINE = 5;

	private static int ITEM_COUNT_OVER_TWO_LINE = 2;

	private static int ITEM_COUNT_OVER_ONE_LINE = 1;

	private Dictionary<int, Vector2> m_BgScales = new Dictionary<int, Vector2>
	{
		{
			0,
			new Vector2(1f, 1f)
		},
		{
			1,
			new Vector2(1.5f, 1.5f)
		},
		{
			2,
			new Vector2(2f, 2f)
		}
	};

	private Dictionary<int, Vector3[]> m_IconPositions = new Dictionary<int, Vector3[]>
	{
		{
			0,
			new Vector3[2]
			{
				new Vector3(-100f, 200f, -1f),
				new Vector3(-225f, 100f, -1f)
			}
		},
		{
			1,
			new Vector3[5]
			{
				new Vector3(-100f, 275f, -1f),
				new Vector3(-230f, 200f, -1f),
				new Vector3(-330f, 90f, -1f),
				new Vector3(-240f, 330f, -1f),
				new Vector3(-360f, 215f, -1f)
			}
		},
		{
			2,
			new Vector3[11]
			{
				new Vector3(-75f, 360f, -1f),
				new Vector3(-180f, 315f, -1f),
				new Vector3(-280f, 240f, -1f),
				new Vector3(-390f, 170f, -1f),
				new Vector3(-460f, 85f, -1f),
				new Vector3(-120f, 465f, -1f),
				new Vector3(-245f, 405f, -1f),
				new Vector3(-345f, 345f, -1f),
				new Vector3(-445f, 270f, -1f),
				new Vector3(-545f, 185f, -1f),
				new Vector3(-215f, 510f, -1f)
			}
		}
	};

	public void SetPopUpIcon(int iconCount)
	{
		int lineCount = GetLineCount(iconCount);
		m_Bg.gameObject.SetActive(true);
		m_Bg.scale = m_BgScales[lineCount - 1];
		int num = 0;
		exSprite[] icons = m_Icons;
		foreach (exSprite exSprite2 in icons)
		{
			if (num < iconCount)
			{
				exSprite2.gameObject.SetActive(true);
				exSprite2.transform.localScale = Vector3.one;
				exSprite2.transform.localPosition = m_IconPositions[lineCount - 1][num];
			}
			else
			{
				exSprite2.gameObject.SetActive(false);
			}
			num++;
		}
	}

	private int GetLineCount(int iconCount)
	{
		if (iconCount > ITEM_COUNT_OVER_THREEE_LINE)
		{
			return 3;
		}
		if (iconCount > ITEM_COUNT_OVER_TWO_LINE)
		{
			return 2;
		}
		return 1;
	}
}
