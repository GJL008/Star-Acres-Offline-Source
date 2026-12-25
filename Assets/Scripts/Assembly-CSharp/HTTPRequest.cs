using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Text.RegularExpressions;
using UnityEngine;

[Serializable]
public class HTTPRequest
{
	public const float m_RetryWait = 0.5f;

	public RequestStatus Status;

	public RequestType RequestFileType;

	public float mTimeOut = 5f;

	public int mRetryCount = 30;

	public WWW www;

	public string error;

	public void SetTimeOut(float timeout)
	{
		mTimeOut = timeout;
	}

	public void Abort()
	{
		www.Dispose();
	}

	public IEnumerator Request<T>(string URL, int retryCount, object postData, WWWProgressChanged wwwProgressChanged, WWWResponce wwwResponce, WWWJSONResponce<T> wwwJsonResponce, WWWFailed wwwFailed) where T : new()
	{
		if (URL.StartsWith("http:", StringComparison.OrdinalIgnoreCase) ||
			URL.StartsWith("https:", StringComparison.OrdinalIgnoreCase))
		{
			error = "Offline";
			Status = RequestStatus.ERROR_FATAL;
			wwwFailed?.Invoke(error);
			yield break;
		}
		bool isCache = false;
		Status = RequestStatus.INIT;
		float time = 0f;
		float progress = 0f;
		WWWForm wwwForm = CreateRequestFormData(postData);
		do
		{
			Status = RequestStatus.CONNECTING;
			progress = 0f;
			Dictionary<string, string> requestHeaders = new Dictionary<string, string> { 
			{
				"Cookie",
				CookieManager.GetCookie()
			} };
			if (URL.Contains(".unity3d"))
			{
				while (!Caching.ready)
				{
					yield return null;
				}
				www = new WWW(URL, null, requestHeaders);
				RequestFileType = RequestType.ASSETBUNDLE;
			}
			else
			{
				if (URL.Contains(".jpg") || URL.Contains(".png"))
				{
					if (ImageCache.URLisCached(URL))
					{
						URL = ImageCache.URLToFileUrl(URL);
						isCache = true;
					}
					RequestFileType = RequestType.IMAGE;
				}
				else
				{
					RequestFileType = RequestType.GENERAL;
				}
				if (wwwForm == null)
				{
					www = new WWW(URL, null, requestHeaders);
				}
				else
				{
					www = new WWW(URL, wwwForm.data, requestHeaders);
				}
			}
			if (ResourceManager.IsLogEnable)
			{
				Debug.Log("URL:" + URL + " LEFT TRY:" + retryCount);
			}
			if (wwwProgressChanged != null)
			{
				wwwProgressChanged(0f);
			}
			while (!www.isDone && www.error == null && Status == RequestStatus.CONNECTING)
			{
				if (www.progress != progress)
				{
					time = 0f;
					progress = www.progress;
					if (wwwProgressChanged != null)
					{
						wwwProgressChanged(progress);
					}
				}
				else
				{
					time += Time.deltaTime;
				}
				if (time > mTimeOut)
				{
					Status = RequestStatus.TIMEOUT;
				}
				yield return new WaitForEndOfFrame();
			}
			if (!string.IsNullOrEmpty(www.error) || Status == RequestStatus.TIMEOUT)
			{
				if (wwwProgressChanged != null)
				{
					wwwProgressChanged(progress);
				}
				if (!string.IsNullOrEmpty(www.error))
				{
					Debug.LogError(URL + " www request has got error. " + www.error);
					if (www.assetBundle != null)
					{
						wwwResponce(www, www.bytes);
						break;
					}
				}
				string errorMessage = string.Empty;
				if (Status == RequestStatus.TIMEOUT)
				{
					errorMessage = "timeout";
					yield return new WaitForSeconds(0.5f);
				}
				else
				{
					if (www.error.Contains("404") || www.error.Contains("403") || www.error.Contains("500"))
					{
						if (wwwFailed != null)
						{
							wwwFailed(www.error);
						}
						error = www.error;
						Status = RequestStatus.ERROR_FATAL;
						break;
					}
					errorMessage = www.error;
					Status = RequestStatus.ERROR_UNKNOWN;
					yield return new WaitForSeconds(0.5f);
				}
				www.Dispose();
				if (retryCount == 0)
				{
					Status = RequestStatus.ERROR_TIMEOUTLIMIT;
					if (wwwFailed != null)
					{
						error = errorMessage;
						wwwFailed(errorMessage);
					}
					break;
				}
				continue;
			}
			Status = RequestStatus.DONE;
			if (wwwProgressChanged != null)
			{
				wwwProgressChanged(1f);
			}
			if (www.responseHeaders.ContainsKey("SET-COOKIE") && Singleton<CookieManager>.I.IsValidCookie(www.responseHeaders["SET-COOKIE"]))
			{
				CookieManager.SetCookie(www.responseHeaders["SET-COOKIE"]);
			}
			if (RequestFileType == RequestType.IMAGE && !isCache)
			{
				Debug.Log(www.bytes);
				ImageCache.writeCache(URL, www.bytes, null);
			}
			if (wwwResponce != null)
			{
				wwwResponce(www, www.bytes);
			}
			else if (wwwJsonResponce != null)
			{
				string text = Regex.Unescape(www.text);
				if (text == "[]")
				{
					wwwJsonResponce(data: new T(), www: www);
					break;
				}
				wwwJsonResponce(data: JSONSerializer.Deserialize<T>(text), www: www);
			}
			break;
		}
		while (retryCount-- > 0);
	}

	private void wwwJsonResponce<T1>(WWW www, object data)
	{
		throw new NotImplementedException();
	}

	public WWWForm CreateRequestFormData(object postData)
	{
		if (postData == null)
		{
			return null;
		}
		WWWForm wWWForm = new WWWForm();
		if (postData is Hashtable)
		{
			foreach (DictionaryEntry item in (Hashtable)postData)
			{
				string value = item.Value.ToString();
				wWWForm.AddField(item.Key.ToString(), value);
			}
		}
		else
		{
			FieldInfo[] fields = postData.GetType().GetFields();
			FieldInfo[] array = fields;
			foreach (FieldInfo fieldInfo in array)
			{
				wWWForm.AddField(fieldInfo.Name, fieldInfo.GetValue(postData).ToString());
			}
		}
		return wWWForm;
	}

	public void ToDestroy()
	{
		www.Dispose();
		www = null;
	}

	public float getProgerssValue()
	{
		if (www != null && !www.isDone && www.error == null)
		{
			return www.progress;
		}
		return 0f;
	}
}
