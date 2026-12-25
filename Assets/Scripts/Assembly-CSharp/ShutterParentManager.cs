using System.Collections.Generic;
using UnityEngine;

public class ShutterParentManager : MonoBehaviour
{
	public enum ShutterState
	{
		NONE = 0,
		OPEN = 1,
		CLOSE = 2
	}

	public enum ShutterType
	{
		NONE = 0,
		NORMAL = 1,
		SPECIAL = 2
	}

	public static ShutterParentManager sInstance;

	public ScrollState m_ScrollState;

	public GameObject m_ScrollObj;

	public ShutterState m_ShutterState;

	public GameObject m_HitObj;

	private Camera m_UICamera;

	private Vector3 m_DefaultShutterPosition;

	private Vector3 m_FirstShutterPosition;

	private Vector3 m_DefaultMousePosition;

	private Vector3 m_NowMousePosition;

	private bool m_MovingFlag;

	private Vector3 m_ReleasePosition;

	private Vector3 m_TabReleasePosition;

	private float m_GoalPos;

	private float m_TabGoalPos;

	private float m_LastMouseX;

	private float m_DeltaTime;

	private float m_ShutterOpenXPos;

	private float m_ShutterNormalLimitMax;

	private float m_ShutterNormalLimitMin;

	private float m_ShutterSpecialLimitMax;

	private float m_ShutterSpecialLimitMin;

	private float m_ShutterBeganPosX;

	private Vector3 m_PrevInputPosition;

	private Vector3 m_ScrollTouchBeganPos;

	private Vector3 m_ScrollTouchNowPos;

	private Vector3 m_TouchObjBeganPos;

	private Vector3 m_ScrollTouchOldNowPos;

	private float m_Reverb_X;

	private float m_Reverb_Y;

	private int m_TouchMoveCount;

	private int m_TouchStayCount;

	private float m_ReverbRate = 0.9f;

	private float m_Limit;

	private bool m_ScrollFlag;

	private float m_ScrollLimitTop;

	private bool m_PermitSlide = true;

	private bool m_OpenAuto;

	private bool m_CloseAuto;

	private bool m_AfterPermit;

	public bool m_Touchable = true;

	public GameObject m_NormalShutter;

	public GameObject m_NormalScrolleObj;

	private Vector3 m_ShutterItemBeganPos;

	private Vector3 m_MoveUITouchNowPos;

	private Vector3 m_MoveUIBeganPos;

	private GameObject m_ShutterItemParent;

	private bool m_PermitHeightScroll;

	private bool m_PermitWidthScroll;

	public exAtlas m_MainAtlas;

	public Transform m_ItemInformation;

	public Transform[] m_SortFrames;

	public exSpriteBorder m_WakuBorder;

	public BoxCollider m_ClipCollider;

	private void Awake()
	{
		sInstance = this;
	}

	private void Start()
	{
		m_UICamera = TouchController.sInstance.m_UICamera;
		m_DefaultShutterPosition = base.transform.localPosition;
		m_ShutterNormalLimitMax = m_DefaultShutterPosition.x + 600f;
		m_ShutterSpecialLimitMax = m_DefaultShutterPosition.x + 300f;
		m_ShutterOpenXPos = m_ShutterNormalLimitMax;
		m_ScrollObj = m_NormalScrolleObj;
		float num = m_UICamera.orthographicSize * 1.5f - 50f;
		m_WakuBorder.height = num;
		ShutterNormalManager.sInstance.transform.localPosition += new Vector3(0f, num - 580f, 0f);
		float num2 = num / 1.5f - m_ClipCollider.transform.localPosition.y;
		m_ClipCollider.center += new Vector3(0f, 0f - num2 / 2f, 0f);
		m_ClipCollider.size += new Vector3(0f, num2, 0f);
	}

