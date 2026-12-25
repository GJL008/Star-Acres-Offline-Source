using System;
using UnityEngine;

public class Kotatsu : DecopartsManager
{
	[Serializable]
	public class Route
	{
		public Vector3 sitStartPoint;

		public int sitPointIndex;
	}

	public enum ActionType
	{
		Sit = 0,
		Lay = 1,
		Sleep = 2
	}

	[Serializable]
	public class RoutineParam
	{
		public Vector3 entryPoint;

		public Vector3 sitStartPoint;

		public Vector3 sitPoint;

		public Vector3 sitEndPoint;

		public Vector3 lookPoint;

		public Vector3 layPoint;

		public Vector3 sleepPoint;

		public int index;

		public ActionType actionType;
	}

	[SerializeField]
	public Vector3[] entryPoints;

	[SerializeField]
	public Route[] routes;

	[SerializeField]
	public Vector3[] sitPoints;

	[SerializeField]
	public Vector3[] sitEndPoints;

	[SerializeField]
	public Vector3[] sitLookPoints;

	[SerializeField]
	public Vector3[] sleepPoints;

	[SerializeField]
	public Vector3[] layPoints;

	[SerializeField]
	public float sittingTime = 0.6f;

	[SerializeField]
	public float minSitTime = 20f;

	[SerializeField]
	public float maxSitTime = 40f;

	[SerializeField]
	public float layParsent = 0.2f;

	[SerializeField]
	public float sleepParsent = 0.2f;

	[SerializeField]
	public GameObject onObjectR;

	[SerializeField]
	public GameObject onObjectL;

	[SerializeField]
	public GameObject offObjectR;

	[SerializeField]
	public GameObject offObjectL;

	private int busyBit;

	private int allBusy;

	public override Vector3[] GetEntryPoints()
	{
		return RevisionTurn(entryPoints);
	}

	public override bool IsBusy()
	{
		return busyBit != 0;
	}

	public override bool IsAllBusy()
	{
		return busyBit == allBusy;
	}

	public override bool IsPlayingAnimation()
	{
		return false;
	}

	public override bool IsBusyByEntryPoint(int entryPointIndex)
	{
		return ((1 << routes[entryPointIndex].sitPointIndex) & busyBit) != 0;
	}

	public override bool IsAnimationEnable()
	{
		return !IsBusy();
	}

	public void IsIntoKotatsu(bool isOn, bool isRight)
	{
		if (isOn)
		{
			if (isRight)
			{
				onObjectR.SetActive(true);
				offObjectR.SetActive(false);
			}
			else
			{
				onObjectL.SetActive(true);
				offObjectL.SetActive(false);
			}
		}
		else if (isRight)
		{
			onObjectR.SetActive(false);
			offObjectR.SetActive(true);
		}
		else
		{
			onObjectL.SetActive(false);
			offObjectL.SetActive(true);
		}
	}

	public void AllResetKotatsu()
	{
		onObjectR.SetActive(false);
		onObjectL.SetActive(false);
		offObjectR.SetActive(true);
		offObjectL.SetActive(true);
	}

	protected override void Awake()
	{
		base.Awake();
		allBusy = (1 << sitPoints.Length) - 1;
	}

	public void Finish(RoutineParam param)
	{
		busyBit &= ~(1 << param.index);
		int num = 0;
		for (int i = 0; i < entryPoints.Length; i++)
		{
			if (!IsBusyByEntryPoint(i))
			{
				num++;
			}
		}
		if (num == entryPoints.Length)
		{
			AllResetKotatsu();
		}
	}

	protected override Param IsUsable(Character chara)
	{
		Vector3 vector = RevisionTurn(chara.transform.localPosition - base.transform.localPosition);
		for (int i = 0; i < entryPoints.Length; i++)
		{
			Vector3 vector2 = entryPoints[i];
			if ((vector2 - vector).sqrMagnitude > 0.2f)
			{
				continue;
			}
			Route route = routes[i];
			int num = 1 << route.sitPointIndex;
			if ((busyBit & num) == 0)
			{
				busyBit |= num;
				RoutineParam routineParam = new RoutineParam();
				routineParam.entryPoint = TransformPoint(vector2);
				routineParam.sitStartPoint = TransformPoint(route.sitStartPoint);
				routineParam.sitPoint = TransformPoint(sitPoints[route.sitPointIndex]);
				routineParam.lookPoint = TransformPoint(sitLookPoints[route.sitPointIndex]);
				routineParam.sitEndPoint = TransformPoint(sitEndPoints[route.sitPointIndex]);
				routineParam.layPoint = TransformPoint(layPoints[route.sitPointIndex]);
				routineParam.sleepPoint = TransformPoint(sleepPoints[route.sitPointIndex]);
				routineParam.index = route.sitPointIndex;
				float value = UnityEngine.Random.value;
				if (value < layParsent && (routineParam.index == 0 || routineParam.index == 3))
				{
					routineParam.actionType = ActionType.Lay;
				}
				else if (value < layParsent + sleepParsent && (routineParam.index == 0 || routineParam.index == 3))
				{
					routineParam.actionType = ActionType.Sleep;
				}
				else
				{
					routineParam.actionType = ActionType.Sit;
				}
				return CreateParam(CharacterState.Decoparts_Kotatsu, routineParam);
			}
		}
		return null;
	}
}
