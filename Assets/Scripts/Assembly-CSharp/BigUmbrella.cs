using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BigUmbrella : DecopartsManager
{
	public class RoutineParam
	{
		public Vector3 entryPoint;

		public Vector3 sitPoint;

		public int useMask;

		public float minActionTime;

		public float maxActionTime;

		public int sleepPro;
	}

	[SerializeField]
	private Vector3[] entryPoints;

	[SerializeField]
	private Vector3[] sitPoints;

	private int sits;

	[SerializeField]
	private CharacterState changeState = CharacterState.Decoparts_BigUmbrella;

	[SerializeField]
	private float sideSitTime = 0.8f;

	[SerializeField]
	private float sideSitStartTiming = 0.7f;

	[SerializeField]
	private float minSitTime = 5f;

	[SerializeField]
	private float maxSitTime = 10f;

	[SerializeField]
	private int sleepPro = 50;

	[SerializeField]
	private GameObject m_RainLine;

	[SerializeField]
	private List<Transform> m_RainLinePoints;

	[SerializeField]
	private GameObject m_RainDrop;

	[SerializeField]
	private List<Transform> m_RainDropPoints;

	[SerializeField]
	private float m_RainDropInterval = 1.5f;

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

	protected override void Awake()
	{
		base.Awake();
		sits = 0;
	}

	public void Finish(int useMask)
	{
		sits &= ~useMask;
	}

	protected override void Update()
	{
		base.Update();
		if (IsBusy())
		{
			StartCoroutine(CreateRainDrop());
		}
	}

	protected override Param IsUsable(Character chara)
	{
		Vector3 vector = chara.transform.localPosition - base.transform.localPosition;
		for (int i = 0; i < entryPoints.Length; i++)
		{
			Vector3 vector2 = RevisionTurn(entryPoints[i]);
			int num = 1 << i;
			if ((sits & num) == 0 && !((vector2 - vector).sqrMagnitude > 0.2f))
			{
				RoutineParam routineParam = new RoutineParam();
				routineParam.entryPoint = vector2;
				routineParam.sitPoint = RevisionTurn(sitPoints[i]);
				routineParam.useMask = num;
				routineParam.minActionTime = minSitTime;
				routineParam.maxActionTime = maxSitTime;
				routineParam.sleepPro = sleepPro;
				sits |= routineParam.useMask;
				return CreateParam(changeState, routineParam);
			}
		}
		return null;
	}

	public IEnumerator CreateRainDrop()
	{
		yield return new WaitForSeconds(m_RainDropInterval);
		int randomId = Random.Range(0, m_RainDropPoints.Count);
		GameObject rainline = Object.Instantiate(m_RainLine);
		rainline.transform.parent = base.transform;
		rainline.transform.localPosition = m_RainLinePoints[randomId].transform.localPosition;
		GameObject raindrop = Object.Instantiate(m_RainDrop);
		raindrop.transform.parent = base.transform;
		raindrop.transform.localPosition = m_RainDropPoints[randomId].transform.localPosition;
		while (rainline != null)
		{
			yield return null;
		}
	}
}
