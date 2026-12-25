using System.Collections;
using UnityEngine;

public class CharacterState_WatchFishing : CharacterStateBase
{
	public new class Param
	{
		public Vector3 position;

		public Vector3 route;

		public FishingPoint fishingPoint;

		public Character.DIRECTION direction;
	}

	private Character.DIRECTION defaultDirection;

	private FishingPoint fishingPoint;

	private bool arrival;

	private float sleepTimeCount;

	private bool kickGlad;

	private bool superGlad;

	private bool kickedGlad;

	private bool endGlad;

	private bool abort;

	public CharacterState_WatchFishing(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.WatchFishing, CharacterStateType.Free)
	{
		RegisterInterruptImmediateAction(_IsAbort, base.QuitCurrentState);
		RegisterInterrupt(_IsGlad, _Glad);
	}

	public override IEnumerator Routine(object param_, bool resumed)
	{
		Param param = (Param)param_;
		fishingPoint = param.fishingPoint;
		defaultDirection = param.direction;
		fishingPoint.RegisterWatcher(this);
		int mapid = MapController.GetNearMapId(param.position);
		GotoRunning(mapid);
		yield return null;
		if (!RequestingAbort())
		{
			arrival = true;
			GotoRunningLiner(param.route);
			yield return null;
			GotoRunningLiner(param.position);
			yield return null;
			character.Direction = defaultDirection;
			animeManager.PlayLoop(CharaAnime.Wait);
			sleepTimeCount = 0f;
			while (!abort && !RequestingAbort())
			{
				sleepTimeCount += Time.deltaTime;
				bool kickSleep = false;
				if (sleepTimeCount > 1f)
				{
					if (fishingPoint != null)
					{
						kickSleep = Random.Range(0, (!fishingPoint.IsFighting()) ? 10 : 100) < 2;
					}
					sleepTimeCount = 0f;
				}
				if (animeManager.CurrentAnime == CharaAnime.Wait && kickSleep)
				{
					PlayAnimeAsync(CharaAnime.SleepBegin);
					yield return null;
					if (!kickedGlad)
					{
						animeManager.PlayLoop(CharaAnime.Sleeping);
						float sleepTime = Random.Range(3f, 8f);
						while (sleepTime > 0f && !kickedGlad)
						{
							sleepTime -= Time.deltaTime;
							yield return null;
						}
					}
					if (!kickedGlad)
					{
						PlayAnimeAsync(CharaAnime.SleepEnd);
						yield return null;
					}
					kickedGlad = false;
					animeManager.PlayLoop(CharaAnime.Wait);
				}
				else if (fishingPoint != null)
				{
					SetLookDirection(fishingPoint.GetWatchPoint());
				}
				yield return null;
			}
			if (RequestingAbort())
			{
				GotoRunningLiner(param.route);
			}
			else
			{
				GotoWalkLiner(param.route);
			}
			yield return null;
		}
		Vector3 p = CharacterStateBase.GetPositionByMapId(mapid);
		if (RequestingAbort())
		{
			GotoRunningLiner(p);
		}
		else
		{
			GotoWalkLiner(p);
		}
		yield return null;
	}

	private bool _IsGlad()
	{
		return kickGlad;
	}

	private IEnumerator _Glad()
	{
		bool super = superGlad;
		kickGlad = false;
		superGlad = false;
		endGlad = false;
		if (!super)
		{
			animeManager.PlayLoop(CharaAnime.GladMute);
			while (!endGlad)
			{
				yield return null;
			}
		}
		else
		{
			character.SetFront();
			while (!endGlad)
			{
				bool turn = Random.Range(0, 2) == 0;
				character.SetLeftOrRight(turn);
				PlayAnimeAsync(CharaAnime.DrumNoTool, 3);
				yield return null;
				if (endGlad)
				{
					break;
				}
				character.SetLeftOrRight(!turn);
				PlayAnimeAsync(CharaAnime.DrumNoTool, 3);
				yield return null;
				if (endGlad)
				{
					break;
				}
				PlayAnimeAsync(CharaAnime.Turn);
				yield return null;
				if (endGlad)
				{
					break;
				}
				PlayAnimeAsync(CharaAnime.GladMute);
				yield return null;
			}
		}
		animeManager.PlayLoop(CharaAnime.Wait);
		character.Direction = defaultDirection;
		kickedGlad = true;
	}

	public void EndGlad()
	{
		endGlad = true;
	}

	public void StartGlad(bool super)
	{
		kickGlad = true;
		superGlad = super;
	}

	public override void OnFinished()
	{
		if (fishingPoint != null)
		{
			fishingPoint.UnregisterWatcher(this);
		}
	}

	public void Abort()
	{
		abort = true;
	}

	private bool _IsAbort()
	{
		return abort && !arrival;
	}
}
