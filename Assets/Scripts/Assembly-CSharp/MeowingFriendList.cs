using UnityEngine;

public class MeowingFriendList : MonoBehaviour
{
	[SerializeField]
	private TextMeshHelper m_Lv;

	[SerializeField]
	private TextMeshHelper m_IslandName;

	private FriendListInfoModel m_FriendModel;

	public FriendListInfoModel FriendModel
	{
		get
		{
			return m_FriendModel;
		}
	}

	public void SetParam(FriendListInfoModel model)
	{
		m_FriendModel = model;
		InitObject();
	}

	private void InitObject()
	{
		GetComponent<ButtonManager>().CallBackClass = base.gameObject.GetComponentInParents<SearchMeowingDialog>().gameObject;
		m_Lv.SetText(m_FriendModel.friendDetail.lv.ToString());
		m_IslandName.SetText(m_FriendModel.friendDetail.name);
	}
}
