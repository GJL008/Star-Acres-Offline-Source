using UnityEngine;

public class PuddingTrampoline : DecopartsManager
{
	public class RoutineParam
	{
		public Vector3[] entryPoint;

		public Vector3 jumpPosition;
	}

	[SerializeField]
	private Vector3[] entryPoint = new Vector3[4]
	{
		new Vector3(1f, 0.5f, 0.5f),
		new Vector3(1f, -0.5f, -0.5f),
		new Vector3(-1f, 0.5f, 0.5f),
		new Vector3(-1f, -0.5f, -0.5f)
	};

	[SerializeField]
	private Vector3 jumpPosition = new Vector3(0f, 2f, -0.1f);

	[SerializeField]
	public float param1;

	[SerializeField]
	public float param2;

	[SerializeField]
	public float param3;

	[SerializeField]
	public float param4;

	[SerializeField]
	public float param5;

	[SerializeField]
	public float param6;

	[SerializeField]
	public GameObject childObject;

	private bool use;

	public bool Jumping;

	public void Finish()
	{
		use = false;
		Jumping = false;
	}

	public override Vector3[] GetEntryPoints()
	{
		return RevisionTurn(entryPoint);
	}

	public override bool IsBusy()
	{
		return use;
	}

	public override bool IsAllBusy()
	{
		return use;
	}

	public override bool IsBusyByEntryPoint(int entryPointIndex)
	{
		return IsAllBusy();
	}

	protected override void Awake()
	{
		base.Awake();
		use = false;
	}

	public override void TapAction()
	{
		childObject.GetComponent<Animation>().Play();
	}

	public override bool IsPlayingAnimation()
	{
		return Jumping;
	}

	protected override Param IsUsable(Character chara)
	{
		if (use)
		{
			return null;
		}
		Vector3 vector = chara.transform.localPosition - base.transform.localPosition;
		Vector3[] array = entryPoint;
		foreach (Vector3 vector2 in array)
		{
			if (!((vector2 - vector).sqrMagnitude > 0.2f))
			{
				use = true;
				RoutineParam routineParam = new RoutineParam();
				routineParam.entryPoint = entryPoint;
				routineParam.jumpPosition = jumpPosition;
				return CreateParam(CharacterState.Decoparts_PuddingTrampoline, routineParam);
			}
		}
		return null;
	}
}
