using System.Collections;
using UnityEngine;

public class ScreenShotDialog : DialogBase
{
	private enum ScreenShotDialogType
	{
		ViewCapture = 0,
		Success = 1,
		InstallFailed = 2,
		CaptureFailed = 3,
		TweetFailed = 4
	}

	private static readonly float SPEECH_LEFT_OFFSET_Y = 130f;

	[SerializeField]
	private GameObject frame;

	[SerializeField]
	private GameObject enlargedFrame;

	[SerializeField]
	private Vector3 enlargedPhotoPoint;

	[SerializeField]
	private Vector3 currentEnlargedPhotoPosition;

	private bool m_PressTweetButton;

	[SerializeField]
	private GameObject m_captureView;

	[SerializeField]
	private GameObject m_successView;

	[SerializeField]
	private GameObject m_installFailedView;

	[SerializeField]
	private GameObject m_captureFailedView;

	[SerializeField]
	private GameObject m_tweetFailedView;

	[SerializeField]
	private MeshRenderer m_ScreenShot;

	[SerializeField]
	private MeshRenderer m_enlargedScreenShot;

	[SerializeField]
	private exSpriteBorder m_ScreenShotFrame;

	[SerializeField]
	private exSpriteBorder m_enlargedScreenShotFrame;

	[SerializeField]
	private TextMeshHelper m_TweetTopText;

	[SerializeField]
	private ScreenPlacement m_catCtrl;

	[SerializeField]
	private ScreenPlacement m_uiCtrl;

	[SerializeField]
	private Transform m_speechTarget;

	[SerializeField]
	private Transform m_speechLeft;

	private readonly float SCREEN_SHOT_BASE_HEIGHT = 380f;

	private readonly float FRAME_WIDE = 20f;

	private Texture2D m_capture;

	private ScreenShotDialogType m_curType;

	public override void ButtonReleased(ButtonManager iButton)
	{
		switch (iButton.name)
		{
		case "ButtonBack":
		case "CloseButton":
			if (m_curType == ScreenShotDialogType.TweetFailed || m_curType == ScreenShotDialogType.InstallFailed)
			{
				SetView(ScreenShotDialogType.ViewCapture);
			}
			else
			{
				UIController.CloseDialogNonAnimation(base.name);
			}
			break;
		case "ButtonTweet":
			if (!m_PressTweetButton)
			{
				m_PressTweetButton = true;
				Tweet();
			}
			break;
		case "Frame":
			StartCoroutine("ScreenShotScaling");
			break;
		case "EnlargedFrame":
			ResetScaling();
			break;
		}
	}

	protected override void Open()
	{
		m_PressTweetButton = false;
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
		WebRequest.sInstance.GetPresentList();
	}

	protected override void Close()
	{
	}

	protected override void FinishClose()
	{
		m_PressTweetButton = false;
		base.gameObject.SetActive(false);
		m_capture = null;
		m_ScreenShot.material.mainTexture = null;
		m_enlargedScreenShot.material = null;
	}

	public override bool IsMoneyEnable()
	{
		return false;
	}

