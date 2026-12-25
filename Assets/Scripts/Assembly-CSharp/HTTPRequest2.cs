using System;
using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Nyanko;
using UnityEngine;

public class HTTPRequest2 : Singleton<HTTPRequest2>
{
	private enum REQ_TYPE
	{
		API = 0,
		IMG = 1,
		ASSET_BUNDLE = 2
	}

	private enum ERROR_TYPE
	{
		NONE = 0,
		FATAL = 1,
		TIME_OUT = 2
	}

	public enum ENV
	{
		LOCAL = 0,
		TST = 1,
		STG = 2,
		PROD = 3,
		STG_US = 4,
		PROD_US = 5,
		PROD_RC = 6,
		PROD_RC2 = 7,
		STG2 = 8
	}

	private delegate void RequestSuccess(WWW ret);

	private delegate void RequestCompleted(WWW ret, ERROR_TYPE errorType);

	private const int DEFAULT_REQUEST_NUM = 10;

	[SerializeField]
	private float REQ_TIMEOUT = 5f;

	[SerializeField]
	private float RETRY_WAIT = 1f;

	[SerializeField]
	private int MAX_RETRY = 10;

	[SerializeField]
	private ENV m_Env;

	private readonly string[] API_HOSTS = new string[9] { "http://localhost:8110", "http://test.nyankous.colopl.jp", "http://stg.nyankous.colopl.jp", "http://nyankous.nyankous.jp", "http://stg.nyankous.colopl.jp", "http://a.nyankous.colopl.jp", "http://rc.nyankous.colopl.jp", "http://rc2.nyankous.colopl.jp", "http://stg2.nyankous.colopl.jp" };

	private readonly string[] IMG_HOSTS = new string[9] { "http://localhost:8110", "http://test.nyankous.colopl.jp", "http://stg.nyankous.colopl.jp", "http://nyankous.nyankous.jp", "http://stg.nyankous.colopl.jp", "http://a.nyankous.colopl.jp", "http://rc.nyankous.colopl.jp", "http://rc2.nyankous.colopl.jp", "http://stg2.nyankous.colopl.jp" };

	private readonly Dictionary<string, string> m_RoutingRules = new Dictionary<string, string>
	{
		{ "w_", "weapon" },
		{ "b_", "body" },
		{ "h_", "head" },
		{ "a_", "accessory" },
		{ "i_", "item" },
		{ "ParameterIndex", "ai" }
	};

	private UnityEngine.Object m_CriticalSection = new UnityEngine.Object();

	protected override void Initialize()
	{
	}

	public string GetHost(bool use_ssl = false)
	{
		return API_HOSTS[(int)m_Env];
	}

	public void RequestAPI<T>(string api, APISuccess<T> successCallBack, Action failedCallBack = null, string errorMsg = null, bool NetworkConnectFlag = true) where T : BaseModel<T>, new()
	{
		failedCallBack?.Invoke();
	}

	public void RequestAPI<T>(string api, Dictionary<string, string> postData, APISuccess<T> successCallBack, Action failedCallBack = null, string errorMsg = null, bool NetworkConnectFlag = true) where T : BaseModel<T>, new()
	{
		failedCallBack?.Invoke();
	}

	private void ReqesutAPISuccess<T>(WWW www, APISuccess<T> successCallBack) where T : BaseModel<T>, new()
	{
		string text = Regex.Unescape(www.text);
		T ret = ((text == "[]" || string.IsNullOrEmpty(text)) ? new T() : ((typeof(T) == typeof(FriendIslandGetIslandModel)) ? Nyanko.JSONSerializer.Deserialize<T>(text) : JSONSerializer.Deserialize<T>(text)));
		successCallBack(ret);
	}

	public void LoadImage(string imagePath, ImageSuccess successCallBack = null, Action failedCallBack = null)
	{
		failedCallBack?.Invoke();
	}

	private void LoadImageSuccess(WWW www, ImageSuccess successCallBack)
	{
		if (www.texture != null)
		{
			successCallBack(www.texture);
		}
	}

