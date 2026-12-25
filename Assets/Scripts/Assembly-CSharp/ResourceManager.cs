using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using DynamicAtlas;
using UnityEngine;

public class ResourceManager : Singleton<ResourceManager>
{
	[Serializable]
	public class downLoadTask
	{
		public string urlList = string.Empty;

		public LoadCommand command;

		public bool start;

		public bool download;
	}

	public enum ASSET_STATE
	{
		READY = 0,
		ASSET_LIST_EXEC = 1,
		ASSET_LIST_WAIT = 2,
		SOUND_EXEC = 3,
		SOUND_WAIT = 4,
		UNDISPENSABLE_EXEC = 5,
		UNDISPENSABLE_WAIT = 6,
		MIX_EXEC = 7,
		MIX_WAIT = 8,
		FINISH = 9,
		NUM = 10
	}

	[CompilerGenerated]
	private sealed class _003CLoadAssetBundle_003Ec__Iterator32 : IEnumerator, IDisposable, IEnumerator<object>
	{
		internal ReferenceCountingAsset _003Ccounting_asset_003E__0;

		internal LoadCommand command;

		internal WWW www;

		internal TextAsset _003CtextAsset_003E__1;

		internal TextAsset _003CbytesLengthTextAsset_003E__2;

		internal byte[] _003CdecryptedData_003E__3;

		internal int _003CbytesLength_003E__4;

		internal byte[] _003CtmpBytes_003E__5;

		internal AssetBundleCreateRequest _003CasRequest_003E__6;

		internal string _003CcacheDir_003E__7;

		internal string _003CtmpName_003E__8;

		internal string _003CtmpPath_003E__9;

		internal string _003CcachePath_003E__10;

		internal bool _003Cflag_003E__11;

		internal Exception _003Ce_003E__12;

		internal int _0024PC;

		internal object _0024current;

		internal LoadCommand _003C_0024_003Ecommand;

		internal WWW _003C_0024_003Ewww;

