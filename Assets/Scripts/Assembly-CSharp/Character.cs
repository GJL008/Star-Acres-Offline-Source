using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(CharacterAnimeManager))]
public class Character : MonoBehaviour
{
	private class CONTEXT
	{
		public readonly IEnumerator routine;

		public readonly TapReactionContext reaction;

		public Action onCompleted;

		public readonly ROUTINE_TRAITS traits;

		public CONTEXT(IEnumerator context_, ROUTINE_TRAITS traits_, TapReactionContext reaction_, Action onCompleted_)
		{
			routine = context_;
			onCompleted = onCompleted_;
			traits = traits_;
			reaction = reaction_;
		}
	}

	private class STATE_PARAM
	{
		public CharacterStateBase state;

		public object param;

		public bool resumed;

		public STATE_PARAM(CharacterStateBase state_, object param_, bool resumed_)
		{
			state = state_;
			param = param_;
			resumed = resumed_;
		}
	}

	public enum ROUTINE_TRAITS
	{
		None = 0,
		LowLayerTapReactionNotUsed = 1,
		DelayMovedState = 2,
		NoCheckInterrupt = 4
	}

	public enum DIRECTION
	{
		Left = 0,
		Right = 1,
		Front = Left,
		Back = 2,
		LeftRightMask = Right,
		FrontBackMask = Back,
		FrontLeft = Left,
		FrontRight = Right,
		BackLeft = Back,
		BackRight = 3,
		Normal = Right
	}

	[SerializeField]
	public CatParam Param;

	public static readonly Vector3 JumpVector = new Vector3(0f, 1.73205f, 0f);

	[SerializeField]
	[EnumProperty("CharacterState")]
	private CharacterStateProperty StartState = CharacterState.Walk;

	private object startParam;

	[SerializeField]
	public float slipAirParam1 = 0.5f;

	[SerializeField]
	public float slipAirParam2 = 0.5f;

	[SerializeField]
	public float slipParam1 = 0.5f;

	[SerializeField]
	public float slipMinDownTime = 0.5f;

	[SerializeField]
	public float slipMaxDownTime = 1.5f;

	public bool Mute;

	private CharacterAnimeManager animeManager;

	public int m_NId;

	public string m_NName = string.Empty;

	public CharacterAccessoryManager m_AccessoryManager;

	private MeshRenderer currentRender;

	private bool animeToolFlag;

	public bool RandomMoveSpped = true;

	private ObjectAnimationManager objectAnimeManager;

	private static int generateId = 0;

	private int id = -1;

	private bool startResumed;

	private static HashSet<Character> inactiveCharacter = new HashSet<Character>();

	private static HashSet<Character> unregisterCharacter = new HashSet<Character>();

	public bool IsCheckInterruptInInactive;

	private CharacterStateBase currentState;

	private Stack<CONTEXT> contextStack = new Stack<CONTEXT>();

	private STATE_PARAM nextStateParam;

	public float WalkSpeed = 0.7f;

	public float RunningSpeed = 4f;

	public float JumpHeight;

	public int UseDecopartsInterval;

	public long LastUseDecopartsTime;

	[NonSerialized]
	public bool Escaping;

	[NonSerialized]
	public DecopartsManager LastUseDecoparts;

	[NonSerialized]
	public int ForceTryUseDcopartsFrame = -1;

	public DIRECTION Direction;

	public int Id
	{
		get
		{
			return id;
		}
	}

	public CharacterStateBase CurrentState
	{
		get
		{
			return currentState;
		}
	}

	public CharacterState State
	{
		get
		{
			if (currentState == null)
			{
				return CharacterState.None;
			}
			return currentState.State;
		}
	}

	public event Action OnAfterExecuteRoutine;

	public void SetStartState(CharacterState state, object param = null)
	{
		StartState = state;
		startParam = param;
	}

	public bool IsPlaying()
	{
		return currentState != null && currentState.IsPlayState();
	}

	public void Destroy()
	{
		UnityEngine.Object.Destroy(base.gameObject);
	}

	public void SetPositionByMapID(int mapid)
	{
		base.transform.localPosition = CharacterStateBase.GetPositionByMapId(mapid);
	}

	public void Stop()
	{
		StopAllCoroutines();
		base.gameObject.SetActive(false);
		_RegisterInactiveCharacter(this);
	}

	public bool IsStop()
	{
		return !base.gameObject.activeSelf;
	}

