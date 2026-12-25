using System;
using UnityEngine;

[Serializable]
public class ItemListProperty
{
	[SerializeField]
	private string enumValueString;

	[SerializeField]
	private ItemList enumValue;

	public ItemListProperty(ItemList value)
	{
		enumValue = value;
		enumValueString = value.ToString();
	}

	public override string ToString()
	{
		return enumValue.ToString();
	}

	public override int GetHashCode()
	{
		return enumValue.GetHashCode();
	}

	public override bool Equals(object obj)
	{
		ItemListProperty itemListProperty = obj as ItemListProperty;
		return itemListProperty != null && enumValue == itemListProperty.enumValue;
	}

	public static implicit operator ItemList(ItemListProperty property)
	{
		return property.enumValue;
	}

	public static implicit operator ItemListProperty(ItemList value)
	{
		return new ItemListProperty(value);
	}

	public static implicit operator int(ItemListProperty property)
	{
		return (int)property.enumValue;
	}
}
