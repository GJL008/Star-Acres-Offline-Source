using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterStateBase
{
	private class INTERRUPT_INFO
	{
		public ConditionDelegate condition;

		public CharacterRoutine routine;

		public Action immediateAction;

		public INTERRUPT_INFO(ConditionDelegate condition_, CharacterRoutine routine_)
		{
			condition = condition_;
			routine = routine_;
			immediateAction = null;
		}

		public INTERRUPT_INFO(ConditionDelegate condition_, Action action)
		{
			condition = condition_;
			routine = null;
			immediateAction = action;
		}
	}

	private struct PATH
	{
		public int grid;

		public bool jump;

		public bool slope;

		public PATH(int grid_, bool jump_, bool slope_)
		{
			grid = grid_;
			jump = jump_;
			slope = slope_;
		}
	}

	private class NODE
	{
		public int mapId;

		public int cost;

		public int corner;

		public int fromDirection;

		public NODE next;

		public NODE()
		{
			mapId = -1;
			cost = int.MaxValue;
			corner = int.MaxValue;
			fromDirection = -1;
			next = null;
		}

		public NODE(int mapId, int cost, int corner, int fromDirection)
		{
			this.mapId = mapId;
			this.cost = cost;
			this.corner = corner;
			this.fromDirection = fromDirection;
			next = null;
		}
	}

	private class VISITED
	{
		public int cost;

		public int prevId;

		public int corner;

		public bool jump;

		public bool slope;

		public VISITED()
		{
			cost = 1073741823;
			prevId = -1;
			corner = 0;
		}

		public VISITED(int cost, int prevId, int corner)
		{
			this.cost = cost;
			this.prevId = prevId;
			this.corner = corner;
		}
	}

	public class SlopeDef
	{
		public int[] grids;

		public int cost;
	}

	public delegate bool ConditionDelegate();

	public delegate IEnumerator CharacterRoutine();

	protected delegate Vector3 GetBasePositionDelegate();

	public delegate bool SleepAbortConditionDelegate();

	public const float DEFAULT_JUMP_SPEED = 7.2f;

	public const float DEFAULT_JUMP_HEIGHT = 3.4f;

	private const float WARP_SPEED_MULTIPLIER_ON_INVISIBLE = 32f;

	public const float NORMALIZE_POSITION_REVISION = -0.01f;

	public readonly CharacterState State;

	protected Character character;

	protected CharacterAnimeManager animeManager;

	public readonly CharacterStateType StateType;

	private List<INTERRUPT_INFO> interruptList = new List<INTERRUPT_INFO>();

	private int interrupting;

	public TapReactionContext DefaultTapReaction;

	public Character.ROUTINE_TRAITS RoutineTraits;

	private Transform characterTransform;

	public static readonly Vector3 DEFAULT_SHADOW_LOCALPOSITION;

	private bool tapJumping;

	private static readonly Vector2Int[] moveProposed;

	private static readonly int[] groupCount;

	private static readonly Vector2Int[] adjustGrids;

	private bool resetMoved;

	private bool continueMoved;

	private bool inMoveLinear;

	private Vector3 moveLinearToPosition;

	private Vector3 moveLinearFromPosition;

	private float moveLinearParsent;

	private float moveLinearSpeed;

	private float moveLinearLength;

	private ObjectManager moveTargetObjectManager;

	private int moveTargetMapId = -1;

	private object interruptHandle;

	private bool moved;

	private bool turn;

	private bool setMoveTargetObject;

	private List<PATH> paths = new List<PATH>();

	private int pathIndex;

	private static SortedDictionary<int, NODE> nodes;

	private static Dictionary<int, VISITED> visitedList;

	private static ObjectCacheManager<NODE> nodePool;

	private static ObjectCacheManager<VISITED> visitedPool;

	protected static readonly int MapColumn;

	protected static readonly int[] DirectionGridIdOffset4;

	protected static readonly int[] DirectionGridIdOffset8;

	protected static readonly int[] OppsiteDirectionIndex;

	protected static readonly int[] MoveCostTable;

	protected static readonly SlopeDef[] Slopes;

	private static readonly Vector3[] sleepAreaOffset;

	private static readonly Vector3[] m_AccessoryPoseAreaOffset;

	protected CatParam Param
	{
		get
		{
			return character.Param;
		}
	}

	protected bool MoveOnLastLinear { get; private set; }

	public CharacterStateBase(Character chara, CharacterAnimeManager anime, CharacterState state, CharacterStateType stateType)
	{
		characterTransform = chara.transform;
		character = chara;
		animeManager = anime;
		State = state;
		StateType = stateType;
	}

	static CharacterStateBase()
	{
		DEFAULT_SHADOW_LOCALPOSITION = new Vector3(0f, -0.25f, 0.01f);
		moveProposed = new Vector2Int[25]
		{
			new Vector2Int(0, 0),
			new Vector2Int(1, 0),
			new Vector2Int(0, 1),
			new Vector2Int(-1, 0),
			new Vector2Int(0, -1),
			new Vector2Int(1, 1),
			new Vector2Int(1, -1),
			new Vector2Int(-1, -1),
			new Vector2Int(-1, 1),
			new Vector2Int(-2, 0),
			new Vector2Int(2, 0),
			new Vector2Int(0, 2),
			new Vector2Int(0, -2),
			new Vector2Int(-2, 1),
			new Vector2Int(2, -1),
			new Vector2Int(1, 2),
			new Vector2Int(-1, -2),
			new Vector2Int(-2, -1),
			new Vector2Int(2, 1),
			new Vector2Int(-1, 2),
			new Vector2Int(1, -2),
			new Vector2Int(-2, -2),
			new Vector2Int(2, -2),
			new Vector2Int(-2, 2),
			new Vector2Int(2, 2)
		};
		groupCount = new int[4] { 9, 4, 8, 4 };
		adjustGrids = new Vector2Int[4]
		{
			new Vector2Int(0, 0),
			new Vector2Int(0, -1),
			new Vector2Int(-1, -1),
			new Vector2Int(-1, 0)
		};
		nodes = new SortedDictionary<int, NODE>();
		visitedList = new Dictionary<int, VISITED>();
		nodePool = new ObjectCacheManager<NODE>();
		visitedPool = new ObjectCacheManager<VISITED>();
		MapColumn = 30;
		sleepAreaOffset = new Vector3[3]
		{
			new Vector3(0f, 0.5f),
			new Vector3(-0.5f, 0f),
			new Vector3(0.5f, 0f)
		};
		m_AccessoryPoseAreaOffset = new Vector3[3]
		{
			new Vector3(0f, 0.5f),
			new Vector3(-0.5f, 0f),
			new Vector3(0.5f, 0f)
		};
		DirectionGridIdOffset4 = new int[4];
		DirectionGridIdOffset4[0] = -MapColumn;
		DirectionGridIdOffset4[1] = 1;
		DirectionGridIdOffset4[2] = MapColumn;
		DirectionGridIdOffset4[3] = -1;
		DirectionGridIdOffset8 = new int[8];
		DirectionGridIdOffset8[0] = -MapColumn;
		DirectionGridIdOffset8[1] = 1;
		DirectionGridIdOffset8[2] = MapColumn;
		DirectionGridIdOffset8[3] = -1;
		DirectionGridIdOffset8[4] = -MapColumn + 1;
		DirectionGridIdOffset8[5] = MapColumn + 1;
		DirectionGridIdOffset8[6] = MapColumn - 1;
		DirectionGridIdOffset8[7] = -MapColumn - 1;
		OppsiteDirectionIndex = new int[8];
		OppsiteDirectionIndex[0] = 2;
		OppsiteDirectionIndex[1] = 3;
		OppsiteDirectionIndex[2] = 0;
		OppsiteDirectionIndex[3] = 1;
		OppsiteDirectionIndex[4] = 6;
		OppsiteDirectionIndex[5] = 7;
		OppsiteDirectionIndex[6] = 4;
		OppsiteDirectionIndex[7] = 5;
		MoveCostTable = Array.ConvertAll(DirectionGridIdOffset8, (int gridOffset) =>
		{
			int num2 = gridOffset / (MapColumn - 1);
			int num3 = gridOffset - num2 * MapColumn;
			return num3 * num3 + num2 * num2;
		});
		Vector2Int[][] array = new Vector2Int[1][] { new Vector2Int[2]
		{
			new Vector2Int(15, 29),
			new Vector2Int(14, 32)
		} };
		List<SlopeDef> list = new List<SlopeDef>();
		Vector2Int[][] array2 = array;
		foreach (Vector2Int[] array3 in array2)
		{
			SlopeDef slopeDef = new SlopeDef
			{
				grids = new int[2]
				{
					MapController.GetMapId(array3[0]),
					MapController.GetMapId(array3[1])
				}
			};
			Vector2Int vector2Int = array3[0] - array3[1];
			slopeDef.cost = Vector2Int.Dot(vector2Int, vector2Int);
			list.Add(slopeDef);
		}
		Slopes = list.ToArray();
	}

	public virtual IEnumerator Routine(object param, bool resume)
	{
		yield break;
	}

	public virtual void OnFinished()
	{
	}

	public virtual void Update()
	{
	}

	public bool IsWorkState()
	{
		return StateType == CharacterStateType.Work;
	}

	public bool IsPlayState()
	{
		return StateType == CharacterStateType.Play;
	}

	protected void ChangeState(CharacterState state, object param = null)
	{
		character.ChangeState(state, param);
	}

	protected void RunAsyncAndBlockedResume(IEnumerator routine, TapReactionContext tapReaction = null, Action onCompleted = null)
	{
		character.PushRoutine(routine, Character.ROUTINE_TRAITS.None, tapReaction, onCompleted);
	}

	protected void RunAsyncAndBlockedResume(IEnumerator routine, Character.ROUTINE_TRAITS traits, TapReactionContext tapReaction = null, Action onCompleted = null)
	{
		character.PushRoutine(routine, traits, tapReaction, onCompleted);
	}

	protected object RegisterInterrupt(ConditionDelegate condition, CharacterRoutine routine)
	{
		INTERRUPT_INFO iNTERRUPT_INFO = new INTERRUPT_INFO(condition, routine);
		interruptList.Add(iNTERRUPT_INFO);
		return iNTERRUPT_INFO;
	}

	protected object RegisterInterruptImmediateAction(ConditionDelegate condition, Action action)
	{
		INTERRUPT_INFO iNTERRUPT_INFO = new INTERRUPT_INFO(condition, action);
		interruptList.Add(iNTERRUPT_INFO);
		return iNTERRUPT_INFO;
	}

	protected void UnregisterInterrupt(object handle)
	{
		interruptList.Remove((INTERRUPT_INFO)handle);
	}

	public void CheckInterrupt()
	{
		if (interrupting > 0)
		{
			return;
		}
		foreach (INTERRUPT_INFO interrupt in interruptList)
		{
			if (!interrupt.condition())
			{
				continue;
			}
			if (interrupt.immediateAction != null)
			{
				interrupting++;
				interrupt.immediateAction();
				interrupting--;
			}
			if (!character.IsStop() && interrupt.routine != null)
			{
				interrupting++;
				character.PushRoutine(interrupt.routine(), Character.ROUTINE_TRAITS.None, null, () =>
				{
					interrupting--;
				});
			}
			break;
		}
	}

	protected bool RequestingAbort()
	{
		return character.RequestingAbort();
	}

	protected bool IsNextStateWorking()
	{
		return character.IsNextStateWorking();
	}

	public void Exit()
	{
		character.Exit(this);
	}

	protected Vector3 GetPosition()
	{
		return characterTransform.localPosition;
	}

	protected void SetPosition(Vector3 v)
	{
		characterTransform.localPosition = v;
	}

	protected void SetNormalizePosition(Vector3 v)
	{
		characterTransform.localPosition = NormalizePosition(v);
	}

	protected float GetRotate()
	{
		return characterTransform.localRotation.eulerAngles.z;
	}

	protected void SetRotate(float z)
	{
		characterTransform.localRotation = Quaternion.Euler(0f, 0f, z);
	}

	protected IEnumerator GladAndQuitRoutine()
	{
		GladAndQuit();
		yield break;
	}

	protected void GladAndQuit()
	{
		ChangeState(CharacterState.Glad);
	}

	protected void WaitForSecond(float s)
	{
		RunAsyncAndBlockedResume(_WaitForSecond(s));
	}

	private IEnumerator _WaitForSecond(float s)
	{
		while (s > 0f)
		{
			s -= Time.deltaTime;
			yield return null;
		}
	}

	protected void SetLookDirectionLR(MonoBehaviour target, bool reverse = false)
	{
		SetLookDirectionLR(target.transform.localPosition, reverse);
	}

	protected void SetLookDirectionLR(Vector3 target, bool reverse = false)
	{
		if (target.x > GetPosition().x)
		{
			if (reverse)
			{
				character.SetLeft();
			}
			else
			{
				character.SetRight();
			}
		}
		else if (reverse)
		{
			character.SetRight();
		}
		else
		{
			character.SetLeft();
		}
	}

	protected void SetLookDirectionUB(Vector3 target)
	{
		if (target.y > GetPosition().y)
		{
			character.SetBack();
		}
		else
		{
			character.SetFront();
		}
	}

	protected void SetLookDirection(Vector3 target)
	{
		SetLookDirectionLR(target);
		SetLookDirectionUB(target);
	}

	protected void WaitAsync(float t, bool playAnime = true)
	{
		RunAsyncAndBlockedResume(_WaitReady(t, playAnime));
	}

	private IEnumerator _WaitReady(float t, bool playAnime)
	{
		if (playAnime)
		{
			animeManager.PlayLoop(CharaAnime.Wait);
		}
		while (t > 0f)
		{
			t -= Time.deltaTime;
			yield return null;
		}
	}

	protected IEnumerator Watering(MonoBehaviour target)
	{
		SetLookDirectionLR(target);
		PlayAnimeAsync(CharaAnime.WateringRepeat);
		yield return null;
		if (!IsObjectMoved() && !RequestingAbort())
		{
			int per = UnityEngine.Random.Range(0, 100);
			if (per < 20)
			{
				PlayAnimeAsync(CharaAnime.FarmCare);
			}
			else if (per < 60)
			{
				PlayAnimeAsync(CharaAnime.WateringLong);
			}
			else
			{
				PlayAnimeAsync(CharaAnime.Watering);
			}
			yield return null;
		}
	}

	protected IEnumerator RunningTapReaction()
	{
		if (animeManager.CurrentAnime != CharaAnime.Run)
		{
			yield break;
		}
		if (!inMoveLinear)
		{
			PlayAnimeAsync(CharaAnime.Tumble);
			yield return null;
		}
		else
		{
			float remainLength = (1f - moveLinearParsent) * moveLinearLength;
			if (remainLength > 0.1f)
			{
				float airLength = moveLinearSpeed * character.slipAirParam2;
				float slipLength = moveLinearSpeed * character.slipParam1;
				float length = airLength + slipLength;
				float height = character.slipAirParam1;
				float d = ((!(length > remainLength)) ? 1f : (remainLength / length));
				airLength *= d;
				slipLength *= d;
				length *= d;
				height *= d;
				Vector3 dp = (moveLinearToPosition - moveLinearFromPosition) / moveLinearLength;
				Vector3 first = GetPosition();
				Vector3 middle = first + dp * airLength;
				Vector3 last = first + dp * length;
				animeManager.Play(CharaAnime.Tumble1);
				Bezier2 bezier = new Bezier2(first, (first + middle) * 0.5f + Character.JumpVector * height, middle);
				float time = airLength / moveLinearSpeed;
				float t = 0f;
				while (t < time)
				{
					float dt = Time.deltaTime;
					t += dt;
					float a = Mathf.Clamp01(t / time);
					SetPosition(bezier.GetPointAtTime(a));
					yield return null;
				}
				SetPosition(middle);
				float time2 = character.slipParam1;
				float t2 = 0f;
				while (t2 < time2)
				{
					float dt2 = Time.deltaTime;
					t2 += dt2;
					float a2 = Mathf.Clamp01(t2 / time2);
					if (a2 > 0.5f)
					{
						a2 = (0f - a2 - a2) * (a2 - 2f) - 1f;
					}
					SetPosition(Vector3.Lerp(middle, last, a2));
					yield return null;
				}
				SetPosition(last);
				WaitAsync(UnityEngine.Random.Range(character.slipMinDownTime, character.slipMaxDownTime), false);
				yield return null;
				PlayAnimeAsync(CharaAnime.Tumble2);
				yield return null;
				SetContinueMoved();
			}
			else
			{
				PlayAnimeAsync(CharaAnime.Tumble);
				yield return null;
			}
		}
		if (!character.Escaping)
		{
			PlayAnimeAsync(CharaAnime.Angry);
			yield return null;
		}
	}

	protected IEnumerator WalkTapReaction()
	{
		CharaAnime currentAnime = animeManager.CurrentAnime;
		CharaAnime nextAnime = CharaAnime.None;
		switch (currentAnime)
		{
		case CharaAnime.Tumble:
			yield break;
		case CharaAnime.Angry:
			nextAnime = CharaAnime.Angry;
			break;
		default:
		{
			int per = UnityEngine.Random.Range(0, 100);
			nextAnime = ((per >= Param.GladInWalkingTap) ? ((per >= Param.GladInWalkingTap + Param.TumbleInWalkingTap) ? ((per >= Param.GladInWalkingTap + Param.TumbleInWalkingTap + Param.AngryInWalkingTap) ? CharaAnime.Surprise : CharaAnime.Angry) : CharaAnime.Tumble) : CharaAnime.Glad);
			break;
		}
		}
		PlayAnimeAsync(nextAnime, true);
		yield return null;
		if (nextAnime == CharaAnime.Tumble && UnityEngine.Random.Range(0, 100) < Param.AngryInTapTumble)
		{
			PlayAnimeAsync(CharaAnime.Angry);
			yield return null;
		}
	}

	protected void TryUseDecoparts()
	{
		if (GameController.GetDiffTime(character.LastUseDecopartsTime) >= character.UseDecopartsInterval)
		{
			DecopartsManager.Param usableDecoparts = DecopartsManager.GetUsableDecoparts(character);
			if (usableDecoparts != null)
			{
				ChangeState(usableDecoparts.state, usableDecoparts);
			}
		}
	}

	protected void KeepGotoNoNormalize(Vector3 position)
	{
		if (animeManager.CurrentAnime == CharaAnime.Run)
		{
			GotoRunningLinerNoNormalize(position);
		}
		else
		{
			GotoWalkLinerNoNormalize(position);
		}
	}

	protected void PlayAngryOrHeartBrokenAnimeAsync()
	{
		if (UnityEngine.Random.Range(0, 2) == 0)
		{
			PlayAnimeAsync(CharaAnime.Angry);
		}
		else
		{
			PlayAnimeAsync(CharaAnime.Heartbroken, 5);
		}
	}

	protected void PlayJumpMotionAsync(Vector3 toPosition, float moveSpeed = 7.2f, float jumpHeight = 3.4f)
	{
		Vector3 position = GetPosition();
		Vector3 middlePosition = (position + toPosition) * 0.5f;
		middlePosition.y = Mathf.Max(position.y, toPosition.y) + jumpHeight;
		RunAsyncAndBlockedResume(_PlayJumpMotion(position, middlePosition, toPosition, moveSpeed));
	}

	protected void HideShadow()
	{
		Transform transform = animeManager.shadow.transform;
		exSprite component = transform.GetComponent<exSprite>();
		component.color = new Color(1f, 1f, 1f, 0f);
	}

	protected void RestoreShadow()
	{
		Transform transform = animeManager.shadow.transform;
		exSprite component = transform.GetComponent<exSprite>();
		component.color = new Color(1f, 1f, 1f, 1f);
		transform.localPosition = DEFAULT_SHADOW_LOCALPOSITION;
	}

	private IEnumerator _PlayJumpMotion(Vector3 fromPosition, Vector3 middlePosition, Vector3 toPosition, float moveSpeed)
	{
		Bezier2 path = new Bezier2(fromPosition, middlePosition, toPosition);
		PlayAnimeAsync(CharaAnime.Jump1);
		yield return null;
		animeManager.PlayLoop(CharaAnime.Jump2);
		float time = path.GetLength() / moveSpeed;
		float invTime = 1f / time;
		float t = 0f;
		Transform shadowTransform = animeManager.shadow.transform;
		exSprite sprite = shadowTransform.GetComponent<exSprite>();
		bool shadowActived = shadowTransform.gameObject.activeSelf;
		bool beginShadowActived = shadowActived;
		Vector3 beginShadow = character.transform.position + DEFAULT_SHADOW_LOCALPOSITION;
		Vector3 endShadow = beginShadow + toPosition - fromPosition;
		float r = 0.2f;
		while (t < time)
		{
			float a = Mathf.Clamp01(t * invTime);
			bool active = false;
			if (a < r)
			{
				active = true;
				sprite.color = new Color(1f, 1f, 1f, 1f - a / r);
			}
			else if (a > 1f - r)
			{
				active = true;
				sprite.color = new Color(1f, 1f, 1f, (a - 1f + r) / r);
			}
			else
			{
				active = false;
			}
			if (beginShadowActived && shadowActived != active)
			{
				shadowActived = active;
				shadowTransform.gameObject.SetActive(active);
			}
			shadowTransform.position = Vector3.Lerp(beginShadow, endShadow, a);
			SetPosition(path.GetPointAtTime(a));
			t += Time.deltaTime;
			yield return null;
		}
		sprite.color = new Color(1f, 1f, 1f, 1f);
		shadowTransform.localPosition = DEFAULT_SHADOW_LOCALPOSITION;
		SetPosition(toPosition);
		PlayAnimeAsync(CharaAnime.Jump3);
		yield return null;
	}

	public void MoveLinearAsyncWithTime(Vector3 toPosition, float time)
	{
		RunAsyncAndBlockedResume(_MoveLinearAsync(toPosition, time));
	}

	public void MoveLinearAsync(Vector3 toPosition, float speed)
	{
		float time = ((Vector2)(GetPosition() - toPosition)).magnitude / speed;
		RunAsyncAndBlockedResume(_MoveLinearAsync(toPosition, time));
	}

	protected IEnumerator _MoveLinearAsync(Vector3 toPosition, float time)
	{
		float t = 0f;
		float invTime = 1f / time;
		Vector3 fromPosition = GetPosition();
		while (t < time)
		{
			SetPosition(Vector3.Lerp(fromPosition, toPosition, Mathf.Clamp01(t * invTime)));
			t += Time.deltaTime;
			yield return null;
		}
	}

	public void MoveRotateLinearAsync(Vector3 toPosition, float toRotate, float speed)
	{
		float time = ((Vector2)(GetPosition() - toPosition)).magnitude / speed;
		RunAsyncAndBlockedResume(_MoveRotateLinearAsync(toPosition, toRotate, time));
	}

	protected IEnumerator _MoveRotateLinearAsync(Vector3 toPosition, float toRotate, float time)
	{
		float t = 0f;
		float invTime = 1f / time;
		Vector3 fromPosition = GetPosition();
		float fromRotate = GetRotate();
		while (t < time)
		{
			float a = Mathf.Clamp01(t * invTime);
			SetPosition(Vector3.Lerp(fromPosition, toPosition, a));
			SetRotate(Mathf.LerpAngle(fromRotate, toRotate, a));
			t += Time.deltaTime;
			yield return null;
		}
	}

	public void GotoRunningOrWalkNoNormalizeIfAbort(Vector3 p)
	{
		if (!RequestingAbort())
		{
			GotoWalkLinerNoNormalize(p);
		}
		else
		{
			GotoRunningLinerNoNormalize(p);
		}
	}

	public void GotoRunningOrWalkNoNormalizeIfAbort(Vector3[] p)
	{
		if (!RequestingAbort())
		{
			GotoWalkLinerNoNormalize(p);
		}
		else
		{
			GotoRunningLinerNoNormalize(p);
		}
	}

	public void Escape(Vector3 escapePoint, int escapeLength = 3)
	{
		character.Escaping = true;
		RunAsyncAndBlockedResume(_EscapeRoutine(escapePoint, escapeLength), null, () =>
		{
			if (character != null)
			{
				character.Escaping = false;
			}
		});
	}

	public void BackToHomeOrEscape(Vector3 escapePoint, int escapeLength = 3)
	{
		character.Escaping = true;
		if (!RequestingAbort())
		{
			DecoHouse randomDecoHouse = DecoHouse.GetRandomDecoHouse();
			if (randomDecoHouse != null)
			{
				Exit();
				character.ChangeState(CharacterState.GotoDecoparts, new CharacterState_GotoDecoparts.Param(randomDecoHouse.GetComponent<ObjectManager>()));
				return;
			}
		}
		Escape(escapePoint, escapeLength);
	}

	private IEnumerator _EscapeRoutine(Vector3 escapePoint, int escapeLength)
	{
		Vector2 charaPosition = GetPosition();
		Vector2 escapePoint2 = escapePoint;
		Vector2 d = ((Vector2)escapePoint - charaPosition).normalized;
		int mapId = MapController.GetNearMapId(charaPosition);
		Vector2Int position = MapController.GetCoordinateByMapId(mapId);
		for (int retry = 0; retry < 2; retry++)
		{
			int length = escapeLength;
			int last = Mathf.Max(escapeLength - 2, 1);
			while (length >= last)
			{
				for (int x = 0; x <= length / 2; x++)
				{
					Vector2Int offset = new Vector2Int(x, length - x);
					for (int rotate = 0; rotate < 4; rotate++)
					{
						Vector2Int p = position + offset;
						if (MapController.Inside(p))
						{
							Vector2 go = MapController.GetPosition(p);
							if (IsMovable(go) && (retry != 0 || Vector2.Dot((go - charaPosition).normalized, d) < -0.85f))
							{
								GotoRunning(MapController.GetMapId(p));
								yield return null;
								yield break;
							}
						}
						int tmp = offset.x;
						offset.x = -offset.y;
						offset.y = tmp;
					}
				}
				length--;
			}
			yield return null;
		}
	}

	private IEnumerator ShudderRoutine(float time = 1.6f, float shakeLength = 0.07f, float shakeInterval = 0.08f)
	{
		float t = 0f;
		Vector3 current = GetPosition();
		for (int frame = 0; frame < 3; frame++)
		{
			animeManager.SetFrame(CharaAnime.Surprise, frame);
			WaitForSecond(0.16f);
			yield return null;
		}
		float rad = 0f;
		for (; t < time; t += shakeInterval)
		{
			rad += UnityEngine.Random.Range(0.85f, 1.15f) * (float)Math.PI;
			Vector3 to = current + new Vector3(Mathf.Cos(rad), Mathf.Sin(rad), 0f) * shakeLength;
			MoveLinearAsyncWithTime(to, shakeInterval);
			yield return null;
		}
	}

	public void Shudder(float time = 1.6f, float shakeLength = 0.07f, float shakeInterval = 0.08f)
	{
		Vector3 shaodowPosition = animeManager.shadow.transform.localPosition;
		animeManager.shadow.transform.localPosition = new Vector3(0f, -0.16f, 0.01f);
		RunAsyncAndBlockedResume(ShudderRoutine(time, shakeLength, shakeInterval), null, () =>
		{
			animeManager.shadow.transform.localPosition = shaodowPosition;
		});
	}

	protected void PlayJumpMotionToDynamicObjectAsync(GetBasePositionDelegate getBasePosition, Vector3 toOffset, float moveSpeed = 7.2f, float jumpHeight = 3.4f)
	{
		RunAsyncAndBlockedResume(PlayJumpMotionToDynamicObject(getBasePosition, toOffset, moveSpeed, jumpHeight));
	}

	private IEnumerator PlayJumpMotionToDynamicObject(GetBasePositionDelegate getBasePosition, Vector3 toPosition, float moveSpeed, float jumpHeight)
	{
		PlayAnimeAsync(CharaAnime.Jump1);
		yield return null;
		Vector3 basePosition = getBasePosition();
		Vector3 fromPosition = GetPosition() - basePosition;
		Vector3 middle = (fromPosition + toPosition) * 0.5f;
		middle.y = Mathf.Max(fromPosition.y, toPosition.y) + jumpHeight;
		Bezier2 path = new Bezier2(fromPosition, middle, toPosition);
		animeManager.PlayLoop(CharaAnime.Jump2);
		float time = path.GetLength() / moveSpeed;
		float invTime = 1f / time;
		float t = 0f;
		Transform shadowTransform = animeManager.shadow.transform;
		exSprite sprite = shadowTransform.GetComponent<exSprite>();
		bool shadowActived = shadowTransform.gameObject.activeSelf;
		bool beginShadowActived = shadowActived;
		Vector3 beginShadow = fromPosition + DEFAULT_SHADOW_LOCALPOSITION;
		Vector3 endShadow = toPosition + DEFAULT_SHADOW_LOCALPOSITION;
		float r = 0.2f;
		while (t < time)
		{
			float a = Mathf.Clamp01(t * invTime);
			bool active = false;
			if (a < r)
			{
				active = true;
				sprite.color = new Color(1f, 1f, 1f, 1f - a / r);
			}
			else if (a > 1f - r)
			{
				active = true;
				sprite.color = new Color(1f, 1f, 1f, (a - 1f + r) / r);
			}
			else
			{
				active = false;
			}
			if (beginShadowActived && shadowActived != active)
			{
				shadowActived = active;
				shadowTransform.gameObject.SetActive(active);
			}
			basePosition = getBasePosition();
			Vector3 charaPosition = basePosition + path.GetPointAtTime(a);
			shadowTransform.localPosition = Vector3.Lerp(beginShadow, endShadow, a) - charaPosition;
			SetPosition(charaPosition);
			t += Time.deltaTime;
			yield return null;
		}
		sprite.color = new Color(1f, 1f, 1f, 1f);
		shadowTransform.localPosition = DEFAULT_SHADOW_LOCALPOSITION;
		SetPosition(basePosition + toPosition);
		PlayAnimeAndMoveAsync(CharaAnime.Jump3, getBasePosition, toPosition, -1f);
		yield return null;
	}

	protected void LookAround(float time, bool enableFrontBack = true, float turnTime = 0.5f)
	{
		RunAsyncAndBlockedResume(_LookAround(time, enableFrontBack, turnTime));
	}

	private IEnumerator _LookAround(float time, bool enableFrontBack, float turnTime)
	{
		animeManager.PlayLoop(CharaAnime.Wait);
		if (!enableFrontBack)
		{
			character.SetFront();
		}
		float action = 0f;
		while (time > 0f && !RequestingAbort())
		{
			if (action > turnTime)
			{
				Character.DIRECTION beforeDirection = character.Direction;
				character.SetLeftOrRight(UnityEngine.Random.Range(0, 2) == 0);
				if (character.Direction != beforeDirection)
				{
					animeManager.UpdateImage();
				}
				if (enableFrontBack)
				{
					character.SetFrontOrBack(UnityEngine.Random.Range(0, 2) == 0);
				}
				action -= turnTime;
			}
			float dt = Time.deltaTime;
			time -= dt;
			action += dt;
			yield return null;
		}
	}

	protected void PlayJumpMotionToGroundAsync(Vector3 toPosition, GetBasePositionDelegate getBasePosition, Vector3 fromOffset, float moveSpeed = 7.2f, float jumpHeight = 3.4f)
	{
		RunAsyncAndBlockedResume(PlayJumpMotionToGround(() => toPosition, getBasePosition, fromOffset, moveSpeed, jumpHeight));
	}

	protected void PlayJumpMotionToGroundAsync(GetBasePositionDelegate toPositionGetter, GetBasePositionDelegate getBasePosition, Vector3 fromOffset, float moveSpeed = 7.2f, float jumpHeight = 3.4f)
	{
		RunAsyncAndBlockedResume(PlayJumpMotionToGround(toPositionGetter, getBasePosition, fromOffset, moveSpeed, jumpHeight));
	}

	private IEnumerator PlayJumpMotionToGround(GetBasePositionDelegate toPositionGetter, GetBasePositionDelegate getBasePosition, Vector3 fromOffset, float moveSpeed, float jumpHeight)
	{
		PlayAnimeAndMoveAsync(CharaAnime.Jump1, getBasePosition, fromOffset, -1f);
		yield return null;
		Vector3 basePosition = getBasePosition() + fromOffset;
		Vector3 toPosition = toPositionGetter();
		Vector3 fromPosition = basePosition;
		Vector3 middle = (fromPosition + toPosition) * 0.5f;
		middle.y = Mathf.Max(fromPosition.y, toPosition.y) + jumpHeight;
		Bezier2 path = new Bezier2(fromPosition, middle, toPosition);
		animeManager.PlayLoop(CharaAnime.Jump2);
		float time = path.GetLength() / moveSpeed;
		float invTime = 1f / time;
		float t = 0f;
		Transform shadowTransform = animeManager.shadow.transform;
		exSprite sprite = shadowTransform.GetComponent<exSprite>();
		bool shadowActived = shadowTransform.gameObject.activeSelf;
		bool beginShadowActived = shadowActived;
		Vector3 beginShadow = fromPosition + DEFAULT_SHADOW_LOCALPOSITION;
		Vector3 endShadow = toPosition + DEFAULT_SHADOW_LOCALPOSITION;
		float r = 0.2f;
		while (t < time)
		{
			float a = Mathf.Clamp01(t * invTime);
			bool active = false;
			if (a < r)
			{
				active = true;
				sprite.color = new Color(1f, 1f, 1f, 1f - a / r);
			}
			else if (a > 1f - r)
			{
				active = true;
				sprite.color = new Color(1f, 1f, 1f, (a - 1f + r) / r);
			}
			else
			{
				active = false;
			}
			if (beginShadowActived && shadowActived != active)
			{
				shadowActived = active;
				shadowTransform.gameObject.SetActive(active);
			}
			Vector3 charaPosition = path.GetPointAtTime(a);
			shadowTransform.localPosition = Vector3.Lerp(beginShadow, endShadow, a) - charaPosition;
			SetPosition(charaPosition);
			t += Time.deltaTime;
			yield return null;
		}
		sprite.color = new Color(1f, 1f, 1f, 1f);
		shadowTransform.localPosition = DEFAULT_SHADOW_LOCALPOSITION;
		SetPosition(toPosition);
		PlayAnimeAsync(CharaAnime.Jump3);
		yield return null;
	}

	protected void PlaySleep(CharaAnime anime, int repeatCnt)
	{
		RunAsyncAndBlockedResume(PlaySleepAnime(anime, repeatCnt));
	}

	private IEnumerator PlaySleepAnime(CharaAnime anim, int repeat)
	{
		PlayAnimeAsync(CharaAnime.SleepBegin);
		yield return null;
		animeManager.PlayLoop(anim);
		float totalTime = animeManager.GetAnimeLength(anim) * (float)repeat;
		for (float t = 0f; t < totalTime; t += Time.deltaTime)
		{
			RequestingAbort();
			yield return null;
		}
		yield return null;
		PlayAnimeAsync(CharaAnime.SleepEnd);
		yield return null;
	}

	protected void Jump(Vector3 target, float height, bool tumble = true, bool normalizePosition = true)
	{
		tapJumping = false;
		Character.ROUTINE_TRAITS traits = (Character.ROUTINE_TRAITS)7;
		RunAsyncAndBlockedResume(_Jump(target, height, tumble, normalizePosition), traits, TapReactionContext.CreateImmediate(JumpTap));
	}

	protected void Jump(Vector3 target)
	{
		float num = character.JumpHeight;
		Vector3 position = GetPosition();
		Vector3 normalized = (target - position).normalized;
		Vector3 vector = (position + target) * 0.5f;
		float x = normalized.x;
		normalized.x = 0f - normalized.y;
		normalized.y = x;
		if (MapController.IsHighFenceObject(MapController.GetGrid(vector + normalized)) && MapController.IsHighFenceObject(MapController.GetGrid(vector - normalized)))
		{
			num += 1.5f;
		}
		Jump(target, num);
	}

	private void JumpTap()
	{
		tapJumping = true;
	}

	private IEnumerator _Jump(Vector3 target, float height, bool tumble = true, bool normalizePosition = true)
	{
		Transform charaTransform = character.transform;
		if (normalizePosition)
		{
			target = NormalizePosition(target);
		}
		Vector3 fromPosition = charaTransform.localPosition;
		Character.DIRECTION direction = character.GetDirectionByVector(target - fromPosition);
		Transform shadow = character.transform.Find("Shadow");
		Vector3 shadowLocalPosition = shadow.localPosition;
		Vector3 shadowBeginPositon = character.transform.position + shadowLocalPosition;
		Vector3 shadowEndPosition = character.transform.position + (target - fromPosition) + shadow.localPosition;
		Bezier2 bezier = new Bezier2(fromPosition, (fromPosition + target) * 0.5f + Character.JumpVector * height, target);
		character.Direction = direction;
		PlayAnimeAsync(CharaAnime.Jump1, true);
		yield return null;
		character.Direction = direction;
		animeManager.Play(CharaAnime.Jump2);
		float speed = 9.748491f;
		float time = bezier.GetLength() / speed;
		for (float t = 0f; t <= time; t += Time.deltaTime)
		{
			float a = Mathf.Clamp01(t / time);
			charaTransform.localPosition = bezier.GetPointAtTime(a);
			shadow.position = Vector3.Lerp(shadowBeginPositon, shadowEndPosition, a);
			yield return null;
		}
		shadow.localPosition = shadowLocalPosition;
		charaTransform.localPosition = target;
		tumble &= UnityEngine.Random.Range(0, 100) < Param.TumbleAfterJump;
		character.Direction = direction;
		if (!tumble && !tapJumping)
		{
			PlayAnimeAsync(CharaAnime.Jump3, true);
			yield return null;
			yield break;
		}
		PlayAnimeAsync(CharaAnime.Tumble, true);
		yield return null;
		if (tapJumping && UnityEngine.Random.Range(0, 100) < Param.AngryAfterTapTumble)
		{
			PlayAnimeAsync(CharaAnime.Angry);
			yield return null;
		}
	}

	protected bool JumpToSpace()
	{
		MapGridController[] mapGrid = MapController.m_MapGrid;
		Vector3 position = GetPosition();
		int mapId = MapController.Position2NearMapId(position);
		Vector2Int coordinateByMapId = MapController.GetCoordinateByMapId(mapId);
		int i = 0;
		int num = 0;
		for (; i < groupCount.Length; i++)
		{
			float num2 = float.MaxValue;
			Vector3 target = position;
			for (int j = 0; j < groupCount[i]; j++)
			{
				Vector2Int vector2Int = coordinateByMapId + moveProposed[num++];
				if (!MapController.Inside(vector2Int))
				{
					continue;
				}
				for (int k = 0; k < adjustGrids.Length; k++)
				{
					MapGridController grid = MapController.GetGrid(vector2Int + adjustGrids[k]);
					MapGridController grid2 = MapController.GetGrid(vector2Int + adjustGrids[(k + 1) % adjustGrids.Length]);
					bool jump;
					bool highcost;
					if (MapController.IsThroughObject(grid, grid2, out jump, out highcost))
					{
						Vector3 positionByMapId = GetPositionByMapId(MapController.GetMapId(vector2Int));
						float sqrMagnitude = (position - positionByMapId).sqrMagnitude;
						if (num2 > sqrMagnitude)
						{
							num2 = sqrMagnitude;
							target = positionByMapId;
						}
					}
				}
			}
			if (num2 != float.MaxValue)
			{
				Jump(target);
				ResetMove();
				return true;
			}
		}
		return false;
	}

	protected void GotoRunning(int grid, bool disableTapReaction = false)
	{
		_ResetMoveState();
		RunAsyncAndBlockedResume(_Goto(grid, character.RunningSpeed), _GetRunningTapReaction(disableTapReaction));
	}

	protected void GotoRunningWithWarpOnInvisible(int grid, bool disableTapReaction = false)
	{
		_ResetMoveState();
		RunAsyncAndBlockedResume(_Goto(grid, character.RunningSpeed, true), _GetRunningTapReaction(disableTapReaction));
	}

	protected void GotoWalk(int grid, TapReactionContext tapReaction = null)
	{
		_ResetMoveState();
		RunAsyncAndBlockedResume(_Goto(grid, character.WalkSpeed), tapReaction);
	}

	protected void GotoWalk(ObjectManager obj, Vector2Int[] offsets, TapReactionContext tapReaction = null)
	{
		_ResetMoveState();
		RunAsyncAndBlockedResume(_GotoObject(obj, offsets, character.WalkSpeed), tapReaction);
	}

	protected void GotoWalkLiner(Vector3 target, TapReactionContext tapReaction = null)
	{
		_ResetMoveState();
		RunAsyncAndBlockedResume(_MoveLiner(target, character.WalkSpeed), tapReaction);
	}

	protected void GotoRunningLiner(Vector3 target, bool disableTapReaction = false, bool normalizePosition = true)
	{
		_ResetMoveState();
		RunAsyncAndBlockedResume(_MoveLiner(target, character.RunningSpeed, normalizePosition), _GetRunningTapReaction(disableTapReaction));
	}

	protected void GotoRunningLinerNoDirection(Vector3 target, bool disableTapReaction = false, bool normalizePosition = true, bool noDirection = true)
	{
		_ResetMoveState();
		RunAsyncAndBlockedResume(_MoveLiner(target, character.RunningSpeed, normalizePosition, false, noDirection), _GetRunningTapReaction(disableTapReaction));
	}

	protected void GotoWalkLiner(Vector3[] targets, TapReactionContext tapReaction = null)
	{
		_ResetMoveState();
		RunAsyncAndBlockedResume(_MoveLiner(targets, character.WalkSpeed), tapReaction);
	}

	protected void GotoRunningLiner(Vector3[] targets, bool disableTapReaction = false, bool normalizePosition = true)
	{
		_ResetMoveState();
		RunAsyncAndBlockedResume(_MoveLiner(targets, character.RunningSpeed, normalizePosition), _GetRunningTapReaction(disableTapReaction));
	}

	protected void GotoWalkLinerNoNormalize(Vector3 target, TapReactionContext tapReaction = null, float speedCoff = 1f)
	{
		_ResetMoveState();
		RunAsyncAndBlockedResume(_MoveLiner(target, character.WalkSpeed * speedCoff, false), tapReaction);
	}

	protected void GotoWalkLinerNoNormalize(Vector3[] targets, TapReactionContext tapReaction = null)
	{
		_ResetMoveState();
		RunAsyncAndBlockedResume(_MoveLiner(targets, character.WalkSpeed, false), tapReaction);
	}

	protected void GotoRunningLinerNoNormalize(Vector3 target, bool disableTapReaction = false, float speedCoff = 1f)
	{
		_ResetMoveState();
		RunAsyncAndBlockedResume(_MoveLiner(target, character.RunningSpeed * speedCoff, false), _GetRunningTapReaction(disableTapReaction));
	}

	protected void GotoRunningLinerNoNormalize(Vector3[] targets, bool disableTapReaction = false)
	{
		_ResetMoveState();
		RunAsyncAndBlockedResume(_MoveLiner(targets, character.RunningSpeed, false), _GetRunningTapReaction(disableTapReaction));
	}

	protected void GotoTumbleLiner(Vector3 target, bool normalizePosition = true)
	{
		GotoTumbleLiner(new Vector3[1] { target }, normalizePosition);
	}

	protected void GotoTumbleLiner(Vector3[] target, bool normalizePosition = true)
	{
		_ResetMoveState();
		RunAsyncAndBlockedResume(_MoveLinerZusaa(target, character.RunningSpeed, normalizePosition));
	}

	protected void GotoWalkReflectionLiner(Vector3 target, bool front = false, bool normalizePosition = true)
	{
		GoToWalkReflectionLiner(new Vector3[1] { target }, front, normalizePosition);
	}

	protected void GoToWalkReflectionLiner(Vector3[] target, bool front = false, bool normalizePosition = true)
	{
		_ResetMoveState();
		RunAsyncAndBlockedResume(_MoveLinerWithReflection(target, character.WalkSpeed, front, normalizePosition));
	}

	protected void GotoLinerAssignedCharaAnime(Vector3 target, CharaAnime anime = CharaAnime.None, bool normalizePosition = true, bool noDirection = false, TapReactionContext tapReaction = null)
	{
		_ResetMoveState();
		bool noDirection2 = noDirection;
		RunAsyncAndBlockedResume(_MoveLinerWithAssignedAnime(target, character.WalkSpeed, anime, normalizePosition, false, noDirection2), tapReaction);
	}

	protected void GotoRunning(ObjectManager obj, Vector2Int[] offsets, bool disableTapReaction = false)
	{
		_ResetMoveState();
		RunAsyncAndBlockedResume(_GotoObject(obj, offsets, character.RunningSpeed), _GetRunningTapReaction(disableTapReaction));
	}

	protected void GotoRunning(ObjectManager obj, Vector3 offset, bool disableTapReaction = false)
	{
		_ResetMoveState();
		RunAsyncAndBlockedResume(_GotoObject(obj, new Vector3[1] { offset }, character.RunningSpeed), _GetRunningTapReaction(disableTapReaction));
	}

	protected void GotoRunning(ObjectManager obj, Vector3[] offsets, bool disableTapReaction = false)
	{
		_ResetMoveState();
		RunAsyncAndBlockedResume(_GotoObject(obj, offsets, character.RunningSpeed), _GetRunningTapReaction(disableTapReaction));
	}

	protected void GotoWalk(ObjectManager obj, Vector3[] offsets, TapReactionContext tapReaction = null)
	{
		_ResetMoveState();
		RunAsyncAndBlockedResume(_GotoObject(obj, offsets, character.WalkSpeed), tapReaction);
	}

	private TapReactionContext _GetRunningTapReaction(bool disable)
	{
		return (!disable) ? TapReactionContext.CreateRoutine(RunningTapReaction) : null;
	}

	private IEnumerator _Goto(int targetGrid, float speed, bool warpOnInvisible = false)
	{
		int currentGrid = MapController.Position2NearMapId(GetPosition());
		if (targetGrid == currentGrid)
		{
			Vector3 toPosition = GetPositionByMapId(targetGrid);
			if (toPosition != GetPosition())
			{
				RunAsyncAndBlockedResume(_MoveLiner(toPosition, speed));
				yield return null;
			}
			yield break;
		}
		CalculatePath(currentGrid, targetGrid);
		CharaAnime anime = _GetMoveAnime(speed);
		while (currentGrid != targetGrid)
		{
			animeManager.PlayLoop(anime);
			Vector3 targetPosition;
			PATH next = _GetNextMovePosition(out targetPosition);
			if (!next.slope)
			{
				_Move(targetPosition, speed, next.jump, warpOnInvisible);
				yield return null;
			}
			else
			{
				_MoveSlope(targetPosition);
				yield return null;
			}
			currentGrid = next.grid;
		}
	}

	private IEnumerator _GotoObject(ObjectManager obj, Vector3[] offsets, float speed)
	{
		ResetObjectMoved();
		if (obj != null && !obj.IsReady())
		{
			yield break;
		}
		while (obj != null)
		{
			Vector3 currentPosition = GetPosition();
			Vector3 objPosition = obj.transform.localPosition;
			Vector3 lastTargetPosition = currentPosition;
			float nearDistance = float.MaxValue;
			foreach (Vector3 off in offsets)
			{
				Vector3 p = off + objPosition;
				if (MapController.Inside(p))
				{
					float distance = (currentPosition - p).sqrMagnitude;
					if (!(nearDistance <= distance))
					{
						nearDistance = distance;
						lastTargetPosition = p;
					}
				}
			}
			lastTargetPosition = NormalizePosition(lastTargetPosition);
			int currentGrid = MapController.Position2NearMapId(currentPosition);
			int lastTargetGrid = MapController.Position2NearMapId(lastTargetPosition);
			CalculatePath(currentGrid, lastTargetGrid);
			CharaAnime anime = _GetMoveAnime(speed);
			ResetObjectMoved();
			while (GetPosition() != lastTargetPosition && !IsObjectMoved())
			{
				if (IsObjectDestroyed() || IsResetMoved())
				{
					yield break;
				}
				animeManager.PlayLoop(anime);
				currentPosition = GetPosition();
				Vector3 targetPosition;
				int nextGrid;
				bool jump;
				bool slope;
				if (PathEmpty() || IsLinearMovable(currentPosition, lastTargetPosition))
				{
					PathClear();
					targetPosition = lastTargetPosition;
					nextGrid = lastTargetGrid;
					jump = false;
					slope = false;
					MoveOnLastLinear = true;
				}
				else
				{
					PATH path = _GetNextMovePosition(out targetPosition);
					nextGrid = path.grid;
					jump = path.jump;
					slope = path.slope;
				}
				if (!slope)
				{
					_Move(targetPosition, speed, jump, false);
					yield return null;
				}
				else
				{
					_MoveSlope(targetPosition);
					yield return null;
				}
				currentGrid = nextGrid;
			}
			if (GetPosition() == lastTargetPosition && !IsObjectMoved())
			{
				break;
			}
		}
	}

	private void _Move(Vector3 position, float speed, bool jump, bool warpOnInvisible_)
	{
		if (!jump)
		{
			bool warpOnInvisible = warpOnInvisible_;
			RunAsyncAndBlockedResume(_MoveLiner(position, speed, true, warpOnInvisible));
		}
		else
		{
			Jump(position);
		}
	}

	private void _ResetMoveState()
	{
		MoveOnLastLinear = false;
		inMoveLinear = false;
		resetMoved = false;
		continueMoved = false;
	}

	private IEnumerator _GotoObject(ObjectManager obj, Vector2Int[] offsets, float speed)
	{
		ResetObjectMoved();
		while (obj != null)
		{
			if (IsTurn())
			{
				for (int i = 0; i < offsets.Length; i++)
				{
					offsets[i].x = -offsets[i].x;
				}
			}
			int currentGrid = MapController.Position2NearMapId(GetPosition());
			Vector2Int basePosition = MapController.GetCoordinateByMapId(obj.m_MapId);
			Vector2Int currentPosition = MapController.GetCoordinateByMapId(currentGrid);
			Vector2Int position = currentPosition;
			int nearDistance = int.MaxValue;
			foreach (Vector2Int offset in offsets)
			{
				Vector2Int p = basePosition + offset;
				if (MapController.Inside(p))
				{
					Vector2Int d = p - currentPosition;
					int distance = Mathf.Max(Mathf.Abs(d.x), Mathf.Abs(d.y));
					if (nearDistance > distance)
					{
						nearDistance = distance;
						position = p;
					}
				}
			}
			if (nearDistance == int.MaxValue)
			{
				animeManager.PlayLoop(CharaAnime.Wait);
				yield return null;
				continue;
			}
			int targetGrid = MapController.GetMapId(position);
			Vector3 lastPosition = GetPositionByMapId(targetGrid);
			if (GetPosition() == lastPosition)
			{
				break;
			}
			CalculatePath(currentGrid, targetGrid);
			CharaAnime anime = _GetMoveAnime(speed);
			ResetObjectMoved();
			while (!IsObjectMoved())
			{
				if (IsObjectDestroyed() || IsResetMoved())
				{
					yield break;
				}
				animeManager.PlayLoop(anime);
				Vector3 nextPosition;
				PATH next = _GetNextMovePosition(out nextPosition);
				MoveOnLastLinear = next.grid == targetGrid;
				if (!next.slope)
				{
					_Move(nextPosition, speed, next.jump, false);
					yield return null;
				}
				else
				{
					_MoveSlope(nextPosition);
					yield return null;
				}
				if (GetPosition() == lastPosition)
				{
					yield break;
				}
			}
		}
	}

	private CharaAnime _GetMoveAnime(float speed)
	{
		return (!(speed > (character.WalkSpeed + character.RunningSpeed) * 0.5f)) ? CharaAnime.Walk : CharaAnime.Run;
	}

	private IEnumerator _MoveLiner(Vector3 target, float speed, bool normalizePosition = true, bool warpOnInvisible = false, bool noDirection = false)
	{
		return _MoveLiner(new Vector3[1] { target }, speed, normalizePosition, warpOnInvisible, noDirection);
	}

	private IEnumerator _MoveLinerWithAssignedAnime(Vector3 target, float speed, CharaAnime anime, bool normalizePosition = true, bool warpOnInvisible = false, bool noDirection = false)
	{
		return _MoveLinerWithAssignedAnime(new Vector3[1] { target }, speed, anime, normalizePosition, warpOnInvisible, noDirection);
	}

	protected bool IsResetMoved()
	{
		return resetMoved;
	}

	protected void ResetMove()
	{
		resetMoved = true;
	}

	protected void SetContinueMoved()
	{
		continueMoved = true;
	}

	private IEnumerator _MoveLiner(Vector3[] targets, float speed, bool normalizePosition = true, bool warpOnInvisible = false, bool noDirection = false)
	{
		continueMoved = false;
		resetMoved = false;
		Transform charaTransform = character.transform;
		inMoveLinear = true;
		moveLinearParsent = 0f;
		moveLinearSpeed = speed;
		Renderer renderer = null;
		Camera camera = null;
		if (warpOnInvisible)
		{
			renderer = character.GetComponent<Renderer>();
			camera = GameCamera.Get();
		}
		for (int targetIndex = 0; targetIndex < targets.Length; targetIndex++)
		{
			Vector3 target = targets[targetIndex];
			if (normalizePosition)
			{
				target = NormalizePosition(target);
			}
			Vector3 fromPosition;
			while (true)
			{
				fromPosition = (moveLinearFromPosition = charaTransform.localPosition);
				Vector3 move = target - fromPosition;
				Character.DIRECTION direction = ((!noDirection) ? character.GetDirectionByVector(move) : character.Direction);
				moveLinearLength = ((Vector2)move).magnitude;
				if (!(moveLinearLength > 0.0001f))
				{
					break;
				}
				moveLinearToPosition = target;
				float time = moveLinearLength / speed;
				float rtime = 1f / time;
				float t = 0f;
				CharaAnime anime = _GetMoveAnime(speed);
				while (true)
				{
					if (IsObjectMoved() || IsResetMoved() || IsObjectDestroyed())
					{
						yield break;
					}
					if (continueMoved)
					{
						break;
					}
					float dt = Time.deltaTime;
					if (renderer != null && !renderer.isVisible)
					{
						dt *= 32f;
						for (int retry = 0; retry < 4; retry++)
						{
							Vector3 next = Vector3.Lerp(fromPosition, target, Mathf.Clamp01((t + dt) * rtime));
							Vector3 view = camera.WorldToViewportPoint(next);
							float x = view.x;
							float y = view.y;
							if (x < 0f || 1f < x || y < 0f || 1f < y)
							{
								break;
							}
							dt *= 0.5f;
						}
					}
					t += dt;
					if (t >= time)
					{
						goto end_IL_00fa;
					}
					Character.DIRECTION beforeDirection = character.Direction;
					character.Direction = direction;
					animeManager.PlayLoop(anime);
					if (character.Direction != beforeDirection)
					{
						animeManager.UpdateImage();
					}
					Vector3 cur = Vector3.Lerp(fromPosition, target, moveLinearParsent = Mathf.Clamp01(t * rtime));
					if (normalizePosition)
					{
						cur = NormalizePosition(cur);
					}
					charaTransform.localPosition = cur;
					yield return null;
				}
				continueMoved = false;
				continue;
				end_IL_00fa:
				break;
			}
			fromPosition = target;
			charaTransform.localPosition = target;
		}
	}

	private IEnumerator _MoveLinerZusaa(Vector3[] targets, float speed, bool isEnableNormalizePosition = true)
	{
		continueMoved = false;
		resetMoved = false;
		Transform charaTransform = character.transform;
		inMoveLinear = true;
		moveLinearParsent = 0f;
		moveLinearSpeed = speed;
		foreach (Vector3 target in targets)
		{
			Vector3 move = target - (moveLinearFromPosition = charaTransform.localPosition);
			Character.DIRECTION direction = character.GetDirectionByVector(move);
			moveLinearLength = move.magnitude;
			if (moveLinearLength > 0.0001f)
			{
				moveLinearToPosition = target;
				float remainLength = moveLinearLength;
				if (remainLength > 0.1f)
				{
					float airLength = moveLinearSpeed * character.slipAirParam2;
					float slipLength = moveLinearSpeed * character.slipParam1;
					float length = airLength + slipLength;
					float height = character.slipAirParam1;
					float d = ((!(length > remainLength)) ? 1f : (remainLength / length));
					airLength *= d;
					slipLength *= d;
					length *= d;
					height *= d;
					Vector3 dp = (moveLinearToPosition - moveLinearFromPosition) / moveLinearLength;
					Vector3 first = GetPosition();
					Vector3 middle = first + dp * airLength;
					Vector3 last = target;
					animeManager.Play(CharaAnime.Tumble1);
					Bezier2 bezier = new Bezier2(first, (first + middle) * 0.5f + Character.JumpVector * height, middle);
					float time = airLength / moveLinearSpeed;
					float t = 0f;
					while (t < time)
					{
						float dt = Time.deltaTime;
						t += dt;
						float a = Mathf.Clamp01(t / time);
						if (isEnableNormalizePosition)
						{
							SetPosition(NormalizePosition(bezier.GetPointAtTime(a)));
						}
						else
						{
							SetPosition(bezier.GetPointAtTime(a));
						}
						yield return null;
					}
					if (isEnableNormalizePosition)
					{
						SetPosition(NormalizePosition(middle));
					}
					else
					{
						SetPosition(middle);
					}
					float time2 = character.slipParam1;
					float t2 = 0f;
					while (t2 < time2)
					{
						float dt2 = Time.deltaTime;
						t2 += dt2;
						float a2 = Mathf.Clamp01(t2 / time2);
						if (a2 > 0.5f)
						{
							a2 = (0f - a2 - a2) * (a2 - 2f) - 1f;
						}
						if (isEnableNormalizePosition)
						{
							SetPosition(NormalizePosition(Vector3.Lerp(middle, last, a2)));
						}
						else
						{
							SetPosition(Vector3.Lerp(middle, last, a2));
						}
						yield return null;
					}
					if (isEnableNormalizePosition)
					{
						SetPosition(NormalizePosition(last));
					}
					else
					{
						SetPosition(last);
					}
					WaitAsync(UnityEngine.Random.Range(character.slipMinDownTime, character.slipMaxDownTime), false);
					yield return null;
					PlayAnimeAsync(CharaAnime.Tumble2);
					yield return null;
					SetContinueMoved();
				}
			}
			Vector3 fromPosition = target;
			charaTransform.localPosition = target;
		}
	}

	private IEnumerator _MoveLinerWithReflection(Vector3[] targets, float speed, bool front = false, bool normalizePosition = true, bool warpOnInvisible = false)
	{
		continueMoved = false;
		resetMoved = false;
		Transform charaTransform = character.transform;
		inMoveLinear = true;
		moveLinearParsent = 0f;
		moveLinearSpeed = speed;
		Renderer renderer = null;
		Camera camera = null;
		if (warpOnInvisible)
		{
			renderer = character.GetComponent<Renderer>();
			camera = GameCamera.Get();
		}
		for (int targetIndex = 0; targetIndex < targets.Length; targetIndex++)
		{
			Vector3 target = targets[targetIndex];
			if (normalizePosition)
			{
				target = NormalizePosition(target);
			}
			Vector3 fromPosition;
			while (true)
			{
				fromPosition = (moveLinearFromPosition = charaTransform.localPosition);
				Vector3 move = target - fromPosition;
				Character.DIRECTION direction = character.GetDirectionByVector(move);
				moveLinearLength = ((Vector2)move).magnitude;
				if (!(moveLinearLength > 0.0001f))
				{
					break;
				}
				moveLinearToPosition = target;
				float time = moveLinearLength / speed;
				float rtime = 1f / time;
				float t = 0f;
				CharaAnime anime = ((!front) ? CharaAnime.ReflectionWalkBack : CharaAnime.ReflectionWalkFront);
				while (true)
				{
					if (IsObjectMoved() || IsResetMoved() || IsObjectDestroyed())
					{
						yield break;
					}
					if (continueMoved)
					{
						break;
					}
					float dt = Time.deltaTime;
					if (renderer != null && !renderer.isVisible)
					{
						dt *= 32f;
						for (int retry = 0; retry < 4; retry++)
						{
							Vector3 next = Vector3.Lerp(fromPosition, target, Mathf.Clamp01((t + dt) * rtime));
							Vector3 view = camera.WorldToViewportPoint(next);
							float x = view.x;
							float y = view.y;
							if (x < 0f || 1f < x || y < 0f || 1f < y)
							{
								break;
							}
							dt *= 0.5f;
						}
					}
					t += dt;
					if (t >= time)
					{
						goto end_IL_00fa;
					}
					character.Direction = direction;
					animeManager.PlayLoop(anime);
					Vector3 cur = Vector3.Lerp(fromPosition, target, moveLinearParsent = Mathf.Clamp01(t * rtime));
					if (normalizePosition)
					{
						cur = NormalizePosition(cur);
					}
					charaTransform.localPosition = cur;
					yield return null;
				}
				continueMoved = false;
				continue;
				end_IL_00fa:
				break;
			}
			fromPosition = target;
			charaTransform.localPosition = target;
		}
	}

	private IEnumerator _MoveLinerWithAssignedAnime(Vector3[] targets, float speed, CharaAnime anime = CharaAnime.None, bool normalizePosition = true, bool warpOnInvisible = false, bool noDirection = false)
	{
		continueMoved = false;
		resetMoved = false;
		Transform charaTransform = character.transform;
		inMoveLinear = true;
		moveLinearParsent = 0f;
		moveLinearSpeed = speed;
		Renderer renderer = null;
		Camera camera = null;
		if (warpOnInvisible)
		{
			renderer = character.GetComponent<Renderer>();
			camera = GameCamera.Get();
		}
		for (int targetIndex = 0; targetIndex < targets.Length; targetIndex++)
		{
			Vector3 target = targets[targetIndex];
			if (normalizePosition)
			{
				target = NormalizePosition(target);
			}
			Vector3 fromPosition;
			while (true)
			{
				fromPosition = (moveLinearFromPosition = charaTransform.localPosition);
				Vector3 move = target - fromPosition;
				Character.DIRECTION direction = ((!noDirection) ? character.GetDirectionByVector(move) : character.Direction);
				moveLinearLength = ((Vector2)move).magnitude;
				if (!(moveLinearLength > 0.0001f))
				{
					break;
				}
				moveLinearToPosition = target;
				float time = moveLinearLength / speed;
				float rtime = 1f / time;
				float t = 0f;
				while (true)
				{
					if (IsObjectMoved() || IsResetMoved() || IsObjectDestroyed())
					{
						yield break;
					}
					if (continueMoved)
					{
						break;
					}
					float dt = Time.deltaTime;
					if (renderer != null && !renderer.isVisible)
					{
						dt *= 32f;
						for (int retry = 0; retry < 4; retry++)
						{
							Vector3 next = Vector3.Lerp(fromPosition, target, Mathf.Clamp01((t + dt) * rtime));
							Vector3 view = camera.WorldToViewportPoint(next);
							float x = view.x;
							float y = view.y;
							if (x < 0f || 1f < x || y < 0f || 1f < y)
							{
								break;
							}
							dt *= 0.5f;
						}
					}
					t += dt;
					if (t >= time)
					{
						goto end_IL_00fa;
					}
					character.Direction = direction;
					if (anime != CharaAnime.None)
					{
						animeManager.PlayLoop(anime);
					}
					Vector3 cur = Vector3.Lerp(fromPosition, target, moveLinearParsent = Mathf.Clamp01(t * rtime));
					if (normalizePosition)
					{
						cur = NormalizePosition(cur);
					}
					charaTransform.localPosition = cur;
					yield return null;
				}
				continueMoved = false;
				continue;
				end_IL_00fa:
				break;
			}
			fromPosition = target;
			charaTransform.localPosition = target;
		}
	}

	protected bool IsObjectMoved()
	{
		return moved;
	}

	protected bool IsObjectDestroyed()
	{
		if (!setMoveTargetObject)
		{
			return false;
		}
		return moveTargetObjectManager == null;
	}

	protected void ResetObjectMoved()
	{
		if (!_IsMoving())
		{
			moved = false;
		}
		if (moveTargetObjectManager != null)
		{
			turn = moveTargetObjectManager.TurnFlag;
		}
		_ResetMoveState();
	}

	private bool IsTurn()
	{
		if (moveTargetObjectManager == null)
		{
			return false;
		}
		return turn != moveTargetObjectManager.TurnFlag;
	}

	private bool _IsMoving()
	{
		if (moveTargetObjectManager == null)
		{
			return false;
		}
		return !moveTargetObjectManager.IsFixed() || moveTargetMapId != moveTargetObjectManager.m_MapId;
	}

	protected void RegisterMoveTarget(ObjectManager obj)
	{
		moveTargetObjectManager = obj;
		moveTargetMapId = obj.m_MapId;
		interruptHandle = RegisterInterrupt(_IsMoving, _WaitFixedObject);
		moved = false;
		if (obj != null)
		{
			setMoveTargetObject = true;
		}
	}

	protected void UnregisterMoveTarget()
	{
		if (interruptHandle != null)
		{
			UnregisterInterrupt(interruptHandle);
			interruptHandle = null;
		}
		moved = false;
		moveTargetObjectManager = null;
		setMoveTargetObject = false;
	}

	private IEnumerator _WaitFixedObject()
	{
		if (!(moveTargetObjectManager == null))
		{
			moved = true;
			character.SetFront();
			animeManager.PlayLoop(CharaAnime.Wait);
			while (!moveTargetObjectManager.IsFixed())
			{
				yield return null;
			}
			moveTargetMapId = moveTargetObjectManager.m_MapId;
		}
	}

	private static Vector2Int _Position2Corrdinate(Vector2 pos)
	{
		Vector2 vector = MapController.WorldPosition2GridPosition(pos);
		int value = Mathf.FloorToInt(vector.x);
		int value2 = Mathf.FloorToInt(vector.y);
		int mapColumn = MapColumn;
		return new Vector2Int(Mathf.Clamp(value, 0, mapColumn - 1), Mathf.Clamp(value2, 0, mapColumn - 1));
	}

	private PATH _GetNextMovePosition(out Vector3 outPosition)
	{
		Vector3 position = GetPosition();
		PATH result = PathPop();
		Vector3 vector = GetPositionByMapId(result.grid);
		if (result.jump || result.slope)
		{
			outPosition = vector;
			return result;
		}
		while (!PathEmpty())
		{
			PATH pATH = PathPeek();
			if (result.jump || result.slope)
			{
				break;
			}
			Vector3 positionByMapId = GetPositionByMapId(pATH.grid);
			if (!IsLinearMovable(position, positionByMapId))
			{
				break;
			}
			vector = positionByMapId;
			result = pATH;
			PathPop();
		}
		outPosition = vector;
		return result;
	}

	private static bool IsLinearMovable(Vector2 fromPosition, Vector2 toPosition)
	{
		Vector2 vector = toPosition - fromPosition;
		float num = vector.magnitude;
		if (num < 0.0001f)
		{
			return IsMovable(fromPosition);
		}
		vector /= num;
		Vector2 vector2 = vector * 0.1f;
		fromPosition += vector2;
		toPosition -= vector2;
		Vector2 vector3 = new Vector2(0f - vector.y, vector.x) * 0.1f;
		MapGridController grid = MapController.GetGrid(toPosition + vector3);
		MapGridController grid2 = MapController.GetGrid(toPosition - vector3);
		if (!MapController.IsThroughObject(grid, grid2))
		{
			return false;
		}
		Vector2[] array = new Vector2[2]
		{
			fromPosition + vector3,
			fromPosition - vector3
		};
		MapGridController[] array2 = new MapGridController[2];
		MapGridController[] array3 = new MapGridController[2];
		vector *= 0.5f;
		while (num > 0.5f)
		{
			num -= 0.5f;
			int num2 = 0;
			for (int i = 0; i < 2; i++)
			{
				MapGridController grid3 = MapController.GetGrid(array[i]);
				array2[i] = grid3;
				array[i] += vector;
				if (array2[i] == array3[i])
				{
					num2++;
				}
				array3[i] = array2[i];
			}
			bool jump;
			bool highcost;
			if (num2 == 2 || (MapController.IsThroughObject(array2[0], array2[1], out jump, out highcost) && !jump))
			{
				continue;
			}
			return false;
		}
		return true;
	}

	private bool PathEmpty()
	{
		return paths.Count <= pathIndex;
	}

	private void PathClear()
	{
		paths.Clear();
		pathIndex = 0;
	}

	private PATH PathPeek()
	{
		return paths[pathIndex];
	}

	private void PathAdd(PATH path)
	{
		paths.Add(path);
	}

	private PATH PathPop()
	{
		return paths[pathIndex++];
	}

	private bool AvaiableShortCut(int a, Vector2 lastPosition, int b)
	{
		Vector2 vector = GetPositionByMapId(a);
		Vector2 vector2 = GetPositionByMapId(b);
		Vector2 lhs = lastPosition - vector;
		Vector2 rhs = vector2 - vector;
		float magnitude = lhs.magnitude;
		float magnitude2 = rhs.magnitude;
		return magnitude2 > magnitude && Vector2.Dot(lhs, rhs) > 0.99f * magnitude * magnitude2;
	}

	private static NODE _AcquireNode(int mapId, int cost, int corner, int fromDirection)
	{
		NODE nODE = nodePool.Acquire();
		nODE.mapId = mapId;
		nODE.cost = cost;
		nODE.corner = corner;
		nODE.fromDirection = fromDirection;
		nODE.next = null;
		return nODE;
	}

	private static void _ReleaseNode(NODE node)
	{
		nodePool.Release(node);
	}

	private static VISITED _AcquireVisited(int cost, int prevId, int corner, bool jump, bool slope)
	{
		VISITED vISITED = visitedPool.Acquire();
		vISITED.cost = cost;
		vISITED.prevId = prevId;
		vISITED.corner = corner;
		vISITED.jump = jump;
		vISITED.slope = slope;
		return vISITED;
	}

	private static void _ReleaseVisited(VISITED visited)
	{
		visitedPool.Release(visited);
	}

	private static KeyValuePair<Key, Value> _Dequeue<Key, Value>(SortedDictionary<Key, Value> list)
	{
		KeyValuePair<Key, Value> result = default(KeyValuePair<Key, Value>);
		using (SortedDictionary<Key, Value>.Enumerator enumerator = list.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				KeyValuePair<Key, Value> current = enumerator.Current;
				result = current;
			}
		}
		list.Remove(result.Key);
		return result;
	}

	private static int _CalculateHCost(int a, int b)
	{
		int mapColumn = MapColumn;
		int num = a % mapColumn;
		int num2 = a / mapColumn;
		int num3 = b % mapColumn;
		int num4 = b / mapColumn;
		int num5 = Mathf.Abs(num - num3);
		int num6 = Mathf.Abs(num2 - num4);
		return num5 * num5 + num6 * num6;
	}

	private void CalculatePath(int currentMapId, int targetMapId)
	{
		int[] directionGridIdOffset = DirectionGridIdOffset8;
		visitedList.Add(currentMapId, _AcquireVisited(0, -1, 0, false, false));
		nodes.Add(0, _AcquireNode(currentMapId, 0, 0, -1));
		PathClear();
		while (nodes.Count > 0)
		{
			NODE nODE = _Dequeue(nodes).Value;
			int num;
			while (true)
			{
				num = nODE.mapId;
				if (num == targetMapId)
				{
					break;
				}
				SlopeDef slopeDef = null;
				for (int i = 0; i <= directionGridIdOffset.Length; i++)
				{
					int num2 = 0;
					bool flag = i == directionGridIdOffset.Length;
					if (!flag)
					{
						num2 = num + directionGridIdOffset[i];
						goto IL_0132;
					}
					SlopeDef[] slopes = Slopes;
					SlopeDef slopeDef2;
					int num3;
					for (int j = 0; j < slopes.Length; j++)
					{
						slopeDef2 = slopes[j];
						num3 = 0;
						while (num3 < 2)
						{
							if (slopeDef2.grids[num3] != num)
							{
								num3++;
								continue;
							}
							goto IL_00f7;
						}
					}
					break;
					IL_00f7:
					slopeDef = slopeDef2;
					num2 = slopeDef.grids[1 - num3];
					goto IL_0132;
					IL_0132:
					bool jump;
					bool higtcost;
					if (!flag)
					{
						if (!MapController.IsMovable(num, num2, out jump, out higtcost))
						{
							continue;
						}
					}
					else
					{
						jump = false;
						higtcost = false;
					}
					int num4;
					int num5;
					if (i != directionGridIdOffset.Length)
					{
						num4 = ((!higtcost) ? (nODE.cost + MoveCostTable[i]) : (nODE.cost + MoveCostTable[i] * 10000));
						num5 = nODE.corner + ((nODE.fromDirection != i) ? 1 : 0);
					}
					else
					{
						num4 = nODE.cost + slopeDef.cost;
						num5 = nODE.corner + 1;
					}
					VISITED value;
					if (visitedList.TryGetValue(num2, out value))
					{
						if (value.cost < num4 || (value.cost == num4 && value.corner < num5))
						{
							continue;
						}
						value.cost = num4;
						value.corner = num5;
						value.prevId = num;
						value.jump = jump;
						value.slope = flag;
					}
					else
					{
						value = _AcquireVisited(num4, num, num5, jump, flag);
						visitedList.Add(num2, value);
					}
					NODE nODE2 = _AcquireNode(num2, num4, num5, i);
					int key = num4 + _CalculateHCost(num2, targetMapId);
					NODE value2;
					if (nodes.TryGetValue(key, out value2))
					{
						nODE2.next = value2.next;
						value2.next = nODE2;
					}
					else
					{
						nodes.Add(key, nODE2);
					}
				}
				NODE node = nODE;
				nODE = nODE.next;
				_ReleaseNode(node);
				if (nODE != null)
				{
					continue;
				}
				goto IL_02e5;
			}
			_ReleaseNode(nODE);
			while (num != currentMapId)
			{
				VISITED vISITED = visitedList[num];
				PathAdd(new PATH(num, vISITED.jump, vISITED.slope));
				num = vISITED.prevId;
			}
			break;
			IL_02e5:;
		}
		foreach (NODE value3 in nodes.Values)
		{
			NODE nODE3 = value3;
			while (nODE3 != null)
			{
				NODE next = nODE3.next;
				_ReleaseNode(nODE3);
				nODE3 = next;
			}
		}
		foreach (VISITED value4 in visitedList.Values)
		{
			_ReleaseVisited(value4);
		}
		nodes.Clear();
		visitedList.Clear();
		if (PathEmpty())
		{
			PathAdd(new PATH(targetMapId, false, false));
		}
		paths.Reverse();
	}

	protected void PlayAnimeAsync(CharaAnime anime, bool force = false)
	{
		RunAsyncAndBlockedResume(_PlayAnimeAndWait(anime, 1, force));
	}

	protected void PlayAnimeAsync(CharaAnime anime, CharacterAnimeManager.CALLBACK_INFO[] callbacks, bool force = false)
	{
		RunAsyncAndBlockedResume(_PlayAnimeAndWait(anime, 1, callbacks, force));
	}

	protected void PlayAnimeAsync(CharaAnime anime, int callbackFrame, Action callback, bool force = false)
	{
		CharacterAnimeManager.CALLBACK_INFO[] infos = new CharacterAnimeManager.CALLBACK_INFO[1]
		{
			new CharacterAnimeManager.CALLBACK_INFO(callbackFrame, callback)
		};
		RunAsyncAndBlockedResume(_PlayAnimeAndWait(anime, 1, infos, force));
	}

	protected void PlayAnimeAsync(CharaAnime anime, int repeat, bool force = false)
	{
		RunAsyncAndBlockedResume(_PlayAnimeAndWait(anime, repeat, force));
	}

	private IEnumerator _PlayAnimeAndWait(CharaAnime anime, int repeat, bool force)
	{
		bool completed = false;
		Action onCompleted = () =>
		{
			completed = true;
		};
		if (animeManager.Play(anime, repeat, onCompleted, force))
		{
			while (!completed)
			{
				yield return null;
			}
		}
	}

	protected void PlayAnimeAndWaitTime(CharaAnime anime, bool force = false, Action<float> onUpdate = null)
	{
		float animeLength = animeManager.GetAnimeLength(anime);
		RunAsyncAndBlockedResume(_PlayAnimeAndWaitTime(anime, animeLength, force, onUpdate));
	}

	protected void PlayAnimeAndWaitTime(CharaAnime anime, float time, bool force = false, Action<float> onUpdate = null)
	{
		RunAsyncAndBlockedResume(_PlayAnimeAndWaitTime(anime, time, force, onUpdate));
	}

	private IEnumerator _PlayAnimeAndWaitTime(CharaAnime anime, float limit, bool force, Action<float> onUpdate)
	{
		if (!animeManager.Play(anime, null, force))
		{
			yield break;
		}
		float t = 0f;
		while (t < limit)
		{
			if (onUpdate != null)
			{
				onUpdate(t / limit);
			}
			t += Time.deltaTime;
			yield return null;
		}
	}

	private IEnumerator _PlayAnimeAndWait(CharaAnime anime, int repeat, CharacterAnimeManager.CALLBACK_INFO[] infos, bool force)
	{
		bool completed = false;
		Action onCompleted = () =>
		{
			completed = true;
		};
		if (animeManager.PlayWithCallbacks(anime, onCompleted, infos, force))
		{
			while (!completed)
			{
				yield return null;
			}
		}
	}

	protected void PlayAnimeAndMoveAsync(CharaAnime anime, Vector3 toPosition, float time = -1f)
	{
		RunAsyncAndBlockedResume(_PlayAnimeAndTransformAsync(anime, toPosition, 0f, time));
	}

	protected void PlayLoopAnimeAndMoveAsync(CharaAnime anime, Vector3 toPosition, float time = -1f)
	{
		RunAsyncAndBlockedResume(_PlayLoopAnimeAndTransformAsync(anime, toPosition, 0f, time));
	}

	protected void PlayAnimeAndTransformAsync(CharaAnime anime, Vector3 toPosition, float toRotate, float time = -1f)
	{
		RunAsyncAndBlockedResume(_PlayAnimeAndTransformAsync(anime, toPosition, toRotate, time));
	}

	protected void PlayLoopAnimeAndTransformAsync(CharaAnime anime, Vector3 toPosition, float toRotate, float time = -1f)
	{
		RunAsyncAndBlockedResume(_PlayLoopAnimeAndTransformAsync(anime, toPosition, toRotate, time));
	}

	private IEnumerator _PlayAnimeAndTransformAsync(CharaAnime anime, Vector3 toPosition, float toRotate, float time)
	{
		if (time == -1f)
		{
			time = animeManager.GetAnimeLength(anime);
		}
		Vector3 fromPosition = GetPosition();
		float fromRotate = GetRotate();
		animeManager.Play(anime);
		float t = 0f;
		while (t < time)
		{
			t += Time.deltaTime;
			float a = t / time;
			SetPosition(Vector3.Lerp(fromPosition, toPosition, a));
			SetRotate(Mathf.LerpAngle(fromRotate, toRotate, a));
			yield return null;
		}
		SetPosition(toPosition);
	}

	private IEnumerator _PlayLoopAnimeAndTransformAsync(CharaAnime anime, Vector3 toPosition, float toRotate, float time)
	{
		if (time == -1f)
		{
			time = animeManager.GetAnimeLength(anime);
		}
		Vector3 fromPosition = GetPosition();
		float fromRotate = GetRotate();
		animeManager.PlayLoop(anime);
		float t = 0f;
		while (t < time)
		{
			t += Time.deltaTime;
			float a = t / time;
			SetPosition(Vector3.Lerp(fromPosition, toPosition, a));
			SetRotate(Mathf.LerpAngle(fromRotate, toRotate, a));
			yield return null;
		}
		SetPosition(toPosition);
	}

	protected void PlaySitupAnimeAsync()
	{
		RunAsyncAndBlockedResume(_PlaySitupAnimeAsync());
	}

	private IEnumerator _PlaySitupAnimeAsync()
	{
		float t = 0f;
		float time = animeManager.GetAnimeLength(CharaAnime.Situp);
		animeManager.Play(CharaAnime.Situp);
		while (t < time)
		{
			t += Time.deltaTime;
			yield return null;
		}
	}

	protected void PlayAnimeAndMoveAsync(CharaAnime anime, GetBasePositionDelegate getBasePosition, Vector3 toOffset, float time = -1f)
	{
		RunAsyncAndBlockedResume(_PlayAnimeAndTransformAsync(anime, getBasePosition, toOffset, 0f, time));
	}

	protected void PlayAnimeAndMoveAsync(CharaAnime anime, GetBasePositionDelegate getBasePosition, Vector3 toOffset, iTween.EaseType easeType, float time = -1f)
	{
		RunAsyncAndBlockedResume(_PlayAnimeAndTransformAsync(anime, getBasePosition, toOffset, 0f, time, easeType));
	}

	protected void PlayAnimeAndTransformAsync(CharaAnime anime, GetBasePositionDelegate getBasePosition, Vector3 toOffset, float toRotate, float time = -1f)
	{
		RunAsyncAndBlockedResume(_PlayAnimeAndTransformAsync(anime, getBasePosition, toOffset, toRotate, time));
	}

	private IEnumerator _PlayAnimeAndTransformAsync(CharaAnime anime, GetBasePositionDelegate getBasePosition, Vector3 toOffset, float toRotate, float time)
	{
		if (time == -1f)
		{
			time = animeManager.GetAnimeLength(anime);
		}
		Vector3 fromPosition = GetPosition() - getBasePosition();
		float fromRotate = GetRotate();
		animeManager.Play(anime);
		float t = 0f;
		while (t < time)
		{
			t += Time.deltaTime;
			float a = t / time;
			SetPosition(getBasePosition() + Vector3.Lerp(fromPosition, toOffset, a));
			SetRotate(Mathf.LerpAngle(fromRotate, toRotate, a));
			yield return null;
		}
		SetPosition(getBasePosition() + toOffset);
	}

	private IEnumerator _PlayAnimeAndTransformAsync(CharaAnime anime, GetBasePositionDelegate getBasePosition, Vector3 toOffset, float toRotate, float time, iTween.EaseType easeType)
	{
		if (time == -1f)
		{
			time = animeManager.GetAnimeLength(anime);
		}
		Vector3 fromPosition = GetPosition() - getBasePosition();
		float fromRotate = GetRotate();
		animeManager.Play(anime);
		Tween.EasingFunctionVector3 ease = Tween.GetEasingFunctionVector3(easeType);
		float t = 0f;
		while (t < time)
		{
			t += Time.deltaTime;
			float a = t / time;
			SetPosition(getBasePosition() + ease(fromPosition, toOffset, a));
			SetRotate(Mathf.LerpAngle(fromRotate, toRotate, a));
			yield return null;
		}
		SetPosition(getBasePosition() + toOffset);
	}

	protected void PlayAnimeDynamicAsync(CharaAnime anime, GetBasePositionDelegate getBasePosition, bool force = false)
	{
		RunAsyncAndBlockedResume(_PlayAnimeAndWaitDynamic(anime, getBasePosition, 1, force));
	}

	protected void PlayAnimeDynamicAsync(CharaAnime anime, GetBasePositionDelegate getBasePosition, int repeat, bool force = false)
	{
		RunAsyncAndBlockedResume(_PlayAnimeAndWaitDynamic(anime, getBasePosition, repeat, force));
	}

	private IEnumerator _PlayAnimeAndWaitDynamic(CharaAnime anime, GetBasePositionDelegate getBasePosition, int repeat, bool force)
	{
		bool completed = false;
		Action onCompleted = () =>
		{
			completed = true;
		};
		Vector3 offset = GetPosition() - getBasePosition();
		if (animeManager.Play(anime, repeat, onCompleted, force))
		{
			while (!completed)
			{
				SetPosition(getBasePosition() + offset);
				yield return null;
			}
			SetPosition(getBasePosition() + offset);
		}
	}

	protected void PlayLoop(CharaAnime anime)
	{
		animeManager.PlayLoop(anime);
	}

	protected void PlayLoopOnlyOnce(CharaAnime anime)
	{
		RunAsyncAndBlockedResume(OnPLayLoopOnlyOnce(anime));
	}

	private IEnumerator OnPLayLoopOnlyOnce(CharaAnime anime)
	{
		float t = 0f;
		float time = animeManager.GetAnimeLength(anime);
		animeManager.PlayLoop(anime);
		while (t < time)
		{
			t += Time.deltaTime;
			yield return null;
		}
	}

	private void _MoveSlope(Vector3 target, bool normalizePosition = true)
	{
		Character.ROUTINE_TRAITS traits = (Character.ROUTINE_TRAITS)7;
		RunAsyncAndBlockedResume(_MoveSlopeRoutine(target, normalizePosition), traits);
	}

	private IEnumerator _MoveSlopeRoutine(Vector3 toPosition, bool normalizePosition)
	{
		Transform charaTransform = character.transform;
		Vector3 fromPosition = charaTransform.localPosition;
		if (normalizePosition)
		{
			toPosition = NormalizePosition(toPosition);
		}
		Vector3 move = toPosition - fromPosition;
		Character.DIRECTION direction = character.GetDirectionByVector(move);
		CharaAnime anime = CharaAnime.Run;
		float speed = character.RunningSpeed;
		float length = ((Vector2)move).magnitude;
		if (length > 0.0001f)
		{
			float time = length / speed;
			float rtime = 1f / time;
			float t = 0f;
			animeManager.PlayLoop(anime);
			while (true)
			{
				float dt = Time.deltaTime;
				t += dt;
				if (t >= time)
				{
					break;
				}
				character.Direction = direction;
				Vector3 cur = Vector3.Lerp(fromPosition, toPosition, moveLinearParsent = Mathf.Clamp01(t * rtime));
				if (normalizePosition)
				{
					cur = NormalizePosition(cur);
				}
				charaTransform.localPosition = cur;
				yield return null;
			}
		}
		charaTransform.localPosition = toPosition;
	}

	protected void SetTransform(CharaTransform trans)
	{
		SetPosition(trans.position);
		SetRotate(trans.rotate);
		if (trans.direction.HasValue)
		{
			character.Direction = trans.direction.Value;
		}
	}

	public static Vector3 GetPositionByMapId(int mapId)
	{
		Vector3 p = MapController.GetPositionByMapID(mapId) + new Vector3(-2f, 0f, 0f);
		return NormalizePosition(p);
	}

	public static Vector3 NormalizePosition(Vector3 p)
	{
		p.z = p.y + -0.01f;
		return p;
	}

	public void SetNormalizePosition()
	{
		SetPosition(NormalizePosition(GetPosition()));
	}

	public static Vector3 NormalizePosition(float x, float y)
	{
		return new Vector3(x, y, y + -0.01f);
	}

	public static bool IsMovable(Vector3 p)
	{
		int[] adjustGrid = MapController.GetAdjustGrid(p);
		MapGridController[] mapGrid = MapController.m_MapGrid;
		foreach (int num in adjustGrid)
		{
			if (num != -1 && MapController.IsThroughObject(mapGrid[num]))
			{
				return true;
			}
		}
		for (int j = 0; j < adjustGrid.Length - 1; j++)
		{
			for (int k = j + 1; k < adjustGrid.Length; k++)
			{
				MapGridController a = ((adjustGrid[j] == -1) ? null : mapGrid[adjustGrid[j]]);
				MapGridController b = ((adjustGrid[k] == -1) ? null : mapGrid[adjustGrid[k]]);
				if (MapController.IsThroughObject(a, b))
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool IsMovable()
	{
		return IsMovable(GetPosition());
	}

	public bool IsNotMovable()
	{
		return !IsMovable();
	}

	public bool IsNotMovableLight()
	{
		return (Time.frameCount + character.Id) % 8 == 0 && !IsMovable();
	}

	protected IEnumerator GladOrFarmCare()
	{
		character.SetFront();
		if (UnityEngine.Random.Range(0, 100) > Param.WipeAfterDestroy)
		{
			PlayAnimeAsync(CharaAnime.Wait);
			yield return null;
			PlayAnimeAsync(CharaAnime.Glad, UnityEngine.Random.Range(2, 3));
			yield return null;
		}
		else
		{
			PlayAnimeAsync(CharaAnime.FarmCare);
			yield return null;
		}
	}

	protected void QuitCurrentState()
	{
		if (RequestingAbort())
		{
			Exit();
			return;
		}
		Exit();
		character.ChangeState(CharacterState.Walk);
	}

	protected void PlaySleepingAnimeWithRequestingAbort(float time, SleepAbortConditionDelegate abortCondition = null)
	{
		RunAsyncAndBlockedResume(_PlaySleepingAnimeWithRequestingAbort(time, abortCondition));
	}

	private IEnumerator _PlaySleepingAnimeWithRequestingAbort(float time, SleepAbortConditionDelegate abortCondition)
	{
		animeManager.PlayLoop(CharaAnime.Sleeping);
		while (time > 0f && !RequestingAbort() && (abortCondition == null || !abortCondition()))
		{
			time -= Time.deltaTime;
			yield return null;
		}
	}

	protected IEnumerator JumpToSpaceRoutine()
	{
		if (JumpToSpace())
		{
			yield return null;
			yield break;
		}
		SetPosition(CatController.GetShopPosition());
		yield return null;
	}

	public bool DoesPossiableSleep()
	{
		int[] uniqueGrid = MapController.GetUniqueGrid(GetPosition(), sleepAreaOffset);
		foreach (int num in uniqueGrid)
		{
			if (num >= 0)
			{
				MapGridController mapGridController = MapController.m_MapGrid[num];
				if (mapGridController.m_ObjectType == -1002 || mapGridController.m_ObjectType == -1003)
				{
					return false;
				}
				if (!MapController.IsThroughObject(mapGridController))
				{
					return false;
				}
			}
		}
		return true;
	}

	public bool DoesPossiableAccessoryPose()
	{
		int[] uniqueGrid = MapController.GetUniqueGrid(GetPosition(), m_AccessoryPoseAreaOffset);
		foreach (int num in uniqueGrid)
		{
			if (num >= 0)
			{
				MapGridController mapGridController = MapController.m_MapGrid[num];
				if (mapGridController.m_ObjectType == -1002 || mapGridController.m_ObjectType == -1003)
				{
					return false;
				}
				if (!MapController.IsThroughObject(mapGridController))
				{
					return false;
				}
			}
		}
		return true;
	}

	protected void ResetUseDecoparsTime()
	{
		character.LastUseDecopartsTime = 0L;
	}

	public bool IsAdjusted(Vector2 p)
	{
		return ((Vector2)GetPosition() - p).sqrMagnitude < 0.0025f;
	}

	public void MovePathAsync(MovePath path, float speedCoff = 1f)
	{
		RunAsyncAndBlockedResume(_MovePath(path, speedCoff));
	}

	private IEnumerator _MovePath(MovePath path, float speedCoff)
	{
		MovePath.Point[] points = path.points;
		foreach (MovePath.Point point in points)
		{
			MovePointAsync(point.position, point.type, speedCoff);
			yield return null;
		}
	}

	public void MovePointAsync(Vector3 p, MovePath.Type type, float speedCoff = 1f)
	{
		RunAsyncAndBlockedResume(_MovePoint(p, type, speedCoff));
	}

	private IEnumerator _MovePoint(Vector3 p, MovePath.Type type, float speedCoff)
	{
		float oldWalkSpeed = character.WalkSpeed;
		float oldRunSpeed = character.RunningSpeed;
		switch (type)
		{
		case MovePath.Type.Walk:
			GotoWalkLinerNoNormalize(p, null, speedCoff);
			yield return null;
			break;
		case MovePath.Type.Running:
			GotoRunningLinerNoNormalize(p, false, speedCoff);
			yield return null;
			break;
		case MovePath.Type.Jump:
			SetLookDirection(p);
			PlayJumpMotionAsync(p);
			yield return null;
			break;
		}
	}
}
