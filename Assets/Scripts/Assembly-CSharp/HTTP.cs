using System;
using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

public class HTTP : Singleton<HTTP>
{
	private string[] m_HostList = new string[9] { "localhost:8110", "test.nyankous.colopl.jp", "stg.nyankous.colopl.jp", "nyankous.colopl.jp", "stg.nyankous.colopl.jp", "a.nyankous.colopl.jp", "rc.nyankous.colopl.jp", "rc2.nyankous.colopl.jp", "stg2.nyankous.colopl.jp" };

	private string[] m_AssetHostList = new string[9] { "localhost:8110", "test.nyankous.colopl.jp", "stg.nyankous.colopl.jp", "i.nyankous.colopl.jp", "stg.nyankous.colopl.jp", "i.nyankous.colopl.jp", "rc.nyankous.colopl.jp", "rc2.nyankous.colopl.jp", "stg2.nyankous.colopl.jp" };

	public static string RoutingRulesDef = "undispensable";

	private Dictionary<string, string> m_RoutingRules = new Dictionary<string, string>
	{
		{ "^BGM", "sound/bgm" },
		{ "^SE", "sound/se" },
		{ "^JIN", "sound/jingle" },
		{ ".param", "indispensable" },
		{ "^Item[0-9][0-9][0-9][0-9]", "undispensable" }
	};

	public float TimeOut = 5f;

	public int TryCount = 5;

	public HTTP_HOST HttpHostType;

	public string HostName = string.Empty;

	public string Prefix = string.Empty;

	public string AssetHostName = string.Empty;

	public string AssetPrefix = "/assets";

	public List<HTTPRequest> RequestList = new List<HTTPRequest>();

	public WWWFatalHandler wwwFatalHandler;

	public static string Unity_Version
	{
		get
		{
			return "5.0";
		}
	}

	private static string AssetBundleBasePath
	{
		get
		{
			if (Singleton<HTTP>.I.HttpHostType == HTTP_HOST.STG || Singleton<HTTP>.I.HttpHostType == HTTP_HOST.STG_US || Singleton<HTTP>.I.HttpHostType == HTTP_HOST.UNIT)
			{
				return "http://" + Singleton<HTTP>.I.AssetHostName + Singleton<HTTP>.I.AssetPrefix + "/dev/" + Unity_Version;
			}
			return "http://" + Singleton<HTTP>.I.AssetHostName + Singleton<HTTP>.I.AssetPrefix + "/" + Unity_Version;
		}
	}

	private static string StreamBasePath
	{
		get
		{
			Debug.Log(ResourceManager.GetStreamingDirectory() + Unity_Version);
			return ResourceManager.GetStreamingDirectory() + Unity_Version;
		}
	}

	protected override void Initialize()
	{
	}

	public void Start()
	{
		HostName = m_HostList[(int)HttpHostType];
		AssetHostName = m_AssetHostList[(int)HttpHostType];
		SetTimeOut(TimeOut);
	}

	public static void SetTimeOut(float timeout)
	{
		Singleton<HTTP>.GetInstance().TimeOut = timeout;
	}

	private void m_Request(string URL, object postData, WWWProgressChanged wwwProgressChanged, WWWResponce wwwResponce, WWWFailed wwwFailed)
	{
		HTTPRequest hTTPRequest = new HTTPRequest();
		hTTPRequest.SetTimeOut(Singleton<HTTP>.GetInstance().TimeOut);
		StartCoroutine(hTTPRequest.Request<object>(URL, 10, postData, wwwProgressChanged, wwwResponce, null, wwwFailed));
		RequestList.Add(hTTPRequest);
		StartCoroutine(CheckNodeStatus());
	}

	public static void Request(string URL, object postData, WWWProgressChanged wwwProgressChanged, WWWResponce wwwResponce, WWWFailed wwwFailed)
	{
		Singleton<HTTP>.GetInstance().m_Request(URL, postData, wwwProgressChanged, wwwResponce, wwwFailed);
	}

