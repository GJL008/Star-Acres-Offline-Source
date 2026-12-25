using System;
using System.Collections;
using System.Linq;
using UnityEngine;

public class CharacterState_Decoparts_DeptFerris : CharacterState_DecopartsBase
{
	private DeptFerris deptFerris;

	private DeptFerris.RoutineParam routineParam;

	private Vector3[] returnPath;

	private Action getOnCallback;

	private DeptFerrisGondola gondola;

	private DeptFerrisGondola.Seat seat;

	private Vector3 DeptFerrisPosition = Vector3.zero;

	private Transform gondolaTransform;

	public bool IsGlad { get; private set; }

	public bool Abort { get; private set; }

	public CharacterState_Decoparts_DeptFerris(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_DeptFerris)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		IsGlad = false;
		playing = false;
		_CancelGetOn();
		if (gondola != null)
		{
			gondola.GetOff(this, seat);
		}
		RestoreShadow();
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		animeManager.SetActiveShadow(true);
		RestoreShadow();
		SetRotate(0f);
		if (routineParam != null)
		{
			SetPosition(routineParam.entryPoint + (Vector3)UnityEngine.Random.insideUnitCircle);
		}
		return base.OnDecopartsMoving();
	}

	private IEnumerator _Accept()
	{
		animeManager.PlayLoop(CharaAnime.Wait);
		Vector3 waitPosition;
		while (!deptFerris.Accept(this, out waitPosition))
		{
			yield return null;
		}
		GotoWalkLinerNoNormalize(waitPosition);
		yield return null;
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		routineParam = (DeptFerris.RoutineParam)param_;
		deptFerris = (DeptFerris)decoparts;
		playing = true;
		RunAsyncAndBlockedResume(_Accept());
		yield return null;
		RunAsyncAndBlockedResume(_Wait());
		yield return null;
		if (RequestingAbort())
		{
			_CancelGetOn();
			RunAsyncAndBlockedResume(_GotoWorkFromBeforeGetOn());
			yield return null;
		}
		seat = gondola.AcquireSeat();
		SetLookDirection(_GetGondolaPosition());
		PlayJumpMotionToDynamicObjectAsync(_GetGondolaPosition, seat.offset, 5.1f, 0.1f);
		yield return null;
		RunAsyncAndBlockedResume(_OnGondola());
		yield return null;
		returnPath = deptFerris.GetReturnPath();
		character.SetFront();
		character.SetLeftOrRight(!decoparts.IsTurned());
		PlayJumpMotionAsync(returnPath[0] + seat.offset);
		yield return null;
		PlayAnimeAsync(CharaAnime.GladMute, UnityEngine.Random.Range(3, 5));
		yield return null;
		GotoRunningOrWalkNoNormalizeIfAbort(returnPath.Skip(1).ToArray());
		yield return null;
		yield return null;
	}

	private DeptFerris.ActionType _GetRandomActionOnGondola()
	{
		DeptFerris.Action[] actions = deptFerris.actions;
		int num = 0;
		DeptFerris.Action[] array = actions;
		foreach (DeptFerris.Action action in array)
		{
			num += action.ratio;
		}
		int num2 = UnityEngine.Random.Range(0, num);
		DeptFerris.ActionType result = DeptFerris.ActionType.Glad;
		for (int j = 0; j < actions.Length; j++)
		{
			int ratio = actions[j].ratio;
			if (ratio <= num2)
			{
				num2 -= ratio;
				continue;
			}
			result = actions[j].type;
			break;
		}
		return result;
	}

	private IEnumerator _OnGondola()
	{
		gondola.GetOn(this);
		_NotifyGetOnFinished();
		if (UnityEngine.Random.Range(0, 100) < 20)
		{
			PlayAnimeAndMoveAsync(CharaAnime.FarmCare, _GetGondolaPosition, seat.offset, -1f);
			yield return null;
		}
		bool playAnime = false;
		bool moving = false;
		animeManager.PlayLoop(CharaAnime.Wait);
		Vector3 toMove = Vector3.zero;
		Vector3 fromMove = Vector3.zero;
		float moveTimeCount = 0f;
		float moveTime = 0f;
		bool escape = false;
		bool playEscapeAnime = false;
		bool sit = false;
		float sitTime = 0f;
		float actionTimer = UnityEngine.Random.Range(0f, deptFerris.actionIntervalOnGondola);
		DeptFerris.ActionType beforeAction = DeptFerris.ActionType.Turn;
		while (!gondola.EnabledGetOff())
		{
			float dt = Time.deltaTime;
			if (!playAnime)
			{
				actionTimer += dt;
			}
			if (!sit && RequestingAbort())
			{
				Abort = true;
				if (!escape)
				{
					escape = true;
					playAnime = true;
					playEscapeAnime = true;
					if (UnityEngine.Random.Range(0, 100) < 70)
					{
						animeManager.Play(CharaAnime.Angry, () =>
						{
							if (playAnime)
							{
								animeManager.PlayLoop(CharaAnime.Wait);
								playAnime = false;
								playEscapeAnime = false;
							}
						});
					}
					else
					{
						animeManager.Play(CharaAnime.Heartbroken, 5, () =>
						{
							if (playAnime)
							{
								animeManager.PlayLoop(CharaAnime.Wait);
								playAnime = false;
								playEscapeAnime = false;
							}
						});
					}
				}
			}
			if (escape)
			{
				if (!playEscapeAnime)
				{
					DeptFerris.ExitInfo info = deptFerris.GetExitPoints(gondola);
					if (info != null)
					{
						gondola.GetOff(this, seat);
						Vector3 landingPoint = deptFerris.TransformPoint(info.exitPoints[UnityEngine.Random.Range(0, info.exitPoints.Length)]);
						character.SetLeftOrRight(deptFerris.IsTurned() ^ info.left);
						character.SetFrontOrBack(info.front);
						PlayJumpMotionAsync(landingPoint);
						yield return null;
						SetLookDirection(decoparts.GetCenter());
						WaitAsync(0.8f);
						yield return null;
						if (UnityEngine.Random.Range(0, 100) < 70)
						{
							PlayAnimeAsync(CharaAnime.Heartbroken, 5);
							yield return null;
						}
						QuitCurrentState();
						yield return null;
					}
				}
			}
			else if (!sit && !moving && !playAnime && actionTimer > deptFerris.actionIntervalOnGondola)
			{
				actionTimer -= deptFerris.actionIntervalOnGondola;
				DeptFerris.ActionType actionType;
				do
				{
					actionType = _GetRandomActionOnGondola();
				}
				while (actionType == DeptFerris.ActionType.Sit && beforeAction == DeptFerris.ActionType.Sit);
				beforeAction = actionType;
				switch (actionType)
				{
				case DeptFerris.ActionType.Glad:
					IsGlad = Character.IsFront(character.Direction);
					playAnime = true;
					animeManager.Play(CharaAnime.GladMute, 3, () =>
					{
						IsGlad = false;
						if (playAnime && !playEscapeAnime)
						{
							animeManager.PlayLoop(CharaAnime.Wait);
							playAnime = false;
						}
					});
					break;
				case DeptFerris.ActionType.Move:
				{
					DeptFerrisGondola.Seat nextSeat = gondola.AcquireSeat();
					if (nextSeat != null)
					{
						gondola.ReleaseSeat(seat);
						fromMove = seat.offset;
						seat = nextSeat;
						toMove = seat.offset;
						moveTime = (toMove - fromMove).magnitude / character.WalkSpeed;
						moveTimeCount = 0f;
						character.SetDirectionByVector(toMove - fromMove);
						animeManager.PlayLoop(CharaAnime.Walk);
						moving = true;
					}
					break;
				}
				case DeptFerris.ActionType.Turn:
					if (UnityEngine.Random.Range(0, 100) < 75)
					{
						character.SetFrontOrBack(UnityEngine.Random.Range(0, 2) == 0);
						character.SetLeftOrRight(UnityEngine.Random.Range(0, 2) == 0);
					}
					break;
				case DeptFerris.ActionType.Sit:
					character.SetLeftOrRight(seat.left);
					character.SetFrontOrBack(seat.front);
					PlayAnimeAndMoveAsync(CharaAnime.Sitdown2, _GetGondolaPosition, deptFerris.sitdownOffset + seat.offset, -1f);
					yield return null;
					sitTime = UnityEngine.Random.Range(deptFerris.minSitTime, deptFerris.maxSitTime);
					sit = true;
					break;
				}
			}
			if (sit)
			{
				sitTime -= dt;
				SetPosition(_GetGondolaPosition() + seat.offset + deptFerris.sitdownOffset);
				if (sitTime <= 0f || RequestingAbort())
				{
					PlayAnimeAndMoveAsync(CharaAnime.Situp2, _GetGondolaPosition, seat.offset, -1f);
					yield return null;
					sitTime = 0f;
					sit = false;
				}
			}
			else if (!moving)
			{
				SetPosition(_GetGondolaPosition() + seat.offset);
			}
			else
			{
				moveTimeCount += dt;
				float a = Mathf.Clamp01(moveTimeCount / moveTime);
				SetPosition(_GetGondolaPosition() + Vector3.Lerp(fromMove, toMove, a));
				if (a >= 1f)
				{
					animeManager.PlayLoop(CharaAnime.Wait);
					moving = false;
				}
			}
			yield return null;
		}
		playAnime = false;
		if (sit)
		{
			PlayAnimeAndMoveAsync(CharaAnime.Situp2, _GetGondolaPosition, seat.offset, -1f);
			yield return null;
			sit = false;
		}
		gondola.GetOff(this, seat);
	}

	public void GetOn(DeptFerrisGondola gondola, Action callback)
	{
		getOnCallback = callback;
		this.gondola = gondola;
		DeptFerrisPosition = deptFerris.transform.localPosition;
		gondolaTransform = gondola.transform;
	}

	private void _CancelGetOn()
	{
		if (getOnCallback != null)
		{
			_NotifyGetOnFinished();
		}
		else if (deptFerris != null)
		{
			deptFerris.CancelGetOn(this);
		}
	}

	private void _NotifyGetOnFinished()
	{
		Action action = getOnCallback;
		getOnCallback = null;
		if (action != null)
		{
			action();
		}
	}

	private IEnumerator _Wait()
	{
		animeManager.PlayLoop(CharaAnime.Wait);
		float actionTimer = 0f;
		float actionInterval = deptFerris.waitActionInterval;
		int beforeOtherCharas = 0;
		bool playAnime = false;
		while (getOnCallback == null && !RequestingAbort())
		{
			CharacterState_Decoparts_DeptFerris[] other = deptFerris.GetOtherWaitChara(this);
			if (other.Length < beforeOtherCharas && !playAnime)
			{
				playAnime = true;
				animeManager.Play(CharaAnime.Heartbroken, 3, () =>
				{
					if (playAnime)
					{
						animeManager.PlayLoop(CharaAnime.Wait);
						playAnime = false;
					}
				});
			}
			beforeOtherCharas = other.Length;
			if (!playAnime && deptFerris.ExistGladChara)
			{
				character.SetBack();
				character.SetLeftOrRight(decoparts.IsTurned());
				playAnime = true;
				animeManager.Play(CharaAnime.GladMute2, 3, () =>
				{
					if (playAnime)
					{
						animeManager.PlayLoop(CharaAnime.Wait);
						playAnime = false;
					}
				});
			}
			if (actionTimer > actionInterval && !playAnime)
			{
				int random = UnityEngine.Random.Range(0, 100);
				if (random < 70)
				{
					if (other.Length > 0)
					{
						SetLookDirection(other[UnityEngine.Random.Range(0, other.Length)].GetPosition());
					}
					else
					{
						character.SetBack();
						character.SetLeftOrRight(decoparts.IsTurned());
					}
				}
				else
				{
					playAnime = true;
					character.SetLeftOrRight(UnityEngine.Random.Range(0, 2) == 0);
					animeManager.Play(CharaAnime.DrumNoTool, 3, () =>
					{
						if (playAnime)
						{
							animeManager.PlayLoop(CharaAnime.Wait);
							playAnime = false;
						}
					});
				}
				actionTimer -= actionInterval;
			}
			actionTimer += Time.deltaTime;
			yield return null;
		}
		playAnime = false;
	}

	private IEnumerator _GotoWorkFromBeforeGetOn()
	{
		Vector3[] path = deptFerris.GetReturnPath();
		character.SetFront();
		if (UnityEngine.Random.Range(0, 100) < 60)
		{
			PlayAnimeAsync(CharaAnime.Heartbroken, 3);
			yield return null;
			animeManager.PlayLoop(CharaAnime.HeartbrokenWalk);
			Vector3[] array = path;
			foreach (Vector3 p in array)
			{
				SetLookDirection(p);
				MoveLinearAsync(p, character.WalkSpeed);
				yield return null;
			}
		}
		else
		{
			if (UnityEngine.Random.Range(0, 100) < 80)
			{
				PlayAnimeAsync(CharaAnime.Angry);
				yield return null;
			}
			GotoRunningLinerNoNormalize(path);
			yield return null;
		}
		QuitCurrentState();
		yield return null;
	}

	private Vector3 _GetGondolaPosition()
	{
		if (gondola == null)
		{
			return Vector3.zero;
		}
		return DeptFerrisPosition + gondolaTransform.localPosition;
	}
}
