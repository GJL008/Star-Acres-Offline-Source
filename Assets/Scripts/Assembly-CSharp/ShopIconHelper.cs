using UnityEngine;

public class ShopIconHelper : MonoBehaviour
{
	protected class OptionIcon
	{
		public string textureName;

		public bool isFront = true;

		public Color color = Color.white;

		public OptionIcon(string textureName)
		{
			this.textureName = textureName;
		}

		public OptionIcon(string textureName, bool isFront)
		{
			this.textureName = textureName;
			this.isFront = isFront;
		}

		public OptionIcon(string textureName, Color color)
		{
			this.textureName = textureName;
			this.color = color;
		}
	}

	protected void SetIconOptions(exSprite[] itemIconOptions, exSprite itemIcon, params OptionIcon[] infos)
	{
		int num = 0;
		foreach (exSprite exSprite2 in itemIconOptions)
		{
			if (num < infos.Length)
			{
				exSprite2.gameObject.SetActive(true);
				exSprite2.CancelLoad();
				SpriteUtility.SetSpriteFromName(exSprite2, infos[num].textureName);
				exSprite2.LoadDynamicSprite();
				exSprite2.color = infos[num].color;
				exSprite2.scale = itemIcon.scale;
				if (infos[num].isFront)
				{
					exSprite2.transform.localPosition = Vector3.back + Vector3.back * ((float)num * 0.1f);
				}
				else
				{
					exSprite2.transform.localPosition = Vector3.forward + Vector3.forward * ((float)num * 0.1f);
				}
			}
			else
			{
				exSprite2.gameObject.SetActive(false);
			}
			num++;
		}
	}

