using System;
using UnityEngine;

public class LineMatchingMenuDialog : DialogBase
{
	public enum ErrorType
	{
		MYSELF = 0,
		GETFAIL = 1,
		ENCRYPTIONERROR = 2
	}

	[SerializeField]
	public TextMeshHelper m_IslandNameText;

	[SerializeField]
	public TextMeshHelper m_LikeCountText;

	[SerializeField]
	private Transform m_IslandIconLocater;

	[SerializeField]
	private FriendIslandIcon m_FriendIslandIcon_Prefab;

	[SerializeField]
	private GameObject SuccessObject;

	[SerializeField]
	private GameObject FailureObject;

	[SerializeField]
	private TextMeshHelper m_ErrorText;

	[SerializeField]
	private exAtlas m_FriendAtlas;

	[SerializeField]
	private exSprite m_LineSprite;

	private FriendIslandIcon m_FriendIslandIcon;

	private bool m_SuccessFlag;

	private int m_UserId;

	public static bool forceSetUserId;

	private FriendIslandFromUserIdModel m_FriendIslandFromUserIdModel;

	protected override void StartOpen()
	{
		ParamReset();
		if (!forceSetUserId)
		{
			GetFriendInfo();
		}
		else
		{
			ForceSetUserId();
		}
		GetFriendListInfoModel();
		if (Property.LanguageIndex != Property.LANGUAGES.JP && m_LineSprite != null && m_FriendAtlas != null)
		{
			m_LineSprite.SetSprite(m_FriendAtlas, m_FriendAtlas.GetIndexByName("like_text_yoko_en"), true);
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
		LINEMatching.ClearPartnerLineToken();
	}

	protected override void Close()
	{
	}

	protected override void FinishClose()
	{
		base.gameObject.SetActive(false);
		forceSetUserId = false;
	}

	public override void ButtonReleased(ButtonManager iButton)
	{
		switch (iButton.name)
		{
		case "CloseButton":
			UIController.CloseDialog(base.name);
			break;
		case "FriendOKButton":
			Debug.Log("FriendOK");
			if (!m_SuccessFlag)
			{
				break;
			}
			if (UIController.sInstance != null)
			{
				UIController.CloseDialog(base.name, () =>
				{
					FriendIslandController.MoveIsland(m_UserId.ToString(), m_FriendIslandFromUserIdModel.friendIsland.friendDetail);
				});
			}
			else
			{
				UIController.CloseDialog(base.name, () =>
				{
					BootController.sInstance.GameStartLineMatching(m_UserId.ToString(), m_FriendIslandFromUserIdModel.friendIsland.friendDetail);
				});
			}
			break;
		case "RetryButton":
			GetFriendListInfoModel();
			break;
		}
	}

	private void SetUpFriendIslandIcon()
	{
		m_FriendIslandIcon = UnityEngine.Object.Instantiate(m_FriendIslandIcon_Prefab);
		m_FriendIslandIcon.transform.parent = m_IslandIconLocater;
		m_FriendIslandIcon.transform.localPosition = Vector3.zero;
		m_FriendIslandIcon.transform.localScale = Vector3.one;
		m_FriendIslandIcon.SetupIconOnly(m_FriendIslandFromUserIdModel.friendIsland, true);
		m_FriendIslandIcon.gameObject.SetActive(true);
		m_IslandNameText.SetText(m_FriendIslandFromUserIdModel.friendIsland.friendDetail.name);
		m_LikeCountText.SetText(m_FriendIslandFromUserIdModel.friendIsland.friendDetail.likeCount.ToString());
	}

	public void GetFriendInfo()
	{
		string partnerLineToken = LINEMatching.GetPartnerLineToken();
		Debug.Log("value_in_game:" + partnerLineToken);
		string text = "0";
		try
		{
			text = Encryption.DecryptRJ256(partnerLineToken);
		}
		catch (Exception)
		{
			GetFriendListInfoModelFailed(ErrorType.ENCRYPTIONERROR);
		}
		Debug.Log("userId_in_game:" + text);
		int userId = int.Parse(text);
		m_UserId = userId;
	}

	public void GetFriendListInfoModelSuccessd(FriendIslandFromUserIdModel result)
	{
		Debug.Log("Success");
		m_FriendIslandFromUserIdModel = result;
		m_SuccessFlag = true;
		SuccessObject.SetActive(true);
		FailureObject.SetActive(false);
		SetUpFriendIslandIcon();
	}

	public void GetFriendListInfoModelFailed(ErrorType error)
	{
		Debug.Log("Failed");
		m_SuccessFlag = false;
		SuccessObject.SetActive(false);
		FailureObject.SetActive(true);
		switch (error)
		{
		case ErrorType.ENCRYPTIONERROR:
			m_ErrorText.SetText(GameString.GetString("INVITE_MYISLAND_ERROR_TEXT3"));
			break;
		case ErrorType.GETFAIL:
			m_ErrorText.SetText(GameString.GetString("INVITE_MYISLAND_ERROR_TEXT3"));
			break;
		case ErrorType.MYSELF:
			m_ErrorText.SetText(GameString.GetString("INVITE_MYISLAND_ERROR_TEXT2"));
			break;
		}
	}

	public void GetFriendListInfoModel()
	{
		Debug.Log("Request");
		if (m_UserId == PlayerController.GetUserId())
		{
			GetFriendListInfoModelFailed(ErrorType.MYSELF);
		}
		else if (m_UserId > 0)
		{
			Debug.Log("Send Request");
			WebRequest.sInstance.GetFriendIslandData(m_UserId, (FriendIslandFromUserIdModel result) =>
			{
				GetFriendListInfoModelSuccessd(result);
			}, () =>
			{
				GetFriendListInfoModelFailed(ErrorType.ENCRYPTIONERROR);
			});
		}
		else
		{
			Debug.Log("UserIdError");
			GetFriendListInfoModelFailed(ErrorType.GETFAIL);
		}
	}

	private void ParamReset()
	{
		Debug.Log("Reset Params");
		m_FriendIslandFromUserIdModel = null;
		m_SuccessFlag = false;
		if (!forceSetUserId)
		{
			m_UserId = 0;
		}
	}

	private void UIReset()
	{
		SuccessObject.SetActive(false);
		FailureObject.SetActive(false);
	}

	public override bool IsMoneyEnable()
	{
		return false;
	}

	private void ForceSetUserId()
	{
		m_UserId = -1;
		Debug.Log("UserId@LineMatchingMenu:" + m_UserId);
	}
}
