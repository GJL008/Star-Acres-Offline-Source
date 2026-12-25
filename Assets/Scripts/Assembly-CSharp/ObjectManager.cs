using System;
using System.Collections.Generic;
using DynamicAtlas;
using UnityEngine;

public class ObjectManager : MonoBehaviour
{
	public enum STATE
	{
		WAIT = 0,
		REQUEST_LOAD = 1,
		WAIT_LOAD = 2,
		COMPLETE = 3,
		REQUEST_FAILED = 4,
		NUM = 5
	}

	private const int MagicNumberMax = 10;

	private static GameObject LoadingObjectPrefab;

	public int m_ObjectType;

	public int m_MapId;

	public int m_OldMapId = -1;

	public int m_SideDiamond;

	public STATE m_State;

	public float m_offsetZ;

	public ItemList m_Item;

	private exSprite m_Sprite;

	public bool m_IsBlink;

	public bool m_BlinkSwitcher;

	private float m_BlinkDeltaTime;

	public bool m_BlinkColorFlag;

	public bool m_StartLifting;

	public Vector2 m_DefaultScale;

	public Vector2 m_DefaultOffset;

	public Vector2 m_TransformedOffset;

	private float m_FlipFlag;

	private float m_LiftingDeltaTime;

	private Vector3 m_DefaultPosition;

	private GameObject m_LoadingObject;

	public bool m_PutAnimationFlag;

	private float m_PuttingScaleDeltaTime;

	private float m_PuttingOffsetDeltaTime;

	private Vector2 m_OldScale;

	private float m_TargetHeightScale;

	private int m_AnimationCounter;

	private float[] m_TargetHeightScaleList = new float[3] { 0.9f, 1.05f, 1f };

	public bool m_CommonAnimationFlag;

	public bool m_MoveObjectFlag;

	private exSpriteBorder m_SpriteBorder;

	public bool m_ObjectTurnFlag;

	public GameObject m_GetItem;

	public static HashSet<ObjectManager> m_AllObject = new HashSet<ObjectManager>();

	public static ObjectManager m_MovingObject;

	public GameObject m_ShopExperiencePointPrefab;

	private float m_ShopExperienceTimer;

	private GameObject m_ShopExperienceTextObj;

	public List<exSprite> m_ObjectAllSprite;

	private List<exSpriteBorder> m_ObjectAllSpriteBorder;

	private List<ParticleSystemRenderer> m_ObjectAllParticleRenderer;

	private List<SkinnedMeshRenderer> m_ObjectAllSkinnedMeshRenderer;

	private int m_MyCount;

	private int m_MyNumber;

	private static int MagicNumber = 0;

	private bool BuySelectFlag;

	public bool TurnFlag
	{
		get
		{
			return m_ObjectTurnFlag;
		}
	}

	public static void ResetStaticValues()
	{
		m_AllObject.Clear();
		m_MovingObject = null;
	}

	private void Start()
	{
		MagicNumber++;
		if (MagicNumber > 10)
		{
			MagicNumber = 0;
		}
		m_MyCount = MagicNumber;
		string text = base.name;
		if (text.IndexOf("(Clone)") > 0)
		{
			text = text.Replace("(Clone)", string.Empty);
		}
		if (GameController.IsExistItem(base.name))
		{
			m_Item = (ItemList)(int)Enum.Parse(typeof(ItemList), base.name);
		}
		m_ObjectType = (int)m_Item;
		m_SideDiamond = GameController.GetDiamondSide(m_Item);
		m_Sprite = GetComponent<exSprite>();
		m_SpriteBorder = GetComponent<exSpriteBorder>();
		m_ObjectAllSprite = new List<exSprite>();
		if (m_Sprite != null)
		{
			m_ObjectAllSprite.Add(m_Sprite);
		}
		m_ObjectAllSpriteBorder = new List<exSpriteBorder>();
		if (m_SpriteBorder != null)
		{
			m_ObjectAllSpriteBorder.Add(m_SpriteBorder);
		}
		m_ObjectAllParticleRenderer = new List<ParticleSystemRenderer>();
		m_ObjectAllSkinnedMeshRenderer = new List<SkinnedMeshRenderer>();
		SetAllSprite(base.transform);
		SetAllSpriteBorder(base.transform);
		SetAllParticleRenderer(base.transform);
		SetAllSkinnedMeshRenderer(base.transform);
		m_AllObject.Add(this);
	}

