using System;
using UnityEngine;

public class Tire : DecopartsManager
{
	[Serializable]
	public class RoutineParam
	{
		public Vector3 entryPoint;

		public Vector3[] runningPath;

		public Vector3 jumpPoint;

		public Vector3 endPoint;
	}

	[SerializeField]
	public Vector3[] entryPoint;

	[SerializeField]
	public Vector3[] runningPoint;

	[SerializeField]
	public Vector3 jumpPoint;

	private bool busy;

	public override Vector3[] GetEntryPoints()
	{
		return RevisionTurn(entryPoint);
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

	public void Finish()
	{
		busy = false;
	}

	protected override Param IsUsable(Character chara)
	{
		if (chara.LastUseDecoparts == this && GameController.GetDiffTime(chara.LastUseDecopartsTime) < 10)
		{
			return null;
		}
		if (busy)
		{
			return null;
		}
		Vector3 vector = RevisionTurn(chara.transform.localPosition - base.transform.localPosition);
		for (int i = 0; i < entryPoint.Length; i++)
		{
			Vector3 vector2 = entryPoint[i];
			if ((vector2 - vector).sqrMagnitude > 0.2f)
			{
				continue;
			}
			RoutineParam routineParam = new RoutineParam();
			routineParam.entryPoint = TransformPoint(vector2);
			if (i < 2)
			{
				routineParam.runningPath = null;
				routineParam.jumpPoint = TransformPoint(jumpPoint);
				routineParam.endPoint = TransformPoint(entryPoint[1 - i]);
			}
			else
			{
				routineParam.runningPath = TransformPoint(runningPoint);
				if (i == 3)
				{
					Array.Reverse(routineParam.runningPath);
				}
				routineParam.endPoint = TransformPoint(entryPoint[5 - i]);
			}
			busy = true;
			return CreateParam(CharacterState.Decoparts_Tire, routineParam);
		}
		return null;
	}
}
