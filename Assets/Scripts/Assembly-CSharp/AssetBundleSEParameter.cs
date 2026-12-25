using System.IO;
using UnityEngine;

public class AssetBundleSEParameter : SEParameter
{
	private const string ASSETBUNDLE_PREFIX = "se_";

	public new virtual string ROOT_PATH
	{
		get
		{
			return "Assets/Colopl/Art/" + RESOURCE_BASE_PATH;
		}
	}

	public new virtual string RESOURCE_BASE_PATH
	{
		get
		{
			return "Sound/SE";
		}
	}

	public virtual string CHARA_NAME
	{
		get
		{
			return string.Empty;
		}
	}

	public string ASSETBUNDLE_URL
	{
		get
		{
			return "se_" + CHARA_NAME;
		}
	}

	public override AudioClip GetClip(string path)
	{
		string path2 = "se_" + CHARA_NAME;
		ResourceHolder resource = Singleton<ResourceManager>.I.GetResource(path2);
		if (resource == null)
		{
			return null;
		}
		string fileName = Path.GetFileName(path);
		if (!resource.Contains(fileName))
		{
			return null;
		}
		AudioClip audioClip = resource.Load(fileName) as AudioClip;
		if (audioClip == null)
		{
			return null;
		}
		return audioClip;
	}
}