	private void Update()
	{
		if (m_StartLifting)
		{
			LiftAnimation();
		}
		if (m_IsBlink)
		{
			SetBlink();
		}
		if (m_PutAnimationFlag)
		{
			PutAnimation();
		}
		switch (m_State)
		{
		case STATE.REQUEST_LOAD:
			StateRequestLoad();
			break;
		case STATE.WAIT_LOAD:
			StateWaitLoad();
			break;
		}
	}

	public bool IsReady()
	{
		if (m_State == STATE.COMPLETE)
		{
			return true;
		}
		return false;
	}

	public void RequestLoad()
	{
		if (m_State == STATE.WAIT)
		{
			m_State = STATE.REQUEST_LOAD;
		}
	}

	private bool CheckPreInstall()
	{
		ItemListParam.InnerClass itemParam = GameController.GetItemParam(m_Item);
		if (itemParam == null)
		{
			return false;
		}
		if (m_Item == ItemList.GODDESSSTATUES)
		{
			return true;
		}
		if (itemParam.ShopType == ShopType.DECORATION || itemParam.ShopType == ShopType.SEASON || itemParam.ShopType == ShopType.NONSEASON)
		{
			return false;
		}
		return true;
	}

	public void SetBuySelectFlag()
	{
		BuySelectFlag = true;
	}

	private ResourceLoader.PRIORITY GetDistancePriority()
	{
		ResourceLoader.PRIORITY result = ResourceLoader.PRIORITY.DECO_PARTS_FAR;
		MapController.AREA area = MapController.GetArea(m_MapId);
		if (m_Item == ItemList.FIELD || m_Item == ItemList.FLOWERBED)
		{
			return ResourceLoader.PRIORITY.MAX;
		}
		if (area == MapController.AREA.SEA_SIDE)
		{
			result = ResourceLoader.PRIORITY.DECO_SEA_SIDE;
		}
		if (area == MapController.AREA.RIVER_SIDE)
		{
			result = ResourceLoader.PRIORITY.DECO_RIVER_SIDE;
		}
		if (area == MapController.AREA.UPPER)
		{
			result = ResourceLoader.PRIORITY.DECO_UPPER_SIDE;
		}
		switch (IsNearObject())
		{
		case 1:
			result = ResourceLoader.PRIORITY.DECO_PARTS_VERY_NEAR;
			break;
		case 2:
			result = ResourceLoader.PRIORITY.DECO_PARTS_NEAR;
			break;
		case 3:
			result = ResourceLoader.PRIORITY.DECO_PARTS_LOW_NEAR;
			break;
		}
		if (BuySelectFlag)
		{
			result = ResourceLoader.PRIORITY.MAX;
		}
		return result;
	}

