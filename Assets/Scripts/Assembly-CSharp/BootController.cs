using System.Collections;
using UnityEngine;

public class BootController : MonoBehaviour
{
	public const bool IS_ALL_DOWNLOAD_ENABLE = true;

	private const float END_GET_TEXTURE_LIST = 0.05f;

	private const float END_GET_TEXTURE_AND_STORE_CACHE = 0.85f;

	private const float END_LOAD_GAME_SCENE = 1f;

	private const float END_LOAD_FIRST_OBJECT_TEXTURE = 1f;

	public static BootController sInstance;

	public TextMeshHelper m_LoadingPercentText;

	public GameObject m_LoadingBg;

	public GameObject m_LoadingMeter;

	public GameObject m_LoadingString;

	public GameObject m_DownloadingString;

	public exSpriteBorder m_Meter;

	public Opening m_opening;

	private bool m_InLineMatching;

	public GameObject m_whiteBg;

	public exSprite titleBg;

	public Camera openingCamera;

	public GameObject Loading;

	public GameObject Opening;

	private Vector3 m_PrevInputPosition;

	public AgreementDialog m_AgreementDialog;

	public GameObject NetWorkIcon;

	private readonly string IS_FIRST_LOADING = "GameIsFirstLoading";

	public GameObject m_FriendButton;

	public static bool m_IsFirstPlay;

	private AsyncOperation m_LoadingAsyncOperation;

	[SerializeField]
	private float startMoveCameraPersent = 0.8f;

	[SerializeField]
	private float gameCameraMoveTime = 2f;

	[SerializeField]
	private Vector3 gameCameraMove = new Vector3(0f, 0f, 0f);

	[SerializeField]
	private float gameCameraSize = 15f;

	[SerializeField]
	private float startMoveCameraPersent2 = 0.6f;

	[SerializeField]
	private float gameCameraMoveTime2 = 2f;

	[SerializeField]
	private Vector3 gameCameraMove2 = new Vector3(0f, 25f, 0f);

	[SerializeField]
	private float gameCameraSize2 = 15f;

	[SerializeField]
	private float uiFadeinTime = 3f;

	[SerializeField]
	private Title m_Title;

	[SerializeField]
	private Camera titleCamera;

	[SerializeField]
	private float firstPlayTitleFadeoutTime = 2f;

	[SerializeField]
	private float secondPlayTitleFadeoutTime = 1f;

	[SerializeField]
	private bool syncSecondFadeout = true;

	private float timeOut;

	private bool m_HasLoadGameSceneSucceed;

	public static bool startGameBlocked = true;

	[SerializeField]
	private iTween.EaseType cameraPositionEase = iTween.EaseType.linear;

	[SerializeField]
	private iTween.EaseType cameraSizeEase = iTween.EaseType.linear;

	public static bool QuitBootScene = true;

	[SerializeField]
	private Material[] useMaterials;

	private void Awake()
	{
		sInstance = this;
		TextureManager.Retains(useMaterials);
		Opening.SetActive(false);
		NetWorkIcon.SetActive(false);
		if (m_FriendButton != null) m_FriendButton.SetActive(false);
		m_AgreementDialog.gameObject.SetActive(false);
		LocalFarm.PrepareForLoad();
        Application.targetFrameRate = LocalFarm.FrameRate;
		m_IsFirstPlay = PrefsAccessor.GetFirstActive();
		m_LoadingMeter.SetActive(false);
		m_LoadingString.SetActive(false);
		m_DownloadingString.SetActive(false);
		if (m_IsFirstPlay)
		{
			m_Title.SetEnabledObject(false);
			m_whiteBg.SetActive(true);
		}

	}

	private void Start()
	{
		TutorialLine.StopTutorial = true;
		StartCoroutine(LoadingStart());
		QuitBootScene = false;
	}

	private IEnumerator _WaitStartGame()
	{
		if (!(m_Title == null))
		{
			while (!m_Title.m_StartGame)
			{
				yield return null;
			}
			yield return null;
		}
	}

