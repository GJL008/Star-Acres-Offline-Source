using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterState_BoatRepair : CharacterStateBase
{
	private FisheryManager fishery;

	public CharacterState_BoatRepair(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.BoatRepair, CharacterStateType.Work)
	{
	}

	public override IEnumerator Routine(object param, bool resumed)
	{
		fishery = (FisheryManager)param;
		FisheryBoat.RepairRouteParam boatParam = FisheryController.sInstance.GetUsingBoatObject().GetComponent<FisheryBoat>().RepairRoute;
		Vector3 pos = GetPosition();
		Vector3 basePosition = fishery.transform.parent.position + fishery.m_BoatRouteParam.offset;
		Vector3 entryPosition = basePosition + fishery.m_BoatRouteParam.entryPoint;
		List<Vector3> middlePosition = new List<Vector3>();
		foreach (Vector3 position in fishery.m_BoatRouteParam.middlePoint)
		{
			middlePosition.Add(basePosition + position);
		}
		Vector3 lastPosition = basePosition + fishery.m_BoatRouteParam.lastPoint;
		Vector3 boatBasePosition = FisheryController.sInstance.GetUsingBoatObject().transform.Find("Boat").transform.position + boatParam.boatOffset;
		Vector3 boatLandingPosition = boatBasePosition + boatParam.landingPoint;
		List<FisheryBoat.RepairPointData> boatActionPosition = new List<FisheryBoat.RepairPointData>();
		foreach (FisheryBoat.RepairPointData position2 in boatParam.actionPoint)
		{
			boatActionPosition.Add(new FisheryBoat.RepairPointData(boatBasePosition + position2.Point, position2.type, position2.isStep));
		}
		float jumpMoveSpeed = boatParam.jumpMoveSpeed;
		if (!resumed)
		{
			SetPosition(MapController.GetPositionByMapID(FisheryManager.sInstance.m_EntryGrid));
			yield return null;
			GotoRunningLiner(entryPosition, true, false);
			yield return null;
			foreach (Vector3 position3 in middlePosition)
			{
				GotoRunningLiner(position3, true, false);
				yield return null;
			}
			GotoRunningLiner(lastPosition, true, false);
			yield return null;
			SetNormalizePosition(lastPosition);
		}
		animeManager.SetActiveShadow(false);
		SetLookDirection(boatLandingPosition);
		PlayJumpMotionAsync(boatLandingPosition, jumpMoveSpeed);
		yield return null;
		SetNormalizePosition(boatLandingPosition);
		int currentIndex = -1;
		int nextIndex = 0;
		float diffTime = 0f;
		float actionTime = 0f;
		float diffCareTime = 0f;
		float careActionTime = 0f;
		while (FisheryManager.IsUsingBoatRepairing())
		{
			if (diffTime >= actionTime)
			{
				int actionIndex = Random.Range(0, boatActionPosition.Count);
				if (boatActionPosition[actionIndex].type == FisheryBoat.RepairActionType.Route)
				{
					if (actionIndex >= currentIndex)
					{
						for (int i = actionIndex; i < boatActionPosition.Count; i++)
						{
							if (boatActionPosition[i].type != FisheryBoat.RepairActionType.Route)
							{
								actionIndex = i;
								break;
							}
						}
					}
					else
					{
						for (int i2 = actionIndex; i2 >= 0; i2--)
						{
							if (boatActionPosition[i2].type != FisheryBoat.RepairActionType.Route)
							{
								actionIndex = i2;
								break;
							}
						}
					}
				}
				nextIndex = actionIndex;
				actionTime = Random.Range(10f, 30f);
				diffTime = 0f;
				yield return null;
			}
			else if (currentIndex == nextIndex)
			{
				if (animeManager.CurrentAnime != CharaAnime.Hammer && animeManager.CurrentAnime != CharaAnime.FarmCare)
				{
					character.SetLeftOrRight();
					animeManager.PlayLoop(CharaAnime.Hammer);
				}
				Vector3 _boatBasePosition = FisheryController.sInstance.GetUsingBoatObject().transform.Find("Boat").transform.position + boatParam.boatOffset;
				boatActionPosition[currentIndex].Point = _boatBasePosition + boatParam.actionPoint[currentIndex].Point;
				SetPosition(boatActionPosition[currentIndex].Point);
				diffTime += Time.deltaTime;
			}
			else
			{
				if (currentIndex > nextIndex)
				{
					if (currentIndex < boatActionPosition.Count && currentIndex - 1 >= 0 && boatActionPosition[currentIndex].type == FisheryBoat.RepairActionType.Route && boatActionPosition[currentIndex - 1].type == FisheryBoat.RepairActionType.Route && boatActionPosition[currentIndex - 1].isStep)
					{
						CharacterState_BoatRepair characterState_BoatRepair = this;
						int index;
						currentIndex = (index = currentIndex - 1);
						characterState_BoatRepair.GotoRunningLinerNoDirection(boatActionPosition[index].Point, true, false);
					}
					else
					{
						CharacterState_BoatRepair characterState_BoatRepair2 = this;
						int index;
						currentIndex = (index = currentIndex - 1);
						characterState_BoatRepair2.GotoRunningLiner(boatActionPosition[index].Point, true, false);
					}
				}
				else if (currentIndex >= 0 && currentIndex + 1 < boatActionPosition.Count && boatActionPosition[currentIndex].type == FisheryBoat.RepairActionType.Route && boatActionPosition[currentIndex + 1].type == FisheryBoat.RepairActionType.Route && boatActionPosition[currentIndex + 1].isStep)
				{
					CharacterState_BoatRepair characterState_BoatRepair3 = this;
					int index;
					currentIndex = (index = currentIndex + 1);
					characterState_BoatRepair3.GotoRunningLinerNoDirection(boatActionPosition[index].Point, true, false);
				}
				else
				{
					CharacterState_BoatRepair characterState_BoatRepair4 = this;
					int index;
					currentIndex = (index = currentIndex + 1);
					characterState_BoatRepair4.GotoRunningLiner(boatActionPosition[index].Point, true, false);
				}
				yield return null;
			}
			if (diffCareTime >= careActionTime && animeManager.CurrentAnime == CharaAnime.Hammer)
			{
				if (currentIndex == nextIndex && actionTime - diffTime >= 1f)
				{
					diffCareTime = 0f;
					careActionTime = Random.Range(5f, 10f);
					animeManager.PlayLoop(CharaAnime.FarmCare);
					yield return null;
				}
			}
			else
			{
				if (currentIndex == nextIndex && animeManager.CurrentAnime != CharaAnime.Hammer && diffCareTime >= 1f)
				{
					animeManager.PlayLoop(CharaAnime.Hammer);
				}
				if (diffCareTime < careActionTime)
				{
					diffCareTime += Time.deltaTime;
				}
			}
			yield return null;
		}
		character.SetRight();
		character.SetFront();
		animeManager.PlayLoop(CharaAnime.Wait);
		WaitForSecond(0.1f);
		yield return null;
		animeManager.PlayLoop(CharaAnime.GladMute2);
		WaitForSecond(1f);
		yield return null;
		for (int i3 = currentIndex; i3 >= 0; i3--)
		{
			GotoRunningLiner(boatActionPosition[i3].Point);
			yield return null;
		}
		GotoRunningLiner(boatLandingPosition, true, false);
		yield return null;
		SetLookDirection(lastPosition);
		PlayJumpMotionAsync(lastPosition, jumpMoveSpeed);
		yield return null;
		animeManager.SetActiveShadow(true);
		GotoRunningLiner(lastPosition);
		yield return null;
		for (int i4 = middlePosition.Count - 1; i4 >= 0; i4--)
		{
			GotoRunningLiner(middlePosition[i4]);
			yield return null;
		}
		GotoRunningLiner(entryPosition);
		yield return null;
		GotoRunning(FisheryManager.sInstance.m_EntryGrid);
		yield return null;
		FisheryManager.sInstance.IsWorkingCat = false;
	}
}
