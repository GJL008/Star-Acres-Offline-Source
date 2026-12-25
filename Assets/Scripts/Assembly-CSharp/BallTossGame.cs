using System;
using System.Collections.Generic;
using UnityEngine;

public class BallTossGame : DecopartsManager
{
	[Serializable]
	public class Ball
	{
		public Color Red = new Color32(230, 35, 35, byte.MaxValue);

		public Color White = new Color32(252, 246, 206, byte.MaxValue);

		public Color Yellow = new Color32(254, 253, 245, byte.MaxValue);

		public Color Blue = new Color32(80, 233, byte.MaxValue, byte.MaxValue);
	}

	[Serializable]
	public class DebugToggle
	{
		public bool ShowEntryPoint;

		public bool ShowThrowPoint;

		public bool ShowExitPoint;
	}

	[Serializable]
	public class GameParam
	{
		public float WaitEntryTime = 5f;
	}

	public class RoutineParam
	{
		public int characterIndex;

		public Vector3 entryPoint;

		public List<Vector3> throwPointsL;

		public List<Vector3> throwPointsR;

		public List<Vector3> turnPoints;

		public Vector3 exitPoint;

		public Color ballColor;
	}

	private const int GAME_LAYER_ID = 8;

	[SerializeField]
	private Vector3 m_EntryPoint;

	[SerializeField]
	private List<Vector3> m_ThrowPointsL;

	[SerializeField]
	private List<Vector3> m_ThrowPointsR;

	[SerializeField]
	private List<Vector3> m_TurnPoint;

	[SerializeField]
	private Vector3 m_ExitPoint;

	[SerializeField]
	private GameObject m_ClearParticle;

	[SerializeField]
	private GameObject m_BallPrefab;

	public Transform m_BallTarget;

	public Vector3 m_HandOffsetPoint;

	public float m_BallSpeed;

	public Vector3 m_MaxBallHeight;

	[SerializeField]
	private Vector3 m_MinBallHeight;

	[SerializeField]
	private exSprite m_BaseSprite;

	[SerializeField]
	private exSprite m_MaskSprite;

	[SerializeField]
	private TextMeshHelper m_Counter;

	[SerializeField]
	private Ball m_Ball = new Ball();

	[SerializeField]
	private DebugToggle m_DebugToggle;

	[SerializeField]
	private GameParam m_GameParam = new GameParam();

	public BallTossGameState m_State = BallTossGameState.WAIT_READY;

	private int m_EnteringCountLimit = 2;

	private int m_PlayingBit;

	public int m_EnteringCount;

	private int m_GameCountIndex;

	public GameObject m_SuccessBallPool;

	public GameObject m_FailedBallPool;

	public override Vector3[] GetEntryPoints()
	{
		return RevisionTurn(new Vector3[1] { m_EntryPoint });
	}

	public override bool IsBusy()
	{
		return m_EnteringCount > 0;
	}

	public override bool IsAllBusy()
	{
		return m_EnteringCount >= m_EnteringCountLimit;
	}

	public override bool IsBusyByEntryPoint(int i)
	{
		return IsAllBusy();
	}

	public override bool IsPlayingAnimation()
	{
		return IsAllBusy();
	}

	protected override void Awake()
	{
		base.Awake();
		m_PlayingBit = 0;
		if (IsWhite())
		{
			m_BaseSprite.color = GameController.sInstance.BALLTOSSGAMECOLOR[0];
			m_MaskSprite.color = GameController.sInstance.BALLTOSSGAMECOLOR[0];
		}
		if (IsRed())
		{
			m_BaseSprite.color = GameController.sInstance.BALLTOSSGAMECOLOR[1];
			m_MaskSprite.color = GameController.sInstance.BALLTOSSGAMECOLOR[1];
		}
		if (IsYellow())
		{
			m_BaseSprite.color = GameController.sInstance.BALLTOSSGAMECOLOR[2];
			m_MaskSprite.color = GameController.sInstance.BALLTOSSGAMECOLOR[2];
		}
		if (IsBlue())
		{
			m_BaseSprite.color = GameController.sInstance.BALLTOSSGAMECOLOR[3];
			m_MaskSprite.color = GameController.sInstance.BALLTOSSGAMECOLOR[3];
		}
	}

	protected override void Update()
	{
		base.Update();
		if (m_State == BallTossGameState.NONE)
		{
			m_State = BallTossGameState.NOT_ENTRY;
		}
		if (m_State == BallTossGameState.NOT_ENTRY)
		{
		}
		if (m_State == BallTossGameState.WAIT_READY)
		{
			if (m_SuccessBallPool != null)
			{
				ClearParticle();
				UnityEngine.Object.Destroy(m_SuccessBallPool);
				UnityEngine.Object.Destroy(m_FailedBallPool);
			}
			if (Singleton<BallTossGameManager>.I.m_State == BallTossGameManagerState.COUNTDOWN || Singleton<BallTossGameManager>.I.m_State == BallTossGameManagerState.GAMING)
			{
				m_State = BallTossGameState.COUNTDOWN;
			}
		}
		if (m_State == BallTossGameState.COUNTDOWN && Singleton<BallTossGameManager>.I.m_State == BallTossGameManagerState.GAMING)
		{
			m_SuccessBallPool = new GameObject();
			m_SuccessBallPool.gameObject.layer = 8;
			m_SuccessBallPool.transform.name = "BallPool";
			m_SuccessBallPool.transform.parent = base.transform;
			m_SuccessBallPool.transform.localPosition = Vector3.zero;
			m_SuccessBallPool.transform.localScale = Vector3.one;
			m_SuccessBallPool.SetActive(true);
			m_FailedBallPool = new GameObject();
			m_FailedBallPool.gameObject.layer = 8;
			m_FailedBallPool.transform.name = "BallPoolFailed";
			m_FailedBallPool.transform.parent = base.transform;
			m_FailedBallPool.transform.localPosition = Vector3.zero;
			m_FailedBallPool.transform.localScale = Vector3.one;
			m_FailedBallPool.SetActive(true);
			m_State = BallTossGameState.GAMING;
		}
		if (m_State == BallTossGameState.GAMING && Singleton<BallTossGameManager>.I.m_State == BallTossGameManagerState.RESULTING)
		{
			m_State = BallTossGameState.RESULTING;
		}
		if (m_State == BallTossGameState.RESULTING && Singleton<BallTossGameManager>.I.m_State == BallTossGameManagerState.ACCEPTING_NEVER)
		{
			m_State = BallTossGameState.NOT_ENTRY;
		}
	}

