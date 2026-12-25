using UnityEngine;

public class Tutorial_Fireworks : MonoBehaviour
{
	private const int EXTEND_FIELD_MAX_LV = 5;

	private const int SHOP_MAX_LV = 5;

	[SerializeField]
	private FriendIslandIcon m_FriendIslandIcon_Prefab;

	[SerializeField]
	private Transform m_IslandIconLocater;

	private FriendIslandIcon m_FriendIslandIcon;

	private void Awake()
	{
		SetUpIslandIcon();
	}

	private void SetUpIslandIcon()
	{
		m_FriendIslandIcon = Object.Instantiate(m_FriendIslandIcon_Prefab);
		m_FriendIslandIcon.transform.parent = m_IslandIconLocater;
		m_FriendIslandIcon.transform.localPosition = Vector3.zero;
		m_FriendIslandIcon.transform.localScale = new Vector3(0.6f, 0.6f, 1f);
		m_FriendIslandIcon.Setup(null, CreateDummyIsland(), true, Vector2.one, false, true, true);
		m_FriendIslandIcon.gameObject.SetActive(true);
	}

	private FriendListInfoModel CreateDummyIsland()
	{
		FriendListInfoModel friendListInfoModel = new FriendListInfoModel();
		friendListInfoModel.friendDetail = new FriendListDetailModel();
		friendListInfoModel.friendDetail.userId = 0;
		friendListInfoModel.friendDetail.name = string.Empty;
		friendListInfoModel.friendDetail.likeCount = 0;
		friendListInfoModel.friendDetail.lv = 1;
		friendListInfoModel.friendDetail.extendFieldLv = 5;
		friendListInfoModel.friendDetail.shopLv = 5;
		friendListInfoModel.friendDetail.address = string.Empty;
		friendListInfoModel.fireworks = new FireworksInfoModel();
		friendListInfoModel.fireworks.on = true;
		friendListInfoModel.fireworks.typeId = 0;
		friendListInfoModel.fireworks.limit = int.MaxValue;
		return friendListInfoModel;
	}
}
