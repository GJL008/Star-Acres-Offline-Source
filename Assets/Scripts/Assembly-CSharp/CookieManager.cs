using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

public class CookieManager : Singleton<CookieManager>
{
	public const string COOKIE_STORE_KEY = "COOKIE_STORE";

	private const string COOKIE_KEY_DOMAIN = "domain";

	private const string COOKIE_KEY_EXPIRES = "expires";

	private const string COOKIE_KEY_PATH = "path";

	private const string COOKIE_KEY_PT = "nyankouspt";

	private const string DOMAIN_KEY_PT = "nyankous.colopl.jp";

	private static Dictionary<string, string> cookieDictionary = new Dictionary<string, string>();

	private string m_Cookie = string.Empty;

	public string MainToken = string.Empty;

	public string Cookie
	{
		get
		{
			return m_Cookie;
		}
		private set
		{
			m_Cookie = value;
		}
	}

	protected override void Initialize()
	{
		GetCookie();
	}

	public bool IsValidCookie(string rawCookie)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		GenerateCookieDictionary(rawCookie, dictionary);
		if (!dictionary.ContainsKey("domain"))
		{
			Debug.LogError("CookieManager IsValidCookie Error domain is null");
			return false;
		}
		if (!Singleton<CookieManager>.I.GetCookieDomain().Equals(dictionary["domain"]))
		{
			Debug.LogError("CookieManager IsValidCookie Error domain is inValid\trowCookieDomain=" + dictionary["domain"] + "\tcorrectCookie=" + Singleton<CookieManager>.I.GetCookieDomain());
			return false;
		}
		DateTime result;
		if (dictionary.ContainsKey("expires") && DateTime.TryParse(dictionary["expires"], out result) && DateTime.Now > result)
		{
			Debug.LogError("CookieManager Error expires over rowCookieExpired=" + result.ToString() + "\tcurrentDateTime=" + DateTime.Now.ToString());
			return false;
		}
		return true;
	}

	private static void GenerateCookieDictionary(string rawCookie, Dictionary<string, string> dic)
	{
		string[] array = rawCookie.Split(';');
		foreach (string text in array)
		{
			if (!string.IsNullOrEmpty(text))
			{
				string[] array2 = text.Split('=');
				if (2 <= array2.Length)
				{
					dic.Add(array2[0].Trim(), array2[1].Trim());
				}
			}
		}
	}

	private string GetCookieDomain()
	{
		if (Singleton<HTTP>.I.HttpHostType == HTTP_HOST.UNIT)
		{
			return "localhost";
		}
		return "nyankous.colopl.jp";
	}

	public static string ExtractMainToken()
	{
		MatchCollection matchCollection = Regex.Matches(Singleton<CookieManager>.I.Cookie, "=(?<mainToken>.+)%3A");
		foreach (Match item in matchCollection)
		{
			string value = item.Groups["mainToken"].Value;
			if (!string.IsNullOrEmpty(value))
			{
				Singleton<CookieManager>.I.MainToken = value;
			}
		}
		return null;
	}

	public static void SetCookie(string cookie)
	{
		Singleton<CookieManager>.I.Cookie = cookie;
		PlayerPrefs.SetString("COOKIE_STORE", cookie);
		PlayerPrefs.Save();
	}

	public string GetCookieValue(string name)
	{
		if (cookieDictionary.Count <= 0)
		{
			GenerateCookieDictionary(Singleton<CookieManager>.I.Cookie, cookieDictionary);
		}
		if (!cookieDictionary.ContainsKey(name))
		{
			return null;
		}
		return cookieDictionary[name];
	}

	public string getPtCookieName()
	{
		return "nyankouspt";
	}

	public string GetPtCookieValue()
	{
		return GetCookieValue("nyankouspt");
	}

	public static bool HasCookie()
	{
		return GetCookie().Length > 0;
	}

	public static string GetCookie()
	{
		if (string.IsNullOrEmpty(Singleton<CookieManager>.I.Cookie))
		{
			Singleton<CookieManager>.I.Cookie = PlayerPrefs.GetString("COOKIE_STORE", string.Empty);
		}
		ExtractMainToken();
		return Singleton<CookieManager>.I.Cookie;
	}

	public void OnApplicationQuit()
	{
		PlayerPrefs.SetString("COOKIE_STORE", Singleton<CookieManager>.I.Cookie);
		PlayerPrefs.Save();
	}
}