	private IEnumerator LoadingStart()
	{
		m_Title.CloseUI();
		TouchController.m_TouchableFlag = false;
		if (m_IsFirstPlay)
		{
			m_whiteBg.SetActive(false);
			yield return null;
			m_Title.PlayBGM();
			m_Title.SetEnabledObject(true);
			yield return new WaitForSeconds(1.5f);
			if (m_Title != null)
			{
				m_Title.OpenUI();
			}
			if (m_IsFirstPlay)
			{
				GameController.OpenLogInBonus();
				m_opening.SetupPictureStory();
				yield return StartCoroutine(_WaitStartGame());
				Loading.SetActive(true);
				Opening.SetActive(true);
				Singleton<ResourceManager>.I.DownloadVersionDicStart();
				if (m_LoadingAsyncOperation == null)
				{
					m_LoadingAsyncOperation = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync("game", UnityEngine.SceneManagement.LoadSceneMode.Additive);
				}
				m_LoadingAsyncOperation.allowSceneActivation = false;
				m_Title.StopShootingStarEmit();
				m_LoadingMeter.SetActive(false);
				exSprite[] sprites = m_LoadingBg.GetComponentsInChildren<exSprite>();
				yield return StartCoroutine(m_Title.Fadeout(firstPlayTitleFadeoutTime, sprites));
				m_opening.PlayPictureStory();
				while (m_opening.IsPictureStoryPlaying)
				{
					yield return null;
				}
				_InactiveDialog();
				yield return StartCoroutine(_WaitLoadGameSceneForFirstPlay());
			}
			else
			{
				GameController.OpenLogInBonus();
				m_LoadingBg.SetActive(true);
				m_opening.SetupFall();
				yield return null;
				Loading.SetActive(true);
				Opening.SetActive(true);
				Singleton<ResourceManager>.I.DownloadVersionDicStart();
				m_Title.PlayBGM();
				m_Title.SetEnabledObject(true);
				yield return new WaitForSeconds(1f);
				if (m_Title != null)
				{
					m_Title.OpenUI();
				}
				yield return new WaitForSeconds(1f);
				m_LoadingMeter.SetActive(true);
				yield return StartCoroutine(_WaitStartGame());
				_InactiveDialog();
				while (true)
				{
					yield return StartCoroutine(_WaitLoadGameScene());
					if (m_HasLoadGameSceneSucceed)
					{
						break;
					}
					UIController.OpenDialog("DialogTextureDownloadError");
					m_Title.RestoreStartButton();
					m_LoadingMeter.SetActive(false);
					m_LoadingString.SetActive(false);
					m_DownloadingString.SetActive(false);
					m_Title.m_StartGame = false;
					yield return StartCoroutine(_WaitStartGame());
				}
			}
		}
		else
		{
			GameController.OpenLogInBonus();
			m_LoadingBg.SetActive(true);
			m_opening.SetupFall();
			yield return null;
			Loading.SetActive(true);
			Opening.SetActive(true);
			Singleton<ResourceManager>.I.DownloadVersionDicStart();
			m_Title.PlayBGM();
			m_Title.SetEnabledObject(true);
			yield return new WaitForSeconds(1f);
			if (m_Title != null)
			{
				m_Title.OpenUI();
			}
			yield return new WaitForSeconds(1f);
			m_LoadingMeter.SetActive(true);
			yield return StartCoroutine(_WaitStartGame());
			_InactiveDialog();
			while (true)
			{
				yield return StartCoroutine(_WaitLoadGameScene());
				if (m_HasLoadGameSceneSucceed)
				{
					break;
				}
				UIController.OpenDialog("DialogTextureDownloadError");
				m_Title.RestoreStartButton();
				m_LoadingMeter.SetActive(false);
				m_LoadingString.SetActive(false);
				m_DownloadingString.SetActive(false);
				m_Title.m_StartGame = false;
				yield return StartCoroutine(_WaitStartGame());
			}
		}
		startGameBlocked = true;
		if (m_InLineMatching)
		{
			StartCoroutine(StartGame((!m_IsFirstPlay) ? gameCameraMoveTime2 : gameCameraMoveTime, true));
		}
		else
		{
			StartCoroutine(StartGame((!m_IsFirstPlay) ? gameCameraMoveTime2 : gameCameraMoveTime, false));
		}
		if (!m_IsFirstPlay)
		{
			IEnumerator routine = m_Title.Fadeout(secondPlayTitleFadeoutTime, m_LoadingBg.GetComponentsInChildren<exSprite>());
			if (syncSecondFadeout)
			{
				yield return StartCoroutine(routine);
			}
			else
			{
				StartCoroutine(routine);
			}
		}
		m_opening.PlayFall(m_IsFirstPlay);
		while (m_opening.IsFalling)
		{
			float progress = m_opening.FallingProgress;
			if (progress > ((!m_IsFirstPlay) ? startMoveCameraPersent2 : startMoveCameraPersent))
			{
				startGameBlocked = false;
			}
			yield return null;
		}
		startGameBlocked = false;
	}

	private void _UpdateLoadingParsent(float per)
	{
		m_Meter.scale = new Vector2(1f, per);
		m_LoadingPercentText.SetText(((int)(per * 100f)).ToString());
	}

	public void HideLoading2()
	{
		m_LoadingMeter.SetActive(false);
		m_LoadingString.SetActive(false);
		m_DownloadingString.SetActive(false);
	}

	public void ProgressLoading2(float per)
	{
		_UpdateLoadingParsent(per);
	}

	private IEnumerator _DownloadTextureData()
	{
		yield return null;
	}