	private void StateRequestLoad()
	{
		bool success = false;
		if (!ResourceManager.CheckDownLoadList(out success))
		{
			return;
		}
		bool flag = false;
		ResourceLoader.PRIORITY distancePriority = GetDistancePriority();
		foreach (exSprite item in m_ObjectAllSprite)
		{
			if (item.LoadDynamicSprite(distancePriority))
			{
				flag = true;
			}
		}
		if (flag)
		{
			bool flag2 = false;
			if (CheckPreInstall())
			{
				flag2 = true;
			}
			foreach (exSprite item2 in m_ObjectAllSprite)
			{
				if (item2.enabled)
				{
					if (!flag2)
					{
						item2.GetComponent<Renderer>().enabled = false;
					}
					else if (item2.IsDynamicAtlas())
					{
						item2.GetComponent<Renderer>().enabled = false;
					}
				}
			}
			foreach (exSpriteBorder item3 in m_ObjectAllSpriteBorder)
			{
				if (item3.enabled)
				{
					if (!flag2)
					{
						item3.GetComponent<Renderer>().enabled = false;
					}
					else if (item3.IsDynamicAtlas())
					{
						item3.GetComponent<Renderer>().enabled = false;
					}
				}
			}
			foreach (SkinnedMeshRenderer item4 in m_ObjectAllSkinnedMeshRenderer)
			{
				item4.enabled = false;
			}
			foreach (ParticleSystemRenderer item5 in m_ObjectAllParticleRenderer)
			{
				item5.enabled = false;
			}
		}
		if (flag)
		{
			m_State = STATE.WAIT_LOAD;
		}
		else
		{
			m_State = STATE.COMPLETE;
		}
	}

	private int IsNearObject()
	{
		Camera camera = GameCamera.Get();
		if (camera == null)
		{
			return -1;
		}
		Vector3 position = camera.transform.position;
		Vector3 position2 = base.transform.position;
		position.z = 0f;
		position2.z = 0f;
		float num = Vector3.Distance(position, position2);
		if (num <= 5f)
		{
			return 1;
		}
		if (num <= 10f)
		{
			return 2;
		}
		if (num <= 30f)
		{
			return 3;
		}
		return -1;
	}

	private void StateWaitLoad()
	{
		bool flag = true;
		bool flag2 = true;
		bool cancelFlag = false;
		bool flag3 = true;
		if (m_ObjectAllSprite.Count > 0)
		{
			if (ShopDialog.sInstance != null && ShopDialog.sInstance.GetState() == PanelState.OPENED)
			{
				flag3 = false;
			}
			if (flag3)
			{
				m_MyNumber++;
				if (m_MyNumber > 10)
				{
					m_MyNumber = 0;
				}
				if (m_MyNumber != m_MyCount)
				{
					return;
				}
				ResourceLoader.PRIORITY distancePriority = GetDistancePriority();
				for (int i = 0; i < m_ObjectAllSprite.Count; i++)
				{
					exSprite exSprite2 = m_ObjectAllSprite[i];
					if (exSprite2 != null && !exSprite2.IsLoadComplete(ref cancelFlag))
					{
						exSprite2.SetDynamicSpritePriority(distancePriority);
						flag = false;
					}
				}
			}
		}
		if (!flag3 || cancelFlag || !flag)
		{
			return;
		}
		foreach (exSprite item in m_ObjectAllSprite)
		{
			if (item != null)
			{
				DynamicSpriteManager.NotifyBlitComplete(item);
				if (item.enabled && !item.noRendererEnabled)
				{
					item.GetComponent<Renderer>().enabled = true;
					item.OnPreRender();
				}
			}
		}
		foreach (exSpriteBorder item2 in m_ObjectAllSpriteBorder)
		{
			if (item2 != null)
			{
				item2.GetComponent<Renderer>().enabled = true;
			}
		}
		foreach (SkinnedMeshRenderer item3 in m_ObjectAllSkinnedMeshRenderer)
		{
			item3.enabled = true;
		}
		foreach (ParticleSystemRenderer item4 in m_ObjectAllParticleRenderer)
		{
			item4.enabled = true;
		}
		if (m_Sprite != null && m_Sprite.noRendererEnabled && !m_Sprite.GetComponent<Renderer>().enabled)
		{
			m_Sprite.UpdateDynamicAtlasMesh();
		}
		if (m_LoadingObject != null)
		{
			LoadingObjectController component = m_LoadingObject.GetComponent<LoadingObjectController>();
			if (component != null)
			{
				component.DisableLoadingObject();
				UnityEngine.Object.Destroy(component.gameObject);
			}
		}
		m_State = STATE.COMPLETE;
	}

