using System;
using System.Collections.Generic;
using UnityEngine;

public class OrderShopCharaManager : MonoBehaviour
{
	public enum State
	{
		NONE = -1,
		WAITDEFAULT = 0,
		MOVESTART = 1,
		WAITSHOP = 2,
		MOVEEND = 3,
		CLEARMOTION = 4,
		BYEBYEMOTION = 5
	}

	protected enum AnimationType
	{
		NONE = -1,
		WAIT = 0,
		WALK = 1,
		RUN = 2,
		GLAD = 3
	}

	private const float m_GetAxRate = 0.04f;

	private const float m_GetPickaxeRate = 0.04f;

	[SerializeField]
	private SoundManager.SE m_VoidId;

	public State m_CharaState;

	public int m_Id;

	public int m_OrderId = -1;

	public bool m_IsFishOrder;

	public bool m_IsFlowerOrder;

	public Transform m_OptionList;

	protected State m_AfterMoveState = State.WAITSHOP;

	protected exSprite m_Sprite;

	protected exSpriteAnimation m_SpriteAnimation;

	protected Vector3 m_LastPos;

	protected List<Vector3> m_TargetPosList = new List<Vector3>();

	protected Vector3 m_TargetPos;

	public CatLooks m_CatLooks;

	protected float m_AnimationTimer;

	protected bool m_ByeByeFlag;

	protected float m_ChangeTime = 5f;

	protected Vector3 m_RandomVector;

	public static bool m_certainlyGetSpecialItem;

	public List<OrderShopModel.SpecialPresent> m_SpecialItemList = new List<OrderShopModel.SpecialPresent>();

	public int m_RndSeed;

	private exSpriteAnimClip m_NowPlaying;

	public static List<ServerParameterModel.LotItem> LotItemList;

	public SoundManager.SE VoidId
	{
		get
		{
			return m_VoidId;
		}
	}

	public State CharaState
	{
		get
		{
			return m_CharaState;
		}
	}

	private void Awake()
	{
		m_Sprite = GetComponent<exSprite>();
		m_SpriteAnimation = GetComponent<exSpriteAnimation>();
	}

	private void Update()
	{
		switch (m_CharaState)
		{
		case State.WAITDEFAULT:
			break;
		case State.MOVESTART:
			MoveStart();
			break;
		case State.WAITSHOP:
			WaitShop();
			break;
		case State.CLEARMOTION:
			ClearMotion();
			break;
		case State.BYEBYEMOTION:
			ByeByeMotion();
			break;
		case State.MOVEEND:
			break;
		}
	}

	public void AddTargetPos(Vector3 position, bool noNormalize = false)
	{
		if (!noNormalize)
		{
			position = CharacterStateBase.NormalizePosition(position);
		}
		m_TargetPosList.Add(position);
	}

	public void SetCharaParam(State state, List<Vector3> positions)
	{
		m_AnimationTimer = 0f;
		SetCharaState(state);
		m_LastPos = base.transform.localPosition;
		m_TargetPosList = positions;
		m_TargetPos = m_TargetPosList[0];
		m_TargetPosList.RemoveAt(0);
		if (state == State.BYEBYEMOTION)
		{
			m_ByeByeFlag = true;
			Transform transform = m_OptionList.Find("MABUTA");
			if (transform != null)
			{
				transform.GetComponent<CatOptionManager>().m_ViewSpecialFlag = true;
			}
		}
		else
		{
			m_AfterMoveState = State.WAITSHOP;
		}
	}

	protected void SetCharaState(State state)
	{
		m_CharaState = state;
		if (m_CharaState == State.WAITSHOP)
		{
			UIController.SetOrderLineList();
		}
	}

	public static void SetCertainlyGetSpecialItem()
	{
		m_certainlyGetSpecialItem = true;
	}

	protected void MoveStart()
	{
		m_AnimationTimer += Time.deltaTime * ((!m_ByeByeFlag) ? 3f : 1f) / Vector3.Distance(m_LastPos, m_TargetPos);
		base.transform.localPosition = Vector3.Lerp(m_LastPos, m_TargetPos, m_AnimationTimer);
		SetCatAnimationVector(m_LastPos, m_TargetPos, m_ByeByeFlag ? AnimationType.WALK : AnimationType.RUN);
		if (m_AnimationTimer >= 1f)
		{
			if (m_TargetPosList.Count > 0)
			{
				m_LastPos = m_TargetPos;
				m_TargetPos = m_TargetPosList[0];
				m_TargetPosList.RemoveAt(0);
				SetCharaState(State.MOVESTART);
			}
			else
			{
				m_TargetPos = default(Vector3);
				m_RandomVector = new Vector3(base.transform.localPosition.x - 1f, base.transform.localPosition.y - 1f, m_LastPos.z);
				SetCharaState(m_AfterMoveState);
				m_ByeByeFlag = false;
			}
			m_SpriteAnimation.Stop();
			m_AnimationTimer = 0f;
		}
	}

