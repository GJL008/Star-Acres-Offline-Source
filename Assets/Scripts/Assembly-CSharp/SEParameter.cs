using UnityEngine;

public class SEParameter : ScriptableObject
{
	public virtual string ROOT_PATH
	{
		get
		{
			return "Assets/Colopl/Resources/" + RESOURCE_BASE_PATH;
		}
	}

	public virtual string RESOURCE_BASE_PATH
	{
		get
		{
			return "SE";
		}
	}

	protected void _Cache(string path)
	{
		AudioClip value = (AudioClip)Resources.Load(path);
		SoundManager.ClipDict.Add(path, value);
	}

	public virtual AudioClip GetClip(string path)
	{
		if (string.IsNullOrEmpty(path))
		{
			Debug.LogWarning("AudioClip path is null");
			return null;
		}
		string text = AssetPathUtils.CombinePaths(RESOURCE_BASE_PATH, path);
		AudioClip audioClip = Resources.Load(text) as AudioClip;
		if (audioClip == null)
		{
			Debug.LogError("Audioclip is not found. path : " + text);
			return null;
		}
		return audioClip;
	}
}