	public void SetUp(Texture2D texture)
	{
		Camera camera = UICamera.Get();
		m_catCtrl.m_Camera = camera;
		m_uiCtrl.m_Camera = camera;
		m_catCtrl.Reposition();
		m_uiCtrl.Reposition();
		m_speechLeft.position = new Vector3(m_speechLeft.position.x, m_speechTarget.position.y + SPEECH_LEFT_OFFSET_Y, m_speechLeft.position.z);
		if (texture == null)
		{
			SetView(ScreenShotDialogType.CaptureFailed);
			return;
		}
		m_capture = texture;
		m_ScreenShot.material.mainTexture = texture;
		m_enlargedScreenShot.material = m_ScreenShot.material;
		float sCREEN_SHOT_BASE_HEIGHT = SCREEN_SHOT_BASE_HEIGHT;
		float num = (float)Screen.width / (float)Screen.height * SCREEN_SHOT_BASE_HEIGHT;
		m_ScreenShot.transform.localScale = new Vector3(num, sCREEN_SHOT_BASE_HEIGHT, 1f);
		m_enlargedScreenShot.transform.localScale = new Vector3(num + 1f, sCREEN_SHOT_BASE_HEIGHT + 1f, 1f);
		float x = m_ScreenShotFrame.scale.x;
		m_ScreenShotFrame.width = num / x + FRAME_WIDE;
		m_ScreenShotFrame.height = sCREEN_SHOT_BASE_HEIGHT / x + FRAME_WIDE;
		m_enlargedScreenShotFrame.width = num / x + FRAME_WIDE;
		m_enlargedScreenShotFrame.height = sCREEN_SHOT_BASE_HEIGHT / x + FRAME_WIDE;
		m_TweetTopText.SetTextByKeyString("TWITTER_CONFIRM_TOP_TEXT", true, string.Empty);
		SetView(ScreenShotDialogType.ViewCapture);
	}

	public IEnumerator ScreenShotScaling()
	{
		yield return new WaitForEndOfFrame();
		float enlargedPhotoWidth = 2f;
		float enlargedPhotoHeight = 2f;
		enlargedFrame.SetActive(true);
		frame.SetActive(false);
		yield return new WaitForEndOfFrame();
		iTween.MoveTo(enlargedFrame, iTween.Hash("x", enlargedPhotoPoint.x, "y", enlargedPhotoPoint.y, "time", 0.5f, "islocal", true));
		iTween.ScaleTo(enlargedFrame, iTween.Hash("x", enlargedPhotoWidth, "y", enlargedPhotoHeight, "time", 0.5f));
	}

	public void ResetScaling()
	{
		frame.SetActive(true);
		if (enlargedFrame.transform.GetComponent<iTween>() != null)
		{
			iTween[] components = enlargedFrame.transform.GetComponents<iTween>();
			iTween[] array = components;
			foreach (iTween obj in array)
			{
				Object.Destroy(obj);
			}
		}
		enlargedFrame.transform.localPosition = currentEnlargedPhotoPosition;
		enlargedFrame.transform.localScale = new Vector3(1f, 1f, 1f);
		enlargedFrame.SetActive(false);
	}

	public void Tweet()
	{
		m_PressTweetButton = false;
		try
		{
			string msg = SetTweetText();
			byte[] img = m_capture.EncodeToPNG();
			Singleton<NativeReceiver>.I.OnScreenShotShareSNS = EndTweet;
			switch (Native.ShareTwitter(msg, img))
			{
			case Native.ErrorCode.NOT_INSTALL:
				SetView(ScreenShotDialogType.InstallFailed);
				break;
			default:
				EndTweet(false);
				break;
			case Native.ErrorCode.SUCCESS:
				break;
			}
		}
		catch (UnityException)
		{
			SetView(ScreenShotDialogType.CaptureFailed);
		}
	}

	private void EndTweet(bool isSuccess)
	{
		if (!isSuccess)
		{
			SetView(ScreenShotDialogType.TweetFailed);
			return;
		}
		Native.TrackPageView("/sns/TwitterDialy");
		SetView(ScreenShotDialogType.Success);
	}

	private void SetView(ScreenShotDialogType type)
	{
		m_captureView.SetActive(type == ScreenShotDialogType.ViewCapture);
		m_successView.SetActive(type == ScreenShotDialogType.Success);
		m_installFailedView.SetActive(type == ScreenShotDialogType.InstallFailed);
		m_captureFailedView.SetActive(type == ScreenShotDialogType.CaptureFailed);
		m_tweetFailedView.SetActive(type == ScreenShotDialogType.TweetFailed);
		m_curType = type;
	}

	private string SetTweetText()
	{
		return string.Format(GameString.GetString("TWITTERDAIRY_TEXT0"), GameString.GetString("TWITTER_DEFAULT_TEXT"));
	}
}