	public bool IsReady(MapController.AREA area)
	{
		if (MapController.GetArea(m_MapId) == area)
		{
			if (m_State == STATE.WAIT || m_State == STATE.COMPLETE)
			{
				return true;
			}
			if (m_State == STATE.REQUEST_FAILED)
			{
				return true;
			}
			return false;
		}
		return true;
	}

	public bool SpriteLoad(bool cancel, MapController.AREA area = MapController.AREA.NONE)
	{
		if (m_State == STATE.COMPLETE)
		{
			return false;
		}
		if (cancel)
		{
			foreach (exSprite item in m_ObjectAllSprite)
			{
				if (item != null)
				{
					item.CancelLoad();
				}
			}
		}
		if (cancel)
		{
			m_State = STATE.WAIT;
		}
		else
		{
			RequestLoad();
		}
		return true;
	}

	private void SetBlink()
	{
		if (m_BlinkColorFlag)
		{
			for (int i = 0; i < m_ObjectAllSprite.Count; i++)
			{
				if (!(m_ObjectAllSprite[i] != null))
				{
					continue;
				}
				if (m_ObjectAllSprite[i].tag != "NonColorChange" && m_ObjectAllSprite[i].tag != "OrderChara" && m_ObjectAllSprite[i].tag != "NonColorChangGameObject")
				{
					m_ObjectAllSprite[i].color = new Color(1f, 0.4f, 0.4f, 1f);
					continue;
				}
				NonColorChange component = m_ObjectAllSprite[i].GetComponent<NonColorChange>();
				if (component != null)
				{
					m_ObjectAllSprite[i].color = new Color(1f, 0.4f, 0.4f, 1f);
				}
			}
			return;
		}
		m_BlinkDeltaTime += ((!m_BlinkSwitcher) ? (-0.1f) : 0.05f);
		for (int j = 0; j < m_ObjectAllSprite.Count; j++)
		{
			if (!(m_ObjectAllSprite[j] != null))
			{
				continue;
			}
			if (m_ObjectAllSprite[j].tag != "NonColorChange" && m_ObjectAllSprite[j].tag != "OrderChara" && m_ObjectAllSprite[j].tag != "NonColorChangGameObject")
			{
				m_ObjectAllSprite[j].color = Color.Lerp(Color.white, new Color(0.3f, 0.3f, 0.3f, 1f), m_BlinkDeltaTime);
				continue;
			}
			NonColorChange component2 = m_ObjectAllSprite[j].GetComponent<NonColorChange>();
			if (component2 != null)
			{
				m_ObjectAllSprite[j].color = Color.Lerp(component2.m_DefaultColor, new Color(0.3f, 0.3f, 0.3f, 1f), m_BlinkDeltaTime);
			}
		}
		if (m_BlinkSwitcher && m_BlinkDeltaTime >= 1f)
		{
			m_BlinkSwitcher = false;
		}
		else if (!m_BlinkSwitcher && m_BlinkDeltaTime <= 0f)
		{
			m_BlinkSwitcher = true;
		}
	}

	public void RemoveBlink()
	{
		m_BlinkDeltaTime = 0f;
		m_IsBlink = false;
		for (int i = 0; i < m_ObjectAllSprite.Count; i++)
		{
			if (!(m_ObjectAllSprite[i] != null))
			{
				continue;
			}
			if (m_ObjectAllSprite[i].tag != "NonColorChange" && m_ObjectAllSprite[i].tag != "OrderChara" && m_ObjectAllSprite[i].tag != "NonColorChangGameObject")
			{
				m_ObjectAllSprite[i].color = Color.white;
				continue;
			}
			NonColorChange component = m_ObjectAllSprite[i].GetComponent<NonColorChange>();
			if (component != null)
			{
				m_ObjectAllSprite[i].color = component.m_DefaultColor;
			}
		}
	}

