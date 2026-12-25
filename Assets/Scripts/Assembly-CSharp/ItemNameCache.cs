using System.Collections.Generic;

internal static class ItemNameCache
{
	private static Dictionary<ItemList, string> m_cache = new Dictionary<ItemList, string>();

	public static string ToStringCache(this ItemList _item)
	{
		if (m_cache.ContainsKey(_item))
		{
			return m_cache[_item];
		}
		string text = _item.ToString();
		m_cache.Add(_item, text);
		return text;
	}
}