	public void Restart()
	{
		base.gameObject.SetActive(true);
		StopAllCoroutines();
		_UnregisterInactiveCharacter(this);
		StartCoroutine(_Routine());
	}

	private void Awake()
	{
		animeManager = GetComponent<CharacterAnimeManager>();
		objectAnimeManager = GetComponent<ObjectAnimationManager>();
		m_AccessoryManager = GetComponent<CharacterAccessoryManager>();
		Direction = DIRECTION.Right;
		id = generateId++;
	}

	private void Start()
	{
		if (RandomMoveSpped)
		{
			WalkSpeed *= UnityEngine.Random.Range(0.9f, 1.1f);
			RunningSpeed *= UnityEngine.Random.Range(0.9f, 1.1f);
		}
		if (!startResumed)
		{
			object param = startParam;
			startParam = null;
			ChangeState(StartState, param);
		}
		Restart();
		currentRender = GetComponent<MeshRenderer>();
	}

	public void Resume(CharacterState state, object param)
	{
		startResumed = true;
		startParam = param;
		ChangeState(state, param, true);
	}

	private void Update()
	{
		if (currentState != null)
		{
			currentState.Update();
		}
	}

	private void OnDestroy()
	{
		_UnregisterInactiveCharacter(this);
	}

	public void UpdateImage()
	{
		animeManager.UpdateImage();
	}

	public static void ResetStaticValues()
	{
		inactiveCharacter.Clear();
		unregisterCharacter.Clear();
	}

	private static void _RegisterInactiveCharacter(Character character)
	{
		unregisterCharacter.Remove(character);
		inactiveCharacter.Add(character);
	}

	private static void _UnregisterInactiveCharacter(Character character)
	{
		unregisterCharacter.Add(character);
	}

	public static void UpdateInactiveChara()
	{
		CheckInterruptInactiveCharacter();
	}

	public static void CheckInterruptInactiveCharacter()
	{
		inactiveCharacter.RemoveWhere((Character chara) => unregisterCharacter.Contains(chara));
		unregisterCharacter.Clear();
		foreach (Character item in inactiveCharacter)
		{
			if (item == null || !item.IsStop())
			{
				_UnregisterInactiveCharacter(item);
			}
			else if (item.IsCheckInterruptInInactive)
			{
				item._CheckInterrupt();
			}
		}
		inactiveCharacter.RemoveWhere((Character chara) => unregisterCharacter.Contains(chara));
		unregisterCharacter.Clear();
	}

	private void _CheckInterrupt()
	{
		if (currentState != null && (contextStack.Count <= 0 || (contextStack.Peek().traits & ROUTINE_TRAITS.NoCheckInterrupt) == 0))
		{
			currentState.CheckInterrupt();
		}
	}

	public void TapReaction()
	{
		CONTEXT cONTEXT = contextStack.Peek();
		if (cONTEXT == null)
		{
			return;
		}
		TapReactionContext reaction = cONTEXT.reaction;
		if (reaction != null)
		{
			if (reaction.ImmediateTapReaction != null)
			{
				reaction.ImmediateTapReaction();
			}
			else
			{
				_PushRoutine(reaction.Routine(), ROUTINE_TRAITS.LowLayerTapReactionNotUsed, null);
			}
		}
	}

	public void GoShopCounter(Vector3 pos)
	{
		CharacterState_ShopCat characterState_ShopCat = currentState as CharacterState_ShopCat;
		if (characterState_ShopCat != null)
		{
			characterState_ShopCat.GoShopCounter(pos);
		}
	}

	public State GetStateClass<State>() where State : CharacterStateBase
	{
		return currentState as State;
	}

	public void EndFacilityWorking()
	{
		CharacterState_Facility characterState_Facility = currentState as CharacterState_Facility;
		if (characterState_Facility != null)
		{
			characterState_Facility.EndWorking();
		}
	}

	public void PlayLoopAnime(CharaAnime anime)
	{
		animeManager.PlayLoop(anime);
	}

	public void SetOption(CharaOption option)
	{
		animeManager.ActiveOption(option);
	}

	public void PushRoutine(IEnumerator context, ROUTINE_TRAITS traits, TapReactionContext tapReaction, Action onCompleted = null)
	{
		_PushRoutine(context, traits, tapReaction, onCompleted);
	}

