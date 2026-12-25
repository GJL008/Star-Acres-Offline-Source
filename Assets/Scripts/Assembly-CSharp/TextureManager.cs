using System;
using System.Collections.Generic;
using UnityEngine;

public class TextureManager : MonoBehaviour
{
	[Serializable]
	public class MappingInfo_
	{
		public Material material;

		public string texturePath;
	}

	public class MappingInfo
	{
		public Material material;

		public string texturePath;

		public int refcnt;
	}

	[SerializeField]
	private MappingInfo_[] mappingInfo;

	private static Dictionary<Material, MappingInfo> material2info = new Dictionary<Material, MappingInfo>();

	public static void Retains(Material[] materials)
	{
		foreach (Material material in materials)
		{
			Retain(material);
		}
	}

	public static void Retain(Material material)
	{
		MappingInfo value;
		if (material == null || !material2info.TryGetValue(material, out value))
		{
			return;
		}
		if (value.refcnt <= 0)
		{
			Texture2D texture2D = Resources.Load<Texture2D>(value.texturePath);
			if (texture2D != null)
			{
				value.material.mainTexture = texture2D;
				value.refcnt = 1;
			}
			else
			{
				Debug.Log("テクスチャがありません " + value.texturePath);
			}
		}
		else
		{
			value.refcnt++;
		}
	}

	public static void Releases(Material[] materials)
	{
		foreach (Material material in materials)
		{
			Release(material);
		}
	}

	public static void Release(Material material)
	{
		MappingInfo value;
		if (!(material == null) && material2info.TryGetValue(material, out value) && --value.refcnt <= 0)
		{
			if (value.refcnt < 0)
			{
				Debug.LogError("テクスチャ " + value.texturePath + " のReleaseがRetainより多いです");
				return;
			}
			Texture mainTexture = value.material.mainTexture;
			value.material.mainTexture = null;
			Resources.UnloadAsset(mainTexture);
		}
	}

	private void Awake()
	{
		MappingInfo_[] array = this.mappingInfo;
		foreach (MappingInfo_ mappingInfo_ in array)
		{
			MappingInfo mappingInfo = new MappingInfo();
			mappingInfo.material = mappingInfo_.material;
			mappingInfo.texturePath = mappingInfo_.texturePath;
			mappingInfo.refcnt = 0;
			if (!material2info.ContainsKey(mappingInfo.material))
			{
				material2info.Add(mappingInfo.material, mappingInfo);
			}
		}
		UnityEngine.Object.Destroy(base.gameObject);
	}
}
