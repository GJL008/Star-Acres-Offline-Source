using System;
using System.Collections.Generic;
using UnityEngine;

public class BalancoDouble : DecopartsManager
{
	public enum CharaState
	{
		NONE = 0,
		WAIT = 1,
		RUN = 2
	}

	private class PartnerState
	{
		public CharacterState_Decoparts_BalancoDouble partner;

		public CharaState state;
	}

	[Serializable]
	public class RoutineParam : ICloneable
	{
		public int useMask;

		public int characterIndex;

		public bool isSleepingMode;

		public Vector3 entryPoint;

		public List<ThreshouldAction> threshouldActions;

		public Vector3 sitStartPoint;

		public Vector3 sitPoint;

		public float sitTime;

		public float maxWaitTimeSec;

		public float waitActionInterval;

		public object Clone()
		{
			RoutineParam routineParam = (RoutineParam)MemberwiseClone();
			RoutineParam routineParam2 = new RoutineParam();
			routineParam2.entryPoint = routineParam.entryPoint;
			routineParam2.threshouldActions = new List<ThreshouldAction>();
			for (int i = 0; i < routineParam.threshouldActions.Count; i++)
			{
				ThreshouldAction threshouldAction = new ThreshouldAction();
				threshouldAction.point = routineParam.threshouldActions[i].point;
				threshouldAction.anime = routineParam.threshouldActions[i].anime;
				routineParam2.threshouldActions.Add(threshouldAction);
			}
			routineParam2.sitStartPoint = routineParam.sitStartPoint;
			routineParam2.sitPoint = routineParam.sitPoint;
			routineParam2.sitTime = routineParam.sitTime;
			routineParam2.useMask = routineParam.useMask;
			routineParam2.characterIndex = routineParam.characterIndex;
			routineParam2.isSleepingMode = routineParam.isSleepingMode;
			routineParam2.maxWaitTimeSec = routineParam.maxWaitTimeSec;
			routineParam2.waitActionInterval = routineParam.waitActionInterval;
			return routineParam2;
		}
	}

	[Serializable]
	public class ThreshouldAction
	{
		public Vector3 point;

		public CharaAnime anime;
	}

	private const int MAX_NYANKO_COUNT = 2;

	private int m_UseMask;

	private bool m_IsSleeping;

	private List<PartnerState> m_AssignedCharacter = new List<PartnerState>();

	[SerializeField]
	private bool m_IsHeartAnimationEnable;

	[SerializeField]
	private Animation m_HeartAnimation;

	public BalancoViewDouble view;

	[SerializeField]
	private TapSound m_actionSound;

	[SerializeField]
	public RoutineParam[] param;

	[SerializeField]
	public float timeScale = 0.5f;

	[SerializeField]
	public float angularForce = 0.1f;

	[SerializeField]
	public float maxAngularSpeed = 20f;

	[SerializeField]
	public float startAngularSpeed = 60f;

	[SerializeField]
	public float acceleForceMultipier = 3f;

	[SerializeField]
	public float deceleForceMultipier = 2f;

	[SerializeField]
	public float minSwingTime = 1f;

	[SerializeField]
	public float maxSwingTime = 3f;

	[SerializeField]
	public float exitAngularSpeed = 5f;

	[SerializeField]
	public float exitAngular = 3f;

	[SerializeField]
	public float flyKickAngle = -30f;

	[SerializeField]
	public float flyLimitAngularSpeed = 200f;

	[SerializeField]
	public float flyCharaRotateReivion = 20f;

	[SerializeField]
	public float jumpDecelerate;

	[SerializeField]
	public Vector3 situpOffset;

	[SerializeField]
	public float flySpeed;

	[SerializeField]
	public float minFlyLength = 2f;

	[SerializeField]
	public float maxFlyLength = 4f;

	[SerializeField]
	public float jumpHeightCoeff = 1.2f;

	[SerializeField]
	public float flyPersent = 70f;

	[SerializeField]
	public float tapCoeff = 1.5f;

	private bool deceleate;

	private float angle;

	private float angularSpeed;

	private event Action onStop;

	public void PlayRandomSE()
	{
		if (m_actionSound != null)
		{
			m_actionSound.PlayForceRandomSE();
		}
	}

	protected override void Awake()
	{
		base.Awake();
		m_UseMask = 0;
		m_IsSleeping = false;
		view = GetComponent<BalancoViewDouble>();
		for (int i = 0; i < 2; i++)
		{
			m_AssignedCharacter.Add(new PartnerState());
		}
	}

	public void Finish(int useMask, int index)
	{
		m_UseMask &= ~useMask;
		if (m_UseMask == 0)
		{
			m_IsSleeping = false;
		}
		m_AssignedCharacter[index].partner = null;
		m_AssignedCharacter[index].state = CharaState.NONE;
	}

	public override Vector3[] GetEntryPoints()
	{
		Vector3[] p = new Vector3[2]
		{
			param[0].entryPoint,
			param[1].entryPoint
		};
		return RevisionTurn(p);
	}

	public override bool IsBusy()
	{
		return m_UseMask != 0;
	}

