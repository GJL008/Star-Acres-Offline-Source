using System.Collections.Generic;
using System.Linq;
using DynamicAtlas;
using UnityEngine;

public static class SpriteUtility
{
	public class SpriteInfo
	{
		public exAtlas atlas;

		public int index;
	}

	private static Dictionary<ItemList, SpriteInfo> spriteInfoCache = new Dictionary<ItemList, SpriteInfo>();

	private static Dictionary<string, SpriteInfo> spriteInfoCacheFromName = new Dictionary<string, SpriteInfo>();

	public static SpriteInfo SearchAtlas(string name)
	{
		SpriteInfo value = null;
		if (!spriteInfoCacheFromName.TryGetValue(name, out value))
		{
			exAtlas[] itemAtlasList = GameController.sInstance.itemAtlasList;
			foreach (exAtlas exAtlas2 in itemAtlasList)
			{
				int indexByName = exAtlas2.GetIndexByName(name);
				if (indexByName != -1)
				{
					value = new SpriteInfo();
					value.atlas = exAtlas2;
					value.index = indexByName;
					spriteInfoCacheFromName.Add(name, value);
					break;
				}
			}
		}
		return value;
	}

	public static ItemList GetItemFromSpriteName(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			return ItemList.NONE;
		}
		int num = name.IndexOf("Item");
		if (num == -1)
		{
			return ItemList.NONE;
		}
		int id = int.Parse(name.Substring(num + 4));
		return GameController.GetItemParamByObjectId(id).ObjectName;
	}

	public static void SetSpriteFromName3(exSprite sprite, string name, ItemMaterialType materialType = ItemMaterialType.Default)
	{
		sprite.SetSprite(sprite.atlas, sprite.atlas.GetGUIDByName(name));
	}

	public static void SetSpriteFromName(exSprite sprite, string name, ItemMaterialType materialType = ItemMaterialType.Default)
	{
		SpriteInfo info = SearchAtlas(name);
		if (info != null)
		{
			MeshRenderer component = sprite.GetComponent<MeshRenderer>();
			if (component != null)
			{
				Material material = null;
				if (materialType == ItemMaterialType.SimpleColor)
				{
					material = GameController.sInstance.itemSimpleColorMaterialList.FirstOrDefault((Material c) => c.name == info.atlas.name + "_SimpleColor");
				}
				component.material = ((!(material != null)) ? info.atlas.material : material);
			}
			sprite.SetSprite(info.atlas, info.atlas.GetGUIDByName(name));
		}
		else
		{
			SetSpriteFromName2(sprite, name);
		}
	}

	public static void SetItemSprite2(exSprite sprite, ItemList item, ItemMaterialType materialType = ItemMaterialType.Default)
	{
		if (item != ItemList.NONE)
		{
			int objectId = GameController.GetItemParam(item).ObjectId;
			string text = string.Format("{0:D4}", objectId);
			string[] array = new string[2]
			{
				"Item" + text,
				"item" + text
			};
			int indexByName = sprite.atlas.GetIndexByName(array[0]);
			if (indexByName != -1)
			{
				sprite.SetSprite(sprite.atlas, indexByName);
			}
			indexByName = sprite.atlas.GetIndexByName(array[1]);
			if (indexByName != -1)
			{
				sprite.SetSprite(sprite.atlas, indexByName);
			}
		}
	}

	public static void SetItemSprite(exSprite sprite, ItemList item, ItemMaterialType materialType = ItemMaterialType.Default)
	{
		if (item == ItemList.NONE)
		{
			return;
		}
		SpriteInfo info = null;
		if (!spriteInfoCache.TryGetValue(item, out info))
		{
			int objectId = GameController.GetItemParam(item).ObjectId;
			string text = string.Format("{0:D4}", objectId);
			string[] array = new string[2]
			{
				"Item" + text,
				"item" + text
			};
			string[] array2 = array;
			foreach (string name in array2)
			{
				exAtlas[] itemAtlasList = GameController.sInstance.itemAtlasList;
				int num = 0;
				exAtlas exAtlas2;
				int indexByName;
				while (num < itemAtlasList.Length)
				{
					exAtlas2 = itemAtlasList[num];
					indexByName = exAtlas2.GetIndexByName(name);
					if (indexByName == -1)
					{
						num++;
						continue;
					}
					goto IL_00b1;
				}
				continue;
				IL_00b1:
				info = new SpriteInfo();
				info.atlas = exAtlas2;
				info.index = indexByName;
				spriteInfoCache.Add(item, info);
				break;
			}
		}
		if (info == null)
		{
			return;
		}
		sprite.SetSprite(info.atlas, info.index);
		if (!(sprite != null))
		{
			return;
		}
		MeshRenderer component = sprite.GetComponent<MeshRenderer>();
		if (!(component != null))
		{
			return;
		}
		Material material = null;
		if (materialType == ItemMaterialType.SimpleColor)
		{
			material = GameController.sInstance.itemSimpleColorMaterialList.FirstOrDefault((Material c) => c.name == info.atlas.name + "_SimpleColor");
		}
		if (!info.atlas.dynamic && material != null)
		{
			component.material = material;
		}
	}

	public static void SetItemDynamicSprite(exSprite sprite, ItemList item, ResourceLoader.PRIORITY priority = ResourceLoader.PRIORITY.INDISPENSABLE)
	{
		if (!sprite.IsDynamicAtlas())
		{
			SetItemSprite(sprite, item);
			return;
		}
		sprite.CancelLoad();
		SetItemSprite(sprite, item);
		sprite.LoadDynamicSprite(priority);
		sprite.gameObject.SetActive(sprite.IsLoadComplete());
	}

	public static void RendererEnabledIfLoadCompleted(IList<exSprite> sprites)
	{
		foreach (exSprite sprite in sprites)
		{
			RendererEnabledIfLoadCompleted(sprite);
		}
	}

	public static void RendererEnabledIfLoadCompleted(exSprite sprite)
	{
		GameObject gameObject = sprite.gameObject;
		if (!sprite.IsLoadComplete())
		{
			return;
		}
		if (sprite.IsDynamic)
		{
			if (DynamicSpriteManager.NotifyBlitComplete(sprite))
			{
				sprite.gameObject.SetActive(true);
			}
		}
		else
		{
			sprite.gameObject.SetActive(true);
		}
	}

	public static void SetSpriteFromName2(exSprite sprite, string name)
	{
		if (!(sprite == null) && !(sprite.atlas == null) && sprite.atlas.dynamic)
		{
			sprite.SetSprite(sprite.atlas, sprite.atlas.GetIndexByName(name));
			DynamicSpriteManager.NotifyBlitComplete(sprite, sprite.textureName);
		}
	}
}