		internal ResourceManager _003C_003Ef__this;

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
			uint num = (uint)_0024PC;
			_0024PC = -1;
			switch (num)
			{
			case 0u:
				_003Ccounting_asset_003E__0 = new ReferenceCountingAsset();
				_003Ccounting_asset_003E__0.Version = command.Version;
				if (string.IsNullOrEmpty(command.CipherKey))
				{
					_003Ccounting_asset_003E__0.SetResource(www.assetBundle);
					goto IL_0162;
				}
				_003CtextAsset_003E__1 = www.assetBundle.mainAsset as TextAsset;
				_003CbytesLengthTextAsset_003E__2 = www.assetBundle.LoadAsset(command.GetBytesLengthAssetName()) as TextAsset;
				www.assetBundle.Unload(false);
				_003CdecryptedData_003E__3 = AES.Decrypt(_003CtextAsset_003E__1.bytes, command.CipherKey);
				_003CbytesLength_003E__4 = int.Parse(_003CbytesLengthTextAsset_003E__2.text);
				_003CtmpBytes_003E__5 = new byte[_003CbytesLength_003E__4];
				Array.Copy(_003CdecryptedData_003E__3, _003CtmpBytes_003E__5, _003CbytesLength_003E__4);
				_003CasRequest_003E__6 = AssetBundle.LoadFromMemoryAsync(_003CtmpBytes_003E__5);
				_0024current = _003CasRequest_003E__6;
				_0024PC = 1;
				return true;
			case 1u:
				{
					_003Ccounting_asset_003E__0.SetResource(_003CasRequest_003E__6.assetBundle);
					goto IL_0162;
				}
				IL_0162:
				if (_003C_003Ef__this.cached_resource.ContainsKey(command.Path))
				{
					Debug.LogError("command.Path " + command.Path);
				}
				if (!_003C_003Ef__this.cached_resource.ContainsKey(command.Path))
				{
					_003C_003Ef__this.cached_resource.Add(command.Path, _003Ccounting_asset_003E__0);
					try
					{
						if ((!www.url.StartsWith("jar:file://") && !www.url.StartsWith("file://")) || command.preSetFlag)
						{
							_003CcacheDir_003E__7 = _003C_003Ef__this.GetCacheDirectory();
							if (!Directory.Exists(_003CcacheDir_003E__7))
							{
								Directory.CreateDirectory(_003CcacheDir_003E__7);
							}
							_003CtmpName_003E__8 = Convert.ToString(Time.time * 1000f) + "_" + UnityEngine.Random.Range(0, 1000) + "_" + UnityEngine.Random.Range(0, 1000);
							_003CtmpPath_003E__9 = _003C_003Ef__this.CreateCachePath(_003CtmpName_003E__8);
							if (command.Path.IndexOf("/") >= 0)
							{
								Directory.CreateDirectory(_003CtmpPath_003E__9.Substring(0, _003CtmpPath_003E__9.LastIndexOf("/") + 1) + command.Path.Substring(0, command.Path.IndexOf("/")));
							}
							_003CcachePath_003E__10 = _003C_003Ef__this.CreateCachePath(command.Path);
							_003Cflag_003E__11 = true;
							if (command.preSetFlag && File.Exists(_003CcachePath_003E__10))
							{
								_003Cflag_003E__11 = false;
							}
							if (_003Cflag_003E__11)
							{
								if (IsLogEnable)
								{
									Debug.Log("A-5 " + _003CcachePath_003E__10 + " " + _003CtmpPath_003E__9);
								}
								if (File.Exists(_003CcachePath_003E__10))
								{
									Debug.Log("BB 3");
									File.Delete(_003CcachePath_003E__10);
								}
								File.WriteAllBytes(_003CcachePath_003E__10, www.bytes);
								Debug.Log("A-7 " + _003CtmpPath_003E__9 + " " + _003CcachePath_003E__10);
							}
							if (IsLogEnable)
							{
								Debug.Log("A-9 " + command.Version);
							}
							if (!TextureDownloader.HasKey(command.Path) || TextureDownloader.GetVersion(command.Path) != command.Version)
							{
								TextureDownloader.SetVersion(command.Path, command.Version);
								if (_003C_003Ef__this.saveWaitTime <= 0f)
								{
									_003C_003Ef__this.saveWaitTime = 1f;
								}
							}
						}
					}
					catch (Exception ex)
					{
						_003Ce_003E__12 = ex;
						Debug.LogError("[ResourceManager] failed to write a downloaded asset to file cache. : " + www.url + " error:" + _003Ce_003E__12);
						_003C_003Ef__this.disk_error_flag = true;
					}
					finally
					{
						_003C_003E__Finally0();
					}
					_0024PC = -1;
				}
				else
				{
					command.ResourceHolder = new ResourceHolder(_003Ccounting_asset_003E__0);
					command.Complete();
					command = null;
				}
				break;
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
			www.Dispose();
			command.ResourceHolder = new ResourceHolder(_003Ccounting_asset_003E__0);
			command.Complete();
			command = null;
		}
	}

	private const float TIMEOUT_TIME = 30f;

	public static readonly bool IsLogEnable = false;

	public ItemListParam ItemListData;

	public ItemListParam ItemListData2;

	private Dictionary<string, ReferenceCountingAsset> cached_resource = new Dictionary<string, ReferenceCountingAsset>();

	private Dictionary<string, LoadCommand> download_queue = new Dictionary<string, LoadCommand>();

	private float saveWaitTime;

	public static readonly string GOOGLE_PLAY = "google/";

	public static readonly string APP_STORE = "appstore/";

	public static readonly string AMAZON = "amazon/";

	public static readonly string AU = "au/";

	public static readonly string MAC = "mac/";

	public static readonly string WINDOWS = "win/";

	private bool disk_error_flag;

	private List<AssetBundleModel> m_DownloadAssetList = new List<AssetBundleModel>();

