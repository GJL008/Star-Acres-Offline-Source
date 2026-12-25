using System.Collections;
using UnityEngine;

public class CharacterState_Build : CharacterStateBase
{
	private const float MOVE_TIME = 1f;

	private Vector3 m_2x2UpPosition = new Vector3(-0.2f, 4.7f, -0.1f);

	private Vector3 m_2x2DownPosition = new Vector3(-0.2f, 1.9f, -0.1f);

	private Vector3 m_3x3UpPosition = new Vector3(-0.3f, 5.7f, -0.05f);

	private Vector3 m_3x3DownPosition = new Vector3(-0.3f, 2.9f, -0.05f);

	private bool m_IsBuilding;

	private GameObject m_GameObject;

	private AmuseBuildingManager m_Amuse;

	private ProcessingFacilityManager m_Facility;

	private ObjectManager m_ObjManager;

	private Transform facilityTransform;

	public CharacterState_Build(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Build, CharacterStateType.Work)
	{
	}

	private Vector3 _GetFacilityPosition()
	{
		return facilityTransform.localPosition;
	}

	private Vector3 _GetWorkPosition()
	{
		if (m_Facility != null)
		{
			return facilityTransform.localPosition + m_2x2UpPosition;
		}
		if (m_Amuse != null)
		{
			return facilityTransform.localPosition + m_3x3UpPosition;
		}
		Debug.LogError("Invalid facility or amusement.");
		return Vector3.zero;
	}

	private void _SetWorkingDirection()
	{
		character.Direction = Character.IfLRTurn(Character.DIRECTION.Left, _IsTurned());
	}

	private bool _IsTurned()
	{
		return m_ObjManager.TurnFlag;
	}

	public override IEnumerator Routine(object param, bool resumed)
	{
		m_GameObject = (GameObject)param;
		facilityTransform = m_GameObject.transform;
		m_ObjManager = m_GameObject.GetComponent<ObjectManager>();
		m_Facility = m_GameObject.GetComponent<ProcessingFacilityManager>();
		m_Amuse = m_GameObject.GetComponent<AmuseBuildingManager>();
		int entryGrid = m_ObjManager.m_MapId;
		RegisterMoveTarget(m_ObjManager);
		if (resumed)
		{
			SetPosition(MapController.GetPositionByMapID(entryGrid));
		}
		else
		{
			int size = m_ObjManager.EdgeLength();
			GotoRunning(m_ObjManager, new Vector2Int[2]
			{
				new Vector2Int(-size + 1, size - 1),
				new Vector2Int(-size + 2, size)
			});
			yield return null;
		}
		UnregisterMoveTarget();
		if (m_Facility != null)
		{
			while (m_Facility.IsBuilding)
			{
				RunAsyncAndBlockedResume(_GotoWorkPoint(resumed, m_2x2UpPosition, m_2x2DownPosition));
				yield return null;
				RunAsyncAndBlockedResume(_PlayFacilityWorkAnimation(m_Facility));
				yield return null;
				RunAsyncAndBlockedResume(_BackToEntry());
				yield return null;
				resumed = false;
			}
		}
		else if (m_Amuse != null)
		{
			while (m_Amuse.IsBuilding)
			{
				RunAsyncAndBlockedResume(_GotoWorkPoint(resumed, m_3x3UpPosition, m_3x3DownPosition));
				yield return null;
				RunAsyncAndBlockedResume(_PlayAmuseWorkAnimation(m_Amuse));
				yield return null;
				RunAsyncAndBlockedResume(_BackToEntry());
				yield return null;
				resumed = false;
			}
		}
		yield return null;
	}

	private IEnumerator _GotoWorkPoint(bool resumed, Vector3 upPosition, Vector3 downPosition)
	{
		if (resumed)
		{
			SetPosition(m_GameObject.transform.localPosition + upPosition);
			yield break;
		}
		character.SetFront();
		PlayLoop(CharaAnime.Wait);
		yield return null;
		float now = 0f;
		Vector3 fromPos = m_GameObject.transform.localPosition + downPosition;
		Vector3 toPos = m_GameObject.transform.localPosition + upPosition;
		while (now < 1f)
		{
			now += Time.deltaTime;
			SetPosition(Vector3.Lerp(fromPos, toPos, Mathf.Clamp01(now)));
			yield return null;
		}
		SetPosition(m_GameObject.transform.localPosition + upPosition);
	}

	private IEnumerator _PlayFacilityWorkAnimation(ProcessingFacilityManager facility)
	{
		bool isTurned = _IsTurned();
		_SetWorkingDirection();
		animeManager.PlayLoop(CharaAnime.Hammer);
		yield return null;
		exSprite hammeSprite = character.transform.Find("hamme").GetComponent<exSprite>();
		while (facility.IsBuilding)
		{
			if (isTurned != _IsTurned())
			{
				_SetWorkingDirection();
				isTurned = _IsTurned();
			}
			SetPosition(_GetWorkPosition());
			if (hammeSprite.textureName == "hamme02")
			{
				facility.m_BuildingCoverAnimationManager.AnimateChildren(facility.m_BuildingCoverAnimationManager.transform);
			}
			yield return null;
		}
	}

	private IEnumerator _PlayAmuseWorkAnimation(AmuseBuildingManager amuse)
	{
		bool isTurned = _IsTurned();
		_SetWorkingDirection();
		animeManager.PlayLoop(CharaAnime.Hammer);
		yield return null;
		exSprite hammeSprite = character.transform.Find("hamme").GetComponent<exSprite>();
		while (amuse.IsBuilding)
		{
			if (isTurned != _IsTurned())
			{
				_SetWorkingDirection();
				isTurned = _IsTurned();
			}
			SetPosition(_GetWorkPosition());
			if (hammeSprite.textureName == "hamme02")
			{
				amuse.m_BuildingCoverAnimationManager.AnimateChildren(amuse.m_BuildingCoverAnimationManager.transform);
			}
			yield return null;
		}
	}

	private IEnumerator _BackToEntry()
	{
		SetPosition(CharacterStateBase.GetPositionByMapId(m_ObjManager.m_MapId));
		PlayAnimeAsync(CharaAnime.Glad, 3);
		yield return null;
	}
}