	private void m_RequestJson<T>(string apiName, bool isSecure, object postData, WWWProgressChanged wwwProgressChanged, WWWJSONResponce<T> wwwJSONResponce, WWWFailed wwwFailed) where T : new()
	{
		HTTPRequest hTTPRequest = new HTTPRequest();
		string uRL = CreateURL(isSecure, apiName);
		hTTPRequest.SetTimeOut(Singleton<HTTP>.GetInstance().TimeOut);
		StartCoroutine(hTTPRequest.Request(uRL, 10, postData, wwwProgressChanged, null, wwwJSONResponce, wwwFailed));
		RequestList.Add(hTTPRequest);
		StartCoroutine(CheckNodeStatus());
	}

	public static void RequestJson<T>(string URL, bool isSecure, object postData, WWWProgressChanged wwwProgressChanged, WWWJSONResponce<T> wwwJSONResponce, WWWFailed wwwFailed) where T : new()
	{
		Singleton<HTTP>.GetInstance().m_RequestJson(URL, isSecure, postData, wwwProgressChanged, wwwJSONResponce, wwwFailed);
	}

	private void m_RequestAssetBundles(string URLList, LoadCommand command, WWWRequestIndexChanged wwwRequestIndexChanged, WWWMultiRequestProgress wwwMultiRequestProgress, WWWAllRequestCompleted wwwAllRequestCompleted, float timeOut)
	{
		if (!string.IsNullOrEmpty(URLList) && command != null)
		{
			HTTPRequest hTTPRequest = new HTTPRequest();
			Singleton<HTTP>.GetInstance().StartCoroutine(hTTPRequest.Request<object>(URLList, Singleton<HTTP>.GetInstance().TryCount, null, null, null, null, null));
			Singleton<HTTP>.GetInstance().StartCoroutine(CheckMultiRequestStatus(hTTPRequest, command, wwwRequestIndexChanged, wwwMultiRequestProgress, wwwAllRequestCompleted));
		}
	}

	public static void RequestAssetBundles2(string URLList, LoadCommand command, WWWRequestIndexChanged wwwRequestIndexChanged, WWWMultiRequestProgress wwwMultiRequestProgress, WWWAllRequestCompleted wwwAllRequestCompleted, float timeOut)
	{
		Singleton<HTTP>.GetInstance().m_RequestAssetBundles(URLList, command, wwwRequestIndexChanged, wwwMultiRequestProgress, wwwAllRequestCompleted, timeOut);
	}