	private void Update()
	{
		if (m_ShutterState == ShutterState.OPEN)
		{
			CheckTouch();
			UpdateReverb();
			OverLimitCheck();
		}
		if (m_PermitSlide)
		{
			ShutterCheck();
		}
		if (m_OpenAuto)
		{
			OpenShutter();
			if (m_DeltaTime >= 1f)
			{
				m_OpenAuto = false;
				m_DeltaTime = 0f;
				m_ScrollObj.transform.localPosition = new Vector3(m_ScrollObj.transform.localPosition.x, m_ScrollLimitTop, m_ScrollObj.transform.localPosition.z);
				SetSlideParam(m_AfterPermit);
			}
		}
		else
		{
			if (!m_CloseAuto)
			{
				return;
			}
			CloseShutter();
			if (m_DeltaTime >= 1f)
			{
				m_CloseAuto = false;
				m_DeltaTime = 0f;
				if (Singleton<DialogManager>.I.ForefrontPanel == null)
				{
					TouchController.m_TouchableFlag = true;
				}
				SetSlideParam(m_AfterPermit);
				ShutterNormalManager.sInstance.SetInnerShutter();
			}
		}
	}

	public void ButtonReleased(ButtonManager iButton)
	{
		switch (iButton.name)
		{
		case "Config":
			UIController.OpenDialog("DialogConfig");
			break;
		}
	}

