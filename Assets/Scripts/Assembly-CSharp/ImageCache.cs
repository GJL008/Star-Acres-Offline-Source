using System;
using System.IO;
using UnityEngine;

public static class ImageCache
{
	public static readonly string CACHE_PATH = Application.temporaryCachePath;

	public static string URLToFileUrl(string url)
	{
		Uri uri = new Uri(url);
		return string.Format("file://{0}/{1}", CACHE_PATH, string.Join(string.Empty, uri.Segments));
	}

	public static string URLToFilePath(string url)
	{
		if (url.StartsWith("http"))
		{
			Uri uri = new Uri(url);
			return CACHE_PATH + string.Join(string.Empty, uri.Segments);
		}
		return url.Replace("file://", string.Empty);
	}

	public static bool URLisCached(string URL)
	{
		string path = URLToFilePath(URL);
		if (File.Exists(path))
		{
			return true;
		}
		return false;
	}

	public static byte[] GetCachedData(string url)
	{
		string path = URLToFilePath(url);
		if (File.Exists(path))
		{
			return File.ReadAllBytes(path);
		}
		return null;
	}

	public static void writeCache(string url, byte[] bytes, Action action)
	{
		if (bytes.Length <= 0)
		{
			return;
		}
		string text = URLToFilePath(url);
		Uri uri = new Uri(text);
		string text2 = string.Empty;
		for (int i = 0; i < uri.Segments.Length - 1; i++)
		{
			text2 += uri.Segments[i];
			if (!Directory.Exists(text2))
			{
				Directory.CreateDirectory(text2);
				Debug.LogWarning("Create Directory:" + text2);
			}
		}
		string text3 = Convert.ToString(Time.time * 1000f) + "_" + UnityEngine.Random.Range(0, 1000) + "_" + UnityEngine.Random.Range(0, 1000);
		string text4 = CACHE_PATH + "/" + text3;
		File.WriteAllBytes(text4, bytes);
		Debug.Log("moving path from " + text4);
		Debug.Log("to path " + text);
		if (!File.Exists(text))
		{
			File.Move(text4, text);
		}
		else
		{
			File.Delete(text4);
		}
	}
}
