using System.Collections;
using System.Linq;
using UnityEngine;

public class CharacterState_Facility : CharacterStateBase
{
	private ProcessingFacilityManager facility;

	private Transform facilityTransform;

	private ObjectManager objManager;

	private Vector3 facilityOffset = Vector3.zero;

	public CharacterState_Facility(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Facility, CharacterStateType.Work)
	{
	}

	private bool _HasExtendPath()
	{
		return facility.ExtendGoPath != null && facility.ExtendGoPath.Length > 0;
	}

	private Vector3[] _GenerateExtendPath(bool reverse, out int nearGrid)
	{
		Vector3[] extendGoPath = facility.ExtendGoPath;
		Vector3 position = facility.transform.position;
		nearGrid = MapController.GetNearMapId(position + extendGoPath[0]);
		Vector3[] array;
		if (!reverse)
		{
			array = new Vector3[facility.ExtendGoPath.Length];
			for (int i = 0; i < extendGoPath.Length - 1; i++)
			{
				array[i] = position + extendGoPath[i + 1];
			}
			array[extendGoPath.Length - 1] = facility.GoCatTarget + facility.transform.position - GameObject.Find("Game").transform.position;
		}
		else
		{
			array = new Vector3[facility.ExtendGoPath.Length];
			for (int j = 0; j < extendGoPath.Length; j++)
			{
				array[extendGoPath.Length - j - 1] = position + extendGoPath[j];
			}
		}
		return array;
	}

	private Vector3 _GetFacilityPosition()
	{
		return facilityTransform.localPosition + facilityOffset;
	}

	private Vector3 _GetWorkPosition()
	{
		Vector3 localPosition = facilityTransform.localPosition;
		return localPosition + Vector3.Scale(facilityTransform.localScale, facility.m_WorkPoint.localPosition) + facilityOffset;
	}

	private bool _IsTurned()
	{
		return objManager.TurnFlag;
	}

	public override IEnumerator Routine(object param, bool resumed)
	{
		GameObject obj = (GameObject)param;
		facility = obj.GetComponent<ProcessingFacilityManager>();
		facilityTransform = facility.transform;
		objManager = obj.GetComponent<ObjectManager>();
		if (obj.name == "FISHBAITFACTORY" || obj.name == "SCOOPFACTORY")
		{
			facilityOffset = obj.transform.parent.parent.localPosition;
		}
		RegisterMoveTarget(objManager);
		int entryGrid = 0;
		Vector3[] extendPath = null;
		if (!_HasExtendPath())
		{
			entryGrid = objManager.m_MapId;
		}
		else
		{
			extendPath = _GenerateExtendPath(false, out entryGrid);
		}
		if (!resumed)
		{
			if (!_HasExtendPath())
			{
				GotoRunning(objManager, facility.GoCatTarget);
				yield return null;
			}
			else
			{
				GotoRunning(entryGrid);
				yield return null;
			}
		}
		else
		{
			SetPosition(MapController.GetPositionByMapID(entryGrid));
		}
		UnregisterMoveTarget();
		while (facility.IsBaking)
		{
			if (!resumed && _HasExtendPath())
			{
				GotoRunningLiner(extendPath);
				yield return null;
			}
			if (!facility.IsBaking)
			{
				ChangeState(CharacterState.Walk);
				yield return null;
				break;
			}
			if (facility.IsOpeningDoor)
			{
				facility.OpenDoor();
			}
			RunAsyncAndBlockedResume(_GotoWorkPoint(resumed));
			yield return null;
			if (facility.IsOpeningDoor)
			{
				facility.CloseDoor();
			}
			RunAsyncAndBlockedResume(_PlayWorkAnimation());
			yield return null;
			if (facility.IsOpeningDoor)
			{
				facility.OpenDoor();
			}
			RunAsyncAndBlockedResume(_BackToEntry());
			yield return null;
			if (facility.IsOpeningDoor)
			{
				facility.CloseDoor();
			}
			resumed = false;
		}
	}