	public void TapDark()
	{
		for (int i = 0; i < m_ObjectAllSprite.Count; i++)
		{
			if (!(m_ObjectAllSprite[i] != null))
			{
				continue;
			}
			if (m_ObjectAllSprite[i].tag != "NonColorChange" && m_ObjectAllSprite[i].tag != "OrderChara" && m_ObjectAllSprite[i].tag != "NonColorChangGameObject")
			{
				m_ObjectAllSprite[i].color = new Color(0.4f, 0.4f, 0.4f, 1f);
				continue;
			}
			NonColorChange component = m_ObjectAllSprite[i].GetComponent<NonColorChange>();
			if (component != null)
			{
				m_ObjectAllSprite[i].color = new Color(0.4f, 0.4f, 0.4f, 1f);
			}
		}
	}

	public void TapRed()
	{
		for (int i = 0; i < m_ObjectAllSprite.Count; i++)
		{
			if (!(m_ObjectAllSprite[i] != null))
			{
				continue;
			}
			if (m_ObjectAllSprite[i].tag != "NonColorChange" && m_ObjectAllSprite[i].tag != "OrderChara" && m_ObjectAllSprite[i].tag != "NonColorChangGameObject")
			{
				m_ObjectAllSprite[i].color = new Color(1f, 0.4f, 0.4f, 1f);
				continue;
			}
			NonColorChange component = m_ObjectAllSprite[i].GetComponent<NonColorChange>();
			if (component != null)
			{
				m_ObjectAllSprite[i].color = new Color(1f, 0.4f, 0.4f, 1f);
			}
		}
	}

	public void TapWhite()
	{
		for (int i = 0; i < m_ObjectAllSprite.Count; i++)
		{
			if (!(m_ObjectAllSprite[i] != null))
			{
				continue;
			}
			if (m_ObjectAllSprite[i].tag != "NonColorChange" && m_ObjectAllSprite[i].tag != "OrderChara" && m_ObjectAllSprite[i].tag != "NonColorChangGameObject")
			{
				m_ObjectAllSprite[i].color = Color.white;
				continue;
			}
			NonColorChange component = m_ObjectAllSprite[i].GetComponent<NonColorChange>();
			if (component != null)
			{
				m_ObjectAllSprite[i].color = component.m_DefaultColor;
			}
		}
	}

	public void SetDefaultScale()
	{
		base.transform.localScale = Vector3.one;
		m_LiftingDeltaTime = 0f;
	}

	public void SetDefaultPosition()
	{
		base.transform.localPosition = m_DefaultPosition;
	}

	public void LiftAnimation()
	{
		if (m_LiftingDeltaTime == 0f)
		{
			m_DefaultPosition = base.transform.localPosition;
		}
		m_LiftingDeltaTime += 0.01f;
		base.transform.localScale = Vector3.Lerp(Vector3.one, new Vector3(0.95f, 0.9f, 1f), m_LiftingDeltaTime * 30f);
		m_FlipFlag = ((!(m_LiftingDeltaTime * 50f % 2f < 1f)) ? 1f : (-1f));
		base.transform.localPosition = new Vector3(m_DefaultPosition.x + 0.05f * m_FlipFlag, m_DefaultPosition.y, m_DefaultPosition.z);
	}

	public void IsLifted()
	{
		m_StartLifting = false;
		m_LiftingDeltaTime = 0f;
		base.transform.localPosition = m_DefaultPosition;
		base.transform.localScale = Vector3.one;
	}

