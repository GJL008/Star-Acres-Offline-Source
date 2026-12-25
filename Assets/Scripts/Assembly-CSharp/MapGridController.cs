using System;
using UnityEngine;

public class MapGridController
{
	public int m_ObjectType;

	public int m_TileType;

	public int m_MapId;

	public int m_ObjectId = int.MinValue;

	[NonSerialized]
	public Vector3 m_MapPoint;

	[NonSerialized]
	public Vector3 m_CharaWalkPoint;

	public bool m_IsExtended;
}