	private List<AssetBundleModel> m_DownloadIndispensableAssetList = new List<AssetBundleModel>();

	private Dictionary<string, AssetBundleModel> m_DownloadUndispensableAssetList = new Dictionary<string, AssetBundleModel>();

	public List<downLoadTask> urlList = new List<downLoadTask>();

	public HashSet<string> urlHaseSet = new HashSet<string>();

	public float DownloadAssetBundlePer;

	private ASSET_STATE m_AssetState;

	public static Dictionary<string, int> DownloadVersionDic = new Dictionary<string, int>();

	public static bool UndispensableAsyncLoadFinish = false;

	private static bool m_CheckAndDownloadAssetBundle = false;

	private static bool m_DownLoadUndispensableList = false;

	private static bool m_DownLoadList = false;

	private static bool m_DownLoadListFailed = false;

	public bool DiskError
	{
		get
		{
			return disk_error_flag;
		}
		set
		{
			disk_error_flag = value;
		}
	}

	public List<AssetBundleModel> DownloadAssetList
	{
		get
		{
			return m_DownloadAssetList;
		}
		set
		{
			m_DownloadAssetList = value;
		}
	}

	public List<AssetBundleModel> DownloadIndispensableAssetist
	{
		get
		{
			return m_DownloadIndispensableAssetList;
		}
		set
		{
			m_DownloadIndispensableAssetList = value;
		}
	}

	public Dictionary<string, AssetBundleModel> DownloadUndispensableAssetist
	{
		get
		{
			return m_DownloadUndispensableAssetList;
		}
		set
		{
			m_DownloadUndispensableAssetList = value;
		}
	}

	public static string GetStore()
	{
		return GOOGLE_PLAY;
	}

	protected override void Initialize()
	{
		UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		StartCoroutine(LoadUpdate());
	}

	public bool CheckResource(string path)
	{
		if (!cached_resource.ContainsKey(path))
		{
			return false;
		}
		return true;
	}

	public ResourceHolder GetResource(string path)
	{
		if (!cached_resource.ContainsKey(path))
		{
			UnityEngine.Object obj = Resources.Load(path);
			if (obj != null)
			{
				ReferenceCountingAsset referenceCountingAsset = new ReferenceCountingAsset();
				referenceCountingAsset.SetResource(obj);
				return new ResourceHolder(referenceCountingAsset);
			}
			return null;
		}
		return new ResourceHolder(cached_resource[path]);
	}

	public bool CheckFileExists(string path)
	{
		return File.Exists(CreateCachePath(path));
	}

	public bool CheckFileExists(string path, int version)
	{
		return File.Exists(CreateCachePath(path)) && !IsNewVersion(path, version);
	}

	public bool CheckMemoryCacheExists(string path)
	{
		return cached_resource.ContainsKey(path);
	}

	public bool IsNewVersion(string path, int version)
	{
		return TextureDownloader.HasKey(path) && TextureDownloader.GetVersion(path) < version;
	}

	public YieldInstruction Load(List<LoadCommand> commands, Action<Dictionary<string, ResourceHolder>> oncomplete, Action<int> load_progress = null, Action<float> file_progress = null)
	{
		foreach (LoadCommand command in commands)
		{
			download_queue.Add(command.Path, command);
		}
		return StartCoroutine(CheckLoadStatus(commands, oncomplete, load_progress, file_progress));
	}

	public void Load(LoadCommand command)
	{
		download_queue.Add(command.Path, command);
	}

