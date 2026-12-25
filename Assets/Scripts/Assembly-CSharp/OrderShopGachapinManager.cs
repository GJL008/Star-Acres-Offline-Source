using System.Collections.Generic;
using UnityEngine;

public class OrderShopGachapinManager : OrderShopCharaManager
{
	private const float TOUCH_ACTION_TIME = 1f;

	private const float WAIT_POSE_RATE = 0.04f;

	private const float WAIT_JUMP_RATE = 0.04f;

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

	public OrderShopModel.EventVisitor GetSaveData()
	{
		OrderShopModel.EventVisitor eventVisitor = new OrderShopModel.EventVisitor();
		eventVisitor.OrderId = m_OrderId;
		Vector3 localPosition = base.transform.localPosition;
		eventVisitor.x = localPosition.x;
		eventVisitor.y = localPosition.y;
		eventVisitor.z = localPosition.z;
		eventVisitor.SpecialItems = m_SpecialItemList;
		return eventVisitor;
	}

	public void SetEventCharaParam(int orderId, State state, List<Vector3> positions, List<OrderShopModel.SpecialPresent> specialPresents = null)
	{
		m_OrderId = orderId;
		m_CatLooks = new CatLooks(this);
		SetCharaState(state);
		m_LastPos = base.transform.localPosition;
		m_TargetPosList = positions;
		m_TargetPos = m_TargetPosList[0];
		m_TargetPosList.RemoveAt(0);
		m_AfterMoveState = State.WAITSHOP;
		m_SpecialItemList.Clear();
		if (specialPresents == null)
		{
			SetSpecialItem();
		}
		else
		{
			m_SpecialItemList = specialPresents;
		}
		m_RndSeed = Mathf.CeilToInt(1000f * Random.value);
	}

	protected new void WaitShop()
	{
		m_AnimationTimer += Time.deltaTime;
		SetCatAnimationVector(base.transform.localPosition, m_RandomVector, AnimationType.WAIT);
		if (m_AnimationTimer >= m_ChangeTime)
		{
			m_AnimationTimer = 0f;
			m_ChangeTime = Random.Range(2f, 10f);
			Vector3 localPosition = base.transform.localPosition;
			m_RandomVector = new Vector3(localPosition.x + ((!(Random.value < 0.5f)) ? (-1f) : 1f), localPosition.y + ((!(Random.value < 0.05f)) ? (-1f) : 1f), localPosition.z);
		}
	}

	protected new void ClearMotion()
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

	protected new void ByeByeMotion()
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

	protected new void MoveStart()
	{
		m_AnimationTimer += Time.deltaTime * ((!m_ByeByeFlag) ? 3f : 1f) / Vector3.Distance(m_LastPos, m_TargetPos);
		base.transform.localPosition = Vector3.Lerp(m_LastPos, m_TargetPos, m_AnimationTimer);
		SetCatAnimationVector(m_LastPos, m_TargetPos, m_ByeByeFlag ? AnimationType.WALK : AnimationType.RUN);
		if (1f <= m_AnimationTimer)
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

	protected new void SetCatAnimationVector(Vector3 pos1, Vector3 pos2, AnimationType type)
	{
		if (m_SpriteAnimation.IsPlaying(string.Empty))
		{
			return;
		}
		bool flag = false;
		if (0 < ShopLineManager.sInstance.m_VisitCats.Count)
		{
			flag = ShopLineManager.sInstance.m_VisitCats[0] == base.gameObject && m_CharaState == State.WAITSHOP;
		}
		bool flag2 = pos1.x < pos2.x && !flag;
		bool flag3 = pos1.y > pos2.y;
		string empty = string.Empty;
		switch (type)
		{
		case AnimationType.WAIT:
		{
			if (!(Singleton<DialogManager>.I.ForefrontPanel == null) || !GetComponent<Renderer>().isVisible)
			{
				empty = ((!flag3) ? "GachapinWaitBack" : "GachapinWaitFront");
				break;
			}
			float value = Random.value;
			empty = ((!(value < 0.04f)) ? ((!(value < 0.08f)) ? ((!flag3) ? "GachapinWaitBack" : "GachapinWaitFront") : "GachapinPose") : "GachapinJump");
			break;
		}
		case AnimationType.WALK:
			empty = "GachapinWalkFront";
			break;
		case AnimationType.RUN:
			empty = ((!flag3) ? "GachapinRunBack" : "GachapinRunFront");
			break;
		case AnimationType.GLAD:
			empty = "GachapinJump";
			break;
		default:
			empty = ((!flag3) ? "GachapinWaitBack" : "GachapinWaitFront");
			break;
		}
		if (flag3)
		{
			if (m_Sprite.isHFlipped && flag2)
			{
				m_Sprite.scale = new Vector2(m_Sprite.scale.x * -1f, m_Sprite.scale.y);
			}
			else if (!m_Sprite.isHFlipped && !flag2)
			{
				m_Sprite.scale = new Vector2(m_Sprite.scale.x * -1f, m_Sprite.scale.y);
			}
		}
		else if (!m_Sprite.isHFlipped && flag2)
		{
			m_Sprite.scale = new Vector2(m_Sprite.scale.x * -1f, m_Sprite.scale.y);
		}
		else if (m_Sprite.isHFlipped && !flag2)
		{
			m_Sprite.scale = new Vector2(m_Sprite.scale.x * -1f, m_Sprite.scale.y);
		}
		m_SpriteAnimation.Play(empty);
		SetOptionVector(flag3, flag2, empty);
	}

	public void TapFunassyi()
	{
		if (!FriendIslandController.In())
		{
		}
	}

	private void SetSpecialItem()
	{
		OrderList.InnerClass innerClass = GameController.sInstance.m_OrderList.Param[m_OrderId];
		if (EventController.IsPKidsCoinEventEnable() && m_SpecialItemList.Count < 1 && Random.value < PKidsSettings.ORDER_PKIDSCOIN_RATE)
		{
			Pair<ItemList, int> pair = PKidsSettings.I.LotOrderPKidsCoin();
			m_SpecialItemList.Add(new OrderShopModel.SpecialPresent
			{
				ItemId = (int)pair.Key,
				ItemCount = pair.Value
			});
		}
		if (m_SpecialItemList.Count == 0)
		{
			m_SpecialItemList.Add(new OrderShopModel.SpecialPresent
			{
				ItemId = -1
			});
		}
	}
}