	public override bool IsAllBusy()
	{
		int num = 3;
		return (m_UseMask & num) == num || m_IsSleeping;
	}

	public override bool IsBusyByEntryPoint(int entryPointIndex)
	{
		return (m_UseMask & (1 << entryPointIndex)) != 0;
	}

	public override bool IsPlayingAnimation()
	{
		return IsAllBusy();
	}

	public void Assign(CharacterState_Decoparts_BalancoDouble chara, RoutineParam param)
	{
		m_AssignedCharacter[param.characterIndex].partner = chara;
		m_AssignedCharacter[param.characterIndex].state = CharaState.WAIT;
	}

	public void SetRunMode(RoutineParam param)
	{
		if (m_AssignedCharacter[param.characterIndex].partner != null)
		{
			m_AssignedCharacter[param.characterIndex].state = CharaState.RUN;
		}
	}

	public CharaState GetPartnerState(RoutineParam param)
	{
		if (m_AssignedCharacter[param.characterIndex].partner == null)
		{
			return CharaState.NONE;
		}
		return m_AssignedCharacter[param.characterIndex].state;
	}

	public CharacterState_Decoparts_BalancoDouble GetPartner(RoutineParam param)
	{
		return m_AssignedCharacter[1 - param.characterIndex].partner;
	}

	private bool IsRunning()
	{
		foreach (PartnerState item in m_AssignedCharacter)
		{
			if (item.state == CharaState.RUN)
			{
				return true;
			}
		}
		return false;
	}

	public void RequestHeartAnimation()
	{
		if (m_IsHeartAnimationEnable && m_HeartAnimation != null && !m_HeartAnimation.isPlaying)
		{
			m_HeartAnimation.Play();
		}
	}

	protected override Param IsUsable(Character chara)
	{
		Vector3 vector = chara.transform.localPosition - base.transform.localPosition;
		for (int i = 0; i < param.Length; i++)
		{
			if (m_IsSleeping || IsBusyByEntryPoint(i) || IsRunning())
			{
				continue;
			}
			Vector3 vector2 = RevisionTurn(param[i].entryPoint);
			if (!((vector2 - vector).sqrMagnitude > 0.2f))
			{
				bool flag = false;
				if (i == 0 && !IsBusy())
				{
					flag = 80 < UnityEngine.Random.Range(0, 100);
				}
				RoutineParam routineParam = (RoutineParam)param[i].Clone();
				routineParam.entryPoint = TransformPoint(routineParam.entryPoint);
				routineParam.sitStartPoint = TransformPoint(routineParam.sitStartPoint);
				routineParam.sitPoint = TransformPoint(routineParam.sitPoint);
				for (int j = 0; j < routineParam.threshouldActions.Count; j++)
				{
					routineParam.threshouldActions[j].point = TransformPoint(routineParam.threshouldActions[j].point);
				}
				routineParam.characterIndex = i;
				routineParam.useMask = 1 << i;
				routineParam.isSleepingMode = flag;
				m_UseMask |= routineParam.useMask;
				m_IsSleeping = flag;
				return CreateParam(CharacterState.Decoparts_BalancoDouble, routineParam);
			}
		}
		return null;
	}

	public BalancoViewDouble.CharaPosition SetBoardAngle(float angle)
	{
		return view.SetSitBoardTransform(angle);
	}

	public float GetBoardAngle()
	{
		return view.GetAngle();
	}

	public Vector3 GetSitupOffset()
	{
		return RevisionTurn(situpOffset);
	}

	public void SetParam(float angle, float angularSpeed)
	{
		this.angle = angle;
		this.angularSpeed = angularSpeed;
	}

	public bool IsStoped()
	{
		return angle == 0f && angularSpeed == 0f;
	}

	public void Deceleate(Action onStop = null)
	{
		deceleate = true;
		if (onStop != null)
		{
			this.onStop = (Action)Delegate.Combine(this.onStop, onStop);
		}
	}

	protected override void Update()
	{
		base.Update();
		if (!deceleate)
		{
			return;
		}
		float deltaTime = Time.deltaTime;
		int num = 8;
		deltaTime = deltaTime / (float)num * timeScale;
		bool flag = false;
		if (Mathf.Abs(angle) < exitAngular && Mathf.Abs(angularSpeed) < exitAngularSpeed)
		{
			flag = true;
		}
		else
		{
			for (int i = 0; i < num; i++)
			{
				angle += angularSpeed * deltaTime;
				float num2 = ((!(angle > 0f)) ? angularForce : (0f - angularForce));
				if (angularSpeed * num2 < 0f)
				{
					num2 *= deceleForceMultipier;
				}
				angularSpeed += num2 * deltaTime;
				angularSpeed = Mathf.Clamp(angularSpeed, 0f - maxAngularSpeed, maxAngularSpeed);
			}
		}
		SetBoardAngle(angle);
		if (flag)
		{
			angle = 0f;
			angularSpeed = 0f;
			deceleate = false;
			if (onStop != null)
			{
				onStop();
			}
		}
	}
}
