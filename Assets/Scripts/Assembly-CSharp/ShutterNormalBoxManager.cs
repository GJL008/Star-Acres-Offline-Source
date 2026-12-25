using System;
using System.Collections.Generic;
using System.Linq;
using DynamicAtlas;
using UnityEngine;

public class ShutterNormalBoxManager : MonoBehaviour
{
	public ItemList m_ItemName;

	public TextMeshHelper m_ItemCountText;

	public int m_Count;

	public exSprite m_ItemSpriteBig;

	private float inCameraSizeMergin;

	private float inCameraSize;

	private bool beforeActive;

	private int beforeChildCount = -1;

	private void Awake()
	{
		Camera camera = UICamera.Get();
		inCameraSize = camera.orthographicSize;
	}

	private void Start()
	{
		m_ItemName = (ItemList)(int)Enum.Parse(typeof(ItemList), base.name);
		m_ItemSpriteBig.GetComponent<Renderer>().enabled = false;
		m_ItemSpriteBig.loadAsync = true;
		m_ItemSpriteBig.dynamicAtlasAutoLoad = false;
		m_ItemSpriteBig.CancelLoad();
		SpriteUtility.SetItemSprite(m_ItemSpriteBig, m_ItemName);
		m_ItemSpriteBig.LoadDynamicSprite(ResourceLoader.PRIORITY.SHUTTER_OBJECT);
		if (m_ItemSpriteBig.atlas != null && !m_ItemSpriteBig.atlas.dynamic)
		{
			if (m_ItemSpriteBig.meshFilter.mesh == null)
			{
				m_ItemSpriteBig.meshFilter.mesh = new Mesh();
			}
			m_ItemSpriteBig.GetComponent<Renderer>().enabled = true;
		}
	}

	private void LateUpdate()
	{
		Camera camera = UICamera.Get();
		inCameraSize = camera.orthographicSize;
		_SetChildActive(_IsVisiable());
	}

	private void _SetChildActive(bool active)
	{
		if (active && m_ItemSpriteBig.IsLoadComplete())
		{
			m_ItemSpriteBig.GetComponent<Renderer>().enabled = true;
			DynamicSpriteManager.NotifyBlitComplete(m_ItemSpriteBig);
		}
		if (active == beforeActive && base.transform.childCount == beforeChildCount)
		{
			return;
		}
		beforeActive = active;
		beforeChildCount = base.transform.childCount;
		foreach (Transform item in base.transform)
		{
			GameObject gameObject = item.gameObject;
			if (gameObject.activeSelf ^ active)
			{
				gameObject.SetActive(active);
			}
		}
	}

	private bool _IsVisiable()
	{
		float f = base.transform.position.y - ShutterParentManager.sInstance.transform.position.y;
		return Mathf.Abs(f) < inCameraSize;
	}

	public void SetShutterBoxParam(ItemList item, int count)
	{
		m_Count = count;
		m_ItemName = item;
		m_ItemSpriteBig.GetComponent<Renderer>().enabled = false;
		m_ItemSpriteBig.loadAsync = true;
		m_ItemSpriteBig.dynamicAtlasAutoLoad = false;
		SpriteUtility.SetItemSprite(m_ItemSpriteBig, m_ItemName);
		base.gameObject.SetActive(m_Count > 0);
		m_ItemCountText.SetText(UIController.GetItemCountText(m_Count));
	}

	public void SetShutterBoxParam(Dictionary<ItemList, int> sortItems, Dictionary<ItemList, int> secondSortItems = null)
	{
		m_Count = PlayerController.GetItemCount(m_ItemName);
		bool flag = sortItems != null && sortItems.Keys.Contains(m_ItemName);
		bool flag2 = secondSortItems != null && secondSortItems.Keys.Contains(m_ItemName);
		base.gameObject.SetActive(m_Count > 0 || flag || flag2);
		m_ItemCountText.Color = ((m_Count <= 0 || (flag && m_Count < sortItems[m_ItemName])) ? Color.red : Color.black);
		m_ItemCountText.SetText(UIController.GetItemCountText(m_Count));
	}

	public void SetSpriteScale()
	{
		ItemListParam.InnerClass itemParam = GameController.GetItemParam(m_ItemName);
		if (itemParam != null)
		{
			switch (itemParam.ShopType)
			{
			case ShopType.CROP:
			case ShopType.TOOL:
				m_ItemSpriteBig.scale = new Vector2(1.2f, 1.2f);
				break;
			case ShopType.FISH:
				m_ItemSpriteBig.scale = FishDictionaryDialog.GetFishSize(itemParam.ObjectName.ToString());
				break;
			default:
				m_ItemSpriteBig.scale = new Vector2(1.8f, 1.8f);
				break;
			}
			switch (itemParam.ObjectName)
			{
			case ItemList.FLORISTROSEBLUE:
			case ItemList.FLORISTROSERED:
			case ItemList.FLORISTROSEYELLOW:
			case ItemList.FLORISTROSEWHITE:
			case ItemList.FLORISTROSEPINK:
			case ItemList.FLORISTTULIPRED:
			case ItemList.FLORISTTULIPPINK:
			case ItemList.FLORISTTULIPYELLOW:
			case ItemList.FLORISTTULIPORANGE:
			case ItemList.FLORISTTULIPWHITE:
			case ItemList.FLORISTTULIPPURPLE:
			case ItemList.FLORISTPANSYORANGE:
			case ItemList.FLORISTPANSYRED:
			case ItemList.FLORISTPANSYPURPLE:
			case ItemList.FLORISTPANSYYELLOW:
			case ItemList.FLORISTPANSYWHITE:
			case ItemList.FLORISTVIOLETPURPLE:
			case ItemList.FLORISTVIOLETWHITE:
			case ItemList.FLORISTVIOLETYELLOW:
			case ItemList.FLORISTVIOLETBLUE:
			case ItemList.FLORISTSWEETPEARED:
			case ItemList.FLORISTSWEETPEAWHITE:
			case ItemList.FLORISTSWEETPEAPINK:
			case ItemList.FLORISTSWEETPEAPURPLE:
			case ItemList.FLORISTNARCISSUSWHITE:
			case ItemList.FLORISTNARCISSUSYELLOW:
			case ItemList.FLORISTSEEDSPRINGNORMAL:
			case ItemList.FLORISTSEEDSPRINGGOOD:
			case ItemList.FLORISTSEEDSPRINGBEST:
				m_ItemSpriteBig.scale = new Vector2(1f, 1f);
				break;
			case ItemList.FLORISTCORONAL:
			case ItemList.FLORISTBOUQUET:
			case ItemList.FLORISTFLOWERPICNICHAMPER:
			case ItemList.FLORISTROSEBOUQUET:
				m_ItemSpriteBig.scale = new Vector2(2f, 2f);
				break;
			case ItemList.FLORIST:
			case ItemList.FLORISTSEED:
				break;
			}
		}
	}

	public void SetSpriteOffset()
	{
		if (IsShopType(ShopType.FISH))
		{
			m_ItemSpriteBig.anchor = exPlane.Anchor.MidCenter;
			m_ItemSpriteBig.transform.localPosition = new Vector3(0f, -70f, -1f);
		}
	}

	private bool IsShopType(ShopType type)
	{
		ItemListParam.InnerClass itemParam = GameController.GetItemParam(m_ItemName);
		return itemParam != null && itemParam.ShopType == type;
	}
}
