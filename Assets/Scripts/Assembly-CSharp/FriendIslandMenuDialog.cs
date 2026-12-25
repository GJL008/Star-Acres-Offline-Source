using System;
using System.Collections;
using UnityEngine;

public class FriendIslandMenuDialog : DialogBase
{
	private static FriendListInfoModel m_Model;

	private static Action m_OnPushedVisit;

	private static Action m_OnPushedRemove;

	[SerializeField]
	private FriendIslandIcon m_FriendIslandIcon_Prefab;

	[SerializeField]
	private Transform m_IslandIconLocater;

	[SerializeField]
	private TextMeshHelper m_IslandNameTextHelper;

	[SerializeField]
	private TextMeshHelper m_LikeTextHelper;

	private int m_CachedLikeCount = -1;

	private FriendIslandIcon m_FriendIslandIcon;

	private bool m_IsBlockingButton;

	protected new virtual void Update()
	{
		base.Update();
		if (m_Model == null || m_Model.friendDetail == null)
		{
			m_IslandNameTextHelper.text = string.Empty;
		}
		else
		{
			m_IslandNameTextHelper.text = m_Model.friendDetail.name;
		}
		if (m_Model != null && m_Model.friendDetail != null)
		{
			int likeCount = m_Model.friendDetail.likeCount;
			if (m_CachedLikeCount != likeCount)
			{
				m_CachedLikeCount = likeCount;
				m_LikeTextHelper.text = string.Format(GameString.GetString("FRIEND_ISLAND_POINT_TEXT"), likeCount.ToString());
			}
		}
	}

	public static void SetUp(FriendListInfoModel model, Action onPushedVisit, Action onPushedRemove)
	{
		m_Model = model;
		m_OnPushedVisit = onPushedVisit;
		m_OnPushedRemove = onPushedRemove;
	}

	protected override void StartOpen()
	{
		m_IsBlockingButton = false;
		if (m_Model != null)
		{
			SetUpMyIslandIcon();
		}
	}

	protected override void Open()
	{
	}

	protected override void FinishOpen()
	{
	}

	protected override void Opened()
	{
		CheckTouch();
	}

	protected override void StartClose()
	{
	}

	protected override void Close()
	{
	}

	protected override void FinishClose()
	{
		base.gameObject.SetActive(false);
		if (m_FriendIslandIcon != null)
		{
			UnityEngine.Object.Destroy(m_FriendIslandIcon.gameObject);
		}
		m_Model = null;
		m_OnPushedVisit = null;
	}

	public override void ButtonReleased(ButtonManager iButton)
	{
		if (m_IsBlockingButton)
		{
			return;
		}
		switch (iButton.name)
		{
		case "CloseButton":
			UIController.CloseDialog(base.name);
			break;
		case "VisitButton":
			if (m_OnPushedVisit != null)
			{
				m_OnPushedVisit();
			}
			UIController.CloseDialog(base.name);
			break;
		case "RemoveButton":
			UIController.OpenYesBackDialog(GameString.GetString("FRIEND_REMOVE_ASK"), GameString.GetString("FRIEND_REMOVE"), GameString.GetString("BACK"), () =>
			{
				m_IsBlockingButton = true;
				WebRequest.sInstance.FriendRemove(m_Model.friendDetail.userId, (FriendRemoveModel removeMode) =>
				{
					if (m_OnPushedRemove != null)
					{
						m_OnPushedRemove();
					}
					StartCoroutine(CloseDialog());
				}, () =>
				{
					m_IsBlockingButton = false;
				});
			}, () =>
			{
			});
			break;
		}
	}

	private Action OnPushNo()
	{
		return null;
	}

	private IEnumerator CloseDialog()
	{
		yield return new WaitForSeconds(0.05f);
		UIController.CloseDialog(base.name);
	}

	private void SetUpMyIslandIcon()
	{
		m_FriendIslandIcon = UnityEngine.Object.Instantiate(m_FriendIslandIcon_Prefab);
		m_FriendIslandIcon.transform.parent = m_IslandIconLocater;
		m_FriendIslandIcon.transform.localPosition = Vector3.zero;
		m_FriendIslandIcon.transform.localScale = Vector3.one;
		m_FriendIslandIcon.SetupIconOnly(m_Model, false);
		m_FriendIslandIcon.gameObject.SetActive(true);
	}

	public override bool IsMoneyEnable()
	{
		return false;
	}
}
