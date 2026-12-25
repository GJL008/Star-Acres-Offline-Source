using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterState_Decoparts_Ryotei : CharacterState_DecopartsBase
{
	private Ryotei.RoutineParam m_RoutineParam;

	private Ryotei m_Ryotei;

	private Vector3 m_BasePosition = Vector3.zero;

	private Vector3 m_EntryPosition = Vector3.zero;

	private Vector3 m_SitPosition = Vector3.zero;

	private List<Vector3> m_ThreshouldPositions = new List<Vector3>();

	public CharacterState_Decoparts_Ryotei(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_Ryotei)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		if (decoparts != null && m_RoutineParam != null)
		{
			((Ryotei)decoparts).Finish(m_RoutineParam.useMask);
		}
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		m_RoutineParam = (Ryotei.RoutineParam)param_;
		m_Ryotei = (Ryotei)decoparts;
		m_BasePosition = decoparts.transform.localPosition;
		m_EntryPosition = m_BasePosition + m_RoutineParam.entryPoint;
		m_SitPosition = m_BasePosition + m_RoutineParam.sitPoint;
		Vector3[] threthouldPoints = m_RoutineParam.threthouldPoints;
		foreach (Vector3 p in threthouldPoints)
		{
			m_ThreshouldPositions.Add(m_BasePosition + p);
		}
		int index = m_RoutineParam.index;
		if (m_Ryotei.CloseRyouteiStand)
		{
			PlayAnimeAsync(CharaAnime.Angry);
			yield return null;
			m_Ryotei.ChangeRyouteiStandFlag();
			yield break;
		}
		GotoWalkLinerNoNormalize(m_ThreshouldPositions.ToArray());
		yield return null;
		SetLookDirection(m_EntryPosition);
		PlayAnimeAndMoveAsync(CharaAnime.Sitdown2, m_SitPosition, m_RoutineParam.sitTime);
		yield return null;
		SetPosition(m_SitPosition);
		SetLookDirection(decoparts.GetCenter());
		animeManager.PlayLoop(CharaAnime.Sit2);
		float t = Random.Range(m_RoutineParam.minActionTime, m_RoutineParam.maxActionTime);
		float deltaTime = 0f;
		while (!RequestingAbort() && m_RoutineParam.facility.m_CookingStartTime > 0 && m_RoutineParam.facility.GetWaitItemList().Count > 0 && t > deltaTime)
		{
			deltaTime += Time.deltaTime;
			yield return null;
		}
		if (index == 0)
		{
			while (m_Ryotei.GetSits() >= 2)
			{
				yield return null;
			}
		}
		m_ThreshouldPositions.Reverse();
		SetLookDirection(m_EntryPosition);
		PlayAnimeAndMoveAsync(CharaAnime.Situp2, m_ThreshouldPositions[0], m_RoutineParam.sitTime);
		yield return null;
		SetPosition(m_ThreshouldPositions[0]);
		GotoWalkLinerNoNormalize(m_ThreshouldPositions.ToArray());
		yield return null;
		GotoWalkLinerNoNormalize(m_EntryPosition);
		yield return null;
	}
}
