using UnityEngine;

public class UIUtility : MonoBehaviour
{
	public static string ConvertTime(int time, bool japaneseFlag = false)
	{
		int num = time / 3600;
		int num2 = (time - num * 3600) / 60;
		int num3 = time - num * 3600 - num2 * 60;
		string text = string.Empty;
		if (japaneseFlag)
		{
			if (num > 0)
			{
				text = text + num + GameString.GetString("HOUR");
			}
			if (num2 > 0)
			{
				text = text + num2 + GetMinutesType(num2);
			}
			if (num3 > 0)
			{
				text = text + num3 + GameString.GetString("SECOND");
			}
		}
		else
		{
			if (num > 0)
			{
				text += ((num >= 10) ? string.Empty : "0");
				text = text + num + ":";
			}
			text += ((num2 >= 10) ? string.Empty : "0");
			text = text + num2 + ":";
			text += ((num3 >= 10) ? string.Empty : "0");
			text += num3;
		}
		return text;
	}

	private static string GetMinutesType(int m)
	{
		switch (m - m / 10 * 10)
		{
		case 2:
		case 5:
		case 7:
		case 9:
			return GameString.GetString("MINUTES1");
		default:
			return GameString.GetString("MINUTES2");
		}
	}

	public static string AutoLineFeed(string text, int lineMaxCount = 12)
	{
		int num = lineMaxCount;
		int num2 = 1;
		string text2 = "\n";
		if (Property.LanguageIndex != Property.LANGUAGES.JP)
		{
			num *= 2;
		}
		while (true)
		{
			int num3 = num * num2 + (num2 - 1) * text2.Length;
			if (text.Length >= num3)
			{
				text = text.Insert(num3, text2);
				num2++;
				continue;
			}
			break;
		}
		return text;
	}
}
