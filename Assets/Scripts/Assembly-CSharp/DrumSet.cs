using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DrumSet : DecopartsManager
{
	[Serializable]
	public enum DrumState
	{
		CloseHighHat = 0,
		HighHatSnare = 1,
		Move = 2,
		Fill = 3,
		Flam = 4,
		OpenHighHat = 5
	}

	[Serializable]
	public class DrumAction
	{
		public float time;

		public DrumState state;
	}

	public class RoutineParam
	{
		public Vector3 entryPoint;

		public Vector3 wayPoint;

		public Vector3 sitPoint;

		public Vector3 exitPoint;

		public int useMask;

		public float sitUpTime;

		public float sitDownTime;

		public float waitStartTime;

		public float waitEndTime;

		public int minActionCount;

		public int maxActionCount;

		public List<DrumAction> m_DrumAction;
	}

	[SerializeField]
	private GameObject m_BassDrum;

	[SerializeField]
	private GameObject m_HighHat;

	[SerializeField]
	private Vector3[] m_EntryPoints;

	[SerializeField]
	private Vector3[] m_Waypoints;

	[SerializeField]
	private Vector3[] m_SitPoints;

	[SerializeField]
	private Vector3[] m_ExitPoints;

	[SerializeField]
	private float m_SitUpTime;

	[SerializeField]
	private float m_SitDownTime;

	[SerializeField]
	private float m_WaitStartTime;

	[SerializeField]
	private float m_WaitEndTime;

	[SerializeField]
	private int m_MinActionCount;

	[SerializeField]
	private int m_MaxActionCount;

	[SerializeField]
	private List<DrumAction> m_DrumAction;

	[SerializeField]
	private CharacterState m_ChangeState = CharacterState.Decoparts_Shower;

	private bool m_IsPlayingSound;

	private int m_SitPointFlag;

	private ObjectManager m_ObjManager;

	public override Vector3[] GetEntryPoints()
	{
		return RevisionTurn(m_EntryPoints);
	}

	public override bool IsBusy()
	{
		return m_SitPointFlag != 0;
	}

	public override bool IsAllBusy()
	{
		int num = (1 << m_SitPoints.Length) - 1;
		return (m_SitPointFlag & num) == num;
	}

	public override bool IsBusyByEntryPoint(int entryPointIndex)
	{
		return (m_SitPointFlag & (1 << entryPointIndex)) != 0;
	}

	public override bool IsPlayingAnimation()
	{
		return IsAllBusy();
	}

	protected override void Awake()
	{
		base.Awake();
		m_SitPointFlag = 0;
		m_ObjManager = base.transform.GetComponent<ObjectManager>();
	}

	public void Finish(int useMask)
	{
		m_SitPointFlag &= ~useMask;
	}

	protected override Param IsUsable(Character chara)
	{
		Vector3 vector = chara.transform.localPosition - base.transform.localPosition;
		for (int i = 0; i < m_EntryPoints.Length; i++)
		{
			Vector3 vector2 = RevisionTurn(m_EntryPoints[i]);
			int num = 1 << i;
			if ((m_SitPointFlag & num) == 0 && !((vector2 - vector).sqrMagnitude > 0.2f))
			{
				RoutineParam routineParam = new RoutineParam();
				routineParam.entryPoint = vector2;
				routineParam.wayPoint = RevisionTurn(m_Waypoints[i]);
				routineParam.sitPoint = RevisionTurn(m_SitPoints[i]);
				routineParam.exitPoint = RevisionTurn(m_ExitPoints[i]);
				routineParam.useMask = num;
				routineParam.sitUpTime = m_SitUpTime;
				routineParam.sitDownTime = m_SitDownTime;
				routineParam.waitStartTime = m_WaitStartTime;
				routineParam.waitEndTime = m_WaitEndTime;
				routineParam.minActionCount = m_MinActionCount;
				routineParam.maxActionCount = m_MaxActionCount;
				routineParam.m_DrumAction = m_DrumAction;
				m_SitPointFlag |= routineParam.useMask;
				return CreateParam(m_ChangeState, routineParam);
			}
		}
		return null;
	}

	public void PlaySound(int roopCount)
	{
		StartCoroutine(_PlayLoopSound(roopCount));
	}

	public bool IsPlayingSound()
	{
		return m_IsPlayingSound;
	}

	private IEnumerator _PlayLoopSound(int roopCount)
	{
		SoundManager manager = EL_Singleton<SoundManager>.GetInstance();
		m_IsPlayingSound = true;
		manager.FadeToLowVolumeBGM(1f);
		for (int i = 0; i < roopCount; i++)
		{
			float time = 0f;
			float limit = manager.GetSELength(SoundManager.SE.Drum2);
			manager.Play(SoundManager.SE.Drum2);
			while (time < limit)
			{
				time += Time.deltaTime;
				yield return null;
			}
			yield return null;
		}
		manager.FadeToDefaultVolumeBGM(1f);
		m_IsPlayingSound = false;
		yield return null;
	}

	public void StopSound()
	{
		if (m_IsPlayingSound)
		{
			EL_Singleton<SoundManager>.GetInstance().FadeToDefaultVolumeBGM(1f);
		}
		m_IsPlayingSound = false;
		StopAllCoroutines();
		EL_Singleton<SoundManager>.GetInstance().StopSE(SoundManager.SE.Drum2);
	}

	public void BlowBass()
	{
		m_BassDrum.GetComponent<Animation>().Play("DrumSetBass");
	}

	public void OpenShot()
	{
		StartCoroutine(_OpenShot());
	}

	private IEnumerator _OpenShot()
	{
		yield return new WaitForSeconds(0.1f);
		m_HighHat.GetComponent<Animation>().Play("DrumSetOHH");
	}
}
