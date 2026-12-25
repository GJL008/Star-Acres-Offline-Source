using UnityEngine;

public class SpeechManager : MonoBehaviour
{
	public TextMeshHelper m_SpeechTextMesh;

	public GameObject m_SpeechBg;

	public GameObject m_NextButton;

	public static bool m_SpeechingFlag;

	private Camera m_UICamera;

	private Vector3 m_PrevInputPosition;

	private TutorialController.SpeechCallBack m_Callback;

	private string m_SpeechText;

	private float m_Timer;

	private bool m_DelayFlag;

	private float m_DelayTime;

	private bool m_TextAnimationFlag;

	public Material m_ShopOrderAtlasMat;

	public static void ResetStaticValues()
	{
		m_SpeechingFlag = false;
	}

	public void SetSpeechText(string speech)
	{
		m_SpeechText = speech;
	}

	public void ButtonReleased(ButtonManager iButton)
	{
		switch (iButton.name)
		{
		case "ColliderBox":
			OnEscape();
			break;
		}
	}

	private void Start()
	{
		TextureManager.Retain(m_ShopOrderAtlasMat);
		TouchController.m_TouchableFlag = false;
		m_SpeechingFlag = true;
		GameController.m_Quit = false;
	}

	private void Update()
	{
		if (!m_DelayFlag)
		{
			m_Timer += Time.deltaTime;
			if (m_Timer > m_DelayTime)
			{
				m_SpeechBg.SetActive(true);
				m_SpeechTextMesh.SetText(m_SpeechText);
				m_SpeechTextMesh.m_SpeechFlag = true;
				m_DelayFlag = true;
			}
		}
		else
		{
			if (TextMeshHelper.m_IsFinished && !m_NextButton.activeSelf)
			{
				m_NextButton.SetActive(true);
			}
			CheckTouch();
		}
		if (Input.GetKeyDown(KeyCode.Escape))
		{
			OnEscape();
		}
	}

	public void SetParam(TutorialController.SpeechCallBack callback, string TextId, Camera UICamera, float delay = 0f, string key0 = "", string key1 = "", string key2 = "")
	{
		m_Callback = callback;
		if (string.IsNullOrEmpty(key0))
		{
			m_SpeechText = GameString.GetString(TextId);
		}
		else if (!string.IsNullOrEmpty(key1) && !string.IsNullOrEmpty(key2))
		{
			m_SpeechText = string.Format(GameString.GetString(TextId), GameString.GetString(key0), GameString.GetString(key1), GameString.GetString(key2));
		}
		else if (!string.IsNullOrEmpty(key1))
		{
			m_SpeechText = string.Format(GameString.GetString(TextId), GameString.GetString(key0), GameString.GetString(key1));
		}
		Vector3 localPosition = m_SpeechTextMesh.transform.localPosition;
		switch (CountChar(m_SpeechText, "\n"))
		{
		case 0:
			localPosition = new Vector3(localPosition.x, 20f, localPosition.z);
			break;
		case 1:
			localPosition = new Vector3(localPosition.x, 50f, localPosition.z);
			break;
		case 2:
			localPosition = new Vector3(localPosition.x, 80f, localPosition.z);
			break;
		case 3:
			localPosition = new Vector3(localPosition.x, 110f, localPosition.z);
			break;
		case 4:
			localPosition = new Vector3(localPosition.x, 140f, localPosition.z);
			break;
		}
		m_SpeechTextMesh.transform.localPosition = localPosition;
		m_UICamera = UICamera;
		m_DelayTime = delay;
		m_SpeechBg.SetActive(false);
		m_NextButton.SetActive(false);
	}

	private int CountChar(string s, string target)
	{
		return s.Length - s.Replace(target, string.Empty).Length;
	}

	private void EndSpeech()
	{
		if (Singleton<DialogManager>.I.ForefrontPanel == null)
		{
			TouchController.m_TouchableFlag = true;
		}
		TextureManager.Release(m_ShopOrderAtlasMat);
		m_Callback(base.gameObject);
		m_SpeechingFlag = false;
		GameController.m_Quit = true;
	}

	public void CheckTouch()
	{
		Ray ray = m_UICamera.ScreenPointToRay(Input.mousePosition);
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

	private void OnEscape()
	{
		if (!TextMeshHelper.m_IsFinished)
		{
			m_SpeechTextMesh.SpeechFinish();
		}
		else
		{
			EndSpeech();
		}
	}
}
