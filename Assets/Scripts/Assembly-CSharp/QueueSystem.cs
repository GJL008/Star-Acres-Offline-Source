using System;
using System.Linq;
using UnityEngine;

public class QueueSystem : MonoBehaviour
{
	public class RoutineParam
	{
		public int waitPointIndex;

		public QueueSystem queueSystem;
	}

	private ObjectManager objManager;

	private DecopartsManager decoparts;

	[SerializeField]
	public float minCheckInterval = 0.1f;

	[SerializeField]
	public float maxCheckInterval = 0.5f;

	[SerializeField]
	public float minSleepTime = 5f;

	[SerializeField]
	public float maxSleepTime = 10f;

	[SerializeField]
	public float actionInterval = 1.5f;

	[SerializeField]
	public float minLookAround = 3f;

	[SerializeField]
	public float maxLookAround = 5f;

	[SerializeField]
	public int sleepParsent = 30;

	[SerializeField]
	public int lookAroundParsent = 10;

	[SerializeField]
	public int lookToDecoparts;

	[SerializeField]
	public int turnParsent;

	[SerializeField]
	public int danceParsent;

	[SerializeField]
	public int skippedParsentOnSkippable = 30;

	[SerializeField]
	public int wakeupParsentOnSkippable = 30;

	[SerializeField]
	public bool fixedSleepDirection;

	[SerializeField]
	public bool sleepDirection;

	[SerializeField]
	public float acceptInterval = 0.8f;

	private float acceptIntervalTimer;

	[SerializeField]
	public Vector3 entryPoint;

	[SerializeField]
	public Vector3[] shortCutPoints;

	[SerializeField]
	public Vector3[] waitPoints;

	private CharacterState_Decoparts_QueueSystem[] charas;

	[SerializeField]
	public CharacterState transitionState;

	private void Awake()
	{
		charas = new CharacterState_Decoparts_QueueSystem[waitPoints.Length];
		objManager = GetComponent<ObjectManager>();
		decoparts = GetComponent<DecopartsManager>();
	}

	public bool TryAccept()
	{
		if (acceptIntervalTimer > 0f)
		{
			return false;
		}
		acceptIntervalTimer = acceptInterval;
		return true;
	}

	private void Update()
	{
		if (acceptIntervalTimer > 0f)
		{
			acceptIntervalTimer -= Time.deltaTime;
		}
	}

	public bool IsSleepingPrevChara(CharacterState_Decoparts_QueueSystem chara)
	{
		int num = chara.WaitPointIndex + 1;
		if (charas.Length <= num || charas[num] == null)
		{
			return false;
		}
		return charas[num].Sleeping;
	}

	public void WalkupPrevChara(CharacterState_Decoparts_QueueSystem chara)
	{
		charas[chara.WaitPointIndex + 1].WakeUp();
	}

	public bool IsWaited(int index)
	{
		return charas[index] != null;
	}

	public Vector3 GetWaitPointPosition(CharacterState_Decoparts_QueueSystem chara)
	{
		return decoparts.TransformPoint(waitPoints[chara.WaitPointIndex]);
	}

	public Vector3 GetNextWaitPointPosition(CharacterState_Decoparts_QueueSystem chara)
	{
		int num = NextWaitPoint(chara.WaitPointIndex);
		return decoparts.TransformPoint(waitPoints[num]);
	}

	public Vector3 GetPrevWaitPointPosition(CharacterState_Decoparts_QueueSystem chara)
	{
		int num = PrevWaitPoint(chara.WaitPointIndex);
		return decoparts.TransformPoint(waitPoints[num]);
	}

	public Vector3 GetSkipPointPosition(CharacterState_Decoparts_QueueSystem chara)
	{
		return decoparts.TransformPoint(shortCutPoints[chara.WaitPointIndex]);
	}

