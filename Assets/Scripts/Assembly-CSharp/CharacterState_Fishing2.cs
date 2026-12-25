using System;
using System.Collections;
using UnityEngine;

public class CharacterState_Fishing2 : CharacterStateBase
{
	private enum CatState
	{
		WaitingByThrowBait = 0,
		ThrowBait = 1,
		Waiting = 2,
		Fishing = 3,
		Fighting = 4,
		Cancel = 5,
		FightWin_StartCatch = 6,
		FightWin_WaitCatch = 7,
		FightWin_WaitForCloseUI = 8,
		FightWin_Glad = 9,
		FightLose = 10,
		Finish = 11
	}

	public FishingRod Rod;

	private Vector3[] paths;

	private bool pulling;

	private bool startPull;

	private Action onFinishThrowBait;

	private Action onFinishCancel;

	private Action onFinishLoseAnimation;

	private Action throwFloat;

	private Action onFinishGlad;

	private bool superGlad;

	private CatState catState;

	public CharacterState_Fishing2(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Fishing2, CharacterStateType.Work)
	{
	}

	public override IEnumerator Routine(object param, bool resumed)
	{
		FishingPoint point = (FishingPoint)param;
		GotoRunningWithWarpOnInvisible(point.EntryGrid);
		yield return null;
		Vector3 basePoint = point.GetPosition();
		paths = Array.ConvertAll(point.Routes, (Vector3 p) => p + basePoint);
		GotoRunningLiner(paths);
		yield return null;
		point.NotifyArrival();
		while (true)
		{
			IL_0122:
			character.SetFront();
			character.SetLeft();
			animeManager.PlayLoop(CharaAnime.FishingWait);
			if (catState != CatState.ThrowBait && catState != CatState.Finish)
			{
				catState = CatState.WaitingByThrowBait;
				while (catState == CatState.WaitingByThrowBait)
				{
					yield return null;
				}
			}
			if (catState == CatState.Finish)
			{
				break;
			}
			if (onFinishThrowBait != null)
			{
				Action tmp = onFinishThrowBait;
				onFinishThrowBait = null;
				tmp();
			}
			while (true)
			{
				catState = CatState.Waiting;
				Rod.Mode = FishingRod.MODE.Fixed;
				Rod.FixedBend = 0f;
				animeManager.PlayLoop(CharaAnime.FishWait);
				while (catState == CatState.Waiting)
				{
					yield return null;
				}
				if (catState == CatState.Finish)
				{
					break;
				}
				CharacterAnimeManager.CALLBACK_INFO callback = new CharacterAnimeManager.CALLBACK_INFO(5, _ThrowFloat);
				Rod.Mode = FishingRod.MODE.SyncObjectAnimation;
				PlayAnimeAsync(CharaAnime.FishingStart, new CharacterAnimeManager.CALLBACK_INFO[1] { callback });
				yield return null;
				point.NotifyFinishStartAnimation();
				Rod.Mode = FishingRod.MODE.Fixed;
				Rod.FixedBend = 0f;
				animeManager.PlayLoop(CharaAnime.Fishing);
				while (catState == CatState.Fishing)
				{
					yield return null;
				}
				if (catState != CatState.Fighting)
				{
					if (catState == CatState.Cancel)
					{
						RunAsyncAndBlockedResume(_CancelFishing());
						yield return null;
						continue;
					}
					goto IL_0122;
				}
				goto IL_0355;
			}
			break;
			IL_0355:
			Rod.Mode = FishingRod.MODE.SyncLineLength;
			animeManager.PlayLoop(CharaAnime.FishingCatching);
			bool finishedPull = false;
			pulling = false;
			float pullTimer = 0f;
			while (catState == CatState.Fighting)
			{
				pullTimer += Time.deltaTime;
				if (pullTimer > 1f)
				{
					startPull = UnityEngine.Random.Range(0, 100) < 50;
					pullTimer--;
				}
				if (startPull)
				{
					startPull = false;
					if (!pulling)
					{
						animeManager.Play(CharaAnime.FishingCatch2, () =>
						{
							finishedPull = true;
						});
						pulling = true;
					}
				}
				if (finishedPull)
				{
					animeManager.PlayLoop(CharaAnime.FishingCatching);
					finishedPull = false;
					pulling = false;
				}
				yield return null;
			}
			if (catState == CatState.FightWin_StartCatch)
			{
				Rod.Mode = FishingRod.MODE.SyncObjectAnimation;
				animeManager.Play(CharaAnime.FishingCatch);
				yield return null;
				while (catState == CatState.FightWin_StartCatch)
				{
					yield return null;
				}
				Rod.Mode = FishingRod.MODE.Fixed;
				float bend = Rod.GetBend();
				Rod.FixedBend = bend;
				float startBend = bend;
				while (catState == CatState.FightWin_WaitCatch)
				{
					if (bend > 0f)
					{
						bend = Mathf.Lerp(startBend, 0f, point.targetFish.GetJumpProgress());
						Rod.FixedBend = bend;
					}
					yield return null;
				}
				Rod.Mode = FishingRod.MODE.Fixed;
				Rod.FixedBend = 0f;
				PlayAnimeAsync(CharaAnime.FishingSuccess);
				yield return null;
				animeManager.PlayLoop(CharaAnime.FishingSuccessWait);
				while (catState == CatState.FightWin_WaitForCloseUI)
				{
					yield return null;
				}
				if (!superGlad)
				{
					PlayAnimeAsync(CharaAnime.Glad, 2);
					yield return null;
				}
				else
				{
					EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.RareFishGet);
					bool turn = UnityEngine.Random.Range(0, 2) == 0;
					character.SetLeftOrRight(turn);
					PlayAnimeAsync(CharaAnime.FastDrumNoTool, 1);
					yield return null;
					character.SetLeftOrRight(!turn);
					PlayAnimeAsync(CharaAnime.FastDrumNoTool, 1);
					yield return null;
					PlayAnimeAsync(CharaAnime.FastTurn, 3);
					yield return null;
					PlayAnimeAsync(CharaAnime.GladMute);
					yield return null;
				}
				if (onFinishGlad != null)
				{
					Action tmp2 = onFinishGlad;
					onFinishGlad = null;
					tmp2();
				}
			}
			else if (catState == CatState.FightLose)
			{
				PlayAnimeAsync(CharaAnime.FishingFailed);
				yield return null;
				PlayAnimeAsync(CharaAnime.Angry);
				yield return null;
				if (onFinishLoseAnimation != null)
				{
					onFinishLoseAnimation();
					yield return null;
				}
			}
		}
		Array.Reverse(paths);
		GotoRunningLiner(paths);
		yield return null;
		GotoRunningLiner(MapController.GetPositionByMapID(point.EntryGrid) + new Vector3(-2f, 0f, 0f));
		yield return null;
		point.QuitFishingFromCat();
	}

	private IEnumerator _CancelFishing()
	{
		Rod.Mode = FishingRod.MODE.Fixed;
		Rod.FixedBend = 0f;
		PlayAnimeAsync(CharaAnime.FishingCatch);
		yield return null;
		Action tmp = onFinishCancel;
		onFinishCancel = null;
		if (tmp != null)
		{
			tmp();
		}
	}

	public void ThrowBait(Action action)
	{
		catState = CatState.ThrowBait;
		onFinishThrowBait = action;
	}

	public void PullFishingRod()
	{
		startPull = true;
	}

	public bool IsPulling()
	{
		return pulling;
	}

	public void CancelFishing(Action onFinish)
	{
		catState = CatState.Cancel;
		onFinishCancel = onFinish;
	}

	public void StartFishing(Action throwFloat)
	{
		catState = CatState.Fishing;
		this.throwFloat = throwFloat;
	}

	public void StartFight()
	{
		catState = CatState.Fighting;
	}

	public void StartCatch()
	{
		catState = CatState.FightWin_StartCatch;
	}

	public void WaitCatch()
	{
		catState = CatState.FightWin_WaitCatch;
	}

	public void WaitUIClose()
	{
		catState = CatState.FightWin_WaitForCloseUI;
	}

	public void FightLose(Action onFinish)
	{
		onFinishLoseAnimation = onFinish;
		catState = CatState.FightLose;
	}

	public Vector3 GetCatchupPosition()
	{
		Vector3 vector = ((!Character.IsLeft(character.Direction)) ? new Vector3(0.65f, 1.3f, -1f) : new Vector3(-0.65f, 1.3f, -1f));
		return character.transform.position + vector;
	}

	private void _ThrowFloat()
	{
		Action action = throwFloat;
		if (action != null)
		{
			throwFloat = null;
			action();
		}
	}

	public void GladForWin(bool super, Action onFinishGlad)
	{
		superGlad = super;
		this.onFinishGlad = onFinishGlad;
		catState = CatState.FightWin_Glad;
	}

	public void EndFishing()
	{
		catState = CatState.Finish;
	}
}
