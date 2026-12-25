using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class TouchController : MonoBehaviour
{
	public enum TouchState
	{
		Ready = 0,
		Pinch = 1,
		Slide = 2
	}

	public class UseItems
	{
		public Transform Obj { get; set; }

		public ItemList Item { get; set; }
	}

	private const float OFFSET_OF_ZORDER_FOR_MOVING_HITOBJECT = -9f;

	private const float START_LIFTING_TIME_SEC = 0.1f;

	private const float START_LIFTUP_TIME_SEC = 0.4f;

	private const float SHOW_NAMEPLATE_TIME_SEC = 0.2f;

	private const int DIAMOND_ONE = 1;

	private const int DIAMOND_SIDE_ONE = 1;

	private const int DIAMOND_FOUR = 4;

	private const int DIAMOND_SIDE_FOUR = 2;

	private const int DIAMOND_NINE = 9;

	private const int DIAMOND_SIDE_NINE = 3;

	private const int DIAMOND_SIXTEEN = 16;

	private const int DIAMOND_SIDE_SIXTEEN = 4;

	private const float CAMERA_X_LIMIT = 80f;

	private const float CAMERA_Y_LIMIT = 68f;

	private const float CAMERA_X_OFFSET = 40f;

	private const float CAMERA_Y_OFFSET = 30f;

	public static TouchController sInstance;

	public MapController m_MapController;

	public GameController m_GameController;

	public Camera m_GameCamera;

	public Camera m_UICamera;

	public Camera m_TouchAssistCamera;

	private int m_MapRow;

	private int m_MapCol;

	private float m_SelectPointX;

	private float m_SelectPointY;

	private TouchState m_state;

	private ItemList m_HitObjectItem;

	private float m_PinchMax = 14f;

	private float m_PinchMin = 5f;

	private float m_CameraCenterPos;

	private float backDist;

	private float downSize;

	private float m_PinchSmooth = 30f;

	private float m_Distance;

	private Vector2 m_SlideTouchBeganPos;

	private Vector2 m_SlideTouchNowPos;

	private Vector2 m_SlideTouchOldNowPos;

	private Vector3 m_CameraTouchBeganPos;

	private Vector3 m_CameraTouchNowPos;

	private Vector3 m_SlideMouseBeganPos;

	private Vector3 m_SlideMouseNowPos;

	private Vector3 m_CameraMouseBeganPos;

	private Vector3 m_CameraMouseNowPos;

	private float m_NowCameraSize;

	private bool m_ScrollFlag;

	private bool m_ObjTouchFlag;

	private bool m_UITouchFlag;

	private bool m_PinchFlag;

	private bool m_SlideFlag;

	private bool m_OthersTouchFlag;

	private bool m_AlreadyFarmingFlag;

	private bool m_AlreadyAimalCareFlag;

	public GameObject m_GameObj;

	public GameObject m_GrowMeter;

	private float m_Reverb_X;

	private float m_Reverb_Y;

	public float m_ReverbRate;

	private int m_TouchMoveCount;

	private int m_TouchStayCount;

	private Vector3 m_PrevInputPosition;

	public static bool m_TouchableFlag;

	private bool m_ReverbPositiveFlag_X;

	private bool m_ReverbPositiveFlag_Y;

	private GameObject m_HitObj;

	private GameObject m_OldHitObj;

	private float m_Deltatime;

	private Vector3 m_MoveMouseBeganPos;

	private Vector3 m_MoveMouseNowPos;

	private Vector3 m_MoveTouchBeganPos;

	private Vector3 m_MoveTouchNowsPos;

	private Vector3 m_MoveTouachNowsPos;

	private GameObject m_MovingObjInfo;

	private bool m_MovingModeFlag;

	private bool m_MovingObjFlag;

	private bool m_MoveGameObjectBeganFlag;

	private GameObject m_HitUI;

	private GameObject m_OldHitUI;

	private bool m_MoveUIFlag;

	private Vector3 m_MoveUIMouseBeganPos;

	private Vector3 m_MoveUIMouseNowPos;

	private Vector3 m_MoveUITouchBeganPos;

	private Vector3 m_MoveUITouchNowPos;

	private Vector3 m_MoveUIBeganPos;

	private bool m_MoveUIObjectBeganFlag;

	public GameObject m_SpriteCharaBox;

	public GameObject m_SmoothMovesCharaBox;

	private bool m_CanPutFlag;

	private int m_ChoiceObjectMapId;

	private int m_HitObjOldId;

	private bool m_ObjButtonTouchFlag;

	public exAtlas m_MainAtlas;

	private bool m_PurchaseFlag;

	private bool m_RubyPurchaseFlag;

	private bool m_RubyPurchaseOKFlag;

	private bool m_RubyPurchaseTransmitting;

	private bool m_RepositFlag;

	private bool m_FacilityTouchFlag;

	private GameObject m_FacilityTouchObj;

	private bool m_FruitTouchFlag;

	public GameObject m_UseItemSprite;

	public bool m_IsMoved;

	public bool m_TouchingFlag;

	private float m_OldTransZ;

	public GameObject m_FieldCautionText;

	public GameObject m_UICautionText;

	public GameObject m_Ripple;

	public AssistArrow m_ObjectMoveAssist;

	private bool m_StartHarvest;

	private bool m_SelectOrderCat;

	private bool m_PushDisideButtonFlag;

	private bool m_CareAnimalFlag;

	private GameObject m_LastHitAnimal;

	private bool m_AreaFlag;

	private bool m_AreaTapMoveFlag;

	private GameObject m_AreaObject;

	private bool m_CutTreeFlag;

	public GameObject m_PurchaseParticle;

	public int id;

	private Vector3 beganDistancePos;

	private Vector3 moveDistancePos;

	private Vector3 moveOldDistancePos;

	private Vector3 moveCameraPos;

	private Vector3 beganCameraPos;

	private bool m_SeedsFlag;

	private bool m_IsFlowerBedSeed;

	private Vector3 CapsulePos1 = Vector3.zero;

	private Vector3 CapsulePos2;

	private int m_FieldSoundCount;

	public bool CanPut
	{
		get
		{
			return m_CanPutFlag;
		}
	}

	public GameObject HitObj
	{
		get
		{
			return m_HitObj;
		}
	}

	public bool Holds
	{
		get
		{
			return m_MoveUIFlag;
		}
	}

	public static void ResetStaticValues()
	{
		m_TouchableFlag = true;
	}

	private void Awake()
	{
		sInstance = this;
	}

	private void Start()
	{
		if (!GameController.IsStartBoot())
		{
			m_TouchableFlag = true;
		}
	}

	private void Update()
	{
		bool flag = FriendIslandController.In();
		bool isActive = FishingPoint.IsActive;
		if (!m_TouchableFlag)
		{
			return;
		}
		CheckMoveUIObj();
		if (!m_UITouchFlag && !m_MoveUIFlag)
		{
			if (isActive)
			{
				CheckMoveGameObjInFishing();
			}
			else if (flag)
			{
				CheckMoveGameObjInFriendIsland();
			}
			else
			{
				CheckMoveGameObj();
			}
		}
		CheckPinch();
		if (!m_PinchFlag)
		{
			PinchOverLimitCheck();
		}
		if (!m_ObjTouchFlag && !m_UITouchFlag && !m_PinchFlag && !m_MoveUIFlag)
		{
			CheckSlide();
			UpdateReverb();
		}
		if (!flag && m_MoveUIFlag)
		{
			CheckTouchObj();
		}
	}

	public static void SetPinchVal(float min, float max)
	{
		sInstance.m_PinchMin = min;
		sInstance.m_PinchMax = max;
	}

	public static void SetCameraCenterPos(float center)
	{
		sInstance.m_CameraCenterPos = center;
	}

	public void CheckPinch()
	{
		if (Input.touchCount != 2 && !Input.GetButton("Fire2"))
		{
			m_PinchFlag = false;
			return;
		}
		m_PinchFlag = true;
		TouchPhase touchPhase = TouchPhase.Canceled;
		Vector3 zero = Vector3.zero;
		Vector3 zero2 = Vector3.zero;
		if (Input.touchCount > 0)
		{
			if (Input.GetTouch(0).phase == TouchPhase.Began || Input.GetTouch(1).phase == TouchPhase.Began)
			{
				touchPhase = TouchPhase.Began;
			}
			else if (Input.GetTouch(0).phase == TouchPhase.Ended || Input.GetTouch(1).phase == TouchPhase.Ended)
			{
				touchPhase = TouchPhase.Ended;
			}
			else if (Input.GetTouch(0).phase == TouchPhase.Moved || Input.GetTouch(1).phase == TouchPhase.Moved)
			{
				touchPhase = TouchPhase.Moved;
			}
			zero = Input.GetTouch(0).position;
			zero2 = Input.GetTouch(1).position;
		}
		else
		{
			if (Input.GetMouseButtonDown(0))
			{
				touchPhase = TouchPhase.Began;
				m_PrevInputPosition = Input.mousePosition;
			}
			else if (m_PrevInputPosition != Input.mousePosition && Input.GetMouseButton(0))
			{
				touchPhase = TouchPhase.Moved;
			}
			else if (Input.GetMouseButtonUp(0) || Input.GetButtonUp("Fire2"))
			{
				touchPhase = TouchPhase.Ended;
			}
			zero = new Vector3((float)Screen.width / 2f, (float)Screen.height / 2f);
			zero2 = Input.mousePosition;
		}
		switch (touchPhase)
		{
		case TouchPhase.Began:
			m_state = TouchState.Pinch;
			backDist = Vector2.Distance(zero, zero2);
			if (backDist < 1f)
			{
				backDist = 1f;
			}
			beganDistancePos = m_TouchAssistCamera.ScreenToWorldPoint(new Vector3((zero.x + zero2.x) / 2f, (zero.y + zero2.y) / 2f, 0f));
			beganCameraPos = m_GameCamera.transform.position;
			if (m_UITouchFlag)
			{
				break;
			}
			UIController.AllPopUpClose();
			if (m_HitObj != null && !m_MovingModeFlag)
			{
				Transform transform = m_HitObj.transform.Find("Focus");
				if (transform != null)
				{
					transform.gameObject.SetActive(false);
					UIController.CloseShutter();
				}
			}
			break;
		case TouchPhase.Moved:
		{
			float num = Vector2.Distance(zero, zero2);
			if (num < 1f)
			{
				num = 1f;
			}
			float num2 = (backDist - num) / m_PinchSmooth;
			if (num2 != 0f)
			{
				float num3 = m_GameCamera.orthographicSize + num2;
				m_GameCamera.orthographicSize = Mathf.Lerp(m_GameCamera.orthographicSize, num3, 0.5f);
				m_TouchAssistCamera.orthographicSize = Mathf.Lerp(m_TouchAssistCamera.orthographicSize, num3, 0.5f);
				if (num3 >= m_PinchMax + 5f)
				{
					m_GameCamera.orthographicSize = m_PinchMax + 5f;
					m_TouchAssistCamera.orthographicSize = m_PinchMax + 5f;
				}
				else if (m_PinchMin - 1f >= num3)
				{
					m_GameCamera.orthographicSize = m_PinchMin - 1f;
					m_TouchAssistCamera.orthographicSize = m_PinchMin - 1.5f;
				}
				backDist = num;
				m_OldTransZ = num2;
			}
			moveDistancePos = m_TouchAssistCamera.ScreenToWorldPoint(new Vector3((zero.x + zero2.x) / 2f, (zero.y + zero2.y) / 2f, 0f));
			Vector3 vector = new Vector3(beganDistancePos.x - moveDistancePos.x, beganDistancePos.y - moveDistancePos.y, beganDistancePos.z - moveDistancePos.z);
			Vector3 vector2 = new Vector3(beganCameraPos.x + vector.x, beganCameraPos.y + vector.y, beganCameraPos.z);
			float num4 = vector2.x;
			float num5 = vector2.y;
			float num6 = 0f;
			float num7 = 0f;
			num6 = 80f - 1.6f * m_GameCamera.orthographicSize;
			num7 = 68f - 1.6f * m_GameCamera.orthographicSize;
			if (num4 > 0f && num5 < 0f)
			{
				num7 = num7 / (num6 + 40f) * num4 - num7;
				num6 = (num6 + 40f) / num7 * (num5 + num7);
				if (num4 > num6 + m_CameraCenterPos)
				{
					num4 = num6 + m_CameraCenterPos;
				}
				if (num5 < num7 / 2f)
				{
					num5 = num7 / 2f;
				}
				if (num5 >= 0f)
				{
					break;
				}
				vector2 = new Vector3(num4, num5, vector2.z);
				m_GameCamera.transform.position = Vector3.Lerp(m_GameCamera.transform.position, vector2, 0.5f);
			}
			else if (num4 < 0f && num5 > 0f)
			{
				num7 = (num7 + 30f) * num4 / num6 + (num7 + 30f);
				num6 = ((!(1f - (num5 + 30f) / (num7 + 30f) <= 0f)) ? (num4 / (1f - (num5 + 30f) / (num7 + 30f))) : (0f - (80f - 1.6f * m_GameCamera.orthographicSize)));
				if (num4 < num6 + m_CameraCenterPos)
				{
					num4 = num6 + m_CameraCenterPos;
				}
				if (num5 > (num7 + 30f) / 2f)
				{
					num5 = (num7 + 30f) / 2f;
				}
				if (num5 <= 0f)
				{
					break;
				}
				vector2 = new Vector3(num4, num5, vector2.z);
				m_GameCamera.transform.position = Vector3.Lerp(m_GameCamera.transform.position, vector2, 0.5f);
			}
			else if (num4 > 0f && num5 > 0f)
			{
				num4 = Mathf.Clamp(num4, 0f - num6 + 40f + m_CameraCenterPos, num6 + 40f + m_CameraCenterPos);
				if (num5 > 30f)
				{
					num5 = Mathf.Clamp(num5, (0f - num7) / 2f + 30f, num7 / 2f + 30f);
				}
				vector2 = new Vector3(num4, num5, vector2.z);
				m_GameCamera.transform.position = Vector3.Lerp(m_GameCamera.transform.position, vector2, 0.5f);
			}
			else
			{
				if (num4 > num6 + m_CameraCenterPos)
				{
					num4 = num6 + m_CameraCenterPos;
				}
				else if (num4 < 0f - num6 + m_CameraCenterPos)
				{
					num4 = 0f - num6 + m_CameraCenterPos;
				}
				if (num5 > num7 / 2f)
				{
					num5 = num7 / 2f;
				}
				else if (num5 < (0f - num7) / 2f)
				{
					num5 = (0f - num7) / 2f;
				}
				vector2 = new Vector3(num4, num5, vector2.z);
				m_GameCamera.transform.position = Vector3.Lerp(m_GameCamera.transform.position, vector2, 0.5f);
			}
			if (m_MovingObjInfo != null)
			{
				UIController.MoveObjectMoveAssistButtons(m_MovingObjInfo.transform.position);
			}
			break;
		}
		case TouchPhase.Ended:
			m_state = TouchState.Ready;
			m_PinchFlag = false;
			m_Reverb_X = 0f;
			m_Reverb_Y = 0f;
			break;
		case TouchPhase.Stationary:
			break;
		}
	}

	private void PinchOverLimitCheck()
	{
		if (!GameCamera.IsPlayingShopExpEffect())
		{
			if (m_GameCamera.orthographicSize < m_PinchMin)
			{
				m_GameCamera.orthographicSize = Mathf.Lerp(m_GameCamera.orthographicSize, m_PinchMin, 0.2f);
				m_TouchAssistCamera.orthographicSize = Mathf.Lerp(m_TouchAssistCamera.orthographicSize, m_PinchMin, 0.2f);
			}
			else if (m_GameCamera.orthographicSize > m_PinchMax)
			{
				m_GameCamera.orthographicSize = Mathf.Lerp(m_GameCamera.orthographicSize, m_PinchMax, 0.2f);
				m_TouchAssistCamera.orthographicSize = Mathf.Lerp(m_TouchAssistCamera.orthographicSize, m_PinchMax, 0.2f);
			}
		}
	}

	public void CheckSlide()
	{
		if (Input.touchCount > 1)
		{
			return;
		}
		Vector3 vector = Vector3.zero;
		Vector3 zero = Vector3.zero;
		TouchPhase touchPhase = TouchPhase.Canceled;
		if (Input.touchCount > 0)
		{
			touchPhase = ((m_state == TouchState.Slide) ? Input.GetTouch(0).phase : TouchPhase.Began);
			vector = Input.GetTouch(0).position;
			if (Input.touchCount == 2)
			{
				zero = Input.GetTouch(1).position;
			}
		}
		else if (Input.GetMouseButtonDown(0) || m_state != TouchState.Slide)
		{
			touchPhase = TouchPhase.Began;
		}
		else if (Input.GetMouseButton(0))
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
			if (Input.touchCount > 0)
			{
				m_PrevInputPosition = vector;
			}
			else
			{
				m_PrevInputPosition = Input.mousePosition;
			}
			m_SlideTouchBeganPos = m_TouchAssistCamera.ScreenToWorldPoint(m_PrevInputPosition);
			m_CameraTouchBeganPos = m_GameCamera.transform.position;
			if (!m_UITouchFlag)
			{
				UIController.AllPopUpClose();
				if (m_HitObj != null)
				{
					Transform transform = m_HitObj.transform.Find("Focus");
					if (transform != null && !m_MovingModeFlag)
					{
						transform.gameObject.SetActive(false);
					}
				}
			}
			m_OthersTouchFlag = true;
			m_TouchMoveCount = 0;
			m_TouchStayCount = 0;
			m_Reverb_X = 0f;
			m_Reverb_Y = 0f;
			m_state = TouchState.Slide;
			break;
		case TouchPhase.Moved:
		{
			m_SlideTouchNowPos = m_TouchAssistCamera.ScreenToWorldPoint(vector);
			Vector2 vector2 = m_SlideTouchBeganPos - m_SlideTouchNowPos;
			float num = vector2.x + m_CameraTouchBeganPos.x;
			float num2 = vector2.y + m_CameraTouchBeganPos.y;
			float num3 = 0f;
			float num4 = 0f;
			num3 = 80f - 1.6f * m_GameCamera.orthographicSize;
			num4 = 68f - 1.6f * m_GameCamera.orthographicSize;
			if (num2 < 0f && 0f < num)
			{
				num4 = num4 / (num3 + 40f) * num - num4;
				num3 = (num3 + 40f) / num4 * (num2 + num4);
				if (num > num3 + m_CameraCenterPos)
				{
					num = num3 + m_CameraCenterPos;
				}
				if (num2 < num4 / 2f)
				{
					num2 = num4 / 2f;
				}
				if (num2 >= 0f)
				{
					break;
				}
				m_GameCamera.transform.position = new Vector3(num, num2, m_CameraTouchBeganPos.z);
			}
			else if (num < 0f && num2 > 0f)
			{
				num4 = (num4 + 30f) * num / num3 + (num4 + 30f);
				num3 = ((!(1f - (num2 + 30f) / (num4 + 30f) <= 0f)) ? (num / (1f - (num2 + 30f) / (num4 + 30f))) : (0f - (80f - 1.6f * m_GameCamera.orthographicSize)));
				if (num < num3 + m_CameraCenterPos)
				{
					num = num3 + m_CameraCenterPos;
				}
				if (num2 > (num4 + 30f) / 2f)
				{
					num2 = (num4 + 30f) / 2f;
				}
				if (num2 <= 0f)
				{
					break;
				}
				m_GameCamera.transform.position = new Vector3(num, num2, m_CameraTouchBeganPos.z);
			}
			else if (num > 0f && num2 > 0f)
			{
				num = Mathf.Clamp(num, 0f - num3 + 40f + m_CameraCenterPos, num3 + 40f + m_CameraCenterPos);
				if (num2 > 30f)
				{
					num2 = Mathf.Clamp(num2, (0f - num4) / 2f + 30f, num4 / 2f + 30f);
				}
				m_GameCamera.transform.position = new Vector3(num, num2, m_CameraTouchBeganPos.z);
			}
			else
			{
				num = Mathf.Clamp(num, 0f - num3 + m_CameraCenterPos, num3 + m_CameraCenterPos);
				num2 = Mathf.Clamp(num2, (0f - num4) / 2f, num4 / 2f);
				m_GameCamera.transform.position = new Vector3(num, num2, m_CameraTouchBeganPos.z);
			}
			if (m_MovingObjInfo != null)
			{
				UIController.MoveObjectMoveAssistButtons(m_MovingObjInfo.transform.position);
			}
			m_TouchMoveCount++;
			if (Vector2.Distance(m_SlideTouchOldNowPos, m_SlideTouchNowPos) < 0.3f)
			{
				m_TouchMoveCount += 1000;
				m_TouchStayCount++;
			}
			if (Vector2.Distance(m_SlideTouchOldNowPos, m_SlideTouchNowPos) > 1f)
			{
				m_OthersTouchFlag = false;
				if (m_TouchMoveCount > 1000)
				{
					m_TouchMoveCount = m_TouchStayCount;
				}
			}
			m_SlideTouchOldNowPos = m_SlideTouchNowPos;
			break;
		}
		case TouchPhase.Ended:
			if (m_TouchMoveCount != 0)
			{
				m_Reverb_X = (m_SlideTouchBeganPos.x - m_SlideTouchNowPos.x) / (float)m_TouchMoveCount;
				m_Reverb_Y = (m_SlideTouchBeganPos.y - m_SlideTouchNowPos.y) / (float)m_TouchMoveCount;
			}
			if (m_SlideTouchBeganPos.x - m_SlideTouchNowPos.x > 0f)
			{
				m_ReverbPositiveFlag_X = true;
			}
			else
			{
				m_ReverbPositiveFlag_X = false;
			}
			if (m_SlideTouchBeganPos.y - m_SlideTouchNowPos.y > 0f)
			{
				m_ReverbPositiveFlag_Y = true;
			}
			else
			{
				m_ReverbPositiveFlag_Y = false;
			}
			if (m_OthersTouchFlag)
			{
				m_Reverb_X = 0f;
				m_Reverb_Y = 0f;
			}
			break;
		}
	}

	public void UpdateReverb()
	{
		float num = 0f;
		float num2 = 0f;
		float num3 = 0f;
		float num4 = 0f;
		num = m_GameCamera.transform.localPosition.x + m_Reverb_X;
		num2 = m_GameCamera.transform.localPosition.y + m_Reverb_Y;
		num3 = 80f - 1.6f * m_GameCamera.orthographicSize;
		num4 = 68f - 1.6f * m_GameCamera.orthographicSize;
		if (num2 < 0f && 0f < num)
		{
			num4 = num4 / (num3 + 40f) * num - num4;
			num3 = (num3 + 40f) / num4 * (num2 + num4);
			if (num > num3 + m_CameraCenterPos)
			{
				num = num3 + m_CameraCenterPos;
			}
			if (num2 < num4 / 2f)
			{
				num2 = num4 / 2f;
			}
			if (num2 >= 0f)
			{
				return;
			}
			m_GameCamera.transform.position = new Vector3(num, num2, m_CameraTouchBeganPos.z);
		}
		else if (num < 0f && num2 > 0f)
		{
			num4 = (num4 + 30f) / num3 * num + (num4 + 30f);
			num3 = ((!(1f - (num2 + 30f) / (num4 + 30f) <= 0f)) ? (num / (1f - (num2 + 30f) / (num4 + 30f))) : (0f - (80f - 1.6f * m_GameCamera.orthographicSize)));
			if (num < num3 + m_CameraCenterPos)
			{
				num = num3 + m_CameraCenterPos;
			}
			if (num2 > (num4 + 30f) / 2f)
			{
				num2 = (num4 + 30f) / 2f;
			}
			if (num2 <= 0f)
			{
				return;
			}
			m_GameCamera.transform.position = new Vector3(num, num2, m_CameraTouchBeganPos.z);
		}
		else if (num > 0f && num2 > 0f)
		{
			num = Mathf.Clamp(num, 0f - num3 + 40f + m_CameraCenterPos, num3 + 40f + m_CameraCenterPos);
			if (num2 > 30f)
			{
				num2 = Mathf.Clamp(num2, (0f - num4) / 2f + 30f, num4 / 2f + 30f);
			}
			m_GameCamera.transform.position = new Vector3(num, num2, m_CameraTouchBeganPos.z);
		}
		else
		{
			num = Mathf.Clamp(num, 0f - num3 + m_CameraCenterPos, num3 + m_CameraCenterPos);
			num2 = Mathf.Clamp(num2, (0f - num4) / 2f, num4 / 2f);
			m_GameCamera.transform.position = new Vector3(num, num2, m_CameraTouchBeganPos.z);
		}
		if (m_MovingObjInfo != null)
		{
			UIController.MoveObjectMoveAssistButtons(m_MovingObjInfo.transform.position);
		}
		m_Reverb_X *= m_ReverbRate;
		m_Reverb_Y *= m_ReverbRate;
	}

	public void CheckMoveGameObj()
	{
		Vector3 vector = Vector3.zero;
		TouchPhase touchPhase = TouchPhase.Canceled;
		if (Input.touchCount > 0)
		{
			vector = Input.GetTouch(0).position;
			touchPhase = Input.GetTouch(0).phase;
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
			vector = Input.mousePosition;
		}
		switch (touchPhase)
		{
		case TouchPhase.Began:
		{
			if (Input.touchCount > 0)
			{
				m_PrevInputPosition = vector;
				m_MoveGameObjectBeganFlag = true;
			}
			m_SlideTouchBeganPos = m_TouchAssistCamera.ScreenToWorldPoint(m_PrevInputPosition);
			m_CameraTouchBeganPos = m_GameCamera.transform.position;
			m_TouchMoveCount = 0;
			m_Reverb_X = 0f;
			m_Reverb_Y = 0f;
			m_ObjTouchFlag = false;
			m_AreaTapMoveFlag = false;
			m_OthersTouchFlag = true;
			m_StartHarvest = false;
			m_SelectOrderCat = false;
			m_Deltatime = 0f;
			ObjectManager objectManager2 = null;
			bool flag2 = false;
			List<GameObject> list = new List<GameObject>();
			Ray ray2 = m_GameCamera.ScreenPointToRay(m_PrevInputPosition);
			RaycastHit hitInfo;
			if (!m_MovingModeFlag)
			{
				RaycastHit[] array2 = Physics.RaycastAll(ray2);
				for (int k = 0; k < array2.Length; k++)
				{
					RaycastHit raycastHit2 = array2[k];
					ObjectManager component34 = raycastHit2.transform.GetComponent<ObjectManager>();
					Character component35 = raycastHit2.transform.GetComponent<Character>();
					if (k == 0 && component35 != null && raycastHit2.transform.tag == "Chara" && AccessoryUtil.IsNamePlateEnableState(component35.State))
					{
						TouchPhaseBeginCharacter(component35, raycastHit2);
						component35.TapReaction();
						break;
					}
					if (raycastHit2.transform.tag == "GameObject" || raycastHit2.transform.tag == "OrderChara" || raycastHit2.transform.tag == "NonColorChangGameObject")
					{
						if (((TextureAlphaCheck(raycastHit2) && !flag2) || component34 == null) && UnImportantBoxColliderCheck(raycastHit2, array2))
						{
							list.Add(raycastHit2.transform.gameObject);
						}
					}
					else if (component35 != null && raycastHit2.transform.tag == "Chara")
					{
						component35.TapReaction();
					}
					else
					{
						if (raycastHit2.transform.tag == "FieldAnimal")
						{
							MoleAnimationManager component36 = raycastHit2.transform.GetComponent<MoleAnimationManager>();
							if (component36 != null)
							{
								component36.TouchAnimal();
							}
							else
							{
								CrabAnimationManager component37 = raycastHit2.transform.GetComponent<CrabAnimationManager>();
								if (component37 != null)
								{
									component37.TouchAnimal();
								}
								else
								{
									ButterflyAnimationManager component38 = raycastHit2.transform.GetComponent<ButterflyAnimationManager>();
									if (component38 != null)
									{
										component38.TouchAnimal();
									}
									else
									{
										FunassyiMoleAnimationManager component39 = raycastHit2.transform.GetComponent<FunassyiMoleAnimationManager>();
										if (component39 != null)
										{
											component39.TouchAnimal();
										}
									}
								}
							}
							m_HitObj = null;
							return;
						}
						if (raycastHit2.transform.tag == "AreaCollider" || raycastHit2.transform.tag == "AreaObstacleCollider")
						{
							m_AreaObject = raycastHit2.transform.gameObject;
							m_AreaFlag = true;
							if (raycastHit2.transform.tag == "AreaObstacleCollider")
							{
								m_AreaObject = null;
								m_AreaFlag = false;
							}
						}
					}
					if (raycastHit2.transform.name == "NetworkItem" || raycastHit2.transform.name == "LocalItem")
					{
						RockManager component40 = raycastHit2.transform.parent.GetComponent<RockManager>();
						if (component40 != null && Singleton<DialogManager>.I.ForefrontPanel == null)
						{
							component40.GetRockStarItem();
						}
					}
					DecoMultiTouch component41 = raycastHit2.transform.GetComponent<DecoMultiTouch>();
					if (component41 != null)
					{
						component41.SetTouchPosition(raycastHit2.point);
					}
					ButtonOnGame component42 = raycastHit2.transform.GetComponent<ButtonOnGame>();
					if (component42 != null && component42.touchType == ButtonOnGame.TouchType.Begin)
					{
						component42.Touch(vector);
					}
				}
				// Fallback when the legacy renderer has replaced the collider mesh.
                if (list.Count == 0)
                {
                    foreach (ObjectManager obj in ObjectManager.m_AllObject)
                    {
                        if (!obj || obj.m_ObjectType != (int)ItemList.FIELD || !obj.gameObject.activeInHierarchy || !obj.GetComponent<FieldManager>()) continue;
                        Vector3 pt = obj.transform.InverseTransformPoint(ray2.GetPoint((obj.transform.position.z-ray2.origin.z)/ray2.direction.z));
                        if (Mathf.Abs(pt.x)*0.5f + Mathf.Abs(pt.y-1f) <= 1.01f)
                        { list.Add(obj.gameObject); break; }
                    }
                }
                bool flag3 = false;
                list.Reverse();
				foreach (GameObject item in list)
				{
					if (item == null)
					{
						continue;
					}
					foreach (GameObject item2 in list)
					{
						if (list.Count > 1 && item2.name == "CATHOUSE")
						{
							flag3 = true;
						}
					}
					if (list.Count > 1 && item.name == "CATHOUSE")
					{
						continue;
					}
					DecoPartTile component43 = item.GetComponent<DecoPartTile>();
					if (component43 != null && !flag3 && list.Count > 1)
					{
						continue;
					}
					flag2 = true;
					if (m_OldHitObj != m_HitObj)
					{
						m_OldHitObj = m_HitObj;
					}
					if (m_HitObj != item.transform.gameObject)
					{
						m_HitObj = item.transform.gameObject;
					}
					if (m_OldHitObj != null)
					{
						Transform transform7 = m_OldHitObj.transform.Find("Focus");
						if (transform7 != null && !m_MovingModeFlag)
						{
							transform7.gameObject.SetActive(false);
						}
					}
					if (m_MovingObjInfo != null && m_HitObj == m_MovingObjInfo)
					{
						m_MovingObjFlag = true;
					}
					m_ObjTouchFlag = true;
					m_ObjButtonTouchFlag = true;
				}
			}
			else if (Physics.Raycast(ray2, out hitInfo))
			{
				ObjectManager component44 = hitInfo.transform.GetComponent<ObjectManager>();
				if ((hitInfo.transform.tag == "GameObject" || hitInfo.transform.tag == "OrderChara" || hitInfo.transform.tag == "NonColorChangGameObject") && (TextureAlphaCheck(hitInfo) || component44 == null) && m_MovingObjInfo != null && hitInfo.transform.gameObject == m_MovingObjInfo)
				{
					m_MovingObjFlag = true;
					m_ObjTouchFlag = true;
				}
			}
			UIController.AllPopUpClose();
			if (m_HitObj != null && !m_MovingModeFlag && m_ObjTouchFlag)
			{
				ObjectManager component45 = m_HitObj.GetComponent<ObjectManager>();
				if (component45 != null)
				{
					FieldManager component46 = m_HitObj.GetComponent<FieldManager>();
					FlowerBedManager component47 = m_HitObj.GetComponent<FlowerBedManager>();
					TreeManager component48 = m_HitObj.GetComponent<TreeManager>();
					if (component46 != null)
					{
						if (component46.m_State == FieldManager.FieldState.FINISH)
						{
							m_StartHarvest = true;
							component46.CheckType("HARVEST");
							EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.PatchTap);
						}
					}
					else if (component48 != null)
					{
						if (component48.m_State == TreeManager.TreeState.FINISH)
						{
							exSprite[] fruits = component48.m_Fruits;
							foreach (exSprite exSprite2 in fruits)
							{
								if (exSprite2.gameObject.activeSelf)
								{
									FruitManager component49 = exSprite2.GetComponent<FruitManager>();
									if (component49 != null)
									{
										component49.FruitCut();
										component48.CheckFruit();
										break;
									}
								}
							}
						}
					}
					else if (component47 != null)
					{
						if (component47.m_GrowState == FlowerBedManager.GrowState.FINISH)
						{
							m_StartHarvest = true;
							component47.HarvestFlower();
							EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.PatchTap);
						}
					}
					else if (m_HitObj.name == "APIARY")
					{
						AnimalManager component50 = m_HitObj.transform.Find("GameObject/BEE").GetComponent<AnimalManager>();
						if (component50 != null && component50.m_State == AnimalManager.AnimalState.FINISH)
						{
							component50.CheckType("HARVEST");
						}
					}
					component45.TapDark();
				}
				FruitManager component51 = m_HitObj.GetComponent<FruitManager>();
				BalloonAnimationManager component52 = m_HitObj.GetComponent<BalloonAnimationManager>();
				if (component51 != null)
				{
					TreeManager component53 = component51.transform.parent.GetComponent<TreeManager>();
					if (component53 != null && component53.m_State == TreeManager.TreeState.FINISH)
					{
						m_StartHarvest = true;
						component51.FruitCut();
						component53.CheckFruit();
					}
				}
				else if (component52 != null)
				{
					component52.TouchBalloon(true);
					break;
				}
			}
			if (m_HitObj != null && GameController.IsExistItem(m_HitObj.transform.name))
			{
				m_HitObjectItem = (ItemList)(int)Enum.Parse(typeof(ItemList), m_HitObj.transform.name);
			}
			break;
		}
		case TouchPhase.Stationary:
		{
			if (m_MovingModeFlag || !m_ObjTouchFlag)
			{
				break;
			}
			Ray ray3 = m_GameCamera.ScreenPointToRay(m_PrevInputPosition);
			RaycastHit[] array3 = Physics.RaycastAll(ray3);
			for (int m = 0; m < array3.Length; m++)
			{
				RaycastHit raycastHit3 = array3[m];
				if (!(m_HitObj == raycastHit3.transform.gameObject))
				{
					continue;
				}
				ObjectManager component54 = m_HitObj.GetComponent<ObjectManager>();
				if ((raycastHit3.transform.tag == "GameObject" || raycastHit3.transform.tag == "NonColorChangGameObject") && component54 != null && component54.m_MoveObjectFlag && !m_StartHarvest && !m_SelectOrderCat)
				{
					m_Deltatime += Time.deltaTime;
					if (!PlayerController.IsMoveModeActived())
					{
						m_Deltatime = 0f;
					}
					if (0.4f < m_Deltatime)
					{
						m_MovingObjInfo = m_HitObj;
						m_MovingModeFlag = true;
						m_MovingObjFlag = true;
						m_OthersTouchFlag = false;
						UIController.AllPopUpClose();
						ColliderChange(component54, true);
						if (m_HitObj != null)
						{
							component54.IsLifted();
							component54.m_IsBlink = true;
							Transform transform8 = m_HitObj.transform.Find("Focus");
							if (transform8 != null)
							{
								transform8.gameObject.SetActive(false);
							}
							MapController.SetObjectType(component54.m_MapId, m_HitObj.GetComponent<ObjectManager>().EdgeLength(), -1, component54, string.Empty);
							m_CanPutFlag = true;
							int diamondSide2 = GameController.GetDiamondSide(m_HitObjectItem);
							OpenObjectMoveAssist(m_MovingObjInfo.transform.position, diamondSide2, m_MovingObjInfo, m_PurchaseFlag);
							component54.m_OldMapId = component54.m_MapId;
							ObjectManager.m_MovingObject = component54;
						}
					}
					else if (0.1f < m_Deltatime && component54.m_MoveObjectFlag)
					{
						component54.m_StartLifting = true;
					}
				}
				if (!(raycastHit3.transform.tag == "Chara") || m_StartHarvest || m_SelectOrderCat)
				{
					continue;
				}
				m_Deltatime += Time.deltaTime;
				if (!PlayerController.IsMoveModeActived())
				{
					m_Deltatime = 0f;
				}
				if (0.2f < m_Deltatime && !UIController.sInstance.NamePlate.gameObject.activeSelf)
				{
					Character component55 = raycastHit3.transform.GetComponent<Character>();
					if (component55 != null && AccessoryUtil.IsNamePlateEnableState(component55.State))
					{
						ShowCharacterNamePlate(component55, m_HitObj, m_GameCamera, m_UICamera);
					}
				}
			}
			break;
		}
		case TouchPhase.Moved:
		{
			m_SlideTouchNowPos = m_TouchAssistCamera.ScreenToWorldPoint(vector);
			if (!m_MovingModeFlag)
			{
				Ray ray = m_GameCamera.ScreenPointToRay(vector);
				RaycastHit[] array = Physics.RaycastAll(ray);
				for (int j = 0; j < array.Length; j++)
				{
					RaycastHit raycastHit = array[j];
					if (m_HitObj == raycastHit.transform.gameObject)
					{
						ObjectManager objectManager = null;
						if (m_HitObj != null)
						{
							objectManager = m_HitObj.GetComponent<ObjectManager>();
						}
						if ((!(raycastHit.transform.tag == "GameObject") && !(raycastHit.transform.tag == "NonColorChangGameObject")) || !(objectManager != null) || !objectManager.m_MoveObjectFlag || m_StartHarvest || m_SelectOrderCat)
						{
							continue;
						}
						m_Deltatime += Time.deltaTime;
						if (!PlayerController.IsMoveModeActived())
						{
							m_Deltatime = 0f;
						}
						if (!(m_Deltatime > 0.4f))
						{
							continue;
						}
						m_MovingObjInfo = m_HitObj;
						m_MovingModeFlag = true;
						m_MovingObjFlag = true;
						m_OthersTouchFlag = false;
						UIController.AllPopUpClose();
						ColliderChange(objectManager, true);
						if (m_HitObj != null)
						{
							objectManager.IsLifted();
							objectManager.m_IsBlink = true;
							Transform transform6 = m_HitObj.transform.Find("Focus");
							if (transform6 != null)
							{
								transform6.gameObject.SetActive(false);
							}
							MapController.SetObjectType(objectManager.m_MapId, m_HitObj.GetComponent<ObjectManager>().EdgeLength(), -1, objectManager, string.Empty);
							m_CanPutFlag = true;
							int diamondSide = GameController.GetDiamondSide(m_HitObjectItem);
							OpenObjectMoveAssist(m_MovingObjInfo.transform.position, diamondSide, m_MovingObjInfo, m_PurchaseFlag);
							objectManager.m_OldMapId = objectManager.m_MapId;
							ObjectManager.m_MovingObject = objectManager;
						}
					}
					else
					{
						if (!m_StartHarvest)
						{
							continue;
						}
						FieldManager component28 = raycastHit.transform.GetComponent<FieldManager>();
						FlowerBedManager component29 = raycastHit.transform.GetComponent<FlowerBedManager>();
						FruitManager component30 = raycastHit.transform.GetComponent<FruitManager>();
						if (component28 != null)
						{
							if (component28.m_State == FieldManager.FieldState.FINISH)
							{
								component28.CheckType("HARVEST");
								EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.PatchTap);
							}
						}
						else if (component30 != null)
						{
							TreeManager component31 = component30.transform.parent.GetComponent<TreeManager>();
							if (component31 != null && component31.m_State == TreeManager.TreeState.FINISH)
							{
								m_StartHarvest = true;
								component30.FruitCut();
								component31.CheckFruit();
							}
						}
						else if (component29 != null && component29.m_GrowState == FlowerBedManager.GrowState.FINISH)
						{
							component29.HarvestFlower();
							EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.PatchTap);
						}
					}
				}
			}
			if (Vector2.Distance(m_SlideTouchBeganPos, m_SlideTouchNowPos) > 0.3f && !m_StartHarvest && !m_SelectOrderCat)
			{
				if (!m_MovingModeFlag)
				{
					if (m_HitObj != null && m_ObjTouchFlag)
					{
						ObjectManager component32 = m_HitObj.GetComponent<ObjectManager>();
						if (component32 != null)
						{
							component32.m_StartLifting = false;
							component32.TapWhite();
							component32.SetDefaultScale();
						}
					}
					m_ObjTouchFlag = false;
					m_AreaTapMoveFlag = true;
					m_Deltatime = 0f;
				}
				else
				{
					m_OthersTouchFlag = false;
				}
			}
			if (!m_MovingModeFlag || !m_MovingObjFlag || m_StartHarvest || m_SelectOrderCat)
			{
				break;
			}
			Vector3 vector12 = CheckNearPoint(m_GameCamera.ScreenToWorldPoint(vector));
			ObjectManager component33 = m_HitObj.GetComponent<ObjectManager>();
			if (component33 != null)
			{
				int sideDiamond = m_HitObj.GetComponent<ObjectManager>().m_SideDiamond;
				m_HitObj.transform.position = new Vector3(vector12.x, vector12.y - 1f, vector12.y + m_GameObj.transform.position.z + -9f);
				MoveObjectMoveAssist(m_HitObj.transform.position);
				component33.m_MapId = id;
				if (!MapController.IsSpaced(id, (int)Mathf.Sqrt(sideDiamond), component33))
				{
					component33.TapRed();
					component33.m_BlinkColorFlag = true;
					m_CanPutFlag = false;
				}
				else
				{
					component33.TapWhite();
					component33.m_BlinkColorFlag = false;
					m_CanPutFlag = true;
				}
			}
			break;
		}
		default:
			if (!m_MoveGameObjectBeganFlag)
			{
				break;
			}
			goto case TouchPhase.Ended;
		case TouchPhase.Ended:
		{
			m_MoveGameObjectBeganFlag = false;
			bool flag = true;
			if (m_ObjTouchFlag && !m_MovingModeFlag && m_HitObj != null)
			{
				Vector3 position = m_GameCamera.WorldToScreenPoint(m_HitObj.transform.position);
				Vector3 vector2 = m_UICamera.ScreenToWorldPoint(position);
				Vector3 position2 = new Vector3(vector2.x, vector2.y + -50f * (10f / m_GameCamera.orthographicSize), -50f);
				Vector3 position3 = new Vector3(vector2.x, vector2.y + 50f * (20f / m_GameCamera.orthographicSize), -50f);
				Vector3 position4 = new Vector3(vector2.x, vector2.y + (-7f * m_GameCamera.orthographicSize + 215f) / 2f, -50f);
				bool activeSelf = UIController.sInstance.NamePlate.gameObject.activeSelf;
				UIController.AllPopUpClose();
				if (!m_StartHarvest)
				{
					GameController.SetCameraPositionDiff(m_HitObj.transform.position, m_HitObj.transform);
				}
				if (m_HitObj.transform.tag == "Chara")
				{
					Character component = m_HitObj.transform.GetComponent<Character>();
					if (component != null && AccessoryUtil.IsNamePlateEnableState(component.State) && activeSelf)
					{
						UIController.sInstance.NamePlateActiveOn(component, position2);
					}
				}
				FieldManager component2 = m_HitObj.GetComponent<FieldManager>();
				if (component2 != null && !m_StartHarvest)
				{
					if (component2.m_State == FieldManager.FieldState.NONE)
					{
						Vector3 position5 = m_GameCamera.WorldToScreenPoint(new Vector3(m_HitObj.transform.position.x, m_HitObj.transform.position.y + 1f, m_HitObj.transform.position.z) + GameController.m_DiffCameraPosition);
						UIController.HarvestPopUpOpen(position5);
					}
					else
					{
						UIController.GrowMeterActiveOn(component2, position3);
					}
					EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.PatchTap);
					TutorialController.OnTapField(component2);
				}
				if (m_HitObj != null && !m_StartHarvest && !m_SelectOrderCat)
				{
					Transform transform = m_HitObj.transform.Find("Focus");
					if (transform != null)
					{
						transform.gameObject.SetActive(true);
						if (m_OldHitObj != null && m_HitObj != m_OldHitObj)
						{
							Transform transform2 = m_OldHitObj.transform.Find("Focus");
							if (transform2 != null)
							{
								transform2.gameObject.SetActive(false);
							}
						}
					}
				}
				FlowerBedManager component3 = m_HitObj.GetComponent<FlowerBedManager>();
				if (component3 != null && !m_StartHarvest)
				{
					if (component3.m_GrowState == FlowerBedManager.GrowState.NONE)
					{
						Vector3 position6 = m_GameCamera.WorldToScreenPoint(new Vector3(m_HitObj.transform.position.x, m_HitObj.transform.position.y + 1f, m_HitObj.transform.position.z) + GameController.m_DiffCameraPosition);
						UIController.FlowerBedPopUpOpen(position6);
					}
					else
					{
						UIController.GrowMeterActiveOn(component3, position3);
					}
					EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.PatchTap);
				}
				ExplorerManager component4 = m_HitObj.GetComponent<ExplorerManager>();
				if (component4 != null)
				{
					if (component4.m_ExplorerState == ExplorerManager.ExplorerState.NONE && !component4.IsWorkingCat)
					{
						Vector3 position7 = m_GameCamera.WorldToScreenPoint(new Vector3(m_HitObj.transform.position.x, m_HitObj.transform.position.y + 1f, m_HitObj.transform.position.z) + GameController.m_DiffCameraPosition);
						UIController.ExplorerPopUpOpen(position7);
					}
					else if (component4.m_ExplorerState == ExplorerManager.ExplorerState.FINISH)
					{
						component4.OnTap();
					}
					else if (component4.m_ExplorerState == ExplorerManager.ExplorerState.EXPLORING)
					{
						UIController.GrowMeterActiveOn(component4, position3);
					}
					EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.PatchTap);
				}
				FisheryManager componentInParent = m_HitObj.GetComponentInParent<FisheryManager>();
				if (componentInParent != null)
				{
					if (!FisheryManager.IsUsingBoatRepairing())
					{
						if (componentInParent.m_FisheryState == FisheryManager.FisheryState.NONE && !componentInParent.IsWorkingCat)
						{
							Vector3 vector3 = m_GameCamera.WorldToScreenPoint(new Vector3(m_HitObj.transform.position.x, m_HitObj.transform.position.y + 1f, m_HitObj.transform.position.z) + GameController.m_DiffCameraPosition);
							UIController.FisheryPopUpOpen();
						}
						else if (componentInParent.m_FisheryState == FisheryManager.FisheryState.FINISH)
						{
							componentInParent.OnTap();
						}
						else if (componentInParent.IsDisplayTime())
						{
							UIController.GrowMeterActiveOn(componentInParent, position3);
						}
					}
					else
					{
						UIController.GrowMeterActiveOn(componentInParent, position3);
					}
					if (m_HitObj.name == "BuoyParent")
					{
						EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.Buoy);
					}
					else
					{
						EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.PatchTap);
					}
				}
				FacilityCharaManager component5 = m_HitObj.GetComponent<FacilityCharaManager>();
				if (component5 != null && component5.GetParentFacility() != null)
				{
					component5.GetParentFacility().OnTap();
					EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.CommonTap);
				}
				ProcessingFacilityManager component6 = m_HitObj.GetComponent<ProcessingFacilityManager>();
				if (component6 != null)
				{
					if (component6.IsBuilding)
					{
						UIController.GrowMeterActiveOn(component6, position4);
					}
					else
					{
						component6.OnTap();
						if (component6.name == "SCOOPFACTORY" && !TutorialController.IsTutorialEnd("LetsExplorer"))
						{
							Tutorial_LetsExplorer.OnTapScoopFactory();
							if (Tutorial_LetsExplorer.IsExistExplorerTool())
							{
								Tutorial_LetsExplorer.OnTutorialSkip();
							}
						}
					}
					EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.CommonTap);
				}
				AmuseBuildingManager component7 = m_HitObj.GetComponent<AmuseBuildingManager>();
				if (component7 != null)
				{
					if (component7.IsBuilding)
					{
						UIController.GrowMeterActiveOn(component7, position4);
					}
					else
					{
						component7.OnTap(m_GameCamera.ScreenToWorldPoint(vector));
					}
					EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.CommonTap);
				}
				ShipController component8 = m_HitObj.GetComponent<ShipController>();
				if (component8 != null)
				{
					component8.OnPushShip();
				}
				DomesticAnimalManager component9 = m_HitObj.GetComponent<DomesticAnimalManager>();
				if (component9 != null)
				{
					Vector3 vector4 = Vector3.zero;
					switch (component9.m_AnimalType)
					{
					case DomesticAnimalManager.AnimalType.CHICKEN:
						vector4 = component9.transform.localPosition + new Vector3(0f, 6f, 0f);
						break;
					case DomesticAnimalManager.AnimalType.BEE:
						vector4 = component9.transform.localPosition + new Vector3(0f, 6f, 0f);
						break;
					case DomesticAnimalManager.AnimalType.COW:
						vector4 = component9.transform.localPosition + new Vector3(0f, 8f, 0f);
						break;
					case DomesticAnimalManager.AnimalType.PIG:
						vector4 = component9.transform.localPosition + new Vector3(0f, 8f, 0f);
						break;
					}
					int domesticAnimalId = component9.m_DomesticAnimalId;
					if (component9.GetCompletionItemCount() == 0)
					{
						int num = 0;
						AnimalManager animalManager = null;
						foreach (Transform item3 in component9.m_AnimalsObject.transform)
						{
							AnimalManager component10 = item3.GetComponent<AnimalManager>();
							if (component10 != null && component10.gameObject.activeSelf)
							{
								if (component10.m_State == AnimalManager.AnimalState.NONE)
								{
									num++;
								}
								else if (component10.m_State == AnimalManager.AnimalState.GROWING)
								{
									animalManager = component10;
								}
							}
						}
						if (num > 0)
						{
							vector4 = m_GameCamera.WorldToScreenPoint(vector4 + GameController.m_DiffCameraPosition);
							UIController.AnimalPopUpOpen(vector4, true, domesticAnimalId, m_HitObj);
							component9.PopUpOpen();
						}
						else if (animalManager != null)
						{
							UIController.GrowMeterActiveOn(animalManager, position4, animalManager.m_State.ToString());
						}
					}
					else if (component9.GetCompletionItemCount() > 0)
					{
						component9.GetCompletionItem();
					}
					EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.CommonTap);
				}
				AnimalManager component11 = m_HitObj.GetComponent<AnimalManager>();
				if (component11 != null && !m_StartHarvest)
				{
					DomesticAnimalManager component12 = component11.m_Parent.GetComponent<DomesticAnimalManager>();
					if (component12 != null)
					{
						Vector3 vector5 = Vector3.zero;
						switch (component12.m_AnimalType)
						{
						case DomesticAnimalManager.AnimalType.CHICKEN:
							vector5 = component12.transform.localPosition + new Vector3(0f, 6f, 0f);
							break;
						case DomesticAnimalManager.AnimalType.BEE:
							vector5 = component12.transform.localPosition + new Vector3(0f, 6f, 0f);
							break;
						case DomesticAnimalManager.AnimalType.COW:
							vector5 = component12.transform.localPosition + new Vector3(0f, 8f, 0f);
							break;
						case DomesticAnimalManager.AnimalType.PIG:
							vector5 = component12.transform.localPosition + new Vector3(0f, 8f, 0f);
							break;
						}
						int domesticAnimalId2 = component12.m_DomesticAnimalId;
						if (component12.GetCompletionItemCount() == 0)
						{
							if (component11.m_State == AnimalManager.AnimalState.NONE || component11.m_State == AnimalManager.AnimalState.FINISH)
							{
								vector5 = m_GameCamera.WorldToScreenPoint(vector5 + GameController.m_DiffCameraPosition);
								UIController.AnimalPopUpOpen(vector5, true, domesticAnimalId2, m_HitObj);
								component12.PopUpOpen();
							}
							else
							{
								UIController.GrowMeterActiveOn(component11, position4, component11.m_State.ToString());
							}
							switch (component11.name)
							{
							case "CHICKEN":
								EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.Chicken);
								break;
							case "BEE":
								EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.Bee);
								break;
							case "COW":
								EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.Cow);
								break;
							case "PIG":
								EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.Pig);
								break;
							}
						}
						else if (component12.GetCompletionItemCount() > 0)
						{
							component12.GetCompletionItem();
						}
					}
				}
				TreeManager component13 = m_HitObj.GetComponent<TreeManager>();
				if (component13 != null)
				{
					if (component13.m_State == TreeManager.TreeState.NONE)
					{
						Vector3 vector6 = component13.transform.localPosition + new Vector3(0f, 2f, 0f);
						vector6 = m_GameCamera.WorldToScreenPoint(vector6 + GameController.m_DiffCameraPosition);
						UIController.TreePopUpOpen(vector6);
					}
					else if (component13.m_State != TreeManager.TreeState.FINISH && component13.m_State != TreeManager.TreeState.NONE && component13.m_State != TreeManager.TreeState.WAIT && component13.m_State != TreeManager.TreeState.DIE)
					{
						UIController.GrowMeterActiveOn(component13, position4);
					}
					else if (component13.m_State == TreeManager.TreeState.WAIT)
					{
						Vector3 vector7 = component13.transform.localPosition + new Vector3(0f, 3f, 0f);
						vector7 = m_GameCamera.WorldToScreenPoint(vector7 + GameController.m_DiffCameraPosition);
						UIController.TreePopUpOpen(vector7);
					}
					else if (component13.m_State == TreeManager.TreeState.DIE)
					{
						Vector3 vector8 = component13.transform.localPosition + new Vector3(0f, 3f, 0f);
						vector8 = m_GameCamera.WorldToScreenPoint(vector8 + GameController.m_DiffCameraPosition);
						UIController.AXPopUpOpen(vector8);
					}
					EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.Seeding);
				}
				FruitManager component14 = m_HitObj.GetComponent<FruitManager>();
				if (component14 != null)
				{
					TreeManager component15 = component14.transform.parent.GetComponent<TreeManager>();
					exSprite component16 = component14.transform.GetComponent<exSprite>();
					if (component15 != null)
					{
						m_HitObj = component15.gameObject;
						Vector3 position8 = m_GameCamera.WorldToScreenPoint(component15.transform.position);
						Vector3 vector9 = m_UICamera.ScreenToWorldPoint(position8);
						Vector3 position9 = new Vector3(vector9.x - 100f, vector9.y - 20f, -50f);
						if (component15.m_State != TreeManager.TreeState.NONE)
						{
							if (component15.m_State != TreeManager.TreeState.FINISH && component15.m_State != TreeManager.TreeState.NONE && component15.m_State != TreeManager.TreeState.WAIT && component15.m_State != TreeManager.TreeState.DIE)
							{
								UIController.GrowMeterActiveOn(component15, position9);
							}
							else if (component15.m_State == TreeManager.TreeState.WAIT)
							{
								Vector3 position10 = m_GameCamera.WorldToScreenPoint(new Vector3(component15.transform.position.x, component15.transform.position.y + 5f, component15.transform.position.z) + GameController.m_DiffCameraPosition);
								UIController.TreePopUpOpen(position10);
								if (component16 != null)
								{
									component16.color = Color.white;
								}
							}
							else if (component15.m_State == TreeManager.TreeState.DIE)
							{
								Vector3 position11 = m_GameCamera.WorldToScreenPoint(new Vector3(component15.transform.position.x, component15.transform.position.y + 5f, component15.transform.position.z) + GameController.m_DiffCameraPosition);
								UIController.AXPopUpOpen(position11);
								if (component16 != null)
								{
									component16.color = Color.white;
								}
							}
						}
					}
					EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.Seeding);
				}
				RockManager component17 = m_HitObj.GetComponent<RockManager>();
				if (component17 != null && !component17.m_IsBroken)
				{
					EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.Rock);
					Vector3 position12 = m_GameCamera.WorldToScreenPoint(new Vector3(m_HitObj.transform.position.x, m_HitObj.transform.position.y + 1f, m_HitObj.transform.position.z) + GameController.m_DiffCameraPosition);
					UIController.PickaxPopUpOpen(position12);
				}
				if (m_HitObj.name == "TREE1" || m_HitObj.name == "TREE2" || m_HitObj.name == "TREE3")
				{
					EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.Seeding);
					Vector3 vector10 = m_HitObj.transform.localPosition + new Vector3(0f, 7f, 0f);
					vector10 = m_GameCamera.WorldToScreenPoint(vector10 + GameController.m_DiffCameraPosition);
					UIController.AXPopUpOpen(vector10);
				}
				ExtendFieldManager extendFieldManager = m_HitObj.GetComponent<ExtendFieldManager>();
				if (m_HitObj.name == "BushCollider")
				{
					ExtendFieldManager[] kanbanList = MapController.sInstance.m_KanbanList;
					foreach (ExtendFieldManager extendFieldManager2 in kanbanList)
					{
						int signboardId = extendFieldManager2.m_SignboardId;
						int nextExtendId = extendFieldManager2.GetNextExtendId();
						if (signboardId * 5 <= nextExtendId && nextExtendId < signboardId * 5 + 5 && m_HitObj.transform.parent.name == "BushList" + nextExtendId)
						{
							extendFieldManager = extendFieldManager2;
							m_HitObj = extendFieldManager.gameObject;
							break;
						}
					}
					if (extendFieldManager == null)
					{
						foreach (Transform item4 in GameController.sInstance.m_BushBox.transform)
						{
							Transform transform5 = item4.Find("BushCollider/" + m_FieldCautionText.name + "(Clone)");
							if (transform5 != null)
							{
								UnityEngine.Object.Destroy(transform5.gameObject);
							}
						}
						CreateFieldCaution(m_HitObj.transform, GameString.GetString("FIELDCAUTION2"), Color.black, -1, m_GameCamera.ScreenToWorldPoint(vector));
					}
					EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.CommonTap);
				}
				if (extendFieldManager != null)
				{
					TutorialController.OnTapExtendField(extendFieldManager);
					if (PlayerController.GetLevel() < extendFieldManager.GetUnlockLevel())
					{
						CreateFieldCaution(extendFieldManager.transform, string.Format(GameString.GetString("FIELDCAUTION0"), extendFieldManager.GetUnlockLevel().ToString()), Color.black, 1, m_GameCamera.ScreenToWorldPoint(vector));
					}
					else if (((extendFieldManager.m_SignboardId == 2 || extendFieldManager.m_SignboardId == 3 || extendFieldManager.IsStaircase()) && !extendFieldManager.HasOpenedBridge()) || ((extendFieldManager.m_SignboardId == 5 || extendFieldManager.m_SignboardId == 6) && !extendFieldManager.HasOpenedStaircase()))
					{
						CreateFieldCaution(extendFieldManager.transform, string.Format(GameString.GetString("FIELDCAUTION2"), extendFieldManager.GetExtendLimit().ToString()), Color.black, -1, m_GameCamera.ScreenToWorldPoint(vector));
					}
					else if (!extendFieldManager.m_IsExtending)
					{
						extendFieldManager.SetExtendParam();
					}
					else
					{
						Vector3 vector11 = m_UICamera.ScreenToWorldPoint(vector);
						Vector3 position13 = new Vector3(vector11.x - 100f, vector11.y - 20f, -50f);
						UIController.GrowMeterActiveOn(extendFieldManager, position13);
					}
					EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.CommonTap);
				}
				BrokenSlopeCautionCollider component18 = m_HitObj.GetComponent<BrokenSlopeCautionCollider>();
				if (component18 != null)
				{
					CreateFieldCaution(component18.transform, component18.GetCautionText(), Color.black, component18.GetCautionIconCount(), m_GameCamera.ScreenToWorldPoint(vector));
				}
				if (m_HitObj.name == "Bg_Wavegradetion")
				{
					CreateRipple(m_HitObj.transform, m_GameCamera.ScreenToWorldPoint(vector));
				}
				FieldCautionSpawner component19 = m_HitObj.GetComponent<FieldCautionSpawner>();
				if (component19 != null)
				{
					flag = false;
					component19.CreateFieldCaution(component19.transform, GameString.GetString("FIELDCAUTION2"), Color.black, -1);
				}
				RockStarGenerator component20 = m_HitObj.GetComponent<RockStarGenerator>();
				if (component20 != null)
				{
					component20.OnTap();
				}
				if (m_HitObj.transform.tag == "OrderChara")
				{
					flag = false;
					OrderShopFunassyiManager component21 = m_HitObj.transform.GetComponent<OrderShopFunassyiManager>();
					OrderShopGachapinManager component22 = m_HitObj.transform.GetComponent<OrderShopGachapinManager>();
					OrderShopMukkuManager component23 = m_HitObj.transform.GetComponent<OrderShopMukkuManager>();
					OrderShopCharaManager component24 = m_HitObj.transform.GetComponent<OrderShopCharaManager>();
					if (component21 != null)
					{
						if (component21.CharaState == OrderShopCharaManager.State.WAITSHOP)
						{
							EL_Singleton<SoundManager>.GetInstance().Play(FunassyiSettings.I.GetSEOpenOrderDialog());
							UIController.OpenShopOrderDialog(component21);
						}
						else
						{
							EL_Singleton<SoundManager>.GetInstance().Play(FunassyiSettings.I.GetTapSEOutOrderDialog());
						}
					}
					else if (component22 != null)
					{
						if (component22.CharaState == OrderShopCharaManager.State.WAITSHOP)
						{
							EL_Singleton<SoundManager>.GetInstance().Play(GachapinSettings.I.GetSEOpenOrderDialog());
							UIController.OpenShopOrderDialog(component22);
						}
						else
						{
							EL_Singleton<SoundManager>.GetInstance().Play(GachapinSettings.I.GetTapSEOutOrderDialog());
						}
					}
					else if (component23 != null)
					{
						if (component23.CharaState == OrderShopCharaManager.State.WAITSHOP)
						{
							EL_Singleton<SoundManager>.GetInstance().Play(MukkuSettings.I.GetSEOpenOrderDialog());
							UIController.OpenShopOrderDialog(component23);
						}
						else
						{
							EL_Singleton<SoundManager>.GetInstance().Play(MukkuSettings.I.GetTapSEOutOrderDialog());
						}
					}
					else if (component24 != null)
					{
						TutorialController.OnTapOrderChara();
						EL_Singleton<SoundManager>.GetInstance().Play(component24.VoidId);
						if (component24.CharaState == OrderShopCharaManager.State.WAITSHOP)
						{
							UIController.OpenShopOrderDialog(component24);
						}
					}
				}
				QuizWindow.CheckTap(m_HitObj);
				if (m_ObjButtonTouchFlag)
				{
					m_ObjButtonTouchFlag = false;
					ButtonCheck(m_HitObj, "EndedObj");
				}
				ObjectManager component25 = m_HitObj.GetComponent<ObjectManager>();
				exSprite component26 = m_HitObj.transform.GetComponent<exSprite>();
				if (component25 != null && m_ObjTouchFlag)
				{
					if (!component25.m_StartLifting && GameController.sInstance.m_ItemList.Param[component25.m_ObjectType].ShopType == ShopType.DECORATION)
					{
						EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.CommonTap);
					}
					component25.m_BlinkColorFlag = false;
					component25.m_StartLifting = false;
					component25.RemoveBlink();
					component25.SetDefaultScale();
					if (component25.GetComponent<DecopartsManager>() != null)
					{
						component25.SetDefaultPosition();
					}
					_TapDecoparts(component25);
				}
				else if (component26 != null && flag)
				{
					component26.color = Color.white;
				}
				ButtonOnGame component27 = m_HitObj.GetComponent<ButtonOnGame>();
				if (component27 != null && component27.touchType == ButtonOnGame.TouchType.Ended)
				{
					component27.Touch(vector);
				}
			}
			if (!m_PushDisideButtonFlag)
			{
				MovingModeEnd();
			}
			m_ObjTouchFlag = false;
			m_Deltatime = 0f;
			if (!m_AreaTapMoveFlag && m_AreaFlag && m_AreaObject != null)
			{
				switch (m_AreaObject.transform.name)
				{
				default:
					m_AreaFlag = false;
					m_AreaObject = null;
					break;
				}
			}
			break;
		}
		}
	}

	public void CheckMoveGameObjInFriendIsland()
	{
		Vector3 vector = Vector3.zero;
		TouchPhase touchPhase = TouchPhase.Canceled;
		if (Input.touchCount > 0)
		{
			vector = Input.GetTouch(0).position;
			touchPhase = Input.GetTouch(0).phase;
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
			vector = Input.mousePosition;
		}
		switch (touchPhase)
		{
		case TouchPhase.Began:
		{
			if (Input.touchCount > 0)
			{
				m_PrevInputPosition = vector;
				m_MoveGameObjectBeganFlag = true;
			}
			m_SlideTouchBeganPos = m_TouchAssistCamera.ScreenToWorldPoint(m_PrevInputPosition);
			m_CameraTouchBeganPos = m_GameCamera.transform.position;
			m_TouchMoveCount = 0;
			m_Reverb_X = 0f;
			m_Reverb_Y = 0f;
			m_ObjTouchFlag = false;
			m_AreaTapMoveFlag = false;
			m_OthersTouchFlag = true;
			m_StartHarvest = false;
			m_SelectOrderCat = false;
			m_Deltatime = 0f;
			bool flag = false;
			List<GameObject> list = new List<GameObject>();
			Ray ray = m_GameCamera.ScreenPointToRay(m_PrevInputPosition);
			if (!m_MovingModeFlag)
			{
				RaycastHit[] array = Physics.RaycastAll(ray);
				RaycastHit[] array2 = array;
				for (int i = 0; i < array2.Length; i++)
				{
					RaycastHit hitObj = array2[i];
					ObjectManager component4 = hitObj.transform.GetComponent<ObjectManager>();
					if (hitObj.transform.tag == "GameObject" || hitObj.transform.tag == "NonColorChangGameObject" || hitObj.transform.tag == "CATFOOD")
					{
						if (((TextureAlphaCheck(hitObj) && !flag) || component4 == null) && UnImportantBoxColliderCheck(hitObj, array))
						{
							list.Add(hitObj.transform.gameObject);
						}
					}
					else if (hitObj.transform.tag == "Chara")
					{
						TapReactionWhenCharacter(hitObj.transform.gameObject, false, Vector3.zero);
					}
					else if (hitObj.transform.tag == "FieldAnimal")
					{
						ButterflyAnimationManager component5 = hitObj.transform.GetComponent<ButterflyAnimationManager>();
						if (component5 != null)
						{
							component5.TouchAnimal();
						}
					}
					else if (hitObj.transform.tag == "OrderChara")
					{
						OrderShopFunassyiManager component6 = hitObj.transform.GetComponent<OrderShopFunassyiManager>();
						if (component6 != null && EventController.IsFunassyiPearEventEnable())
						{
							component6.TapFunassyi();
						}
					}
				}
				bool flag2 = false;
				list.Reverse();
				foreach (GameObject item in list)
				{
					if (item == null)
					{
						continue;
					}
					DecoPartTile component7 = item.GetComponent<DecoPartTile>();
					foreach (GameObject item2 in list)
					{
						if (list.Count > 1 && item2.name == "CATHOUSE")
						{
							flag2 = true;
						}
					}
					if ((list.Count <= 1 || !(item.name == "CATHOUSE")) && (!(component7 != null) || flag2 || list.Count <= 1))
					{
						flag = true;
						if (m_OldHitObj != m_HitObj)
						{
							m_OldHitObj = m_HitObj;
						}
						if (m_HitObj != item.transform.gameObject)
						{
							m_HitObj = item.transform.gameObject;
						}
						m_ObjTouchFlag = true;
						m_ObjButtonTouchFlag = true;
					}
				}
			}
			UIController.AllPopUpClose();
			break;
		}
		case TouchPhase.Moved:
			m_SlideTouchNowPos = m_TouchAssistCamera.ScreenToWorldPoint(vector);
			if (Vector2.Distance(m_SlideTouchBeganPos, m_SlideTouchNowPos) > 0.3f)
			{
				m_ObjTouchFlag = false;
				m_AreaTapMoveFlag = true;
				m_Deltatime = 0f;
			}
			break;
		default:
			if (!m_MoveGameObjectBeganFlag)
			{
				break;
			}
			goto case TouchPhase.Ended;
		case TouchPhase.Ended:
			m_MoveGameObjectBeganFlag = false;
			if (m_ObjTouchFlag && !m_MovingModeFlag && m_HitObj != null)
			{
				ShipController component = m_HitObj.GetComponent<ShipController>();
				if (component != null)
				{
					component.OnPushShip();
				}
				if (IsObjectDecoParts(m_HitObj))
				{
					ObjectManager component2 = m_HitObj.GetComponent<ObjectManager>();
					EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.CommonTap);
					component2.m_BlinkColorFlag = false;
					component2.m_StartLifting = false;
					component2.RemoveBlink();
					component2.SetDefaultScale();
					_TapDecoparts(component2);
				}
				CatFood component3 = m_HitObj.GetComponent<CatFood>();
				if (component3 != null)
				{
					component3.Tap();
				}
			}
			break;
		}
	}

	public void CheckMoveGameObjInFishing()
	{
		Vector3 vector = Vector3.zero;
		TouchPhase touchPhase = TouchPhase.Canceled;
		if (Input.touchCount > 0)
		{
			vector = Input.GetTouch(0).position;
			touchPhase = Input.GetTouch(0).phase;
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
			vector = Input.mousePosition;
		}
		switch (touchPhase)
		{
		case TouchPhase.Began:
		{
			if (Input.touchCount > 0)
			{
				m_PrevInputPosition = vector;
				m_MoveGameObjectBeganFlag = true;
			}
			m_SlideTouchBeganPos = m_TouchAssistCamera.ScreenToWorldPoint(m_PrevInputPosition);
			m_CameraTouchBeganPos = m_GameCamera.transform.position;
			m_TouchMoveCount = 0;
			m_Reverb_X = 0f;
			m_Reverb_Y = 0f;
			m_ObjTouchFlag = false;
			m_AreaTapMoveFlag = false;
			m_OthersTouchFlag = true;
			m_StartHarvest = false;
			m_SelectOrderCat = false;
			m_Deltatime = 0f;
			bool flag2 = false;
			Ray ray = m_GameCamera.ScreenPointToRay(m_PrevInputPosition);
			RaycastHit hitInfo;
			if (!m_MovingModeFlag)
			{
				RaycastHit[] array = Physics.RaycastAll(ray);
				RaycastHit[] array2 = array;
				for (int i = 0; i < array2.Length; i++)
				{
					RaycastHit hitObj = array2[i];
					ObjectManager component5 = hitObj.transform.GetComponent<ObjectManager>();
					if (hitObj.transform.tag == "GameObject" || hitObj.transform.tag == "OrderChara" || hitObj.transform.tag == "NonColorChangGameObject")
					{
						if (((TextureAlphaCheck(hitObj) && !flag2) || component5 == null) && UnImportantBoxColliderCheck(hitObj, array))
						{
							flag2 = true;
							if (m_OldHitObj != m_HitObj)
							{
								m_OldHitObj = m_HitObj;
							}
							if (m_HitObj != hitObj.transform.gameObject)
							{
								m_HitObj = hitObj.transform.gameObject;
							}
							if (m_OldHitObj != null)
							{
								Transform transform = m_OldHitObj.transform.Find("Focus");
								if (transform != null && !m_MovingModeFlag)
								{
									transform.gameObject.SetActive(false);
								}
							}
							if (m_MovingObjInfo != null && m_HitObj == m_MovingObjInfo)
							{
								m_MovingObjFlag = true;
							}
							m_ObjTouchFlag = true;
							m_ObjButtonTouchFlag = true;
						}
					}
					else if (!(hitObj.transform.tag == "Chara") && (hitObj.transform.tag == "AreaCollider" || hitObj.transform.tag == "AreaObstacleCollider"))
					{
						m_AreaObject = hitObj.transform.gameObject;
						m_AreaFlag = true;
						if (hitObj.transform.tag == "AreaObstacleCollider")
						{
							m_AreaObject = null;
							m_AreaFlag = false;
						}
					}
					ButtonOnGame component6 = hitObj.transform.GetComponent<ButtonOnGame>();
					if (component6 != null && component6.touchType == ButtonOnGame.TouchType.Begin)
					{
						component6.Touch(vector);
					}
				}
			}
			else if (Physics.Raycast(ray, out hitInfo))
			{
				ObjectManager component7 = hitInfo.transform.GetComponent<ObjectManager>();
				if ((hitInfo.transform.tag == "GameObject" || hitInfo.transform.tag == "OrderChara" || hitInfo.transform.tag == "NonColorChangGameObject") && (TextureAlphaCheck(hitInfo) || component7 == null) && m_MovingObjInfo != null && hitInfo.transform.gameObject == m_MovingObjInfo)
				{
					m_MovingObjFlag = true;
					m_ObjTouchFlag = true;
				}
			}
			UIController.AllPopUpClose();
			break;
		}
		case TouchPhase.Moved:
			m_SlideTouchNowPos = m_TouchAssistCamera.ScreenToWorldPoint(vector);
			if (!m_MovingModeFlag)
			{
				Ray ray2 = m_GameCamera.ScreenPointToRay(vector);
				RaycastHit[] array3 = Physics.RaycastAll(ray2);
				for (int j = 0; j < array3.Length; j++)
				{
					RaycastHit raycastHit = array3[j];
					if (!(m_HitObj == raycastHit.transform.gameObject))
					{
						continue;
					}
					ObjectManager objectManager = null;
					if (m_HitObj != null)
					{
						objectManager = m_HitObj.GetComponent<ObjectManager>();
					}
					if ((!(raycastHit.transform.tag == "GameObject") && !(raycastHit.transform.tag == "NonColorChangGameObject")) || !(objectManager != null) || !objectManager.m_MoveObjectFlag || m_StartHarvest || m_SelectOrderCat)
					{
						continue;
					}
					m_Deltatime += Time.deltaTime;
					if (!PlayerController.IsMoveModeActived())
					{
						m_Deltatime = 0f;
					}
					if (!(m_Deltatime > 0.4f))
					{
						continue;
					}
					m_MovingObjInfo = m_HitObj;
					m_MovingModeFlag = true;
					m_MovingObjFlag = true;
					m_OthersTouchFlag = false;
					UIController.AllPopUpClose();
					ColliderChange(objectManager, true);
					if (m_HitObj != null)
					{
						objectManager.IsLifted();
						objectManager.m_IsBlink = true;
						Transform transform2 = m_HitObj.transform.Find("Focus");
						if (transform2 != null)
						{
							transform2.gameObject.SetActive(false);
						}
						MapController.SetObjectType(objectManager.m_MapId, m_HitObj.GetComponent<ObjectManager>().EdgeLength(), -1, objectManager, string.Empty);
						m_CanPutFlag = true;
						int diamondSide = GameController.GetDiamondSide(m_HitObjectItem);
						OpenObjectMoveAssist(m_MovingObjInfo.transform.position, diamondSide, m_MovingObjInfo, m_PurchaseFlag);
						objectManager.m_OldMapId = objectManager.m_MapId;
						ObjectManager.m_MovingObject = objectManager;
					}
				}
			}
			if (!(Vector2.Distance(m_SlideTouchBeganPos, m_SlideTouchNowPos) > 0.3f) || m_StartHarvest || m_SelectOrderCat)
			{
				break;
			}
			if (!m_MovingModeFlag)
			{
				if (m_HitObj != null && m_ObjTouchFlag)
				{
					ObjectManager component8 = m_HitObj.GetComponent<ObjectManager>();
					if (component8 != null)
					{
						component8.m_StartLifting = false;
						component8.TapWhite();
						component8.SetDefaultScale();
					}
				}
				m_ObjTouchFlag = false;
				m_AreaTapMoveFlag = true;
				m_Deltatime = 0f;
			}
			else
			{
				m_OthersTouchFlag = false;
			}
			break;
		default:
			if (!m_MoveGameObjectBeganFlag)
			{
				break;
			}
			goto case TouchPhase.Ended;
		case TouchPhase.Ended:
		{
			m_MoveGameObjectBeganFlag = false;
			bool flag = true;
			if (m_ObjTouchFlag && !m_MovingModeFlag && m_HitObj != null)
			{
				Vector3 position = m_GameCamera.WorldToScreenPoint(m_HitObj.transform.position);
				Vector3 vector2 = m_UICamera.ScreenToWorldPoint(position);
				UIController.AllPopUpClose();
				if (!m_StartHarvest)
				{
					GameController.SetCameraPositionDiff(m_HitObj.transform.position, m_HitObj.transform);
				}
				FacilityCharaManager component = m_HitObj.GetComponent<FacilityCharaManager>();
				if (component != null && component.GetParentFacility() != null)
				{
					component.GetParentFacility().OnTap();
					EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.CommonTap);
				}
				if (m_HitObj.name == "Bg_Wavegradetion")
				{
					CreateRipple(m_HitObj.transform, m_GameCamera.ScreenToWorldPoint(vector));
				}
				if (m_ObjButtonTouchFlag)
				{
					m_ObjButtonTouchFlag = false;
					ButtonCheck(m_HitObj, "EndedObj");
				}
				ObjectManager component2 = m_HitObj.GetComponent<ObjectManager>();
				exSprite component3 = m_HitObj.transform.GetComponent<exSprite>();
				if (component2 != null && m_ObjTouchFlag)
				{
					if (!component2.m_StartLifting && GameController.sInstance.m_ItemList.Param[component2.m_ObjectType].ShopType == ShopType.DECORATION)
					{
						EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.CommonTap);
					}
					component2.m_BlinkColorFlag = false;
					component2.m_StartLifting = false;
					component2.RemoveBlink();
					component2.SetDefaultScale();
					if (component2.GetComponent<DecopartsManager>() != null)
					{
						component2.SetDefaultPosition();
					}
					_TapDecoparts(component2);
				}
				else if (component3 != null && flag)
				{
					component3.color = Color.white;
				}
				ButtonOnGame component4 = m_HitObj.GetComponent<ButtonOnGame>();
				if (component4 != null && component4.touchType == ButtonOnGame.TouchType.Ended)
				{
					component4.Touch(vector);
				}
			}
			if (!m_PushDisideButtonFlag)
			{
				MovingModeEnd();
			}
			m_ObjTouchFlag = false;
			m_Deltatime = 0f;
			break;
		}
		}
	}

	private bool IsObjectDecoParts(GameObject _object)
	{
		ObjectManager component = _object.GetComponent<ObjectManager>();
		if (component != null)
		{
			ShopType shopType = GameController.sInstance.m_ItemList.Param[component.m_ObjectType].ShopType;
			if (shopType == ShopType.DECORATION || shopType == ShopType.SEASON || shopType == ShopType.NONSEASON)
			{
				return true;
			}
		}
		return false;
	}

	public void CheckMoveUIObj()
	{
		Vector3 vector = Vector3.zero;
		TouchPhase touchPhase = TouchPhase.Canceled;
		if (Input.touchCount > 0)
		{
			vector = Input.GetTouch(0).position;
			touchPhase = Input.GetTouch(0).phase;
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
			m_MoveUIObjectBeganFlag = true;
			m_TouchMoveCount = 0;
			m_Reverb_X = 0f;
			m_Reverb_Y = 0f;
			m_TouchingFlag = true;
			CapsulePos1 = Vector3.zero;
			GameController.TouchCameraMoveReset();
			if (Input.touchCount > 0)
			{
				m_PrevInputPosition = vector;
			}
			m_MoveUITouchBeganPos = m_UICamera.ScreenToWorldPoint(m_PrevInputPosition);
			Ray ray = m_UICamera.ScreenPointToRay(m_PrevInputPosition);
			RaycastHit hitInfo;
			if (!Physics.Raycast(ray, out hitInfo))
			{
				break;
			}
			if (hitInfo.transform.tag == "UIObject")
			{
				m_MoveUIFlag = true;
				m_HitUI = hitInfo.transform.gameObject;
				m_MoveUIBeganPos = m_HitUI.transform.localPosition;
				m_HitUI.GetComponent<Animation>().Play("SelectObjectAnimation");
				switch (hitInfo.transform.name)
				{
				case "BASKET":
					EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.DrumTap);
					break;
				default:
					EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.PopUpTap);
					break;
				case "PICKAX":
					EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.SickleTap);
					break;
				}
				TutorialController.OnTapPopupItem(hitInfo.transform.name);
			}
			else if (hitInfo.transform.tag == "UI" || hitInfo.transform.tag == "Scroller" || hitInfo.transform.tag == "ShutterItem")
			{
				m_UITouchFlag = true;
				ShutterParentManager component18 = hitInfo.transform.parent.GetComponent<ShutterParentManager>();
				if (component18 != null)
				{
					component18.m_ShutterState = ShutterParentManager.ShutterState.OPEN;
				}
			}
			else if (hitInfo.transform.tag == "Button")
			{
				m_UITouchFlag = true;
				ButtonCheck(hitInfo.transform.gameObject, "Began");
				m_OldHitUI = hitInfo.transform.gameObject;
			}
			break;
		}
		case TouchPhase.Stationary:
		{
			m_MoveUITouchNowPos = m_UICamera.ScreenToWorldPoint(vector);
			Vector3 vector6 = m_MoveUITouchNowPos - m_MoveUITouchBeganPos;
			float x2 = vector6.x + m_MoveUIBeganPos.x;
			float y2 = vector6.y + m_MoveUIBeganPos.y + 30f;
			if (m_HitUI != null)
			{
				m_HitUI.transform.localPosition = new Vector3(x2, y2, m_MoveUIBeganPos.z);
			}
			break;
		}
		case TouchPhase.Moved:
		{
			m_MoveUITouchNowPos = m_UICamera.ScreenToWorldPoint(vector);
			Vector3 vector5 = m_MoveUITouchNowPos - m_MoveUITouchBeganPos;
			float x = vector5.x + m_MoveUIBeganPos.x;
			float y = vector5.y + m_MoveUIBeganPos.y + 30f;
			if (m_HitUI != null)
			{
				m_HitUI.transform.localPosition = new Vector3(x, y, m_MoveUIBeganPos.z);
			}
			if ((bool)m_OldHitUI)
			{
				Ray ray2 = m_UICamera.ScreenPointToRay(vector);
				RaycastHit hitInfo2;
				if (Physics.Raycast(ray2, out hitInfo2))
				{
					if (m_OldHitUI != hitInfo2.transform.gameObject)
					{
						ButtonCheck(m_OldHitUI, "Moved");
						m_OldHitUI = null;
					}
				}
				else
				{
					ButtonCheck(m_OldHitUI, "Moved");
					m_OldHitUI = null;
				}
			}
			m_IsMoved = true;
			break;
		}
		default:
			if (!m_MoveUIObjectBeganFlag)
			{
				break;
			}
			goto case TouchPhase.Ended;
		case TouchPhase.Ended:
			m_MoveUIObjectBeganFlag = false;
			if (m_MoveUIFlag && m_HitUI != null)
			{
				if (m_HitObj != null)
				{
					FieldManager component = m_HitObj.transform.GetComponent<FieldManager>();
					FlowerBedManager component2 = m_HitObj.transform.GetComponent<FlowerBedManager>();
					TreeManager component3 = m_HitObj.transform.GetComponent<TreeManager>();
					ObstacleTreeManager component4 = m_HitObj.transform.GetComponent<ObstacleTreeManager>();
					RockManager component5 = m_HitObj.transform.GetComponent<RockManager>();
					DomesticAnimalManager component6 = m_HitObj.GetComponent<DomesticAnimalManager>();
					AnimalManager component7 = m_HitObj.GetComponent<AnimalManager>();
					ExplorerManager component8 = m_HitObj.transform.GetComponent<ExplorerManager>();
					FisheryManager component9 = m_HitObj.transform.GetComponent<FisheryManager>();
					if (component != null)
					{
						if (component.m_State == FieldManager.FieldState.NONE)
						{
							ItemList itemList = (ItemList)(int)Enum.Parse(typeof(ItemList), m_HitUI.transform.name);
							m_AlreadyFarmingFlag = CatController.IsAlreadyWorking(itemList);
							Transform transform = m_HitObj.transform.Find("Focus");
							if (transform != null)
							{
								transform.gameObject.SetActive(false);
							}
							if (PlayerController.GetItemCount(itemList) < 1)
							{
								UIController.OpenCautionDialogOfEmptyCrops(itemList);
							}
							else if (PlayerController.GetFreeCatCount() < 1 && !m_AlreadyFarmingFlag)
							{
								UIController.OpenCatEmptyDialog();
							}
							else
							{
								GoCat(m_HitObj.transform.name);
								component.CheckType(m_HitUI.transform.name);
								CreateUseItems(m_HitObj.transform, itemList);
							}
							UIController.HarvestPopUpClose();
							m_HitUI.transform.localPosition = m_MoveUIBeganPos;
							m_HitUI.GetComponent<Animation>().Play("ReleaseObjectAnimation");
						}
						else if (component.m_State != FieldManager.FieldState.NONE)
						{
							Transform transform2 = m_HitObj.transform.Find("Focus");
							if (transform2 != null)
							{
								transform2.gameObject.SetActive(false);
							}
							m_HitUI.transform.localPosition = m_MoveUIBeganPos;
							m_HitUI.GetComponent<Animation>().Play("ReleaseObjectAnimation");
							UIController.HarvestPopUpClose();
						}
					}
					else if (component2 != null)
					{
						if (component2.m_GrowState == FlowerBedManager.GrowState.NONE)
						{
							ItemList itemList2 = (ItemList)(int)Enum.Parse(typeof(ItemList), m_HitUI.transform.name);
							m_AlreadyFarmingFlag = CatController.IsAlreadyWorking(itemList2);
							Transform transform3 = m_HitObj.transform.Find("Focus");
							if (transform3 != null)
							{
								transform3.gameObject.SetActive(false);
							}
							if (PlayerController.GetItemCount(itemList2) < 1)
							{
								UIController.OpenCautionDialogOfEmptyFlowerSeed(itemList2);
							}
							else if (PlayerController.GetFreeCatCount() < 1 && !m_AlreadyFarmingFlag)
							{
								UIController.OpenCatEmptyDialog();
							}
							else
							{
								GoCat(m_HitObj.transform.name);
								component2.PlantFlowerSeed(m_HitUI.transform.name);
								CreateUseItems(m_HitObj.transform, itemList2, new Vector3(0f, 3.5f, -7f));
							}
							UIController.FlowerBedPopUpClose();
							m_HitUI.transform.localPosition = m_MoveUIBeganPos;
							m_HitUI.GetComponent<Animation>().Play("ReleaseObjectAnimation");
						}
						else if (component2.m_GrowState != FlowerBedManager.GrowState.NONE)
						{
							Transform transform4 = m_HitObj.transform.Find("Focus");
							if (transform4 != null)
							{
								transform4.gameObject.SetActive(false);
							}
							m_HitUI.transform.localPosition = m_MoveUIBeganPos;
							m_HitUI.GetComponent<Animation>().Play("ReleaseObjectAnimation");
							UIController.FlowerBedPopUpClose();
						}
					}
					else if (component3 != null || component4 != null)
					{
						if (m_HitUI.transform.name == "AX" && !m_FruitTouchFlag && !m_CutTreeFlag)
						{
							m_CutTreeFlag = true;
							m_HitUI.transform.localPosition = m_MoveUIBeganPos;
							MeshCollider component10 = component4.GetComponent<MeshCollider>();
							m_HitUI.GetComponent<Animation>().Play("ReleaseObjectAnimation");
							if (PlayerController.GetItemCount(ItemList.AX) > 0 && PlayerController.GetFreeCatCount() > 0)
							{
								if (component4 == null)
								{
									if (component3.m_State == TreeManager.TreeState.DIE)
									{
										component3.m_State = TreeManager.TreeState.NONE;
										MeshCollider component11 = component3.GetComponent<MeshCollider>();
										if (component11 != null)
										{
											component11.enabled = false;
											exCollisionHelper component12 = component3.GetComponent<exCollisionHelper>();
											if (component12 != null)
											{
												component12.autoResizeCollision = false;
											}
										}
										GoCat("TREEDESTROY");
										CreateUseItems(m_HitObj.transform, ItemList.AX);
										PlayerController.AddItemCount(ItemList.AX, -1);
										m_HitUI.GetComponent<Animation>().Play("ReleaseObjectAnimation");
										m_HitUI.transform.localPosition = m_MoveUIBeganPos;
										UIController.AXPopUpClose();
									}
								}
								else if (component4 != null)
								{
									MeshCollider component13 = component4.GetComponent<MeshCollider>();
									if (component13 != null && component13.enabled)
									{
										component13.enabled = false;
										exCollisionHelper component14 = component4.GetComponent<exCollisionHelper>();
										if (component14 != null)
										{
											component14.autoResizeCollision = false;
										}
										CreateUseItems(m_HitObj.transform, ItemList.AX);
										PlayerController.AddItemCount(ItemList.AX, -1);
										GoCat("TREEDESTROY");
										m_HitUI.GetComponent<Animation>().Play("ReleaseObjectAnimation");
										m_HitUI.transform.localPosition = m_MoveUIBeganPos;
										UIController.AXPopUpClose();
									}
								}
							}
							else if (PlayerController.GetItemCount(ItemList.AX) < 1)
							{
								Dictionary<string, int> dictionary = new Dictionary<string, int>();
								dictionary.Add("ItemId", 36);
								Dictionary<string, int> data = dictionary;
								UIController.OpenCautionDialog(CautionDialog.CautionType.SHORTAGE_TOOL, data);
								m_UITouchFlag = false;
								m_TouchableFlag = false;
								m_MoveUIFlag = false;
								m_HitUI.GetComponent<Animation>().Play("ReleaseObjectAnimation");
								m_HitUI.transform.localPosition = m_MoveUIBeganPos;
								UIController.AXPopUpClose();
							}
							else if (PlayerController.GetFreeCatCount() < 1)
							{
								UIController.OpenCatEmptyDialog();
								m_HitUI.transform.localPosition = m_MoveUIBeganPos;
								m_HitUI.GetComponent<Animation>().Play("ReleaseObjectAnimation");
								m_UITouchFlag = false;
								m_TouchableFlag = false;
								m_MoveUIFlag = false;
								UIController.AXPopUpClose();
								if (m_HitUI != null)
								{
									m_HitUI = null;
								}
								if (!Property.release)
								{
									Debug.Log("Free cat is not enough!!");
								}
							}
						}
						else if (m_HitUI.transform.name == "WateringCan")
						{
							if (PlayerController.GetFreeCatCount() > 0 || CatController.IsAlreadyWorking(component3.m_GrowItem))
							{
								if (component3.m_State == TreeManager.TreeState.WAIT || component3.m_State == TreeManager.TreeState.NONE)
								{
									component3.SetGrowStart();
									m_HitUI.GetComponent<Animation>().Play("ReleaseObjectAnimation");
									m_HitUI.transform.localPosition = m_MoveUIBeganPos;
									UIController.TreePopUpClose();
								}
							}
							else
							{
								UIController.OpenCatEmptyDialog();
								m_HitUI.transform.localPosition = m_MoveUIBeganPos;
								m_HitUI.GetComponent<Animation>().Play("ReleaseObjectAnimation");
								m_UITouchFlag = false;
								m_TouchableFlag = false;
								m_MoveUIFlag = false;
								UIController.TreePopUpClose();
								if (m_HitUI != null)
								{
									m_HitUI = null;
								}
								if (!Property.release)
								{
									Debug.Log("Free cat is not enough!!");
								}
							}
						}
						else if (m_FruitTouchFlag)
						{
							m_FruitTouchFlag = false;
							UIController.TreePopUpClose();
							m_HitUI.transform.localPosition = m_MoveUIBeganPos;
						}
					}
					else if (component5 != null)
					{
						if (m_HitUI.transform.name == "PICKAX")
						{
							m_HitUI.transform.localPosition = m_MoveUIBeganPos;
							m_HitUI.GetComponent<Animation>().Play("ReleaseObjectAnimation");
							if (component5.GetState() == RockManager.RockState.NONE)
							{
								if (PlayerController.GetItemCount(ItemList.PICKAX) > 0 && PlayerController.GetFreeCatCount() > 0)
								{
									PlayerController.AddItemCount(ItemList.PICKAX, -1);
									component5.SetDestroy();
									GoCat(component5.name);
									CreateUseTool(m_HitObj.transform, "pickax");
									m_HitUI.GetComponent<Animation>().Play("ReleaseObjectAnimation");
									m_HitUI.transform.localPosition = m_MoveUIBeganPos;
									UIController.PickaxPopUpClose();
								}
								else if (PlayerController.GetItemCount(ItemList.PICKAX) < 1)
								{
									Dictionary<string, int> dictionary = new Dictionary<string, int>();
									dictionary.Add("ItemId", 37);
									Dictionary<string, int> data2 = dictionary;
									UIController.OpenCautionDialog(CautionDialog.CautionType.SHORTAGE_TOOL, data2);
									m_UITouchFlag = false;
									m_TouchableFlag = false;
									m_MoveUIFlag = false;
									m_HitUI.GetComponent<Animation>().Play("ReleaseObjectAnimation");
									m_HitUI.transform.localPosition = m_MoveUIBeganPos;
									UIController.PickaxPopUpClose();
								}
								else if (PlayerController.GetFreeCatCount() < 1)
								{
									UIController.OpenCatEmptyDialog();
									m_HitUI.transform.localPosition = m_MoveUIBeganPos;
									m_HitUI.GetComponent<Animation>().Play("ReleaseObjectAnimation");
									m_UITouchFlag = false;
									m_TouchableFlag = false;
									m_MoveUIFlag = false;
									UIController.PickaxPopUpClose();
									if (m_HitUI != null)
									{
										m_HitUI = null;
									}
									if (!Property.release)
									{
										Debug.Log("Free cat is not enough!!");
									}
								}
							}
						}
					}
					else if (component6 != null)
					{
						AnimalManager animalManager = null;
						if (!m_CareAnimalFlag)
						{
							ItemList itemList3 = component6.m_GrowItem;
							ItemList itemList4 = ItemList.NONE;
							switch (itemList3)
							{
							case ItemList.EGG:
								itemList4 = ItemList.WHEAT;
								break;
							case ItemList.HONEY:
								itemList4 = ItemList.ASTRAGALUS;
								break;
							case ItemList.MILK:
								itemList4 = ItemList.CORN;
								break;
							case ItemList.PORK:
								itemList4 = ItemList.CARROT;
								break;
							}
							m_AlreadyAimalCareFlag = CatController.IsAlreadyWorking(component6.gameObject);
							if (PlayerController.GetItemCount(itemList4) < 1)
							{
								UIController.OpenCautionDialogOfEmptyCrops(itemList4);
							}
							else if (PlayerController.GetFreeCatCount() < 1 && !m_AlreadyAimalCareFlag)
							{
								UIController.OpenCatEmptyDialog();
							}
							else
							{
								int num = 0;
								foreach (Transform item in component6.m_AnimalsObject.transform)
								{
									AnimalManager component15 = item.GetComponent<AnimalManager>();
									if (component15 != null && component15.gameObject.activeSelf && component15.m_State == AnimalManager.AnimalState.NONE && component15.CheckType(itemList4.ToString()))
									{
										CreateUseItems(component15.transform, itemList4, new Vector3(1f, 3f, -1f));
										animalManager = component15;
										GoCat(animalManager.name);
										break;
									}
								}
							}
						}
						m_HitUI.transform.localPosition = new Vector3(-110f, 110f, -1f);
						m_HitUI.GetComponent<Animation>().Play("ReleaseObjectAnimation");
						if (animalManager != null)
						{
							Vector3 position = animalManager.transform.position;
							Vector3 position2 = m_GameCamera.WorldToScreenPoint(position);
							Vector3 vector2 = m_UICamera.ScreenToWorldPoint(position2);
							Vector3 position3 = new Vector3(vector2.x, vector2.y, -50f);
							UIController.GrowMeterActiveOn(animalManager, position3, animalManager.m_State.ToString());
						}
					}
					else if (component7 != null)
					{
						component6 = component7.m_Parent.GetComponent<DomesticAnimalManager>();
						AnimalManager animalManager2 = null;
						if (!m_CareAnimalFlag)
						{
							ItemList itemList5 = component6.m_GrowItem;
							ItemList itemList6 = ItemList.NONE;
							switch (itemList5)
							{
							case ItemList.EGG:
								itemList6 = ItemList.WHEAT;
								break;
							case ItemList.HONEY:
								itemList6 = ItemList.ASTRAGALUS;
								break;
							case ItemList.MILK:
								itemList6 = ItemList.CORN;
								break;
							case ItemList.PORK:
								itemList6 = ItemList.CARROT;
								break;
							}
							m_AlreadyAimalCareFlag = CatController.IsAlreadyWorking(component6.gameObject);
							if (PlayerController.GetItemCount(itemList6) < 1)
							{
								UIController.OpenCautionDialogOfEmptyCrops(itemList6);
							}
							else if (PlayerController.GetFreeCatCount() < 1 && !m_AlreadyAimalCareFlag)
							{
								UIController.OpenCatEmptyDialog();
							}
							else
							{
								foreach (Transform item2 in component6.m_AnimalsObject.transform)
								{
									AnimalManager component16 = item2.GetComponent<AnimalManager>();
									if (component16 != null && component16.gameObject.activeSelf && component16.m_State == AnimalManager.AnimalState.NONE && component16.CheckType(itemList6.ToString()))
									{
										CreateUseItems(component16.transform, itemList6, new Vector3(1f, 3f, -1f));
										animalManager2 = component16;
										GoCat(animalManager2.name);
										break;
									}
								}
							}
							m_HitUI.transform.localPosition = new Vector3(-110f, 110f, -1f);
							m_HitUI.GetComponent<Animation>().Play("ReleaseObjectAnimation");
							if (animalManager2 != null)
							{
								Vector3 position4 = animalManager2.transform.position;
								Vector3 position5 = m_GameCamera.WorldToScreenPoint(position4);
								Vector3 vector3 = m_UICamera.ScreenToWorldPoint(position5);
								Vector3 position6 = new Vector3(vector3.x, vector3.y, -50f);
								UIController.GrowMeterActiveOn(animalManager2, position6, animalManager2.m_State.ToString());
							}
						}
					}
					else if (component8 != null)
					{
						if (component8.m_ExplorerState == ExplorerManager.ExplorerState.NONE && !component8.IsWorkingCat)
						{
							ItemList itemList7 = (ItemList)(int)Enum.Parse(typeof(ItemList), m_HitUI.transform.name);
							if (PlayerController.GetItemCount(itemList7) < 1)
							{
								UIController.OpenCautionDialogOfEmptyExplorerScoop(itemList7);
							}
							else if (PlayerController.GetFreeCatCount() < 1)
							{
								UIController.OpenCatEmptyDialog();
							}
							else
							{
								GoCat(m_HitObj.transform.name);
								component8.StartExploring(m_HitUI.transform.name);
								CreateUseItems(m_HitObj.transform, itemList7, new Vector3(0f, 3.5f, -7f));
							}
							UIController.ExplorerPopUpClose();
							m_HitUI.transform.localPosition = m_MoveUIBeganPos;
							m_HitUI.GetComponent<Animation>().Play("ReleaseObjectAnimation");
						}
						else if (component8.m_ExplorerState == ExplorerManager.ExplorerState.FINISH && Singleton<DialogManager>.I.ForefrontPanel == null)
						{
							component8.OnTap();
						}
						else if (component8.m_ExplorerState == ExplorerManager.ExplorerState.EXPLORING)
						{
							m_HitUI.transform.localPosition = m_MoveUIBeganPos;
							m_HitUI.GetComponent<Animation>().Play("ReleaseObjectAnimation");
							UIController.ExplorerPopUpClose();
						}
					}
				}
				else if (m_HitUI.transform.localPosition != m_MoveUIBeganPos)
				{
					m_HitUI.GetComponent<Animation>().Play("ReleaseObjectAnimation");
				}
			}
			if (m_SeedsFlag || m_IsFlowerBedSeed)
			{
				GoCat(m_HitObj.transform.name);
			}
			if (m_CareAnimalFlag)
			{
				GoCat(m_HitObj.transform.name);
				if (m_HitUI != null)
				{
					m_HitUI.transform.localPosition = new Vector3(-110f, 110f, -1f);
				}
				UIController.AnimalPopUpClose();
				if (m_LastHitAnimal != null)
				{
					AnimalManager component17 = m_LastHitAnimal.GetComponent<AnimalManager>();
					if (component17 != null)
					{
						Vector3 position7 = component17.transform.position;
						Vector3 position8 = m_GameCamera.WorldToScreenPoint(position7);
						Vector3 vector4 = m_UICamera.ScreenToWorldPoint(position8);
						Vector3 position9 = new Vector3(vector4.x, vector4.y, -50f);
						UIController.GrowMeterActiveOn(component17, position9, component17.m_State.ToString());
					}
					m_LastHitAnimal = null;
				}
			}
			m_UITouchFlag = false;
			m_MoveUIFlag = false;
			m_SeedsFlag = false;
			m_IsFlowerBedSeed = false;
			m_CutTreeFlag = false;
			m_CareAnimalFlag = false;
			if (m_OldHitUI != null)
			{
				ButtonCheck(m_OldHitUI, "Ended");
				m_OldHitUI = null;
			}
			if (m_HitUI != null)
			{
				foreach (Transform item3 in m_HitUI.transform)
				{
					if (item3 != null && item3.name == "Detail")
					{
						item3.gameObject.SetActive(false);
					}
				}
				m_HitUI = null;
			}
			m_TouchingFlag = false;
			break;
		}
	}

	public Vector3 CheckNearPoint(Vector3 touchPoint)
	{
		id = 0;
		touchPoint = new Vector3(touchPoint.x, touchPoint.y, 0f);
		Vector3 result = Vector3.zero;
		float num = float.MaxValue;
		for (int i = 0; i < MapController.m_MapGrid.Length; i++)
		{
			bool flag = false;
			int num2 = -1;
			Vector2Int coordinateByMapId = MapController.GetCoordinateByMapId(i);
			if (MapController.GetGrid(coordinateByMapId).m_ObjectType == -1005)
			{
				continue;
			}
			if (GetMovingObject() != null)
			{
				ObjectManager component = GetMovingObject().GetComponent<ObjectManager>();
				int num3 = component.EdgeLength() - 1;
				Vector2Int vector2Int = coordinateByMapId + new Vector2Int(-num3, num3);
				if (!MapController.Inside(vector2Int) || MapController.GetGrid(vector2Int).m_ObjectType == -1005)
				{
					continue;
				}
				num2 = MapController.GetMapId(coordinateByMapId);
			}
			float num4 = ((!(touchPoint.x < 0f) || num2 < 0 || num2 >= 1710) ? (touchPoint - MapController.m_MapGrid[i].m_MapPoint).sqrMagnitude : (touchPoint - MapController.m_MapGrid[num2].m_MapPoint).sqrMagnitude);
			if (num > num4)
			{
				num = num4;
				result = MapController.m_MapGrid[i].m_MapPoint;
				id = i;
			}
		}
		return result;
	}

	private void _PlayDecopartsTapAnime(GameObject obj)
	{
		Animation component = obj.GetComponent<Animation>();
		if (component == null || component.isPlaying)
		{
			return;
		}
		string[] array = new string[2] { "DecopartsTap", "DecopartsTap2" };
		string[] array2 = array;
		foreach (string animation in array2)
		{
			AnimationClip clip = component.GetClip(animation);
			if (!(clip == null))
			{
				component.Play(animation);
			}
		}
	}

	private void _TapDecoparts(ObjectManager obj)
	{
		DecopartsManager component = obj.GetComponent<DecopartsManager>();
		if (component != null)
		{
			if (component.CanUsing() && !component.IsPlayingAnimation())
			{
				CatController.GotoFreeCatToDecoparts(obj);
				if (component.IsAnimationEnable())
				{
					_PlayDecopartsTapAnime(obj.gameObject);
				}
			}
			component.TapAction();
		}
		else
		{
			_PlayDecopartsTapAnime(obj.gameObject);
		}
		DecoPond component2 = obj.GetComponent<DecoPond>();
		if (component2 != null)
		{
			component2.PlayRipple();
		}
	}

	public void CheckTouchObj()
	{
		m_FacilityTouchFlag = false;
		Ray ray = m_GameCamera.ScreenPointToRay(Input.mousePosition);
		if (CapsulePos1 == Vector3.zero)
		{
			CapsulePos1 = m_GameCamera.ScreenToWorldPoint(Input.mousePosition);
		}
		else
		{
			CapsulePos1 = CapsulePos2;
		}
		CapsulePos2 = m_GameCamera.ScreenToWorldPoint(Input.mousePosition);
		float radius = 1f / Mathf.Pow(m_PinchMax, 2f) * Mathf.Pow(m_GameCamera.orthographicSize, 2f);
		RaycastHit[] array = Physics.CapsuleCastAll(CapsulePos1, CapsulePos2, radius, ray.direction);
		for (int i = 0; i < array.Length; i++)
		{
			RaycastHit raycastHit = array[i];
			if (!(raycastHit.transform.tag == "GameObject") && !(raycastHit.transform.tag == "NonColorChangGameObject"))
			{
				continue;
			}
			FieldManager component = raycastHit.transform.GetComponent<FieldManager>();
			FlowerBedManager component2 = raycastHit.transform.GetComponent<FlowerBedManager>();
			ExplorerManager component3 = raycastHit.transform.GetComponent<ExplorerManager>();
			AnimalManager component4 = raycastHit.transform.GetComponent<AnimalManager>();
			if (component != null)
			{
				if ((raycastHit.transform.gameObject == m_HitObj || m_SeedsFlag) && raycastHit.transform.GetComponent<FieldManager>().m_State == FieldManager.FieldState.NONE)
				{
					m_SeedsFlag = true;
					if (m_HitUI != null)
					{
						string value = m_HitUI.transform.name;
						ItemList itemList = (ItemList)(int)Enum.Parse(typeof(ItemList), value);
						m_AlreadyFarmingFlag = CatController.IsAlreadyWorking(itemList);
						Transform transform = m_HitObj.transform.Find("Focus");
						if (transform != null)
						{
							transform.gameObject.SetActive(false);
						}
						if (PlayerController.GetItemCount(itemList) < 1 || (PlayerController.GetFreeCatCount() < 1 && !m_AlreadyFarmingFlag))
						{
							UIController.HarvestPopUpClose();
							if (PlayerController.GetItemCount(itemList) < 1 && !m_SeedsFlag)
							{
								UIController.OpenCautionDialogOfEmptyCrops(itemList);
								UIController.HarvestPopUpClose();
								m_HitUI.transform.localPosition = m_MoveUIBeganPos;
								if (m_HitUI.GetComponent<Animation>() != null && m_HitUI.GetComponent<Animation>()["ReleaseObjectAnimation"] != null)
								{
									m_HitUI.GetComponent<Animation>().Play("ReleaseObjectAnimation");
								}
								m_UITouchFlag = false;
								m_TouchableFlag = false;
								m_MoveUIFlag = false;
								m_SeedsFlag = false;
								if (m_HitUI != null)
								{
									m_HitUI = null;
								}
								if (!Property.release)
								{
									Debug.Log("Species is not enough!!");
								}
							}
							else if (PlayerController.GetFreeCatCount() < 1 && !m_AlreadyFarmingFlag)
							{
								UIController.OpenCatEmptyDialog();
								m_UITouchFlag = false;
								m_TouchableFlag = false;
								m_MoveUIFlag = false;
								if (!Property.release)
								{
									Debug.Log("Free cat is not enough!!");
								}
							}
							if (!m_SeedsFlag)
							{
								m_TouchableFlag = false;
							}
							break;
						}
						component.CheckType(m_HitUI.transform.name);
						UIController.HarvestPopUpPartActiveNon(m_HitUI.gameObject);
						CreateUseItems(raycastHit.transform, (ItemList)(int)Enum.Parse(typeof(ItemList), m_HitUI.name));
					}
				}
			}
			else if (component2 != null)
			{
				if ((raycastHit.transform.gameObject == m_HitObj || m_IsFlowerBedSeed) && raycastHit.transform.GetComponent<FlowerBedManager>().m_GrowState == FlowerBedManager.GrowState.NONE)
				{
					m_IsFlowerBedSeed = true;
					if (m_HitUI != null)
					{
						ItemList itemList2 = (ItemList)(int)Enum.Parse(typeof(ItemList), m_HitUI.transform.name);
						m_AlreadyFarmingFlag = CatController.IsAlreadyWorking(itemList2);
						Transform transform2 = m_HitObj.transform.Find("Focus");
						if (transform2 != null)
						{
							transform2.gameObject.SetActive(false);
						}
						if (PlayerController.GetItemCount(itemList2) < 1 || (PlayerController.GetFreeCatCount() < 1 && !m_AlreadyFarmingFlag))
						{
							UIController.FlowerBedPopUpClose();
							if (PlayerController.GetItemCount(itemList2) < 1 && !m_IsFlowerBedSeed)
							{
								UIController.OpenCautionDialogOfEmptyFlowerSeed(itemList2);
								UIController.FlowerBedPopUpClose();
								m_HitUI.transform.localPosition = m_MoveUIBeganPos;
								if (m_HitUI.GetComponent<Animation>() != null && m_HitUI.GetComponent<Animation>()["ReleaseObjectAnimation"] != null)
								{
									m_HitUI.GetComponent<Animation>().Play("ReleaseObjectAnimation");
								}
								m_UITouchFlag = false;
								m_TouchableFlag = false;
								m_MoveUIFlag = false;
								m_IsFlowerBedSeed = false;
								if (m_HitUI != null)
								{
									m_HitUI = null;
								}
								if (!Property.release)
								{
									Debug.Log("Species is not enough!!");
								}
							}
							else if (PlayerController.GetFreeCatCount() < 1 && !m_AlreadyFarmingFlag)
							{
								UIController.OpenCatEmptyDialog();
								m_UITouchFlag = false;
								m_TouchableFlag = false;
								m_MoveUIFlag = false;
								if (!Property.release)
								{
									Debug.Log("Free cat is not enough!!");
								}
							}
							if (!m_IsFlowerBedSeed)
							{
								m_TouchableFlag = false;
							}
							break;
						}
						component2.PlantFlowerSeed(m_HitUI.transform.name);
						UIController.FlowerBedPopUpPartActiveNon(m_HitUI.gameObject);
						CreateUseItems(raycastHit.transform, (ItemList)(int)Enum.Parse(typeof(ItemList), m_HitUI.name), new Vector3(0f, 3.5f, -7f));
					}
				}
			}
			else if (component4 != null)
			{
				if (component4.m_State == AnimalManager.AnimalState.NONE && m_HitUI.transform.name != "WateringCan" && m_HitUI != null && m_HitUI.transform.parent == UIController.sInstance.m_AnimalPopUp.transform)
				{
					exSprite component5 = m_HitUI.GetComponent<exSprite>();
					ItemList itemFromSpriteName = SpriteUtility.GetItemFromSpriteName(component5.textureName);
					AnimalPopUp component6 = m_HitUI.transform.parent.GetComponent<AnimalPopUp>();
					DomesticAnimalManager component7 = raycastHit.transform.parent.parent.GetComponent<DomesticAnimalManager>();
					if (component4.CheckAnimal(itemFromSpriteName.ToString()) && component7 != null && component6.IsSameObject(component7))
					{
						m_AlreadyAimalCareFlag = CatController.IsAlreadyWorking(component4.m_Parent.gameObject);
						if (PlayerController.GetItemCount(itemFromSpriteName) < 1 || (PlayerController.GetFreeCatCount() < 1 && !m_AlreadyAimalCareFlag))
						{
							UIController.AnimalPopUpClose();
							if (PlayerController.GetItemCount(itemFromSpriteName) < 1)
							{
								UIController.OpenCautionDialogOfEmptyCrops(itemFromSpriteName);
								UIController.AnimalPopUpClose();
								m_HitUI.transform.localPosition = m_MoveUIBeganPos;
								m_HitUI.GetComponent<Animation>().Play("ReleaseObjectAnimation");
								m_UITouchFlag = false;
								m_TouchableFlag = false;
								m_MoveUIFlag = false;
								if (m_HitUI != null)
								{
									m_HitUI = null;
								}
								if (!Property.release)
								{
									Debug.Log("Species is not enough!!");
								}
							}
							else if (PlayerController.GetFreeCatCount() < 1 && !m_AlreadyAimalCareFlag)
							{
								UIController.OpenCatEmptyDialog();
								UIController.AnimalPopUpClose();
								m_HitUI.transform.localPosition = m_MoveUIBeganPos;
								m_HitUI.GetComponent<Animation>().Play("ReleaseObjectAnimation");
								m_UITouchFlag = false;
								m_TouchableFlag = false;
								m_MoveUIFlag = false;
								if (m_HitUI != null)
								{
									m_HitUI = null;
								}
								if (!Property.release)
								{
									Debug.Log("Free cat is not enough!!");
								}
							}
							m_TouchableFlag = false;
							break;
						}
						string value2 = itemFromSpriteName.ToString();
						if (raycastHit.transform.GetComponent<AnimalManager>().CheckType(value2))
						{
							m_CareAnimalFlag = true;
							CreateUseItems(raycastHit.transform, (ItemList)(int)Enum.Parse(typeof(ItemList), value2), new Vector3(1f, 3f, -1f));
							UIController.AnimalPopUpPartActiveNon(m_HitUI);
							m_LastHitAnimal = raycastHit.transform.gameObject;
						}
					}
				}
			}
			else if (component3 != null)
			{
				if (raycastHit.transform.gameObject == m_HitObj && raycastHit.transform.GetComponent<ExplorerManager>().m_ExplorerState == ExplorerManager.ExplorerState.NONE && !component3.IsWorkingCat && m_HitUI != null)
				{
					ItemList itemList3 = (ItemList)(int)Enum.Parse(typeof(ItemList), m_HitUI.transform.name);
					if (PlayerController.GetItemCount(itemList3) < 1 || PlayerController.GetFreeCatCount() < 1)
					{
						UIController.ExplorerPopUpClose();
						if (PlayerController.GetItemCount(itemList3) < 1)
						{
							UIController.OpenCautionDialogOfEmptyExplorerScoop(itemList3);
							UIController.ExplorerPopUpClose();
							m_HitUI.transform.localPosition = m_MoveUIBeganPos;
							if (m_HitUI.GetComponent<Animation>() != null && m_HitUI.GetComponent<Animation>()["ReleaseObjectAnimation"] != null)
							{
								m_HitUI.GetComponent<Animation>().Play("ReleaseObjectAnimation");
							}
							m_UITouchFlag = false;
							m_TouchableFlag = false;
							m_MoveUIFlag = false;
							if (m_HitUI != null)
							{
								m_HitUI = null;
							}
							if (!Property.release)
							{
								Debug.Log("Species is not enough!!");
							}
						}
						else if (PlayerController.GetFreeCatCount() < 1)
						{
							UIController.OpenCatEmptyDialog();
							m_UITouchFlag = false;
							m_TouchableFlag = false;
							m_MoveUIFlag = false;
							if (!Property.release)
							{
								Debug.Log("Free cat is not enough!!");
							}
						}
						break;
					}
					component3.StartExploring(m_HitUI.transform.name);
					UIController.ExplorerPopUpPartActiveNon(m_HitUI.gameObject);
					CreateUseItems(raycastHit.transform, (ItemList)(int)Enum.Parse(typeof(ItemList), m_HitUI.name), new Vector3(0f, 3.5f, -7f));
				}
			}
			else
			{
				if (m_HitUI.transform.name == "FRUITBASKET")
				{
					TreeManager component8 = m_HitObj.GetComponent<TreeManager>();
					for (int j = 0; j < 8; j++)
					{
						if (raycastHit.transform.name == "Fruit_" + j)
						{
							FruitManager component9 = raycastHit.transform.GetComponent<FruitManager>();
							if (component9 != null && component8 != null)
							{
								m_FruitTouchFlag = true;
								component9.FruitCut();
								component8.CheckFruit();
								UIController.TreePopUpPartActiveNon(m_HitUI);
							}
						}
					}
				}
				if (raycastHit.transform.gameObject == m_HitObj)
				{
					m_FacilityTouchFlag = true;
					m_FacilityTouchObj = m_HitObj;
				}
			}
			if (m_HitUI.transform.name == "PICKAX" && m_HitObj == raycastHit.transform.gameObject)
			{
				RockManager component10 = raycastHit.transform.GetComponent<RockManager>();
				if (component10 != null && component10.GetState() == RockManager.RockState.NONE)
				{
					if (PlayerController.GetItemCount(ItemList.PICKAX) > 0 && PlayerController.GetFreeCatCount() > 0)
					{
						PlayerController.AddItemCount(ItemList.PICKAX, -1);
						component10.SetDestroy();
						GoCat(component10.name);
						CreateUseTool(raycastHit.transform, "pickax");
						m_HitUI.GetComponent<Animation>().Play("ReleaseObjectAnimation");
						m_HitUI.transform.localPosition = m_MoveUIBeganPos;
						UIController.PickaxPopUpClose();
					}
					else if (PlayerController.GetItemCount(ItemList.PICKAX) < 1)
					{
						Dictionary<string, int> dictionary = new Dictionary<string, int>();
						dictionary.Add("ItemId", 37);
						Dictionary<string, int> data = dictionary;
						UIController.OpenCautionDialog(CautionDialog.CautionType.SHORTAGE_TOOL, data);
						m_UITouchFlag = false;
						m_TouchableFlag = false;
						m_MoveUIFlag = false;
						m_HitUI.GetComponent<Animation>().Play("ReleaseObjectAnimation");
						m_HitUI.transform.localPosition = m_MoveUIBeganPos;
						UIController.PickaxPopUpClose();
					}
					else if (PlayerController.GetFreeCatCount() < 1)
					{
						UIController.OpenCatEmptyDialog();
						m_HitUI.transform.localPosition = m_MoveUIBeganPos;
						m_HitUI.GetComponent<Animation>().Play("ReleaseObjectAnimation");
						m_UITouchFlag = false;
						m_TouchableFlag = false;
						m_MoveUIFlag = false;
						UIController.PickaxPopUpClose();
						if (m_HitUI != null)
						{
							m_HitUI = null;
						}
						if (!Property.release)
						{
							Debug.Log("Free cat is not enough!!");
						}
					}
				}
			}
			if (m_HitUI.transform.name == "AX" && m_HitObj == raycastHit.transform.gameObject && !m_CutTreeFlag)
			{
				m_CutTreeFlag = true;
				TreeManager component11 = raycastHit.transform.GetComponent<TreeManager>();
				ObstacleTreeManager component12 = raycastHit.transform.GetComponent<ObstacleTreeManager>();
				if (PlayerController.GetItemCount(ItemList.AX) > 0 && PlayerController.GetFreeCatCount() > 0)
				{
					if (component11 != null && raycastHit.transform.gameObject == m_HitObj)
					{
						if (component11.m_State == TreeManager.TreeState.DIE)
						{
							component11.m_State = TreeManager.TreeState.NONE;
							MeshCollider component13 = component11.GetComponent<MeshCollider>();
							if (component13 != null)
							{
								component13.enabled = false;
								exCollisionHelper component14 = component11.GetComponent<exCollisionHelper>();
								if (component14 != null)
								{
									component14.autoResizeCollision = false;
								}
							}
							GoCat("TREEDESTROY");
							CreateUseItems(component11.transform, ItemList.AX);
							PlayerController.AddItemCount(ItemList.AX, -1);
							m_HitUI.GetComponent<Animation>().Play("ReleaseObjectAnimation");
							m_HitUI.transform.localPosition = m_MoveUIBeganPos;
							UIController.AXPopUpClose();
						}
					}
					else if (component11 == null && component12 != null)
					{
						MeshCollider component15 = component12.GetComponent<MeshCollider>();
						if (component15 != null && component15.enabled)
						{
							component15.enabled = false;
							exCollisionHelper component16 = component12.GetComponent<exCollisionHelper>();
							if (component16 != null)
							{
								component16.autoResizeCollision = false;
							}
							CreateUseItems(component12.transform, ItemList.AX);
							PlayerController.AddItemCount(ItemList.AX, -1);
							GoCat("TREEDESTROY");
							m_HitUI.GetComponent<Animation>().Play("ReleaseObjectAnimation");
							m_HitUI.transform.localPosition = m_MoveUIBeganPos;
							UIController.AXPopUpClose();
						}
					}
				}
				else if (PlayerController.GetItemCount(ItemList.AX) < 1)
				{
					Dictionary<string, int> dictionary = new Dictionary<string, int>();
					dictionary.Add("ItemId", 36);
					Dictionary<string, int> data2 = dictionary;
					UIController.OpenCautionDialog(CautionDialog.CautionType.SHORTAGE_TOOL, data2);
					m_UITouchFlag = false;
					m_TouchableFlag = false;
					m_MoveUIFlag = false;
					m_HitUI.GetComponent<Animation>().Play("ReleaseObjectAnimation");
					m_HitUI.transform.localPosition = m_MoveUIBeganPos;
					UIController.AXPopUpClose();
				}
				else if (PlayerController.GetFreeCatCount() < 1)
				{
					UIController.OpenCatEmptyDialog();
					m_HitUI.transform.localPosition = m_MoveUIBeganPos;
					m_HitUI.GetComponent<Animation>().Play("ReleaseObjectAnimation");
					m_UITouchFlag = false;
					m_TouchableFlag = false;
					m_MoveUIFlag = false;
					UIController.AXPopUpClose();
					if (m_HitUI != null)
					{
						m_HitUI = null;
					}
					if (!Property.release)
					{
						Debug.Log("Free cat is not enough!!");
					}
				}
			}
			if (!(m_HitUI.transform.name == "WateringCan") || !(m_HitObj == raycastHit.transform.gameObject))
			{
				continue;
			}
			TreeManager component17 = raycastHit.transform.GetComponent<TreeManager>();
			if (PlayerController.GetFreeCatCount() > 0 || (component17 != null && CatController.IsAlreadyWorking(component17.m_GrowItem)))
			{
				if (component17 != null && raycastHit.transform.gameObject == m_HitObj && (component17.m_State == TreeManager.TreeState.WAIT || component17.m_State == TreeManager.TreeState.NONE))
				{
					component17.SetGrowStart();
					m_HitUI.GetComponent<Animation>().Play("ReleaseObjectAnimation");
					m_HitUI.transform.localPosition = m_MoveUIBeganPos;
					UIController.TreePopUpClose();
				}
				continue;
			}
			UIController.OpenCatEmptyDialog();
			m_HitUI.transform.localPosition = m_MoveUIBeganPos;
			m_HitUI.GetComponent<Animation>().Play("ReleaseObjectAnimation");
			m_UITouchFlag = false;
			m_TouchableFlag = false;
			m_MoveUIFlag = false;
			UIController.TreePopUpClose();
			if (m_HitUI != null)
			{
				m_HitUI = null;
			}
			if (!Property.release)
			{
				Debug.Log("Free cat is not enough!!");
			}
		}
	}

	public void ResetUITouchFlags()
	{
		m_UITouchFlag = false;
		m_TouchableFlag = false;
		m_MoveUIFlag = false;
	}

	public void ButtonCheck(GameObject hitObj, string touchType)
	{
		ButtonManager component = hitObj.GetComponent<ButtonManager>();
		if (!(component != null))
		{
			return;
		}
		switch (touchType)
		{
		case "Began":
			if (component.MethodToInvoke != null)
			{
				component.OnTouchBeganCallBack();
			}
			component.StartAnimation("Press");
			break;
		case "Moved":
			if (component.MethodToMoved != null)
			{
				component.OnTouchMoveCallBack();
			}
			component.StartAnimation("Release");
			break;
		case "Ended":
			if (component.MethodToEnded != null)
			{
				component.OnTouchEndCallBack();
			}
			component.StartAnimation("Release");
			break;
		case "EndedObj":
			if (component.MethodToEnded != null)
			{
				component.OnTouchEndCallBack();
			}
			break;
		}
	}

	public bool TextureAlphaCheck(RaycastHit hitObj)
	{
		BoxCollider boxCollider = hitObj.collider as BoxCollider;
		if (boxCollider != null)
		{
			return true;
		}
		return _IsTouchObject(hitObj);
	}

	private bool _IsTouchObject(RaycastHit hit)
	{
		if (hit.transform.GetComponent<ObjectManager>() == null)
		{
			return false;
		}
		exSprite component = hit.transform.GetComponent<exSprite>();
		if (component == null)
		{
			return false;
		}
		MeshCollider component2 = hit.transform.GetComponent<MeshCollider>();
		if (component2 != null && !component2.enabled)
		{
			return false;
		}
		if (hit.transform.GetComponent<FieldManager>() != null)
        {
            Vector3 p = hit.transform.InverseTransformPoint(hit.point);
            return Mathf.Abs(p.x)*0.5f + Mathf.Abs(p.y-1f) <= 1.04f;
        }
        if (component.atlas != null && component.atlas.touchTexture != null)
		{
			Texture2D touchTexture = component.atlas.touchTexture;
			Vector2 textureCoord = hit.textureCoord;
			int x = Mathf.Clamp(Mathf.RoundToInt((float)touchTexture.width * textureCoord.x), 0, touchTexture.width - 1);
			int y = Mathf.Clamp(Mathf.RoundToInt((float)touchTexture.height * textureCoord.y), 0, touchTexture.height - 1);
			return touchTexture.GetPixel(x, y).a != 0f;
		}
		Renderer component3 = component.GetComponent<Renderer>();
		if (component3 != null && component3.sharedMaterial != null)
		{
			Texture mainTexture = component3.sharedMaterial.mainTexture;
			if (mainTexture != null && mainTexture is RenderTexture)
			{
				RenderTexture active = RenderTexture.active;
				Texture2D texture2D = new Texture2D(1, 1, TextureFormat.ARGB32, false);
				RenderTexture.active = mainTexture as RenderTexture;
				Vector2 textureCoord2 = hit.textureCoord;
				int num = Mathf.Clamp(Mathf.RoundToInt((float)mainTexture.width * textureCoord2.x), 0, mainTexture.width - 1);
				int num2 = Mathf.Clamp(Mathf.RoundToInt((float)mainTexture.height * textureCoord2.y), 0, mainTexture.height - 1);
				texture2D.ReadPixels(new Rect(num, num2, 1f, 1f), 0, 0);
				bool result = texture2D.GetPixel(0, 0).a > 0f;
				UnityEngine.Object.DestroyImmediate(texture2D);
				RenderTexture.active = active;
				return result;
			}
		}
		return false;
	}

	public bool UnImportantBoxColliderCheck(RaycastHit hitObj, RaycastHit[] hitObjects)
	{
		if (hitObjects == null)
		{
			return true;
		}
		switch (hitObj.transform.name)
		{
		case "Bg_Wavegradetion":
		case "BushCollider":
		{
			bool flag = false;
			foreach (RaycastHit raycastHit in hitObjects)
			{
				if (raycastHit.transform.GetComponent<MeshCollider>() != null)
				{
					flag = true;
					break;
				}
			}
			if (hitObjects.Length > 1 && flag)
			{
				return false;
			}
			return true;
		}
		default:
			return true;
		}
	}

	public void ItemDisposition(GameObject item, bool purchaseFlag, bool ruby)
	{
		int num = 0;
		m_MovingObjFlag = false;
		m_MovingModeFlag = true;
		m_OthersTouchFlag = false;
		m_ObjTouchFlag = false;
		if (purchaseFlag)
		{
			m_PurchaseFlag = true;
			m_RepositFlag = false;
		}
		else
		{
			m_PurchaseFlag = false;
			m_RepositFlag = true;
		}
		m_RubyPurchaseFlag = ruby;
		m_RubyPurchaseOKFlag = false;
		m_HitObj = item;
		m_MovingObjInfo = item;
		exSprite component = m_HitObj.GetComponent<exSprite>();
		ObjectManager component2 = m_HitObj.GetComponent<ObjectManager>();
		if (component2 != null)
		{
			component2.m_IsBlink = true;
			ObjectManager.m_MovingObject = component2;
			int num2 = -1;
			if (component2.m_SideDiamond == 1)
			{
				num2 = 1;
			}
			else if (component2.m_SideDiamond == 4)
			{
				num2 = 2;
			}
			else if (component2.m_SideDiamond == 9)
			{
				num2 = 3;
			}
			else if (component2.m_SideDiamond == 16)
			{
				num2 = 4;
			}
			else
			{
				Debug.LogError(component2.name + "'s sideDiamond is invalid. " + component2.m_SideDiamond);
			}
			if (num2 != -1 && MapController.IsSpaced(component2.m_MapId, num2, component2))
			{
				component2.TapWhite();
				component2.m_BlinkColorFlag = false;
				m_CanPutFlag = true;
			}
			else
			{
				component2.TapRed();
				component2.m_BlinkColorFlag = true;
				m_CanPutFlag = false;
			}
			int mapid;
			if (!ForceDispositionManager.IsForceDisposition(component2, out mapid))
			{
				OpenObjectMoveAssist(component2.transform.position, component2.m_SideDiamond, component2.gameObject, m_PurchaseFlag);
				ColliderChange(component2, true);
			}
			else
			{
				component2.m_MapId = mapid;
				m_PurchaseFlag = true;
				sInstance.MovingModeEnd(true);
			}
		}
	}

	public void GoCat(string type)
	{
		switch (type)
		{
		case "BUILDING":
			CatController.Build(m_HitObj);
			break;
		case "ROCK":
		case "ROCKSTAR":
			CatController.RockDestroy(m_HitObj);
			break;
		case "TREEDESTROY":
			CatController.TreeDestroy(m_HitObj);
			break;
		case "FEEDMILL":
		case "BAKERY":
		case "DAIRY":
		case "FRYER":
		case "SMOKING":
		case "GRILL":
		case "BLENDER":
		case "POT":
		case "ICECREAMMAKER":
		case "KITCHEN":
		case "CAKEOVEN":
		case "TOFUFACTORY":
		case "STEAMER":
		case "HAMBURGERSHOP":
		case "PANCAKESHOP":
		case "SMOOTHIE":
		case "FISHBAITFACTORY":
		case "BREADFACTORY":
		case "BBQGRILL":
		case "SUSHISHOP":
		case "SANDWICHFACTORY":
		case "ODENSTAND":
		case "CHOCOLATEFACTORY":
		case "FLORIST":
		case "SCOOPFACTORY":
		case "JEWELRYSTUDIO":
		case "RYOTEI":
			CatController.Facility(m_HitObj);
			break;
		case "CHICKEN":
		case "BEE":
		case "COW":
		case "PIG":
		{
			AnimalManager component = m_HitObj.GetComponent<AnimalManager>();
			ObjectManager objectManager = null;
			objectManager = ((!(component != null)) ? m_HitObj.GetComponent<ObjectManager>() : component.m_Parent.transform.GetComponent<ObjectManager>());
			if (objectManager != null)
			{
				CatController.CareAnimal(objectManager.gameObject);
			}
			break;
		}
		case "CHICKENCOOP":
		case "APIARY":
		case "COWPASTURE":
		case "PIGPEN":
			CatController.CareAnimal(m_HitObj);
			break;
		}
		TutorialController.OnGoCat(type);
	}

	public bool IsHittingUI(string name)
	{
		if (m_OldHitUI != null)
		{
			Debug.Log("m_OldHitUI:" + m_OldHitUI);
			return name == m_OldHitUI.name;
		}
		return false;
	}

	public void SetUITouch(bool flag)
	{
		m_UITouchFlag = flag;
	}

	public bool IsUITouch()
	{
		return m_UITouchFlag;
	}

	public void SetPushDisideButton(bool flag)
	{
		m_PushDisideButtonFlag = flag;
	}

	public bool GetPushDisideButton()
	{
		return m_PushDisideButtonFlag;
	}

	public void SetPurchaseFlag(bool flag)
	{
		m_PurchaseFlag = flag;
	}

	public bool GetPurchaseFlag()
	{
		return m_PurchaseFlag;
	}

	public void SetRepositFlag(bool flag)
	{
		m_RepositFlag = flag;
	}

	public bool GetRepositFlag()
	{
		return m_RepositFlag;
	}

	public GameObject GetMovingObject()
	{
		return sInstance.m_MovingObjInfo;
	}

	public void SetMovingObject(GameObject gameobject)
	{
		sInstance.m_MovingObjInfo = gameobject;
	}

	public void CreateFieldCaution(Transform hitObj, string text, Color color, int iconCount)
	{
		foreach (Transform item in GameController.sInstance.m_GameTextBox.transform)
		{
			UnityEngine.Object.Destroy(item.gameObject);
		}
		GameObject gameObject = UnityEngine.Object.Instantiate(m_FieldCautionText);
		gameObject.transform.parent = GameController.sInstance.m_GameTextBox.transform;
		gameObject.transform.position = hitObj.position + new Vector3(0f, 0f, -100f);
		gameObject.GetComponent<FieldText>().SetParam(text, color, iconCount, gameObject.transform.position);
	}

	public void CreateFieldCaution(Transform hitObj, string text, Color color, int iconCount, Vector3 textPos)
	{
		foreach (Transform item in GameController.sInstance.m_GameTextBox.transform)
		{
			UnityEngine.Object.Destroy(item.gameObject);
		}
		GameObject gameObject = UnityEngine.Object.Instantiate(m_FieldCautionText);
		gameObject.transform.parent = GameController.sInstance.m_GameTextBox.transform;
		gameObject.transform.position = new Vector3(textPos.x, textPos.y, hitObj.position.z + 1f);
		gameObject.GetComponent<FieldText>().SetParam(text, color, iconCount, gameObject.transform.position);
	}

	public void CreateUICaution(Transform parentObj, string text, Color color, Vector3 startPos)
	{
		foreach (Transform item in GameController.sInstance.m_UICautionTextBox.transform)
		{
			UnityEngine.Object.Destroy(item.gameObject);
		}
		GameObject gameObject = UnityEngine.Object.Instantiate(m_UICautionText);
		gameObject.transform.parent = GameController.sInstance.m_UICautionTextBox.transform;
		gameObject.transform.position = parentObj.position + new Vector3(0f, 0f, -50f) + startPos;
		gameObject.GetComponent<UICautionText>().SetParam(text, color, gameObject.transform.position);
	}

	private void CreateRipple(Transform hitObj, Vector3 pos, bool sound = true)
	{
		if (sound)
		{
			EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.Ripple);
		}
		GameObject gameObject = UnityEngine.Object.Instantiate(m_Ripple);
		gameObject.transform.parent = hitObj;
		float z = ((!(hitObj != null)) ? pos.z : hitObj.position.z) - 1f;
		gameObject.transform.position = new Vector3(pos.x, pos.y, z);
	}

	public static void CreateRipple(Vector3 pos, bool sound = true)
	{
		sInstance.CreateRipple(null, pos, sound);
	}

	public static void CreateUseItems(Transform hitObj, ItemList itemName, Vector3? pos = null)
	{
		Vector3 pos2 = hitObj.position + ((!pos.HasValue) ? new Vector3(0f, 3.5f, -2f) : pos.Value);
		UseItemAnimation useItemAnimation = UseItemAnimation.Instantiate(sInstance.m_UseItemSprite.GetComponent<UseItemAnimation>(), itemName, pos2);
		useItemAnimation.transform.parent = hitObj;
	}

	private void CreateUseTool(Transform hitObj, string toolName, Vector3? pos = null)
	{
		ItemList item = ((!(toolName == "pickax")) ? ItemList.AX : ItemList.PICKAX);
		Vector3 pos2 = hitObj.position + ((!pos.HasValue) ? new Vector3(0f, 3.5f, -2f) : pos.Value);
		UseItemAnimation useItemAnimation = UseItemAnimation.Instantiate(m_UseItemSprite.GetComponent<UseItemAnimation>(), item, pos2);
		useItemAnimation.transform.parent = hitObj;
	}

	public static bool GetTouchingFlag()
	{
		if (sInstance == null)
		{
			return false;
		}
		return sInstance.m_TouchingFlag;
	}

	public static void SetMovingModeFlag(bool flag)
	{
		sInstance.m_MovingModeFlag = flag;
	}

	public static bool GetMovingModeFlag()
	{
		if (sInstance == null)
		{
			return false;
		}
		return sInstance.m_MovingModeFlag;
	}

	private IEnumerator CreateUseItemCoroutine(List<UseItems> useItemList)
	{
		foreach (UseItems useItem in useItemList)
		{
			CreateUseItems(useItem.Obj, useItem.Item);
			yield return new WaitForSeconds(0.5f);
		}
	}

	private void OpenObjectMoveAssist(Vector3 position, int sideDiamond, GameObject targetObj, bool purchaseFlag)
	{
		TutorialController.OnOpenObjectMoveAssist(targetObj);
		sInstance.m_ObjectMoveAssist.transform.position = new Vector3(position.x, position.y, position.z);
		sInstance.m_ObjectMoveAssist.gameObject.SetActive(true);
		int[] array = new int[4] { 1, 4, 9, 16 };
		for (int i = 0; i < array.Length; i++)
		{
			Transform transform = sInstance.m_ObjectMoveAssist.transform.Find("Arrow" + array[i]);
			if (transform != null)
			{
				if (array[i] == sideDiamond)
				{
					transform.gameObject.SetActive(true);
				}
				else
				{
					transform.gameObject.SetActive(false);
				}
			}
		}
		sInstance.m_ObjectMoveAssist.GetComponent<Animation>().Play("OpenPopUp");
		m_ObjectMoveAssist.ColorChange(m_CanPutFlag);
		UIController.OpenObjectMoveAssistButtons(position, sideDiamond, targetObj, purchaseFlag);
	}

	private void MoveObjectMoveAssist(Vector3 position)
	{
		sInstance.m_ObjectMoveAssist.transform.position = new Vector3(position.x, position.y, position.z);
		m_ObjectMoveAssist.ColorChange(m_CanPutFlag);
		UIController.MoveObjectMoveAssistButtons(position);
	}

	public void CloseObjectMoveAssist()
	{
		sInstance.m_ObjectMoveAssist.gameObject.SetActive(false);
		UIController.CloseObjectMoveAssistButtons();
	}

	public void PushDecideButton()
	{
		sInstance.m_UITouchFlag = false;
	}

	public void MovingModeEnd(bool forceDecide = false)
	{
		ObjectManager objectManager = null;
		if (!m_MovingModeFlag)
		{
			return;
		}
		m_MovingObjFlag = false;
		if (m_PushDisideButtonFlag)
		{
			m_OthersTouchFlag = false;
		}
		if (!forceDecide && (!m_OthersTouchFlag || !AssistButtons.sInstance.m_DecideButton.activeSelf) && !m_PushDisideButtonFlag)
		{
			return;
		}
		objectManager = m_MovingObjInfo.GetComponent<ObjectManager>();
		if (m_CanPutFlag || forceDecide)
		{
			if ((m_RubyPurchaseFlag || m_PurchaseFlag) && m_OthersTouchFlag)
			{
				return;
			}
			if (m_RubyPurchaseFlag && !m_RubyPurchaseOKFlag && !m_RubyPurchaseTransmitting)
			{
				if (objectManager != null)
				{
					m_RubyPurchaseTransmitting = true;
					if (objectManager.m_Item == ItemList.CHICKENCOOP || objectManager.m_Item == ItemList.APIARY || objectManager.m_Item == ItemList.COWPASTURE || objectManager.m_Item == ItemList.PIGPEN)
					{
						WebRequest.sInstance.CheckRuby(UseRubyType.extend_animalbox.ToString(), GameController.GetRubyPriceAfterFixed((ItemList)objectManager.m_ObjectType).ToString(), (ItemList)objectManager.m_ObjectType);
					}
					else
					{
						WebRequest.sInstance.CheckRuby(UseRubyType.shopitem_decoparts.ToString(), GameController.GetRubyPriceAfterFixed((ItemList)objectManager.m_ObjectType).ToString(), (ItemList)objectManager.m_ObjectType);
					}
					return;
				}
			}
			else
			{
				if (m_RubyPurchaseFlag && !m_RubyPurchaseOKFlag && m_RubyPurchaseTransmitting)
				{
					return;
				}
				if (m_RubyPurchaseFlag && m_RubyPurchaseOKFlag && !m_RubyPurchaseTransmitting)
				{
					switch ((ItemList)objectManager.m_ObjectType)
					{
					case ItemList.CHICKENCOOP:
					case ItemList.APIARY:
					case ItemList.COWPASTURE:
					case ItemList.PIGPEN:
						CreateParticle(m_MovingObjInfo);
						break;
					default:
						CatController.GotoFreeCatToDecoparts(objectManager, true);
						break;
					}
				}
			}
			objectManager.SetOnMap(objectManager.m_MapId);
			bool flag = true;
			if (m_PurchaseFlag)
			{
				int eventId = GameController.GetEventId((ItemList)objectManager.m_ObjectType);
				if (0 < eventId)
				{
					int eventCurrencyPrice = GameController.GetEventCurrencyPrice((ItemList)objectManager.m_ObjectType);
					switch (eventId)
					{
					case 1:
						if (EventController.HasEventCurrency(eventId, -eventCurrencyPrice))
						{
							EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.Casher);
							EventController.AddEventCurrency(eventId, -eventCurrencyPrice);
							UIController.SetEventCurrency(eventId);
							CreateParticle(m_MovingObjInfo);
							WebRequest.sInstance.sendUseEventCurrencyActionLog(eventId, objectManager.m_ObjectType, eventCurrencyPrice, EventController.GetEventCurrency(eventId));
						}
						else
						{
							Dictionary<string, int> dictionary3 = new Dictionary<string, int>();
							dictionary3.Add("LostMoney", Mathf.Abs(EventController.GetEventCurrency(eventId) - eventCurrencyPrice));
							UIController.OpenCautionDialog(CautionDialog.CautionType.SHORTAGE_EVENT_CURRENCY, dictionary3);
							UnityEngine.Object.Destroy(objectManager.gameObject);
							UIController.CloseObjectMoveAssistButtons();
							flag = false;
						}
						break;
					case 2:
						if (PlayerController.GetItemCount(ItemList.PEARFUNASSYI) >= eventCurrencyPrice)
						{
							EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.Casher);
							PlayerController.AddItemCount(ItemList.PEARFUNASSYI, -eventCurrencyPrice);
							UIController.SetEventCurrency(eventId);
							CreateParticle(m_MovingObjInfo);
							WebRequest.sInstance.sendUseEventCurrencyActionLog(eventId, objectManager.m_ObjectType, PlayerController.GetItemCount(ItemList.PEARFUNASSYI), PlayerController.GetItemCount(ItemList.PEARFUNASSYITOTAL));
							WebRequest.sInstance.SendEventCurrencyStatus(eventId, objectManager.m_ObjectType, PlayerController.GetItemCount(ItemList.PEARFUNASSYI), PlayerController.GetItemCount(ItemList.PEARFUNASSYITOTAL));
						}
						else
						{
							Dictionary<string, int> dictionary2 = new Dictionary<string, int>();
							dictionary2.Add("LostMoney", Mathf.Abs(PlayerController.GetItemCount(ItemList.PEARFUNASSYI) - eventCurrencyPrice));
							UIController.OpenCautionDialog(CautionDialog.CautionType.SHORTAGE_EVENT_CURRENCY, dictionary2);
							UnityEngine.Object.Destroy(objectManager.gameObject);
							UIController.CloseObjectMoveAssistButtons();
							flag = false;
						}
						break;
					case 3:
						if (PlayerController.GetItemCount(ItemList.PKIDSCOIN) >= eventCurrencyPrice)
						{
							EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.Casher);
							UIController.UpdateLastEventCurrency(eventId);
							PlayerController.AddItemCount(ItemList.PKIDSCOIN, -eventCurrencyPrice);
							UIController.SetEventCurrency(eventId);
							CreateParticle(m_MovingObjInfo);
							WebRequest.sInstance.sendUseEventCurrencyActionLog(eventId, objectManager.m_ObjectType, PlayerController.GetItemCount(ItemList.PKIDSCOIN), PlayerController.GetItemCount(ItemList.PKIDSCOINTOTAL));
							WebRequest.sInstance.SendEventCurrencyStatus(eventId, objectManager.m_ObjectType, PlayerController.GetItemCount(ItemList.PKIDSCOIN), PlayerController.GetItemCount(ItemList.PKIDSCOINTOTAL));
						}
						else
						{
							Dictionary<string, int> dictionary = new Dictionary<string, int>();
							dictionary.Add("LostMoney", Mathf.Abs(PlayerController.GetItemCount(ItemList.PKIDSCOIN) - eventCurrencyPrice));
							UIController.OpenCautionDialog(CautionDialog.CautionType.SHORTAGE_EVENT_CURRENCY, dictionary);
							UnityEngine.Object.Destroy(objectManager.gameObject);
							UIController.CloseObjectMoveAssistButtons();
							flag = false;
						}
						break;
					}
				}
				else
				{
					int coinPriceAfterFixed = GameController.GetCoinPriceAfterFixed((ItemList)objectManager.m_ObjectType);
					if (m_FieldSoundCount > 0 || PlayerController.AddMoney(-coinPriceAfterFixed))
					{
						if (forceDecide)
						{
							if (objectManager.m_Item == ItemList.FIELD)
							{
								if (m_FieldSoundCount == 0)
								{
									PlayerController.AddDummyMoney(-coinPriceAfterFixed);
									EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.Casher);
								}
								m_FieldSoundCount++;
								if (m_FieldSoundCount == 4)
								{
									m_FieldSoundCount = 0;
								}
							}
							else
							{
								PlayerController.AddDummyMoney(-coinPriceAfterFixed);
								EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.Casher);
							}
						}
						else
						{
							PlayerController.AddDummyMoney(-coinPriceAfterFixed);
							EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.Casher);
						}
						if (coinPriceAfterFixed != 0)
						{
							if (objectManager.m_Item == ItemList.FIELD && forceDecide)
							{
								coinPriceAfterFixed /= 4;
								WebRequest.sInstance.sendUseMoneyActionLog(coinPriceAfterFixed, objectManager.m_Item.ToString());
							}
							else
							{
								WebRequest.sInstance.sendUseMoneyActionLog(coinPriceAfterFixed, objectManager.m_Item.ToString());
							}
							if (GameController.sInstance.m_ItemList.Param[(int)objectManager.m_Item].ShopType == ShopType.DECORATION || GameController.sInstance.m_ItemList.Param[(int)objectManager.m_Item].ShopType == ShopType.SEASON || GameController.sInstance.m_ItemList.Param[(int)objectManager.m_Item].ShopType == ShopType.NONSEASON)
							{
								Debug.Log("SendTrackPageView");
								Native.TrackPageView("/USECOIN/" + objectManager.m_Item);
							}
						}
						CreateParticle(m_MovingObjInfo);
						TreeManager component = objectManager.GetComponent<TreeManager>();
						if (component != null)
						{
							component.SetWait();
						}
						ProcessingFacilityManager component2 = objectManager.GetComponent<ProcessingFacilityManager>();
						if (component2 != null)
						{
							GoCat("BUILDING");
							component2.SetBuilding();
						}
						AmuseBuildingManager component3 = objectManager.GetComponent<AmuseBuildingManager>();
						if (component3 != null)
						{
							GoCat("BUILDING");
							component3.SetBuilding();
						}
					}
					else
					{
						Dictionary<string, int> dictionary4 = new Dictionary<string, int>();
						dictionary4.Add("LostMoney", Mathf.Abs(PlayerController.GetMoney() - coinPriceAfterFixed));
						UIController.OpenCautionDialog(CautionDialog.CautionType.SHORTAGE_MONEY, dictionary4);
						UnityEngine.Object.Destroy(objectManager.gameObject);
						UIController.CloseObjectMoveAssistButtons();
						flag = false;
					}
				}
				if (flag)
				{
					if (!PlayerController.IsMoveModeActived())
					{
						GameCamera.Move(objectManager.transform.position + new Vector3(0f, 2f, 0f));
					}
					CatController.GotoFreeCatToDecoparts(objectManager, true);
					_AddShopExperience(objectManager);
					TutorialController.OnPurchaseObject(objectManager);
				}
			}
			if (m_RepositFlag)
			{
				m_RepositFlag = false;
				ItemList item = (ItemList)(int)Enum.Parse(typeof(ItemList), objectManager.transform.name);
				PlayerController.RemoveBoxItemList(item);
				if (ShopLevelController.DecrimentIfYetCount((ItemList)objectManager.m_ObjectType))
				{
					_AddShopExperience(objectManager);
					CatController.GotoFreeCatToDecoparts(objectManager, true);
				}
				StartCoroutine(_SuccessionReposit(objectManager));
			}
			MapController.SetEmptyMapId();
			if (m_CanPutFlag && !forceDecide)
			{
				AssistButtons.sInstance.ClearTargetObject();
			}
			ColliderChange(objectManager, false);
		}
		else
		{
			if (!m_PurchaseFlag && !m_RepositFlag)
			{
				m_PushDisideButtonFlag = false;
				string text = GameString.GetString("FIELDCAUTION4");
				CreateFieldCaution(m_ObjectMoveAssist.transform, text, Color.black, -1);
				return;
			}
			if (m_PurchaseFlag)
			{
				m_PushDisideButtonFlag = false;
				string text2 = GameString.GetString("FIELDCAUTION4");
				CreateFieldCaution(m_ObjectMoveAssist.transform, text2, Color.black, -1);
				return;
			}
			if (m_RepositFlag)
			{
				m_PushDisideButtonFlag = false;
				string text3 = GameString.GetString("FIELDCAUTION4");
				CreateFieldCaution(m_ObjectMoveAssist.transform, text3, Color.black, -1);
				return;
			}
		}
		if (objectManager != null)
		{
			objectManager.m_BlinkColorFlag = false;
			objectManager.m_StartLifting = false;
			objectManager.RemoveBlink();
			objectManager.SetDefaultScale();
		}
		Transform transform = m_MovingObjInfo.transform.Find("Focus");
		if (transform != null)
		{
			transform.gameObject.SetActive(false);
		}
		m_OthersTouchFlag = false;
		m_PushDisideButtonFlag = false;
		m_CanPutFlag = false;
		m_MovingModeFlag = false;
		ObjectManager.m_MovingObject = null;
		m_MovingObjInfo = null;
		CloseObjectMoveAssist();
		TutorialController.OnAssistButtonDecide(objectManager);
		if ((m_RubyPurchaseFlag && m_RubyPurchaseOKFlag && !m_RubyPurchaseTransmitting) || m_PurchaseFlag)
		{
			StartCoroutine(_SuccessionBuy(objectManager));
		}
		m_PurchaseFlag = false;
	}

	private void _AddShopExperience(ObjectManager obj)
	{
	}

	public void ReturnOldPosithin(ObjectManager obj)
	{
		obj.SetOnMap(obj.m_OldMapId);
		m_OthersTouchFlag = false;
		m_CanPutFlag = false;
		m_MovingModeFlag = false;
		m_MovingObjInfo = null;
		obj.m_BlinkColorFlag = false;
		obj.m_StartLifting = false;
		obj.RemoveBlink();
		obj.SetDefaultScale();
		ObjectManager.m_MovingObject = null;
		CloseObjectMoveAssist();
		ColliderChange(obj, false);
		AssistButtons.sInstance.ClearTargetObject();
	}

	public void ColliderChange(ObjectManager obj, bool meshTobox)
	{
		MeshCollider component = obj.GetComponent<MeshCollider>();
		BoxCollider component2 = obj.GetComponent<BoxCollider>();
		if (meshTobox)
		{
			if (component != null)
			{
				UnityEngine.Object.Destroy(component);
			}
			if (!(component2 == null))
			{
				return;
			}
			obj.gameObject.AddComponent<BoxCollider>();
			BoxCollider component3 = obj.GetComponent<BoxCollider>();
			if (component3 != null)
			{
				switch (obj.m_SideDiamond)
				{
				case 1:
					component3.center = new Vector3(0f, 2f, -500f);
					component3.size = new Vector3(6f, 6f, 0.2f);
					break;
				case 4:
					component3.center = new Vector3(0f, 4f, -500f);
					component3.size = new Vector3(8f, 8f, 0.2f);
					break;
				case 9:
					component3.center = new Vector3(0f, 4f, -500f);
					component3.size = new Vector3(12f, 8f, 0.2f);
					break;
				case 16:
					component3.center = new Vector3(0f, 4f, -500f);
					component3.size = new Vector3(16f, 8f, 0.2f);
					break;
				}
			}
		}
		else
		{
			if (component2 != null)
			{
				UnityEngine.Object.Destroy(component2);
			}
			if (component != null)
			{
				UnityEngine.Object.Destroy(component);
			}
			obj.gameObject.AddComponent<MeshCollider>();
		}
	}

	private void CreateParticle(GameObject moveobject)
	{
		ObjectManager component = moveobject.GetComponent<ObjectManager>();
		List<int> list = new List<int>();
		if (!(component != null))
		{
			return;
		}
		switch (component.m_SideDiamond)
		{
		case 1:
			list.Add(component.m_MapId);
			break;
		case 4:
			list.Add(component.m_MapId);
			list.Add(component.m_MapId - 1);
			list.Add(component.m_MapId + 30);
			list.Add(component.m_MapId + 30 - 1);
			break;
		case 9:
			list.Add(component.m_MapId);
			list.Add(component.m_MapId - 1);
			list.Add(component.m_MapId - 2);
			list.Add(component.m_MapId + 30);
			list.Add(component.m_MapId + 30 - 1);
			list.Add(component.m_MapId + 30 - 2);
			list.Add(component.m_MapId + 60);
			list.Add(component.m_MapId + 60 - 1);
			list.Add(component.m_MapId + 60 - 2);
			break;
		case 16:
			list.Add(component.m_MapId);
			list.Add(component.m_MapId - 1);
			list.Add(component.m_MapId - 2);
			list.Add(component.m_MapId - 3);
			list.Add(component.m_MapId + 30);
			list.Add(component.m_MapId + 30 - 1);
			list.Add(component.m_MapId + 30 - 2);
			list.Add(component.m_MapId + 30 - 3);
			list.Add(component.m_MapId + 60);
			list.Add(component.m_MapId + 60 - 1);
			list.Add(component.m_MapId + 60 - 2);
			list.Add(component.m_MapId + 60 - 3);
			list.Add(component.m_MapId + 90);
			list.Add(component.m_MapId + 90 - 1);
			list.Add(component.m_MapId + 90 - 2);
			list.Add(component.m_MapId + 90 - 3);
			break;
		}
		for (int i = 0; i < list.Count; i++)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(m_PurchaseParticle);
			gameObject.transform.position = new Vector3(MapController.GetPositionByMapID(list[i]).x, MapController.GetPositionByMapID(list[i]).y, MapController.GetPositionByMapID(list[i]).z - 5f);
			OneShot component2 = gameObject.GetComponent<OneShot>();
			if (component2 != null)
			{
				component2.SetOneShot(1.8f);
			}
		}
	}

	public void PurchaseRubyResult()
	{
		m_RubyPurchaseOKFlag = true;
		m_RubyPurchaseTransmitting = false;
		m_PurchaseFlag = false;
		MovingModeEnd();
		m_RubyPurchaseOKFlag = false;
		m_RubyPurchaseFlag = false;
	}

	public void PurchaseRubyFailure()
	{
		m_RubyPurchaseTransmitting = false;
		m_PushDisideButtonFlag = false;
	}

	public static void SetRubyRubyPurchaseFlag(bool flag)
	{
		sInstance.m_RubyPurchaseFlag = flag;
	}

	public void OnPushDecideButton()
	{
		if (!m_PurchaseFlag && !m_RubyPurchaseFlag && !m_RepositFlag)
		{
			sInstance.SetPushDisideButton(true);
			sInstance.MovingModeEnd();
			sInstance.PushDecideButton();
		}
		else if (!m_RepositFlag && 0 < ShopDialog.sInstance.SuccessionInfo.Count && !ShopDialog.sInstance.HashSuccessionDialogShown)
		{
			ShopDialog.sInstance.HashSuccessionDialogShown = true;
			UIController.OpenSuccessionBuyDialog(m_MovingObjInfo.GetComponent<ObjectManager>().m_Item, () =>
			{
				sInstance.SetPushDisideButton(true);
				sInstance.MovingModeEnd();
				sInstance.PushDecideButton();
			}, () =>
			{
				ShopDialog.sInstance.HashSuccessionDialogShown = false;
			});
		}
		else if (m_PurchaseFlag && GameController.GetEventCurrencyPrice(m_MovingObjInfo.GetComponent<ObjectManager>().m_Item) > 0)
		{
			sInstance.SetPushDisideButton(true);
			sInstance.MovingModeEnd();
			sInstance.PushDecideButton();
		}
		else if (m_PurchaseFlag && GameController.GetEventCurrencyPrice(m_MovingObjInfo.GetComponent<ObjectManager>().m_Item) <= 0)
		{
			int coinPrice = GameController.GetCoinPrice(m_MovingObjInfo.GetComponent<ObjectManager>().m_Item);
			if (PlayerController.HasMoney(-coinPrice))
			{
				sInstance.SetPushDisideButton(true);
				sInstance.MovingModeEnd();
				sInstance.PushDecideButton();
			}
			else
			{
				int value = PlayerController.GetMoney() - coinPrice;
				Dictionary<string, int> dictionary = new Dictionary<string, int>();
				dictionary.Add("LostMoney", Mathf.Abs(value));
				UIController.OpenCautionDialog(CautionDialog.CautionType.SHORTAGE_MONEY, dictionary);
			}
		}
		else
		{
			sInstance.SetPushDisideButton(true);
			sInstance.MovingModeEnd();
			sInstance.PushDecideButton();
		}
	}

	private IEnumerator _SuccessionBuy(ObjectManager obj)
	{
		yield return null;
		if (obj == null)
		{
			yield break;
		}
		DecoPartConnect decoPartConnect = obj.GetComponent<DecoPartConnect>();
		DecoPartTile decoPartTile = obj.GetComponent<DecoPartTile>();
		IgnoreContinuousReposit ignoreContinuousReposit = new IgnoreContinuousReposit();
		if (ignoreContinuousReposit.IsIgnoreContinuousBuy(obj.m_Item) || (!(decoPartConnect != null) && !(decoPartTile != null)))
		{
			yield break;
		}
		bool isTile = decoPartConnect == null;
		int coinPrice = GameController.GetCoinPrice(obj.m_Item);
		int rubyPrice = GameController.GetRubyPrice(obj.m_Item);
		bool isRubyItem = coinPrice == -1;
		if (ShopDialog.sInstance.HashSuccessionDialogShown)
		{
			Color textColor = new Color32(29, 82, 91, byte.MaxValue);
			if (isRubyItem)
			{
				GameController gameController = GameController.sInstance;
				Transform hitObj = m_ObjectMoveAssist.transform;
				int num = rubyPrice * -1;
				num = num;
				gameController.CreateFieldText(hitObj, num.ToString(), textColor, FieldText.IconType.RUBY);
			}
			else
			{
				GameController gameController2 = GameController.sInstance;
				Transform hitObj2 = m_ObjectMoveAssist.transform;
				int num2 = coinPrice * -1;
				num2 = num2;
				gameController2.CreateFieldText(hitObj2, num2.ToString(), textColor, FieldText.IconType.COIN);
			}
		}
		ShopDialog.sInstance.SuccessionInfo.Add(ShopDialog.sInstance.SuccessionInfo.Count + 1, MapController.Position2NearMapId(obj.transform.localPosition) - 1);
		int nextMapId = -1;
		int count = ShopDialog.sInstance.SuccessionInfo.Count;
		if (2 <= count)
		{
			nextMapId = MapController.sInstance.GetSuccessionNextMapId(isTile, ShopDialog.sInstance.SuccessionInfo[count - 1], ShopDialog.sInstance.SuccessionInfo[count]);
		}
		else
		{
			Dictionary<MapController.MAP_DIRECTION, int> choices = MapController.sInstance.GetNeighborEmptyMapId(isTile, ShopDialog.sInstance.SuccessionInfo[count]);
			if (choices.Count != 0)
			{
				nextMapId = choices.First().Value;
			}
		}
		ObjectManager newObject = GameController.sInstance.ItemPurchase((ItemList)obj.m_ObjectType, isRubyItem, obj.TurnFlag, nextMapId);
		GameCamera.MoveHighSpeed(newObject.transform.localPosition);
	}

	private IEnumerator _SuccessionReposit(ObjectManager obj)
	{
		yield return null;
		if (obj == null)
		{
			yield break;
		}
		DecoPartConnect decoPartConnect = obj.GetComponent<DecoPartConnect>();
		DecoPartTile decoPartTile = obj.GetComponent<DecoPartTile>();
		IgnoreContinuousReposit ignoreContinuousReposit = new IgnoreContinuousReposit();
		if (ignoreContinuousReposit.IsIgnoreContinuousBuy(obj.m_Item) || (!(decoPartConnect != null) && !(decoPartTile != null)))
		{
			yield break;
		}
		bool isTile = decoPartConnect == null;
		if (PlayerController.GetCountInBox(obj.m_Item) == 0)
		{
			if (GameController.sInstance.m_ItemList.Param[obj.m_ObjectType].ShopType == ShopType.NONSEASON)
			{
				yield break;
			}
			int coinPrice = GameController.GetCoinPrice(obj.m_Item);
			int rubyPrice = GameController.GetRubyPrice(obj.m_Item);
			bool isRubyItem = coinPrice == -1;
			ShopDialog.sInstance.SuccessionInfo.Add(ShopDialog.sInstance.SuccessionInfo.Count + 1, MapController.Position2NearMapId(obj.transform.localPosition) - 1);
			int nextMapId = -1;
			int count = ShopDialog.sInstance.SuccessionInfo.Count;
			if (2 <= count)
			{
				nextMapId = MapController.sInstance.GetSuccessionNextMapId(isTile, ShopDialog.sInstance.SuccessionInfo[count - 1], ShopDialog.sInstance.SuccessionInfo[count]);
			}
			else
			{
				Dictionary<MapController.MAP_DIRECTION, int> choices = MapController.sInstance.GetNeighborEmptyMapId(isTile, ShopDialog.sInstance.SuccessionInfo[count]);
				if (choices.Count != 0)
				{
					nextMapId = choices.First().Value;
				}
			}
			ObjectManager newObject = GameController.sInstance.ItemPurchase((ItemList)obj.m_ObjectType, isRubyItem, obj.TurnFlag, nextMapId);
			GameCamera.MoveHighSpeed(newObject.transform.localPosition);
			yield break;
		}
		ShopDialog.sInstance.SuccessionInfo.Add(ShopDialog.sInstance.SuccessionInfo.Count + 1, MapController.Position2NearMapId(obj.transform.localPosition) - 1);
		int nextMapId2 = -1;
		int count2 = ShopDialog.sInstance.SuccessionInfo.Count;
		if (2 <= count2)
		{
			nextMapId2 = MapController.sInstance.GetSuccessionNextMapId(isTile, ShopDialog.sInstance.SuccessionInfo[count2 - 1], ShopDialog.sInstance.SuccessionInfo[count2]);
		}
		else
		{
			Dictionary<MapController.MAP_DIRECTION, int> choices2 = MapController.sInstance.GetNeighborEmptyMapId(isTile, ShopDialog.sInstance.SuccessionInfo[count2]);
			if (choices2.Count != 0)
			{
				nextMapId2 = choices2.First().Value;
			}
		}
		ObjectManager newObject2 = GameController.sInstance.ItemReposit((ItemList)obj.m_ObjectType, obj.TurnFlag, nextMapId2);
		GameCamera.MoveHighSpeed(newObject2.transform.localPosition);
	}

	private void TapReactionWhenCharacter(GameObject hitObj, bool isNamePlateEnable, Vector3 position)
	{
		Character component = hitObj.transform.GetComponent<Character>();
		if (component != null)
		{
			component.TapReaction();
			if (AccessoryUtil.IsNamePlateEnableState(component.State))
			{
				UIController.sInstance.NamePlateActiveOn(component, position);
			}
		}
	}

	private void TouchPhaseBeginCharacter(Character chara, RaycastHit raycastHit)
	{
		m_ObjTouchFlag = true;
		m_HitObj = raycastHit.transform.gameObject;
	}

	private void ShowCharacterNamePlate(Character chara, GameObject hitObject, Camera gameCamera, Camera uiCamera)
	{
		Vector3 position = gameCamera.WorldToScreenPoint(hitObject.transform.position);
		Vector3 vector = uiCamera.ScreenToWorldPoint(position);
		Vector3 position2 = new Vector3(vector.x, vector.y + -50f * (10f / gameCamera.orthographicSize), -50f);
		UIController.sInstance.NamePlateActiveOn(chara, position2);
	}
}
