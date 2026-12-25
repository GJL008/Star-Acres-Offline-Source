using System.Collections.Generic;
using UnityEngine;

public class StarFesDome : DecopartsManager
{
	public class RoutineParam
	{
		public Vector3 entryPoint;

		public Vector3 sitPoint;

		public List<Vector3> wayPoint = new List<Vector3>();

		public int useMask;

		public int type;

		public float minActionTime;

		public float maxActionTime;
	}

	[SerializeField]
	private Vector3[] entryPoints;

	[SerializeField]
	private Vector3[] sitPoints;

	[SerializeField]
	private List<Vector3> m_wayPoint;

	private int sits;

	[SerializeField]
	private CharacterState changeState = CharacterState.Decoparts_StarFesDome;

	[SerializeField]
	private float sideSitTime = 0.8f;

	[SerializeField]
	private float sideSitStartTiming = 0.7f;

	[SerializeField]
	private float minSitTime = 5f;

	[SerializeField]
	private float maxSitTime = 10f;

	[SerializeField]
	private List<ParticleSystem> m_particles;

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
		int num = (1 << sitPoints.Length) - 1;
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

	public override void TapAction()
	{
		foreach (ParticleSystem particle in m_particles)
		{
			particle.Play();
		}
	}

	protected override void Awake()
	{
		base.Awake();
		sits = 0;
	}

	public void Finish(int useMask)
	{
		sits &= ~useMask;
		foreach (ParticleSystem particle in m_particles)
		{
			particle.Stop();
		}
	}

	protected override Param IsUsable(Character chara)
	{
		Vector3 vector = chara.transform.localPosition - base.transform.localPosition;
		for (int i = 0; i < entryPoints.Length; i++)
		{
			Vector3 entryPoint = RevisionTurn(entryPoints[i]);
			int num = 1 << i;
			if ((sits & num) != 0 || new Vector2(entryPoint.x - vector.x, entryPoint.y - vector.y).sqrMagnitude > 0.2f)
			{
				continue;
			}
			int num2 = ((Random.Range(0, 100) <= 50) ? 1 : 0);
			RoutineParam routineParam = new RoutineParam();
			routineParam.entryPoint = entryPoint;
			routineParam.sitPoint = RevisionTurn(sitPoints[num2]);
			routineParam.type = num2;
			routineParam.useMask = num;
			routineParam.minActionTime = minSitTime;
			routineParam.maxActionTime = maxSitTime;
			RoutineParam routineParam2 = routineParam;
			if (num2 == 1)
			{
				foreach (Vector3 item in m_wayPoint)
				{
					routineParam2.wayPoint.Add(RevisionTurn(item));
				}
			}
			sits |= routineParam2.useMask;
			return CreateParam(changeState, routineParam2);
		}
		return null;
	}
}
