using System.Collections.Generic;
using UnityEngine;

public class CloudRain : DecopartsManager
{
	public class RoutineParam
	{
		public Vector3 entryPoint;

		public Vector3 pourPoint;

		public int useMask;

		public float minActionTime;

		public float maxActionTime;

		public int surprisePercent;
	}

	[SerializeField]
	private Vector3[] m_EntryPoints;

	[SerializeField]
	private Vector3[] m_PourPoints;

	[SerializeField]
	private LegacyParticleEmitter[] m_ParticleEmitters;

	[SerializeField]
	private CharacterState m_ChangeState = CharacterState.Decoparts_Shower;

	[SerializeField]
	private float m_MinActionTime = 5f;

	[SerializeField]
	private float m_MaxActionTime = 10f;

	[SerializeField]
	private int m_SurprisePercent = 20;

	[SerializeField]
	private float m_StartbeginTime = 0.5f;

	[SerializeField]
	private int m_StartBeginMinEmission = 1;

	[SerializeField]
	private int m_StartBeginMaxEmission = 2;

	[SerializeField]
	private int m_MinEmission = 4;

	[SerializeField]
	private int m_MaxEmission = 8;

	[SerializeField]
	private Vector3 m_DefaultParticleVel = new Vector3(0.7f, -2f, 0f);

	[SerializeField]
	private List<Vector3> m_ParticleVels = new List<Vector3>
	{
		new Vector3(-0.8f, -2f, 0f),
		new Vector3(-0.3f, -2f, 0f),
		new Vector3(-0.7f, -2f, 0f),
		new Vector3(0.1f, -2f, 0f)
	};

	[SerializeField]
	private Vector3 m_DefaultRevParticleVel = new Vector3(-0.7f, -2f, 0f);

	[SerializeField]
	private List<Vector3> m_RevParticleVels = new List<Vector3>
	{
		new Vector3(0.8f, -2f, 0f),
		new Vector3(0.3f, -2f, 0f),
		new Vector3(0.7f, -2f, 0f),
		new Vector3(-0.1f, -2f, 0f)
	};

	private int m_PourPointFlag;

	private ObjectManager m_ObjManager;

	public override Vector3[] GetEntryPoints()
	{
		return RevisionTurn(m_EntryPoints);
	}

	public override bool IsBusy()
	{
		return m_PourPointFlag != 0;
	}

	public override bool IsAllBusy()
	{
		int num = (1 << m_PourPoints.Length) - 1;
		return (m_PourPointFlag & num) == num;
	}

	public override bool IsBusyByEntryPoint(int entryPointIndex)
	{
		return (m_PourPointFlag & (1 << entryPointIndex)) != 0;
	}

	public int IsBusyCount()
	{
		int num = 0;
		for (int i = 0; i < m_EntryPoints.Length; i++)
		{
			if (IsBusyByEntryPoint(i))
			{
				num++;
			}
		}
		return num;
	}

	public override bool IsPlayingAnimation()
	{
		return IsAllBusy();
	}

	protected override void Awake()
	{
		base.Awake();
		m_PourPointFlag = 0;
		m_ObjManager = base.transform.GetComponent<ObjectManager>();
	}

	public void StartParticle()
	{
		for (int i = 0; i < m_ParticleEmitters.Length; i++)
		{
			if (m_ObjManager.TurnFlag)
			{
				m_ParticleEmitters[i].localVelocity = m_DefaultRevParticleVel;
			}
			else
			{
				m_ParticleEmitters[i].localVelocity = m_DefaultParticleVel;
			}
			m_ParticleEmitters[i].minEmission = m_StartBeginMinEmission;
			m_ParticleEmitters[i].maxEmission = m_StartBeginMaxEmission;
			m_ParticleEmitters[i].emit = true;
			iTween.ValueTo(base.gameObject, iTween.Hash("from", 0f, "to", 1f, "time", m_StartbeginTime, "onupdate", "_StartParticle"));
		}
	}

	private void _StartParticle(float value)
	{
		for (int i = 0; i < m_ParticleEmitters.Length; i++)
		{
			if (m_ObjManager.TurnFlag)
			{
				m_ParticleEmitters[i].localVelocity = Vector3.Lerp(m_DefaultRevParticleVel, m_RevParticleVels[i], value);
			}
			else
			{
				m_ParticleEmitters[i].localVelocity = Vector3.Lerp(m_DefaultParticleVel, m_ParticleVels[i], value);
			}
			m_ParticleEmitters[i].maxEmission = Mathf.Lerp(m_StartBeginMaxEmission, m_MaxEmission, value);
			m_ParticleEmitters[i].minEmission = Mathf.Lerp(m_StartBeginMinEmission, m_MinEmission, value);
		}
	}

	public void StopParticle()
	{
		if (IsBusyCount() <= 1)
		{
			LegacyParticleEmitter[] particleEmitters = m_ParticleEmitters;
			foreach (LegacyParticleEmitter particleEmitter in particleEmitters)
			{
				particleEmitter.emit = false;
			}
		}
	}

	public void SlowlyStopParticle()
	{
		if (IsBusyCount() <= 1)
		{
			iTween.ValueTo(base.gameObject, iTween.Hash("from", 0f, "to", 1f, "time", m_StartbeginTime, "onupdate", "_SlowlyStopParticle"));
		}
	}

	private void _SlowlyStopParticle(float value)
	{
		for (int i = 0; i < m_ParticleEmitters.Length; i++)
		{
			if (m_ObjManager.TurnFlag)
			{
				m_ParticleEmitters[i].localVelocity = Vector3.Lerp(m_RevParticleVels[i], m_DefaultRevParticleVel, value);
			}
			else
			{
				m_ParticleEmitters[i].localVelocity = Vector3.Lerp(m_ParticleVels[i], m_DefaultParticleVel, value);
			}
			m_ParticleEmitters[i].maxEmission = Mathf.Lerp(m_MaxEmission, m_StartBeginMaxEmission, value);
			m_ParticleEmitters[i].minEmission = Mathf.Lerp(m_MinEmission, m_StartBeginMinEmission, value);
		}
	}

	public void Finish(int useMask)
	{
		m_PourPointFlag &= ~useMask;
	}

	protected override Param IsUsable(Character chara)
	{
		Vector3 vector = chara.transform.localPosition - base.transform.localPosition;
		for (int i = 0; i < m_EntryPoints.Length; i++)
		{
			Vector3 vector2 = RevisionTurn(m_EntryPoints[i]);
			int num = 1 << i;
			if ((m_PourPointFlag & num) == 0 && !((vector2 - vector).sqrMagnitude > 0.2f))
			{
				RoutineParam routineParam = new RoutineParam();
				routineParam.entryPoint = vector2;
				routineParam.pourPoint = RevisionTurn(m_PourPoints[i]);
				routineParam.useMask = num;
				routineParam.minActionTime = m_MinActionTime;
				routineParam.maxActionTime = m_MaxActionTime;
				routineParam.surprisePercent = m_SurprisePercent;
				m_PourPointFlag |= routineParam.useMask;
				return CreateParam(m_ChangeState, routineParam);
			}
		}
		return null;
	}
}
