using UnityEngine;

public class SpeechCaptainLine : MonoBehaviour
{
	private bool m_IsPlayingCloseAnim;

	private Vector3 m_PrevInputPosition;

	private int m_UserId;

	private bool m_TouchOKFlag;

	public GameObject LineObjects;

	public GameObject RetryObjects;

	public GameObject m_LineButton;

	public GameObject m_WhatsappButton;

	private void Start()
	{
		GetComponent<Animation>().Play("OpenDialog");
		CheckInstallLine();
		CheckInstallWhatsApp();
		m_UserId = PlayerController.GetUserId();
		if (m_UserId <= 0)
		{
			GetUserId();
		}
		else
		{
			m_TouchOKFlag = true;
			LineObjectsUISet();
		}
		Debug.Log(m_UserId);
	}

	private void Update()
	{
		if (m_TouchOKFlag)
		{
			CheckTouch();
		}
		if (Input.GetKeyDown(KeyCode.Escape))
		{
			Close();
		}
		if (m_IsPlayingCloseAnim && !GetComponent<Animation>().IsPlaying("CloseDialog"))
		{
			Object.Destroy(base.gameObject);
		}
	}

	public void GetUserId()
	{
		WebRequest.sInstance.GetUserData((UserMyModel result) =>
		{
			SuccessAction(result);
		}, () =>
		{
			FailedActtion();
		});
	}

	public void SuccessAction(UserMyModel result)
	{
		m_UserId = result.my.id;
		if (PlayerController.GetUserId() <= 0)
		{
			PlayerController.SetUserId(m_UserId);
		}
		m_TouchOKFlag = true;
		LineObjectsUISet();
	}

	public void FailedActtion()
	{
		m_TouchOKFlag = true;
		RetryObjectsUISet();
	}

	public void ButtonReleased(ButtonManager iButton)
	{
		switch (iButton.name)
		{
		case "LINEButton":
			PostLine();
			break;
		case "FBButton":
			PostFaceBook();
			break;
		case "MailButton":
			PostMail();
			break;
		case "TwitterButton":
			PostTwitter();
			break;
		case "WhatsAppButton":
			PostWhatsApp();
			break;
		case "CopyButton":
		{
			Debug.Log("copy");
			string text = string.Format(GameString.GetString("FRIEND_ISLAND_LINE_INVITE_TEXT"), LINEMatching.GetInvitationUrl(m_UserId.ToString()), "http://s.colo.pl/r/h/e/");
			Native.CopyText(text);
			UIController.OpenOkDialogStartCoroutine(string.Empty, GameString.GetString("FRIEND_INVITE_COPY_TEXT"), null);
			break;
		}
		case "CloseButton":
			Close();
			break;
		case "RetryButton":
			m_TouchOKFlag = false;
			GetUserId();
			break;
		}
	}

	public void CheckTouch()
	{
		Ray ray = TouchController.sInstance.m_UICamera.ScreenPointToRay(Input.mousePosition);
		RaycastHit hitInfo;
		if (Physics.Raycast(ray, out hitInfo))
		{
			TouchPhase touchPhase = TouchPhase.Canceled;
			Vector3 zero = Vector3.zero;
			if (Input.touchCount > 0)
			{
				touchPhase = Input.GetTouch(0).phase;
				zero = Input.GetTouch(0).position;
			}
			else if (Input.GetMouseButtonDown(0))
			{
				touchPhase = TouchPhase.Began;
				m_PrevInputPosition = Input.mousePosition;
			}
			else if (m_PrevInputPosition == Input.mousePosition && Input.GetMouseButton(0))
			{
				touchPhase = TouchPhase.Stationary;
				zero = Input.mousePosition;
			}
			else if (m_PrevInputPosition != Input.mousePosition && Input.GetMouseButton(0))
			{
				touchPhase = TouchPhase.Moved;
				zero = Input.mousePosition;
			}
			else if (Input.GetMouseButtonUp(0))
			{
				touchPhase = TouchPhase.Ended;
			}
			switch (touchPhase)
			{
			case TouchPhase.Began:
				ButtonCheck(hitInfo, "Began");
				break;
			case TouchPhase.Moved:
				ButtonCheck(hitInfo, "Moved");
				break;
			case TouchPhase.Ended:
				ButtonCheck(hitInfo, "Ended");
				break;
			}
		}
	}

	public void ButtonCheck(RaycastHit hitObj, string touchType)
	{
		ButtonManager component = hitObj.transform.GetComponent<ButtonManager>();
		if (!(component != null))
		{
			return;
		}
		switch (touchType)
		{
		case "Began":
			if (component.MethodToInvoke != null)
			{
				component.OnTouchBeganCallBack();
			}
			break;
		case "Moved":
			if (component.MethodToMoved != null)
			{
				component.OnTouchMoveCallBack();
			}
			break;
		case "Ended":
			if (component.MethodToEnded != null)
			{
				component.OnTouchEndCallBack();
			}
			break;
		}
	}

	public void LineObjectsUISet()
	{
		Debug.Log("userId:" + m_UserId);
		LineObjects.SetActive(true);
		RetryObjects.SetActive(false);
	}

	public void RetryObjectsUISet()
	{
		LineObjects.SetActive(false);
		RetryObjects.SetActive(true);
	}

	public void PostLine()
	{
		string message = string.Format(GameString.GetString("FRIEND_ISLAND_LINE_INVITE_TEXT"), LINEMatching.GetInvitationUrl(m_UserId.ToString()), "http://s.colo.pl/r/h/e/");
		Native.PostLine(message);
	}

	public void PostMail()
	{
		string showText = string.Format(GameString.GetString("FRIEND_ISLAND_LINE_INVITE_TEXT"), LINEMatching.GetInvitationUrl(m_UserId.ToString()), "http://s.colo.pl/r/h/e/");
		Native.OpenMail(GameString.GetString("FRIEND_ISLAND_INVATE_LINE_TITLE"), showText, string.Empty);
	}

	public void PostTwitter()
	{
		string message = string.Format(GameString.GetString("FRIEND_ISLAND_LINE_INVITE_TEXT"), LINEMatching.GetInvitationUrl(m_UserId.ToString()), "http://s.colo.pl/r/h/e/");
		Native.PostTwitter(message);
	}

	public void PostFaceBook()
	{
		string description = string.Format(GameString.GetString("FRIEND_ISLAND_LINE_INVITE_TEXT"), LINEMatching.GetInvitationUrl(m_UserId.ToString()), "http://s.colo.pl/r/h/e/");
		Native.postFacebook(LINEMatching.GetInvitationUrl(m_UserId.ToString()), GameString.GetString("GAME_TITLE"), description, string.Empty, GameString.GetString("SHARE_ICON_URL"));
	}

	public void PostWhatsApp()
	{
		string message = string.Format(GameString.GetString("FRIEND_ISLAND_LINE_INVITE_TEXT"), LINEMatching.GetInvitationUrl(m_UserId.ToString()), "http://s.colo.pl/r/h/e/");
		Native.PostWhatsApp(message);
	}

	private void Close()
	{
		m_IsPlayingCloseAnim = true;
		GetComponent<Animation>().Play("CloseDialog");
	}

	private void CheckInstallLine()
	{
		m_LineButton.SetActive(Native.checkInstallPackage("jp.naver.line.android"));
	}

	private void CheckInstallWhatsApp()
	{
		m_WhatsappButton.SetActive(Native.checkInstallPackage("com.whatsapp"));
	}
}
