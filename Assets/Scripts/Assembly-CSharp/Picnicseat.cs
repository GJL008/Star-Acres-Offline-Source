using UnityEngine;

public class Picnicseat : DecopartsManager
{
	public class RoutineParam
	{
		public Vector3 entryPoint;

		public Vector3 sleepPoint;

		public int index;

		public float minSleepTime;

		public float maxSleepTime;
	}

	[SerializeField]
	private Vector3[] sleepPoints;

	[SerializeField]
	private Vector3[] entryPoints1;

	[SerializeField]
	private Vector3[] entryPoints2;

	[SerializeField]
	private Vector3[] entryPoints3;

	private Vector3[] allEntries;

	[SerializeField]
	private float minSleepTime = 10f;

	[SerializeField]
	private float maxSleepTime = 20f;

	private bool[] sleeps;

	[SerializeField]
	private CharacterState changeState = CharacterState.Decoparts_Picnicseat;

	public override Vector3[] GetEntryPoints()
	{
		return RevisionTurn(allEntries);
	}

	public override bool IsBusy()
	{
		for (int i = 0; i < sleepPoints.Length; i++)
		{
			if (sleeps[i])
			{
				return true;
			}
		}
		return false;
	}

	public override bool IsPlayingAnimation()
	{
		return IsAllBusy();
	}

	public override bool IsAllBusy()
	{
		for (int i = 0; i < sleepPoints.Length; i++)
		{
			if (!sleeps[i])
			{
				return false;
			}
		}
		return true;
	}

	public override bool IsBusyByEntryPoint(int entryPointIndex)
	{
		int[] array = new int[3] { entryPoints1.Length, entryPoints2.Length, entryPoints3.Length };
		for (int i = 0; i < array.Length; i++)
		{
			if (entryPointIndex < array[i])
			{
				return sleeps[i];
			}
			entryPointIndex -= array[i];
		}
		return false;
	}

	protected override void Awake()
	{
		base.Awake();
		sleeps = new bool[sleepPoints.Length];
		int num = 0;
		allEntries = new Vector3[entryPoints1.Length + entryPoints2.Length + entryPoints3.Length];
		Vector3[] array = entryPoints1;
		foreach (Vector3 p in array)
		{
			allEntries[num++] = RevisionTurn(p);
		}
		Vector3[] array2 = entryPoints2;
		foreach (Vector3 p2 in array2)
		{
			allEntries[num++] = RevisionTurn(p2);
		}
		Vector3[] array3 = entryPoints3;
		foreach (Vector3 p3 in array3)
		{
			allEntries[num++] = RevisionTurn(p3);
		}
	}

	public void Finish(int n)
	{
		sleeps[n] = false;
	}

	private Vector3[] _GetOffsets(int index)
	{
		return (new Vector3[3][] { entryPoints1, entryPoints2, entryPoints3 })[index];
	}

	protected override Param IsUsable(Character chara)
	{
		Vector3 vector = chara.transform.localPosition - base.transform.localPosition;
		for (int i = 0; i < sleepPoints.Length; i++)
		{
			if (sleeps[i])
			{
				continue;
			}
			Vector3[] array = _GetOffsets(i);
			foreach (Vector3 p in array)
			{
				Vector3 vector2 = RevisionTurn(p);
				if (!((vector2 - vector).sqrMagnitude > 0.2f))
				{
					sleeps[i] = true;
					RoutineParam routineParam = new RoutineParam();
					routineParam.sleepPoint = RevisionTurn(sleepPoints[i]);
					routineParam.entryPoint = vector2;
					routineParam.index = i;
					routineParam.minSleepTime = minSleepTime;
					routineParam.maxSleepTime = maxSleepTime;
					return CreateParam(changeState, routineParam);
				}
			}
		}
		return null;
	}
}