	public void PutAnimation()
	{
		if (m_StartLifting)
		{
			m_StartLifting = false;
		}
		exSprite component = GetComponent<exSprite>();
		if (!m_PutAnimationFlag)
		{
			m_OldScale = m_DefaultScale;
			m_TransformedOffset = new Vector2(m_DefaultOffset.x, m_DefaultOffset.y + 2f);
			m_PutAnimationFlag = true;
			m_LiftingDeltaTime = 0f;
			m_StartLifting = false;
			m_TargetHeightScale = m_TargetHeightScaleList[0];
			if (!m_CommonAnimationFlag)
			{
				base.transform.localScale = Vector3.one;
				component.offset = m_DefaultOffset;
				m_PutAnimationFlag = false;
				return;
			}
		}
		m_PuttingScaleDeltaTime += 0.1f;
		m_PuttingOffsetDeltaTime += 0.1f;
		base.transform.localScale = Vector3.Lerp(m_OldScale, Vector3.one, m_PuttingScaleDeltaTime);
		component.offset = Vector2.Lerp(m_DefaultOffset, m_TransformedOffset, (!(m_PuttingOffsetDeltaTime < 0.5f)) ? (0.5f - (m_PuttingOffsetDeltaTime - 0.5f)) : m_PuttingOffsetDeltaTime);
		if (!(m_PuttingScaleDeltaTime > 0.8f))
		{
			return;
		}
		m_AnimationCounter++;
		if (m_AnimationCounter >= m_TargetHeightScaleList.Length)
		{
			if (m_PuttingScaleDeltaTime > 0.99f)
			{
				m_AnimationCounter = 0;
				base.transform.localScale = Vector3.one;
				component.offset = m_DefaultOffset;
				m_PuttingScaleDeltaTime = 0f;
				m_PuttingOffsetDeltaTime = 0f;
				m_PutAnimationFlag = false;
			}
		}
		else
		{
			m_PuttingScaleDeltaTime = 0f;
			m_OldScale = component.scale;
			m_TargetHeightScale = m_TargetHeightScaleList[m_AnimationCounter];
		}
	}

	public void SetAllSprite(Transform child)
	{
		foreach (Transform item in child)
		{
			if (item != null)
			{
				exSprite component = item.GetComponent<exSprite>();
				if (component != null && item.tag != "OrderChara")
				{
					m_ObjectAllSprite.Add(component);
				}
			}
			if (item.childCount > 0)
			{
				SetAllSprite(item);
			}
		}
	}

	public void SetAllSpriteBorder(Transform child)
	{
		foreach (Transform item in child)
		{
			if (item != null)
			{
				exSpriteBorder component = item.GetComponent<exSpriteBorder>();
				if (component != null && item.tag != "OrderChara")
				{
					m_ObjectAllSpriteBorder.Add(component);
				}
			}
			if (item.childCount > 0)
			{
				SetAllSpriteBorder(item);
			}
		}
	}

	public void SetAllParticleRenderer(Transform child)
	{
		foreach (Transform item in child)
		{
			if (item != null)
			{
				ParticleSystemRenderer component = item.GetComponent<ParticleSystemRenderer>();
				if (component != null)
				{
					m_ObjectAllParticleRenderer.Add(component);
				}
			}
			if (item.childCount > 0)
			{
				SetAllParticleRenderer(item);
			}
		}
	}

	public void SetAllSkinnedMeshRenderer(Transform child)
	{
		foreach (Transform item in child)
		{
			if (item != null)
			{
				SkinnedMeshRenderer component = item.GetComponent<SkinnedMeshRenderer>();
				if (component != null)
				{
					m_ObjectAllSkinnedMeshRenderer.Add(component);
				}
			}
			if (item.childCount > 0)
			{
				SetAllSkinnedMeshRenderer(item);
			}
		}
	}

	public void ObjectTurn()
	{
		exSprite[] componentsInChildren = GetComponentsInChildren<exSprite>(true);
		foreach (exSprite sprite in componentsInChildren)
		{
			_SpriteTurn(sprite);
		}
		Transform[] componentsInChildren2 = GetComponentsInChildren<Transform>(true);
		foreach (Transform transform in componentsInChildren2)
		{
			if (!(transform == base.transform))
			{
				Vector3 localPosition = transform.localPosition;
				transform.localPosition = Vector3.Scale(localPosition, new Vector3(-1f, 1f, 1f));
				Quaternion localRotation = transform.localRotation;
				localRotation.z = 0f - localRotation.z;
				transform.localRotation = localRotation;
			}
		}
		m_ObjectTurnFlag = !TurnFlag;
		ProcessingFacilityManager component = GetComponent<ProcessingFacilityManager>();
		if (component != null)
		{
			component.ObjectTurn();
		}
		AmuseBuildingManager component2 = GetComponent<AmuseBuildingManager>();
		if (component2 != null)
		{
			component2.ObjectTurn();
		}
	}

