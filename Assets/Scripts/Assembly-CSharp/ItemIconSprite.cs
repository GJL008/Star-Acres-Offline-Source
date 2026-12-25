using System.Collections.Generic;
using DynamicAtlas;
using UnityEngine;

public class ItemIconSprite : MonoBehaviour
{
	[SerializeField]
	private ItemList Type;

	[SerializeField]
	private float IconWidth = 100f;

	[SerializeField]
	private float IconHeight = 100f;

	private exSprite sprite;

	private bool visibility = true;

	public exSprite option;

	public bool changeFlag;

	private List<exSprite> spriteLoad = new List<exSprite>();

	public void _SetupSprite2()
	{
		if (!(sprite != null))
		{
			sprite = GetComponent<exSprite>();
			sprite.enabled = visibility;
			sprite.dynamicAtlasAutoLoad = false;
			sprite.loadAsync = true;
		}
	}

	private void _SetupSprite()
	{
		_SetupSprite2();
	}

	private void Start()
	{
		_SetupSprite();
		if (!changeFlag)
		{
			SetSprite(Type);
		}
		if (sprite != null)
		{
			sprite.dynamicAtlasAutoLoad = false;
			sprite.loadAsync = true;
		}
		if (option != null)
		{
			option.dynamicAtlasAutoLoad = false;
			option.loadAsync = true;
		}
	}

	private void Update()
	{
		for (int i = 0; i < spriteLoad.Count; i++)
		{
			if (spriteLoad[i] != null)
			{
				if (!spriteLoad[i].IsDynamic)
				{
					sprite.GetComponent<Renderer>().enabled = true;
					spriteLoad.RemoveAt(i);
					i--;
				}
				else if (DynamicSpriteManager.NotifyBlitComplete(sprite))
				{
					sprite.GetComponent<Renderer>().enabled = true;
					spriteLoad.RemoveAt(i);
					i--;
				}
			}
		}
	}

	private void _SetSpriteScale(Vector2? iconScale)
	{
		if (iconScale.HasValue)
		{
			IconWidth = iconScale.Value.x;
			IconHeight = iconScale.Value.y;
		}
		float num = Mathf.Min(IconWidth / sprite.width, IconHeight / sprite.height);
		sprite.scale = new Vector2(num, num);
	}

	private void _SetSpriteImage(ItemList type)
	{
		sprite.CancelLoad();
		SpriteUtility.SetItemSprite(sprite, type);
		GameController.ColorVariationDeco(type, sprite);
		sprite.LoadDynamicSprite();
		spriteLoad.Add(sprite);
		sprite.GetComponent<Renderer>().enabled = false;
	}

	private void _SetSpriteImage2(ItemList type)
	{
		sprite.CancelLoad();
		SpriteUtility.SetItemSprite2(sprite, type);
		GameController.ColorVariationDeco(type, sprite);
		sprite.LoadDynamicSprite();
		spriteLoad.Add(sprite);
		sprite.GetComponent<Renderer>().enabled = false;
	}

	private void _SetSpriteImageSimpleColor(ItemList type)
	{
		sprite.CancelLoad();
		SpriteUtility.SetItemSprite(sprite, type, ItemMaterialType.SimpleColor);
		GameController.ColorVariationDeco(type, sprite);
		sprite.LoadDynamicSprite();
		spriteLoad.Add(sprite);
		sprite.GetComponent<Renderer>().enabled = false;
	}

	private void _SetSpriteImageByName(string name)
	{
		sprite.CancelLoad();
		SpriteUtility.SetSpriteFromName(sprite, name);
		sprite.LoadDynamicSprite();
		spriteLoad.Add(sprite);
		sprite.GetComponent<Renderer>().enabled = false;
	}

	public void SetScale(Vector2 scale)
	{
		_SetSpriteScale(scale);
		if (option != null)
		{
			SetOption(Type);
		}
	}

	public void SetSprite(ItemList type, Vector2? iconScale = null)
	{
		_SetupSprite();
		Type = type;
		if (Type != ItemList.NONE)
		{
			_SetSpriteImage(type);
		}
		_SetSpriteScale(iconScale);
		if (option != null)
		{
			SetOption(type);
		}
	}

	public void SetSprite2(ItemList type, Vector2? iconScale = null)
	{
		_SetupSprite();
		Type = type;
		if (Type != ItemList.NONE)
		{
			_SetSpriteImage(type);
		}
		_SetSpriteScale(iconScale);
		if (option != null)
		{
			SetOption(type);
		}
	}

