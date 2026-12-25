using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FrogSlide : DecopartsManager
{
	public enum MoveType
	{
		Running = 0,
		Walk = 1,
		Jump = 2,
		Slide = 3,
		Tumble = 4,
		WaitMove = 5,
		LawJump = 6
	}

	[Serializable]
	public class Route : ICloneable
	{
		public Vector3 p;

		public bool front;

		public MoveType moveType;

		public float slideSpeed;

		public float runningSpeed = 1f;

		public bool end;

		public bool reversePoint;

		public bool reverseSuccess;

		public bool reverseLR;

		public float charaRotate;

		public object Clone()
		{
			return MemberwiseClone();
		}
	}

	[Serializable]
	public class RoutineParam : ICloneable
	{
		public Route[] routes;

		public Route[] slide;

		public Route[] jumpPath1;

		public Route[] jumpPath2;

		public Route[] reverse;

		public Route[] reverse2;

		public int index;

		private static Route[] RoutesClone(Route[] routes)
		{
			Route[] array = new Route[routes.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = (Route)routes[i].Clone();
			}
			return array;
		}

		public object Clone()
		{
			RoutineParam routineParam = (RoutineParam)MemberwiseClone();
			routineParam.routes = RoutesClone(routes);
			routineParam.slide = RoutesClone(slide);
			routineParam.jumpPath1 = RoutesClone(jumpPath1);
			routineParam.jumpPath2 = RoutesClone(jumpPath2);
			routineParam.reverse = RoutesClone(reverse);
			routineParam.reverse2 = RoutesClone(reverse2);
			return routineParam;
		}
	}

	private bool busy;

	private int useCount;

	public Vector3 entryPoint;

	public float jumpSpeed = 7.2f;

	public float slideSpeed = 4.2f;

	public float endParsent = 30f;

	public float waitTimeOnTop = 0.5f;

	public Vector3 sitdownOffset;

	public float sitdownTime;

	public Vector3 tumbleOffset;

	public float tumbleTime;

	public int maxUseCount;

	public float reverseParsent = 100f;

	public float slideParsent = 85f;

	public float jumpPath1Parsent = 2.5f;

	public float jumpPath2Parsent = 2.5f;

	private List<bool> isUsingIndex = new List<bool>();

	public Vector3 baseOffset = new Vector3(-0.2f, -0.1f, 0.012f);

	public Vector3 baseOffset2 = new Vector3(0.2f, 0.1f, 0f);

	[SerializeField]
	public RoutineParam param;

	private bool semaphore;

	public override Vector3[] GetEntryPoints()
	{
		return new Vector3[1] { RevisionTurn(entryPoint) };
	}

	public override bool IsBusy()
	{
		return useCount >= maxUseCount;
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
		semaphore = false;
	}

	public void Finish()
	{
		useCount--;
		busy = false;
	}

	public void SetResetIsUsingIndex()
	{
		isUsingIndex.Clear();
	}

	public void SetNotUsingIndex(int index)
	{
		if (index < isUsingIndex.Count)
		{
			isUsingIndex[index] = false;
		}
	}

	private void _NormalizeRoutes(Route[] routes)
	{
		for (int i = 0; i < routes.Length; i++)
		{
			routes[i].p = TransformPoint(routes[i].p);
		}
	}

	protected override Param IsUsable(Character chara)
	{
		if (IsBusy())
		{
			return null;
		}
		Vector3 vector = chara.transform.localPosition - base.transform.localPosition;
		Vector3 vector2 = RevisionTurn(entryPoint);
		if ((vector2 - vector).sqrMagnitude > 0.2f)
		{
			return null;
		}
		RoutineParam routineParam = (RoutineParam)param.Clone();
		_NormalizeRoutes(routineParam.routes);
		_NormalizeRoutes(routineParam.slide);
		_NormalizeRoutes(routineParam.jumpPath1);
		_NormalizeRoutes(routineParam.jumpPath2);
		_NormalizeRoutes(routineParam.reverse);
		_NormalizeRoutes(routineParam.reverse2);
		useCount++;
		int num = -1;
		int count = isUsingIndex.Count;
		for (int i = 0; i < count; i++)
		{
			if (!isUsingIndex[i])
			{
				isUsingIndex[i] = true;
				num = i;
				break;
			}
		}
		if (num < 0)
		{
			isUsingIndex.Add(true);
			num = isUsingIndex.Count - 1;
		}
		routineParam.index = num;
		return CreateParam(CharacterState.Decoparts_FrogSlide, routineParam);
	}

	public bool TrySetSemaphore(bool flag = true)
	{
		if (!flag)
		{
			StartCoroutine("DelayReset");
			return true;
		}
		if (!semaphore)
		{
			semaphore = true;
			return true;
		}
		return false;
	}

	private IEnumerator DelayReset()
	{
		yield return new WaitForSeconds(2f);
		semaphore = false;
	}
}