	private IEnumerator CheckLoadStatus(List<LoadCommand> commands, Action<Dictionary<string, ResourceHolder>> oncomplete, Action<int> load_progress = null, Action<float> file_progress = null)
	{
		float timer = 0f;
		float time_out_time = 30f * (float)commands.Count;
		while (timer <= time_out_time)
		{
			int complete_num = commands.Where((LoadCommand c) => c.Status == LoadCommand.LoadStatus.COMPLETE).Count();
			if (load_progress != null)
			{
				load_progress(complete_num);
			}
			if (file_progress != null)
			{
			}
			if (complete_num == commands.Count)
			{
				Dictionary<string, ResourceHolder> holder = new Dictionary<string, ResourceHolder>();
				foreach (LoadCommand command in commands)
				{
					if (!holder.ContainsKey(command.Path))
					{
						holder.Add(command.Path, command.ResourceHolder);
					}
				}
				if (oncomplete != null)
				{
					oncomplete(holder);
				}
				yield break;
			}
			yield return null;
		}
		oncomplete(null);
	}

	private IEnumerator CheckLoadStatus(LoadCommand command, Action<string> oncomplete)
	{
		while (command.Status != LoadCommand.LoadStatus.COMPLETE)
		{
			if (command.Status == LoadCommand.LoadStatus.COMPLETE)
			{
				if (oncomplete != null)
				{
					oncomplete(command.Path);
				}
				break;
			}
			yield return null;
		}
	}

	private LoadCommand GetHighPriorityCommand(bool release = false)
	{
		LoadCommand loadCommand = null;
		string key = string.Empty;
		if (download_queue.Count <= 0)
		{
			return null;
		}
		foreach (KeyValuePair<string, LoadCommand> item in download_queue)
		{
			if (loadCommand == null)
			{
				loadCommand = item.Value;
				key = item.Key;
			}
			else if (item.Value.priority < loadCommand.priority)
			{
				loadCommand = item.Value;
				key = item.Key;
			}
		}
		if (release)
		{
			download_queue.Remove(key);
		}
		return loadCommand;
	}

	private LoadCommand GetHighPriorityCommand(bool release, int token)
	{
		LoadCommand loadCommand = null;
		string key = string.Empty;
		if (download_queue.Count <= 0)
		{
			return null;
		}
		foreach (KeyValuePair<string, LoadCommand> item in download_queue)
		{
			if (item.Value.token != token)
			{
				if (loadCommand == null)
				{
					loadCommand = item.Value;
					key = item.Key;
				}
				else if (item.Value.priority < loadCommand.priority)
				{
					loadCommand = item.Value;
					key = item.Key;
				}
			}
		}
		if (release)
		{
			download_queue.Remove(key);
		}
		if (loadCommand != null)
		{
			loadCommand.token = token;
		}
		return loadCommand;
	}

