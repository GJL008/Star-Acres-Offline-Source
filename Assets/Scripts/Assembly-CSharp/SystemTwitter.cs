using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;

public class SystemTwitter : MonoBehaviour
{
	private const string STR_AUTHOR = "Authorization";

	private const string STR_CONTENT = "Content-Type";

	private const string STR_REQ_TOKEN_URL = "https://api.twitter.com/oauth/request_token?oauth_callback=oob";

	private const string STR_OAUTH_URL = "http://api.twitter.com/oauth/authorize?oauth_token={0}";

	private const string STR_ACCESS_TOKEN_URL = "https://api.twitter.com/oauth/access_token";

	private const string STR_POST_TWEET_MEDIA_URL = "https://api.twitter.com/1.1/statuses/update_with_media.json";

	private const string STR_POST_TWEET_URL = "https://api.twitter.com/1.1/statuses/update.json";

	public const string STR_PPREFS_USER_ID = "TwitterUserID";

	public const string STR_PPREFS_USER_NAME = "TwitterUserScreenName";

	public const string STR_PPREFS_USER_ATOKEN = "TwitterUserAccessToken";

	public const string STR_PPREFS_USER_ATOKEN_SECRET = "TwitterUserAccessTokenSecret";

	private string pincode;

	public string consumerKey;

	public string consumerSecret;

	[SerializeField]
	private string m_AccessToken;

	[SerializeField]
	private string m_AccessTokenSecret;

	[SerializeField]
	private string m_UserId;

	[SerializeField]
	private string m_ScreenName;

	public string request_token;

	public string request_token_secret;

	private static readonly string[] SECRET_PARAMS = new string[3] { "oauth_consumer_secret", "oauth_token_secret", "oauth_signature" };

	private static readonly string[] OAUTH_HEADER_PARAMS = new string[7] { "oauth_version", "oauth_nonce", "oauth_timestamp", "oauth_signature_method", "oauth_consumer_key", "oauth_token", "oauth_verifier" };

	private void Start()
	{
		LoadPlayerPrefs();
		if (string.IsNullOrEmpty(m_AccessToken) || string.IsNullOrEmpty(m_AccessTokenSecret))
		{
			GetRequestToken();
		}
		else
		{
			Debug.Log("Already authorized");
		}
		pincode = "enter pincode";
	}

	private void Update()
	{
	}

	private void LoadPlayerPrefs()
	{
		m_AccessToken = PlayerPrefs.GetString("TwitterUserAccessToken");
		m_AccessTokenSecret = PlayerPrefs.GetString("TwitterUserAccessTokenSecret");
		m_UserId = PlayerPrefs.GetString("TwitterUserID");
		m_ScreenName = PlayerPrefs.GetString("TwitterUserScreenName");
	}

	public void PostTweet(string text)
	{
		StartCoroutine(coPostTweet(text));
	}

	public void PostTweetMedia(string text, byte[] media)
	{
		StartCoroutine(coPostTweetMedia(text, media));
	}

	private IEnumerator coPostTweet(string text)
	{
		WWWForm form = new WWWForm();
		form.AddField("status", text);
		Dictionary<string, string> header = new Dictionary<string, string>();
		header = form.headers;
		header["Authorization"] = makePostTweetHeader(text);
		WWW www = new WWW("https://api.twitter.com/1.1/statuses/update.json", form.data, header);
		yield return www;
		if (!string.IsNullOrEmpty(www.error))
		{
			Debug.Log(string.Format("PostTweet - failed. {0}", www.error));
			yield break;
		}
		string error = Regex.Match(www.text, "<error>([^&]+)</error>").Groups[1].Value;
		if (!string.IsNullOrEmpty(error))
		{
			Debug.Log(string.Format("PostTweet - failed. {0}", error));
		}
		else
		{
			Debug.Log("OnPostTweet - success.");
		}
	}

	private IEnumerator coPostTweetMedia(string text, byte[] media)
	{
		WWWForm form = new WWWForm();
		form.AddField("status", text);
		form.AddBinaryData("media[]", media, "media.png", "image/png");
		Dictionary<string, string> headers = new Dictionary<string, string>();
		headers = form.headers;
		headers["Authorization"] = makePostTweetMediaHeader();
		WWW www = new WWW("https://api.twitter.com/1.1/statuses/update_with_media.json", form.data, headers);
		yield return www;
		foreach (KeyValuePair<string, string> param in www.responseHeaders)
		{
			Debug.Log("key " + param.Key + " value " + param.Value);
		}
		if (string.IsNullOrEmpty(www.error))
		{
			string error = Regex.Match(www.text, "<error>([^&]+)</error>").Groups[1].Value;
			if (!string.IsNullOrEmpty(error))
			{
				Debug.Log(string.Format("PostTweet - failed. {0}", error));
			}
			else
			{
				Debug.Log("OnPostTweetMedia - success.");
			}
		}
		else
		{
			Debug.Log("OnPostTweetMedia - failed.");
		}
	}

