using UnityEngine;

public class ServerStatusController : MonoBehaviour
{
	public static ServerStatusController sInstance;

	private void Awake()
	{
		sInstance = this;
	}

	public void SetServerStatus()
	{
		if (EventController.sInstance != null)
		{
			EventController.sInstance.ResetCampaignParameter();
			EventController.sInstance.ShopDecoPartsUpdateForOffline();
		}
		ExplorerParameterModel.IsEnable = false;
		SetConnectionIcon(true);
	}

	private void SetConnectionIcon(bool flag)
	{
		WebRequest.sInstance.m_VisibleConnectingPanel = flag;
	}
}
