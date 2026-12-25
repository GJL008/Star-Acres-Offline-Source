using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_QueueSystem : CharacterState_DecopartsBase
{
	private QueueSystem queue;

	private bool taped;

	private float sleepTime;

	public int WaitPointIndex = -1;

	public bool BeSkiped;

	private bool wakeup;

	public bool Sleeping
	{
		get
		{
			return sleepTime > 3f;
		}
	}

	public CharacterState_Decoparts_QueueSystem(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_QueueSystem)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		if (queue != null)
		{
			queue.ReleaseWaitPointSafe(this);
		}
		playing = false;
	}

	protected override void TapReaction()
	{
		taped = true;
	}

	private IEnumerator _Sleep()
	{
		wakeup = false;
		sleepTime = Random.Range(queue.minSleepTime, queue.maxSleepTime);
		if (queue.fixedSleepDirection)
		{
			character.SetLeftOrRight(queue.sleepDirection ^ decoparts.IsTurned());
		}
		PlayAnimeAsync(CharaAnime.SleepBegin);
		yield return null;
		animeManager.PlayLoop(CharaAnime.Sleeping);
		while (sleepTime > 0f && !RequestingAbort())
		{
			if (taped)
			{
				taped = false;
				if (Random.Range(0, 100) < 80)
				{
					sleepTime = 0f;
					PlayAnimeAsync(CharaAnime.Surprise);
					yield return null;
					yield break;
				}
				PlayAnimeAsync(CharaAnime.Angry);
				yield return null;
				PlayAnimeAsync(CharaAnime.SleepBegin);
				yield return null;
				animeManager.PlayLoop(CharaAnime.Sleeping);
				sleepTime = Random.Range(queue.minSleepTime, queue.maxSleepTime);
			}
			else if (wakeup)
			{
				wakeup = false;
				sleepTime = 0f;
				break;
			}
			float dt = Time.deltaTime;
			sleepTime -= dt;
			yield return null;
		}
		PlayAnimeAsync(CharaAnime.SleepEnd);
		yield return null;
		if (BeSkiped && !RequestingAbort())
		{
			RunAsyncAndBlockedResume(_LookAround());
			yield return null;
		}
	}

	public void WakeUp()
	{
		wakeup = true;
	}

	private IEnumerator _LookAround()
	{
		animeManager.PlayLoop(CharaAnime.Wait);
		character.SetFront();
		float time = Random.Range(queue.minLookAround, queue.maxLookAround);
		float action = 0f;
		while (time > 0f && !RequestingAbort())
		{
			if (action > 0.5f)
			{
				Character.DIRECTION beforeDirection = character.Direction;
				character.SetLeftOrRight(Random.Range(0, 2) == 0);
				action -= 0.5f;
				if (character.Direction != beforeDirection)
				{
					animeManager.UpdateImage();
				}
			}
			float dt = Time.deltaTime;
			time -= dt;
			action += dt;
			yield return null;
		}
	}

	private bool _IsWaitedOnNext()
	{
		if (queue.IsTop(this))
		{
			return false;
		}
		return queue.IsWaited(queue.NextWaitPoint(WaitPointIndex));
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		playing = true;
		QueueSystem.RoutineParam param = param_ as QueueSystem.RoutineParam;
		queue = param.queueSystem;
		if (!queue.Assign(this, param))
		{
			yield break;
		}
		CharacterState_Decoparts_QueueSystem nextChara = queue.GetNextChara(this);
		float actionTimer = 0f;
		float checkTimer = 0f;
		bool useDecoparts = false;
		bool first = true;
		int random = 0;
		while (!RequestingAbort())
		{
			float dt = Time.deltaTime;
			CharacterState_Decoparts_QueueSystem currentNext = queue.GetNextChara(this);
			if (nextChara != null && currentNext != null && nextChara != currentNext)
			{
				PlayAnimeAsync(CharaAnime.Angry);
				yield return null;
			}
			nextChara = currentNext;
			checkTimer -= dt;
			int num;
			if (checkTimer <= 0f)
			{
				if (queue.IsSkippable(this))
				{
					random = Random.Range(0, 100);
					random = (num = random - queue.wakeupParsentOnSkippable);
					if (num < 0)
					{
						PlayAnimeAsync(CharaAnime.GladMute2, 2);
						yield return null;
						queue.WalkupNextChara(this);
					}
					else
					{
						num = random - queue.skippedParsentOnSkippable;
						if (num < 0)
						{
							queue.SkipWaitPoint(this);
							Vector3 p = queue.GetSkipPointPosition(this);
							nextChara = null;
							PlayAnimeAsync(CharaAnime.Wait, 3);
							yield return null;
							GotoRunningLinerNoNormalize(p);
							yield return null;
							GotoRunningLinerNoNormalize(queue.GetWaitPointPosition(this));
							yield return null;
						}
					}
				}
				while (!_IsWaitedOnNext())
				{
					if (!queue.IsTop(this))
					{
						if (queue.IsSleepingPrevChara(this) && Random.Range(0, 100) < 50)
						{
							SetLookDirection(queue.GetPrevWaitPointPosition(this));
							PlayAnimeAsync(CharaAnime.GladMute2, 2);
							yield return null;
							queue.WalkupPrevChara(this);
						}
						queue.MoveNextWaitPoint(this);
						Vector3 p2 = queue.GetWaitPointPosition(this);
						if (first)
						{
							KeepGotoNoNormalize(p2);
						}
						else
						{
							GotoWalkLinerNoNormalize(p2);
						}
						yield return null;
						continue;
					}
					goto IL_0345;
				}
				goto IL_0490;
			}
			goto IL_04bb;
			IL_0490:
			checkTimer = Random.Range(queue.minCheckInterval, queue.maxCheckInterval);
			goto IL_04bb;
			IL_04bb:
			animeManager.PlayLoop(CharaAnime.Wait);
			first = false;
			actionTimer += dt;
			if (taped)
			{
				taped = false;
				if (Random.Range(0, 100) < 70)
				{
					PlayAnimeAsync(CharaAnime.Surprise);
					yield return null;
				}
				else
				{
					PlayAnimeAsync(CharaAnime.Glad);
					yield return null;
				}
				animeManager.PlayLoop(CharaAnime.Wait);
			}
			if (actionTimer < queue.actionInterval)
			{
				yield return null;
				continue;
			}
			actionTimer -= queue.actionInterval;
			random = Random.Range(0, 100);
			random = (num = random - queue.sleepParsent);
			if (num < 0 && !queue.IsTop(this))
			{
				RunAsyncAndBlockedResume(_Sleep());
				yield return null;
				checkTimer = 0f;
				nextChara = null;
				animeManager.PlayLoop(CharaAnime.Wait);
			}
			else
			{
				random = (num = random - queue.lookAroundParsent);
				if (num < 0)
				{
					RunAsyncAndBlockedResume(_LookAround());
					yield return null;
				}
				else
				{
					random = (num = random - queue.lookToDecoparts);
					if (num < 0)
					{
						SetLookDirection(decoparts.GetCenter());
						if (decoparts != null && decoparts.Working)
						{
							PlayAnimeAsync(CharaAnime.GladMute2, Random.Range(2, 4));
							yield return null;
							animeManager.PlayLoop(CharaAnime.Wait);
						}
					}
					else
					{
						random = (num = random - queue.turnParsent);
						if (num < 0)
						{
							character.SetLeftOrRight();
							PlayAnimeAsync(CharaAnime.FastTurn, Random.Range(5, 10));
							yield return null;
							PlayLoop(CharaAnime.Wait);
						}
						else
						{
							num = random - queue.danceParsent;
							if (num < 0)
							{
								bool left = Util.RandomBool();
								character.SetLeftOrRight(left);
								PlayAnimeAsync(CharaAnime.DrumNoTool, 3);
								yield return null;
								character.SetLeftOrRight(!left);
								PlayAnimeAsync(CharaAnime.DrumNoTool, 3);
								yield return null;
								PlayLoop(CharaAnime.Wait);
							}
							else if (queue.IsTop(this))
							{
								SetLookDirection(decoparts.GetCenter());
							}
							else
							{
								SetLookDirection(queue.GetNextWaitPointPosition(this));
							}
						}
					}
				}
			}
			yield return null;
			continue;
			IL_0345:
			if (decoparts.AcceptableFromQueue() && queue.TryAccept())
			{
				useDecoparts = true;
				break;
			}
			goto IL_0490;
		}
		if (!RequestingAbort() && useDecoparts)
		{
			queue.ReleaseWaitPointSafe(this);
			GotoWalkLinerNoNormalize(decoparts.TransformPoint(queue.entryPoint));
			yield return null;
			if (!RequestingAbort())
			{
				ChangeState(queue.transitionState, new DecopartsManager.Param(decoparts, null, queue.transitionState));
				yield break;
			}
		}
		if (RequestingAbort())
		{
			if (Random.Range(0, 100) < 80)
			{
				PlayAngryOrHeartBrokenAnimeAsync();
				yield return null;
			}
			queue.ReleaseWaitPointSafe(this);
			QuitCurrentState();
			yield return null;
		}
		else
		{
			queue.ReleaseWaitPointSafe(this);
		}
	}
}