	public void WalkupNextChara(CharacterState_Decoparts_QueueSystem chara)
	{
		int num = NextWaitPoint(chara.WaitPointIndex);
		CharacterState_Decoparts_QueueSystem characterState_Decoparts_QueueSystem = charas[num];
		if (characterState_Decoparts_QueueSystem != null)
		{
			characterState_Decoparts_QueueSystem.WakeUp();
		}
	}

	public CharacterState_Decoparts_QueueSystem GetNextChara(CharacterState_Decoparts_QueueSystem chara)
	{
		int waitPointIndex = chara.WaitPointIndex;
		if (waitPointIndex <= 0)
		{
			return null;
		}
		return charas[waitPointIndex - 1];
	}

	public void MoveNextWaitPoint(CharacterState_Decoparts_QueueSystem chara)
	{
		charas[chara.WaitPointIndex--] = null;
		charas[chara.WaitPointIndex] = chara;
	}

	public void ReleaseWaitPointSafe(CharacterState_Decoparts_QueueSystem chara)
	{
		if (chara != null)
		{
			int waitPointIndex = chara.WaitPointIndex;
			if (charas[waitPointIndex] == chara)
			{
				charas[waitPointIndex] = null;
			}
		}
	}

	public bool IsTop(CharacterState_Decoparts_QueueSystem chara)
	{
		return chara.WaitPointIndex == 0;
	}

	public int NextWaitPoint(int index)
	{
		return index - 1;
	}

	public int PrevWaitPoint(int index)
	{
		return index + 1;
	}

	public bool IsSkippable(CharacterState_Decoparts_QueueSystem chara)
	{
		int waitPointIndex = chara.WaitPointIndex;
		if (waitPointIndex <= 1)
		{
			return false;
		}
		CharacterState_Decoparts_QueueSystem characterState_Decoparts_QueueSystem = charas[waitPointIndex - 1];
		if (characterState_Decoparts_QueueSystem == null)
		{
			return false;
		}
		return characterState_Decoparts_QueueSystem.Sleeping && charas[waitPointIndex - 2] == null;
	}

	public void SkipWaitPoint(CharacterState_Decoparts_QueueSystem chara)
	{
		charas[chara.WaitPointIndex] = null;
		charas[chara.WaitPointIndex - 1].BeSkiped = true;
		chara.WaitPointIndex -= 2;
		charas[chara.WaitPointIndex] = chara;
	}

	public bool Assign(CharacterState_Decoparts_QueueSystem chara, RoutineParam param)
	{
		chara.WaitPointIndex = param.waitPointIndex;
		if (charas[chara.WaitPointIndex] != null)
		{
			return false;
		}
		charas[chara.WaitPointIndex] = chara;
		return true;
	}

	public DecopartsManager.Param IsUsable(Character chara)
	{
		Vector3 vector = RevisionTurn(chara.transform.localPosition - base.transform.localPosition);
		for (int i = 0; i < waitPoints.Length; i++)
		{
			if (charas[i] == null)
			{
				Vector3 vector2 = waitPoints[i];
				if (!((vector2 - vector).sqrMagnitude > 0.1f))
				{
					RoutineParam routineParam = new RoutineParam();
					routineParam.waitPointIndex = i;
					routineParam.queueSystem = this;
					return new DecopartsManager.Param(decoparts, routineParam, CharacterState.Decoparts_QueueSystem);
				}
			}
		}
		return null;
	}

	public Vector3[] GetEntryPoints()
	{
		return RevisionTurn(waitPoints);
	}

	public bool Any()
	{
		return charas.Any((CharacterState_Decoparts_QueueSystem c) => c != null);
	}

	public bool IsBusyByEntryPoint(int entryPointIndex)
	{
		return charas[entryPointIndex] != null;
	}

	public bool IsTurned()
	{
		return objManager != null && objManager.TurnFlag;
	}

	public Vector3 RevisionTurn(Vector3 p)
	{
		if (!IsTurned())
		{
			return p;
		}
		p.x = 0f - p.x;
		return p;
	}

	public Vector3[] RevisionTurn(Vector3[] p)
	{
		return Array.ConvertAll(p, RevisionTurn);
	}
}
