using System.Collections.Generic;
using UnityEngine;

public class AddPointManager : MonoBehaviour
{
	private static AddPointManager sInstance;

	private bool beforeMoving;

	[SerializeField]
	private float addCoinPoint;

	[SerializeField]
	private float addExpPoint;

	public static float CoinPoint
	{
		get
		{
			return 0f;
		}
	}

	public static float ExpPoint
	{
		get
		{
			return 0f;
		}
	}

	private void Awake()
	{
		sInstance = this;
	}

	public static void CountAddPointDecoparts()
	{
		if (sInstance != null)
		{
			sInstance._UpdateAddPointCount();
		}
	}

	private bool _IsMoving()
	{
		AssistButtons assistButtons = AssistButtons.sInstance;
		return assistButtons != null && assistButtons.TargetObject != null;
	}

	private void Update()
	{
		bool flag = _IsMoving();
		if (beforeMoving != flag && !flag)
		{
			_UpdateAddPointCount();
		}
		beforeMoving = flag;
	}

	private void _UpdateAddPointCount()
	{
		float num = 0f;
		float num2 = 0f;
		HashSet<int> hashSet = new HashSet<int>();
		ItemListParam.InnerClass[] param = GameController.sInstance.m_ItemList.Param;
		MapGridController[] mapGrid = MapController.m_MapGrid;
		foreach (MapGridController mapGridController in mapGrid)
		{
			int objectType = mapGridController.m_ObjectType;
			if (objectType >= 0 && param.Length > objectType)
			{
				ItemListParam.InnerClass innerClass = param[objectType];
				if ((innerClass.AddExpPoint != 0f || innerClass.AddCoinPoint != 0f) && !hashSet.Contains(objectType))
				{
					hashSet.Add(objectType);
					num += innerClass.AddCoinPoint;
					num2 += innerClass.AddExpPoint;
				}
			}
		}
		addCoinPoint = num;
		addExpPoint = num2;
	}
}
