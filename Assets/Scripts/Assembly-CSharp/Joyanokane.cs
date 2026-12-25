using UnityEngine;

public class Joyanokane : DecopartsManager
{
	public class RoutineParam
	{
		public Vector3 entryPoint;

		public Vector3 middlePoint;

		public Vector3 actionPoint;

		public int useFlag;
	}

	[SerializeField]
	private bool simultaneousUse;

	[SerializeField]
	public Vector3[] entryPoints;

	[SerializeField]
	public Vector3[] middlePoints;

	[SerializeField]
	public Vector3[] actionPoints;

	[SerializeField]
	public Animation[] animations;

	private int used;

	[SerializeField]
	private CharacterState changeState = CharacterState.Decoparts_Joyanokane;

	private QueueSystem queue;

	private bool acceptable = true;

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
		bool flag = acceptable && !_Full();
		if (flag)
		{
			acceptable = false;
		}
		return flag;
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

	protected override void Awake()
	{
		base.Awake();
		queue = GetComponent<QueueSystem>();
		used = 0;
		acceptable = true;
	}

	public void Finish(int useFlag)
	{
		acceptable = true;
		used &= ~useFlag;
	}

	private bool _Full()
	{
		return used != 0;
	}

	public void PlayAnimationSync()
	{
		for (int i = 0; i < animations.Length; i++)
		{
			string text = animations[i].clip.name;
			if (IsTurned())
			{
				text += "___turn";
			}
			animations[i].Play(text);
		}
	}

	public void PlayPreAnimationSync()
	{
		for (int i = 0; i < animations.Length; i++)
		{
			string text = animations[i].clip.name;
			text = "pre_" + text;
			if (IsTurned())
			{
				text += "___turn";
			}
			animations[i].Stop(text);
			animations[i].Play(text);
		}
	}

	public RoutineParam Assign(Character chara)
	{
		RoutineParam routineParam = new RoutineParam();
		int num = 0;
		int num2 = 1 << num;
		used |= num2;
		routineParam.entryPoint = RevisionTurn(middlePoints[num]);
		routineParam.middlePoint = RevisionTurn(middlePoints[num]);
		routineParam.actionPoint = RevisionTurn(actionPoints[num]);
		routineParam.useFlag = num2;
		return routineParam;
	}
}
