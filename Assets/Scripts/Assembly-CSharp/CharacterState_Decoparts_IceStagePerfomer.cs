using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterState_Decoparts_IceStagePerfomer : CharacterState_DecopartsBase
{
	public new enum State
	{
		Wait = 1,
		StartPerformance = 2,
		StandBy = 4,
		NowPerformance = 8,
		EndPerformance = 0x10,
		Move = 0x20,
		Abort = 0x40
	}

	private IceStage IceStage;

	private IceStage.RoutineParam param;

	private IceStage.Performer performer;

	private IceStage.Performance performance;

	public bool AbortPerformance;

	private Character leaveChara;

	private bool encore;

	private bool[] wipeouted = new bool[10];

	private GameObject micstand;

	public State PerformerState { get; private set; }

	public bool QuitState { get; private set; }

	public CharacterState_Decoparts_IceStagePerfomer(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_IceStagePerfomer)
	{
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		RestoreShadow();
		for (int i = 0; i < wipeouted.Length; i++)
		{
			wipeouted[i] = false;
		}
		if (IceStage != null)
		{
			IceStage.StopIceStageBGM();
			IceStage.endEffectInterval();
		}
		_InactiveMicstand();
		PlayAngryOrHeartBrokenAnimeAsync();
		yield return null;
		RunAsyncAndBlockedResume(base.OnDecopartsMoving());
		yield return null;
	}

	public override void OnFinished()
	{
		RestoreShadow();
		QuitState = true;
		for (int i = 0; i < wipeouted.Length; i++)
		{
			wipeouted[i] = false;
		}
		if (IceStage != null)
		{
			IceStage.endEffectInterval();
			_Release();
		}
		base.OnFinished();
	}

	public void StartPerformance(IceStage.Performance performance)
	{
		this.performance = performance;
		PerformerState = State.StartPerformance;
	}

	public void NotifyLeave(CharacterState_Decoparts_IceStagePerfomer target)
	{
		leaveChara = target.character;
	}

	private void _CheckFull()
	{
		if (IceStage.FullPerformer(performer) && !RequestingAbort())
		{
			ChangeState(CharacterState.GotoDecoparts, new CharacterState_GotoDecoparts.Param(objManager));
			QuitCurrentState();
		}
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		IceStage = (IceStage)decoparts;
		param = (IceStage.RoutineParam)param_;
		PerformerState = State.Wait;
		performer = IceStage.AssignPerformer(character, this);
		if (performer == null)
		{
			if (!RequestingAbort())
			{
				ChangeState(CharacterState.GotoDecoparts, new CharacterState_GotoDecoparts.Param(objManager));
				yield return null;
			}
			QuitCurrentState();
			yield return null;
		}
		do
		{
			RunAsyncAndBlockedResume(_Wait());
			yield return null;
			RunAsyncAndBlockedResume(_Performance());
			yield return null;
			if (encore)
			{
				GotoRunningLinerNoNormalize(TransformPoint(IceStage.perfomerRepeatRoute));
				yield return null;
				GotoRunningLinerNoNormalize(IceStage.GetPerformerWaitPoint(performer));
				yield return null;
				PlayAnimeAsync(CharaAnime.FarmCare);
				yield return null;
			}
			_CheckFull();
			yield return null;
		}
		while (encore && !RequestingAbort());
	}

	public void Encore()
	{
		encore = true;
	}

	private IEnumerator _Performance()
	{
		encore = false;
		int performerIndex = performer.index;
		wipeouted[performerIndex] = false;
		RunAsyncAndBlockedResume(_MoveOnStage(IceStage.perfomerInRoute[performerIndex]));
		yield return null;
		if (!wipeouted[performerIndex])
		{
			GotoRunningLinerNoNormalize(TransformPoint(performance.startPoint[performerIndex]));
			yield return null;
		}
		SetLookDirection(IceStage.GetVisitorCenter());
		bool visitorIsLeft = Character.IsLeft(character.Direction);
		PlayLoop(CharaAnime.Wait);
		PerformerState = State.StandBy;
		IceStage.EntryPerformer = false;
		_ActiveMicstand();
		while (!IceStage.IsAllStandby() && !RequestingAbort() && leaveChara == null && !AbortPerformance)
		{
			yield return null;
		}
		yield return null;
		WaitAsync(1f, false);
		yield return null;
		bool isSinger = IceStage.IsSinger(performer);
		int actionIndex = 0;
		int loopCount = -1;
		List<IceStage.PerformerAction> actions = (wipeouted[performerIndex] ? performance.wipeoutFirstActions : ((!isSinger) ? performance.firstActions : performance.singerFirstActions));
		if (wipeouted[performerIndex] && performance.startPoint.Length == 1)
		{
			_Release();
			IceStage.NotifyLeave(this);
			QuitCurrentState();
			AbortPerformance = true;
			yield break;
		}
		if (!wipeouted[performerIndex] || performance.startPoint.Length > 1)
		{
			IceStage.PlayIceStageBGM();
			if (performance.isSnowing)
			{
				IceStage.startEffectInterval(3f);
			}
		}
		PerformerState = State.NowPerformance;
		while (true)
		{
			if (leaveChara != null || AbortPerformance || RequestingAbort())
			{
				if (RequestingAbort())
				{
					IceStage.NotifyLeave(this);
				}
				IceStage.StopIceStageBGM();
				AbortPerformance = true;
				if (leaveChara != null)
				{
					PlayLoop(CharaAnime.Heartbroken2);
					float time = 0f;
					while (time < 5f && !RequestingAbort())
					{
						time += Time.deltaTime;
						SetLookDirection(leaveChara.transform.localPosition);
						yield return null;
					}
				}
				_InactiveMicstand();
				if (!RequestingAbort())
				{
					PlayAnimeAsync(CharaAnime.Heartbroken, 5 + performerIndex);
					yield return null;
					IceStage.RoutePoint[] routes = IceStage.perfomerOutRoute[performerIndex].routes;
					foreach (IceStage.RoutePoint rp in routes)
					{
						Vector3 p = TransformPoint(rp.routePosition);
						SetLookDirection(p);
						PlayLoop(CharaAnime.HeartbrokenWalk);
						float time2 = ((Vector2)(p - GetPosition())).magnitude / character.WalkSpeed;
						if (rp.isjumpMove)
						{
							PlayJumpMotionAsync(p);
						}
						else
						{
							MoveLinearAsyncWithTime(p, time2);
						}
						yield return null;
					}
				}
				else
				{
					IceStage.RoutePoint[] routes2 = IceStage.perfomerOutRoute[performerIndex].routes;
					foreach (IceStage.RoutePoint rp2 in routes2)
					{
						Vector3 p2 = decoparts.TransformPoint(rp2.routePosition);
						SetLookDirection(p2);
						if (rp2.isjumpMove)
						{
							PlayJumpMotionAsync(p2);
						}
						else
						{
							GotoRunningLinerNoNormalize(p2);
						}
						yield return null;
					}
				}
				QuitCurrentState();
				yield return null;
				break;
			}
			IceStage.PerformerAction action = actions[actionIndex];
			character.SetLeftOrRight(visitorIsLeft ^ action.left);
			Vector3 basePosition = character.transform.localPosition;
			float oneLoopTime = animeManager.GetAnimeLength(action.anime);
			float totalTime = (float)Mathf.Max(1, action.loopCount) * oneLoopTime;
			float currentTime = 0f;
			if (action.withMove)
			{
				SetLookDirection(IceStage.TransformPoint(action.moveTo));
			}
			int loop = Mathf.Max(1, action.loopCount);
			while (loop > 0 && !RequestingAbort() && leaveChara == null && !AbortPerformance)
			{
				RestoreShadow();
				if (action.anime != CharaAnime.Sing || actions != performance.lastActions)
				{
				}
				if (!action.withJump && !action.withMove)
				{
					PlayLoopOnlyOnce(action.anime);
					yield return null;
				}
				else
				{
					animeManager.Play(action.anime);
					for (float time3 = 0f; time3 < oneLoopTime; time3 += Time.deltaTime)
					{
						if (RequestingAbort())
						{
							break;
						}
						if (!(leaveChara == null))
						{
							break;
						}
						if (AbortPerformance)
						{
							break;
						}
						currentTime += Time.deltaTime;
						float timeRatio = Mathf.Clamp01(currentTime / totalTime);
						Vector3 jumpPos = Vector3.zero;
						if (action.withJump)
						{
							HideShadow();
							jumpPos.y = calcHeight(action.a, action.q, timeRatio);
						}
						Vector3 movePos = basePosition;
						if (action.withMove)
						{
							movePos = Vector3.Lerp(basePosition, IceStage.TransformPoint(action.moveTo), timeRatio);
						}
						character.transform.localPosition = movePos + jumpPos;
						yield return null;
					}
				}
				loop--;
			}
			int num;
			actionIndex = (num = actionIndex + 1);
			if (num == actions.Count)
			{
				loopCount++;
				actionIndex = 0;
				if (loopCount < performance.loopCount)
				{
					actions = (wipeouted[performerIndex] ? performance.wipeoutLoopActions : ((!isSinger) ? performance.loopActions : performance.singerLoopActions));
				}
				else
				{
					if (loopCount != performance.loopCount)
					{
						IceStage.StopIceStageBGM();
						if (performance.isSnowing)
						{
							IceStage.endEffectInterval();
						}
						PerformerState = State.EndPerformance;
						PlayAnimeAsync(CharaAnime.Wait);
						yield return null;
						_InactiveMicstand();
						if (IceStage.GetVisitors() > 0)
						{
							PlayAnimeAsync(CharaAnime.Wait, 2 + performerIndex);
							yield return null;
						}
						else
						{
							_LookAtherPerformer();
							PlayAnimeAsync(CharaAnime.GladMute2, 5);
							yield return null;
						}
						IceStage.RoutePoint[] routes3 = IceStage.perfomerOutRoute[performerIndex].routes;
						foreach (IceStage.RoutePoint rp3 in routes3)
						{
							Vector3 p3 = decoparts.TransformPoint(rp3.routePosition);
							SetLookDirection(p3);
							if (rp3.isjumpMove && !wipeouted[performerIndex])
							{
								PlayJumpMotionAsync(p3);
							}
							else
							{
								GotoRunningLinerNoNormalize(p3);
							}
							yield return null;
						}
						GotoRunningLinerNoNormalize(TransformPoint(IceStage.perfomerLastPoint[performerIndex]));
						yield return null;
						if (!encore && IceStage.GetVisitors() > 0)
						{
							if (Random.Range(0, 100) < 50)
							{
								PlayAnimeAsync(CharaAnime.FarmCare);
								yield return null;
							}
							else
							{
								PlayAnimeAsync(CharaAnime.Glad, 3);
								yield return null;
							}
						}
						break;
					}
					actions = (wipeouted[performerIndex] ? performance.wipeoutLastActions : ((!isSinger) ? performance.lastActions : performance.singerLastActions));
				}
			}
			yield return null;
		}
		PerformerState = State.EndPerformance;
	}

	private IEnumerator _Wait()
	{
		PerformerState = State.Wait;
		SetLookDirection(IceStage.GetVisitorCenter());
		animeManager.PlayLoop(CharaAnime.Wait);
		float actionInterval = 5f;
		float actionTimer = 0f;
		float waitLimit = 30f;
		while (!RequestingAbort() && PerformerState == State.Wait && (waitLimit > 0f || IceStage.ExistVisitor()))
		{
			float dt = Time.deltaTime;
			actionTimer += dt;
			waitLimit -= dt;
			PerformerState = State.Move;
			if (actionTimer > actionInterval)
			{
				PlayAnimeAsync(CharaAnime.SurpriseMute);
				yield return null;
				PlayLoop(CharaAnime.Wait);
				actionTimer -= actionInterval;
			}
			Vector3 waitPoint = IceStage.GetPerformerWaitPoint(performer);
			if ((GetPosition() - waitPoint).sqrMagnitude > 0.01f)
			{
				GotoWalkLiner(waitPoint);
				yield return null;
				PlayLoop(CharaAnime.Wait);
			}
			if (PerformerState == State.Move)
			{
				PerformerState = State.Wait;
			}
			_CheckFull();
			SetLookDirection(IceStage.GetVisitorCenter());
			yield return null;
		}
		if (RequestingAbort() || (waitLimit < 0f && !IceStage.ExistVisitor()))
		{
			PerformerState = State.Abort;
			_Release();
			if (RequestingAbort())
			{
				PlayAngryOrHeartBrokenAnimeAsync();
				yield return null;
			}
			else
			{
				PlayAnimeAsync(CharaAnime.Heartbroken, 5);
				yield return null;
			}
			QuitCurrentState();
			yield return null;
		}
	}

	private IEnumerator _MoveOnStage(IceStage.Route perfomerInRoute)
	{
		Vector3 startPos = character.transform.localPosition;
		startPos += new Vector3(-0.1f, -0.1f, -1.01f);
		IceStage.RoutePoint[] routes = perfomerInRoute.routes;
		foreach (IceStage.RoutePoint rp in routes)
		{
			Vector3 p = decoparts.TransformPoint(rp.routePosition);
			SetLookDirection(p);
			if (rp.isjumpMove)
			{
				PlayJumpMotionAsync(p);
				yield return null;
				if (Random.Range(0, 99) >= IceStage.tumbleProb)
				{
					continue;
				}
				animeManager.PlayLoop(CharaAnime.Run);
				for (float t = 0f; t < 1f; t += Time.deltaTime)
				{
					yield return null;
				}
				if (Random.Range(0, 99) < IceStage.wipeoutProb)
				{
					wipeouted[performer.index] = true;
					animeManager.PlayLoop(CharaAnime.Tumble);
					float maxTime = animeManager.GetAnimeLength(CharaAnime.Tumble);
					for (float t2 = 0f; t2 < maxTime; t2 += Time.deltaTime)
					{
						character.transform.localPosition = Vector3.Lerp(p, startPos, Mathf.Clamp01(t2 / maxTime));
						yield return null;
					}
					startPos.z -= -1.02f;
					SetPosition(startPos);
					PlayAngryOrHeartBrokenAnimeAsync();
					yield return null;
				}
				else
				{
					PlayAnimeAsync(CharaAnime.Tumble);
					yield return null;
					PlayAngryOrHeartBrokenAnimeAsync();
					yield return null;
				}
			}
			else
			{
				GotoRunningLinerNoNormalize(p);
				yield return null;
			}
		}
	}

	private void _Release()
	{
		if (performer != null && IceStage != null)
		{
			IceStage.ReleasePerformer(performer);
		}
	}

	private void _ActiveMicstand()
	{
		micstand = IceStage.SetActiveMicstand(performer);
	}

	private void _InactiveMicstand()
	{
		if (!(micstand == null))
		{
			IceStage.SetInactiveMicstand(micstand);
			micstand = null;
		}
	}

	private void _LookAtherPerformer()
	{
		List<IceStage.Performer> performers = IceStage.GetPerformers();
		if (performers.Count <= 1)
		{
			return;
		}
		for (int i = 0; i < 5; i++)
		{
			IceStage.Performer performer = performers[Random.Range(0, performers.Count)];
			if (performer != this.performer)
			{
				if (performer != null && performer.chara != null)
				{
					SetLookDirection(performer.chara.transform.localPosition);
				}
				break;
			}
		}
	}

	private void _PlaySing()
	{
		SoundManager instance = EL_Singleton<SoundManager>.GetInstance();
		if (!instance.IsPlayingSE(SoundManager.SE.Vocal))
		{
			instance.Play(SoundManager.SE.Vocal);
		}
	}

	private float calcHeight(float a, float q, float t)
	{
		if (a <= 0f || q <= 0f)
		{
			return 0f;
		}
		float num = Mathf.Sqrt(q / a);
		float num2 = 2f * num * t;
		return (0f - a) * Mathf.Pow(num2 - num, 2f) + q;
	}

	private void _Log(string str)
	{
		Debug.Log(str);
	}
}
