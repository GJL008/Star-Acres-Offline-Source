using System.Collections.Generic;
using UnityEngine;

public class FunassyiBalloon : DecopartsManager
{
	public class RoutineParam
	{
		public Vector3 entryPoint;

		public Vector3 jumpPoint;

		public Vector3 ridePoint;

		public float charaOffset;

		public int characterIndex;

		public Animation balloonAnimation;

		public Transform balloonObjects;
	}

	[SerializeField]
	private Vector3[] m_EntryPoints;

	[SerializeField]
	private Vector3[] m_JumpPoints;

	[SerializeField]
	private Vector3[] m_RidePoints;

	private CharacterState_Decoparts_FunassyiBalloon[] charas;

	private int used;

	[SerializeField]
	private Animation m_BalloonAnimation;

	[SerializeField]
	private Transform m_BalloonObjects;

	[SerializeField]
	private exSprite m_Shadow;

	[SerializeField]
	public float maxWaitTime = 10f;

	[SerializeField]
	public float waitActionInterval = 0.5f;

	[SerializeField]
	public float charaOffset = 2f;

	[SerializeField]
	protected List<SoundManager.SE> tapSE;

	[SerializeField]
	protected List<SoundManager.SE> actionSE;

	[SerializeField]
	private Renderer objectRenderer;

	[SerializeField]
	private CharacterState changeState = CharacterState.Decoparts_FunassyiBalloon;

	private Vector3 BalloonDefaultLocalPosition = new Vector3(0f, 0f, 0f);

	private Vector2 ShadowDefaultScale = new Vector2(0.03f, 0.03f);

	public override Vector3[] GetEntryPoints()
	{
		return RevisionTurn(m_EntryPoints);
	}

	public override bool IsBusy()
	{
		return used != 0;
	}

	public override bool IsBusyByEntryPoint(int entryPointIndex)
	{
		return ((1 << entryPointIndex) & used) != 0;
	}

	public override bool IsPlayingAnimation()
	{
		return IsAllBusy();
	}

	public void Finish(RoutineParam param)
	{
		int characterIndex = param.characterIndex;
		used &= ~(1 << characterIndex);
		charas[characterIndex] = null;
	}

	protected override void Awake()
	{
		base.Awake();
		charas = new CharacterState_Decoparts_FunassyiBalloon[m_EntryPoints.Length];
		used = 0;
	}

	public override void TapAction()
	{
		int index = Random.Range(0, tapSE.Count);
		EL_Singleton<SoundManager>.GetInstance().Play(tapSE[index]);
	}

	public void PlaySE()
	{
		int index = Random.Range(0, actionSE.Count);
		if (objectRenderer.isVisible)
		{
			EL_Singleton<SoundManager>.GetInstance().Play(actionSE[index]);
		}
	}

	public void Assign(CharacterState_Decoparts_FunassyiBalloon chara, RoutineParam param)
	{
		charas[param.characterIndex] = chara;
	}

	public void Release(CharacterState_Decoparts_FunassyiBalloon chara, RoutineParam param)
	{
		Debug.Log("index:" + param.characterIndex);
		int characterIndex = param.characterIndex;
		if (charas[characterIndex] == chara)
		{
			charas[characterIndex] = null;
		}
	}

	public CharacterState_Decoparts_FunassyiBalloon GetPartner(RoutineParam param)
	{
		int characterIndex = param.characterIndex;
		return charas[1 - characterIndex];
	}

	protected override Param IsUsable(Character chara)
	{
		Vector3 vector = RevisionTurn(chara.transform.localPosition - base.transform.localPosition);
		for (int i = 0; i < m_EntryPoints.Length; i++)
		{
			int num = 1 << i;
			if ((num & used) == 0 && !((m_EntryPoints[i] - vector).sqrMagnitude > 0.2f))
			{
				used |= num;
				RoutineParam routineParam = new RoutineParam();
				routineParam.entryPoint = TransformPoint(m_EntryPoints[i]);
				routineParam.jumpPoint = TransformPoint(m_JumpPoints[i]);
				routineParam.ridePoint = TransformPoint(m_RidePoints[i]);
				routineParam.balloonAnimation = m_BalloonAnimation;
				routineParam.balloonObjects = m_BalloonObjects;
				routineParam.characterIndex = i;
				routineParam.charaOffset = charaOffset;
				return CreateParam(changeState, routineParam);
			}
		}
		return null;
	}

	public bool IsAnimating()
	{
		return GetComponent<Animation>().isPlaying;
	}

	public void LidSetDefault()
	{
		m_BalloonAnimation.Stop();
		m_BalloonObjects.localPosition = BalloonDefaultLocalPosition;
		m_Shadow.scale = ShadowDefaultScale;
		exSprite component = GetComponent<exSprite>();
		if (component != null)
		{
			component.offset = new Vector2(0f, 1f);
		}
	}
}
