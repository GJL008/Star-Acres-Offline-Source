using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class DeptFerris : DecopartsManager
{
	[Serializable]
	public class WaitInfo
	{
		public int ratio;

		public Vector3[] points;
	}

	public enum ActionType
	{
		Glad = 0,
		Turn = 1,
		Move = 2,
		Sit = 3
	}

	[Serializable]
	public class Action
	{
		public int ratio;

		public ActionType type;
	}

	[Serializable]
	public class RoutineParam
	{
		public Vector3 entryPoint;

		public Vector3 sitStartPoint;

		public int index;
	}

	[Serializable]
	public class ExitInfo
	{
		public bool front;

		public bool left;

		public int minAngle;

		public int maxAngle;

		public Vector3[] exitPoints;
	}

	private QueueSystem queue;

	public float waitActionInterval = 1.5f;

	public int minWaitTime = 3;

	public int maxWaitTime = 5;

	public Vector3[] returnPath;

	public float actionIntervalOnGondola = 1f;

	public WaitInfo[] waitInfos;

	public bool acceptable;

	[SerializeField]
	private float angularSpeed = 30f;

	private float angle;

	private DeptFerrisView deptFerrisView;

	private DeptFerrisGondola[] gondolas;

	[SerializeField]
	public Vector3[] pointsOnGondora;

	[SerializeField]
	public Character.DIRECTION[] sitDirection;

	[SerializeField]
	public Vector3 sitdownOffset;

	[SerializeField]
	public float minSitTime = 10f;

	[SerializeField]
	public float maxSitTime = 20f;

	private WaitInfo currentWaitInfo;

	private List<CharacterState_Decoparts_DeptFerris> waitChara = new List<CharacterState_Decoparts_DeptFerris>();

	private long waitLimitTime;

	[SerializeField]
	private float minGetOnAngle = -100f;

	[SerializeField]
	private float maxGetOnAngle = -90f;

	[SerializeField]
	private float minGetOffAngle = 260f;

	[SerializeField]
	private float maxGetOffAngle = 265f;

	[SerializeField]
	public Action[] actions;

	private bool onChara;

	[SerializeField]
	public ExitInfo[] exitInfos;

	[SerializeField]
	public int[] lapRatio;

	public bool ExistGladChara { get; private set; }

	public override Vector3[] GetEntryPoints()
	{
		return queue.GetEntryPoints();
	}

	public override bool IsBusyByEntryPoint(int entryPointIndex)
	{
		return queue.IsBusyByEntryPoint(entryPointIndex);
	}

	public override bool UsedQueueSystem()
	{
		return true;
	}

	protected override Param IsUsable(Character chara)
	{
		return queue.IsUsable(chara);
	}

	public override bool AcceptableFromQueue()
	{
		return acceptable;
	}

	public override bool IsBusy()
	{
		return false;
	}

	public override bool IsAllBusy()
	{
		return false;
	}

	public override bool IsPlayingAnimation()
	{
		return false;
	}

	public override bool IsAnimationEnable()
	{
		return !onChara;
	}

	public Vector3[] GetReturnPath()
	{
		return TransformPoint(returnPath);
	}

	protected override void Awake()
	{
		base.Awake();
		queue = GetComponent<QueueSystem>();
		deptFerrisView = GetComponent<DeptFerrisView>();
	}

	private void Start()
	{
		gondolas = deptFerrisView.GetGondolas();
		StartCoroutine(Routine());
	}

	public bool Accept(CharacterState_Decoparts_DeptFerris chara, out Vector3 waitPosition)
	{
		if (currentWaitInfo == null || waitChara.Count >= currentWaitInfo.points.Length)
		{
			waitPosition = Vector3.zero;
			return false;
		}
		waitPosition = TransformPoint(currentWaitInfo.points[waitChara.Count]);
		waitChara.Add(chara);
		waitLimitTime = GameController.GetAfterTime(UnityEngine.Random.Range(minWaitTime, maxWaitTime));
		return true;
	}

	public void CancelGetOn(CharacterState_Decoparts_DeptFerris chara)
	{
		waitChara.Remove(chara);
	}

	public CharacterState_Decoparts_DeptFerris[] GetOtherWaitChara(CharacterState_Decoparts_DeptFerris chara)
	{
		return waitChara.Where((CharacterState_Decoparts_DeptFerris c) => c != chara).ToArray();
	}

	public bool EnabledGetOff(DeptFerrisGondola gondola)
	{
		if (gondola == null)
		{
			return true;
		}
		float num = gondola.Angle;
		return minGetOffAngle <= num && num <= maxGetOffAngle;
	}

	private DeptFerrisGondola _GetEmptyGondola()
	{
		DeptFerrisGondola[] array = gondolas;
		foreach (DeptFerrisGondola deptFerrisGondola in array)
		{
			if (deptFerrisGondola.IsEmpty())
			{
				float num = deptFerrisGondola.Angle;
				if (!(num < minGetOnAngle) && !(maxGetOnAngle < num))
				{
					return deptFerrisGondola;
				}
			}
		}
		return null;
	}

	private IEnumerator Routine()
	{
		while (true)
		{
			int total = 0;
			WaitInfo[] array = waitInfos;
			foreach (WaitInfo info in array)
			{
				total += info.ratio;
			}
			int random = UnityEngine.Random.Range(0, total);
			for (int j = 0; j < waitInfos.Length; j++)
			{
				if (random < waitInfos[j].ratio)
				{
					currentWaitInfo = waitInfos[j];
					break;
				}
				random -= waitInfos[j].ratio;
			}
			acceptable = true;
			while (waitChara.Count == 0 || (waitChara.Count < currentWaitInfo.points.Length && GameController.GetNowTime() < waitLimitTime))
			{
				yield return null;
			}
			acceptable = false;
			DeptFerrisGondola gondola = null;
			while (true)
			{
				DeptFerrisGondola deptFerrisGondola;
				gondola = (deptFerrisGondola = _GetEmptyGondola());
				if (!(deptFerrisGondola == null) || waitChara.Count <= 0)
				{
					break;
				}
				yield return null;
			}
			if (waitChara.Count <= 0)
			{
				continue;
			}
			int finishedGetOn = 0;
			gondola.SetGetOffLaps(_GetRandomLaps());
			foreach (CharacterState_Decoparts_DeptFerris chara in waitChara)
			{
				chara.GetOn(gondola, () =>
				{
					finishedGetOn++;
				});
			}
			while (finishedGetOn < waitChara.Count)
			{
				yield return null;
			}
			waitChara.Clear();
		}
	}

	protected override void Update()
	{
		base.Update();
		if (!objManager.IsFixed())
		{
			ExistGladChara = false;
			onChara = false;
			deptFerrisView.SetRotate(angle);
			return;
		}
		bool flag = false;
		DeptFerrisGondola[] array = gondolas;
		foreach (DeptFerrisGondola deptFerrisGondola in array)
		{
			flag |= deptFerrisGondola.ExistGladChara;
			if (flag)
			{
				break;
			}
		}
		ExistGladChara = flag;
		bool flag2 = false;
		DeptFerrisGondola[] array2 = gondolas;
		foreach (DeptFerrisGondola deptFerrisGondola2 in array2)
		{
			flag2 |= deptFerrisGondola2.OnChara;
			if (flag2)
			{
				break;
			}
		}
		onChara = flag2;
		angle += angularSpeed * Time.deltaTime;
		angle %= 360f;
		deptFerrisView.SetRotate(angle);
	}

	public ExitInfo GetExitPoints(DeptFerrisGondola gondola)
	{
		int num = (int)gondola.Angle % 360;
		ExitInfo[] array = exitInfos;
		foreach (ExitInfo exitInfo in array)
		{
			if (exitInfo.minAngle <= num && num <= exitInfo.maxAngle)
			{
				return exitInfo;
			}
		}
		return null;
	}

	private int _GetRandomLaps()
	{
		int num = 0;
		int[] array = lapRatio;
		foreach (int num2 in array)
		{
			num += num2;
		}
		int num3 = UnityEngine.Random.Range(0, num);
		int j;
		for (j = 0; j < lapRatio.Length && num3 >= lapRatio[j]; j++)
		{
			num3 -= lapRatio[j];
		}
		return j + 1;
	}
}
