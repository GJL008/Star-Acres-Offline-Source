using UnityEngine;

public class Rafflesia : DecopartsManager
{
	public class RoutineParam
	{
		public Vector3 entryPoint;

		public Vector3 wateringPoint;
	}

	[SerializeField]
	public float wateringParsent = 0.5f;

	[SerializeField]
	public Vector3[] entryPoints = new Vector3[2]
	{
		new Vector3(-2f, 1f, -0.01f),
		new Vector3(2f, 1f, -0.01f)
	};

	[SerializeField]
	public Vector3[] wateringPoints = new Vector3[2]
	{
		new Vector3(-1.6f, 1f, -0.01f),
		new Vector3(1.6f, 1f, -0.01f)
	};

	private bool used;

	protected override void Awake()
	{
		base.Awake();
		used = false;
	}

	public override bool IsBusy()
	{
		return used;
	}

	public override bool IsAllBusy()
	{
		return false;
	}

	public override bool IsBusyByEntryPoint(int entryPointIndex)
	{
		return IsAllBusy();
	}

	public override Vector3[] GetEntryPoints()
	{
		return RevisionTurn(entryPoints);
	}

	public void Finish()
	{
		used = false;
	}

	protected override Param IsUsable(Character chara)
	{
		Vector3 vector = chara.transform.localPosition - base.transform.localPosition;
		if (used)
		{
			return null;
		}
		if (Random.value > wateringParsent)
		{
			return null;
		}
		for (int i = 0; i < entryPoints.Length; i++)
		{
			Vector3 vector2 = RevisionTurn(entryPoints[i]);
			if (!((vector2 - vector).sqrMagnitude > 0.2f))
			{
				used = true;
				RoutineParam routineParam = new RoutineParam();
				routineParam.wateringPoint = RevisionTurn(wateringPoints[i]);
				routineParam.entryPoint = vector2;
				return CreateParam(CharacterState.Decoparts_Flower, routineParam);
			}
		}
		return null;
	}
}
