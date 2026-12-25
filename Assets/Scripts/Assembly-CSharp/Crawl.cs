using System.Linq;
using UnityEngine;

public class Crawl : DecopartsManager
{
	public class RoutineParam
	{
		public int useMask;

		public Vector3 entryPoint;

		public Vector3 middlePoint;

		public Vector3 crawlPoint;

		public Vector3 exitPoint;

		public float crawlTime;
	}

	[SerializeField]
	private Vector3[] m_EntryPoints;

	[SerializeField]
	private Vector3[] m_MiddlePoints;

	[SerializeField]
	private Vector3[] m_CrawlPoints;

	[SerializeField]
	private Vector3[] m_ExitPoints;

	[SerializeField]
	private float[] m_CrawlTimes;

	private int used;

	public override Vector3[] GetEntryPoints()
	{
		return RevisionTurn(m_EntryPoints.ToArray());
	}

	public override bool IsBusy()
	{
		return used != 0;
	}

	public override bool IsAllBusy()
	{
		int num = (1 << m_EntryPoints.Length) - 1;
		return (used & num) == num;
	}

	public override bool IsBusyByEntryPoint(int entryPointIndex)
	{
		return (used & (1 << entryPointIndex)) != 0;
	}

	public override bool IsPlayingAnimation()
	{
		return IsAllBusy();
	}

	public void Finish(int useMask)
	{
		used &= ~useMask;
	}

	protected override void Awake()
	{
		base.Awake();
		used = 0;
	}

	protected override Param IsUsable(Character chara)
	{
		if (IsAllBusy())
		{
			return null;
		}
		Vector3 vector = chara.transform.localPosition - base.transform.localPosition;
		for (int i = 0; i < m_EntryPoints.Length; i++)
		{
			if (!IsBusyByEntryPoint(i))
			{
				Vector3 vector2 = RevisionTurn(m_EntryPoints[i]);
				if (!((vector2 - vector).sqrMagnitude > 0.2f))
				{
					RoutineParam routineParam = new RoutineParam();
					routineParam.entryPoint = vector2;
					routineParam.middlePoint = RevisionTurn(m_MiddlePoints[i]);
					routineParam.crawlPoint = RevisionTurn(m_CrawlPoints[i]);
					routineParam.exitPoint = RevisionTurn(m_ExitPoints[i]);
					routineParam.crawlTime = m_CrawlTimes[i];
					routineParam.useMask = 1 << i;
					used |= routineParam.useMask;
					return CreateParam(CharacterState.Decoparts_Crawl, routineParam);
				}
			}
		}
		return null;
	}
}