	private void DownloadRequest()
	{
		bool flag = false;
		int num = urlList.FindAll((downLoadTask u) => u.download).Count();
		int frameCount = Time.frameCount;
		List<string> list = new List<string>();
		for (int num2 = 0; num2 < 5; num2++)
		{
			LoadCommand highPriorityCommand = GetHighPriorityCommand(false, frameCount);
			if (highPriorityCommand == null)
			{
				break;
			}
			ReferenceCountingAsset referenceCountingAsset = GetReferenceCountingAsset(highPriorityCommand.Path);
			if (referenceCountingAsset != null)
			{
				if (referenceCountingAsset.Version < highPriorityCommand.Version)
				{
					string path = CreateCachePath(highPriorityCommand.Path);
					if (File.Exists(path))
					{
						File.Delete(path);
					}
				}
				highPriorityCommand.ResourceHolder = new ResourceHolder(referenceCountingAsset);
				highPriorityCommand.Complete();
				list.Add(highPriorityCommand.Path);
				highPriorityCommand = null;
				continue;
			}
			string path2 = highPriorityCommand.Path;
			string path3 = CreateCachePath(path2);
			if (IsNewVersion(path2, highPriorityCommand.Version) && File.Exists(path3))
			{
				File.Delete(path3);
			}
			downLoadTask downLoadTask2 = new downLoadTask();
			if (File.Exists(path3))
			{
				path2 = "file://" + CreateCachePath(path2);
				if (IsLogEnable)
				{
					Debug.Log("[ResourceManager] Cache Same Version : " + path2);
				}
			}
			else
			{
				string text = HTTP.CreateStreamURL(path2, highPriorityCommand.Version, highPriorityCommand.isStoreLocal);
				if (Native.FileExists(text) && highPriorityCommand.preSetFlag)
				{
					path2 = text;
					Debug.Log("[ResourceManager] Preset Loading : " + text);
				}
				else
				{
					if (num >= 4)
					{
						int a = (int)(highPriorityCommand.priority - 1);
						highPriorityCommand.priority = (ResourceLoader.PRIORITY)Mathf.Min(a, 14);
						continue;
					}
					path2 = HTTP.CreateAssetBundleURL(highPriorityCommand.Path, highPriorityCommand.Version, highPriorityCommand.isStoreLocal);
					if (IsLogEnable)
					{
						Debug.Log("[ResourceManager] New Version Server Downloading : " + path2 + " preStreamingPath " + text);
					}
					downLoadTask2.download = true;
				}
			}
			if (!urlHaseSet.Contains(path2))
			{
				list.Add(highPriorityCommand.Path);
				if (downLoadTask2.download)
				{
					num++;
				}
				highPriorityCommand.Status = LoadCommand.LoadStatus.DOWNLOADING;
				if (IsLogEnable)
				{
					Debug.Log("[ResourceManager] Start DownLoad from server : " + path2 + " downloading_command.Version " + highPriorityCommand.Version);
				}
				downLoadTask2.urlList = path2;
				downLoadTask2.command = highPriorityCommand;
				urlList.Add(downLoadTask2);
				urlHaseSet.Add(path2);
			}
		}
		foreach (string item in list)
		{
			download_queue.Remove(item);
		}
		for (int num3 = 0; num3 < urlList.Count; num3++)
		{
			if (urlList[num3].start)
			{
				continue;
			}
			urlList[num3].start = true;
			HTTP.RequestAssetBundles2(urlList[num3].urlList, urlList[num3].command, (int index) =>
			{
			}, (float progress) =>
			{
			}, (List<WWW> wwwList, ErrorCode error_code, LoadCommand command) =>
			{
				if (command != null && (error_code != ErrorCode.NON_ERROR || wwwList == null || wwwList.Count <= 0))
				{
					command.errorMessage = error_code.ToString();
					command.Complete(true);
					command.Status = LoadCommand.LoadStatus.COMPLETE;
					command = null;
				}
				else
				{
					StartCoroutine(LoadAssetBundle(wwwList[0], command));
				}
			}, 30f);
		}
	}

	private void CheckLoadStatus()
	{
		if (Time.frameCount % 3 != 0)
		{
			return;
		}
		for (int i = 0; i < urlList.Count; i++)
		{
			if (urlList[i].start && urlList[i].command.Status == LoadCommand.LoadStatus.COMPLETE)
			{
				string item = urlList[i].urlList;
				if (urlList.Remove(urlList[i]))
				{
					urlHaseSet.Remove(item);
					i--;
				}
			}
		}
	}

	private IEnumerator LoadUpdate()
	{
		while (true)
		{
			yield return null;
			ExecAssetBundleDownload();
			yield return null;
			DownloadRequest();
			yield return new WaitForSeconds(0.2f);
		}
	}

	private void Update()
	{
		CheckLoadStatus();
		List<string> list = new List<string>();
		foreach (KeyValuePair<string, ReferenceCountingAsset> item in cached_resource)
		{
			if (item.Value.IsZeroRefCount())
			{
				list.Add(item.Key);
			}
		}
		foreach (string item2 in list)
		{
			cached_resource[item2].Unload();
			cached_resource.Remove(item2);
		}
		if (saveWaitTime > 0f)
		{
			saveWaitTime -= Time.deltaTime;
			if (saveWaitTime <= 0f)
			{
				PlayerPrefs.Save();
			}
		}
	}

