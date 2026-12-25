using UnityEngine;

public class VoiceParameter : ScriptableObject
{
	public const string m1_asset_bundle_path = "voice_m1";

	public const string m2_asset_bundle_path = "voice_m2";

	public const string m3_asset_bundle_path = "voice_m3";

	public const string f1_asset_bundle_path = "voice_f1";

	public const string f2_asset_bundle_path = "voice_f2";

	public const string f3_asset_bundle_path = "voice_f3";

	public string attack1;

	public string attack2;

	public string combo1;

	public string combo2;

	public string combo3;

	public string combo4;

	public string combo5;

	public string attack_special;

	public string start_skill;

	public string start_dual_skill;

	public string damage;

	public string dead;

	public string battle_start;

	public string slingshot1;

	public string slingshot2;

	public string slingshot3;

	public string slingshot4;

	public string slingshot5;

	public string change;

	public string victory;

	public string decide;

	public string decide2;

	public string thanks;

	public string yes;

	public static AudioClip GetClip(string asset_bundle_path, string path)
	{
		if (string.IsNullOrEmpty(path))
		{
			return null;
		}
		string key = asset_bundle_path + path;
		if (SoundManager.ClipDict.ContainsKey(key))
		{
			return SoundManager.ClipDict[key];
		}
		ResourceHolder resource = Singleton<ResourceManager>.I.GetResource(asset_bundle_path);
		if (resource == null)
		{
			Debug.LogError("Voice AssetBundle is not found : " + asset_bundle_path);
			return null;
		}
		if (!resource.Contains(path))
		{
			Debug.LogError(asset_bundle_path + " dose not contain : " + path);
			return null;
		}
		AudioClip audioClip = (AudioClip)resource.Load(path);
		SoundManager.ClipDict.Add(key, audioClip);
		return audioClip;
	}
}
