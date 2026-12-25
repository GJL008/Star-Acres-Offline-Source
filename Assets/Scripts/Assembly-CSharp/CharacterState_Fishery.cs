using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterState_Fishery : CharacterStateBase
{
	private FisheryBoat.CompleteRouteParam fishery;

	private FisheryBoat.CharaAnimeData currentAnimeData;

	private bool isAction;

	public CharacterState_Fishery(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Fishery, CharacterStateType.Work)
	{
	}

	public override IEnumerator Routine(object param, bool resumed)
	{
		fishery = (FisheryBoat.CompleteRouteParam)param;
		FisheryBoat boat = FisheryController.sInstance.GetUsingBoatObject().GetComponent<FisheryBoat>();
		int number = fishery.number;
		Vector3 pos = GetPosition();
		Vector3 basePosition = FisheryManager.sInstance.transform.parent.position + fishery.offset;
		Vector3 entryPosition = basePosition + fishery.entryPoint;
		List<Vector3> middlePosition = new List<Vector3>();
		foreach (Vector3 position in fishery.middlePoint)
		{
			middlePosition.Add(basePosition + position);
		}
		Vector3 lastPosition = basePosition + fishery.lastPoint;
		Vector3 boatBasePosition = FisheryController.sInstance.GetUsingBoatObject().transform.Find("Boat").transform.position + fishery.boatOffset;
		Vector3 boatLandingPosition = boatBasePosition + fishery.boatLandingPoint;
		List<FisheryBoat.PointData> boatMiddlePosition = new List<FisheryBoat.PointData>();
		foreach (FisheryBoat.PointData position2 in fishery.boatMiddlePoint)
		{
			boatMiddlePosition.Add(new FisheryBoat.PointData(boatBasePosition + position2.Point, position2.anime, position2.isStep));
		}
		List<FisheryBoat.PointData> boatReturnPosition = new List<FisheryBoat.PointData>();
		foreach (FisheryBoat.PointData position3 in fishery.boatReturnPoint)
		{
			boatReturnPosition.Add(new FisheryBoat.PointData(boatBasePosition + position3.Point, position3.anime, position3.isStep));
		}
		Vector3 boatActionPosition = boatBasePosition + fishery.boatActionPoint;
		List<FisheryBoat.CharaAnimeData> actionAnime = fishery.actionAnime;
		List<FisheryBoat.CharaAnimeData> resultAnimeList = fishery.resultAnime;
		float jumpMoveSpeed = fishery.jumpMoveSpeed;
		if (!resumed || fishery != null)
		{
		}
		if (!resumed)
		{
			SetPosition(MapController.GetCharaWalkPositionByMapID(FisheryManager.sInstance.m_EntryGrid + number));
			yield return null;
			GotoRunningLiner(entryPosition, true, false);
			yield return null;
			foreach (Vector3 position4 in middlePosition)
			{
				GotoRunningLiner(position4, true, false);
				yield return null;
			}
		}
		if (!resumed)
		{
			GotoRunningLiner(FisheryManager.sInstance.m_WaitPoint[number] + basePosition, true, false);
			int waitIndex = number;
			yield return null;
			animeManager.PlayLoop(CharaAnime.Wait);
			WaitForSecond(0.1f);
			yield return null;
			float outTimeCount = 0f;
			float TimeOut = 30f;
			while (number - boat.GetWaitCatCount() > 0)
			{
				outTimeCount += Time.deltaTime;
				if (outTimeCount >= TimeOut)
				{
					break;
				}
				if (waitIndex != number - boat.GetWaitCatCount())
				{
					waitIndex = number - boat.GetWaitCatCount();
					GotoRunningLiner(FisheryManager.sInstance.m_WaitPoint[waitIndex] + basePosition, true, false);
					yield return null;
					animeManager.PlayLoop(CharaAnime.Wait);
					WaitForSecond(0.1f);
					yield return null;
				}
				yield return null;
			}
			GotoRunningLiner(lastPosition, true, false);
			yield return null;
			boat.AddWaitCatCount();
			SetPosition(lastPosition);
		}
		if (!resumed)
		{
			animeManager.SetActiveShadow(false);
			SetLookDirection(boatLandingPosition);
			PlayJumpMotionAsync(boatLandingPosition, jumpMoveSpeed);
			yield return null;
			RunAsyncAndBlockedResume(_MoveRoute(boatMiddlePosition));
			yield return null;
			GotoRunningLiner(boatActionPosition, true, false);
			yield return null;
			boat.AddRidingCat();
			character.PlayLoopAnime(CharaAnime.Wait);
			yield return null;
		}
		if (!resumed)
		{
			while (FisheryManager.sInstance.m_FisheryState == FisheryManager.FisheryState.RIDING)
			{
				Vector3 _boatBasePosition = FisheryController.sInstance.GetUsingBoatObject().transform.Find("Boat").transform.position + fishery.boatOffset;
				boatActionPosition = _boatBasePosition + fishery.boatActionPoint;
				SetPosition(boatActionPosition);
				yield return null;
			}
			character.PlayLoopAnime(CharaAnime.Wait);
			yield return null;
		}
		if (!resumed)
		{
			character.StartCoroutine(_SetPositionByBoat());
			RunAsyncAndBlockedResume(_PlayActionMotion(currentAnimeData = actionAnime[Random.Range(0, actionAnime.Count)]));
			isAction = true;
			yield return null;
			while (FisheryManager.sInstance.m_FisheryState == FisheryManager.FisheryState.FISHING)
			{
				yield return null;
			}
		}
		if (isAction)
		{
			RunAsyncAndBlockedResume(_StopActionMotion(currentAnimeData));
			isAction = false;
			yield return null;
		}
		yield return null;
		if (FisheryManager.sInstance.m_FisheryState == FisheryManager.FisheryState.OUTFISHING)
		{
			boatActionPosition = FisheryController.sInstance.GetUsingBoatObject().transform.Find("Boat").transform.position + fishery.boatOffset + fishery.boatActionPoint;
			SetPosition(boatActionPosition);
			yield return null;
		}
		while (FisheryManager.sInstance.m_FisheryState == FisheryManager.FisheryState.OUTFISHING)
		{
			WaitForSecond(0.5f);
			yield return null;
		}
		if (resumed)
		{
			Vector3 _boatBasePosition2 = FisheryController.sInstance.GetUsingBoatObject().transform.Find("Boat").transform.position + fishery.boatOffset;
			boatActionPosition = _boatBasePosition2 + fishery.boatActionPoint;
			SetPosition(boatActionPosition);
		}
		character.StartCoroutine(_SetPositionByBoat());
		FisheryBoat.CharaAnimeData landingAnime = (currentAnimeData = actionAnime[Random.Range(0, actionAnime.Count)]);
		RunAsyncAndBlockedResume(_PlayActionMotion(landingAnime));
		isAction = true;
		float diffTime = 0f;
		float waitTime = Random.Range(landingAnime.minActionTime, landingAnime.maxActionTime);
		while (FisheryManager.sInstance.m_FisheryState == FisheryManager.FisheryState.LANDING || FisheryManager.sInstance.m_FisheryState == FisheryManager.FisheryState.FINISH)
		{
			diffTime += Time.deltaTime;
			if (diffTime >= waitTime)
			{
				FisheryBoat.CharaAnimeData _landingAnime = actionAnime[Random.Range(0, actionAnime.Count)];
				if (landingAnime.anime != _landingAnime.anime)
				{
					RunAsyncAndBlockedResume(_StopActionMotion(landingAnime));
					yield return null;
					landingAnime = (currentAnimeData = _landingAnime);
					waitTime = Random.Range(landingAnime.minActionTime, landingAnime.maxActionTime);
					RunAsyncAndBlockedResume(_PlayActionMotion(landingAnime));
				}
				diffTime = 0f;
				isAction = true;
			}
			yield return null;
		}
		if (isAction)
		{
			RunAsyncAndBlockedResume(_StopActionMotion(landingAnime));
			isAction = false;
			yield return null;
		}
		FisheryBoat.CharaAnimeData resultAnime = (currentAnimeData = resultAnimeList[Random.Range(0, resultAnimeList.Count)]);
		RunAsyncAndBlockedResume(_PlayActionMotion(resultAnime));
		diffTime = 0f;
		waitTime = Random.Range(resultAnime.minActionTime, resultAnime.maxActionTime);
		while (FisheryManager.sInstance.m_FisheryState == FisheryManager.FisheryState.RESULT)
		{
			diffTime += Time.deltaTime;
			if (diffTime >= waitTime)
			{
				FisheryBoat.CharaAnimeData _resultAnime = resultAnimeList[Random.Range(0, resultAnimeList.Count)];
				if (resultAnime.anime != _resultAnime.anime)
				{
					RunAsyncAndBlockedResume(_StopActionMotion(resultAnime));
					yield return null;
					resultAnime = (currentAnimeData = _resultAnime);
					waitTime = Random.Range(resultAnime.minActionTime, resultAnime.maxActionTime);
					RunAsyncAndBlockedResume(_PlayActionMotion(resultAnime));
				}
				diffTime = 0f;
				isAction = true;
			}
			yield return null;
		}
		float onBoatTime = 0f;
		float onBoatTimeOut = 30f;
		while (boat.m_NeedCat - 1 - (number + boat.GetWaitCatCount()) > 0)
		{
			onBoatTime += Time.deltaTime;
			if (onBoatTime >= onBoatTimeOut)
			{
				break;
			}
			yield return null;
		}
		if (isAction)
		{
			RunAsyncAndBlockedResume(_StopActionMotion(resultAnime));
			isAction = false;
			yield return null;
		}
		boatBasePosition = FisheryController.sInstance.GetUsingBoatObject().transform.Find("Boat").transform.position + fishery.boatOffset;
		boatActionPosition = boatBasePosition + fishery.boatActionPoint;
		SetPosition(boatActionPosition);
		character.PlayLoopAnime(CharaAnime.Wait);
		WaitForSecond(0.5f);
		yield return null;
		if (resumed)
		{
			boatBasePosition = FisheryController.sInstance.GetUsingBoatObject().transform.Find("Boat").transform.position + fishery.boatOffset;
			boatLandingPosition = boatBasePosition + fishery.boatLandingPoint;
			boatReturnPosition.Clear();
			foreach (FisheryBoat.PointData position5 in fishery.boatReturnPoint)
			{
				boatReturnPosition.Add(new FisheryBoat.PointData(boatBasePosition + position5.Point, position5.anime, position5.isStep));
			}
		}
		RunAsyncAndBlockedResume(_MoveRoute(boatReturnPosition));
		yield return null;
		boat.AddWaitCatCount();
		GotoRunningLiner(boatLandingPosition, true, false);
		yield return null;
		SetLookDirection(lastPosition);
		PlayJumpMotionAsync(lastPosition, jumpMoveSpeed);
		yield return null;
		animeManager.SetActiveShadow(true);
		SetPosition(lastPosition);
		boat.TakeRidingCat();
		yield return null;
		for (int i = middlePosition.Count - 1; i >= 0; i--)
		{
			GotoRunningLiner(middlePosition[i], true, false);
			yield return null;
		}
		GotoRunningLiner(entryPosition, true, false);
		yield return null;
		GotoRunning(FisheryManager.sInstance.m_EntryGrid);
		yield return null;
	}

	private IEnumerator _MoveRoute(List<FisheryBoat.PointData> routeData)
	{
		if (routeData == null || routeData.Count <= 0)
		{
			yield break;
		}
		FisheryBoat.PointData _position = null;
		foreach (FisheryBoat.PointData position in routeData)
		{
			FisheryBoat.AnimState anime = position.anime;
			if (anime != FisheryBoat.AnimState.WALK && anime == FisheryBoat.AnimState.JUMP)
			{
				SetLookDirection(position.Point);
				PlayJumpMotionAsync(position.Point);
			}
			else if (_position != null && _position.isStep && position.isStep)
			{
				GotoRunningLinerNoDirection(position.Point, true, false);
			}
			else
			{
				GotoRunningLiner(position.Point, true, false);
			}
			_position = position;
			yield return null;
		}
	}

	private IEnumerator _PlayActionMotion(FisheryBoat.CharaAnimeData data)
	{
		if (data.isLookBack)
		{
			character.SetBack();
		}
		else
		{
			character.SetFront();
		}
		if (data.isLookLeft)
		{
			character.SetLeft();
		}
		else
		{
			character.SetRight();
		}
		float waitTime = Random.Range(data.minActionTime, data.maxActionTime);
		switch (data.anime)
		{
		case FisheryBoat.ActionType.WAIT:
			animeManager.PlayLoop(CharaAnime.Wait);
			yield return null;
			break;
		case FisheryBoat.ActionType.SIT:
			HideShadow();
			PlayAnimeAndWaitTime(CharaAnime.Sitdown2);
			yield return null;
			animeManager.PlayLoop(CharaAnime.Sit2);
			yield return null;
			break;
		case FisheryBoat.ActionType.SLEEP:
			RestoreShadow();
			PlayAnimeAsync(CharaAnime.SleepBegin);
			yield return null;
			animeManager.PlayLoop(CharaAnime.Sleeping);
			yield return null;
			break;
		case FisheryBoat.ActionType.GLAD:
			animeManager.PlayLoop(CharaAnime.GladMute2);
			yield return null;
			break;
		case FisheryBoat.ActionType.SITSHAKE:
			HideShadow();
			PlayAnimeAndWaitTime(CharaAnime.Sitdown2);
			yield return null;
			animeManager.PlayLoop(CharaAnime.SitShake);
			yield return null;
			break;
		case FisheryBoat.ActionType.DRUMNOTOOL:
			animeManager.PlayLoop(CharaAnime.DrumNoTool);
			yield return null;
			break;
		case FisheryBoat.ActionType.SITSIDESHAKE:
			HideShadow();
			PlayAnimeAndWaitTime(CharaAnime.Sitdown2);
			yield return null;
			animeManager.PlayLoop(CharaAnime.SitSide_ShakeHand);
			yield return null;
			break;
		case FisheryBoat.ActionType.SING:
			animeManager.PlayLoop(CharaAnime.Sing);
			yield return null;
			break;
		}
	}

	private IEnumerator _StopActionMotion(FisheryBoat.CharaAnimeData data)
	{
		isAction = false;
		switch (data.anime)
		{
		case FisheryBoat.ActionType.SIT:
		case FisheryBoat.ActionType.SITSHAKE:
		case FisheryBoat.ActionType.SITSIDESHAKE:
			PlayAnimeAndWaitTime(CharaAnime.Situp2);
			yield return null;
			RestoreShadow();
			break;
		case FisheryBoat.ActionType.SLEEP:
			PlayAnimeAsync(CharaAnime.SleepEnd);
			yield return null;
			break;
		}
	}

	private IEnumerator _SetPositionByBoat()
	{
		while (FisheryManager.sInstance.m_FisheryState == FisheryManager.FisheryState.LANDING || FisheryManager.sInstance.m_FisheryState == FisheryManager.FisheryState.FINISH || FisheryManager.sInstance.m_FisheryState == FisheryManager.FisheryState.FISHING || FisheryManager.sInstance.m_FisheryState == FisheryManager.FisheryState.RESULT)
		{
			Vector3 animOffset = Vector3.zero;
			if (currentAnimeData != null)
			{
				animOffset = currentAnimeData.offset;
			}
			Vector3 _boatBasePosition = FisheryController.sInstance.GetUsingBoatObject().transform.Find("Boat").transform.position + fishery.boatOffset;
			Vector3 boatActionPosition = _boatBasePosition + fishery.boatActionPoint + animOffset;
			SetPosition(boatActionPosition);
			yield return null;
		}
	}
}