	private IEnumerator LoadAssetBundle(WWW www, LoadCommand command)
	{
		ReferenceCountingAsset counting_asset = new ReferenceCountingAsset
		{
			Version = command.Version
		};
		if (string.IsNullOrEmpty(command.CipherKey))
		{
			counting_asset.SetResource(www.assetBundle);
		}
		else
		{
			TextAsset textAsset = www.assetBundle.mainAsset as TextAsset;
			TextAsset bytesLengthTextAsset = www.assetBundle.LoadAsset(command.GetBytesLengthAssetName()) as TextAsset;
			www.assetBundle.Unload(false);
			byte[] decryptedData = AES.Decrypt(textAsset.bytes, command.CipherKey);
			int bytesLength = int.Parse(bytesLengthTextAsset.text);
			byte[] tmpBytes = new byte[bytesLength];
			Array.Copy(decryptedData, tmpBytes, bytesLength);
			AssetBundleCreateRequest asRequest = AssetBundle.LoadFromMemoryAsync(tmpBytes);
			yield return asRequest;
			counting_asset.SetResource(asRequest.assetBundle);
		}
		if (cached_resource.ContainsKey(command.Path))
		{
			Debug.LogError("command.Path " + command.Path);
		}
		if (!cached_resource.ContainsKey(command.Path))
		{
			cached_resource.Add(command.Path, counting_asset);
			try
			{
				if ((www.url.StartsWith("jar:file://") || www.url.StartsWith("file://")) && !command.preSetFlag)
				{
					yield break;
				}
				string cacheDir = GetCacheDirectory();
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
				bool flag = true;
				if (command.preSetFlag && File.Exists(cachePath))
				{
					flag = false;
				}
				if (flag)
				{
					if (IsLogEnable)
					{
						Debug.Log("A-5 " + cachePath + " " + tmpPath);
					}
					if (File.Exists(cachePath))
					{
						Debug.Log("BB 3");
						File.Delete(cachePath);
					}
					File.WriteAllBytes(cachePath, www.bytes);
					Debug.Log("A-7 " + tmpPath + " " + cachePath);
				}
				if (IsLogEnable)
				{
					Debug.Log("A-9 " + command.Version);
				}
				if (!TextureDownloader.HasKey(command.Path) || TextureDownloader.GetVersion(command.Path) != command.Version)
				{
					TextureDownloader.SetVersion(command.Path, command.Version);
					if (saveWaitTime <= 0f)
					{
						saveWaitTime = 1f;
					}
				}
				yield break;
			}
			catch (Exception ex)
			{
				Exception e = ex;
				Debug.LogError("[ResourceManager] failed to write a downloaded asset to file cache. : " + www.url + " error:" + e);
				disk_error_flag = true;
				yield break;
			}
			finally
			{
				www.Dispose();
				command.ResourceHolder = new ResourceHolder(counting_asset);
				command.Complete();
			}
		}
		command.ResourceHolder = new ResourceHolder(counting_asset);
		command.Complete();
		command = null;
	}

	public ReferenceCountingAsset GetReferenceCountingAsset(string path)
	{
		if (!cached_resource.ContainsKey(path))
		{
			return null;
		}
		return cached_resource[path];
	}

	public string GetCacheDirectory()
	{
		return Path.Combine(ImageCache.CACHE_PATH, "assets") + "/" + HTTP.Unity_Version;
	}

	public string CreateStreamingPath(string name)
	{
		return Path.Combine(GetStreamingDirectory(), name);
	}

	public static string GetStreamingDirectory()
	{
		return Application.streamingAssetsPath + "/";
	}

	private string CreateCachePath(string name)
	{
		return Path.Combine(GetCacheDirectory(), name);
	}

