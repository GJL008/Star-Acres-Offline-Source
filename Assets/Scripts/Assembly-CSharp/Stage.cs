using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Stage : DecopartsManager
{
	[Serializable]
	public class VisitorDefine
	{
		public Vector3[] waitPoints;

		[NonSerialized]
		[HideInInspector]
		public Vector3[] waitPointsOnGame;
	}

	[Serializable]
	public class RoutineParam
	{
		public Visitor visitor;
	}

	[Serializable]
	public class Performance
	{
		public string name;

		public Vector3[] startPoint;

		public int loopCount;

		public List<PerformerAction> firstActions;

		public List<PerformerAction> loopActions;

		public List<PerformerAction> lastActions;

		public List<PerformerAction> singerFirstActions;

		public List<PerformerAction> singerLoopActions;

		public List<PerformerAction> singerLastActions;

		public bool enabledBgm;

		public SoundManager.SE playBGM;

		public bool[] singer;

		public bool[] micstandEnable;
	}

	public class Performer
	{
		public CharacterState_Decoparts_StagePerfomer state;

		public Character chara;

		public int index;
	}

	[Serializable]
	public class PerformerAction : ICloneable
	{
		public CharaAnime anime;

		public int loopCount = 1;

		public bool left;

		public object Clone()
		{
			return MemberwiseClone();
		}
	}

	public enum VisitorAction
	{
		None = 0,
		Glad = 1,
		AngryOrHeartBroken = 2
	}

	public class Visitor
	{
		public LinkedListNode<Visitor> node;

		public int index;

		public Character chara;

		public CharacterState_Decoparts_Stage state;
	}

	private class VisitorCompare : Comparer<Visitor>
	{
		public override int Compare(Visitor x, Visitor y)
		{
			return x.index - y.index;
		}
	}

	public class PerformerParam
	{
		public Vector3 point;
	}

	[SerializeField]
	private Vector3 lookPoint;

	[SerializeField]
	private Vector3 visitorsCenter;

	[SerializeField]
	public Vector3[] entryPoints;

	[SerializeField]
	public VisitorDefine[] visitorDefines;

	[SerializeField]
	public Vector3[] performerWaitingPoint;

	[SerializeField]
	public Vector3[] perfomerInRoute;

	[SerializeField]
	public Vector3[] perfomerOutRoute;

	[SerializeField]
	public Vector3[] perfomerLastPoint;

	[SerializeField]
	public Vector3[] perfomerRepeatRoute;

	[SerializeField]
	public float minVisitorActionInterval = 3f;

	[SerializeField]
	public float maxVisitorActionInterval = 5f;

	[SerializeField]
	public GameObject[] micstands;

	[SerializeField]
	public Vector3 micstandOffset;

	private Vector3 lookPointOnGame;

	private Vector3 visitorCenterOnGame;

	[SerializeField]
	private int maxVisitor = 28;

	[SerializeField]
	private float summonPerfoermerInterval = 1f;

	[SerializeField]
	public Performance[] performances;

	private List<Performance> shufflePerfomances;

	private int selectedPerformance;

	private Performance nextPerformance;

	private Performance nowPerformance;

	private List<Performer> performers = new List<Performer>();

	public bool EntryPerformer;

	private int visitorDefineIndex;

	private LinkedList<Visitor> freeVisitorList = new LinkedList<Visitor>();

	private LinkedList<Visitor> visitorList = new LinkedList<Visitor>();

	public bool NowPerformance
	{
		get
		{
			return nowPerformance != null;
		}
	}

	public override Vector3[] GetEntryPoints()
	{
		return RevisionTurn(entryPoints);
	}

	public override bool IsBusy()
	{
		return false;
	}

	public override bool IsAllBusy()
	{
		return false;
	}

	public override bool IsPlayingAnimation()
	{
		return false;
	}

	public override bool IsBusyByEntryPoint(int entryPointIndex)
	{
		return false;
	}

	public override bool IsAnimationEnable()
	{
		return performers.Count <= 0;
	}

	protected override void Awake()
	{
		base.Awake();
		_ResetPoints();
		shufflePerfomances = new List<Performance>(performances);
		selectedPerformance = shufflePerfomances.Count;
		for (int i = 0; i < micstands.Length; i++)
		{
			Transform transform = base.transform.Find("micstand" + i);
			micstands[i] = transform.gameObject;
			transform.localScale = Vector3.zero;
		}
	}

	protected override void OnChangePosition()
	{
		_ResetPoints();
	}

	protected override void OnChangeTurn()
	{
		_ResetPoints();
	}

	private void _ResetPoints()
	{
		VisitorDefine[] array = visitorDefines;
		foreach (VisitorDefine visitorDefine in array)
		{
			Vector3[] waitPoints = visitorDefine.waitPoints;
			if (visitorDefine.waitPointsOnGame == null || visitorDefine.waitPointsOnGame.Length < waitPoints.Length)
			{
				visitorDefine.waitPointsOnGame = new Vector3[waitPoints.Length];
			}
			Vector3[] waitPointsOnGame = visitorDefine.waitPointsOnGame;
			for (int j = 0; j < waitPoints.Length; j++)
			{
				Vector3 p = waitPoints[j];
				p.z += p.y * 0.3f;
				waitPointsOnGame[j] = TransformPoint(p);
			}
		}
		lookPointOnGame = TransformPoint(lookPoint);
		visitorCenterOnGame = TransformPoint(visitorsCenter);
	}

	public Vector3 GetLookPoint()
	{
		return lookPointOnGame;
	}

	public int GetVisitors()
	{
		return visitorList.Count;
	}

	public List<Performer> GetPerformers()
	{
		return performers;
	}

	public bool ExistVisitor()
	{
		return visitorList.Count > 0;
	}

	public Vector3 GetVisitorCenter()
	{
		return visitorCenterOnGame;
	}

	public override void TapAction()
	{
		if (base.transform.name == "FUNASSYISTAGE")
		{
			switch (UnityEngine.Random.Range(1, 14))
			{
			case 0:
				EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.Funassyi01);
				break;
			case 1:
				EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.Funassyi02);
				break;
			case 2:
				EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.Funassyi03);
				break;
			case 3:
				EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.Funassyi04);
				break;
			case 4:
				EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.Funassyi05);
				break;
			case 5:
				EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.Funassyi06);
				break;
			case 6:
				EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.Funassyi07);
				break;
			case 7:
				EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.Funassyi08);
				break;
			case 8:
				EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.Funassyi09);
				break;
			case 9:
				EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.Funassyi10);
				break;
			case 10:
				EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.Funassyi11);
				break;
			case 11:
				EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.Funassyi12);
				break;
			case 12:
				EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.Funassyi13);
				break;
			}
		}
	}

	public void PlaySE()
	{
		if (base.transform.name == "FUNASSYISTAGE")
		{
			switch (UnityEngine.Random.Range(0, 3))
			{
			case 0:
				EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.Funassyi01);
				break;
			case 1:
				EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.Funassyi11);
				break;
			case 2:
				EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.Funassyi12);
				break;
			}
		}
	}

	private void Start()
	{
		StartCoroutine(_Routine());
	}

	public GameObject SetActiveMicstand(Performer performer)
	{
		int index = performer.index;
		if (micstands.Length <= index || nowPerformance.micstandEnable.Length <= index)
		{
			return null;
		}
		GameObject gameObject = micstands[index];
		bool flag = nowPerformance != null && nowPerformance.micstandEnable[index];
		bool flag2 = gameObject.transform.localScale.x > 0.01f;
		if (flag2 == flag)
		{
			return gameObject;
		}
		if (flag)
		{
			gameObject.transform.localPosition = RevisionTurn(nowPerformance.startPoint[index] + micstandOffset);
			gameObject.GetComponent<Animation>().Play("MicstandShow");
		}
		return gameObject;
	}

	public void SetInactiveMicstand(GameObject micstand)
	{
		if (!(micstand == null))
		{
			Animation component = micstand.GetComponent<Animation>();
			bool flag = component.IsPlaying("MicstandShow");
			if (micstand.transform.localScale.x > 0.01f || flag)
			{
				component.Play("MicstandHide");
			}
		}
	}

	private IEnumerator _Routine()
	{
		Performance performance = _SetNextPerformance();
		while (true)
		{
			if (!(objManager == null) && objManager.IsFixed())
			{
				while (visitorList.Count == 0 && performers.Count == 0)
				{
					yield return null;
				}
				while (true)
				{
					if (performers.Count >= performance.startPoint.Length && _IsAllWait())
					{
						nextPerformance = null;
						nowPerformance = performance;
						_StartPerformance(performance);
						_SummonVisitor();
						CharacterState_Decoparts_StagePerfomer.State performanceState = (CharacterState_Decoparts_StagePerfomer.State)14;
						List<CharacterState_Decoparts_StagePerfomer> performerStates = performers.Select((Performer performer) => performer.state).ToList();
						bool existVisitor = visitorList.Count > 0;
						while (_IsAll(performanceState))
						{
							if (existVisitor && visitorList.Count == 0)
							{
								_AbortPerformance();
								break;
							}
							yield return null;
						}
						bool encore = UnityEngine.Random.Range(0, 100) < 70;
						if (encore)
						{
							_EncorePerformer();
						}
						if (!IsPerformerAbort() && objManager.IsFixed())
						{
							float gladTime = UnityEngine.Random.Range(6f, 8f);
							for (float t = 0f; t < gladTime; t += Time.deltaTime)
							{
								if (!objManager.IsFixed())
								{
									break;
								}
								PlayCheerSE();
								ActionVisitor(VisitorAction.Glad, 0.5f);
								yield return null;
							}
						}
						if (!encore)
						{
							_ExitVisitor();
							while (!performerStates.All((CharacterState_Decoparts_StagePerfomer state) => state.QuitState))
							{
								yield return null;
							}
						}
						nowPerformance = null;
						performance = _SetNextPerformance();
						break;
					}
					if (visitorList.Count == 0 && performers.Count == 0)
					{
						performance = _SetNextPerformance();
						break;
					}
					float summonInterval = 0f;
					for (int i = 0; i < 3; i++)
					{
						_SummonPerformer();
						yield return new WaitForSeconds(2f);
					}
					_SummonVisitor();
					while (performers.Count < performance.startPoint.Length || !_IsAllWait())
					{
						if (visitorList.Count != 0 || performers.Count != 0)
						{
							if (summonInterval > summonPerfoermerInterval)
							{
								_SummonPerformer();
								summonInterval -= summonPerfoermerInterval;
							}
							summonInterval += Time.deltaTime;
							yield return null;
							continue;
						}
						goto IL_004e;
					}
					float wait = 8f;
					while (GetGotoDecopartsChara() > 0 && wait > 0f)
					{
						wait -= Time.deltaTime;
						yield return null;
					}
					continue;
					IL_004e:
					performance = _SetNextPerformance();
					break;
				}
			}
			else
			{
				yield return null;
			}
		}
	}

	private Performance _SetNextPerformance()
	{
		return nextPerformance = _GetRandomPerformance();
	}

	public void PlayStageBGM()
	{
		if (nowPerformance != null && nowPerformance.enabledBgm)
		{
			bgm = nowPerformance.playBGM;
			PlayBGM();
		}
	}

	public void StopStageBGM()
	{
		if (nowPerformance != null && nowPerformance.enabledBgm)
		{
			StopBGM();
		}
	}

	public void PlayCheerSE()
	{
		if (objManager.IsFixed() && visitorList.Count != 0)
		{
			SoundManager.SE[] array = new SoundManager.SE[5]
			{
				SoundManager.SE.CatVoice1,
				SoundManager.SE.CatVoice2,
				SoundManager.SE.CatVoice3,
				SoundManager.SE.CatVoice4,
				SoundManager.SE.CatVoice5
			};
			SoundManager.SE sE = array[UnityEngine.Random.Range(0, array.Length)];
			SoundManager instance = EL_Singleton<SoundManager>.GetInstance();
			if (!instance.IsPlayingSE(sE))
			{
				instance.Play(sE);
			}
		}
	}

	private Performance _GetRandomPerformance()
	{
		if (shufflePerfomances.Count <= selectedPerformance)
		{
			shufflePerfomances.Shuffle();
			selectedPerformance = 0;
		}
		return shufflePerfomances[selectedPerformance++];
	}

	private void _EncorePerformer()
	{
		foreach (Performer performer in performers)
		{
			performer.state.Encore();
		}
	}

	public Performer AssignPerformer(Character chara, CharacterState_Decoparts_StagePerfomer state)
	{
		if (nowPerformance != null)
		{
			return null;
		}
		if (nextPerformance == null || nextPerformance.startPoint.Length <= performers.Count)
		{
			return null;
		}
		Performer performer = new Performer();
		performer.state = state;
		performer.chara = chara;
		performer.index = performers.Count;
		performers.Add(performer);
		return performer;
	}

	public void NotifyLeave(CharacterState_Decoparts_StagePerfomer state)
	{
		foreach (Performer performer in performers)
		{
			if (performer.state != state)
			{
				performer.state.NotifyLeave(state);
			}
		}
	}

	public void ReleasePerformer(Performer performer)
	{
		performers.Remove(performer);
		for (int i = 0; i < performers.Count; i++)
		{
			performers[i].index = i;
		}
	}

	private void _StartPerformance(Performance performance)
	{
		foreach (Performer performer in performers)
		{
			performer.state.StartPerformance(performance);
		}
		EntryPerformer = true;
	}

	private void _AbortPerformance()
	{
		foreach (Performer performer in performers)
		{
			performer.state.AbortPerformance = true;
		}
	}

	public bool IsPerformerAbort()
	{
		if (nowPerformance == null)
		{
			return false;
		}
		return performers.Any((Performer perfoermer) => perfoermer.state.AbortPerformance);
	}

	public bool IsAllStandby()
	{
		return _IsAll((CharacterState_Decoparts_StagePerfomer.State)12);
	}

	private bool _IsAllWait()
	{
		return _IsAll(CharacterState_Decoparts_StagePerfomer.State.Wait);
	}

	private bool _Any(CharacterState_Decoparts_StagePerfomer.State state)
	{
		if (performers.Count == 0)
		{
			return false;
		}
		return performers.Any((Performer performer) => performer.state.PerformerState == state);
	}

	private bool _IsAll(CharacterState_Decoparts_StagePerfomer.State state)
	{
		if (performers.Count == 0)
		{
			return false;
		}
		return performers.All((Performer performer) => (performer.state.PerformerState & state) != 0);
	}

	public Vector3 GetPerformerWaitPoint(Performer performer)
	{
		return TransformPoint(performerWaitingPoint[performer.index]);
	}

	public bool FullPerformer(Performer performer)
	{
		if (nextPerformance == null)
		{
			return false;
		}
		return nextPerformance.startPoint.Length <= performer.index;
	}

	public bool IsSinger(Performer performer)
	{
		if (nowPerformance == null || nowPerformance.singer == null || nowPerformance.singer.Length <= performer.index)
		{
			return false;
		}
		return nowPerformance.singer[performer.index];
	}

	private void ActionVisitor(VisitorAction action, float period)
	{
		long afterTime = GameController.GetAfterTime(period);
		foreach (Visitor visitor in visitorList)
		{
			if (visitor.state != null)
			{
				visitor.state.Action(action, afterTime);
			}
		}
	}

	private LinkedListNode<Visitor> _CreateVisitor(int index)
	{
		Visitor visitor = new Visitor();
		visitor.index = index;
		visitor.node = new LinkedListNode<Visitor>(visitor);
		return visitor.node;
	}

	private void _ResetVisitorIndex()
	{
		int num = visitorDefines[visitorDefineIndex].waitPoints.Length;
		int num2 = visitorList.Count + freeVisitorList.Count;
		if (num2 == num)
		{
			return;
		}
		if (num2 < num)
		{
			for (int i = num2; i < num; i++)
			{
				freeVisitorList.AddLast(_CreateVisitor(i));
			}
			return;
		}
		Visitor[] array = new Visitor[visitorList.Count];
		int num3 = 0;
		foreach (Visitor visitor in visitorList)
		{
			array[num3++] = visitor;
		}
		Array.Sort(array, new VisitorCompare());
		for (int j = 0; j < array.Length; j++)
		{
			array[j].index = j;
		}
		freeVisitorList.Clear();
		for (int k = array.Length; k < num; k++)
		{
			freeVisitorList.AddLast(_CreateVisitor(k));
		}
	}

	public Visitor AssignVisitor(Character chara, CharacterState_Decoparts_Stage state)
	{
		int count = visitorList.Count;
		if (maxVisitor <= count)
		{
			return null;
		}
		if (count == 0)
		{
			visitorDefineIndex = 0;
			_ResetVisitorIndex();
		}
		else
		{
			_ResizeVisitor();
		}
		LinkedListNode<Visitor> first = freeVisitorList.First;
		freeVisitorList.RemoveFirst();
		visitorList.AddLast(first);
		first.Value.chara = chara;
		first.Value.state = state;
		return first.Value;
	}

	public void ReleaseVisitor(Visitor visitor)
	{
		if (visitor != null)
		{
			LinkedListNode<Visitor> node = visitor.node;
			visitor.state = null;
			visitor.chara = null;
			visitorList.Remove(node);
			freeVisitorList.AddLast(node);
			_ResizeVisitor();
		}
	}

	private void _ResizeVisitor()
	{
		int count = visitorList.Count;
		int num = visitorDefineIndex;
		if (nowPerformance == null)
		{
			while (visitorDefineIndex > 0 && count <= visitorDefines[visitorDefineIndex - 1].waitPoints.Length)
			{
				visitorDefineIndex--;
			}
		}
		while (visitorDefines[visitorDefineIndex].waitPoints.Length <= count && count < maxVisitor)
		{
			visitorDefineIndex++;
		}
		if (num != visitorDefineIndex)
		{
			_ResetVisitorIndex();
		}
	}

	public void _ExitVisitor()
	{
		foreach (Visitor visitor in visitorList)
		{
			visitor.state.Quit();
		}
	}

	public Vector3 GetVisitorPosition(Visitor visitor)
	{
		return visitorDefines[visitorDefineIndex].waitPointsOnGame[visitor.index];
	}

	private void _SummonVisitor()
	{
		if (visitorList.Count < maxVisitor)
		{
			Character[] nearFreeWalkCat = CatController.GetNearFreeWalkCat(base.transform.localPosition, 64, visitorList.Select((Visitor visitor) => visitor.chara).Union(performers.Select((Performer performer) => performer.chara)).ToArray(), true);
			Character[] array = nearFreeWalkCat;
			foreach (Character character in array)
			{
				character.ChangeState(CharacterState.GotoDecoparts, new CharacterState_GotoDecoparts.Param(objManager));
			}
		}
	}

	private void _SummonPerformer()
	{
		if (IsMaxPerformer() || objManager == null || !objManager.IsFixed())
		{
			return;
		}
		Character[] array = CatController.GetNearFreeWalkCat(base.transform.localPosition, UnityEngine.Random.Range(2, 4), visitorList.Select((Visitor visitor) => visitor.chara).Union(performers.Select((Performer performer) => performer.chara)).ToArray(), true);
		if (array.Length <= 0)
		{
			if (performers.Count >= nextPerformance.startPoint.Length)
			{
				return;
			}
			array = visitorList.Select((Visitor visitor) => visitor.chara).ToArray();
			if (array.Length <= 0)
			{
				return;
			}
		}
		int count = performers.Count;
		int num = Mathf.Max(0, Mathf.Min(array.Length, nextPerformance.startPoint.Length - count));
		for (int num2 = 0; num2 < num; num2++)
		{
			Vector3 value = RevisionTurn(performerWaitingPoint[num2 + count]);
			array[num2].ChangeState(CharacterState.GotoDecoparts, new CharacterState_GotoDecoparts.Param(objManager, value));
		}
		if (visitorList.Count < maxVisitor)
		{
			for (int num3 = num; num3 < array.Length; num3++)
			{
				array[num3].ChangeState(CharacterState.GotoDecoparts, new CharacterState_GotoDecoparts.Param(objManager));
			}
		}
	}

	private bool IsMaxPerformer()
	{
		if (nextPerformance == null)
		{
			return true;
		}
		return performers.Count >= nextPerformance.startPoint.Length;
	}

	protected override Param IsUsable(Character chara)
	{
		if (IsAllBusy())
		{
			return null;
		}
		if (chara.CurrentState != null && chara.CurrentState.State != CharacterState.GotoDecoparts)
		{
			return null;
		}
		Vector3 vector = RevisionTurn(chara.transform.localPosition - base.transform.localPosition);
		Vector3[][] array = new Vector3[2][] { performerWaitingPoint, entryPoints };
		CharacterState[] array2 = new CharacterState[2]
		{
			CharacterState.Decoparts_StagePerfomer,
			CharacterState.Decoparts_Stage
		};
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] == null)
			{
				continue;
			}
			Vector3[] array3 = array[i];
			foreach (Vector3 vector2 in array3)
			{
				if (!((vector2 - vector).sqrMagnitude > 0.2f))
				{
					RoutineParam param = new RoutineParam();
					return CreateParam(array2[i], param);
				}
			}
		}
		return null;
	}
}
