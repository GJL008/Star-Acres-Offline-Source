using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using UnityEngine;

public static class SerializeHelper
{
	public static void Serialize<T>(string prefKey, T serializableObject)
	{
		MemoryStream memoryStream = new MemoryStream();
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		binaryFormatter.Serialize(memoryStream, serializableObject);
		string value = Convert.ToBase64String(memoryStream.ToArray());
		PlayerPrefs.SetString(prefKey, value);
	}

	public static T Deserialize<T>(string prefKey)
	{
		if (!PlayerPrefs.HasKey(prefKey))
		{
			return default(T);
		}
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		string s = PlayerPrefs.GetString(prefKey);
		MemoryStream serializationStream = new MemoryStream(Convert.FromBase64String(s));
		return (T)binaryFormatter.Deserialize(serializationStream);
	}
}
