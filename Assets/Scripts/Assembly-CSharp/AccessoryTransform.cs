using System;
using System.Collections.Generic;
using UnityEngine;

public class AccessoryTransform : ScriptableObject
{
	public class FrameKey
	{
		public exAtlas atlas;

		public string spriteName;

		public bool turn;
	}

	public class FrameValue
	{
		public int? zValueIndex;

		public int? spriteIndex;

		public Vector3 offset = Vector3.zero;

		public float rotate;

		public Vector3 scale = Vector3.one;

		public Vector2? shear;
	}

	[Serializable]
	public class FrameInfo
	{
		public exAtlas targetAtlas;

		public string targetSpriteName;

		public bool targetTurned;

		public int zValueIndex;

		public int spriteIndex;

		public Vector3 offset;

		public float rotate;

		public Vector3 scale;

		public Vector2 shear = Vector2.zero;
	}

	private class FrameInfoStrictComparer : IComparer<FrameInfo>
	{
		public static FrameInfoStrictComparer instance = new FrameInfoStrictComparer();

		public int Compare(FrameInfo a, FrameInfo b)
		{
			if (a.targetAtlas != null && b.targetAtlas != null && a.targetAtlas != b.targetAtlas)
			{
				return a.targetAtlas.name.CompareTo(b.targetAtlas.name);
			}
			if (a.targetSpriteName != b.targetSpriteName)
			{
				return a.targetSpriteName.CompareTo(b.targetSpriteName);
			}
			return b.targetTurned.CompareTo(a.targetTurned);
		}
	}

	private class FrameInfoComparer : IComparer<FrameInfo>
	{
		public static FrameInfoComparer instance = new FrameInfoComparer();

		public int Compare(FrameInfo a, FrameInfo b)
		{
			if (a.targetAtlas != null && b.targetAtlas != null && a.targetAtlas != b.targetAtlas)
			{
				return a.targetAtlas.name.CompareTo(b.targetAtlas.name);
			}
			return a.targetSpriteName.CompareTo(b.targetSpriteName);
		}
	}

	public List<FrameInfo> frameInfoArray;

	private Dictionary<string, int> m_indexCache = new Dictionary<string, int>();

	public void FrameInfoSort(bool flag = false)
	{
		frameInfoArray.Sort(FrameInfoStrictComparer.instance);
	}

	private void OnEnable()
	{
		frameInfoArray.Sort(FrameInfoStrictComparer.instance);
	}

	private int _GetIndex(FrameKey key)
	{
		string key2 = key.atlas.GetHashCode() + key.spriteName + "0";
		if (m_indexCache.ContainsKey(key2))
		{
			return m_indexCache[key2];
		}
		FrameInfo frameInfo = new FrameInfo();
		frameInfo.targetAtlas = key.atlas;
		frameInfo.targetSpriteName = key.spriteName;
		frameInfo.targetTurned = false;
		int num = frameInfoArray.BinarySearch(frameInfo, FrameInfoComparer.instance);
		if (!m_indexCache.ContainsKey(key2))
		{
			m_indexCache.Add(key2, num);
		}
		return num;
	}

	private int _GetIndexStrict(FrameKey key)
	{
		string key2 = key.atlas.GetHashCode() + key.spriteName + ((!key.turn) ? "0" : "1");
		if (m_indexCache.ContainsKey(key2))
		{
			return m_indexCache[key2];
		}
		FrameInfo frameInfo = new FrameInfo();
		frameInfo.targetAtlas = key.atlas;
		frameInfo.targetSpriteName = key.spriteName;
		frameInfo.targetTurned = key.turn;
		int num = frameInfoArray.BinarySearch(frameInfo, FrameInfoStrictComparer.instance);
		if (!m_indexCache.ContainsKey(key2))
		{
			m_indexCache.Add(key2, num);
		}
		return num;
	}

	public FrameInfo TryGetFrameInfo(FrameKey key)
	{
		int num = _GetIndex(key);
		if (num >= 0)
		{
			return frameInfoArray[num];
		}
		return null;
	}

	public FrameInfo TryGetFrameInfoStrict(FrameKey key)
	{
		int num = _GetIndexStrict(key);
		if (num >= 0)
		{
			return frameInfoArray[num];
		}
		return null;
	}
}
