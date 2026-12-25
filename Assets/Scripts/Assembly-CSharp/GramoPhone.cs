using System;
using System.Collections;
using UnityEngine;

public class GramoPhone : DecopartsManager
{
	public class RoutineParam
	{
		public Vector3 entryPoint;

		public Vector3 sleepPoint;

		public Vector3 crouchPoint;

		public Vector3 listenPoint;

		public int sleepRate;

		public int crouchRate;

		public int listenRate;

		public int useFlag;
	}

	[SerializeField]
	private bool simultaneousUse;

	[SerializeField]
	private Vector3[] m_EntryPoints;

	[SerializeField]
	private Vector3 m_SleepPoint;

	[SerializeField]
	private Vector3 m_CrouchPoint;

	[SerializeField]
	private Vector3 m_ListenPoint;

	[SerializeField]
	private int m_SleepRate = 30;

	[SerializeField]
	private int m_CrouchRate = 30;

	[SerializeField]
	private int m_ListenRate = 40;

	[SerializeField]
	private CharacterState changeState = CharacterState.Decoparts_GramoPhone;

	[SerializeField]
	private exSprite m_GramoPhone;

	private int m_EnteringCount;

	private Animation m_GramoPhoneAnimation;

	private int used;

	public override Vector3[] GetEntryPoints()
	{
		return RevisionTurn(m_EntryPoints);
	}

	public override bool IsBusy()
	{
		return used != 0;
	}

	public override bool IsAllBusy()
	{
		return (!simultaneousUse && used != 0) || (simultaneousUse && used == (1 << m_EntryPoints.Length) - 1);
	}

	public override bool IsPlayingAnimation()
	{
		return (!simultaneousUse) ? IsBusy() : IsAllBusy();
	}

	public override bool IsBusyByEntryPoint(int entryPointIndex)
	{
		if (simultaneousUse)
		{
			return ((1 << entryPointIndex) & used) != 0;
		}
		return used != 0;
	}

	protected override void Awake()
	{
		base.Awake();
		m_GramoPhoneAnimation = base.gameObject.GetComponent<Animation>();
		used = 0;
	}

	public void Finish(int useFlag, bool isReauestingAbort)
	{
		used &= ~useFlag;
		StopGramoPhoneAnimation();
		StopBGM();
	}

	public void OnMoving(int useFlag)
	{
		used &= ~useFlag;
		StopGramoPhoneAnimation();
		StopBGM();
	}

	public new void PlayBGM()
	{
		base.PlayBGM();
	}

	public new void StopBGM()
	{
		base.StopBGM();
	}

	protected override Param IsUsable(Character chara)
	{
		if (!simultaneousUse && used != 0)
		{
			return null;
		}
		Vector3 vector = chara.transform.localPosition - base.transform.localPosition;
		for (int i = 0; i < m_EntryPoints.Length; i++)
		{
			Vector3 vector2 = RevisionTurn(m_EntryPoints[i]);
			int num = 1 << i;
			if ((num & used) == 0 && !((vector2 - vector).sqrMagnitude > 0.2f))
			{
				used |= num;
				RoutineParam routineParam = new RoutineParam();
				routineParam.entryPoint = RevisionTurn(m_EntryPoints[i]);
				routineParam.sleepPoint = RevisionTurn(m_SleepPoint);
				routineParam.crouchPoint = RevisionTurn(m_CrouchPoint);
				routineParam.listenPoint = RevisionTurn(m_ListenPoint);
				routineParam.sleepRate = m_SleepRate;
				routineParam.crouchRate = m_CrouchRate;
				routineParam.listenRate = m_ListenRate;
				routineParam.useFlag = num;
				return CreateParam(changeState, routineParam);
			}
		}
		return null;
	}

	public IEnumerator SpeakerAnimation(float length)
	{
		exSprite speaker = GetComponentInChildren<exSprite>();
		Vector2 offset = new Vector2(0.03f, 0.03f);
		float f = 0f;
		float Fs = 0.33f;
		while (length > 0f)
		{
			length -= Time.deltaTime;
			float delta = 0.05f * Mathf.Sin((float)Math.PI * 2f * f / Fs);
			speaker.scale = offset + new Vector2(delta, delta);
			yield return null;
		}
	}

	public void PlayGramoPhoneAnimation()
	{
		if (objManager.TurnFlag)
		{
			m_GramoPhoneAnimation.Play("GramoPhone___turn");
		}
		else
		{
			m_GramoPhoneAnimation.Play("GramoPhone");
		}
	}

	public void StopGramoPhoneAnimation()
	{
		if (m_GramoPhoneAnimation.IsPlaying("GramoPhone"))
		{
			m_GramoPhoneAnimation.Stop("GramoPhone");
		}
		else if (m_GramoPhoneAnimation.IsPlaying("GramoPhone___turn"))
		{
			m_GramoPhoneAnimation.Stop("GramoPhone___turn");
		}
		SetGramoPhoneDafaultScale();
	}

	public bool IsPlayingGramoPhoneAnimation()
	{
		if (objManager.TurnFlag)
		{
			if (m_GramoPhoneAnimation.IsPlaying("GramoPhone___turn"))
			{
				return true;
			}
		}
		else if (m_GramoPhoneAnimation.IsPlaying("GramoPhone"))
		{
			return true;
		}
		return false;
	}

	public void SetGramoPhoneDafaultScale()
	{
		if (objManager.TurnFlag)
		{
			m_GramoPhone.scale = new Vector2(-0.03f, 0.03f);
		}
		else
		{
			m_GramoPhone.scale = new Vector2(0.03f, 0.03f);
		}
	}
}
