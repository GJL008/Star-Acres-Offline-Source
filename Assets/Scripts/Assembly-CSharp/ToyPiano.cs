using UnityEngine;

public class ToyPiano : DecopartsManager
{
	public class RoutineParam
	{
		public Vector3 entryPoint;

		public Vector3 middlePoint;

		public Vector3 playPoint;

		public Vector3 exitPoint;

		public ObjectManager objectManager;

		public float minPlayTime;

		public float maxPlayTime;

		public float sitTime;

		public float sitStartTimings;
	}

	[SerializeField]
	private Vector3 m_EntryPoint;

	[SerializeField]
	private Vector3 m_StandPlayPoint;

	[SerializeField]
	private Vector3 m_SitPlayPoint;

	[SerializeField]
	private Vector3 m_ExitPoint;

	[SerializeField]
	private float m_SitTime;

	[SerializeField]
	private float m_SitStartTiming;

	[SerializeField]
	private ObjectManager m_ObjectManager;

	[SerializeField]
	private int m_MaxEnteringCount = 1;

	[SerializeField]
	private float m_MinPlayTime = 30f;

	[SerializeField]
	private float m_MaxPlayTime = 60f;

	[SerializeField]
	private CharacterState changeState = CharacterState.Decoparts_ToyPiano;

	private int m_EnteringCount;

	public override Vector3[] GetEntryPoints()
	{
		return RevisionTurn(new Vector3[1] { m_EntryPoint });
	}

	public override bool IsBusy()
	{
		return m_EnteringCount > 0;
	}

	public override bool IsAllBusy()
	{
		return m_EnteringCount >= m_MaxEnteringCount;
	}

	public override bool IsBusyByEntryPoint(int i)
	{
		return IsAllBusy();
	}

	public override bool IsPlayingAnimation()
	{
		return IsAllBusy();
	}

	public void Finish()
	{
		m_EnteringCount = ((m_EnteringCount >= 1) ? (m_EnteringCount - 1) : 0);
		EL_Singleton<SoundManager>.GetInstance().FadeToDefaultVolumeBGM(0f);
		EL_Singleton<SoundManager>.GetInstance().StopSE(bgm);
	}

	protected override void Awake()
	{
		base.Awake();
		m_EnteringCount = 0;
	}

	protected override Param IsUsable(Character chara)
	{
		if (IsAllBusy())
		{
			return null;
		}
		Vector3 vector = chara.transform.localPosition - base.transform.localPosition;
		Vector3 vector2 = RevisionTurn(m_EntryPoint);
		if (m_EnteringCount < m_MaxEnteringCount)
		{
			if ((vector2 - vector).sqrMagnitude > 0.2f)
			{
				return null;
			}
			m_EnteringCount++;
			RoutineParam routineParam = new RoutineParam();
			routineParam.entryPoint = vector2;
			routineParam.middlePoint = RevisionTurn(m_StandPlayPoint);
			routineParam.playPoint = RevisionTurn(m_SitPlayPoint);
			routineParam.exitPoint = RevisionTurn(m_ExitPoint);
			routineParam.minPlayTime = m_MinPlayTime;
			routineParam.maxPlayTime = m_MaxPlayTime;
			routineParam.sitTime = m_SitTime;
			routineParam.sitStartTimings = m_SitStartTiming;
			routineParam.objectManager = m_ObjectManager;
			return CreateParam(changeState, routineParam);
		}
		return null;
	}

	public bool IsAnimating()
	{
		return GetComponent<Animation>().isPlaying;
	}

	public SoundManager.SE GetSE()
	{
		return bgm;
	}
}
