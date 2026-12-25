using System;
using System.Collections.Generic;
using UnityEngine;

public class DecoHouseWithChimney : DecoHouse
{
	[Serializable]
	public class SitParams
	{
		public Vector3 landPoint;

		public Vector3 rotatePoint;

		public Vector3 point;

		public float minTime;

		public float maxTime;
	}

	public new class RoutineParam : DecoHouse.RoutineParam
	{
		public bool isStayMode;

		public int sitIndex;

		public Vector3 sitPoint;

		public Vector3 sitRotatePoint;

		public Vector3 sitLandPoint;

		public float minSitTime;

		public float maxSitTime;
	}

	[SerializeField]
	private SitParams[] m_SitParams;

	private List<bool> m_IsSitting = new List<bool> { false, false };

	[SerializeField]
	private int m_MaxSitCount = 5;

	public void Finish(int sitIndex)
	{
		Finish();
		if (sitIndex != -1)
		{
			m_IsSitting[sitIndex] = false;
		}
	}

	protected override Param IsUsable(Character chara)
	{
		if (IsAllBusy())
		{
			return null;
		}
		Vector3 vector = chara.transform.localPosition - base.transform.localPosition;
		Vector3 vector2 = RevisionTurn(m_EntryPoint);
		int num = 0;
		if (num < m_MaxEnteringCount)
		{
			if ((vector2 - vector).sqrMagnitude > 0.2f)
			{
				return null;
			}
			m_EnteringCount++;
			RoutineParam routineParam = new RoutineParam();
			routineParam.entryPoint = vector2;
			routineParam.thresholdPoint = RevisionTurn(m_ThresholdPoint);
			routineParam.stayPoint = RevisionTurn(m_StayPoint);
			routineParam.thresholdPointReachTime = m_ThresholdPointReachTime;
			routineParam.stayPointReachTime = m_StayPointReachTime;
			routineParam.stayAnimTime = m_StayAnimTime;
			routineParam.minStayCount = m_MinStayCount;
			routineParam.maxStayCount = m_MaxStayCount;
			routineParam.sitIndex = -1;
			if (!m_IsSitting[0])
			{
				int num2 = 0;
				routineParam.isStayMode = true;
				routineParam.sitIndex = num2;
				routineParam.sitPoint = RevisionTurn(m_SitParams[num2].point);
				routineParam.sitRotatePoint = RevisionTurn(m_SitParams[num2].rotatePoint);
				routineParam.sitLandPoint = RevisionTurn(m_SitParams[num2].landPoint);
				routineParam.minSitTime = m_SitParams[num2].minTime;
				routineParam.maxSitTime = m_SitParams[num2].maxTime;
				m_IsSitting[0] = true;
			}
			else if (!m_IsSitting[1])
			{
				int num3 = 1;
				routineParam.isStayMode = true;
				routineParam.sitIndex = num3;
				routineParam.sitPoint = RevisionTurn(m_SitParams[num3].point);
				routineParam.sitRotatePoint = RevisionTurn(m_SitParams[num3].rotatePoint);
				routineParam.sitLandPoint = RevisionTurn(m_SitParams[num3].landPoint);
				routineParam.minSitTime = m_SitParams[num3].minTime;
				routineParam.maxSitTime = m_SitParams[num3].maxTime;
				m_IsSitting[1] = true;
			}
			return CreateParam(CharacterState.Decoparts_DecoHouse, routineParam);
		}
		return null;
	}

	public override void PlayAnimation()
	{
	}

	public override void ToggleLightUp()
	{
		if (!(m_LightUpWindow == null) && !(m_LightDownWindow == null))
		{
			int num = 0;
			if (m_IsSitting[0])
			{
				num++;
			}
			if (m_IsSitting[1])
			{
				num++;
			}
			if (0 < m_EnteringCount - num)
			{
				m_LightUpWindow.SetActive(true);
				m_LightDownWindow.SetActive(false);
			}
			else
			{
				m_LightUpWindow.SetActive(false);
				m_LightDownWindow.SetActive(true);
			}
		}
	}
}