	private void _SpriteTurn(exSprite sprite)
	{
		if (sprite.name.IndexOf("CompletionItem") != 0)
		{
			Vector2 b = new Vector2(-1f, 1f);
			sprite.offset = Vector2.Scale(sprite.offset, b);
			sprite.scale = Vector2.Scale(sprite.scale, b);
			sprite.shear = Vector2.Scale(sprite.shear, new Vector2(1f, -1f));
		}
	}

	public void ObjectPutAway()
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(m_GetItem);
		gameObject.transform.parent = UIController.sInstance.m_ShopIcon.transform;
		Vector3 vector = GameController.sInstance.m_MainCamera.WorldToScreenPoint(base.transform.position);
		gameObject.transform.position = UIController.sInstance.m_UICamera.ScreenToWorldPoint(new Vector3(vector.x, vector.y, 0f));
		UIGetItemAnimation component = gameObject.GetComponent<UIGetItemAnimation>();
		ItemListParam itemList = GameController.sInstance.m_ItemList;
		ItemList objectName = itemList.Param[m_ObjectType].ObjectName;
		if (component != null)
		{
			component.SetItemSprite(objectName);
		}
	}

	public bool IsFixed()
	{
		AssistButtons sInstance = AssistButtons.sInstance;
		return sInstance == null || sInstance.TargetObject != this;
	}

	public int EdgeLength()
	{
		int sideDiamond = m_SideDiamond;
		int i;
		for (i = 1; i * i < sideDiamond; i++)
		{
		}
		return i;
	}

	public void Destroy()
	{
		m_AllObject.Remove(this);
		UnityEngine.Object.Destroy(base.gameObject);
	}

	public void SetOnMap(int mapid, int? objType = null)
	{
		m_MapId = mapid;
		int num = EdgeLength();
		MapController.SetObjectType(mapid, num, (!objType.HasValue) ? m_ObjectType : objType.Value, this, string.Empty);
		Vector3 mapPoint = MapController.m_MapGrid[mapid].m_MapPoint;
		base.transform.localPosition = new Vector3(mapPoint.x, mapPoint.y - 1f, mapPoint.y + (float)(num - 1) + m_offsetZ);
		m_DefaultPosition = base.transform.localPosition;
	}

	public Vector3 GetCenter()
	{
		int num = EdgeLength();
		return base.transform.localPosition + new Vector3(0f, num, num);
	}

	public void SetShopPointAnimation()
	{
	}

	private void ExpOnStart()
	{
		m_ShopExperienceTextObj.transform.Find("ShopExp").GetComponent<TextMeshHelper>().SetAlpha(1f);
		m_ShopExperienceTextObj.transform.Find("Icon").GetComponent<exSprite>().color = Color.white;
		m_ShopExperienceTimer = 0f;
	}

	private void ExpOnUpdate()
	{
		m_ShopExperienceTimer += Time.deltaTime;
		if (m_ShopExperienceTimer > 1f)
		{
			float num = 2f - m_ShopExperienceTimer;
			m_ShopExperienceTextObj.transform.Find("ShopExp").GetComponent<TextMeshHelper>().SetAlpha(num);
			m_ShopExperienceTextObj.transform.Find("Icon").GetComponent<exSprite>().color = new Color(1f, 1f, 1f, num);
		}
	}

	private void ExpOnCompleate()
	{
		UnityEngine.Object.Destroy(m_ShopExperienceTextObj);
	}
}