	private IEnumerator _WaitLoadGameSceneForFirstPlay()
	{
		if (m_LoadingAsyncOperation != null)
		{
			_UpdateLoadingParsent(0.85f);
			m_LoadingAsyncOperation.allowSceneActivation = true;
			while (!m_LoadingAsyncOperation.isDone)
			{
				_UpdateLoadingParsent(Mathf.Lerp(0.85f, 1f, m_LoadingAsyncOperation.progress));
				yield return null;
			}
			_UpdateLoadingParsent(0.99f);
			UIController.sInstance.SetVisible(false);
			yield return null;
			_UpdateLoadingParsent(1f);
			m_LoadingMeter.SetActive(false);
			m_LoadingString.SetActive(false);
			m_DownloadingString.SetActive(false);
			UIController.sInstance.SetVisible(true);
			m_HasLoadGameSceneSucceed = true;
		}
	}

	private IEnumerator _WaitLoadGameScene()
	{
		_UpdateLoadingParsent(0.99f);
		yield return UnityEngine.SceneManagement.SceneManager.LoadSceneAsync("game", UnityEngine.SceneManagement.LoadSceneMode.Additive);
		UIController.sInstance.SetVisible(false);
		yield return null;
		_UpdateLoadingParsent(1f);
		m_LoadingMeter.SetActive(false);
		m_LoadingString.SetActive(false);
		m_DownloadingString.SetActive(false);
		UIController.sInstance.SetVisible(true);
		m_HasLoadGameSceneSucceed = true;
	}

	private void _DestoryTitleObject()
	{
		if (m_Title != null)
		{
			Object.Destroy(m_Title.gameObject);
		}
	}

	private IEnumerator StartGame(float time, bool immdiateUIEnable)
	{
		GameObject uiCamera = GameObject.Find("UICamera");
		GameObject gameCamera = GameObject.Find("GameCamera");
		if (!immdiateUIEnable)
		{
			uiCamera.SetActive(false);
		}
		if (titleCamera != null)
		{
			Object.Destroy(titleCamera.gameObject);
		}
		Vector3 endPosition = gameCamera.transform.position;
		Vector3 beginPosition = endPosition + ((!m_IsFirstPlay) ? gameCameraMove2 : gameCameraMove);
		float endCameraSize = gameCamera.GetComponent<Camera>().orthographicSize;
		float beginCameraSize = endCameraSize + ((!m_IsFirstPlay) ? gameCameraSize2 : gameCameraSize);
		Tween.EasingFunctionVector3 positionEaseFunction = Tween.GetEasingFunctionVector3(cameraPositionEase);
		Tween.EasingFunction sizeEaseFunction = Tween.GetEasingFunction(cameraSizeEase);
		gameCamera.transform.position = beginPosition;
		gameCamera.GetComponent<Camera>().orthographicSize = beginCameraSize;
		while (startGameBlocked)
		{
			yield return null;
		}
		float t = 0f;
		while (t < time)
		{
			t += Time.deltaTime;
			float a = t / time;
			gameCamera.transform.position = positionEaseFunction(beginPosition, endPosition, a);
			gameCamera.GetComponent<Camera>().orthographicSize = sizeEaseFunction(beginCameraSize, endCameraSize, a);
			yield return null;
		}
		gameCamera.transform.position = endPosition;
		gameCamera.GetComponent<Camera>().orthographicSize = endCameraSize;
		uiCamera.SetActive(true);
		float uiCameraSizeBegin = 150f;
		float uiCameraSizeEnd = uiCamera.GetComponent<Camera>().orthographicSize;
		uiCamera.GetComponent<Camera>().orthographicSize = uiCameraSizeBegin;
		if (!immdiateUIEnable)
		{
			t = 0f;
			while (t < uiFadeinTime)
			{
				float a2 = Mathf.Clamp01(t / uiFadeinTime);
				t += Time.deltaTime;
				uiCamera.GetComponent<Camera>().orthographicSize = Tween.easeOutElastic(uiCameraSizeBegin, uiCameraSizeEnd, a2);
				yield return null;
			}
		}
		uiCamera.GetComponent<Camera>().orthographicSize = uiCameraSizeEnd;
		TouchController.m_TouchableFlag = true;
		GameObject.Find("BgParent").GetComponentsInChildren<exSpriteBorder>(true)[0].renderCamera = uiCamera.GetComponent<Camera>();
		_DestoryTitleObject();
		QuitBootScene = true;
		_Quit();
	}

	private void _Quit()
	{
		Object.Destroy(Loading);
		Object.Destroy(Opening);
		Object.Destroy(NetWorkIcon);
		Object.Destroy(m_AgreementDialog.gameObject);
		TextureManager.Releases(useMaterials);
		Object.Destroy(base.gameObject);
	}

