using System.Collections;
using UnityEngine;

public class ServerParameterController : EL_Singleton<ServerParameterController>
{
	public FunassyiServerParameterModel FUNASSYI_PEAR_EVENT_PARAM;

	public PKidsServerParameterModel PKIDS_EVENT_PARAM;

	public static ServerParameterController I
	{
		get
		{
			return EL_Singleton<ServerParameterController>.GetInstance();
		}
	}

	protected override void Initialize()
	{
	}

	private void Start()
	{
		if (FUNASSYI_PEAR_EVENT_PARAM != null) FUNASSYI_PEAR_EVENT_PARAM.IsEnable = false;
		FisherySettingsModel.IsEnable = false;
		if (PKIDS_EVENT_PARAM != null) PKIDS_EVENT_PARAM.IsEnable = false;
		ServerParameterLoadState.m_HasServerParamLoaded = true;
		ServerParameterLoadState.m_IsServerRequestSuccess = false;
	}

	public void SetParameters()
	{
		if (FUNASSYI_PEAR_EVENT_PARAM != null)
		{
			FUNASSYI_PEAR_EVENT_PARAM.SetFunassyiParameters();
		}
		if (PKIDS_EVENT_PARAM != null)
		{
			PKIDS_EVENT_PARAM.SetPKidsParameters();
		}
	}
}
