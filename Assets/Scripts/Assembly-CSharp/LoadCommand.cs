using System;
using System.Collections.Generic;
using DynamicAtlas;

public class LoadCommand
{
	public enum LoadStatus
	{
		WAIT = 0,
		DOWNLOADING = 1,
		COMPLETE = 2
	}

	private LoadStatus status;

	private string path;

	private int version;

	private string cipherKey;

	private ResourceHolder resource_holder;

	private float progress;

	private List<Action<ResourceHolder>> oncompletes = new List<Action<ResourceHolder>>();

	private List<Action<bool>> onfaileds = new List<Action<bool>>();

	public string errorMessage;

	public bool preSetFlag;

	public bool isStoreLocal;

	public ResourceLoader.PRIORITY priority = ResourceLoader.PRIORITY.LOW;

	public int token;

	public LoadStatus Status
	{
		get
		{
			return status;
		}
		set
		{
			status = value;
		}
	}

	public string Path
	{
		get
		{
			return path;
		}
	}

	public int Version
	{
		get
		{
			return version;
		}
	}

	public string CipherKey
	{
		get
		{
			return cipherKey;
		}
	}

	public ResourceHolder ResourceHolder
	{
		get
		{
			return resource_holder;
		}
		set
		{
			resource_holder = value;
		}
	}

	public float Progress
	{
		get
		{
			return progress;
		}
		set
		{
			progress = value;
		}
	}

	public LoadCommand(string path, Action<ResourceHolder> oncomplete, Action<bool> onfailed, ResourceLoader.PRIORITY priority, bool preset, bool isStoreLocal, int version = 1)
	{
		this.path = path;
		onfaileds.Add(onfailed);
		oncompletes.Add(oncomplete);
		this.priority = priority;
		this.version = version;
		preSetFlag = preset;
		this.isStoreLocal = isStoreLocal;
		status = LoadStatus.WAIT;
	}

	public LoadCommand(string path, ResourceLoader.PRIORITY priority, int version)
	{
		this.path = path;
		this.priority = priority;
		this.version = version;
		status = LoadStatus.WAIT;
	}

	public LoadCommand(string path, string encryptionKey, ResourceLoader.PRIORITY priority, int version = 1)
	{
		this.path = path;
		this.priority = priority;
		this.version = version;
		cipherKey = encryptionKey;
		status = LoadStatus.WAIT;
	}

	public void Complete(bool errorFlag = false)
	{
		if (resource_holder != null && resource_holder.Resource != null && string.IsNullOrEmpty(errorMessage) && !errorFlag)
		{
			if (ResourceManager.IsLogEnable)
			{
				Debug.Log("[LoadCommand] Complete Load Path : " + Path + " " + priority);
			}
		}
		else
		{
			Debug.LogWarning("@@@ Complete failed " + path + " " + errorFlag + " " + (resource_holder != null) + " " + (resource_holder != null && resource_holder.Resource != null) + " " + string.IsNullOrEmpty(errorMessage) + " " + errorMessage);
			foreach (Action<bool> onfailed in onfaileds)
			{
				if (onfailed != null)
				{
					onfailed(true);
				}
			}
		}
		foreach (Action<ResourceHolder> oncomplete in oncompletes)
		{
			if (oncomplete != null)
			{
				oncomplete(resource_holder);
			}
		}
		Status = LoadStatus.COMPLETE;
	}

	public void AddCallbacks(Action<ResourceHolder> oncomplete, Action<bool> onfailed)
	{
		oncompletes.Add(oncomplete);
		onfaileds.Add(onfailed);
	}

	public string GetBytesLengthAssetName()
	{
		string text = "android";
		return path + "Length_" + text;
	}
}