	private void CheckTouch()
	{
		Ray ray = m_UICamera.ScreenPointToRay(Input.mousePosition);
		RaycastHit hitInfo;
		if (Physics.Raycast(ray, out hitInfo))
		{
			TouchPhase touchPhase = TouchPhase.Canceled;
			Vector3 vector = Vector3.zero;
			if (Input.touchCount > 0)
			{
				touchPhase = Input.GetTouch(0).phase;
				vector = Input.GetTouch(0).position;
			}
			else if (Input.GetMouseButtonDown(0))
			{
				touchPhase = TouchPhase.Began;
				m_PrevInputPosition = Input.mousePosition;
			}
			else if (m_PrevInputPosition == Input.mousePosition && Input.GetMouseButton(0))
			{
				touchPhase = TouchPhase.Stationary;
				vector = Input.mousePosition;
			}
			else if (m_PrevInputPosition != Input.mousePosition && Input.GetMouseButton(0))
			{
				touchPhase = TouchPhase.Moved;
				vector = Input.mousePosition;
			}
			else if (Input.GetMouseButtonUp(0))
			{
				touchPhase = TouchPhase.Ended;
			}
			switch (touchPhase)
			{
			case TouchPhase.Began:
			{
				m_HitObj = hitInfo.transform.gameObject;
				ButtonManager component = hitInfo.transform.GetComponent<ButtonManager>();
				if (Input.touchCount > 0)
				{
					m_PrevInputPosition = vector;
				}
				m_ScrollTouchBeganPos = m_UICamera.ScreenToWorldPoint(m_PrevInputPosition);
				m_TouchObjBeganPos = m_ScrollObj.transform.localPosition;
				m_ShutterBeganPosX = base.transform.localPosition.x;
				switch (m_HitObj.transform.tag)
				{
				case "Button":
				case "ScrollerButton":
					if (!(component != null))
					{
					}
					break;
				case "TransparentButton":
					if (component != null)
					{
						component.OnTouchBeganCallBack();
					}
					break;
				}
				m_MoveUIBeganPos = m_HitObj.transform.localPosition;
				m_PermitHeightScroll = true;
				m_PermitWidthScroll = false;
				m_TouchMoveCount = 0;
				m_TouchStayCount = 0;
				m_Reverb_X = 0f;
				m_Reverb_Y = 0f;
				m_ScrollFlag = false;
				SetItemInfo(false);
				break;
			}
			case TouchPhase.Stationary:
				if (m_HitObj != null)
				{
					SetItemInfo(true, m_HitObj.GetComponent<ShutterNormalBoxManager>());
				}
				break;
			case TouchPhase.Moved:
				if (m_HitObj != null)
				{
					ButtonManager component2 = m_HitObj.transform.GetComponent<ButtonManager>();
					m_ScrollTouchNowPos = m_UICamera.ScreenToWorldPoint(vector);
					Vector2 vector2 = m_ScrollTouchNowPos - m_ScrollTouchBeganPos;
					m_MoveUITouchNowPos = m_UICamera.ScreenToWorldPoint(vector);
					Vector3 vector3 = m_MoveUITouchNowPos - m_ScrollTouchBeganPos;
					float num = vector3.x + m_MoveUIBeganPos.x;
					float num2 = vector3.y + m_MoveUIBeganPos.y;
					if (m_HitObj.transform.tag == "Scroller" || m_HitObj.transform.tag == "ScrollerButton" || m_HitObj.transform.tag == "ShutterItem" || (m_HitObj.transform.tag == "UIObject" && m_PermitHeightScroll))
					{
						if (component2 != null)
						{
							if (m_HitObj != hitInfo.transform.gameObject)
							{
								if (m_HitObj != null)
								{
									ButtonManager component3 = m_HitObj.GetComponent<ButtonManager>();
									if (component3 != null)
									{
										component3.OnTouchEndCallBack();
									}
								}
								m_HitObj = hitInfo.transform.gameObject;
							}
							component2.OnTouchMoveCallBack();
						}
						SetItemInfo(true, m_HitObj.GetComponent<ShutterNormalBoxManager>());
						if (m_ScrollState == ScrollState.HEIGHT)
						{
							num2 = vector2.y + m_TouchObjBeganPos.y;
							m_ScrollObj.transform.localPosition = new Vector3(m_ScrollObj.transform.localPosition.x, num2, m_ScrollObj.transform.localPosition.z);
						}
					}
					else
					{
						switch (m_HitObj.transform.name)
						{
						case "Grip":
							if (m_AfterPermit)
							{
								num += m_ShutterBeganPosX;
								if (num < m_DefaultShutterPosition.x)
								{
									num = m_DefaultShutterPosition.x;
								}
								else if (num > m_ShutterOpenXPos)
								{
									num = m_ShutterOpenXPos;
								}
								base.transform.localPosition = new Vector3(num, m_DefaultShutterPosition.y, m_DefaultShutterPosition.z);
							}
							break;
						}
					}
					m_TouchMoveCount++;
					if (Vector2.Distance(m_ScrollTouchOldNowPos, m_ScrollTouchNowPos) < 0.3f)
					{
						m_TouchMoveCount += 1000;
						m_TouchStayCount++;
					}
					if (Vector2.Distance(m_ScrollTouchOldNowPos, m_ScrollTouchNowPos) > 1f && m_TouchMoveCount > 1000)
					{
						m_TouchMoveCount = m_TouchStayCount;
					}
					if (Vector2.Distance(m_ScrollTouchBeganPos, m_ScrollTouchNowPos) > 5f)
					{
						m_ScrollFlag = true;
					}
					m_ScrollTouchOldNowPos = m_ScrollTouchNowPos;
				}
				else if (hitInfo.transform != null && hitInfo.transform.name == "Grip")
				{
					m_HitObj = hitInfo.transform.gameObject;
					m_ShutterBeganPosX = base.transform.localPosition.x;
					m_MoveUIBeganPos = m_HitObj.transform.localPosition;
					m_ScrollTouchBeganPos = m_UICamera.ScreenToWorldPoint(vector);
				}
				break;
			case TouchPhase.Ended:
				TouchController.sInstance.SetUITouch(false);
				m_PermitHeightScroll = false;
				m_PermitWidthScroll = false;
				if (m_ShutterItemParent != null)
				{
					m_ShutterItemParent = null;
				}
				if (!m_ScrollFlag && m_AfterPermit && ((m_HitObj != null && m_HitObj.name == "Grip") || (hitInfo.transform != null && hitInfo.transform.name == "Grip")))
				{
					if (base.transform.localPosition.x == m_DefaultShutterPosition.x)
					{
						AutoOpen(true, ShutterType.NORMAL);
					}
					else if (base.transform.localPosition.x == m_ShutterOpenXPos)
					{
						AutoClose(true);
					}
				}
				if (m_TouchMoveCount != 0 && m_HitObj != null && (m_HitObj.tag == "Scroller" || m_HitObj.tag == "UIObject" || m_HitObj.tag == "ShutterItem"))
				{
					m_Reverb_X = (m_ScrollTouchNowPos.x - m_ScrollTouchBeganPos.x) / (float)m_TouchMoveCount;
					m_Reverb_Y = (m_ScrollTouchNowPos.y - m_ScrollTouchBeganPos.y) / (float)m_TouchMoveCount;
				}
				if (m_HitObj != null)
				{
					SetItemInfo(false);
				}
				m_HitObj = null;
				break;
			}
			return;
		}
		if (m_HitObj != null)
		{
			TouchPhase touchPhase2 = TouchPhase.Canceled;
			Vector3 position = Vector3.zero;
			if (Input.touchCount > 0)
			{
				touchPhase2 = Input.GetTouch(0).phase;
				position = Input.GetTouch(0).position;
			}
			else if (Input.GetMouseButtonDown(0))
			{
				touchPhase2 = TouchPhase.Began;
				m_PrevInputPosition = Input.mousePosition;
			}
			else if (m_PrevInputPosition == Input.mousePosition && Input.GetMouseButton(0))
			{
				touchPhase2 = TouchPhase.Stationary;
				position = Input.mousePosition;
			}
			else if (m_PrevInputPosition != Input.mousePosition && Input.GetMouseButton(0))
			{
				touchPhase2 = TouchPhase.Moved;
				position = Input.mousePosition;
			}
			else if (Input.GetMouseButtonUp(0))
			{
				touchPhase2 = TouchPhase.Ended;
			}
			switch (touchPhase2)
			{
			case TouchPhase.Began:
				m_ShutterBeganPosX = base.transform.localPosition.x;
				SetItemInfo(false);
				break;
			case TouchPhase.Moved:
			case TouchPhase.Stationary:
			{
				m_MoveUITouchNowPos = m_UICamera.ScreenToWorldPoint(position);
				Vector3 vector4 = m_MoveUITouchNowPos - m_ScrollTouchBeganPos;
				float num3 = vector4.x + m_MoveUIBeganPos.x;
				float num4 = vector4.y + m_MoveUIBeganPos.y + 30f;
				if (!(m_HitObj != null))
				{
					break;
				}
				switch (m_HitObj.transform.name)
				{
				case "Grip":
					if (m_AfterPermit)
					{
						num3 += m_ShutterBeganPosX;
						if (num3 < m_DefaultShutterPosition.x)
						{
							num3 = m_DefaultShutterPosition.x;
						}
						else if (num3 > m_ShutterOpenXPos)
						{
							num3 = m_ShutterOpenXPos;
						}
						base.transform.localPosition = new Vector3(num3, m_DefaultShutterPosition.y, m_DefaultShutterPosition.z);
					}
					break;
				}
				break;
			}
			case TouchPhase.Ended:
				m_ItemInformation.gameObject.SetActive(false);
				m_PermitHeightScroll = false;
				m_PermitWidthScroll = false;
				m_HitObj = null;
				break;
			}
		}
		if (m_ShutterItemParent != null)
		{
			m_ShutterItemParent = null;
		}
	}

