using System;
using UnityEngine;

[Serializable]
public class CharacterStateProperty
{
	[SerializeField]
	private string enumValueString;

	[SerializeField]
	private CharacterState enumValue;

	public CharacterStateProperty(CharacterState value)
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
		CharacterStateProperty characterStateProperty = obj as CharacterStateProperty;
		return characterStateProperty != null && enumValue == characterStateProperty.enumValue;
	}

	public static implicit operator CharacterState(CharacterStateProperty property)
	{
		return property.enumValue;
	}

	public static implicit operator CharacterStateProperty(CharacterState value)
	{
		return new CharacterStateProperty(value);
	}

	public static implicit operator int(CharacterStateProperty property)
	{
		return (int)property.enumValue;
	}
}
