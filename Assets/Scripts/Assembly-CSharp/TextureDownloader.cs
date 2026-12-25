using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using DynamicAtlas;
using Nyanko;
using UnityEngine;

public class TextureDownloader : Singleton<TextureDownloader>
{
	public class DownLoadTask
	{
		public string assetBundlePath = string.Empty;

		public LoadCommand command;

		public bool hasStarted;

		public DownLoadTask(string assetBundlePath, LoadCommand command)
		{
			this.assetBundlePath = assetBundlePath;
			this.command = command;
			hasStarted = false;
		}
	}

	private struct kvp
	{
		public string name;

		public int version;
	}

	[CompilerGenerated]
	private sealed class _003CCreateCacheFile_003Ec__Iterator39F : IEnumerator, IDisposable, IEnumerator<object>
	{
		internal bool _003ChasDiskError_003E__0;

		internal WWW www;

		internal LoadCommand command;

		internal string _003CcacheDir_003E__1;

		internal string _003CtmpName_003E__2;

		internal string _003CtmpPath_003E__3;

		internal string _003CcachePath_003E__4;

		internal Exception _003Ce_003E__5;

		internal Action<LoadCommand> onSuccess;

		internal Action<LoadCommand> onFailed;

		internal int _0024PC;

		internal object _0024current;

		internal WWW _003C_0024_003Ewww;

		internal LoadCommand _003C_0024_003Ecommand;

		internal Action<LoadCommand> _003C_0024_003EonSuccess;

		internal Action<LoadCommand> _003C_0024_003EonFailed;

