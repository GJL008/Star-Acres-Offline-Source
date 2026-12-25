using UnityEngine;

public static class Property
{
	public enum LANGUAGES
	{
		NONE = -1,
		JP = 0,
		EN = 1,
		KR = 2,
		CN = 3,
		TW = 4
	}

	public static string BundleIdentifier;

	public static string SAVE_VERSION;

	public static bool release;

	public static LANGUAGES LanguageIndex;

	public static bool debugDaylyBonus;

	public static bool debugRuntimeHierarchy;

	public static bool analytics;

	public static bool debugMenu;

	public static int SAVE_DATA_VERSION;

	static Property()
	{
		BundleIdentifier = "jp.colopl.nyankous";
		SAVE_VERSION = "9999";
		release = false;
		LanguageIndex = LANGUAGES.EN;
		SAVE_DATA_VERSION = 1002;
		init();
	}

	public static bool IsJP()
	{
		return LanguageIndex == LANGUAGES.JP;
	}

	public static bool IsEN()
	{
		return LanguageIndex == LANGUAGES.EN;
	}

	public static bool IsKR()
	{
		return LanguageIndex == LANGUAGES.KR;
	}

	public static bool IsCN()
	{
		return LanguageIndex == LANGUAGES.CN;
	}

	public static bool IsTW()
	{
		return LanguageIndex == LANGUAGES.TW;
	}

	public static string SaveVersion()
	{
		return "_" + SAVE_VERSION;
	}

	public static void init()
	{
		if (release)
		{
			SAVE_VERSION = "9999";
			debugDaylyBonus = false;
			debugRuntimeHierarchy = false;
			analytics = true;
			debugMenu = false;
			Screen.fullScreen = false;
		}
		SystemLanguage systemLanguage = Application.systemLanguage;
		if (systemLanguage == SystemLanguage.Chinese)
		{
			LanguageIndex = LANGUAGES.TW;
		}
		else
		{
			LanguageIndex = LANGUAGES.EN;
		}
		LanguageIndex = LANGUAGES.EN;
	}
}
