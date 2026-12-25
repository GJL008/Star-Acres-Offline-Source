using UnityEngine;

public class UserSettings : Singleton<UserSettings>
{
	public enum SETTING_KEY
	{
		SE = 0,
		BGM = 1,
		ADVANCED = 2,
		AGE_AUTHENTICATED = 3,
		ADVANCED_MAIL = 4,
		PROM_A = 5,
		PROM_P = 6,
		PROM_C = 7,
		IS13OVER = 8,
		SETGOOGLEPASSWORD = 9,
		FIRST_CHARACTER = 10,
		SECOND_CHARACTER = 11,
		ADVICE_CHARACTER_FACE_ID = 12,
		GC_SIGNEDIN = 13,
		EFFECT_HIQUALITY = 14,
		MAX_NUM = 15
	}

	public static readonly string SETTINGS_PREFIX = "SETTINGS_";

	public bool SEEnabled
	{
		get
		{
			return PlayerPrefs.GetInt(SETTINGS_PREFIX + SETTING_KEY.SE, 1) == 1;
		}
		set
		{
			PlayerPrefs.SetInt(SETTINGS_PREFIX + SETTING_KEY.SE, value ? 1 : 0);
		}
	}

	public bool BGMEnabled
	{
		get
		{
			return GetBool(SETTING_KEY.BGM, true);
		}
		set
		{
			SetBool(SETTING_KEY.BGM, value);
		}
	}

	public bool IsAdvanced
	{
		get
		{
			return GetBool(SETTING_KEY.ADVANCED, false);
		}
		set
		{
			SetBool(SETTING_KEY.ADVANCED, value);
		}
	}

	public bool IsSetGooglePassword
	{
		get
		{
			return GetBool(SETTING_KEY.SETGOOGLEPASSWORD, false);
		}
		set
		{
			SetBool(SETTING_KEY.SETGOOGLEPASSWORD, value);
		}
	}

	public string AdvancedUserMail
	{
		get
		{
			return GetString(SETTING_KEY.ADVANCED_MAIL, string.Empty);
		}
		set
		{
			SetString(SETTING_KEY.ADVANCED_MAIL, value);
		}
	}

	public bool IsHighQualityEffect
	{
		get
		{
			return GetBool(SETTING_KEY.EFFECT_HIQUALITY, true);
		}
		set
		{
			SetBool(SETTING_KEY.EFFECT_HIQUALITY, value);
		}
	}

	public string PromA
	{
		get
		{
			return GetString(SETTING_KEY.PROM_A, string.Empty);
		}
		set
		{
			SetString(SETTING_KEY.PROM_A, value);
		}
	}

	public string PromP
	{
		get
		{
			return GetString(SETTING_KEY.PROM_P, string.Empty);
		}
		set
		{
			SetString(SETTING_KEY.PROM_P, value);
		}
	}

	public string PromC
	{
		get
		{
			return GetString(SETTING_KEY.PROM_C, string.Empty);
		}
		set
		{
			SetString(SETTING_KEY.PROM_C, value);
		}
	}

	public int FirstCharacterId
	{
		get
		{
			return GetInt(SETTING_KEY.FIRST_CHARACTER, -2);
		}
		set
		{
			SetInt(SETTING_KEY.FIRST_CHARACTER, value);
		}
	}

	public int SecondCharacterId
	{
		get
		{
			return GetInt(SETTING_KEY.SECOND_CHARACTER, -3);
		}
		set
		{
			SetInt(SETTING_KEY.SECOND_CHARACTER, value);
		}
	}

	public int AdviceCharacterFaceID
	{
		get
		{
			return GetInt(SETTING_KEY.ADVICE_CHARACTER_FACE_ID, -1);
		}
		set
		{
			SetInt(SETTING_KEY.ADVICE_CHARACTER_FACE_ID, value);
		}
	}

	public bool IsGameCenterSignedin
	{
		get
		{
			return GetBool(SETTING_KEY.GC_SIGNEDIN, false);
		}
		set
		{
			SetBool(SETTING_KEY.GC_SIGNEDIN, value);
		}
	}

	protected override void Initialize()
	{
		Object.DontDestroyOnLoad(base.gameObject);
	}

	public void SetPromotionCode(string prom)
	{
		Debug.Log(prom);
		string[] array = prom.Split(':');
		if (array.Length == 3)
		{
			PromA = array[0];
			PromP = array[1];
			PromC = array[2];
		}
	}

	private bool GetBool(SETTING_KEY key, bool defaultValue)
	{
		if (!PlayerPrefs.HasKey(SETTINGS_PREFIX + key))
		{
			return defaultValue;
		}
		return PlayerPrefs.GetInt(SETTINGS_PREFIX + key, defaultValue ? 1 : 0) == 1;
	}

	private void SetBool(SETTING_KEY key, bool inputValue)
	{
		PlayerPrefs.SetInt(SETTINGS_PREFIX + key, inputValue ? 1 : 0);
		PlayerPrefs.Save();
	}

	private string GetString(SETTING_KEY key, string defaultValue)
	{
		if (!PlayerPrefs.HasKey(SETTINGS_PREFIX + key))
		{
			return defaultValue;
		}
		return PlayerPrefs.GetString(SETTINGS_PREFIX + key);
	}

	private void SetString(SETTING_KEY key, string inputValue)
	{
		PlayerPrefs.SetString(SETTINGS_PREFIX + key, inputValue);
		PlayerPrefs.Save();
	}

	private int GetInt(SETTING_KEY key, int defaultValue)
	{
		if (!PlayerPrefs.HasKey(SETTINGS_PREFIX + key))
		{
			return defaultValue;
		}
		return PlayerPrefs.GetInt(SETTINGS_PREFIX + key, defaultValue);
	}

	private void SetInt(SETTING_KEY key, int inputValue)
	{
		PlayerPrefs.SetInt(SETTINGS_PREFIX + key, inputValue);
		PlayerPrefs.Save();
	}
}