	private void _InactiveDialog()
	{
		string[] array = new string[9] { "DialogAgreement", "DialogChargeProtection", "DialogConfig", "DialogFriend", "DialogNetworkError", "DialogNetworkNoConnection", "DialogOk", "DialogSerialInput", "DialogWebView" };
		string[] array2 = array;
		foreach (string text in array2)
		{
			GameObject gameObject = GameObject.Find(text);
			if (!(gameObject == null) && gameObject.activeSelf)
			{
				gameObject.SetActive(false);
			}
		}
		DialogBase.ResetStaticValues();
	}

	public void CheckTouch()
	{
		Ray ray = openingCamera.ScreenPointToRay(Input.mousePosition);
		RaycastHit hitInfo;
		if (!Physics.Raycast(ray, out hitInfo))
		{
			return;
		}
		TouchPhase touchPhase = TouchPhase.Canceled;
		Vector3 prevInputPosition = Vector3.zero;
		if (Input.touchCount > 0)
		{
			touchPhase = Input.GetTouch(0).phase;
			prevInputPosition = Input.GetTouch(0).position;
		}
		else if (Input.GetMouseButtonDown(0))
		{
			touchPhase = TouchPhase.Began;
			m_PrevInputPosition = Input.mousePosition;
		}
		else if (m_PrevInputPosition == Input.mousePosition && Input.GetMouseButton(0))
		{
			touchPhase = TouchPhase.Stationary;
			prevInputPosition = Input.mousePosition;
		}
		else if (m_PrevInputPosition != Input.mousePosition && Input.GetMouseButton(0))
		{
			touchPhase = TouchPhase.Moved;
			prevInputPosition = Input.mousePosition;
		}
		else if (Input.GetMouseButtonUp(0))
		{
			touchPhase = TouchPhase.Ended;
		}
		switch (touchPhase)
		{
		case TouchPhase.Began:
		{
			ButtonManager component2 = hitInfo.transform.GetComponent<ButtonManager>();
			if (Input.touchCount > 0)
			{
				m_PrevInputPosition = prevInputPosition;
			}
			switch (hitInfo.transform.tag)
			{
			case "Button":
			case "ScrollerButton":
				if (component2 != null)
				{
					ButtonCheck(component2, "Began");
				}
				break;
			case "NonAnimButton":
				if (component2 != null)
				{
					ButtonCheck(component2, "Began", true);
				}
				break;
			case "TransparentButton":
				if (component2 != null)
				{
					component2.OnTouchBeganCallBack();
				}
				break;
			case "UIObject":
				break;
			}
			break;
		}
		case TouchPhase.Ended:
		{
			ButtonManager component = hitInfo.transform.GetComponent<ButtonManager>();
			switch (hitInfo.transform.tag)
			{
			case "Button":
				if (component != null)
				{
					ButtonCheck(component, "Ended");
				}
				break;
			case "NonAnimButton":
				if (component != null)
				{
					ButtonCheck(component, "Ended", true);
				}
				break;
			case "ScrollerButton":
				ButtonCheck(component, "Ended");
				break;
			case "TransparentButton":
				if (component != null)
				{
					component.OnTouchEndCallBack();
				}
				break;
			}
			break;
		}
		}
	}

	public void ButtonCheck(ButtonManager button, string touchType, bool nonAnim = false)
	{
		if (!(button != null))
		{
			return;
		}
		switch (touchType)
		{
		case "Began":
			if (button.MethodToInvoke != null)
			{
				button.OnTouchBeganCallBack();
			}
			if (!nonAnim)
			{
				button.StartAnimation("Press");
			}
			break;
		case "Moved":
			if (button.MethodToMoved != null)
			{
				button.OnTouchMoveCallBack();
			}
			if (!nonAnim)
			{
				button.StartAnimation("Release");
			}
			break;
		case "Ended":
			if (button.MethodToEnded != null)
			{
				button.OnTouchEndCallBack();
			}
			if (!nonAnim)
			{
				button.StartAnimation("Release");
			}
			break;
		}
	}

	public void CanInviteSccess()
	{
		FrindButtonOn();
	}

	public void FrindButtonOn()
	{
		if (m_FriendButton != null) m_FriendButton.SetActive(false);
	}

	public void FrindButtonOff()
	{
		m_FriendButton.SetActive(false);
	}

	public void OpenAdvancedDialogEncourage(RegisterModel result)
	{
		if (result.isRecommendedAdvancedUser)
		{
			AdvancedDialog.m_EncourageFlag = true;
			UIController.OpenDialog("DialogAdvanced");
		}
	}

	public void GameStartLineMatching(string userId, FriendListDetailModel detail)
	{
		m_InLineMatching = true;
		m_Title.m_StartGame = true;
		FriendIslandController.MoveIsland(userId, detail);
	}
}
