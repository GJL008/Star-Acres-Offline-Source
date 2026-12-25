using System.Collections.Generic;
using UnityEngine;

public class FunassyiTrampoline : DecopartsManager
{
	public class RoutineParam
	{
		public Vector3[] entryPoint;

		public Vector3[] exitPoint;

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
	private Vector3[] exitPoint;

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
	protected List<SoundManager.SE> tapSE;

	[SerializeField]
	protected List<SoundManager.SE> actionSE;

	[SerializeField]
	private Renderer objectRenderer;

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

	public override bool IsPlayingAnimation()
	{
		return Jumping;
	}

	public override void TapAction()
	{
		int index = Random.Range(0, tapSE.Count);
		EL_Singleton<SoundManager>.GetInstance().Play(tapSE[index]);
	}

	public void PlaySE()
	{
		int index = Random.Range(0, actionSE.Count);
		if (objectRenderer.isVisible)
		{
			EL_Singleton<SoundManager>.GetInstance().Play(actionSE[index]);
		}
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
				routineParam.exitPoint = exitPoint;
				routineParam.jumpPosition = jumpPosition;
				return CreateParam(CharacterState.Decoparts_FunassyiTrampoline, routineParam);
			}
		}
		return null;
	}
}