	protected override Param IsUsable(Character chara)
	{
		if (IsAllBusy())
		{
			return null;
		}
		Vector3 vector = chara.transform.localPosition - base.transform.localPosition;
		if ((RevisionTurn(m_EntryPoint) - vector).sqrMagnitude > 0.2f)
		{
			return null;
		}
		RoutineParam routineParam = new RoutineParam();
		routineParam.entryPoint = RevisionTurn(m_EntryPoint);
		routineParam.characterIndex = m_EnteringCount;
		routineParam.throwPointsL = new List<Vector3>(RevisionTurn(m_ThrowPointsL.ToArray()));
		routineParam.throwPointsR = new List<Vector3>(RevisionTurn(m_ThrowPointsR.ToArray()));
		routineParam.turnPoints = new List<Vector3>(RevisionTurn(m_TurnPoint.ToArray()));
		routineParam.exitPoint = RevisionTurn(m_ExitPoint);
		routineParam.ballColor = GetBallColor();
		m_EnteringCount++;
		return CreateParam(CharacterState.Decoparts_BallTossGame, routineParam);
	}

	private Color GetBallColor()
	{
		if (IsWhite())
		{
			return m_Ball.White;
		}
		if (IsRed())
		{
			return m_Ball.Red;
		}
		if (IsBlue())
		{
			return m_Ball.Blue;
		}
		if (IsYellow())
		{
			return m_Ball.Yellow;
		}
		return m_Ball.White;
	}

	public bool IsRed()
	{
		return base.gameObject.name.Contains("RED");
	}

	public bool IsWhite()
	{
		return base.gameObject.name.Contains("WHITE");
	}

	public bool IsYellow()
	{
		return base.gameObject.name.Contains("YELLOW");
	}

	public bool IsBlue()
	{
		return base.gameObject.name.Contains("BLUE");
	}

	public void EntryToManager()
	{
		Singleton<BallTossGameManager>.I.EntryToGame(this);
	}

	public void StartGame()
	{
		m_State = BallTossGameState.GAMING;
	}

	public void EndGame()
	{
		m_State = BallTossGameState.RESULTING;
	}

	public bool IsMost()
	{
		return Singleton<BallTossGameManager>.I.IsMost(this);
	}

	public void Finish()
	{
		m_EnteringCount--;
		if (m_EnteringCount == 0)
		{
			Singleton<BallTossGameManager>.I.AbstentionGame(this);
			m_State = BallTossGameState.NOT_ENTRY;
		}
	}

	public bool IsAnimating()
	{
		return GetComponent<Animation>().isPlaying;
	}

	public GameObject GenerateSuccessBall()
	{
		if (m_State == BallTossGameState.GAMING)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(m_BallPrefab);
			gameObject.gameObject.layer = 8;
			gameObject.transform.name = gameObject.transform.name.Replace("(Clone)", string.Empty);
			gameObject.transform.parent = m_SuccessBallPool.transform;
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localScale = Vector3.one;
			gameObject.GetComponent<exSprite>().color = GetBallColor();
			return gameObject;
		}
		return null;
	}

	public GameObject GenerateFailedBall()
	{
		if (m_State == BallTossGameState.GAMING)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(m_BallPrefab);
			gameObject.gameObject.layer = 8;
			gameObject.transform.name = gameObject.transform.name.Replace("(Clone)", string.Empty);
			gameObject.transform.parent = m_FailedBallPool.transform;
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localScale = Vector3.one;
			gameObject.GetComponent<exSprite>().color = GetBallColor();
			return gameObject;
		}
		return null;
	}

	public Vector3 GetFailedPosition(int index)
	{
		if (index == 0)
		{
			return m_ThrowPointsR[UnityEngine.Random.Range(0, m_ThrowPointsR.Count)];
		}
		return m_ThrowPointsL[UnityEngine.Random.Range(0, m_ThrowPointsL.Count)];
	}

	private void ResetAllStatus()
	{
	}

	public void OnCharacterReached()
	{
		if (m_State == BallTossGameState.NOT_ENTRY)
		{
			m_State = BallTossGameState.WAIT_READY;
		}
	}

	private void ClearParticle()
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(m_ClearParticle);
		gameObject.transform.parent = base.transform;
		gameObject.transform.localPosition = new Vector3(0f, 5f, 0f);
		gameObject.transform.localScale = new Vector3(0.5f, 0.5f, 1f);
		OneShot component = gameObject.GetComponent<OneShot>();
		if (component != null)
		{
			component.SetOneShot(0.5f);
		}
	}
}
