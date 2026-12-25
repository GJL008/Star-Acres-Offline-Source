using System;
using System.Collections.Generic;
using UnityEngine;

public class EnumPropertyAttribute : PropertyAttribute
{
	public readonly Type enumType;

	public readonly Dictionary<string, int> name2index;

	public readonly string[] index2name;

	public EnumPropertyAttribute(string enumTypeName)
	{
		enumType = Type.GetType(enumTypeName);
		name2index = new Dictionary<string, int>();
		List<string> list = new List<string>();
		foreach (object value in Enum.GetValues(enumType))
		{
			string text = value.ToString();
			name2index.Add(text, list.Count);
			list.Add(text);
		}
		index2name = list.ToArray();
	}
}
