using System.Collections;
using UnityEngine;

public class PaintsSofa : DecopartsManager
{
	public enum ActionType
	{
		Sit = 0
	}

	public class RoutineParam
	{
		public Vector3 entryPoint;

		public Vector3 actionPoint;

		public ActionType actionType;

		public float actionTime;

		public float situpTime;

		public float actionStartTiming;

		public int useFlag;

		public float minSitTime;

		public float maxSitTime;
	}

	[SerializeField]
	private bool simultaneousUse;

	[SerializeField]
	public Vector3[] entryPoints;

	[SerializeField]
	public Vector3[] sitPoints;

	[SerializeField]
	private float[] sitTimes;

	[SerializeField]
	private float[] sitStartTimings;

	[SerializeField]
	private float minSitTime = 5f;

	[SerializeField]
	private float maxSitTime = 10f;

	[SerializeField]
	private CharacterState changeState = CharacterState.Decoparts_PaintsSofa;

	[SerializeField]
	private GameObject closeCapParent;

	[SerializeField]
	private GameObject openCapParent;

	[SerializeField]
	private GameObject paintsSofaCap;

	[SerializeField]
	private GameObject paintsSofaPaint;

	[SerializeField]
	private GameObject paintsParticle;

	[SerializeField]
	private Vector3 particlePosition;

	private int used;

	private Vector3 m_PaintsSofaCapDefaultPosition;

	private Vector3 m_PaintsSofaPaintDefaultPosition;

	private Vector3 m_ParticleOffsetPosition;

	private Animation m_PaintsSofaCapAnimation;

	private Animation m_PaintsSofaPaintAnimation;

	private string PAINTS_CAP_ANIMATION = "PaintsSofa_Cap";

	private string PAINTS_PAINT_ANIMATION = "PaintsSofa_Paints";

	private ArrayList m_PaintAnimationNameList = new ArrayList();

	public override Vector3[] GetEntryPoints()
	{
		return RevisionTurn(entryPoints);
	}

	public override bool IsBusy()
	{
		return used != 0;
	}

	public override bool IsAllBusy()
	{
		return (!simultaneousUse && used != 0) || (simultaneousUse && used == (1 << entryPoints.Length) - 1);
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
		used = 0;
		m_PaintsSofaCapDefaultPosition = paintsSofaCap.transform.localPosition;
		m_PaintsSofaPaintDefaultPosition = paintsSofaPaint.transform.localPosition;
		m_ParticleOffsetPosition = particlePosition;
		m_PaintsSofaCapAnimation = paintsSofaCap.GetComponent<Animation>();
		m_PaintsSofaPaintAnimation = paintsSofaPaint.GetComponent<Animation>();
		foreach (AnimationState item in m_PaintsSofaPaintAnimation)
		{
			m_PaintAnimationNameList.Add(item.name);
		}
	}

	public void Finish(int useFlag)
	{
		used &= ~useFlag;
		if (m_PaintsSofaCapAnimation.isPlaying)
		{
			m_PaintsSofaCapAnimation.Stop();
		}
		paintsSofaCap.transform.localPosition = m_PaintsSofaCapDefaultPosition;
		if (m_PaintsSofaPaintAnimation.isPlaying)
		{
			m_PaintsSofaPaintAnimation.Stop();
		}
		paintsSofaPaint.transform.localPosition = m_PaintsSofaPaintDefaultPosition;
		openCapParent.SetActive(false);
		closeCapParent.SetActive(true);
		particlePosition = m_ParticleOffsetPosition;
	}

	protected override Param IsUsable(Character chara)
	{
		if (!simultaneousUse && used != 0)
		{
			return null;
		}
		Vector3 vector = chara.transform.localPosition - base.transform.localPosition;
		for (int i = 0; i < entryPoints.Length; i++)
		{
			Vector3 vector2 = RevisionTurn(entryPoints[i]);
			int num = 1 << i;
			if ((num & used) == 0 && !((vector2 - vector).sqrMagnitude > 0.2f))
			{
				used |= num;
				RoutineParam routineParam = new RoutineParam();
				bool flag = true;
				bool flag2 = i < sitPoints.Length && sitPoints[i] != Vector3.zero;
				if (flag2)
				{
					flag = flag2;
				}
				if (flag)
				{
					routineParam.actionStartTiming = sitStartTimings[i];
					routineParam.actionTime = sitTimes[i];
					routineParam.situpTime = sitTimes[i];
					routineParam.actionPoint = RevisionTurn(sitPoints[i]);
					routineParam.entryPoint = vector2;
					routineParam.actionType = ActionType.Sit;
				}
				routineParam.useFlag = num;
				routineParam.minSitTime = minSitTime;
				routineParam.maxSitTime = maxSitTime;
				return CreateParam(changeState, routineParam);
			}
		}
		return null;
	}

	public void _PlayCapAnimation()
	{
		if (!m_PaintsSofaCapAnimation.isPlaying)
		{
			if (objManager.TurnFlag)
			{
				m_PaintsSofaCapAnimation.Play(PAINTS_CAP_ANIMATION + "___turn");
			}
			else
			{
				m_PaintsSofaCapAnimation.Play(PAINTS_CAP_ANIMATION);
			}
		}
	}

	public void _PlayPaintAnimation()
	{
		if (!m_PaintsSofaPaintAnimation.isPlaying)
		{
			if (objManager.TurnFlag)
			{
				m_PaintsSofaPaintAnimation.Play(m_PaintAnimationNameList[1] as string);
			}
			else
			{
				m_PaintsSofaPaintAnimation.Play(m_PaintAnimationNameList[0] as string);
			}
		}
	}

	public void PlayOpenCapAnimation()
	{
		closeCapParent.SetActive(false);
		openCapParent.SetActive(true);
		_PlayCapAnimation();
		_PlayPaintAnimation();
	}

	public void PlayPaintsParticle()
	{
		GameObject gameObject = Object.Instantiate(paintsParticle);
		if (objManager.TurnFlag)
		{
			gameObject.GetComponent<LegacyParticleEmitter>().localVelocity = new Vector3(-1f, 0.5f, 0f);
			gameObject.GetComponent<LegacyParticleEmitter>().rndVelocity = new Vector3(-1f, 0.5f, 0f);
			particlePosition.x = 0f - particlePosition.x;
		}
		gameObject.SetParent(base.transform);
		gameObject.transform.localPosition = particlePosition;
		OneShot component = gameObject.GetComponent<OneShot>();
		if (component != null)
		{
			component.SetOneShot(0.5f);
		}
	}
}