	private IEnumerator Request<T>(REQ_TYPE reqType, string url, WWWForm form, RequestSuccess successCallBack, Action failedCallBack, int retryCount = 1, string errorMsg = null, bool NetworkConnectFlag = true)
	{
		WWW con = ((form == null) ? new WWW(url, null, CreateHeader(reqType)) : new WWW(url, form.data, CreateHeader(reqType)));
		UIController.SetNetworkConnectPanel(NetworkConnectFlag);
		float t = 0f;
		while (true)
		{
			if (con.error != null)
			{
				switch (ParseError(con.error))
				{
				case ERROR_TYPE.FATAL:
					Debug.LogError("Fatal Error");
					UIController.SetNetworkConnectPanel(false);
					ShowErrorDialog<T>(reqType, url, form, successCallBack, failedCallBack, retryCount, errorMsg);
					yield break;
				case ERROR_TYPE.TIME_OUT:
				{
					int num;
					retryCount = (num = retryCount - 1);
					if (num > 0)
					{
						yield return new WaitForSeconds(RETRY_WAIT);
						Debug.Log("Retry Request");
						StartCoroutine(Request<T>(reqType, url, form, successCallBack, failedCallBack, retryCount, errorMsg));
						break;
					}
					Debug.LogError("Timeout by Status Code");
					UIController.SetNetworkConnectPanel(false);
					ShowErrorDialog<T>(reqType, url, form, successCallBack, failedCallBack, retryCount, errorMsg);
					yield break;
				}
				}
			}
			else if (con.isDone)
			{
				UIController.SetNetworkConnectPanel(false);
				if (con.responseHeaders.ContainsKey("SET-COOKIE") && Singleton<CookieManager>.I.IsValidCookie(con.responseHeaders["SET-COOKIE"]))
				{
					CookieManager.SetCookie(con.responseHeaders["SET-COOKIE"]);
				}
				successCallBack(con);
				yield break;
			}
			t += Time.deltaTime;
			if (t >= REQ_TIMEOUT)
			{
				int num;
				retryCount = (num = retryCount - 1);
				if (num <= 0)
				{
					break;
				}
				yield return new WaitForSeconds(RETRY_WAIT);
				Debug.Log("Retry Request + Left " + retryCount);
				StartCoroutine(Request<T>(reqType, url, form, successCallBack, failedCallBack, retryCount, errorMsg));
			}
			yield return null;
		}
		Debug.LogError("TimeOut ");
		UIController.SetNetworkConnectPanel(false);
		ShowErrorDialog<T>(reqType, url, form, successCallBack, failedCallBack, retryCount, errorMsg);
	}

	private void ShowErrorDialog<T>(REQ_TYPE reqType, string url, WWWForm form, RequestSuccess successCallBack, Action failedCallBack, int retryCount = 1, string errorMsg = null)
	{
		if (reqType == REQ_TYPE.API && failedCallBack != null)
		{
			if (errorMsg != null)
			{
				UIController.OpenOkDialogStartCoroutine(string.Empty, errorMsg, failedCallBack, null, true);
			}
			else
			{
				failedCallBack();
			}
		}
	}

