using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FrogPond : DecopartsManager
{
	public enum ActionType
	{
		Sit = 0,
		Stand = 1
	}

	public class RoutineParam
	{
		public Vector3 entryPoint;

		public Vector3 watchingPoint;

		public Vector3 exitPoint;

		public Vector3 lookPoint;

		public ActionType actionType;

		public float watchTime;

		public int useFlag;
	}

	[SerializeField]
	private bool simultaneousUse;

	[SerializeField]
	private Vector3[] entryPoint;

	[SerializeField]
	private Vector3[] watchingPoint;

	[SerializeField]
	private Vector3[] exitPoint;

	[SerializeField]
	private Vector3 lookPoint;

	[SerializeField]
	private float WatchMaxTime = 10f;

	[SerializeField]
	private float WatchMinTime = 30f;

	[SerializeField]
	private float SitRate = 50f;

	[SerializeField]
	private float StandRate = 50f;

	[SerializeField]
	private SoundManager.SE frogSound;

	[SerializeField]
	private CharacterState changeState = CharacterState.Decoparts_FrogPond;

	[SerializeField]
	private GameObject[] Frogs;

	[SerializeField]
	private Renderer FrogRenderer;

	private List<bool> entry = new List<bool>();

	private int used;

	public override Vector3[] GetEntryPoints()
	{
		return RevisionTurn(entryPoint);
	}

	public override bool IsBusy()
	{
		return used != 0;
	}

	public override bool IsAllBusy()
	{
		return (!simultaneousUse && used != 0) || (simultaneousUse && used == (1 << entryPoint.Length) - 1);
	}

	public override bool IsBusyByEntryPoint(int entryPointIndex)
	{
		if (simultaneousUse)
		{
			return ((1 << entryPointIndex) & used) != 0;
		}
		return used != 0;
	}

	public override bool IsPlayingAnimation()
	{
		return IsAllBusy();
	}

	public void Finish(int useFlag)
	{
		used &= ~useFlag;
		if (used == 0)
		{
			AllFrogClose();
		}
	}

	protected override void Awake()
	{
		base.Awake();
		used = 0;
	}

	protected override Param IsUsable(Character chara)
	{
		if (!simultaneousUse && used != 0)
		{
			return null;
		}
		Vector3 vector = chara.transform.localPosition - base.transform.localPosition;
		for (int i = 0; i < entryPoint.Length; i++)
		{
			Vector3 vector2 = GetEntryPoints()[i];
			Vector3 vector3 = RevisionTurn(watchingPoint[i]);
			Vector3 vector4 = RevisionTurn(exitPoint[i]);
			Vector3 vector5 = RevisionTurn(lookPoint);
			int num = 1 << i;
			if ((num & used) == 0 && !((vector2 - vector).sqrMagnitude > 0.2f))
			{
				if (!IsBusy())
				{
					used |= num;
					StartCoroutine(_DecopartsAction());
				}
				else
				{
					used |= num;
				}
				RoutineParam routineParam = new RoutineParam();
				routineParam.entryPoint = vector2;
				routineParam.watchingPoint = vector3;
				routineParam.exitPoint = vector4;
				routineParam.lookPoint = vector5;
				routineParam.watchTime = Random.Range(WatchMinTime, WatchMaxTime);
				if (Random.Range(0f, SitRate + StandRate) <= SitRate)
				{
					routineParam.actionType = ActionType.Sit;
				}
				else
				{
					routineParam.actionType = ActionType.Stand;
				}
				routineParam.useFlag = num;
				return CreateParam(changeState, routineParam);
			}
		}
		return null;
	}

	public bool IsAnimating()
	{
		return GetComponent<Animation>().isPlaying;
	}

	private IEnumerator _DecopartsAction()
	{
		int SingingCount = 0;
		int SingMax = 1;
		bool[] IsOpenFrog = new bool[Frogs.Length];
		int SingFrogIndex = Random.Range(0, Frogs.Length);
		for (int i = 0; i < Frogs.Length; i++)
		{
			if (i == SingFrogIndex)
			{
				IsOpenFrog[i] = true;
			}
			else
			{
				IsOpenFrog[i] = Random.Range(0, 2) == 1;
			}
		}
		float FrogCloseTime = 0.4f;
		float FrogOpenTime = 0.8f;
		float FrogDiffTime = 0f;
		bool IsOpenTime = false;
		while (IsBusy())
		{
			if (IsOpenTime)
			{
				if (FrogDiffTime >= FrogOpenTime)
				{
					FrogDiffTime = 0f;
					FrogCloseTime = Random.Range(0.35f, 0.45f);
					IsOpenTime = false;
					for (int j = 0; j < Frogs.Length; j++)
					{
						FrogChangeOpen(j, false);
					}
					SingingCount++;
				}
			}
			else if (FrogDiffTime >= FrogCloseTime)
			{
				FrogDiffTime = 0f;
				FrogOpenTime = Random.Range(0.75f, 0.85f);
				IsOpenTime = true;
				for (int k = 0; k < Frogs.Length; k++)
				{
					if (IsOpenFrog[k])
					{
						if (k == SingFrogIndex && FrogRenderer != null && FrogRenderer.isVisible)
						{
							EL_Singleton<SoundManager>.GetInstance().Play(frogSound);
						}
						FrogChangeOpen(k, true);
					}
				}
			}
			FrogDiffTime += Time.deltaTime;
			if (SingingCount >= SingMax)
			{
				SingingCount = 0;
				SingFrogIndex = Random.Range(0, Frogs.Length);
				for (int l = 0; l < Frogs.Length; l++)
				{
					if (l == SingFrogIndex)
					{
						IsOpenFrog[l] = true;
					}
					else
					{
						IsOpenFrog[l] = Random.Range(0, 2) == 1;
					}
				}
			}
			yield return null;
		}
		AllFrogClose();
	}

	private void FrogChangeOpen(int index, bool isOpen)
	{
		Frogs[index].transform.Find("open").gameObject.SetActive(isOpen);
		Frogs[index].transform.Find("close").gameObject.SetActive(!isOpen);
	}

	private void AllFrogClose()
	{
		for (int i = 0; i < Frogs.Length; i++)
		{
			FrogChangeOpen(i, false);
		}
	}
}
