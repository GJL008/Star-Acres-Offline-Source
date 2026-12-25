using System;
using UnityEngine;

public abstract class DialogBase : MonoBehaviour
{
	[Serializable]
	public class FlickerParam
	{
		public bool m_IsFlickEnable;

		public int m_MaxPageNum;

		public float m_PageSize;

		public float m_EnableFlickCount = 10f;

		public float m_EnableFlickTravel = 100f;

		public float m_ExcursionTime = 1f;

		public int m_PageIndex;

		public float m_TargetPos;

		public float m_StoreTime;
	}

	public static DialogBase sInstance;

	private PanelState m_State;

	private string m_NowPlayAnimName;

	private Action m_AfterCloseAction;

	private exSpriteBorder uiSpriteBorder;

	private float m_AlphaTimer;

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

	private bool m_ShowBg;

	private bool m_DialogEnable;

	private bool m_MoveUIFlag;

	private Vector3 m_MoveUIBeganPos;

	private Vector3 m_MoveUITouchNowPos;

	private bool m_IsAutoScrolling;

	public GameObject m_LastTouchObj;

	public ScrollState m_ScrollState;

	public GameObject m_ScrollObj;

	public FlickerParam m_Flick;

	public bool m_TutorialFlag;

	public Material[] m_usedMaterial;

	private GameObject dummyBackKeyButton;

	private float m_LongTouchUIObjectTimer;

	private float m_LastAddUIObjectTime;

	private Vector3 m_TargetPos = Vector3.zero;

	private Camera m_UICamera
	{
		get
		{
			return (!(UICamera.Get() == null)) ? UICamera.Get() : TitleCamera.Get();
		}
	}

	public virtual bool IsPanelStackEnable
	{
		get
		{
			return true;
		}
	}

	protected virtual bool DontPlayOpenAnimation
	{
		get
		{
			return false;
		}
	}

	protected virtual bool DontPlayCloseAnimation
	{
		get
		{
			return false;
		}
	}

	protected virtual bool IsCloseAnimationPlaying
	{
		get
		{
			return GetComponent<Animation>().IsPlaying(m_NowPlayAnimName);
		}
	}

	public static void ResetStaticValues()
	{
	}

	public bool IsShowing()
	{
		return Singleton<DialogManager>.I.IsForefront(sInstance);
	}

	public abstract bool IsMoneyEnable();

	public virtual bool IsBackgroundEnable()
	{
		return true;
	}

	protected void Awake()
	{
		sInstance = this;
	}

	protected virtual void Start()
	{
		dummyBackKeyButton = new GameObject("CloseButton");
		ButtonManager buttonManager = dummyBackKeyButton.AddComponent<ButtonManager>();
		buttonManager.CallBackClass = base.gameObject;
		dummyBackKeyButton.transform.parent = base.gameObject.transform;
	}

	protected virtual void Update()
	{
		if (!Singleton<DialogManager>.I.IsForefront(this))
		{
			return;
		}
		switch (m_State)
		{
		case PanelState.START_OPEN:
			Singleton<DialogManager>.I.StartOpenDialog(IsMoneyEnable(), IsBackgroundEnable());
			UIController.CloseShutter();
			TouchController.m_TouchableFlag = false;
			StartOpen();
			ResetReverb();
			SetState(PanelState.OPEN);
			break;
		case PanelState.OPEN:
			Open();
			if (GetComponent<Animation>() == null || !GetComponent<Animation>().IsPlaying(m_NowPlayAnimName))
			{
				SetState(PanelState.FINISH_OPEN);
			}
			break;
		case PanelState.FINISH_OPEN:
			FinishOpen();
			SetState(PanelState.OPENED);
			TutorialController.OnFinishOpenDialog(base.gameObject.name);
			break;
		case PanelState.OPENED:
			Opened();
			break;
		case PanelState.START_CLOSE:
			StartClose();
			Singleton<DialogManager>.I.StartCloseDialog();
			SetState(PanelState.CLOSE);
			break;
		case PanelState.CLOSE:
			Close();
			if (GetComponent<Animation>() == null || !IsCloseAnimationPlaying)
			{
				SetState(PanelState.FINISH_CLOSE);
			}
			break;
		case PanelState.FINISH_CLOSE:
			if (!SpeechManager.m_SpeechingFlag && !ShopDialog.m_BuyExtendShop)
			{
				TouchController.m_TouchableFlag = true;
			}
			FinishClose();
			Singleton<DialogManager>.I.FinishCloseDialog();
			_UnloadTexture();
			if (m_AfterCloseAction != null)
			{
				m_AfterCloseAction();
				m_AfterCloseAction = null;
			}
			break;
		}
	}