	protected void ItemIconOptionCheck(exSprite[] itemOptions, exSprite iconTexture, ItemList item, Object super)
	{
		switch (item)
		{
		case ItemList.MUSHROOMHOUSE:
			SetIconOptions(itemOptions, iconTexture, new OptionIcon("mushHouse_Close"));
			break;
		case ItemList.HALLOWEENHOUSE:
			SetIconOptions(itemOptions, iconTexture, new OptionIcon("HALLOWEENHOUSE_Close"));
			break;
		case ItemList.BRICKHOUSE:
			SetIconOptions(itemOptions, iconTexture, new OptionIcon("house_brick_close"));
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
			SetIconOptions(itemOptions, iconTexture, new OptionIcon("pinwheel_00", false));
			break;
		case ItemList.TIREPINK:
		case ItemList.TIRERED:
		case ItemList.TIREYELLOW:
		case ItemList.TIREBLUE:
			SetIconOptions(itemOptions, iconTexture, new OptionIcon("tire"));
			break;
		case ItemList.BALLOONARCH:
			SetIconOptions(itemOptions, iconTexture, new OptionIcon("BaloonArch_02"));
			break;
		case ItemList.STRAWHOUSE:
			SetIconOptions(itemOptions, iconTexture, new OptionIcon("StrawHouse_floor"));
			break;
		case ItemList.WOODHOUSE:
			SetIconOptions(itemOptions, iconTexture, new OptionIcon("WoodHouse_door_close"));
			break;
		case ItemList.CANDLEGHOST:
			SetIconOptions(itemOptions, iconTexture, new OptionIcon("campfire01"));
			if (super is ShopAkindo)
			{
				itemOptions[0].transform.localPosition = new Vector3(-12f, 80f, -0.01f);
			}
			else
			{
				itemOptions[0].transform.localPosition = new Vector3(-12f, 120f, -0.01f);
			}
			itemOptions[0].scale = Vector2.one;
			break;
		case ItemList.PARKFENCEPINK:
		case ItemList.PARKFENCERED:
		case ItemList.PARKFENCEPURPLE:
		case ItemList.PARKFENCEBLUE:
		case ItemList.PARKFENCEGREEN:
		case ItemList.PARKFENCEWHITE:
			SetIconOptions(itemOptions, iconTexture, new OptionIcon("parkfence_04"));
			break;
		case ItemList.HALLOWEENGAZEBO:
			SetIconOptions(itemOptions, iconTexture, new OptionIcon("gazebo_halloween_02"));
			break;
		case ItemList.HALLOWEENHOUSE2:
			SetIconOptions(itemOptions, iconTexture, new OptionIcon("house_pumpkin_door_close"));
			break;
		case ItemList.EUROPEANHOUSE:
			SetIconOptions(itemOptions, iconTexture, new OptionIcon("european_house_door_close"));
			break;
		case ItemList.CASTLE:
			SetIconOptions(itemOptions, iconTexture, new OptionIcon("castle_door_close"));
			break;
		case ItemList.BALLTOSSGAMEWHITE:
			SetIconOptions(itemOptions, iconTexture, new OptionIcon("tamaire_front", GameController.sInstance.BALLTOSSGAMECOLOR[0]));
			break;
		case ItemList.BALLTOSSGAMERED:
			SetIconOptions(itemOptions, iconTexture, new OptionIcon("tamaire_front", GameController.sInstance.BALLTOSSGAMECOLOR[1]));
			break;
		case ItemList.BALLTOSSGAMEYELLOW:
			SetIconOptions(itemOptions, iconTexture, new OptionIcon("tamaire_front", GameController.sInstance.BALLTOSSGAMECOLOR[2]));
			break;
		case ItemList.BALLTOSSGAMEBLUE:
			SetIconOptions(itemOptions, iconTexture, new OptionIcon("tamaire_front", GameController.sInstance.BALLTOSSGAMECOLOR[3]));
			break;
		case ItemList.MUSHROOMHOUSEAUTUMN:
			SetIconOptions(itemOptions, iconTexture, new OptionIcon("mushhouse_autumn_close"));
			break;
		case ItemList.REDLEAVESPOND:
			SetIconOptions(itemOptions, iconTexture, new OptionIcon("REDLEAVESPOND02"));
			itemOptions[0].scale = new Vector2(0.8f, 0.8f);
			break;
		case ItemList.GRAMOPHONE:
			SetIconOptions(itemOptions, iconTexture, new OptionIcon("gramophone_02"));
			break;
		case ItemList.PUMPKINWAGON:
			SetIconOptions(itemOptions, iconTexture, new OptionIcon("carriage_pumpkin1_doorClo"));
			break;
		case ItemList.STUFFEDNYANKOPINK:
			SetIconOptions(itemOptions, iconTexture, new OptionIcon("nyankoDollFront"), new OptionIcon("nyankoDollRibbonPink"));
			break;
		case ItemList.STUFFEDNYANKOBLUE:
			SetIconOptions(itemOptions, iconTexture, new OptionIcon("nyankoDollFront"), new OptionIcon("nyankoDollRibbonBlue"));
			break;
		case ItemList.STUFFEDNYANKOPURPLE:
			SetIconOptions(itemOptions, iconTexture, new OptionIcon("nyankoDollFront"), new OptionIcon("nyankoDollRibbonPurple"));
			break;
		case ItemList.TORII:
			SetIconOptions(itemOptions, iconTexture, new OptionIcon("torii1"));
			break;
		case ItemList.SPA:
			SetIconOptions(itemOptions, iconTexture, new OptionIcon("spa_front"));
			break;
		case ItemList.HINOKIBATH:
			SetIconOptions(itemOptions, iconTexture, new OptionIcon("hinokibath_front"));
			break;
		case ItemList.SNOWMAN2:
			SetIconOptions(itemOptions, iconTexture, new OptionIcon("SNOWMAN2_base", false));
			break;
		case ItemList.SNOWHARE:
			SetIconOptions(itemOptions, iconTexture, new OptionIcon("snowwhare_front"));
			break;
		case ItemList.CHRISTMASWREATHARCH:
			SetIconOptions(itemOptions, iconTexture, new OptionIcon("arch_wreath_02"));
			break;
		case ItemList.NYANKOMODELHOUSE:
			SetIconOptions(itemOptions, iconTexture, new OptionIcon("house_neko_door_close"));
			break;
		case ItemList.SWEETSHOUSE:
			SetIconOptions(itemOptions, iconTexture, new OptionIcon("house_sweets2_door_close"));
			break;
		case ItemList.SNOOPYSNOWMANBLUE:
			SetIconOptions(itemOptions, iconTexture, new OptionIcon("SNOOPYSNOWMAN_blue"));
			break;
		case ItemList.SNOOPYSNOWMANPURPLE:
			SetIconOptions(itemOptions, iconTexture, new OptionIcon("SNOOPYSNOWMAN_PURPLE"));
			break;
		case ItemList.SNOOPYSNOWMANPINK:
			SetIconOptions(itemOptions, iconTexture, new OptionIcon("SNOOPYSNOWMAN_pink"));
			break;
		case ItemList.EASTEREGGHOUSE:
			SetIconOptions(itemOptions, iconTexture, new OptionIcon("house_egg_door_close"));
			break;
		case ItemList.EASTEREGGINTHEBAG:
			SetIconOptions(itemOptions, iconTexture, new OptionIcon("easter_basket_mask"));
			break;
		case ItemList.EASTEREGGARCH:
			SetIconOptions(itemOptions, iconTexture, new OptionIcon("arch_easter_01"));
			break;
		case ItemList.FLOWERARCH:
			SetIconOptions(itemOptions, iconTexture, new OptionIcon("arch_handmaid_flower_02"));
			break;
		case ItemList.FLOWERHOUSE:
			SetIconOptions(itemOptions, iconTexture, new OptionIcon("flower_house_door_close"));
			break;
		case ItemList.SCHOOLBLACKBOARD:
			SetIconOptions(itemOptions, iconTexture, new OptionIcon("platform"));
			break;
		case ItemList.SCHOOLFLAGPOLE:
			SetIconOptions(itemOptions, iconTexture, new OptionIcon("flag_top1"));
			break;
		case ItemList.SCHOOLPIPECHAIRBACK:
			SetIconOptions(itemOptions, iconTexture, new OptionIcon("school_pipe_chair_back_01"));
			break;
		case ItemList.WEDDINGCHAIRBACK:
			SetIconOptions(itemOptions, iconTexture, new OptionIcon("WEDDINGCHAIRBACK_back01"));
			break;
		case ItemList.RAINBOWSLIDE:
			SetIconOptions(itemOptions, iconTexture, new OptionIcon("slider_rainbow_2"));
			break;
		default:
			foreach (exSprite exSprite2 in itemOptions)
			{
				exSprite2.gameObject.SetActive(false);
			}
			break;
		}
	}
}