	protected void UpdateReverb()
	{
		float num = 0f;
		float num2 = 0f;
		if (m_ScrollState == ScrollState.WIDTH)
		{
			num = m_ScrollObj.transform.localPosition.x + m_Reverb_X;
			m_ScrollObj.transform.localPosition = new Vector3(num, m_ScrollObj.transform.localPosition.y, m_ScrollObj.transform.localPosition.z);
			m_Reverb_X *= m_ReverbRate;
		}
		else if (m_ScrollState == ScrollState.HEIGHT)
		{
			num2 = m_ScrollObj.transform.localPosition.y + m_Reverb_Y;
			m_ScrollObj.transform.localPosition = new Vector3(m_ScrollObj.transform.localPosition.x, num2, m_ScrollObj.transform.localPosition.z);
			m_Reverb_Y *= m_ReverbRate;
		}
	}

	public void SetLimit(float limit)
	{
		m_Limit = limit;
	}

	protected void OverLimitCheck()
	{
		Vector3 localPosition = m_ScrollObj.transform.localPosition;
		Vector3 zero = Vector3.zero;
		float num = 0f;
		float num2 = 0f;
		if (m_ScrollState == ScrollState.WIDTH)
		{
			num = m_Limit;
			if (m_ScrollObj.transform.localPosition.x > 0.1f)
			{
				zero = new Vector3(0f, localPosition.y, localPosition.z);
				m_ScrollObj.transform.localPosition = Vector3.Lerp(localPosition, zero, (!(localPosition.x < 0.1f)) ? 0.3f : 1f);
			}
			else if (m_ScrollObj.transform.localPosition.x < num)
			{
				zero = new Vector3(num, localPosition.y, localPosition.z);
				m_ScrollObj.transform.localPosition = Vector3.Lerp(localPosition, zero, (!(localPosition.x > num)) ? 0.3f : 1f);
			}
		}
		else if (m_ScrollState == ScrollState.HEIGHT)
		{
			num2 = m_Limit;
			if (m_ScrollObj.transform.localPosition.y < m_ScrollLimitTop)
			{
				zero = new Vector3(localPosition.x, m_ScrollLimitTop, localPosition.z);
				m_ScrollObj.transform.localPosition = Vector3.Lerp(localPosition, zero, (!(localPosition.y > m_ScrollLimitTop)) ? 0.3f : 1f);
			}
			else if (m_ScrollObj.transform.localPosition.y > num2)
			{
				zero = new Vector3(localPosition.x, num2, localPosition.z);
				m_ScrollObj.transform.localPosition = Vector3.Lerp(localPosition, zero, (!(localPosition.y < num2)) ? 0.3f : 1f);
			}
		}
	}

