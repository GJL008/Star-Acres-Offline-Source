using System.Collections.Generic;
using UnityEngine;

public class WeddingArch : DecopartsManager
{
	public class RoutineParam
	{
		public int index;

		public int useMask;

		public Vector3 entryPoint;

		public Vector3 thresholdPoint;

		public Vector3 exitPoint;

		public bool isLeft;
	}

	private const int MAX_ENTRY_COUNT = 2;

	private const int BELL_SOUND_COUNT = 2;

	[SerializeField]
	private GameObject m_Bell;

	[SerializeField]
	private exSpriteAnimation m_BellAnim;

	[SerializeField]
	private Animation m_LeftHeart;

	[SerializeField]
	private Animation m_RightHeart;

	[SerializeField]
	private List<Vector3> m_EntryPoints;

	[SerializeField]
	private List<Vector3> m_ThresholdPoints;

	[SerializeField]
	private List<Vector3> m_ExitPoints;

	private int m_UseMask;

	private bool m_IsEnteringLeft;

	private bool m_IsEnteringRight;

	public override Vector3[] GetEntryPoints()
	{
		return RevisionTurn(m_EntryPoints.ToArray());
	}

	public override bool IsBusy()
	{
		return m_UseMask != 0;
	}

	public override bool IsAllBusy()
	{
		int num = (1 << m_EntryPoints.Count) - 1;
		return (m_UseMask & num) == num;
	}

	public override bool IsBusyByEntryPoint(int entryPointIndex)
	{
		return (m_UseMask & (1 << entryPointIndex)) != 0;
	}

	public override bool IsPlayingAnimation()
	{
		return IsAllBusy();
	}

	public override bool IsAnimationEnable()
	{
		return !IsBusy();
	}

	public void Finish(int index, int useMask)
	{
		m_UseMask &= ~useMask;
		switch (index)
		{
		case 0:
		case 2:
			m_IsEnteringLeft = false;
			break;
		case 1:
		case 3:
			m_IsEnteringRight = false;
			break;
		}
	}

	public void StartBellAction()
	{
		if (m_BellAnim.IsPlaying("WeddingArchBell"))
		{
			m_BellAnim.Stop();
			m_BellAnim.Play("WeddingArchBell");
			EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.WEDDINGARCH);
		}
		else
		{
			m_BellAnim.Play("WeddingArchBell");
			EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.WEDDINGARCH);
		}
	}

	public void ForceStopBellAction()
	{
		m_BellAnim.Stop();
	}

	public void RequestLeftHeartAnimation()
	{
		if (m_LeftHeart.isPlaying)
		{
			m_LeftHeart.Stop();
		}
		m_LeftHeart.gameObject.SetActive(true);
		m_LeftHeart.Play();
	}

	public void RequestRightHeartAnimation()
	{
		if (m_RightHeart.isPlaying)
		{
			m_RightHeart.Stop();
		}
		m_RightHeart.gameObject.SetActive(true);
		m_RightHeart.Play();
	}

	protected override void Awake()
	{
		base.Awake();
		m_UseMask = 0;
		m_IsEnteringLeft = false;
		m_IsEnteringRight = false;
	}

	protected override void Update()
	{
		base.Update();
		if (objManager.IsFixed())
		{
			if (m_RightHeart.gameObject.activeSelf && !m_RightHeart.isPlaying)
			{
				m_RightHeart.gameObject.SetActive(false);
			}
			if (m_LeftHeart.gameObject.activeSelf && !m_LeftHeart.isPlaying)
			{
				m_LeftHeart.gameObject.SetActive(false);
			}
			return;
		}
		m_RightHeart.gameObject.SetActive(false);
		if (m_RightHeart.isPlaying)
		{
			m_RightHeart.Stop();
		}
		m_LeftHeart.gameObject.SetActive(false);
		if (m_LeftHeart.isPlaying)
		{
			m_LeftHeart.Stop();
		}
	}

	protected override Param IsUsable(Character chara)
	{
		if (IsAllBusy())
		{
			return null;
		}
		Vector3 vector = chara.transform.localPosition - base.transform.localPosition;
		for (int i = 0; i < m_EntryPoints.Count; i++)
		{
			if (IsBusyByEntryPoint(i))
			{
				continue;
			}
			switch (i)
			{
			case 0:
			case 2:
				if (m_IsEnteringLeft)
				{
					continue;
				}
				break;
			case 1:
			case 3:
				if (m_IsEnteringRight)
				{
					continue;
				}
				break;
			}
			Vector3 vector2 = RevisionTurn(m_EntryPoints[i]);
			if ((vector2 - vector).sqrMagnitude > 0.2f)
			{
				continue;
			}
			RoutineParam routineParam = new RoutineParam();
			routineParam.index = i;
			routineParam.useMask = 1 << i;
			routineParam.entryPoint = TransformPoint(m_EntryPoints[i]);
			routineParam.thresholdPoint = TransformPoint(m_ThresholdPoints[i]);
			routineParam.exitPoint = TransformPoint(m_ExitPoints[i]);
			m_UseMask |= routineParam.useMask;
			switch (i)
			{
			case 0:
			case 2:
				m_IsEnteringLeft = true;
				routineParam.isLeft = true;
				break;
			case 1:
			case 3:
				m_IsEnteringRight = true;
				routineParam.isLeft = false;
				break;
			}
			return CreateParam(CharacterState.Decoparts_WeddingArch, routineParam);
		}
		return null;
	}
}
