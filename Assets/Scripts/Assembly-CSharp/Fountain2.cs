using System;
using System.Collections.Generic;
using UnityEngine;

public class Fountain2 : DecopartsManager
{
	public enum MoveMethod
	{
		Walk = 0,
		Run = 1,
		Jump = 2
	}

	public enum ActionType
	{
		Touch = 0,
		Sit = 1,
		Glad = 2
	}

	[Serializable]
	public class MovePoint
	{
		public MoveMethod method;

		public Vector3 point;

		public bool exit;

		public List<int> moveRatio;

		public List<int> actionRatios;
	}

	[Serializable]
	public class Action
	{
		public Character.DIRECTION direction;

		public ActionType type;

		public float floatParam1;

		public float floatParam2;

		public Vector3 vectorParam1;
	}

	[Serializable]
	public class RoutineParam
	{
		public Vector3 entryPoint;

		public int useMask;

		public int movePointIndex;
	}

	[SerializeField]
	public Vector3[] entryPoints;

	[SerializeField]
	public int[] firstMovePoint;

	[SerializeField]
	private GameObject frolicRipple;

	[SerializeField]
	private Vector3 frolicRippleOffset;

	[SerializeField]
	private GameObject touchRipple;

	[SerializeField]
	private Vector3 touchRippleOffset;

	[SerializeField]
	public MovePoint[] movePoints;

	[SerializeField]
	public Action[] actions;

	private int useBit;

	private int allUseBit;

	public override Vector3[] GetEntryPoints()
	{
		return RevisionTurn(entryPoints);
	}

	public override bool IsBusy()
	{
		return useBit != 0;
	}

	public override bool IsAllBusy()
	{
		return useBit == allUseBit;
	}

	public override bool IsPlayingAnimation()
	{
		return useBit == allUseBit;
	}

	public override bool IsBusyByEntryPoint(int entryPointIndex)
	{
		return ((1 << entryPointIndex) & useBit) != 0;
	}

	public override bool IsAnimationEnable()
	{
		return useBit == 0;
	}

	public void CreateFrolicRipple(Character chara)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(frolicRipple);
		gameObject.transform.parent = base.transform;
		gameObject.transform.position = chara.transform.position + frolicRippleOffset;
		EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.Ripple);
	}

	public void CreateTouchRipple(Character chara)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(touchRipple);
		gameObject.transform.parent = base.transform;
		Vector3 position = chara.transform.position;
		if (chara.transform.localPosition.x < base.transform.localPosition.x)
		{
			position += touchRippleOffset;
		}
		else
		{
			position += Vector3.Scale(new Vector3(-1f, 1f, 1f), touchRippleOffset);
		}
		gameObject.transform.position = position;
		EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.Ripple);
	}

	protected override void Awake()
	{
		base.Awake();
		allUseBit = (1 << entryPoints.Length) - 1;
	}

	public void Finish(RoutineParam param)
	{
		useBit &= ~param.useMask;
	}

	protected override Param IsUsable(Character chara)
	{
		if (IsAllBusy())
		{
			return null;
		}
		Vector3 vector = RevisionTurn(chara.transform.localPosition - base.transform.localPosition);
		for (int i = 0; i < entryPoints.Length; i++)
		{
			Vector3 vector2 = entryPoints[i];
			int num = 1 << i;
			if ((useBit & num) == 0 && !((vector2 - vector).sqrMagnitude > 0.2f))
			{
				RoutineParam routineParam = new RoutineParam();
				routineParam.entryPoint = TransformPoint(vector2);
				routineParam.useMask = num;
				routineParam.movePointIndex = firstMovePoint[i];
				useBit |= 1 << i;
				return CreateParam(CharacterState.Decoparts_Fountain2, routineParam);
			}
		}
		return null;
	}
}
