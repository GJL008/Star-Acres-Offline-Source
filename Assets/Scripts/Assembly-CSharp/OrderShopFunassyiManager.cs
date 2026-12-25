using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OrderShopFunassyiManager : OrderShopCharaManager
{
	private const float TOUCH_ACTION_TIME = 1f;

	[SerializeField]
	private float WAIT_HEADBANGING;

	[SerializeField]
	private float WAIT_JUMPING;

	[SerializeField]
	private int HEADBANGING_SE_HYAHHA_COUNT = 2;

	[SerializeField]
	private float HEADBANGING_SE_HYAHHA_INTERVAL = 1f;

	[SerializeField]
	private int HEADBANGING_SE_SYU_COUNT = 4;

	[SerializeField]
	private float HEADBANGING_SE_SYU_INTERVAL = 0.1f;

	private bool m_WasTapped;

	public OrderShopModel.Funa GetSaveData()
	{
		OrderShopModel.Funa funa = new OrderShopModel.Funa();
		funa.id = m_OrderId;
		Vector3 localPosition = base.transform.localPosition;
		funa.x = localPosition.x;
		funa.y = localPosition.y;
		funa.z = localPosition.z;
		funa.specialItems = m_SpecialItemList;
		return funa;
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

	public void SetFunaParam(int orderId, State state, List<Vector3> positions, List<OrderShopModel.SpecialPresent> specialPresents = null)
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
			SetPearFunassyi();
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
			if (ShopLineManager.sInstance.m_VisitCats.Count > 0 && base.name == ShopLineManager.sInstance.m_VisitCats[0].name)
			{
				m_RandomVector = new Vector3(localPosition.x + ((!(Random.value < 0.05f)) ? 1f : (-1f)), localPosition.y + ((!(Random.value < 0.05f)) ? 1f : (-1f)), localPosition.z);
			}
			else
			{
				m_RandomVector = new Vector3(localPosition.x + ((!(Random.value < 0.05f)) ? (-1f) : 1f), localPosition.y + ((!(Random.value < 0.05f)) ? (-1f) : 1f), localPosition.z);
			}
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
		string animationName = string.Empty;
		switch (type)
		{
		case AnimationType.WAIT:
			if (Singleton<DialogManager>.I.ForefrontPanel == null && GetComponent<Renderer>().isVisible)
			{
				float value = Random.value;
				if (value < WAIT_HEADBANGING)
				{
					animationName = ((!flag2) ? "FunassyiHeadbangingTurn" : "FunassyiHeadbanging");
				}
				else if (value < WAIT_HEADBANGING + WAIT_JUMPING)
				{
					animationName = ((!flag2) ? "FunassyiJumpTurn" : "FunassyiJump");
				}
				else if (flag3 && flag2)
				{
					animationName = "FunassyiWaitFront";
				}
				else if (flag3 && !flag2)
				{
					animationName = "FunassyiWaitFrontTurn";
				}
				else if (!flag3 && flag2)
				{
					animationName = "FunassyiWaitBackTurn";
				}
				else if (!flag3 && !flag2)
				{
					animationName = "FunassyiWaitBack";
				}
			}
			else if (flag3 && flag2)
			{
				animationName = "FunassyiWaitFront";
			}
			else if (flag3 && !flag2)
			{
				animationName = "FunassyiWaitFrontTurn";
			}
			else if (!flag3 && flag2)
			{
				animationName = "FunassyiWaitBackTurn";
			}
			else if (!flag3 && !flag2)
			{
				animationName = "FunassyiWaitBack";
			}
			break;
		case AnimationType.WALK:
			if (flag3 && flag2)
			{
				animationName = "FunassyiWalkFront";
			}
			else if (flag3 && !flag2)
			{
				animationName = "FunassyiWalkFrontTurn";
			}
			else if (!flag3 && flag2)
			{
				animationName = "FunassyiWalkBackTurn";
			}
			else if (!flag3 && !flag2)
			{
				animationName = "FunassyiWalkBack";
			}
			break;
		case AnimationType.RUN:
			if (flag3 && flag2)
			{
				animationName = "FunassyiRunFront";
			}
			else if (flag3 && !flag2)
			{
				animationName = "FunassyiRunFrontTurn";
			}
			else if (!flag3 && flag2)
			{
				animationName = "FunassyiRunBackTurn";
			}
			else if (!flag3 && !flag2)
			{
				animationName = "FunassyiRunBack";
			}
			break;
		case AnimationType.GLAD:
			animationName = ((!flag2) ? "FunassyiJumpTurn" : "FunassyiJump");
			break;
		default:
			if (flag3 && flag2)
			{
				animationName = "FunassyiWaitFront";
			}
			else if (flag3 && !flag2)
			{
				animationName = "FunassyiWaitFrontTurn";
			}
			else if (!flag3 && flag2)
			{
				animationName = "FunassyiWaitBackTurn";
			}
			else if (!flag3 && !flag2)
			{
				animationName = "FunassyiWaitBack";
			}
			break;
		}
		m_SpriteAnimation.Play(animationName);
		SetOptionVector(flag3, flag2, animationName);
	}

	private IEnumerator _HeadBangingSEHyahha()
	{
		for (int index = 0; index < HEADBANGING_SE_HYAHHA_COUNT; index++)
		{
			EL_Singleton<SoundManager>.GetInstance().Play(FunassyiSettings.I.GetSEHeadBanging1());
			yield return new WaitForSeconds(HEADBANGING_SE_HYAHHA_INTERVAL);
		}
	}

	private IEnumerator _HeadBangingSESyu()
	{
		for (int index = 0; index < HEADBANGING_SE_SYU_COUNT; index++)
		{
			EL_Singleton<SoundManager>.GetInstance().Play(FunassyiSettings.I.GetSEHeadBanging2());
			yield return new WaitForSeconds(HEADBANGING_SE_SYU_INTERVAL);
		}
	}

	public void TapFunassyi()
	{
		if (!FriendIslandController.In())
		{
			return;
		}
		if (Random.value > 0.7f)
		{
			EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.Funassyi01);
		}
		else if (Random.value > 0.5f)
		{
			EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.Funassyi07);
		}
		else if (Random.value > 0.5f)
		{
			EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.Funassyi21);
		}
		else
		{
			EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.Funassyi23);
		}
		if (FriendIslandController.IsFunassyi && !m_WasTapped)
		{
			TouchController.m_TouchableFlag = false;
			WebRequest.sInstance.GetFunassyiItem((FunassyiGetItemModel result) =>
			{
				m_WasTapped = true;
				StartCoroutine(_DelayOpenOkDialog());
				TouchController.m_TouchableFlag = true;
			}, () =>
			{
				m_WasTapped = false;
				TouchController.m_TouchableFlag = true;
			});
		}
	}

	private IEnumerator _DelayOpenOkDialog()
	{
		yield return new WaitForSeconds(1f);
		UIController.OpenOkDialogStartCoroutine(null, GameString.GetString("FUNASSYIPEAR_GET_TEXT"), null);
	}

	private void SetPearFunassyi()
	{
		OrderList.InnerClass innerClass = GameController.sInstance.m_OrderList.Param[m_OrderId];
		if (EventController.IsFunassyiPearEventEnable() && m_SpecialItemList.Count < 1 && Random.value < FunassyiSettings.ORDER_PEARFUNASSYI_RATE)
		{
			Pair<ItemList, int> pair = FunassyiSettings.I.LotOrderPearFunassyi();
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