	public void ButtonCheck(ButtonManager button, string touchType)
	{
		if (!(button != null))
		{
			return;
		}
		switch (touchType)
		{
		case "Began":
			if (button.MethodToInvoke != null)
			{
				button.OnTouchBeganCallBack();
			}
			button.StartAnimation("Press");
			break;
		case "Moved":
			if (button.MethodToMoved != null)
			{
				button.OnTouchMoveCallBack();
			}
			button.StartAnimation("Release");
			break;
		case "Ended":
			if (button.MethodToEnded != null)
			{
				button.OnTouchEndCallBack();
			}
			button.StartAnimation("Release");
			break;
		}
	}

	public void SetSlideParam(bool permition)
	{
		m_PermitSlide = permition;
	}

	public void AutoOpen(bool afterPermit, ShutterType type, Dictionary<ItemList, int> Items = null, Dictionary<ItemList, int> SecondSoratItems = null)
	{
		if (m_CloseAuto)
		{
			m_CloseAuto = false;
		}
		m_AfterPermit = afterPermit;
		m_ReleasePosition = m_DefaultShutterPosition;
		if (base.transform.localPosition.x == m_ShutterOpenXPos)
		{
			SetSlideParam(m_AfterPermit);
		}
		else
		{
			m_OpenAuto = true;
		}
		SwitchShutterType(type, Items, SecondSoratItems);
	}

	public void AutoClose(bool afterPermit)
	{
		ShutterNormalManager.sInstance.SetStepSort(false);
		m_AfterPermit = afterPermit;
		SetItemInfo(false);
		m_ReleasePosition = new Vector3(m_ShutterOpenXPos, m_DefaultShutterPosition.y, m_DefaultShutterPosition.z);
		if (base.transform.localPosition.x == m_DefaultShutterPosition.x)
		{
			SetSlideParam(m_AfterPermit);
		}
		else
		{
			m_CloseAuto = true;
		}
	}

	public void SetStepSort(bool isEnable, Dictionary<ItemList, int> Items = null, Dictionary<ItemList, int> SecondSort = null)
	{
		ShutterNormalManager.sInstance.SetStepSort(isEnable, Items, SecondSort);
	}

	public void SwitchShutterType(ShutterType type, Dictionary<ItemList, int> Items = null, Dictionary<ItemList, int> SecondSort = null)
	{
		if (type == ShutterType.NORMAL)
		{
			m_ShutterOpenXPos = m_ShutterNormalLimitMax;
			m_ScrollObj = m_NormalScrolleObj;
			m_NormalShutter.SetActive(true);
			ShutterNormalManager.sInstance.SetInnerShutter(Items, SecondSort);
		}
	}