	public void CheckAndDownloadAssetBundle(ResourceLoader.PRIORITY priority, List<AssetBundleModel> list, Action complete, bool showProgressDialog)
	{
		DownloadAssetBundlePer = 0f;
		if (list == null || list.Count <= 0)
		{
			if (complete != null)
			{
				complete();
			}
			return;
		}
		List<LoadCommand> load_commands = new List<LoadCommand>();
		foreach (AssetBundleModel item in list)
		{
			if (showProgressDialog)
			{
				if (!CheckFileExists(item.name, item.version) && !CheckMemoryCacheExists(item.name))
				{
					load_commands.Add(new LoadCommand(item.name, null, priority, item.version));
				}
			}
			else
			{
				load_commands.Add(new LoadCommand(item.name, null, priority, item.version));
			}
		}
		if (load_commands.Count == 0)
		{
			if (complete != null)
			{
				complete();
			}
			return;
		}
		Load(load_commands, (Dictionary<string, ResourceHolder> resources) =>
		{
			if (complete != null)
			{
				complete();
			}
		}, (int load_progress) =>
		{
			if (load_progress == 0 || load_commands.Count == 0)
			{
				DownloadAssetBundlePer = 0f;
			}
			else
			{
				DownloadAssetBundlePer = (float)load_progress / (float)load_commands.Count;
			}
		});
	}

	public bool RequestLoad(string path, Action<ResourceHolder> oncomplete, Action<bool> onfailed, int version, ResourceLoader.PRIORITY priority, bool isStoreLocal)
	{
		AssetBundleModel value = null;
		if (DownloadUndispensableAssetist != null && DownloadUndispensableAssetist.TryGetValue(path, out value))
		{
			version = value.version;
		}
		LoadCommand value2;
		if (download_queue != null && download_queue.TryGetValue(path, out value2))
		{
			value2.priority = (ResourceLoader.PRIORITY)Mathf.Min((int)priority, (int)value2.priority);
			value2.AddCallbacks(oncomplete, onfailed);
			return true;
		}
		LoadCommand loadCommand = null;
		bool preset = false;
		if (TextureDownloader.HasKey(path) && version < TextureDownloader.GetVersion(path))
		{
			version = TextureDownloader.GetVersion(path);
		}
		if (version <= 0)
		{
			preset = true;
		}
		loadCommand = ((!Singleton<ResourceManager>.I.CheckFileExists(path)) ? new LoadCommand(path, oncomplete, onfailed, priority, preset, isStoreLocal, version) : new LoadCommand(path, oncomplete, onfailed, priority, preset, isStoreLocal, version));
		Load(loadCommand);
		return true;
	}

	private void ExecAssetBundleDownload()
	{
		switch (m_AssetState)
		{
		case ASSET_STATE.READY:
			break;
		case ASSET_STATE.ASSET_LIST_EXEC:
			StartCoroutine(DownloadAssetListExec());
			m_AssetState = ASSET_STATE.ASSET_LIST_WAIT;
			break;
		case ASSET_STATE.ASSET_LIST_WAIT:
			if (m_DownLoadList || m_DownLoadListFailed)
			{
				m_AssetState = ASSET_STATE.FINISH;
			}
			break;
		}
	}

	public static IEnumerator DownloadAssetListExec()
	{
		DownLoadList();
		do
		{
			yield return null;
		}
		while (!m_DownLoadList && !m_DownLoadListFailed);
	}

	public static bool CheckDownLoadList(out bool success)
	{
		success = false;
		return true;
	}

	public bool SetPriority(string key, ResourceLoader.PRIORITY priority)
	{
		LoadCommand value = null;
		if (!download_queue.TryGetValue(key, out value))
		{
			return false;
		}
		value.priority = priority;
		return true;
	}

	public void ExecAssetBundle()
	{
		m_AssetState = ASSET_STATE.ASSET_LIST_EXEC;
	}

	public static IEnumerator UndispensableAsyncLoadExec()
	{
		Debug.LogWarning("UndispensableAsyncLoadExec");
		UndispensableAsyncLoadFinish = false;
		do
		{
			yield return null;
		}
		while (!m_DownLoadUndispensableList);
		UndispensableAsyncLoadFinish = true;
		Debug.LogWarning("UndispensableAsyncLoadExec Finish");
	}