	protected void WaitShop()
	{
		m_AnimationTimer += Time.deltaTime;
		SetCatAnimationVector(base.transform.localPosition, m_RandomVector, AnimationType.WAIT);
		if (m_AnimationTimer >= m_ChangeTime)
		{
			m_AnimationTimer = 0f;
			m_ChangeTime = UnityEngine.Random.Range(2f, 10f);
			Vector3 localPosition = base.transform.localPosition;
			if (ShopLineManager.sInstance.m_VisitCats.Count > 0 && base.name == ShopLineManager.sInstance.m_VisitCats[0].name)
			{
				m_RandomVector = new Vector3(localPosition.x + ((!(UnityEngine.Random.value < 0.05f)) ? 1f : (-1f)), localPosition.y + ((!(UnityEngine.Random.value < 0.05f)) ? 1f : (-1f)), localPosition.z);
			}
			else
			{
				m_RandomVector = new Vector3(localPosition.x + ((!(UnityEngine.Random.value < 0.05f)) ? (-1f) : 1f), localPosition.y + ((!(UnityEngine.Random.value < 0.05f)) ? (-1f) : 1f), localPosition.z);
			}
		}
	}

	protected void ClearMotion()
	{
		m_AnimationTimer += Time.deltaTime;
		Vector3 localPosition = base.transform.localPosition;
		SetCatAnimationVector(localPosition, new Vector3(localPosition.x - 1f, localPosition.y - 1f, localPosition.z), AnimationType.GLAD);
		if (m_AnimationTimer >= 4f)
		{
			m_AnimationTimer = 0f;
			m_AfterMoveState = State.WAITDEFAULT;
			SetCharaState(State.MOVESTART);
		}
	}

	protected void ByeByeMotion()
	{
		m_AnimationTimer += Time.deltaTime;
		Vector3 localPosition = base.transform.localPosition;
		SetCatAnimationVector(localPosition, new Vector3(localPosition.x - 1f, localPosition.y - 1f, localPosition.z), AnimationType.WAIT);
		if (m_AnimationTimer >= 3f)
		{
			m_AnimationTimer = 0f;
			m_ByeByeFlag = true;
			m_AfterMoveState = State.WAITDEFAULT;
			SetCharaState(State.MOVESTART);
		}
	}

	protected void SetCatAnimationVector(Vector3 pos1, Vector3 pos2, AnimationType type)
	{
		if (!m_SpriteAnimation.IsPlaying(string.Empty))
		{
			bool flag = false;
			if (ShopLineManager.sInstance.m_VisitCats.Count > 0)
			{
				flag = ShopLineManager.sInstance.m_VisitCats[0] == base.gameObject && m_CharaState == State.WAITSHOP;
			}
			bool flag2 = pos1.x < pos2.x && !flag;
			m_Sprite.scale = ((!flag2) ? new Vector2(-0.01062f, 0.01062f) : new Vector2(0.01062f, 0.01062f));
			bool flag3 = pos1.y > pos2.y;
			string empty = string.Empty;
			switch (type)
			{
			case AnimationType.WAIT:
				empty = ((!flag3) ? "waitback" : "waitflont");
				break;
			case AnimationType.WALK:
				empty = ((!flag3) ? "backwalk" : "walk");
				break;
			case AnimationType.RUN:
				empty = ((!flag3) ? "runBack" : "runFlont");
				break;
			case AnimationType.GLAD:
				empty = "glad";
				break;
			default:
				empty = ((!flag3) ? "waitback" : "waitflont");
				break;
			}
			m_SpriteAnimation.Play(empty);
			SetOptionVector(flag3, flag2, empty);
		}
	}

	protected void SetOptionVector(bool isFront, bool isRight, string animationName)
	{
		foreach (Transform option in m_OptionList)
		{
			if (!m_CatLooks.m_OptionList.Contains(option.name))
			{
				continue;
			}
			CatOptionManager component = option.GetComponent<CatOptionManager>();
			if (component != null)
			{
				if (component.m_OptionType != CatOptionManager.PartType.SPECIAL || component.m_ViewSpecialFlag)
				{
					component.SetAnimation(isFront, animationName);
					option.GetComponent<exSprite>().scale = ((!isRight) ? new Vector2(-0.01062f, 0.01062f) : new Vector2(0.01062f, 0.01062f));
				}
			}
			else
			{
				option.gameObject.SetActive(false);
			}
		}
	}

	private void SetOptionFrame(float second)
	{
	}

	private List<SpecialPresentRateParam.InnerClass> ListShuffle(List<SpecialPresentRateParam.InnerClass> presentList)
	{
		System.Random random = new System.Random();
		int num = presentList.Count;
		while (num > 1)
		{
			num--;
			int index = random.Next(num + 1);
			SpecialPresentRateParam.InnerClass value = presentList[index];
			presentList[index] = presentList[num];
			presentList[num] = value;
		}
		return presentList;
	}

	private void AnimeEvent()
	{
	}
}
