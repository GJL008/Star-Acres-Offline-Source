using System;
using System.Collections.Generic;
using UnityEngine;

public class FunassyiSheet : DecopartsManager
{
	[Serializable]
	public class EntryPoints
	{
		public Vector3[] entryPoints;

		public Vector3[] middlePoints;
	}

	public class RoutineParam
	{
		public Vector3 entryPoint;

		public Vector3 middlePoint;

		public Vector3 sleepPoint;

		public Vector3 sitPoint;

		public int index;

		public float minSleepTime;

		public float maxSleepTime;

		public float sleepRate;
	}

	[SerializeField]
	private Vector3[] sleepPoints;

	[SerializeField]
	private Vector3[] sitPoints;

	[SerializeField]
	private EntryPoints[] entryPointArray;

	private Vector3[] allEntries;

	[SerializeField]
	private float minSleepTime = 10f;

	[SerializeField]
	private float maxSleepTime = 20f;

	[SerializeField]
	private float sleepRate = 0.5f;

	private bool[] sleeps;

	[SerializeField]
	private CharacterState changeState = CharacterState.Decoparts_FunassyiSheet;

	[SerializeField]
	protected List<SoundManager.SE> tapSE;

	[SerializeField]
	protected List<SoundManager.SE> actionSE;

	[SerializeField]
	private Renderer objectRenderer;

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
		int[] array = new int[entryPointArray.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = entryPointArray[i].entryPoints.Length;
		}
		for (int j = 0; j < array.Length; j++)
		{
			if (entryPointIndex < array[j])
			{
				return sleeps[j];
			}
			entryPointIndex -= array[j];
		}
		return false;
	}

	public override void TapAction()
	{
		int index = UnityEngine.Random.Range(0, tapSE.Count);
		EL_Singleton<SoundManager>.GetInstance().Play(tapSE[index]);
	}

	public void PlaySE()
	{
		int index = UnityEngine.Random.Range(0, actionSE.Count);
		if (objectRenderer.isVisible)
		{
			EL_Singleton<SoundManager>.GetInstance().Play(actionSE[index]);
		}
	}

	protected override void Awake()
	{
		base.Awake();
		sleeps = new bool[sleepPoints.Length];
		int num = 0;
		for (int i = 0; i < entryPointArray.Length; i++)
		{
			num += entryPointArray[i].entryPoints.Length;
		}
		allEntries = new Vector3[num];
		int num2 = 0;
		for (int j = 0; j < entryPointArray.Length; j++)
		{
			for (int k = 0; k < entryPointArray[j].entryPoints.Length; k++)
			{
				allEntries[num2++] = RevisionTurn(entryPointArray[j].entryPoints[k]);
			}
		}
	}

	public void Finish(int n)
	{
		sleeps[n] = false;
	}

	private EntryPoints _GetOffsets(int index)
	{
		return entryPointArray[index];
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
			EntryPoints entryPoints = _GetOffsets(i);
			for (int j = 0; j < entryPoints.entryPoints.Length; j++)
			{
				Vector3 vector2 = RevisionTurn(entryPoints.entryPoints[j]);
				if (!((vector2 - vector).sqrMagnitude > 0.2f))
				{
					sleeps[i] = true;
					RoutineParam routineParam = new RoutineParam();
					routineParam.sleepPoint = RevisionTurn(sleepPoints[i]);
					routineParam.entryPoint = vector2;
					routineParam.middlePoint = RevisionTurn(entryPoints.middlePoints[j]);
					routineParam.sitPoint = RevisionTurn(sitPoints[i]);
					routineParam.index = i;
					routineParam.minSleepTime = minSleepTime;
					routineParam.maxSleepTime = maxSleepTime;
					routineParam.sleepRate = sleepRate;
					return CreateParam(changeState, routineParam);
				}
			}
		}
		return null;
	}
}
