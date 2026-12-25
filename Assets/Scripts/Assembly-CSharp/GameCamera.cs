using UnityEngine;

public class GameCamera : MonoBehaviour
{
	private enum Mode
	{
		None = 0,
		Tracking = 1,
		Move = 2,
		ShopExpEffect = 3
	}

	private static GameCamera sInstance;

	[SerializeField]
	private float trackingCameraSpeed = 2f;

	[SerializeField]
	private float trackingCameraHighSpeed = 6f;

	[SerializeField]
	private float trackingCameraSize = -1f;

	[SerializeField]
	private float moveCameraSpeed = 5f;

	[SerializeField]
	private float moveCameraHighSpeed = 5f;

	[SerializeField]
	private float sizeMoveCoefficient = 0.2f;

	public static Vector3 POSITION_DEFAULT = new Vector3(-27f, -5f, -1000f);

	public static Vector3 POSITION_SEASIDE = new Vector3(-31f, -15f, -1000f);

	public static int DEFAULT_SIZE = 8;

	private Mode mode;

	private float elapsedTime;

	private float estimatedTime;

	private Vector2 firstCameraPosition = Vector2.zero;

	private float firstCameraSize;

	private Transform trackingTarget;

	private Vector2 trackingOffset = Vector2.zero;

	private Vector2 sumTrackingTargetPosition;

	private Vector2[] trackingTargetPositionHistory = new Vector2[5];

	private int historyCount;

	private Vector2 targetPosition;

	private float targetCameraSize;

	[SerializeField]
	private Vector3 expEffectCatHouseOffset = Vector3.zero;

	[SerializeField]
	private iTween.EaseType expEffectEaseType;

	[SerializeField]
	private float expEffectTime;

	[SerializeField]
	private float expEffectReturnTime;

	[SerializeField]
	private float expEffectReturnDelay;

	[SerializeField]
	private float expEffectMargin = 2f;

	private Vector3 zoomShopExpEffectBasePosition = Vector3.zero;

	private Vector3 cameraTargetPosition = Vector3.zero;

	private float expEffectFromCameraSize;

	private float expEffectToCameraSize;

	public static Vector3 Position
	{
		get
		{
			if (sInstance == null)
			{
				return Vector3.zero;
			}
			return sInstance.transform.position;
		}
	}

	public static Camera Get()
	{
		if (sInstance == null)
		{
			return null;
		}
		return sInstance.GetComponent<Camera>();
	}

	private Vector2 _GetNextPosition(Vector2 cur)
	{
		elapsedTime += Time.deltaTime;
		float num = Mathf.Clamp01(elapsedTime / estimatedTime);
		Vector2 result = cur;
		if (firstCameraSize != targetCameraSize)
		{
			GetComponent<Camera>().orthographicSize = Mathf.Lerp(firstCameraSize, targetCameraSize, num);
		}
		switch (mode)
		{
		case Mode.Tracking:
		{
			Vector2 vector = trackingTarget.position;
			vector += trackingOffset;
			sumTrackingTargetPosition = sumTrackingTargetPosition - trackingTargetPositionHistory[historyCount] + vector;
			trackingTargetPositionHistory[historyCount] = vector;
			historyCount = (historyCount + 1) % trackingTargetPositionHistory.Length;
			vector = sumTrackingTargetPosition / trackingTargetPositionHistory.Length;
			result = Tween.easeInOutQuad(firstCameraPosition, vector, num);
			break;
		}
		case Mode.Move:
			if (num >= 1f)
			{
				mode = Mode.None;
			}
			if (TouchController.GetTouchingFlag())
			{
				mode = Mode.None;
			}
			result = Vector2.Lerp(firstCameraPosition, targetPosition, num);
			break;
		}
		return result;
	}

	private void Update()
	{
		switch (mode)
		{
		case Mode.None:
			break;
		case Mode.Tracking:
		case Mode.Move:
		{
			Vector3 position = base.transform.position;
			Vector3 position2 = _GetNextPosition(position);
			position2.z = position.z;
			base.transform.position = position2;
			break;
		}
		case Mode.ShopExpEffect:
			break;
		}
	}

