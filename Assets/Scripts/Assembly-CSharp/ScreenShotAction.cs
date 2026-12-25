using UnityEngine;

public class ScreenShotAction : CustomButtonAction
{
	public static readonly int TWEET_UNLOCK_LEVEL = 10;

	[SerializeField]
	private TweetShare m_captureCtrl;

	public override void OnTouched(ButtonManager iButton)
	{
		EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.Screenshot);
		m_captureCtrl.Tap(iButton);
	}
}
