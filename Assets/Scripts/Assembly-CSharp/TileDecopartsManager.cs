using System.Collections.Generic;
using UnityEngine;

public class TileDecopartsManager : Singleton<TileDecopartsManager>
{
	[SerializeField]
	private Dictionary<int, IceRink> m_IceRinks = new Dictionary<int, IceRink>();

	protected override void Initialize()
	{
	}

	public void UpdateIceRink(int mapId, IceRink iceRink)
	{
		if (m_IceRinks.ContainsKey(mapId))
		{
			m_IceRinks.Remove(mapId);
		}
		m_IceRinks.Add(mapId, iceRink);
	}

	public void UnregisterIceRink(int mapId, IceRink iceRink)
	{
		m_IceRinks.Remove(mapId);
	}

	public IceRink GetIceRink(int mapId)
	{
		if (m_IceRinks.ContainsKey(mapId))
		{
			return m_IceRinks[mapId];
		}
		return null;
	}
}