	private void _ResetParam(Mode mode, Vector2 targetPosition, float speed)
	{
		this.mode = mode;
		elapsedTime = 0f;
		firstCameraPosition = base.transform.position;
		firstCameraSize = GetComponent<Camera>().orthographicSize;
		float a = (firstCameraPosition - targetPosition).magnitude / speed;
		float b = Mathf.Abs(firstCameraSize - targetCameraSize) / (speed * sizeMoveCoefficient);
		estimatedTime = Mathf.Max(a, b);
		UIController.AllPopUpClose();
	}

	private void _StartTracking(Transform target, Vector2 offset)
	{
		_StartTracking(target, offset, trackingCameraSpeed, trackingCameraSize);
	}

	private void _StartTrackingHighSpeed(Transform target, Vector2 offset)
	{
		_StartTracking(target, offset, trackingCameraHighSpeed, trackingCameraSize);
	}

	private void _StartTrackingWithSpeed(Transform target, Vector2 offset, float speed, float size)
	{
		_StartTracking(target, offset, speed, size);
	}

	private void _StartTracking(Transform target, Vector2 offset, float cameraSpeed, float cameraSize)
	{
		Vector2 vector = target.position;
		vector += offset;
		sumTrackingTargetPosition = Vector3.zero;
		for (int i = 0; i < trackingTargetPositionHistory.Length; i++)
		{
			sumTrackingTargetPosition += vector;
			trackingTargetPositionHistory[i] = vector;
		}
		_SetTargetCameraSize(cameraSize);
		_ResetParam(Mode.Tracking, vector, cameraSpeed);
		trackingTarget = target;
		trackingOffset = offset;
	}

	private void _StopTracking()
	{
		mode = Mode.None;
	}

	private void _Move(Vector2 position, float cameraSize, bool highSpeed)
	{
		targetPosition = position;
		_SetTargetCameraSize(cameraSize);
		_ResetParam(Mode.Move, position, (!highSpeed) ? moveCameraSpeed : moveCameraHighSpeed);
	}

	private void _InstantMove(Vector3 position, float size)
	{
		base.transform.position = position;
		if (size != -1f)
		{
			GetComponent<Camera>().orthographicSize = size;
		}
	}

	private void _SetTargetCameraSize(float cameraSize)
	{
		if (cameraSize < 0f)
		{
			targetCameraSize = GetComponent<Camera>().orthographicSize;
		}
		else
		{
			targetCameraSize = cameraSize;
		}
	}

	private void Awake()
	{
		sInstance = this;
	}

	public static void StartTracking(Transform target, Vector2 offset)
	{
		if ((bool)sInstance)
		{
			sInstance._StartTracking(target, offset);
		}
	}

	public static void StartTrackingHighSpeed(Transform target, Vector2 offset)
	{
		if ((bool)sInstance)
		{
			sInstance._StartTrackingHighSpeed(target, offset);
		}
	}

	public static void StartTrackingToDefaultSize(Transform target, Vector2 offset)
	{
		if ((bool)sInstance)
		{
			sInstance._StartTrackingWithSpeed(target, offset, sInstance.trackingCameraSpeed, DEFAULT_SIZE);
		}
	}

	public static void StartTrackingToDefaultSizeHighSpeed(Transform target, Vector2 offset)
	{
		if ((bool)sInstance)
		{
			sInstance._StartTrackingWithSpeed(target, offset, sInstance.trackingCameraHighSpeed, DEFAULT_SIZE);
		}
	}

	public static void StartTrackingWithDetail(Transform target, Vector2 offset, float speed, float size)
	{
		if ((bool)sInstance)
		{
			sInstance._StartTrackingWithSpeed(target, offset, speed, size);
		}
	}

	public static void StopTracking()
	{
		if ((bool)sInstance)
		{
			sInstance._StopTracking();
		}
	}

	public static void Move(Vector2 position, float cameraSize = -1f)
	{
		if ((bool)sInstance)
		{
			sInstance._Move(position, cameraSize, false);
		}
	}

	public static void MoveHighSpeed(Vector2 position, float cameraSize = -1f)
	{
		if ((bool)sInstance)
		{
			sInstance._Move(position, cameraSize, true);
		}
	}

	public static void InstantMove(Vector3 position, float size = -1f)
	{
		if ((bool)sInstance)
		{
			sInstance._InstantMove(position, size);
		}
	}

	public static bool IsMoved()
	{
		if ((bool)sInstance)
		{
			return sInstance.mode != Mode.None;
		}
		return false;
	}

