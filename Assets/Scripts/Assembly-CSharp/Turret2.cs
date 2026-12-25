using UnityEngine;

public class Turret2 : DecopartsManager
{
	public class RoutineParam
	{
		public Vector3 entryPoint;

		public Vector3 drumPoint;

		public Vector3 stayPoint;

		public Vector3 exitPoint;

		public float thresholdPointReachTime;

		public float drumTimeMax;

		public float drumTimeMin;

		public float stayPointReachTime;

		public float stayAnimTime;
	}

	public class VisitorParam
	{
		public Turret2 turret2;

		public Vector3 offset;

		public Vector3 actionPoint;

		public Vector3 exitPoint;
	}

	[SerializeField]
	private Vector3 m_EntryPoint;

	[SerializeField]
	private Vector3 m_DrumPoint;

	[SerializeField]
	private Vector3 m_ExitPoint;

	[SerializeField]
	private Vector3[] m_VisitorPoints;

	[SerializeField]
	private Vector3[] m_VisitorExitPoints;

	[SerializeField]
	private float m_ThresholdPointReachTime = 0.05f;

	[SerializeField]
	private float m_DrumTimeMax = 10f;

	[SerializeField]
	private float m_DrumTimeMin = 5f;

	[SerializeField]
	private int m_MaxEnteringCount = 1;

	[SerializeField]
	private CharacterState changeState = CharacterState.Decoparts_Turret2;

	private int m_EnteringCount;

	private int m_LockRequestCount;

	private float m_LastExitTime;

	public bool Playing { get; private set; }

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
		AudioSource[] componentsInChildren = EL_Singleton<SoundManager>.GetInstance().GetComponentsInChildren<AudioSource>();
		foreach (AudioSource audioSource in componentsInChildren)
		{
			if (audioSource.name == "SE(Clone)_" + GetComponent<ObjectManager>().m_MapId)
			{
				Object.Destroy(audioSource.gameObject);
			}
		}
		EL_Singleton<SoundManager>.GetInstance().StopSE(GetComponent<ObjectManager>().m_MapId);
		if (EL_Singleton<SoundManager>.GetInstance().getCurrentBGM() == null)
		{
			EL_Singleton<SoundManager>.GetInstance().FadeinBGM(1f, BGMClips.BGM_Game_DL);
		}
		LeaveVisitor();
		m_EnteringCount--;
	}

	protected override void Awake()
	{
		base.Awake();
		m_EnteringCount = 0;
	}

	public void SummonVisitor(Character player)
	{
		Playing = true;
		Vector3[] array = new Vector3[7]
		{
			new Vector3(0f, 0f),
			new Vector3(2f, 1f),
			new Vector3(4f, 2f),
			new Vector3(6f, 3f),
			new Vector3(-2f, 1f),
			new Vector3(-4f, 2f),
			new Vector3(-6f, 3f)
		};
		Vector3[] array2 = new Vector3[7]
		{
			m_VisitorPoints[0],
			m_VisitorPoints[1],
			m_VisitorPoints[2],
			m_VisitorPoints[3],
			m_VisitorPoints[4],
			m_VisitorPoints[5],
			m_VisitorPoints[6]
		};
		Vector3[] array3 = new Vector3[7]
		{
			m_VisitorExitPoints[0],
			m_VisitorExitPoints[1],
			m_VisitorExitPoints[2],
			m_VisitorExitPoints[3],
			m_VisitorExitPoints[4],
			m_VisitorExitPoints[5],
			m_VisitorExitPoints[6]
		};
		int[] array4 = new int[array.Length];
		Character[] nearFreeCat = CatController.GetNearFreeCat(base.transform.localPosition, array4.Length, new Character[1] { player });
		for (int i = 0; i < array4.Length; i++)
		{
			array4[i] = i;
		}
		array4.Shuffle();
		for (int j = 0; j < nearFreeCat.Length; j++)
		{
			VisitorParam visitorParam = new VisitorParam();
			visitorParam.turret2 = this;
			visitorParam.offset = array[array4[j]];
			visitorParam.actionPoint = array2[array4[j]];
			visitorParam.exitPoint = array3[array4[j]];
			nearFreeCat[j].ChangeState(CharacterState.Decoparts_TurretVisitor2, visitorParam);
		}
	}

	public void LeaveVisitor()
	{
		Playing = false;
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
			routineParam.drumPoint = RevisionTurn(m_DrumPoint);
			routineParam.exitPoint = RevisionTurn(m_ExitPoint);
			routineParam.thresholdPointReachTime = m_ThresholdPointReachTime;
			routineParam.drumTimeMax = m_DrumTimeMax;
			routineParam.drumTimeMin = m_DrumTimeMin;
			return CreateParam(changeState, routineParam);
		}
		return null;
	}

	public bool IsAnimating()
	{
		return GetComponent<Animation>().isPlaying;
	}
}
