using System.Collections.Generic;
using UnityEngine;

public class WearAccessoryInfo : MonoBehaviour
{
	[SerializeField]
	private List<Accessory> m_AccessoryList = new List<Accessory>();

	[SerializeField]
	private CharaAnime m_SpecialMotion;

	[SerializeField]
	private Color m_SpecialMotionColor = Color.white;

	[SerializeField]
	private List<AccessoryPart> m_AccessoryParts;

	private ItemList m_ItemList = ItemList.NONE;

	public List<Accessory> AccessoryList
	{
		get
		{
			return m_AccessoryList;
		}
	}

	public CharaAnime SpecialMotion
	{
		get
		{
			return m_SpecialMotion;
		}
		set
		{
			m_SpecialMotion = value;
		}
	}

	public Color SpecialMotionColor
	{
		get
		{
			return m_SpecialMotionColor;
		}
		set
		{
			m_SpecialMotionColor = value;
		}
	}

	public Dictionary<string, Accessory> AccessoryDictionary
	{
		get
		{
			Dictionary<string, Accessory> dictionary = new Dictionary<string, Accessory>();
			foreach (Accessory accessory in m_AccessoryList)
			{
				if (accessory != null)
				{
					dictionary.Add(accessory.name, accessory);
				}
			}
			return dictionary;
		}
	}

	public AccessoryPart Part
	{
		get
		{
			int num = 0;
			foreach (AccessoryPart accessoryPart in m_AccessoryParts)
			{
				num |= (int)accessoryPart;
			}
			return (AccessoryPart)num;
		}
	}

	public ItemList ToItemList()
	{
		if (m_ItemList == ItemList.NONE)
		{
			m_ItemList = GameController.GetItemNameByName(base.name);
		}
		return m_ItemList;
	}

	public void EditorAddAccessoryPart(AccessoryPart part)
	{
		if (!m_AccessoryParts.Contains(part))
		{
			m_AccessoryParts.Add(part);
		}
	}

	public void EditorRemoveAccessoryPart(AccessoryPart part)
	{
		if (m_AccessoryParts.Contains(part))
		{
			m_AccessoryParts.Remove(part);
		}
	}

	public List<AccessoryPart> EditorGetAccessoryPart()
	{
		return m_AccessoryParts;
	}
}