	public static Ray GetRay(Vector3 screenPoint)
	{
		return sInstance.GetComponent<Camera>().ScreenPointToRay(screenPoint);
	}

	public static void ZoomShopExpEffect(Vector3 pos)
	{
		sInstance._ZoomShopExpEffect(pos);
	}

	private Vector2 _GetCatHouseFarPoint(Vector2 v)
	{
		GameObject gameObject = GameObject.Find("Game/CATHOUSE");
		if (gameObject == null)
		{
			return v;
		}
		Vector3 vector = new Vector3(expEffectMargin, expEffectMargin);
		Vector2 vector2 = gameObject.GetComponent<Collider>().bounds.min - vector;
		Vector2 vector3 = gameObject.GetComponent<Collider>().bounds.max + vector;
		Vector2[] array = new Vector2[4]
		{
			vector2,
			vector3,
			new Vector3(vector2.x, vector3.y),
			new Vector3(vector3.x, vector2.y)
		};
		Vector2 vector4 = array[0];
		float num = (vector4 - v).sqrMagnitude;
		for (int i = 1; i < array.Length; i++)
		{
			float sqrMagnitude = (array[i] - v).sqrMagnitude;
			if (num < sqrMagnitude)
			{
				vector4 = array[i];
				num = sqrMagnitude;
			}
		}
		return vector4;
	}

	private void _StopZoomShopEffect()
	{
		TouchController.m_TouchableFlag = true;
		iTween.Stop(base.gameObject);
	}

	public static bool IsPlayingShopExpEffect()
	{
		if (sInstance == null)
		{
			return false;
		}
		return sInstance.mode == Mode.ShopExpEffect;
	}

	private void _ZoomShopExpEffect(Vector2 pos)
	{
		if (mode == Mode.None)
		{
			mode = Mode.ShopExpEffect;
			TouchController.m_TouchableFlag = false;
			Vector2 vector = _GetCatHouseFarPoint(pos);
			pos += (pos - vector).normalized * (expEffectMargin + expEffectMargin);
			Vector3 vector2 = (pos + vector) * 0.5f;
			Debug.Log(string.Concat(pos, " ", vector));
			expEffectFromCameraSize = GetComponent<Camera>().orthographicSize;
			float b = Mathf.Abs(vector.y - vector2.y);
			float a = Mathf.Abs(vector.x - vector2.x) * (float)GetComponent<Camera>().pixelHeight / (float)GetComponent<Camera>().pixelWidth;
			expEffectToCameraSize = Mathf.Max(a, b);
			expEffectToCameraSize = Mathf.Max(expEffectToCameraSize, expEffectFromCameraSize);
			zoomShopExpEffectBasePosition = base.transform.position;
			vector2.z = base.transform.position.z;
			cameraTargetPosition = vector2;
			iTween.MoveTo(base.gameObject, iTween.Hash("position", vector2, "time", expEffectTime, "easetype", expEffectEaseType, "onupdatetarget", base.gameObject, "onupdate", "_UpdateZoomOutShopExpEffect", "oncompletetarget", base.gameObject, "oncomplete", "_OnCompleteZoomShopExpEffect"));
		}
	}

	private void _UpdateZoomOutShopExpEffect()
	{
		float t = Mathf.Clamp01(1f - (base.transform.position - cameraTargetPosition).magnitude / (zoomShopExpEffectBasePosition - cameraTargetPosition).magnitude);
		GetComponent<Camera>().orthographicSize = Mathf.Lerp(expEffectFromCameraSize, expEffectToCameraSize, t);
	}

	private void _OnCompleteZoomOutShopExpEffect()
	{
		iTween.MoveTo(base.gameObject, iTween.Hash("position", zoomShopExpEffectBasePosition, "time", expEffectReturnTime, "easetype", expEffectEaseType, "onupdate", "_UpdateZoomOutShopExpEffect", "onupdatetarget", base.gameObject, "oncomplete", "_OnCompleteZoomShopExpEffect", "oncompletetarget", base.gameObject, "delay", expEffectReturnDelay));
	}

	private void _OnCompleteZoomShopExpEffect()
	{
		if (mode == Mode.ShopExpEffect)
		{
			TouchController.m_TouchableFlag = true;
			mode = Mode.None;
		}
	}
}
