using System;
using UnityEngine;

public class KashiwaMochiBed : DecopartsManager
{
	[Serializable]
	public class Route
	{
		public Vector3 sitStartPoint;

		public int sitPointIndex;
	}

	[Serializable]
	public class RoutineParam
	{
		public Vector3 entryPoint;

		public Vector3 layStartPoint;

		public Vector3 layPoint;

		public Vector3 layEndPoint;
	}

	[SerializeField]
	public Vector3[] entryPoints;

	[SerializeField]
	public Vector3[] layStartPoints;

	[SerializeField]
	public Vector3[] layPoints;

	[SerializeField]
	public Vector3[] layEndPoints;

	[SerializeField]
	public GameObject closeBed;

	[SerializeField]
	public GameObject openBed;

	[SerializeField]
	public float sittingTime = 0.6f;

	[SerializeField]
	public float minLayTime = 20f;

	[SerializeField]
	public float maxLayTime = 40f;

	private bool busy;

	public override Vector3[] GetEntryPoints()
	{
		return RevisionTurn(entryPoints);
	}

	public override bool IsBusy()
	{
		return busy;
	}

	public override bool IsAllBusy()
	{
		return IsBusy();
	}

	public override bool IsPlayingAnimation()
	{
		return IsBusy();
	}

	public override bool IsBusyByEntryPoint(int entryPointIndex)
	{
		return IsBusy();
	}

	protected override void Awake()
	{
		base.Awake();
	}

	public void Finish()
	{
		busy = false;
	}

	protected override Param IsUsable(Character chara)
	{
		Vector3 vector = RevisionTurn(chara.transform.localPosition - base.transform.localPosition);
		for (int i = 0; i < entryPoints.Length; i++)
		{
			Vector3 vector2 = entryPoints[i];
			if (!((vector2 - vector).sqrMagnitude > 0.2f) && !busy)
			{
				busy = true;
				RoutineParam routineParam = new RoutineParam();
				routineParam.entryPoint = TransformPoint(vector2);
				routineParam.layStartPoint = TransformPoint(layStartPoints[i]);
				routineParam.layPoint = TransformPoint(layPoints[i]);
				routineParam.layEndPoint = TransformPoint(layEndPoints[i]);
				return CreateParam(CharacterState.Decoparts_KashiwaMochiBed, routineParam);
			}
		}
		return null;
	}

	public void OpenBed()
	{
		closeBed.SetActive(false);
		openBed.SetActive(true);
	}

	public void CloseBed()
	{
		openBed.SetActive(false);
		closeBed.SetActive(true);
	}
}
