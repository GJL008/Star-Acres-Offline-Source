using System;
using UnityEngine;

public class Shrine2 : DecopartsManager
{
	[Serializable]
	public class Route
	{
		public Vector3[] toSitPoints;

		public Vector3 sitPoint;

		public Vector3[] toExitPoints;
	}

	public class EditorInfo
	{
		public Vector3 EntryPoint;

		public Vector3[] ToStayPoints;

		public Vector3[] ToExitPoints;

		public Vector3 StayPoint;

		public Vector3 ExitPoint;
	}

	public class RoutineParam
	{
		public int useMask;

		public int characterIndex;

		public Vector3 entryPoint;

		public Vector3[] toSitPoints;

		public Vector3 sitPoint;

		public Vector3[] toExitPoints;

		public Vector3 exitPoint;

		public float sitTimeSec;

		public float maxWaitTimeSec;

		public float waitActionInterval;
	}

	private static int MAX_NYANKO_COUNT = 2;

	[SerializeField]
	public Vector3[] m_EntryPoints;

	[SerializeField]
	public Route[] m_Routes;

	[SerializeField]
	public Vector3[] m_ExitPoints;

	[SerializeField]
	private float m_SoundLengthSec = 15f;

	[SerializeField]
	private float m_MaxWaitTimeSec = 15f;

	[SerializeField]
	private float m_WaitActionInterval = 0.5f;

	private CharacterState_Decoparts_Shrine2[] m_AssignedCharacter;

	private int m_UseMask;

	public override Vector3[] GetEntryPoints()
	{
		return RevisionTurn(m_EntryPoints);
	}

	public override bool IsBusy()
	{
		return m_UseMask != 0;
	}

	public override bool IsAllBusy()
	{
		int num = (1 << MAX_NYANKO_COUNT) - 1;
		return (m_UseMask & num) == num;
	}

	public override bool IsBusyByEntryPoint(int entryPointIndex)
	{
		return (m_UseMask & (1 << entryPointIndex)) != 0;
	}

	public override bool IsPlayingAnimation()
	{
		return IsAllBusy();
	}

	public void Finish(int useMask, int index)
	{
		m_UseMask &= ~useMask;
		m_AssignedCharacter[index] = null;
	}

	protected override void Awake()
	{
		base.Awake();
		m_AssignedCharacter = new CharacterState_Decoparts_Shrine2[m_EntryPoints.Length];
		m_UseMask = 0;
	}

	protected override void Update()
	{
		base.Update();
		if (objManager != null && !objManager.IsFixed())
		{
			StopBGM();
		}
	}

	public void Assign(CharacterState_Decoparts_Shrine2 chara, RoutineParam param)
	{
		m_AssignedCharacter[param.characterIndex] = chara;
	}

	public void Release(CharacterState_Decoparts_Shrine2 chara, RoutineParam param)
	{
		if (m_AssignedCharacter[param.characterIndex] == chara)
		{
			m_AssignedCharacter[param.characterIndex] = null;
		}
	}

	public CharacterState_Decoparts_Shrine2 GetPartner(RoutineParam param)
	{
		return m_AssignedCharacter[1 - param.characterIndex];
	}

	public void RequestPlayBGM()
	{
		PlayBGM();
	}

	public void RequestStopBGM()
	{
		StopBGM();
	}

	protected override Param IsUsable(Character chara)
	{
		Vector3 vector = chara.transform.localPosition - base.transform.localPosition;
		for (int i = 0; i < MAX_NYANKO_COUNT; i++)
		{
			if (!IsBusyByEntryPoint(i))
			{
				Vector3 vector2 = RevisionTurn(m_EntryPoints[i]);
				if (!((vector2 - vector).sqrMagnitude > 0.2f))
				{
					RoutineParam routineParam = new RoutineParam();
					routineParam.entryPoint = TransformPoint(m_EntryPoints[i]);
					routineParam.toSitPoints = TransformPoint(m_Routes[i].toSitPoints);
					routineParam.sitPoint = TransformPoint(m_Routes[i].sitPoint);
					routineParam.toExitPoints = TransformPoint(m_Routes[i].toExitPoints);
					routineParam.exitPoint = TransformPoint(m_ExitPoints[i]);
					routineParam.sitTimeSec = m_SoundLengthSec;
					routineParam.maxWaitTimeSec = m_MaxWaitTimeSec;
					routineParam.waitActionInterval = m_WaitActionInterval;
					routineParam.characterIndex = i;
					routineParam.useMask = 1 << i;
					m_UseMask |= routineParam.useMask;
					return CreateParam(CharacterState.Decoparts_Shrine2, routineParam);
				}
			}
		}
		return null;
	}

	public void PlayTapAnimation()
	{
		if (!IsAnimating())
		{
			if (GetComponent<Animation>().GetClip("DecopartsTap") != null)
			{
				GetComponent<Animation>().Play("DecopartsTap");
			}
			if (GetComponent<Animation>().GetClip("DecopartsTap2") != null)
			{
				GetComponent<Animation>().Play("DecopartsTap2");
			}
		}
	}

	public bool IsAnimating()
	{
		return GetComponent<Animation>().isPlaying;
	}
}
