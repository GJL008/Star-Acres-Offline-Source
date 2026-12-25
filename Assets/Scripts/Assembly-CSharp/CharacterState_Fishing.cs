using System;
using System.Collections;
using UnityEngine;

public class CharacterState_Fishing : CharacterStateBase
{
	private enum CatState
	{
		OnTheWay = 0,
		Waiting = 1,
		StartFishing = 2
	}

	public FishingRod Rod;

	private bool finish;

	private bool catchFish;

	private bool pull;

	private bool finishPull;

	private bool fight;

	private bool catchFishStart;

	private float catchFishTime;

	private bool catchFishComplete;

	private bool closeResultUI;

	private CatState catState;

	public CharacterState_Fishing(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.TreeDestroy, CharacterStateType.Work)
	{
	}

	public override IEnumerator Routine(object param, bool resumed)
	{
		catState = CatState.OnTheWay;
		Pier.Position point = (Pier.Position)param;
		GotoRunning(point.EntryGrid);
		yield return null;
		GotoRunningLiner(point.Routes);
		yield return null;
		catState = CatState.Waiting;
		character.SetFront();
		animeManager.PlayLoop(CharaAnime.Wait);
		point.Pier.NotifyArrival(point, character);
		GameCamera.StartTrackingWithDetail(point.Pier.Circle.transform, new Vector2(4f, 1f), 10f, 6.5f);
		while (catState == CatState.Waiting)
		{
			yield return null;
		}
		point.Pier.NotifyPreStartFishingFromCat(character, point);
		PlayAnimeAsync(CharaAnime.FishingStart);
		yield return null;
		Rod.Mode = FishingRod.MODE.Fixed;
		Rod.FixedBend = 0f;
		point.Pier.NotifyStartFishingFromCat(character, point);
		animeManager.PlayLoop(CharaAnime.Fishing);
		while (!finish && !fight)
		{
			yield return null;
		}
		if (fight)
		{
			Rod.Mode = FishingRod.MODE.SyncLineLength;
			animeManager.PlayLoop(CharaAnime.FishingCatching);
			while (fight && !finish)
			{
				if (pull)
				{
					animeManager.Play(CharaAnime.FishingCatch, () =>
					{
						finishPull = true;
					});
					pull = false;
				}
				if (finishPull)
				{
					animeManager.PlayLoop(CharaAnime.FishingCatching);
					finishPull = false;
				}
				yield return null;
			}
			Rod.Mode = FishingRod.MODE.SyncTransform;
		}
		if (catchFish)
		{
			Rod.Mode = FishingRod.MODE.SyncObjectAnimation;
			PlayAnimeAsync(CharaAnime.FishingCatch);
			yield return null;
			animeManager.SetFrame(CharaAnime.FishingCatch, animeManager.GetFrameCount(CharaAnime.FishingCatch) - 1);
			while (!catchFishStart)
			{
				yield return null;
			}
			Rod.Mode = FishingRod.MODE.Fixed;
			float bend = Rod.GetBend();
			Rod.FixedBend = bend;
			float d = bend / catchFishTime;
			while (!catchFishComplete)
			{
				if (bend > 0f)
				{
					bend = Mathf.Max(0f, bend - Time.deltaTime * d);
					Rod.FixedBend = bend;
				}
				yield return null;
			}
			Rod.Mode = FishingRod.MODE.Fixed;
			Rod.FixedBend = 0f;
			PlayAnimeAsync(CharaAnime.FishingSuccess);
			yield return null;
			animeManager.PlayLoop(CharaAnime.FishingSuccessWait);
			while (!closeResultUI)
			{
				yield return null;
			}
		}
		else
		{
			PlayAnimeAsync(CharaAnime.FishingFailed);
			yield return null;
		}
		point.Pier.NotifyEndFishingFromCat(character, point);
		if (catchFish)
		{
			PlayAnimeAsync(CharaAnime.Glad, 2);
			yield return null;
		}
		Array.Reverse(point.Routes);
		GotoRunningLiner(point.Routes);
		yield return null;
		GotoRunningLiner(MapController.GetPositionByMapID(point.EntryGrid) + new Vector3(-2f, 0f, 0f));
		yield return null;
		point.Pier.ReleasePoint(point);
	}

	public void StartFishing()
	{
		catState = CatState.StartFishing;
	}

	public bool IsFishing()
	{
		return catState == CatState.StartFishing;
	}

	public bool IsWaiting()
	{
		return catState == CatState.Waiting;
	}

	public void NotifyCloseResultUI()
	{
		closeResultUI = true;
	}

	public void StartCatchFish(float time)
	{
		catchFishStart = true;
		catchFishTime = time;
	}

	public void CatchFishComplete()
	{
		catchFishComplete = true;
	}

	public void StartFight()
	{
		fight = true;
	}

	public void Pull()
	{
		finishPull = false;
		pull = true;
	}

	public float GetPullTime()
	{
		return animeManager.GetAnimeLength(CharaAnime.FishingCatch);
	}

	public void CatchFish()
	{
		catchFish = true;
		finish = true;
	}

	public void EscapeFish()
	{
		finish = true;
	}

	public Vector3 GetCatchupPosition()
	{
		Vector3 vector = ((!Character.IsLeft(character.Direction)) ? new Vector3(0.65f, 1.3f, -1f) : new Vector3(-0.65f, 1.3f, -1f));
		return character.transform.position + vector;
	}
}
