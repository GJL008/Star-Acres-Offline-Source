using System;

public class GameString : EL_Singleton<GameString>
{
	[Serializable]
	public class LocalStrings : EL_IDMapValue<string>, IComparable<LocalStrings>
	{
		public bool IsWord;

		public string ID;

		public string[] Strings = new string[5];

		public LocalStrings()
		{
			ID = string.Empty;
			for (int i = 0; i < 5; i++)
			{
				Strings[i] = string.Empty;
			}
		}

		public string GetID()
		{
			return ID;
		}

		public int CompareTo(LocalStrings other)
		{
			return ID.CompareTo(other.ID);
		}
	}

	public float[] characterSpacings;

	public float[] lineSpacings;

	public LocalStrings[] Strings;

	private static LocalStrings[] sStrings;

	private static EL_IDMap<string, LocalStrings> sStringMap;

	private static int sIndex;

	public static void SetIndex(int iIndex)
	{
		sIndex = iIndex;
	}

	public static int GetIndex()
	{
		return sIndex;
	}

	public static string GetString(string iID, bool useKana = false, bool size = true)
	{
		bool isWord;
		string text = _GetString(iID, out isWord, useKana, size);
		if (Property.IsEN() && isWord)
		{
			text = text.Replace("(s)", string.Empty);
			text = text.Replace("(es)", string.Empty);
			text = text.ToUpper();
		}
		return text;
	}

	public static string GetStringInSentence(string iID, bool useKana = false, bool size = true)
	{
		bool isWord;
		return _GetString(iID, out isWord, useKana, size);
	}

	private static string _GetString(string iID, out bool isWord, bool useKana, bool size)
	{
		isWord = false;
		if (!sStringMap.ContainsKey(iID))
		{
			return null;
		}
		useKana = useKana && sStringMap.ContainsKey(iID + "_r");
		LocalStrings localStrings = sStringMap[(!useKana) ? iID : (iID + "_r")];
		isWord = localStrings.IsWord;
		if (sIndex >= localStrings.Strings.Length)
		{
			return null;
		}
		string text = localStrings.Strings[sIndex].Replace("\\n", "\n").Replace("<C>", ",").Trim();
		text = text.Replace("_", "\r\n");
		if (useKana && Property.IsJP())
		{
			int num = text.IndexOf("(");
			if (num >= 0 && size)
			{
				text = text.Insert(num, string.Empty) + string.Empty;
			}
		}
		return text;
	}

	public static string GetJpString(string iID)
	{
		if (!sStringMap.ContainsKey(iID))
		{
			return null;
		}
		LocalStrings localStrings = sStringMap[iID];
		string text = localStrings.Strings[0].Replace("\\n", "\n").Replace("<C>", ",").Trim();
		return text.Replace("_", "\r\n");
	}

	public static string GetAllString()
	{
		string text = string.Empty;
		LocalStrings[] array = sStrings;
		foreach (LocalStrings localStrings in array)
		{
			text += localStrings.Strings[0];
		}
		return text;
	}

	protected override void Initialize()
	{
		sStrings = Strings;
		sStringMap = new EL_IDMap<string, LocalStrings>(sStrings, string.Empty);
		sIndex = (int)Property.LanguageIndex;
		base.enabled = false;
	}

	public static int GetStringLength(string iID)
	{
		if (!sStringMap.ContainsKey(iID))
		{
			return -1;
		}
		LocalStrings localStrings = sStringMap[iID];
		if (sIndex >= localStrings.Strings.Length)
		{
			return -1;
		}
		return localStrings.Strings[sIndex].Replace("\\n", "\n").Replace("<C>", ",").Trim()
			.Length;
	}
}