	protected virtual void StartOpen()
	{
	}

	protected virtual void Open()
	{
	}

	protected virtual void FinishOpen()
	{
	}

	protected virtual void Opened()
	{
	}

	protected virtual void StartClose()
	{
	}

	protected virtual void Close()
	{
	}

	protected virtual void FinishClose()
	{
	}

	public virtual void ButtonReleased(ButtonManager iButton)
	{
	}

	public void SetState(PanelState state)
	{
		m_State = state;
	}

	public PanelState GetState()
	{
		return m_State;
	}

	public void PlayOpenAnimation(string animationName, DialogBase panel)
	{
		_LoadTexture();
		if (animationName == null)
		{
			ReplaceOpenWithNoneAnime(panel);
		}
		else if (panel.name == "DialogShopOrder")
		{
			ReplaceOpenWithNoneAnime(panel);
		}
		else
		{
			Open(animationName, panel);
		}
	}

	private void ReplaceOpenWithNoneAnime(DialogBase panel)
	{
		Singleton<DialogManager>.I.ReplaceOpen(panel);
		SetState(PanelState.START_OPEN);
	}

	private void Open(string animationName, DialogBase panel)
	{
		m_NowPlayAnimName = animationName;
		if (!DontPlayOpenAnimation)
		{
			GetComponent<Animation>().Play(m_NowPlayAnimName);
		}
		Singleton<DialogManager>.I.Open(panel);
		SetState(PanelState.START_OPEN);
	}

	public void PlayCloseAnimation(string animationName, Action afterAct = null)
	{
		if (afterAct != null)
		{
			m_AfterCloseAction = afterAct;
		}
		if (animationName != null)
		{
			m_NowPlayAnimName = animationName;
			if (!DontPlayCloseAnimation)
			{
				GetComponent<Animation>().Play(m_NowPlayAnimName);
			}
		}
		SetState(PanelState.START_CLOSE);
	}

	public void CloseNonAnimation(Action afterAct = null)
	{
		if (afterAct != null)
		{
			m_AfterCloseAction = afterAct;
		}
		SetState(PanelState.START_CLOSE);
		BackGroundAnimation.sInstance.SetBg(false);
	}