	private string makePostTweetHeader(string text)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("oauth_verifier", "1.0");
		dictionary.Add("oauth_nonce", GenerateNonce());
		dictionary.Add("oauth_timestamp", GenerateTimeStamp());
		dictionary.Add("oauth_signature_method", "HMAC-SHA1");
		dictionary.Add("oauth_consumer_key", consumerKey);
		dictionary.Add("oauth_consumer_secret", consumerSecret);
		dictionary.Add("oauth_token", m_AccessToken);
		dictionary.Add("oauth_token_secret", m_AccessTokenSecret);
		dictionary.Add("status", text);
		string value = GenerateSignature("POST", "https://api.twitter.com/1.1/statuses/update.json", dictionary);
		dictionary.Add("oauth_signature", value);
		SortedDictionary<string, string> sortedDictionary = new SortedDictionary<string, string>();
		foreach (KeyValuePair<string, string> item in dictionary)
		{
			string[] oAUTH_HEADER_PARAMS = OAUTH_HEADER_PARAMS;
			foreach (string text2 in oAUTH_HEADER_PARAMS)
			{
				if (text2.Contains(item.Key))
				{
					sortedDictionary.Add(item.Key, item.Value);
				}
			}
		}
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = true;
		foreach (KeyValuePair<string, string> item2 in sortedDictionary)
		{
			if (flag)
			{
				flag = false;
				stringBuilder.AppendFormat("{0}=\"{1}\"", UrlEncode(item2.Key), UrlEncode(item2.Value));
			}
			else
			{
				stringBuilder.AppendFormat(",{0}=\"{1}\"", UrlEncode(item2.Key), UrlEncode(item2.Value));
			}
		}
		return string.Format("OAuth {0}", stringBuilder.ToString());
	}

	private string makePostTweetMediaHeader()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("oauth_version", "1.0");
		dictionary.Add("oauth_nonce", GenerateNonce());
		dictionary.Add("oauth_timestamp", GenerateTimeStamp());
		dictionary.Add("oauth_signature_method", "HMAC-SHA1");
		dictionary.Add("oauth_consumer_key", consumerKey);
		dictionary.Add("oauth_consumer_secret", consumerSecret);
		dictionary.Add("oauth_token", m_AccessToken);
		dictionary.Add("oauth_token_secret", m_AccessTokenSecret);
		string value = GenerateSignature("POST", "https://api.twitter.com/1.1/statuses/update_with_media.json", dictionary);
		dictionary.Add("oauth_signature", value);
		SortedDictionary<string, string> sortedDictionary = new SortedDictionary<string, string>();
		foreach (KeyValuePair<string, string> item in dictionary)
		{
			string[] oAUTH_HEADER_PARAMS = OAUTH_HEADER_PARAMS;
			foreach (string text in oAUTH_HEADER_PARAMS)
			{
				if (text.Contains(item.Key))
				{
					sortedDictionary.Add(item.Key, item.Value);
				}
			}
		}
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = true;
		foreach (KeyValuePair<string, string> item2 in sortedDictionary)
		{
			if (flag)
			{
				flag = false;
				stringBuilder.AppendFormat("{0}=\"{1}\"", UrlEncode(item2.Key), UrlEncode(item2.Value));
			}
			else
			{
				stringBuilder.AppendFormat(",{0}=\"{1}\"", UrlEncode(item2.Key), UrlEncode(item2.Value));
			}
		}
		string text2 = string.Format("OAuth {0}", stringBuilder.ToString());
		Debug.Log(text2);
		return text2;
	}

	private void OnGUI()
	{
		pincode = GUI.TextField(new Rect(100f, 0f, 100f, 50f), pincode);
		if (GUI.Button(new Rect(0f, 0f, 100f, 100f), "test"))
		{
			Debug.Log("On clicked GUI");
			GetAccessToken();
		}
	}

	private void GetRequestToken()
	{
		if (!string.IsNullOrEmpty(consumerKey) && !string.IsNullOrEmpty(consumerSecret))
		{
			StartCoroutine("coRequestToken");
		}
	}

	private IEnumerator coRequestToken()
	{
		Dictionary<string, string> headers = new Dictionary<string, string>();
		headers["Authorization"] = makeRequestTokenHeader();
		WWW www = new WWW("https://api.twitter.com/oauth/request_token?oauth_callback=oob", new byte[1] { 0 }, headers);
		yield return www;
		if (string.IsNullOrEmpty(www.error))
		{
			Debug.Log(www.text);
			request_token = Regex.Match(www.text, "oauth_token=([^&]+)").Groups[1].Value;
			request_token_secret = Regex.Match(www.text, "oauth_token_secret=([^&]+)").Groups[1].Value;
			if (!string.IsNullOrEmpty(request_token) && !string.IsNullOrEmpty(request_token_secret))
			{
				string log = "OnRequestTokenCallback - succeeded";
				log = log + "\n    Token : " + request_token;
				log = log + "\n    TokenSecret : " + request_token_secret;
				Application.OpenURL(string.Format("http://api.twitter.com/oauth/authorize?oauth_token={0}", request_token));
			}
			else
			{
				Debug.Log(string.Format("GetRequestToken - failed. response : {0}", www.text));
			}
		}
		else
		{
			Debug.Log("error");
		}
	}

	private string makeRequestTokenHeader()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("oauth_version", "1.0");
		dictionary.Add("oauth_nonce", GenerateNonce());
		dictionary.Add("oauth_timestamp", GenerateTimeStamp());
		dictionary.Add("oauth_signature_method", "HMAC-SHA1");
		dictionary.Add("oauth_consumer_key", consumerKey);
		dictionary.Add("oauth_consumer_secret", consumerSecret);
		dictionary.Add("oauth_callback", "oob");
		string value = GenerateSignature("POST", "https://api.twitter.com/oauth/request_token?oauth_callback=oob", dictionary);
		dictionary.Add("oauth_signature", value);
		SortedDictionary<string, string> sortedDictionary = new SortedDictionary<string, string>();
		foreach (KeyValuePair<string, string> item in dictionary)
		{
			string[] oAUTH_HEADER_PARAMS = OAUTH_HEADER_PARAMS;
			foreach (string text in oAUTH_HEADER_PARAMS)
			{
				if (text.Contains(item.Key))
				{
					sortedDictionary.Add(item.Key, item.Value);
				}
			}
		}
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = true;
		foreach (KeyValuePair<string, string> item2 in sortedDictionary)
		{
			if (flag)
			{
				flag = false;
				stringBuilder.AppendFormat("{0}=\"{1}\"", UrlEncode(item2.Key), UrlEncode(item2.Value));
			}
			else
			{
				stringBuilder.AppendFormat(",{0}=\"{1}\"", UrlEncode(item2.Key), UrlEncode(item2.Value));
			}
		}
		return string.Format("OAuth {0}", stringBuilder.ToString());
	}

	private string GenerateNonce()
	{
		return new System.Random().Next(123400, int.MaxValue).ToString("X", CultureInfo.InvariantCulture);
	}

	private string GenerateTimeStamp()
	{
		return Convert.ToInt64((DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, 0)).TotalSeconds, CultureInfo.CurrentCulture).ToString(CultureInfo.CurrentCulture);
	}

	public string GenerateSignature(string reqType, string url, Dictionary<string, string> parameters)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		foreach (KeyValuePair<string, string> parameter in parameters)
		{
			bool flag = false;
			string[] sECRET_PARAMS = SECRET_PARAMS;
			foreach (string text in sECRET_PARAMS)
			{
				if (text == parameter.Key)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				dictionary.Add(parameter.Key, parameter.Value);
			}
		}
		string s = string.Format("{0}&{1}&{2}", reqType, UrlEncode(NormalizeUrl(url)), makeStringForSignature(dictionary));
		string s2 = string.Format("{0}&{1}", UrlEncode(parameters["oauth_consumer_secret"]), (!parameters.ContainsKey("oauth_token_secret")) ? string.Empty : UrlEncode(parameters["oauth_token_secret"]));
		HMACSHA1 hMACSHA = new HMACSHA1(Encoding.UTF8.GetBytes(s2));
		return Convert.ToBase64String(hMACSHA.ComputeHash(Encoding.UTF8.GetBytes(s)));
	}

	public void GetAccessToken()
	{
		StartCoroutine(coGetAccessToken(pincode));
	}

	private IEnumerator coGetAccessToken(string pincode)
	{
		Debug.Log("pin code->" + pincode);
		Dictionary<string, string> hash = new Dictionary<string, string>();
		hash["Authorization"] = makeAccessTokenHeader(pincode);
		WWW www = new WWW("https://api.twitter.com/oauth/access_token", new byte[1] { 0 }, hash);
		yield return www;
		Debug.Log("after return coGetAccessToken");
		if (string.IsNullOrEmpty(www.error))
		{
			m_AccessToken = Regex.Match(www.text, "oauth_token=([^&]+)").Groups[1].Value;
			m_AccessTokenSecret = Regex.Match(www.text, "oauth_token_secret=([^&]+)").Groups[1].Value;
			m_UserId = Regex.Match(www.text, "user_id=([^&]+)").Groups[1].Value;
			m_ScreenName = Regex.Match(www.text, "screen_name=([^&]+)").Groups[1].Value;
			if (!string.IsNullOrEmpty(m_AccessToken) && !string.IsNullOrEmpty(m_AccessTokenSecret) && !string.IsNullOrEmpty(m_UserId) && !string.IsNullOrEmpty(m_ScreenName))
			{
				string log = "OnAccessTokenCallback - succeeded";
				log = log + "\n    UserId : " + m_UserId;
				log = log + "\n    ScreenName : " + m_ScreenName;
				log = log + "\n    Token : " + m_AccessToken;
				log = log + "\n    TokenSecret : " + m_AccessTokenSecret;
				Debug.Log(log);
				PlayerPrefs.SetString("TwitterUserID", m_UserId);
				PlayerPrefs.SetString("TwitterUserScreenName", m_ScreenName);
				PlayerPrefs.SetString("TwitterUserAccessToken", m_AccessToken);
				PlayerPrefs.SetString("TwitterUserAccessTokenSecret", m_AccessTokenSecret);
			}
			else
			{
				Debug.Log(string.Format("GetAccessToken - failed. response : {0}", www.text));
			}
		}
		else
		{
			Debug.Log(www.error);
		}
	}

	private string makeAccessTokenHeader(string pincode)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("oauth_version", "1.0");
		dictionary.Add("oauth_nonce", GenerateNonce());
		dictionary.Add("oauth_timestamp", GenerateTimeStamp());
		dictionary.Add("oauth_signature_method", "HMAC-SHA1");
		dictionary.Add("oauth_consumer_key", consumerKey);
		dictionary.Add("oauth_consumer_secret", consumerSecret);
		dictionary.Add("oauth_token", request_token);
		dictionary.Add("oauth_verifier", pincode);
		string value = GenerateSignature("POST", "https://api.twitter.com/oauth/access_token", dictionary);
		dictionary.Add("oauth_signature", value);
		SortedDictionary<string, string> sortedDictionary = new SortedDictionary<string, string>();
		foreach (KeyValuePair<string, string> item in dictionary)
		{
			string[] oAUTH_HEADER_PARAMS = OAUTH_HEADER_PARAMS;
			foreach (string text in oAUTH_HEADER_PARAMS)
			{
				if (text.Contains(item.Key))
				{
					sortedDictionary.Add(item.Key, item.Value);
				}
			}
		}
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = true;
		foreach (KeyValuePair<string, string> item2 in sortedDictionary)
		{
			if (flag)
			{
				flag = false;
				stringBuilder.AppendFormat("{0}=\"{1}\"", UrlEncode(item2.Key), UrlEncode(item2.Value));
			}
			else
			{
				stringBuilder.AppendFormat(",{0}=\"{1}\"", UrlEncode(item2.Key), UrlEncode(item2.Value));
			}
		}
		string text2 = string.Format("OAuth {0}", stringBuilder.ToString());
		Debug.Log(text2);
		return text2;
	}

	public string NormalizeUrl(string url)
	{
		Uri uri = new Uri(url);
		string text = string.Format("{0}://{1}", uri.Scheme, uri.Host);
		if ((!(uri.Scheme == "http") || uri.Port != 80) && (!(uri.Scheme == "https") || uri.Port != 443))
		{
			text = text + ":" + uri.Port;
		}
		return text + uri.AbsolutePath;
	}

	private string UrlEncode(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return string.Empty;
		}
		value = Uri.EscapeDataString(value);
		value = Regex.Replace(value, "(%[0-9a-f][0-9a-f])", (Match c) => c.Value.ToUpper());
		value = value.Replace("(", "%28").Replace(")", "%29").Replace("$", "%24")
			.Replace("!", "%21")
			.Replace("*", "%2A")
			.Replace("'", "%27");
		value = value.Replace("%7E", "~");
		return value;
	}

	private string makeStringForSignature(IEnumerable<KeyValuePair<string, string>> parameters)
	{
		StringBuilder stringBuilder = new StringBuilder();
		SortedDictionary<string, string> sortedDictionary = new SortedDictionary<string, string>();
		foreach (KeyValuePair<string, string> parameter in parameters)
		{
			sortedDictionary.Add(parameter.Key, parameter.Value);
		}
		foreach (KeyValuePair<string, string> item in sortedDictionary)
		{
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append("&");
			}
			stringBuilder.Append(string.Format("{0}={1}", UrlEncode(item.Key), UrlEncode(item.Value)));
		}
		return UrlEncode(stringBuilder.ToString());
	}
}