	public static AssetBundleModel TestCreateAssetBundle(string name)
	{
		AssetBundleModel assetBundleModel = new AssetBundleModel();
		assetBundleModel.version = 0;
		assetBundleModel.name = name;
		return assetBundleModel;
	}

	public static void CheckAndDownloadAssetBundle(List<AssetBundleModel> list)
	{
		m_CheckAndDownloadAssetBundle = false;
		Singleton<ResourceManager>.I.CheckAndDownloadAssetBundle(ResourceLoader.PRIORITY.INDISPENSABLE, list, () =>
		{
			m_CheckAndDownloadAssetBundle = true;
		}, false);
	}

	public static void DownLoadUndispensableList()
	{
		m_DownLoadUndispensableList = false;
		m_DownLoadUndispensableList = true;
	}

	public void PrepareIndispensable(bool firstFlag, bool isStoreLocal, ref List<string> list, Action oncomplete = null)
	{
		List<LoadCommand> commands = new List<LoadCommand>();
		LoadCommandSet(firstFlag, isStoreLocal, ResourceLoader.PRIORITY.INDISPENSABLE, ref commands, ref list);
		if (commands.Count == 0)
		{
			if (oncomplete != null)
			{
				oncomplete();
			}
			return;
		}
		Load(commands, (Dictionary<string, ResourceHolder> holders) =>
		{
			if (oncomplete != null)
			{
				Debug.LogError("BBBBBB " + holders);
				oncomplete();
			}
		});
	}

	public void LoadCommandSet(bool firstFlag, bool isStoreLocal, ResourceLoader.PRIORITY priority, ref List<LoadCommand> commands, ref List<string> list)
	{
		foreach (string item in list)
		{
			commands.Add(new LoadCommand(item, null, null, priority, firstFlag, isStoreLocal, 0));
		}
	}

	public void DownloadVersionDicStart()
	{
	}

	private IEnumerator IEnumDownloadVersionDic()
	{
		bool success = false;
		if (m_AssetState == ASSET_STATE.READY)
		{
			ExecAssetBundle();
			do
			{
				yield return null;
			}
			while (!CheckDownLoadList(out success));
			if (success)
			{
				DynamicSpriteManager.SetVersionDic(DownloadVersionDic);
			}
			else
			{
				DynamicSpriteManager.SetVersionDic(new Dictionary<string, int>());
			}
		}
	}

	public static void DownLoadList()
	{
		m_DownLoadList = false;
		m_DownLoadListFailed = false;
		Debug.LogWarning("ResourceManager.I.DownloadAssetList " + Singleton<ResourceManager>.I.DownloadAssetList);
		if (Singleton<ResourceManager>.I.DownloadAssetList != null)
		{
			Debug.LogWarning("ResourceManager.I.DownloadAssetList " + Singleton<ResourceManager>.I.DownloadAssetList.Count);
		}
		Singleton<ResourceManager>.I.DownloadAssetList = null;
		Singleton<HTTPRequest2>.I.RequestAPI("/user/assettexturelist", (UserAssetListModel2 userAssetList) =>
		{
			if (!userAssetList.IsError())
			{
				Singleton<ResourceManager>.I.DownloadAssetList = userAssetList.downloadTextureList;
				if (Singleton<ResourceManager>.I.DownloadAssetList != null)
				{
					for (int i = 0; i < Singleton<ResourceManager>.I.DownloadAssetList.Count; i++)
					{
						DownloadVersionDic.Add(Singleton<ResourceManager>.I.DownloadAssetList[i].name, Singleton<ResourceManager>.I.DownloadAssetList[i].version);
					}
				}
			}
			m_DownLoadList = true;
			m_DownLoadListFailed = false;
		}, () =>
		{
			m_DownLoadList = true;
			m_DownLoadListFailed = true;
		}, null, false);
	}
}