	private IEnumerator _GotoWorkPoint(bool resumed)
	{
		Vector3 begin;
		Vector3 end;
		if (!facility.m_jump)
		{
			begin = facility.m_RunStartPoint.localPosition;
			end = facility.m_RunFinishPoint.localPosition;
		}
		else
		{
			begin = facility.m_RunStartPoint.localPosition;
			end = facility.m_RunFinishPoint.localPosition + facility.m_NewWorkPoint;
		}
		Vector3 basePosition = _GetFacilityPosition();
		SetPosition(basePosition + begin);
		if (!resumed)
		{
			if (!facility.m_jump)
			{
				float time = ((Vector2)(end - begin)).magnitude / character.RunningSpeed;
				SetLookDirection(basePosition + end);
				animeManager.UpdateImage();
				PlayAnimeAndMoveAsync(CharaAnime.Run, _GetFacilityPosition, end, time);
				yield return null;
			}
			else
			{
				character.Direction = _GetJumpDirection();
				PlayJumpMotionToDynamicObjectAsync(_GetFacilityPosition, end, facility.m_jumpSpeed, 1f);
				yield return null;
			}
		}
		else
		{
			SetPosition(basePosition + end);
			yield return null;
		}
	}

	private void _SetWorkingDirection()
	{
		character.Direction = Character.IfLRTurn(facility.m_workingDirection, _IsTurned());
	}

	private IEnumerator _PlayWorkAnimation()
	{
		facility.StartWorking();
		CharaAnime[] workAnimes = facility.m_workAnimes;
		bool turned = _IsTurned();
		_SetWorkingDirection();
		if (workAnimes.Length > 1)
		{
			PlayAnimeAndMoveAsync(workAnimes[0], _GetWorkPosition, Vector3.zero, -1f);
			yield return null;
			animeManager.PlayLoop(workAnimes[1]);
		}
		else
		{
			animeManager.PlayLoop(workAnimes[0]);
		}
		while (facility.IsBaking)
		{
			if (turned != _IsTurned())
			{
				_SetWorkingDirection();
				turned = _IsTurned();
				if (facility.name == "SUSHISHOP")
				{
					_PlayFirstAnime();
				}
			}
			SetPosition(_GetWorkPosition());
			yield return null;
		}
		facility.FinishWorkingCat();
	}

	private void _PlayFirstAnime()
	{
		CharaAnime charaAnime = facility.m_workAnimes.ElementAtOrDefault(0);
		if (charaAnime != CharaAnime.None)
		{
			animeManager.PlayLoop(charaAnime, true);
		}
	}

	private Character.DIRECTION _GetJumpDirection()
	{
		return Character.IfLRTurn(facility.m_jumpDirection, _IsTurned());
	}

	private IEnumerator _BackToEntry()
	{
		Vector3 begin;
		Vector3 end;
		if (!facility.m_jump)
		{
			begin = facility.m_RunFinishPoint.localPosition;
			end = facility.m_RunStartPoint.localPosition;
		}
		else
		{
			begin = facility.m_RunFinishPoint.localPosition + facility.m_NewWorkPoint;
			end = facility.m_RunStartPoint.localPosition;
		}
		float time = ((Vector2)(end - begin)).magnitude / character.WalkSpeed;
		SetPosition(_GetFacilityPosition() + begin);
		SetLookDirection(_GetFacilityPosition() + end);
		animeManager.UpdateImage();
		if (!facility.m_jump)
		{
			PlayLoopAnimeAndMoveAsync(CharaAnime.Walk, _GetFacilityPosition() + end, time);
			yield return null;
		}
		else
		{
			character.Direction = Character.Turn(_GetJumpDirection());
			PlayJumpMotionToDynamicObjectAsync(_GetFacilityPosition, end, facility.m_jumpSpeed, 1f);
			yield return null;
		}
		if (!_HasExtendPath())
		{
			SetPosition(CharacterStateBase.NormalizePosition(_GetFacilityPosition() + facility.GoCatTarget));
			yield break;
		}
		int grid;
		Vector3[] path = _GenerateExtendPath(true, out grid);
		GotoWalkLiner(path);
		yield return null;
		SetNormalizePosition();
	}

	public void EndWorking()
	{
		character.Restart();
	}
}
