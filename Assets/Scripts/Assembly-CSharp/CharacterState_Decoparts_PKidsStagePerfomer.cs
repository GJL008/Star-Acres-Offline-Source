using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterState_Decoparts_PKidsStagePerfomer : CharacterState_DecopartsBase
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

	private PKidsStage stage;

	private PKidsStage.RoutineParam param;

	private PKidsStage.Performer performer;

	private PKidsStage.Performance performance;

	public bool AbortPerformance;

	private Character leaveChara;

	private bool encore;

	private GameObject micstand;

	public State PerformerState { get; private set; }

	public bool QuitState { get; private set; }

	public CharacterState_Decoparts_PKidsStagePerfomer(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_PKidsStagePerfomer)
	{
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		if (stage != null)
		{
			stage.StopStageBGM();
		}
		_InactiveMicstand();
		PlayAngryOrHeartBrokenAnimeAsync();
		yield return null;
		RunAsyncAndBlockedResume(base.OnDecopartsMoving());
		yield return null;
	}

	public override void OnFinished()
	{
		QuitState = true;
		if (stage != null)
		{
			_Release();
		}
		base.OnFinished();
	}

	public void StartPerformance(PKidsStage.Performance performance)
	{
		this.performance = performance;
		PerformerState = State.StartPerformance;
	}

	public void NotifyLeave(CharacterState_Decoparts_PKidsStagePerfomer target)
	{
		leaveChara = target.character;
	}

	private void _CheckFull()
	{
		if (stage.FullPerformer(performer) && !RequestingAbort())
		{
			ChangeState(CharacterState.GotoDecoparts, new CharacterState_GotoDecoparts.Param(objManager));
			QuitCurrentState();
		}
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		stage = (PKidsStage)decoparts;
		param = (PKidsStage.RoutineParam)param_;
		PerformerState = State.Wait;
		performer = stage.AssignPerformer(character, this);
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
				GotoRunningLinerNoNormalize(TransformPoint(stage.perfomerRepeatRoute));
				yield return null;
				GotoRunningLinerNoNormalize(stage.GetPerformerWaitPoint(performer));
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
		GotoRunningLinerNoNormalize(decoparts.TransformPoint(stage.perfomerInRoute));
		yield return null;
		int performerIndex = performer.index;
		GotoRunningLinerNoNormalize(TransformPoint(performance.startPoint[performerIndex]));
		yield return null;
		SetLookDirection(stage.GetVisitorCenter());
		bool visitorIsLeft = Character.IsLeft(character.Direction);
		PlayLoop(CharaAnime.Wait);
		PerformerState = State.StandBy;
		stage.EntryPerformer = false;
		_ActiveMicstand();
		while (!stage.IsAllStandby() && !RequestingAbort() && leaveChara == null && !AbortPerformance)
		{
			yield return null;
		}
		yield return null;
		WaitAsync(1f, false);
		yield return null;
		bool isSinger = stage.IsSinger(performer);
		int actionIndex = 0;
		int loopCount = -1;
		List<PKidsStage.PerformerAction> actions = ((!isSinger) ? performance.firstActions : performance.singerFirstActions);
		stage.PlayStageBGM();
		PerformerState = State.NowPerformance;
		while (true)
		{
			if (leaveChara != null || AbortPerformance || RequestingAbort())
			{
				if (RequestingAbort())
				{
					stage.NotifyLeave(this);
				}
				stage.StopStageBGM();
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
					Vector3[] array = TransformPoint(stage.perfomerOutRoute);
					foreach (Vector3 p in array)
					{
						SetLookDirection(p);
						PlayLoop(CharaAnime.HeartbrokenWalk);
						float time2 = ((Vector2)(p - GetPosition())).magnitude / character.WalkSpeed;
						MoveLinearAsyncWithTime(p, time2);
						yield return null;
					}
				}
				else
				{
					GotoRunningLinerNoNormalize(TransformPoint(stage.perfomerOutRoute));
					yield return null;
				}
				QuitCurrentState();
				yield return null;
				break;
			}
			PKidsStage.PerformerAction action = actions[actionIndex];
			character.SetLeftOrRight(visitorIsLeft ^ action.left);
			int loop = Mathf.Max(1, action.loopCount);
			while (loop > 0 && !RequestingAbort() && leaveChara == null && !AbortPerformance)
			{
				if (action.anime != CharaAnime.Sing || actions != performance.lastActions)
				{
				}
				PlayLoopOnlyOnce(action.anime);
				yield return null;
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
					actions = ((!isSinger) ? performance.loopActions : performance.singerLoopActions);
				}
				else
				{
					if (loopCount != performance.loopCount)
					{
						stage.StopStageBGM();
						if (performerIndex == 0)
						{
							stage.PlayActionSE();
						}
						PerformerState = State.EndPerformance;
						PlayAnimeAsync(CharaAnime.Wait);
						yield return null;
						_InactiveMicstand();
						if (stage.GetVisitors() > 0)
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
						GotoRunningLinerNoNormalize(TransformPoint(stage.perfomerOutRoute));
						yield return null;
						GotoRunningLinerNoNormalize(TransformPoint(stage.perfomerLastPoint[performerIndex]));
						yield return null;
						if (!encore && stage.GetVisitors() > 0)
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
					actions = ((!isSinger) ? performance.lastActions : performance.singerLastActions);
				}
			}
			yield return null;
		}
		PerformerState = State.EndPerformance;
	}

	private IEnumerator _Wait()
	{
		PerformerState = State.Wait;
		SetLookDirection(stage.GetVisitorCenter());
		animeManager.PlayLoop(CharaAnime.Wait);
		float actionInterval = 5f;
		float actionTimer = 0f;
		float waitLimit = 30f;
		while (!RequestingAbort() && PerformerState == State.Wait && (waitLimit > 0f || stage.ExistVisitor()))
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
			Vector3 waitPoint = stage.GetPerformerWaitPoint(performer);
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
			SetLookDirection(stage.GetVisitorCenter());
			yield return null;
		}
		if (RequestingAbort() || (waitLimit < 0f && !stage.ExistVisitor()))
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

	private void _Release()
	{
		if (performer != null && stage != null)
		{
			stage.ReleasePerformer(performer);
		}
	}

	private void _ActiveMicstand()
	{
		micstand = stage.SetActiveMicstand(performer);
	}

	private void _InactiveMicstand()
	{
		if (!(micstand == null))
		{
			stage.SetInactiveMicstand(micstand);
			micstand = null;
		}
	}

	private void _LookAtherPerformer()
	{
		List<PKidsStage.Performer> performers = stage.GetPerformers();
		if (performers.Count <= 1)
		{
			return;
		}
		for (int i = 0; i < 5; i++)
		{
			PKidsStage.Performer performer = performers[Random.Range(0, performers.Count)];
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
}
