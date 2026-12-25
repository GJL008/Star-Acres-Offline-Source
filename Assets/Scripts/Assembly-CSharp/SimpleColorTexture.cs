using System.Collections.Generic;
using UnityEngine;

public class SimpleColorTexture
{
	private static Dictionary<Color, Texture2D> textureCache = new Dictionary<Color, Texture2D>();

	private static Dictionary<string, Dictionary<Color, Material>> materialCache = new Dictionary<string, Dictionary<Color, Material>>();

	public static Texture2D GetTexture(Color color)
	{
		Texture2D value;
		if (!textureCache.TryGetValue(color, out value))
		{
			value = new Texture2D(1, 1, TextureFormat.ARGB32, false);
			value.filterMode = FilterMode.Point;
			value.wrapMode = TextureWrapMode.Repeat;
			value.SetPixel(0, 0, color);
			value.Apply();
			textureCache.Add(color, value);
		}
		return value;
	}

	public static Material GetMaterial(Material root, Color color)
	{
		Dictionary<Color, Material> value;
		if (!materialCache.TryGetValue(root.name, out value))
		{
			value = new Dictionary<Color, Material>();
			materialCache.Add(root.name, value);
		}
		Material value2;
		if (!value.TryGetValue(color, out value2))
		{
			value2 = new Material(root);
			value2.mainTexture = GetTexture(color);
			value.Add(color, value2);
		}
		return value2;
	}
}