	protected void CheckTouch()
	{
		if (m_IsAutoScrolling)
		{
			return;
		}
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
				ButtonManager component5 = hitInfo.transform.GetComponent<ButtonManager>();
				m_LastTouchObj = hitInfo.transform.gameObject;
				if (Input.touchCount > 0)
				{
					m_PrevInputPosition = vector;
				}
				m_ScrollTouchBeganPos = m_UICamera.ScreenToWorldPoint(m_PrevInputPosition);
				if (m_ScrollState != ScrollState.NONE && m_ScrollObj != null)
				{
					m_TouchObjBeganPos = m_ScrollObj.transform.localPosition;
				}
				switch (hitInfo.transform.tag)
				{
				case "Button":
				case "ScrollerButton":
					if (component5 != null)
					{
						ButtonCheck(component5, "Began");
					}
					break;
				case "NonAnimButton":
					if (component5 != null)
					{
						ButtonCheck(component5, "Began", true);
					}
					break;
				case "TransparentButton":
					if (component5 != null)
					{
						component5.OnTouchBeganCallBack();
					}
					break;
				case "UIObject":
					if (!TutorialController.PlayingOrderTutorial())
					{
						m_MoveUIFlag = true;
						m_MoveUIBeganPos = m_LastTouchObj.transform.localPosition;
						m_LastTouchObj.GetComponent<Animation>().Play("SelectObjectAnimation");
						OrderUserItem component6 = m_LastTouchObj.transform.GetComponent<OrderUserItem>();
						if (component6 != null)
						{
							component6.SetVisiblity(true);
						}
					}
					break;
				}
				m_TouchMoveCount = 0;
				m_TouchStayCount = 0;
				m_Reverb_X = 0f;
				m_Reverb_Y = 0f;
				m_ScrollFlag = false;
				m_LongTouchUIObjectTimer = 0f;
				m_LastAddUIObjectTime = 0.1f;
				ResetFlick();
				break;
			}
			case TouchPhase.Moved:
			case TouchPhase.Stationary:
			{
				if (m_MoveUIFlag)
				{
					if (m_LastTouchObj.tag != "UIObject")
					{
						m_MoveUIFlag = false;
						break;
					}
					m_MoveUITouchNowPos = m_UICamera.ScreenToWorldPoint(vector);
					Vector3 vector2 = m_MoveUITouchNowPos - m_ScrollTouchBeganPos;
					float x = vector2.x + m_MoveUIBeganPos.x;
					float y = vector2.y + m_MoveUIBeganPos.y + 30f;
					if (!(m_LastTouchObj != null))
					{
						break;
					}
					m_LongTouchUIObjectTimer += Time.deltaTime;
					m_LastTouchObj.transform.localPosition = new Vector3(x, y, m_MoveUIBeganPos.z);
					if (Vector3.Distance(m_MoveUITouchNowPos, m_ScrollTouchBeganPos) < 100f && m_LongTouchUIObjectTimer > m_LastAddUIObjectTime + 0.1f)
					{
						OrderUserItem component7 = m_LastTouchObj.GetComponent<OrderUserItem>();
						if (component7 != null)
						{
							component7.AddItemSingle();
						}
						m_LastAddUIObjectTime = m_LongTouchUIObjectTimer;
					}
					break;
				}
				ButtonManager component8 = hitInfo.transform.GetComponent<ButtonManager>();
				m_ScrollTouchNowPos = m_UICamera.ScreenToWorldPoint(vector);
				Vector2 vector3 = m_ScrollTouchNowPos - m_ScrollTouchBeganPos;
				if (hitInfo.transform.tag == "Scroller" || hitInfo.transform.tag == "ScrollerButton")
				{
					if (component8 != null)
					{
						if (m_LastTouchObj != hitInfo.transform.gameObject)
						{
							if (m_LastTouchObj != null)
							{
								ButtonManager component9 = m_LastTouchObj.GetComponent<ButtonManager>();
								if (component9 != null)
								{
									component9.StartAnimation("Release");
								}
							}
							m_LastTouchObj = hitInfo.transform.gameObject;
						}
						component8.OnTouchMoveCallBack();
					}
					if ((m_ScrollState & ScrollState.WIDTH) != ScrollState.NONE && m_ScrollObj != null)
					{
						float num2 = vector3.x + m_TouchObjBeganPos.x;
						m_ScrollObj.transform.localPosition = new Vector3(num2, m_ScrollObj.transform.localPosition.y, m_ScrollObj.transform.localPosition.z);
						if (m_Flick.m_IsFlickEnable)
						{
							if (num2 < 0f)
							{
								float num3 = Mathf.Abs(num2) % Mathf.Abs(m_Flick.m_PageSize);
								if (num3 > Mathf.Abs(m_Flick.m_PageSize) / 2f)
								{
									m_Flick.m_PageIndex = Mathf.FloorToInt(Mathf.Abs(num2) / Mathf.Abs(m_Flick.m_PageSize));
									m_Flick.m_PageIndex++;
								}
								else
								{
									m_Flick.m_PageIndex = Mathf.FloorToInt(Mathf.Abs(num2) / Mathf.Abs(m_Flick.m_PageSize));
								}
								if (m_Flick.m_PageIndex < 0)
								{
									m_Flick.m_PageIndex = 0;
								}
								if (m_Flick.m_MaxPageNum <= m_Flick.m_PageIndex)
								{
									m_Flick.m_PageIndex = m_Flick.m_MaxPageNum - 1;
								}
							}
							else
							{
								m_Flick.m_PageIndex = 0;
							}
						}
					}
					if ((m_ScrollState & ScrollState.HEIGHT) != ScrollState.NONE && m_ScrollObj != null)
					{
						float y2 = vector3.y + m_TouchObjBeganPos.y;
						m_ScrollObj.transform.localPosition = new Vector3(m_ScrollObj.transform.localPosition.x, y2, m_ScrollObj.transform.localPosition.z);
					}
				}
				else if (m_LastTouchObj != hitInfo.transform.gameObject && m_LastTouchObj != null)
				{
					ButtonManager component10 = m_LastTouchObj.GetComponent<ButtonManager>();
					if (component10 != null)
					{
						m_LastTouchObj = null;
						if (component10.FocusOutIsReleaseFlag)
						{
							ButtonCheck(component10, "Moved", component10.tag == "NonAnimButton");
						}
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
				if (Vector2.Distance(m_ScrollTouchBeganPos, m_ScrollTouchNowPos) > 100f)
				{
					m_ScrollFlag = true;
				}
				m_ScrollTouchOldNowPos = m_ScrollTouchNowPos;
				break;
			}
			case TouchPhase.Ended:
			{
				if (m_MoveUIFlag)
				{
					if (m_LastTouchObj != null)
					{
						OrderUserItem component = m_LastTouchObj.GetComponent<OrderUserItem>();
						if (component != null)
						{
							component.AddItemSingle();
							component.ResetPosition();
							m_LastTouchObj.GetComponent<Animation>().Play("ReleaseObjectAnimation");
						}
					}
					m_MoveUIFlag = false;
					break;
				}
				ButtonManager component2 = hitInfo.transform.GetComponent<ButtonManager>();
				if (!m_ScrollFlag)
				{
					switch (hitInfo.transform.tag)
					{
					case "Button":
						if (component2 != null && m_LastTouchObj != null && m_LastTouchObj == hitInfo.transform.gameObject)
						{
							m_LastTouchObj = null;
							ButtonCheck(component2, "Ended");
						}
						break;
					case "NonAnimButton":
						if (component2 != null && m_LastTouchObj != null && m_LastTouchObj == hitInfo.transform.gameObject)
						{
							m_LastTouchObj = null;
							ButtonCheck(component2, "Ended", true);
						}
						break;
					case "ScrollerButton":
						if (component2 != null)
						{
							m_LastTouchObj = null;
							ButtonCheck(component2, "Ended");
						}
						break;
					case "TransparentButton":
						if (component2 != null)
						{
							component2.OnTouchEndCallBack();
						}
						break;
					case "UIObject":
						if (m_LastTouchObj != null)
						{
							OrderUserItem component3 = m_LastTouchObj.GetComponent<OrderUserItem>();
							if (component3 != null)
							{
								component3.ResetPosition();
							}
						}
						break;
					}
				}
				else
				{
					switch (hitInfo.transform.tag)
					{
					case "Button":
						if (component2 != null && m_LastTouchObj != null && m_LastTouchObj == hitInfo.transform.gameObject)
						{
							m_LastTouchObj = null;
							ButtonCheck(component2, "Ended");
						}
						break;
					case "NonAnimButton":
						if (component2 != null && m_LastTouchObj != null && m_LastTouchObj == hitInfo.transform.gameObject)
						{
							m_LastTouchObj = null;
							ButtonCheck(component2, "Ended", true);
						}
						break;
					case "UIObject":
						if (m_LastTouchObj != null)
						{
							OrderUserItem component4 = m_LastTouchObj.GetComponent<OrderUserItem>();
							if (component4 != null)
							{
								component4.ResetPosition();
							}
						}
						break;
					}
				}
				if (m_LastTouchObj != null)
				{
					m_LastTouchObj.transform.localScale = Vector3.one;
					m_LastTouchObj = null;
				}
				if (m_TouchMoveCount == 0)
				{
					break;
				}
				if (m_Flick.m_IsFlickEnable)
				{
					if ((float)m_TouchMoveCount < m_Flick.m_EnableFlickCount)
					{
						float num = m_ScrollObj.transform.localPosition.x - (float)m_Flick.m_PageIndex * m_Flick.m_PageSize;
						if (num < 0f && Mathf.Abs(num) > m_Flick.m_EnableFlickTravel)
						{
							m_Flick.m_PageIndex++;
						}
						else if (num > 0f && Mathf.Abs(num) > m_Flick.m_EnableFlickTravel)
						{
							m_Flick.m_PageIndex--;
						}
						if (m_Flick.m_PageIndex < 0)
						{
							m_Flick.m_PageIndex = 0;
						}
						if (m_Flick.m_MaxPageNum <= m_Flick.m_PageIndex)
						{
							m_Flick.m_PageIndex = m_Flick.m_MaxPageNum - 1;
						}
					}
					m_Flick.m_TargetPos = (float)m_Flick.m_PageIndex * m_Flick.m_PageSize;
					m_Flick.m_StoreTime = 0f;
				}
				else
				{
					m_Reverb_X = (m_ScrollTouchNowPos.x - m_ScrollTouchBeganPos.x) / (float)m_TouchMoveCount;
					m_Reverb_Y = (m_ScrollTouchNowPos.y - m_ScrollTouchBeganPos.y) / (float)m_TouchMoveCount;
				}
				break;
			}
			}
		}
		if (Input.GetKeyDown(KeyCode.Escape))
		{
			OnEscape();
		}
	}

	public void ButtonCheck(ButtonManager button, string touchType, bool nonAnim = false)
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
			if (!nonAnim)
			{
				button.StartAnimation("Press");
			}
			break;
		case "Moved":
			if (button.MethodToMoved != null)
			{
				button.OnTouchMoveCallBack();
			}
			if (!nonAnim)
			{
				button.StartAnimation("Release");
			}
			break;
		case "Ended":
			if (button.MethodToEnded != null)
			{
				button.OnTouchEndCallBack();
			}
			if (!nonAnim)
			{
				button.StartAnimation("Release");
			}
			break;
		}
	}

	protected void UpdateReverb()
	{
		if (m_Flick.m_IsFlickEnable)
		{
			if (m_Flick.m_StoreTime < m_Flick.m_ExcursionTime)
			{
				m_Flick.m_StoreTime += Time.deltaTime;
				Vector3 localPosition = m_ScrollObj.transform.localPosition;
				Vector3 vector = localPosition;
				Vector3 to = new Vector3(m_Flick.m_TargetPos, localPosition.y, localPosition.z);
				m_ScrollObj.transform.localPosition = Vector3.Lerp(vector, to, m_Flick.m_StoreTime / m_Flick.m_ExcursionTime);
			}
			return;
		}
		float num = 0f;
		float num2 = 0f;
		if ((m_ScrollState & ScrollState.WIDTH) != ScrollState.NONE && m_ScrollObj != null)
		{
			num = m_ScrollObj.transform.localPosition.x + m_Reverb_X;
			m_ScrollObj.transform.localPosition = new Vector3(num, m_ScrollObj.transform.localPosition.y, m_ScrollObj.transform.localPosition.z);
			m_Reverb_X *= m_ReverbRate;
		}
		if ((m_ScrollState & ScrollState.HEIGHT) != ScrollState.NONE && m_ScrollObj != null)
		{
			num2 = m_ScrollObj.transform.localPosition.y + m_Reverb_Y;
			m_ScrollObj.transform.localPosition = new Vector3(m_ScrollObj.transform.localPosition.x, num2, m_ScrollObj.transform.localPosition.z);
			m_Reverb_Y *= m_ReverbRate;
		}
	}

	protected void ResetFlick()
	{
		m_Flick.m_TargetPos = 0f;
		m_Flick.m_StoreTime = float.MaxValue;
	}

	protected void ResetReverb()
	{
		m_Reverb_X = 0f;
		m_Reverb_Y = 0f;
	}

	protected int GetPageIndex()
	{
		if (m_Flick.m_IsFlickEnable)
		{
			return m_Flick.m_PageIndex + 1;
		}
		return 0;
	}

	protected void PrevPage()
	{
		if (m_Flick.m_IsFlickEnable)
		{
			m_Flick.m_PageIndex--;
			SetPageIndex(m_Flick.m_PageIndex);
		}
	}

	protected void NextPage()
	{
		if (m_Flick.m_IsFlickEnable)
		{
			m_Flick.m_PageIndex++;
			SetPageIndex(m_Flick.m_PageIndex);
		}
	}

	protected void SetPageIndex(int index)
	{
		if (m_Flick.m_IsFlickEnable)
		{
			if (m_Flick.m_PageIndex < 0)
			{
				m_Flick.m_PageIndex = 0;
			}
			if (m_Flick.m_MaxPageNum <= m_Flick.m_PageIndex)
			{
				m_Flick.m_PageIndex = m_Flick.m_MaxPageNum - 1;
			}
			m_Flick.m_TargetPos = (float)m_Flick.m_PageIndex * m_Flick.m_PageSize;
			m_Flick.m_StoreTime = 0f;
		}
	}

	protected void SetLimit(float limit)
	{
		m_Limit = limit;
	}

	protected void OverLimitCheck()
	{
		if (!(m_ScrollObj != null))
		{
			return;
		}
		Vector3 localPosition = m_ScrollObj.transform.localPosition;
		Vector3 zero = Vector3.zero;
		float num = 0f;
		float num2 = 0f;
		if ((m_ScrollState & ScrollState.WIDTH) != ScrollState.NONE)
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
		if ((m_ScrollState & ScrollState.HEIGHT) != ScrollState.NONE)
		{
			num2 = m_Limit;
			if (m_ScrollObj.transform.localPosition.y < -0.1f)
			{
				zero = new Vector3(localPosition.x, 0f, localPosition.z);
				m_ScrollObj.transform.localPosition = Vector3.Lerp(localPosition, zero, (!((double)localPosition.y > -0.1)) ? 0.3f : 1f);
			}
			else if (m_ScrollObj.transform.localPosition.y > num2)
			{
				zero = new Vector3(localPosition.x, num2, localPosition.z);
				m_ScrollObj.transform.localPosition = Vector3.Lerp(localPosition, zero, (!(localPosition.y < num2)) ? 0.3f : 1f);
			}
		}
	}

	protected void Clipping(exClipping clipObj, Transform clipping)
	{
		foreach (Transform item in clipping)
		{
			exPlane component = item.GetComponent<exPlane>();
			if (component != null && component.name.IndexOf("Tutorial") != 0)
			{
				clipObj.AddPlane(component);
			}
			Clipping(clipObj, item);
		}
	}

	public void StartAutoScroll(Vector3 targetPos, float offset, Action callback)
	{
		if (m_ScrollObj != null && m_ScrollState != ScrollState.NONE)
		{
			m_IsAutoScrolling = true;
			if (m_ScrollState == ScrollState.HEIGHT)
			{
				iTween.MoveBy(m_ScrollObj, iTween.Hash("y", 0f - (targetPos.y - m_UICamera.transform.position.y - offset), "time", 1f, "easetype", "easeOutCubic", "oncomplete", "OnCompleteAutoScroll", "oncompletetarget", base.gameObject, "oncompleteparams", callback));
			}
			else if (m_ScrollState == ScrollState.WIDTH)
			{
				iTween.MoveTo(m_ScrollObj, iTween.Hash("x", 0f - (targetPos.x - m_UICamera.transform.position.x - offset), "time", 1f, "easetype", "easeOutCubic", "oncomplete", "OnCompleteAutoScroll", "oncompletetarget", base.gameObject, "oncompleteparams", callback));
			}
		}
	}

	public void OnCompleteAutoScroll(Action callback)
	{
		m_IsAutoScrolling = false;
	}

	protected void _LoadTexture()
	{
		Material[] usedMaterial = m_usedMaterial;
		foreach (Material material in usedMaterial)
		{
			TextureManager.Retain(material);
		}
	}

	protected void _UnloadTexture()
	{
		Material[] usedMaterial = m_usedMaterial;
		foreach (Material material in usedMaterial)
		{
			TextureManager.Release(material);
		}
	}

	public virtual void OnEscape()
	{
		if (dummyBackKeyButton != null)
		{
			ButtonReleased(dummyBackKeyButton.GetComponent<ButtonManager>());
		}
	}
}