	public float ListSum(ref List<HTTPRequest> list)
	{
		float num = 0f;
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i] != null)
			{
				num += list[i].getProgerssValue();
			}
		}
		return num;
	}

	private IEnumerator CheckNodeStatus()
	{
		while (RequestList.Count > 0)
		{
			RequestList.RemoveAll((HTTPRequest r) => r.Status == RequestStatus.DONE);
			yield return new WaitForEndOfFrame();
		}
	}

	private IEnumerator CheckMultiRequestStatus(HTTPRequest aNode, LoadCommand command, WWWRequestIndexChanged requestChanged, WWWMultiRequestProgress progressChanged, WWWAllRequestCompleted completed)
	{
		float totalProgress = 0f;
		List<WWW> succeededWWWs = new List<WWW>();
		while (aNode.Status != RequestStatus.ERROR_FATAL && aNode.Status != RequestStatus.ERROR_UNKNOWN && aNode.Status != RequestStatus.ERROR_TIMEOUTLIMIT)
		{
			if (aNode.Status == RequestStatus.DONE)
			{
				succeededWWWs.Add(aNode.www);
				if (requestChanged != null)
				{
					requestChanged(succeededWWWs.Count);
				}
				break;
			}
			yield return new WaitForEndOfFrame();
		}
		if (progressChanged != null)
		{
			progressChanged(totalProgress);
		}
		if (completed != null)
		{
			completed(succeededWWWs, ErrorCode.NON_ERROR, command);
		}
	}

	public static string CreateHost(bool isSecure)
	{
		string text = ((!isSecure) ? "http://" : "https://");
		return text + Singleton<HTTP>.I.HostName;
	}

	public static string CreateURL(bool isSecure, string apiName)
	{
		if (apiName.StartsWith("file:"))
		{
			return apiName;
		}
		if (apiName.StartsWith("http:"))
		{
			return apiName;
		}
		string text = CreateHost(isSecure);
		return text + Singleton<HTTP>.I.Prefix + apiName;
	}

	public static string CreateNonAjaxURL(bool isSecure, string pageName)
	{
		if (pageName.StartsWith("file:"))
		{
			return pageName;
		}
		if (pageName.StartsWith("http:"))
		{
			return pageName;
		}
		string text = CreateHost(isSecure);
		return text + pageName;
	}

	public static string CreateAssetBundleURL(string assetName, float version, bool isStoreLocal)
	{
		string text = ".android";
		string text2 = RoutingRulesDef;
		foreach (string key in Singleton<HTTP>.I.m_RoutingRules.Keys)
		{
			if (Regex.Match(assetName, key).Success)
			{
				text2 = Singleton<HTTP>.I.m_RoutingRules[key];
				break;
			}
		}
		if (string.IsNullOrEmpty(text2))
		{
			if (!isStoreLocal)
			{
				return AssetBundleBasePath + "/" + assetName + text + ".unity3d?v=" + version;
			}
			return AssetBundleBasePath + "/" + ResourceManager.GetStore() + assetName + text + ".unity3d?v=" + version;
		}
		if (!isStoreLocal)
		{
			return AssetBundleBasePath + "/" + text2 + "/" + assetName + text + ".unity3d?v=" + version;
		}
		return AssetBundleBasePath + "/" + text2 + "/" + ResourceManager.GetStore() + assetName + text + ".unity3d?v=" + version;
	}

	public static string CreateStreamURL(string assetName, float version, bool isStoreLocal)
	{
		string text = ".android";
		string text2 = RoutingRulesDef;
		foreach (string key in Singleton<HTTP>.I.m_RoutingRules.Keys)
		{
			if (Regex.Match(assetName, key).Success)
			{
				text2 = Singleton<HTTP>.I.m_RoutingRules[key];
				break;
			}
		}
		if (string.IsNullOrEmpty(text2))
		{
			if (!isStoreLocal)
			{
				return StreamBasePath + "/" + assetName + text + ".unity3d";
			}
			return StreamBasePath + ResourceManager.GetStore() + assetName + text + ".unity3d";
		}
		if (!isStoreLocal)
		{
			return StreamBasePath + "/" + text2 + "/" + assetName + text + ".unity3d";
		}
		return StreamBasePath + "/" + text2 + "/" + ResourceManager.GetStore() + assetName + text + ".unity3d";
	}

	public static string CreateAssetImageURL(string assetName)
	{
		string text = RoutingRulesDef;
		foreach (string key in Singleton<HTTP>.I.m_RoutingRules.Keys)
		{
			if (assetName.StartsWith(key))
			{
				text = Singleton<HTTP>.I.m_RoutingRules[key];
				break;
			}
		}
		return "http://" + Singleton<HTTP>.I.AssetHostName + "/images/" + text + "/" + assetName + ".png";
	}

	public static string URLToAssetBundleName(string assetURL)
	{
		string text = _GetPlatformExtension();
		Uri uri = new Uri(assetURL);
		Debug.Log(uri.Segments[uri.Segments.Length - 1].Replace(text + ".unity3d", string.Empty));
		return uri.Segments[uri.Segments.Length - 1].Replace(text + ".unity3d", string.Empty);
	}

	private static string _GetPlatformExtension()
	{
		return ".android";
	}

	public static string GetHost()
	{
		return Singleton<HTTP>.I.HostName;
	}

	public static Hashtable MakePostParams(params object[] args)
	{
		Hashtable hashtable = new Hashtable(args.Length / 2);
		if (args.Length % 2 != 0)
		{
			Debug.LogError("Error: Hash requires an even number of arguments!");
			return null;
		}
		for (int i = 0; i < args.Length - 1; i += 2)
		{
			hashtable.Add(args[i], args[i + 1]);
		}
		return hashtable;
	}

	public static Dictionary<string, string> MakePostParams2(params string[] args)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		if (args.Length % 2 != 0)
		{
			Debug.LogError("Error: Hash requires an even number of arguments!");
			return null;
		}
		for (int i = 0; i < args.Length - 1; i += 2)
		{
			dictionary.Add(args[i], args[i + 1]);
		}
		return dictionary;
	}
}
