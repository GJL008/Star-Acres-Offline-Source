using System.Linq;
using UnityEngine;

public class WoodBath : DecopartsManager
{
	public class RoutineParam
	{
		public int index;

		public Vector3 entryPoint;

		public Vector3 stairPoint;

		public Vector3 sitPoint;

		public Vector3 exitPoint;

		public float sitTime;

		public float stayPointReachTime;

		public float stayAnimTime;

		public GameObject ripple;

		public Vector3 ripplePoint;

		public Vector3 ripplePoint1;
	}

	[SerializeField]
	private Vector3 m_EntryPoint;

	[SerializeField]
	private Vector3 m_StairPoint;

	[SerializeField]
	private Vector3 m_StayPoint;

	[SerializeField]
	private Vector3[] sitPoints;

	private bool[] sits;

	[SerializeField]
	private Vector3 m_ExitPoint;

	[SerializeField]
	private float m_ThresholdPointReachTime = 0.05f;

	[SerializeField]
	private float m_SitTime = 0.05f;

	[SerializeField]
	private GameObject m_Ripple;

	[SerializeField]
	private Vector3 m_RipplePoint;

	[SerializeField]
	private Vector3 m_RipplePoint1;

	[SerializeField]
	private CharacterState changeState = CharacterState.Decoparts_WoodBath;

	[SerializeField]
	private float[] offsetOfEachChara;

	public override Vector3[] GetEntryPoints()
	{
		return RevisionTurn(new Vector3[1] { m_EntryPoint });
	}

	public override bool IsBusy()
	{
		for (int i = 0; i < sitPoints.Length; i++)
		{
			if (sits[i])
			{
				return true;
			}
		}
		return false;
	}

	public override bool IsAllBusy()
	{
		for (int i = 0; i < sitPoints.Length; i++)
		{
			if (!sits[i])
			{
				return false;
			}
		}
		return true;
	}

	public override bool IsBusyByEntryPoint(int i)
	{
		return IsAllBusy();
	}

	public override bool IsPlayingAnimation()
	{
		return IsAllBusy();
	}

	public void Finish(int n)
	{
		sits[n] = false;
	}

	protected override void Awake()
	{
		base.Awake();
		sits = new bool[sitPoints.Length];
	}

	private Vector3 AdjustPos(Vector3 pos, int index)
	{
		float num = 0f;
		if (index < offsetOfEachChara.Length)
		{
			num = offsetOfEachChara.ElementAtOrDefault(index);
		}
		pos.z += num;
		return pos;
	}

	protected override Param IsUsable(Character chara)
	{
		if (IsAllBusy())
		{
			return null;
		}
		Vector3 vector = chara.transform.localPosition - base.transform.localPosition;
		Vector3 vector2 = RevisionTurn(m_EntryPoint);
		for (int i = 0; i < sitPoints.Length; i++)
		{
			if (!sits[i])
			{
				if ((vector2 - vector).sqrMagnitude > 0.2f)
				{
					return null;
				}
				sits[i] = true;
				RoutineParam routineParam = new RoutineParam();
				Vector3 p = AdjustPos(m_StairPoint, i);
				Vector3 p2 = AdjustPos(m_ExitPoint, i);
				routineParam.index = i;
				routineParam.entryPoint = vector2;
				routineParam.stairPoint = RevisionTurn(p);
				routineParam.sitPoint = RevisionTurn(sitPoints[i]);
				routineParam.exitPoint = RevisionTurn(p2);
				routineParam.sitTime = m_SitTime;
				routineParam.ripple = m_Ripple;
				routineParam.ripplePoint = m_RipplePoint;
				routineParam.ripplePoint1 = m_RipplePoint1;
				return CreateParam(changeState, routineParam);
			}
		}
		return null;
	}

	public bool IsAnimating()
	{
		return GetComponent<Animation>().isPlaying;
	}
}