		internal TextureDownloader _003C_003Ef__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002Eget_Current();
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return _0024current;
			}
		}

		[DebuggerHidden]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002Eget_Current()
		{
			return _0024current;
		}

		public bool MoveNext()
		{
			int num = _0024PC;
			_0024PC = -1;
			if (num == 0)
			{
				_003ChasDiskError_003E__0 = false;
				try
				{
					if ((!www.url.StartsWith("jar:file://") && !www.url.StartsWith("file://")) || command.preSetFlag)
					{
						_003CcacheDir_003E__1 = Singleton<ResourceManager>.I.GetCacheDirectory();
						if (!Directory.Exists(_003CcacheDir_003E__1))
						{
							Directory.CreateDirectory(_003CcacheDir_003E__1);
						}
						_003CtmpName_003E__2 = Convert.ToString(Time.time * 1000f) + "_" + UnityEngine.Random.Range(0, 1000) + "_" + UnityEngine.Random.Range(0, 1000);
						_003CtmpPath_003E__3 = _003C_003Ef__this.CreateCachePath(_003CtmpName_003E__2);
						if (command.Path.IndexOf("/") >= 0)
						{
							Directory.CreateDirectory(_003CtmpPath_003E__3.Substring(0, _003CtmpPath_003E__3.LastIndexOf("/") + 1) + command.Path.Substring(0, command.Path.IndexOf("/")));
						}
						_003CcachePath_003E__4 = _003C_003Ef__this.CreateCachePath(command.Path);
						if (!command.preSetFlag || !File.Exists(_003CcachePath_003E__4))
						{
							if (File.Exists(_003CcachePath_003E__4))
							{
								Debug.Log("BB 3");
								File.Delete(_003CcachePath_003E__4);
							}
							File.WriteAllBytes(_003CcachePath_003E__4, www.bytes);
							Debug.Log("A-7 " + _003CtmpPath_003E__3 + " " + _003CcachePath_003E__4);
						}
					}
				}
				catch (Exception ex)
				{
					_003Ce_003E__5 = ex;
					Debug.LogError("[ResourceManager] failed to write a downloaded asset to file cache. : " + www.url + " error:" + _003Ce_003E__5);
					_003ChasDiskError_003E__0 = true;
				}
				finally
				{
					_003C_003E__Finally0();
				}
				if (onSuccess != null && !_003ChasDiskError_003E__0)
				{
					onSuccess(command);
				}
				if (onFailed != null && _003ChasDiskError_003E__0)
				{
					onFailed(command);
				}
			}
			return false;
		}

		[DebuggerHidden]
		public void Dispose()
		{
			_0024PC = -1;
		}

		[DebuggerHidden]
		public void Reset()
		{
			throw new NotSupportedException();
		}

		private void _003C_003E__Finally0()
		{
			if (www.assetBundle != null)
			{
				www.assetBundle.Unload(true);
			}
			www.Dispose();
			www = null;
		}
	}

	private const float TIMEOUT_TIME = 10f;

	private const int MAX_DOWNLOAD_LINE = 6;

	private const string DOWNLOAD_ASSET_LIST_PREFSNAME = "DownloadAssetList";

	private float saveWaitTime;

	private List<DownLoadTask> m_DownLoadTasks = new List<DownLoadTask>();

	private Dictionary<string, ReferenceCountingAsset> cached_resource = new Dictionary<string, ReferenceCountingAsset>();

	public Dictionary<string, int> m_DownloadList = new Dictionary<string, int>();

	public Dictionary<string, int> m_CompleteDownloadList = new Dictionary<string, int>();

	public bool m_HasDownloadErrorOccured;

	public static int GetVersion(string path, int def = 0)
	{
		if (!HasKey(path))
		{
			return def;
		}
		return PlayerPrefs.GetInt(HTTP.Unity_Version + "/" + path);
	}

	public static bool HasKey(string path)
	{
		return PlayerPrefs.HasKey(HTTP.Unity_Version + "/" + path);
	}

	public static void SetVersion(string path, int version)
	{
		PlayerPrefs.SetInt(HTTP.Unity_Version + "/" + path, version);
	}

	protected override void Initialize()
	{
	}

	public float Progress()
	{
		return (float)m_CompleteDownloadList.Count / (float)m_DownloadList.Count;
	}

	public bool IsDone()
	{
		return m_CompleteDownloadList.Count == m_DownloadList.Count;
	}

	public bool HasErrorOccured()
	{
		return m_HasDownloadErrorOccured;
	}

	public void PrePareDownload()
	{
		foreach (KeyValuePair<string, int> download in m_DownloadList)
		{
			string key = download.Key;
			int num = download.Value;
			Action<ResourceHolder> oncomplete = (ResourceHolder _) =>
			{
			};
			Action<bool> onfailed = (bool _) =>
			{
			};
			ResourceLoader.PRIORITY priority = ResourceLoader.PRIORITY.MAX;
			bool isStoreLocal = true;
			if (HasKey(key))
			{
				num = Math.Max(num, GetVersion(key));
			}
			bool preset = false;
			if (num <= 0)
			{
				preset = true;
			}
			LoadCommand loadCommand = new LoadCommand(key, oncomplete, onfailed, priority, preset, isStoreLocal, num);
			string assetBundlePath = HTTP.CreateAssetBundleURL(loadCommand.Path, loadCommand.Version, loadCommand.isStoreLocal);
			m_DownLoadTasks.Add(new DownLoadTask(assetBundlePath, loadCommand));
		}
	}

	public bool HasAllTextureDownloaded()
	{
		foreach (DownLoadTask downLoadTask in m_DownLoadTasks)
		{
			string path = CreateCachePath(downLoadTask.command.Path);
			if (File.Exists(path))
			{
				continue;
			}
			return false;
		}
		return true;
	}

	public IEnumerator _StartDownload()
	{
		m_CompleteDownloadList = new Dictionary<string, int>(m_DownLoadTasks.Count);
		m_HasDownloadErrorOccured = false;
		int donloadCounter = 0;
		List<kvp> versionList = new List<kvp>();
		int i = 0;
		while (i < m_DownLoadTasks.Count && !m_HasDownloadErrorOccured)
		{
			if (donloadCounter < 6)
			{
				donloadCounter++;
				string cachePath = CreateCachePath(m_DownLoadTasks[i].command.Path);
				if (File.Exists(cachePath))
				{
					AddCompleteList(m_DownLoadTasks[i].command);
					donloadCounter--;
				}
				else
				{
					HTTP.RequestAssetBundles2(m_DownLoadTasks[i].assetBundlePath, m_DownLoadTasks[i].command, (int index) =>
					{
					}, (float progress) =>
					{
					}, (List<WWW> wwwList, ErrorCode error_code, LoadCommand command) =>
					{
						if (command != null)
						{
							if (error_code != ErrorCode.NON_ERROR || wwwList == null || wwwList.Count <= 0)
							{
								Debug.LogError("Texture Download error occured. ");
								m_HasDownloadErrorOccured = true;
							}
							else
							{
								StartCoroutine(CreateCacheFile(wwwList[0], command, (LoadCommand c) =>
								{
									kvp item = new kvp
									{
										name = c.Path,
										version = c.Version
									};
									if (!m_HasDownloadErrorOccured)
									{
										versionList.Add(item);
										donloadCounter--;
										AddCompleteList(c);
									}
								}, (LoadCommand c) =>
								{
									m_HasDownloadErrorOccured = true;
								}));
							}
						}
					}, 10f);
					yield return null;
				}
				i++;
				if (i % 10 == 0)
				{
					yield return null;
				}
			}
			else
			{
				yield return null;
			}
		}
		if (!m_HasDownloadErrorOccured)
		{
			while (!IsDone())
			{
				yield return null;
			}
		}
		else
		{
			StopAllCoroutines();
			yield return null;
		}
		int counter = 0;
		foreach (kvp file in versionList)
		{
			if (GetVersion(file.name, file.version - 1) != file.version)
			{
				SetVersion(file.name, file.version);
				counter++;
			}
			if (counter % 5 == 0)
			{
				yield return null;
			}
		}
	}

	private void AddCompleteList(LoadCommand command)
	{
		if (m_CompleteDownloadList.ContainsKey(command.Path))
		{
			Debug.LogWarning("Already added to complete list. " + command.Path);
		}
		else
		{
			m_CompleteDownloadList.Add(command.Path, command.Version);
		}
	}

	private IEnumerator CreateCacheFile(WWW www, LoadCommand command, Action<LoadCommand> onSuccess, Action<LoadCommand> onFailed)
	{
		bool hasDiskError = false;
		try
		{
			if ((!www.url.StartsWith("jar:file://") && !www.url.StartsWith("file://")) || command.preSetFlag)
			{
				string cacheDir = Singleton<ResourceManager>.I.GetCacheDirectory();
				if (!Directory.Exists(cacheDir))
				{
					Directory.CreateDirectory(cacheDir);
				}
				string tmpName = Convert.ToString(Time.time * 1000f) + "_" + UnityEngine.Random.Range(0, 1000) + "_" + UnityEngine.Random.Range(0, 1000);
				string tmpPath = CreateCachePath(tmpName);
				if (command.Path.IndexOf("/") >= 0)
				{
					Directory.CreateDirectory(tmpPath.Substring(0, tmpPath.LastIndexOf("/") + 1) + command.Path.Substring(0, command.Path.IndexOf("/")));
				}
				string cachePath = CreateCachePath(command.Path);
				if (!command.preSetFlag || !File.Exists(cachePath))
				{
					if (File.Exists(cachePath))
					{
						Debug.Log("BB 3");
						File.Delete(cachePath);
					}
					File.WriteAllBytes(cachePath, www.bytes);
					Debug.Log("A-7 " + tmpPath + " " + cachePath);
				}
			}
		}
		catch (Exception ex)
		{
			Exception e = ex;
			Debug.LogError("[ResourceManager] failed to write a downloaded asset to file cache. : " + www.url + " error:" + e);
			hasDiskError = true;
		}
		finally
		{
			if (www.assetBundle != null)
			{
				www.assetBundle.Unload(true);
			}
			www.Dispose();
		}
		if (onSuccess != null && !hasDiskError)
		{
			onSuccess(command);
		}
		if (onFailed != null && hasDiskError)
		{
			onFailed(command);
		}
		yield break;
	}

	public void GetDownLoadList(Action onSuccess, Action onFailed)
	{
		m_DownloadList = new Dictionary<string, int>();
		Singleton<HTTPRequest2>.I.RequestAPI("/user/assettexturelist", (UserAssetListModel2 userAssetList) =>
		{
			if (!userAssetList.IsError())
			{
				List<AssetBundleModel> downloadTextureList = userAssetList.downloadTextureList;
				if (downloadTextureList != null)
				{
					for (int i = 0; i < downloadTextureList.Count; i++)
					{
						m_DownloadList.Add(downloadTextureList[i].name, downloadTextureList[i].version);
					}
					PlayerPrefs.SetString(HTTP.Unity_Version + "/DownloadAssetList", Nyanko.JSONSerializer.Serialize(downloadTextureList));
				}
			}
			onSuccess();
		}, () =>
		{
			bool flag = false;
			try
			{
				string text = PlayerPrefs.GetString(HTTP.Unity_Version + "/DownloadAssetList");
				List<AssetBundleModel> list = new List<AssetBundleModel>();
				if (!string.IsNullOrEmpty(text))
				{
					list = Nyanko.JSONSerializer.Deserialize<List<AssetBundleModel>>(text);
					for (int i = 0; i < list.Count; i++)
					{
						m_DownloadList.Add(list[i].name, list[i].version);
					}
					flag = true;
				}
			}
			catch (Exception)
			{
			}
			if (flag)
			{
				onSuccess();
			}
			else
			{
				onFailed();
			}
		}, null, false);
	}

	private string GetCacheDirectory()
	{
		return Path.Combine(ImageCache.CACHE_PATH, "assets") + "/" + HTTP.Unity_Version;
	}

	private string CreateCachePath(string name)
	{
		return Path.Combine(GetCacheDirectory(), name);
	}
}
