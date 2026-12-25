using System.Collections.Generic;

public class MessageData : DataClassBase
{
	public enum LANGUAGE
	{
		JAPAN = 0,
		ENGLISH = 1,
		KOREAN = 2,
		CHINESE = 3,
		TAIWAN = 4,
		MAX_NUM = 5
	}

	public LANGUAGE language;

	public static readonly string[] language_suffix = new string[5] { "ja", "en", "kr", "ch", "tw" };

	public List<string> data = new List<string>();

	public static string GetCurrentSuffix(LANGUAGE lang = LANGUAGE.JAPAN)
	{
		return language_suffix[(int)lang];
	}

	public string GetString(int id)
	{
		if (id >= data.Count)
		{
			Debug.LogError("Invalid Message Key:" + id);
			return string.Empty;
		}
		return data[id];
	}
}