	private CharacterStateBase _CreateState(string stateName)
	{
		Type type = typeof(Character).Assembly.GetType("CharacterState_" + stateName);
		return (CharacterStateBase)Activator.CreateInstance(type, this, animeManager);
	}

	private bool CheckRoutineTraits(ROUTINE_TRAITS traits)
	{
		if (contextStack.Count <= 0)
		{
			return false;
		}
		CONTEXT cONTEXT = contextStack.Peek();
		return (cONTEXT.traits & traits) != 0;
	}

	public void ChangeState(CharacterState state, object param = null, bool resumed = false)
	{
		CharacterStateBase characterStateBase = _CreateState(state.ToString());
		if (contextStack.Count > 0)
		{
			CONTEXT cONTEXT = contextStack.Peek();
			if (cONTEXT != null && (cONTEXT.traits & ROUTINE_TRAITS.DelayMovedState) != ROUTINE_TRAITS.None)
			{
				nextStateParam = new STATE_PARAM(characterStateBase, param, resumed);
				if (characterStateBase.IsWorkState())
				{
					CatController.BeginWork(this, state, param, resumed);
				}
				return;
			}
		}
		_SetState(characterStateBase, param, resumed);
	}

	public void ForceChangeState(CharacterState state, object param = null, bool resumed = false)
	{
		CharacterStateBase state2 = _CreateState(state.ToString());
		_SetState(state2, param, resumed);
	}

	private void _SetState(CharacterStateBase state, object param, bool resumed, bool beginWork = true)
	{
		if (currentState != null)
		{
			currentState.OnFinished();
		}
		contextStack.Clear();
		if (currentState != null && currentState.IsWorkState())
		{
			CatController.EndWork(this);
		}
		if (beginWork && state.IsWorkState() && state.State != CharacterState.Purchase)
		{
			CatController.BeginWork(this, state.State, param, resumed);
		}
		currentState = state;
		_PushRoutine(state.Routine(param, resumed), state.RoutineTraits, state.DefaultTapReaction);
	}

	public bool RequestingAbort()
	{
		return nextStateParam != null;
	}

	public bool IsNextStateWorking()
	{
		return nextStateParam != null && nextStateParam.state.IsWorkState();
	}

	private void _ClearStack(Stack<CONTEXT> stack)
	{
		while (stack.Count > 0)
		{
			CONTEXT cONTEXT = stack.Pop();
			Action onCompleted = cONTEXT.onCompleted;
			if (onCompleted != null)
			{
				onCompleted();
			}
		}
	}

	public void Exit(CharacterStateBase state)
	{
		if (currentState == state)
		{
			currentState.OnFinished();
			contextStack.Clear();
			currentState = null;
		}
	}

	private void _PushRoutine(IEnumerator routine, ROUTINE_TRAITS traits, TapReactionContext tapReaction, Action onCompleted = null)
	{
		if (contextStack.Count > 0)
		{
			CONTEXT cONTEXT = contextStack.Peek();
			traits |= cONTEXT.traits & (ROUTINE_TRAITS)(-2);
			if (tapReaction == null && (traits & ROUTINE_TRAITS.LowLayerTapReactionNotUsed) == 0)
			{
				tapReaction = cONTEXT.reaction;
			}
		}
		CONTEXT t = new CONTEXT(routine, traits, tapReaction, onCompleted);
		contextStack.Push(t);
	}

	private void _SetNextState()
	{
		_SetState(nextStateParam.state, nextStateParam.param, nextStateParam.resumed, false);
		nextStateParam = null;
	}

	private void _AfterExecuteRoutine()
	{
		if (objectAnimeManager != null)
		{
			objectAnimeManager.Sync();
		}
		if (OnAfterExecuteRoutine != null)
		{
			OnAfterExecuteRoutine();
		}
		if (currentRender != null && currentRender.isVisible)
		{
			animeManager.SyncAccessoryAnime();
		}
	}

	private IEnumerator _Routine()
	{
		int loopCount = 0;
		while (true)
		{
			int num;
			loopCount = (num = loopCount + 1);
			if (num >= 64)
			{
				loopCount = 0;
				yield return null;
			}
			if (contextStack.Count <= 0)
			{
				if (nextStateParam != null)
				{
					_SetNextState();
				}
				else
				{
					ChangeState(CharacterState.Walk);
				}
				continue;
			}
			_CheckInterrupt();
			CONTEXT context = contextStack.Peek();
			if (nextStateParam != null && (context.traits & ROUTINE_TRAITS.DelayMovedState) == 0)
			{
				_SetNextState();
				continue;
			}
			IEnumerator routine = context.routine;
			if (!routine.MoveNext())
			{
				if (context.onCompleted != null)
				{
					Action completed = context.onCompleted;
					context.onCompleted = null;
					completed();
				}
				if (contextStack.Count > 0 && context == contextStack.Peek())
				{
					contextStack.Pop();
				}
			}
			else if (contextStack.Count <= 0 || context == contextStack.Peek())
			{
				_AfterExecuteRoutine();
				loopCount = 0;
				yield return routine.Current;
			}
		}
	}

