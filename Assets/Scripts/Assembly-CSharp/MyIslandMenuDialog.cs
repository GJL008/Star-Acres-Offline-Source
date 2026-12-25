using UnityEngine;

public class MyIslandMenuDialog : DialogBase
{
	[SerializeField]
	private FriendIslandIcon m_FriendIslandIcon_Prefab;

	[SerializeField]
	private Transform m_IslandIconLocater;

	[SerializeField]
	private TextMeshHelper m_LikeTextHelper;

	[SerializeField]
	private TextMeshHelper m_IslandNameTextHelper;

	[SerializeField]
	private exSpriteBorder m_FukidashiBg;

	[SerializeField]
	private Transform m_LikeObject;

	public exAtlas m_FriendAtlas;

	public exSprite m_LikeSprite;

	private int m_CachedLikeCount = -1;

	private FriendIslandIcon m_FriendIslandIcon;

	protected new virtual void Update()
	{
		base.Update();
		if (PlayerController.sInstance.m_MyIslandInfo == null || PlayerController.sInstance.m_MyIslandInfo.friendDetail == null)
		{
			m_IslandNameTextHelper.text = string.Empty;
		}
		else if (m_IslandNameTextHelper.text != PlayerController.sInstance.m_MyIslandInfo.friendDetail.name)
		{
			m_IslandNameTextHelper.text = PlayerController.sInstance.m_MyIslandInfo.friendDetail.name;
		}
		int likeCount = PlayerController.sInstance.m_MyIslandInfo.friendDetail.likeCount;
		if (m_CachedLikeCount != likeCount)
		{
			m_CachedLikeCount = likeCount;
			m_LikeTextHelper.text = likeCount.ToString();
			int length = likeCount.ToString().Length;
			m_FukidashiBg.width = Mathf.Max(275, 25 * length + 175);
			m_LikeObject.transform.localPosition = new Vector3(Mathf.Max(120, 25 * length + 20), 0f, -0.2f);
		}
	}

	protected override void StartOpen()
	{
		SetUpMyIslandIcon();
		if (Property.LanguageIndex != Property.LANGUAGES.JP && m_FriendAtlas != null && m_LikeSprite != null)
		{
			m_LikeSprite.SetSprite(m_FriendAtlas, m_FriendAtlas.GetIndexByName("like_text_yoko_en"), true);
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
			Object.Destroy(m_FriendIslandIcon.gameObject);
		}
	}

	public override void ButtonReleased(ButtonManager iButton)
	{
		switch (iButton.name)
		{
		case "CloseButton":
			UIController.CloseDialog(base.name);
			break;
		case "DecoButton":
			UIController.OpenDialog("DialogIslandDecoShop");
			break;
		case "ChangeNameButton":
			UIController.OpenDialog("DialogIslandName");
			break;
		}
	}

	private void SetUpMyIslandIcon()
	{
		m_FriendIslandIcon = Object.Instantiate(m_FriendIslandIcon_Prefab);
		m_FriendIslandIcon.transform.parent = m_IslandIconLocater;
		m_FriendIslandIcon.transform.localPosition = Vector3.zero;
		m_FriendIslandIcon.transform.localScale = Vector3.one;
		m_FriendIslandIcon.SetupIconOnly(PlayerController.sInstance.m_MyIslandInfo, true);
		m_FriendIslandIcon.gameObject.SetActive(true);
	}

	public override bool IsMoneyEnable()
	{
		return false;
	}
}
