using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Ferris : DecopartsManager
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

	private FerrisView ferrisView;

	private FerrisGondola[] gondolas;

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

	private List<CharacterState_Decoparts_Ferris> waitChara = new List<CharacterState_Decoparts_Ferris>();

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
		ferrisView = GetComponent<FerrisView>();
	}

	private void Start()
	{
		gondolas = ferrisView.GetGondolas();
		StartCoroutine(Routine());
	}

	public bool Accept(CharacterState_Decoparts_Ferris chara, out Vector3 waitPosition)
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

	public void CancelGetOn(CharacterState_Decoparts_Ferris chara)
	{
		waitChara.Remove(chara);
	}

	public CharacterState_Decoparts_Ferris[] GetOtherWaitChara(CharacterState_Decoparts_Ferris chara)
	{
		return waitChara.Where((CharacterState_Decoparts_Ferris c) => c != chara).ToArray();
	}

	public bool EnabledGetOff(FerrisGondola gondola)
	{
		if (gondola == null)
		{
			return true;
		}
		float num = gondola.Angle;
		return minGetOffAngle <= num && num <= maxGetOffAngle;
	}

	private FerrisGondola _GetEmptyGondola()
	{
		FerrisGondola[] array = gondolas;
		foreach (FerrisGondola ferrisGondola in array)
		{
			if (ferrisGondola.IsEmpty())
			{
				float num = ferrisGondola.Angle;
				if (!(num < minGetOnAngle) && !(maxGetOnAngle < num))
				{
					return ferrisGondola;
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
			FerrisGondola gondola = null;
			while (true)
			{
				FerrisGondola ferrisGondola;
				gondola = (ferrisGondola = _GetEmptyGondola());
				if (!(ferrisGondola == null) || waitChara.Count <= 0)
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
			foreach (CharacterState_Decoparts_Ferris chara in waitChara)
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
			ferrisView.SetRotate(angle);
			return;
		}
		bool flag = false;
		FerrisGondola[] array = gondolas;
		foreach (FerrisGondola ferrisGondola in array)
		{
			flag |= ferrisGondola.ExistGladChara;
			if (flag)
			{
				break;
			}
		}
		ExistGladChara = flag;
		bool flag2 = false;
		FerrisGondola[] array2 = gondolas;
		foreach (FerrisGondola ferrisGondola2 in array2)
		{
			flag2 |= ferrisGondola2.OnChara;
			if (flag2)
			{
				break;
			}
		}
		onChara = flag2;
		angle += angularSpeed * Time.deltaTime;
		angle %= 360f;
		ferrisView.SetRotate(angle);
	}

	public ExitInfo GetExitPoints(FerrisGondola gondola)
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
