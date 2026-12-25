using System.Collections.Generic;
using UnityEngine;

public class StarFesPond : DecopartsManager
{
	public enum ActionType
	{
		BOAT = 0,
		STEP_EDGE = 1,
		MAX = 2
	}

	public enum BoatAnimType
	{
		STAY = 0,
		LANDING = 1,
		MAX = 2
	}

	public class RoutineParam
	{
		public Vector3 entryPoint;

		public List<Vector3> jumpPoints = new List<Vector3>();

		public float[] jumpWaitTimes;

		public int useMask;

		public ActionType actionType;
	}

	private static readonly string[] m_boatAnimName = new string[2] { "Boat_Staying", "Boat_Landing" };

	[SerializeField]
	private Vector3[] entryPoints;

	private int sits;

	[SerializeField]
	private CharacterState changeState = CharacterState.Decoparts_StarFesPond;

	[SerializeField]
	private Animation m_boatAnimation;

	[SerializeField]
	private float minSitTime = 5f;

	[SerializeField]
	private float maxSitTime = 10f;

	[SerializeField]
	private Vector3[] m_boatJumpPoints;

	[SerializeField]
	private float[] m_boatJumpWaits;

	[SerializeField]
	private Vector3[] m_jumpEdgePoints;

	[SerializeField]
	private float[] m_jumpEdgeWaits;

	[SerializeField]
	private GameObject m_splashPrefab;

	[SerializeField]
	private Vector3[] m_splashPosition;

	private Vector3 m_animBasePos = Vector3.zero;

	public override Vector3[] GetEntryPoints()
	{
		return RevisionTurn(entryPoints);
	}

	public override bool IsBusy()
	{
		return sits != 0;
	}

	public override bool IsAllBusy()
	{
		int num = (1 << entryPoints.Length) - 1;
		return (sits & num) == num;
	}

	public override bool IsBusyByEntryPoint(int entryPointIndex)
	{
		return (sits & (1 << entryPointIndex)) != 0;
	}

	public override bool IsPlayingAnimation()
	{
		return IsAllBusy();
	}

	protected override void Awake()
	{
		base.Awake();
		sits = 0;
	}

	public void Finish(int useMask)
	{
		sits &= ~useMask;
	}

	public void PlayBoatAnim(BoatAnimType _type)
	{
		m_boatAnimation.Play(m_boatAnimName[(int)_type]);
		m_animBasePos = m_boatAnimation.transform.localPosition;
	}

	public void StopBoatAnim()
	{
		if (m_boatAnimation.isPlaying)
		{
			m_boatAnimation.Stop();
			m_boatAnimation.transform.localPosition = m_animBasePos;
		}
	}

	public Transform GetBoatTrans()
	{
		return m_boatAnimation.transform;
	}

	public void PlaySplash()
	{
		if (!(m_splashPrefab == null))
		{
			Vector3[] splashPosition = m_splashPosition;
			foreach (Vector3 p in splashPosition)
			{
				GameObject gameObject = Object.Instantiate(m_splashPrefab);
				gameObject.transform.parent = base.transform;
				gameObject.transform.localPosition = RevisionTurn(p);
			}
			EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.Ripple);
		}
	}

	protected override Param IsUsable(Character chara)
	{
		Vector3 vector = chara.transform.localPosition - base.transform.localPosition;
		for (int i = 0; i < entryPoints.Length; i++)
		{
			Vector3 entryPoint = RevisionTurn(entryPoints[i]);
			int num = 1 << i;
			if (i >= 2)
			{
				break;
			}
			if ((sits & num) != 0)
			{
				continue;
			}
			float sqrMagnitude = new Vector2(entryPoint.x - vector.x, entryPoint.y - vector.y).sqrMagnitude;
			if (!(sqrMagnitude > 0.2f))
			{
				RoutineParam routineParam = new RoutineParam();
				routineParam.entryPoint = entryPoint;
				routineParam.actionType = (ActionType)i;
				routineParam.useMask = num;
				routineParam.jumpWaitTimes = ((i != 0) ? m_jumpEdgeWaits : m_boatJumpWaits);
				RoutineParam routineParam2 = routineParam;
				Vector3[] array = ((i != 0) ? m_jumpEdgePoints : m_boatJumpPoints);
				Vector3[] array2 = array;
				foreach (Vector3 p in array2)
				{
					routineParam2.jumpPoints.Add(RevisionTurn(p));
				}
				sits |= routineParam2.useMask;
				return CreateParam(changeState, routineParam2);
			}
		}
		return null;
	}
}