	private Dictionary<string, string> CreateHeader(REQ_TYPE reqType)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("Cookie", CookieManager.GetCookie());
		if (Application.systemLanguage == SystemLanguage.Japanese)
		{
			dictionary.Add("Accept-Language", "ja");
		}
		else
		{
			dictionary.Add("Accept-Language", "en");
		}
		dictionary.Add("X-Apv", string.Empty + NetworkNative.getNativeVersionCode());
		return dictionary;
	}

	private ERROR_TYPE ParseError(string error)
	{
		Debug.Log(error);
		if (error.Contains("500") || error.Contains("404") || error.Contains("403"))
		{
			return ERROR_TYPE.FATAL;
		}
		if (error.Contains("502") || error.Contains("503"))
		{
			return ERROR_TYPE.TIME_OUT;
		}
		return ERROR_TYPE.NONE;
	}

	private string GetAssetDir(string assetName)
	{
		foreach (string key in m_RoutingRules.Keys)
		{
			if (assetName.StartsWith(key))
			{
				return m_RoutingRules[key];
			}
		}
		return string.Empty;
	}

	public static string GetURLScheme()
	{
		string result = string.Empty;
		if (Singleton<HTTPRequest2>.I.m_Env == ENV.STG)
		{
			result = "http://stg.nyankous.colopl.jp/r?k=lt&v=";
		}
		else if (Singleton<HTTPRequest2>.I.m_Env == ENV.PROD)
		{
			result = "http://nyankous.colopl.jp/r?k=lt&v=";
		}
		else if (Singleton<HTTPRequest2>.I.m_Env == ENV.PROD_RC)
		{
			result = "http://rc.nyankous.colopl.jp/r?k=lt&v=";
		}
		else if (Singleton<HTTPRequest2>.I.m_Env == ENV.PROD_RC2)
		{
			result = "http://rc2.nyankous.colopl.jp/r?k=lt&v=";
		}
		else if (Singleton<HTTPRequest2>.I.m_Env == ENV.STG_US)
		{
			result = "http://stg.nyankous.colopl.jp/r?k=lt&v=";
		}
		else if (Singleton<HTTPRequest2>.I.m_Env == ENV.PROD_US)
		{
			result = "http://a.nyankous.colopl.jp/r?k=lt&v=";
		}
		else if (Singleton<HTTPRequest2>.I.m_Env == ENV.STG2)
		{
			result = "http://stg2.nyankous.colopl.jp/r?k=lt&v=";
		}
		return result;
	}

	public ENV GetEnv()
	{
		return Singleton<HTTPRequest2>.I.m_Env;
	}

	private string GetImageAssetURL(string imageName, int version)
	{
		string text = string.Empty;
		string empty = string.Empty;
		if (!string.IsNullOrEmpty(imageName) && !imageName.EndsWith(".png") && !imageName.EndsWith(".jpg"))
		{
			text = ".png";
		}
		if (version >= 0)
		{
			empty = "?v=" + version;
			text += empty;
		}
		string text2 = GetAssetDir(imageName) + "/";
		if (text2 == "/")
		{
			text2 = string.Empty;
		}
		string text3 = string.Join("/", new string[2]
		{
			API_HOSTS[(int)m_Env],
			"assets/img/" + text2 + imageName + text
		});
		if (ImageCache.URLisCached(text3))
		{
			return ImageCache.URLToFileUrl(text3);
		}
		Debug.Log(text3);
		return text3;
	}

	private void RequestAPIImpl_New<T>(string api, WWWForm form, APISuccess<T> oncomplete, bool use_ssl = false) where T : BaseModel<T>, new()
	{
		oncomplete?.Invoke(CreateClientErrorResponse<T>(ErrorCode.ERR_UNKNOWN, "Offline"));
	}

	public void RequestAPI_New<T>(string api, APISuccess<T> oncomplete, string errorMsg = null, bool use_ssl = false) where T : BaseModel<T>, new()
	{
		if (api == null)
		{
			Debug.LogError("api Is NULL このエラーがでたら呼んでください  ");
		}
		if (!CheckAndGetCahceData(oncomplete))
		{
			WWWForm wWWForm = new WWWForm();
			wWWForm.AddField("apv", NetworkNative.getNativeVersionName());
			RequestAPIImpl_New(api, wWWForm, oncomplete, use_ssl);
		}
	}

	private IEnumerator Request_New<T>(REQ_TYPE reqType, string url, WWWForm form, RequestCompleted oncomplete, int requestNum = 10, float delay = 0f) where T : BaseModel<T>, new()
	{
		yield return new WaitForSeconds(delay);
		requestNum--;
		using (WWW con = new WWW(url, (form == null) ? null : form.data, CreateHeader(reqType)))
		{
			float t = 0f;
			while (true)
			{
				string error = con.error;
				if (t >= REQ_TIMEOUT)
				{
					error = "SelfTimeOut";
				}
				if (error != null)
				{
					ERROR_TYPE errorType = ParseError(error);
					Debug.LogError(string.Concat("NetworkError [", errorType, "][", error, "] (", requestNum, ")", t.ToString("F3"), " ", url));
					if (DoRetry(errorType) && requestNum > 0)
					{
						yield return new WaitForSeconds(RETRY_WAIT);
						StartCoroutine(Request_New<T>(reqType, url, form, oncomplete, requestNum));
					}
					else
					{
						Singleton<LocalCacheManager>.I.ClearAllCaches();
						oncomplete(con, errorType);
					}
					yield break;
				}
				if (con.isDone)
				{
					break;
				}
				t += Time.deltaTime;
				yield return new WaitForEndOfFrame();
			}
			if (con.responseHeaders.ContainsKey("SET-COOKIE"))
			{
				if (Singleton<CookieManager>.I.IsValidCookie(con.responseHeaders["SET-COOKIE"]))
				{
					CookieManager.SetCookie(con.responseHeaders["SET-COOKIE"]);
				}
				else
				{
					Debug.LogError("is invalid cookie format\trowCookie=" + con.responseHeaders["SET-COOKIE"]);
				}
			}
			oncomplete(con, ERROR_TYPE.NONE);
		}
	}

	public static T CreateClientErrorResponse<T>(ErrorCode errorCode, string errorMessage) where T : BaseModel<T>, new()
	{
		T val = new T
		{
			error = new List<string>()
		};
		List<string> error = val.error;
		int num = (int)errorCode;
		error.Add(num.ToString());
		val.error.Add(GameString.GetString(errorMessage));
		return val;
	}

	private bool DoRetry(ERROR_TYPE errorType)
	{
		if (errorType == ERROR_TYPE.NONE)
		{
			return true;
		}
		return false;
	}

	private bool CheckAndGetCahceData<T>(APISuccess<T> complete) where T : BaseModel<T>
	{
		LocalCacheManager i = Singleton<LocalCacheManager>.I;
		if (i == null)
		{
			return false;
		}
		T val = (T)null;
		Type typeFromHandle = typeof(T);
		switch (typeFromHandle.ToString())
		{
		case "UserMyModel":
			if (i.My != null)
			{
				val = i.My.GetClone() as T;
			}
			break;
		case "UserMyExtModel":
			if (i.MyExt != null)
			{
				val = i.MyExt.GetClone() as T;
			}
			break;
		}
		if (val != null)
		{
			complete(val);
			return true;
		}
		return false;
	}
}