	public void SetRight()
	{
		Direction = (Direction & (DIRECTION)(-2)) | DIRECTION.Right;
	}

	public void SetLeft()
	{
		Direction = (Direction & (DIRECTION)(-2)) | DIRECTION.Left;
	}

	public void SetFront()
	{
		Direction = (Direction & (DIRECTION)(-3)) | DIRECTION.Left;
	}

	public void SetBack()
	{
		Direction = (Direction & (DIRECTION)(-3)) | DIRECTION.Back;
	}

	public void SetLeftOrRight(bool left)
	{
		if (left)
		{
			SetLeft();
		}
		else
		{
			SetRight();
		}
	}

	public void SetFrontOrBack(bool front)
	{
		if (front)
		{
			SetFront();
		}
		else
		{
			SetBack();
		}
	}

	public void SetLeftOrRight()
	{
		if (UnityEngine.Random.Range(0, 2) == 0)
		{
			SetLeft();
		}
		else
		{
			SetRight();
		}
	}

	public void SetFrontOrBack()
	{
		if (UnityEngine.Random.Range(0, 2) == 0)
		{
			SetFront();
		}
		else
		{
			SetBack();
		}
	}

	public void FlipFB()
	{
		Direction ^= DIRECTION.Back;
	}

	public void FlipLR()
	{
		Direction ^= DIRECTION.Right;
	}

	public static DIRECTION FlipFB(DIRECTION d)
	{
		return d ^ DIRECTION.Back;
	}

	public static DIRECTION FlipLR(DIRECTION d)
	{
		return d ^ DIRECTION.Right;
	}

	public static bool IsFront(DIRECTION direction)
	{
		return (direction & DIRECTION.Back) == 0;
	}

	public static bool IsBack(DIRECTION direction)
	{
		return (direction & DIRECTION.Back) == DIRECTION.Back;
	}

	public static bool IsLeft(DIRECTION direction)
	{
		return (direction & DIRECTION.Right) == 0;
	}

	public static bool IsRight(DIRECTION direction)
	{
		return (direction & DIRECTION.Right) == DIRECTION.Right;
	}

	public static bool IsEqualFrontBack(DIRECTION a, DIRECTION b)
	{
		return (a & DIRECTION.Back) == (b & DIRECTION.Back);
	}

	public static bool IsEqualLeftRight(DIRECTION a, DIRECTION b)
	{
		return (a & DIRECTION.Right) == (b & DIRECTION.Right);
	}

	public static DIRECTION IfLRTurn(DIRECTION dir, bool turn)
	{
		if (turn)
		{
			dir ^= DIRECTION.Right;
		}
		return dir;
	}

	public static DIRECTION IfTurn(DIRECTION dir, bool turn)
	{
		if (turn)
		{
			dir = Turn(dir);
		}
		return dir;
	}

	public static DIRECTION Turn(DIRECTION dir)
	{
		return dir ^ DIRECTION.BackRight;
	}

	public void SetDirectionByVector(Vector3 v)
	{
		Direction = GetDirectionByVector(v);
	}

	public DIRECTION GetDirectionByVector(Vector3 v)
	{
		DIRECTION dIRECTION = Direction;
		if (v.x > 0f)
		{
			dIRECTION = (dIRECTION & (DIRECTION)(-2)) | DIRECTION.Right;
		}
		else if (v.x < 0f)
		{
			dIRECTION = (dIRECTION & (DIRECTION)(-2)) | DIRECTION.Left;
		}
		if (v.y > 0f)
		{
			dIRECTION = (dIRECTION & (DIRECTION)(-3)) | DIRECTION.Back;
		}
		else if (v.y < 0f)
		{
			dIRECTION = (dIRECTION & (DIRECTION)(-3)) | DIRECTION.Left;
		}
		return dIRECTION;
	}
}
