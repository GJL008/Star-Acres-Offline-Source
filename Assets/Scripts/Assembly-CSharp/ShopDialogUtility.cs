using System.Collections.Generic;
using UnityEngine;

public class ShopDialogUtility
{
	private static readonly Dictionary<int, Vector3> m_PricePosition = new Dictionary<int, Vector3>
	{
		{
			1,
			new Vector3(-15f, 0f, -1f)
		},
		{
			2,
			new Vector3(-25f, 0f, -1f)
		},
		{
			3,
			new Vector3(-45f, 0f, -1f)
		},
		{
			4,
			new Vector3(-60f, 0f, -1f)
		},
		{
			5,
			new Vector3(-70f, 0f, -1f)
		},
		{
			6,
			new Vector3(-85f, 0f, -1f)
		},
		{
			7,
			new Vector3(-100f, 0f, -1f)
		},
		{
			8,
			new Vector3(-100f, 0f, -1f)
		}
	};

	private static readonly Dictionary<int, int> m_PriceTagWidth = new Dictionary<int, int>
	{
		{ 1, 200 },
		{ 2, 200 },
		{ 3, 200 },
		{ 4, 200 },
		{ 5, 200 },
		{ 6, 220 },
		{ 7, 240 },
		{ 8, 240 }
	};

	public static Vector3 GetPriceIconPosition(int digit)
	{
		if (m_PricePosition.ContainsKey(digit))
		{
			return m_PricePosition[digit];
		}
		return new Vector3(999f, 999f, 999f);
	}

	public static int GetPriceTagWidth(int digit)
	{
		if (m_PriceTagWidth.ContainsKey(digit))
		{
			return m_PriceTagWidth[digit];
		}
		return 0;
	}
}