	private void ShutterCheck()
	{
		if (!m_MovingFlag)
		{
			if (TouchController.sInstance.IsUITouch() && m_HitObj != null && m_HitObj.transform.name == "Grip")
			{
				EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.BarnEnter);
				m_DefaultMousePosition = Input.mousePosition;
				m_FirstShutterPosition = base.transform.localPosition;
				m_MovingFlag = true;
				ShutterNormalManager.sInstance.SetInnerShutter();
			}
		}
		else
		{
			if (TouchController.sInstance.IsUITouch())
			{
				return;
			}
			if (base.transform.localPosition.x != m_ShutterOpenXPos && base.transform.localPosition.x != m_DefaultShutterPosition.x)
			{
				if (m_DeltaTime == 0f)
				{
					m_ReleasePosition = base.transform.localPosition;
					m_ShutterState = ShutterState.NONE;
				}
				if (base.transform.localPosition.x > m_DefaultShutterPosition.x / 2f)
				{
					OpenShutter();
				}
				else
				{
					CloseShutter();
				}
			}
			else
			{
				if (base.transform.localPosition == m_DefaultShutterPosition)
				{
					m_ShutterState = ShutterState.CLOSE;
				}
				m_ScrollFlag = false;
				m_DeltaTime = 0f;
				m_MovingFlag = false;
			}
		}
	}

	public void OpenShutter()
	{
		m_DeltaTime += Time.deltaTime * 3f;
		m_ShutterState = ShutterState.OPEN;
		base.transform.localPosition = Vector3.Lerp(m_ReleasePosition, new Vector3(m_ShutterOpenXPos, m_DefaultShutterPosition.y, m_DefaultShutterPosition.z), m_DeltaTime);
	}

	public void CloseShutter()
	{
		m_DeltaTime += Time.deltaTime * 3f;
		m_ShutterState = ShutterState.CLOSE;
		base.transform.localPosition = Vector3.Lerp(m_ReleasePosition, m_DefaultShutterPosition, m_DeltaTime);
	}

	private void Clipping(exClipping clipObj, Transform clipping)
	{
		foreach (Transform item in clipping)
		{
			exPlane component = item.GetComponent<exPlane>();
			if (component != null && item.tag != "UIObject")
			{
				clipObj.AddPlane(component);
			}
			Clipping(clipObj, item);
		}
	}

	private void SetItemInfo(bool visibility, ShutterNormalBoxManager box = null)
	{
		if (m_ItemInformation.gameObject.activeSelf == visibility)
		{
			return;
		}
		if (visibility)
		{
			if (!(box != null))
			{
				return;
			}
			ItemList itemName = box.m_ItemName;
			foreach (Transform item in m_ItemInformation)
			{
				switch (item.name)
				{
				case "ItemCount":
					item.GetComponent<TextMeshHelper>().SetText(UIController.GetItemCountText(box.m_Count));
					break;
				case "ItemName":
				{
					string text = GameString.GetString(itemName.ToString() + "_r");
					int num = ((Property.LanguageIndex == Property.LANGUAGES.EN) ? 14 : 7);
					if (text != null)
					{
						int num2 = 0;
						if (Property.LanguageIndex == Property.LANGUAGES.JP)
						{
							num2 = text.IndexOf("(");
							if (num2 >= 0)
							{
								text = text.Insert(num2, "\n") + string.Empty;
							}
						}
						else
						{
							num2 = text.Length;
						}
						item.GetComponent<TextMesh>().characterSize = ((num2 >= num) ? 6 : 8);
					}
					else
					{
						text = GameString.GetString(itemName.ToString());
						if (text == null)
						{
							text = itemName.ToString();
						}
						item.GetComponent<TextMesh>().characterSize = ((text.Length >= num) ? 6 : 8);
					}
					item.GetComponent<TextMeshHelper>().SetText(text);
					break;
				}
				case "ItemIcon":
					item.GetComponent<ItemIconSprite>().SetSprite(itemName);
					break;
				}
			}
			m_ItemInformation.gameObject.SetActive(true);
			m_ItemInformation.GetComponent<Animation>().Play("PopItemInformation");
		}
		else
		{
			m_ItemInformation.gameObject.SetActive(false);
		}
	}
}