	public void SetSpriteSimpleColor(ItemList type, Vector2? iconScale = null)
	{
		_SetupSprite();
		Type = type;
		if (Type != ItemList.NONE)
		{
			_SetSpriteImageSimpleColor(type);
		}
		_SetSpriteScale(iconScale);
		if (option != null)
		{
			SetOption(type);
		}
	}

	public void SetImage(string name, Vector2? iconScale = null)
	{
		_SetupSprite();
		Type = ItemList.NONE;
		_SetSpriteImageByName(name);
		_SetSpriteScale(iconScale);
	}

	public void SetImage2(string name, Vector2? iconScale = null)
	{
		_SetupSprite();
		Type = ItemList.NONE;
		_SetSpriteImageByName(name);
		_SetSpriteScale(iconScale);
	}

	public void SetOption(ItemList item)
	{
		switch (item)
		{
		case ItemList.MUSHROOMHOUSE:
			option.gameObject.SetActive(true);
			option.CancelLoad();
			option.SetSprite(option.atlas, option.atlas.GetIndexByName("mushHouse_Close"));
			option.LoadDynamicSprite();
			spriteLoad.Add(option);
			option.GetComponent<Renderer>().enabled = false;
			option.scale = sprite.scale;
			SetOptionTransform();
			break;
		case ItemList.HALLOWEENHOUSE:
			option.gameObject.SetActive(true);
			option.CancelLoad();
			option.SetSprite(option.atlas, option.atlas.GetIndexByName("HALLOWEENHOUSE_Close"));
			option.LoadDynamicSprite();
			spriteLoad.Add(option);
			option.GetComponent<Renderer>().enabled = false;
			option.scale = sprite.scale;
			SetOptionTransform();
			break;
		case ItemList.BRICKHOUSE:
			option.gameObject.SetActive(true);
			option.CancelLoad();
			option.SetSprite(option.atlas, option.atlas.GetIndexByName("house_brick_close"));
			option.LoadDynamicSprite();
			spriteLoad.Add(option);
			option.GetComponent<Renderer>().enabled = false;
			option.scale = sprite.scale;
			SetOptionTransform();
			break;
		case ItemList.PINWHEELYELLOW:
		case ItemList.PINWHEELORANGE:
		case ItemList.PINWHEELRED:
		case ItemList.PINWHEELPINK:
		case ItemList.PINWHEELLIGHTPINK:
		case ItemList.PINWHEELPURPLE:
		case ItemList.PINWHEELBLUE:
		case ItemList.PINWHEELLIGHTBLUE:
		case ItemList.PINWHEELGREEN:
		case ItemList.PINWHEELWHITE:
			option.gameObject.SetActive(true);
			option.CancelLoad();
			option.SetSprite(option.atlas, option.atlas.GetIndexByName("pinwheel_00"));
			option.LoadDynamicSprite();
			spriteLoad.Add(option);
			option.GetComponent<Renderer>().enabled = false;
			option.scale = sprite.scale;
			SetOptionTransform(false);
			break;
		case ItemList.HINOKIBATH:
		{
			option.gameObject.SetActive(true);
			exAtlas atlas = base.gameObject.GetComponent<exSprite>().atlas;
			option.CancelLoad();
			option.SetSprite(atlas, atlas.GetIndexByName("hinokibath_front"));
			option.LoadDynamicSprite();
			spriteLoad.Add(option);
			option.GetComponent<Renderer>().enabled = false;
			option.scale = sprite.scale;
			SetOptionTransform();
			break;
		}
		default:
			option.gameObject.SetActive(false);
			break;
		}
	}

	public void SetEnabled(bool enabled)
	{
		visibility = enabled;
		if (sprite != null)
		{
			sprite.enabled = visibility;
		}
	}

	public void SetColor(Color c)
	{
		if (sprite != null)
		{
			sprite.color = c;
		}
	}

	private void SetOptionTransform(bool isFront = true)
	{
		Vector3 localPosition = option.transform.localPosition;
		option.transform.localPosition = new Vector3(localPosition.x, localPosition.y, (!isFront) ? 0.1f : (-0.1f));
	}

	public void InitColor()
	{
		if (sprite == null)
		{
			_SetupSprite2();
		}
		if (sprite != null)
		{
			sprite.color = Color.white;
		}
	}
}
