using System;
using System.Collections;
using UnityEngine;

public class EventNewsDialog : DialogBase
{
	public WebViewObject m_WebViewObject;

	public MarginSet m_WebViewViewportLandscape;

	private string m_Url;

	private GameObject _tweenHost1;

	private GameObject _tweenHost2;

	private bool _isCloseAnimationPlaying;

	private bool enableLoad;

	protected override bool DontPlayOpenAnimation
	{
		get
		{
			return true;
		}
	}

	protected override bool DontPlayCloseAnimation
	{
		get
		{
			return true;
		}
	}

	protected override bool IsCloseAnimationPlaying
	{
		get
		{
			return _isCloseAnimationPlaying;
		}
	}

	private GameObject tweenHost1
	{
		get
		{
			if (!_tweenHost1)
			{
				_tweenHost1 = new GameObject("TweenHost1");
				_tweenHost1.transform.parent = base.transform;
			}
			return _tweenHost1;
		}
	}

	private GameObject tweenHost2
	{
		get
		{
			if (!_tweenHost2)
			{
				_tweenHost2 = new GameObject("TweenHost2");
				_tweenHost2.transform.parent = base.transform;
			}
			return _tweenHost2;
		}
	}

	public void OpenURL(string url)
	{
		m_Url = url;
		PlayOpenAnimation("OpenDialog", this);
	}

	public void SetURL(string url)
	{
		m_Url = url;
	}

	protected override void StartOpen()
	{
		enableLoad = false;
		if (!_isCloseAnimationPlaying)
		{
			float z = base.transform.localPosition.z;
			base.transform.localPosition = new Vector3(0f, -1000f, z);
			iTween.Stop(tweenHost1);
			iTween.ValueTo(tweenHost1, new Hashtable
			{
				{ "from", 0f },
				{ "to", 1f },
				{ "onupdatetarget", base.gameObject },
				{ "onupdate", "OpenTween1" },
				{ "time", 0.4f },
				{
					"easetype",
					iTween.EaseType.easeInQuad
				}
			});
			Invoke("PlayStarParticles", 0.3f);
			iTween.Stop(tweenHost2);
			iTween.ValueTo(tweenHost2, new Hashtable
			{
				{
					"from",
					new Vector3(0.7f, 0.7f, 1f)
				},
				{
					"to",
					new Vector3(1f, 1f, 1f)
				},
				{ "onupdatetarget", base.gameObject },
				{ "onupdate", "OpenTween2" },
				{ "oncompletetarget", base.gameObject },
				{ "oncomplete", "OpenTween2Complete" },
				{ "delay", 0.4f },
				{ "time", 0.7f },
				{
					"easetype",
					iTween.EaseType.easeOutElastic
				}
			});
		}
	}

	private void OnEvent(string msg)
	{
		Debug.Log("*** WebView OnEvent : " + msg);
		string[] array = msg.Split(new string[1] { "::" }, StringSplitOptions.None);
		if (array.Length != 0)
		{
			switch (array[0])
			{
			case "OpenURL":
				Debug.Log("OpenURL:" + array[1]);
				Application.OpenURL(array[1]);
				break;
			}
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
		if (m_WebViewObject != null)
		{
			m_WebViewObject.SetVisibility(false);
			UnityEngine.Object.Destroy(m_WebViewObject);
			UnityEngine.Object.Destroy(m_WebViewObject.gameObject);
			m_WebViewObject = null;
		}
		_isCloseAnimationPlaying = true;
		iTween.Stop(tweenHost1);
		iTween.ValueTo(tweenHost1, new Hashtable
		{
			{
				"from",
				Vector3.one
			},
			{
				"to",
				new Vector3(0.9f, 1.4f, 1f)
			},
			{ "onupdatetarget", base.gameObject },
			{ "onupdate", "CloseTween1" },
			{ "time", 0.2f },
			{
				"easetype",
				iTween.EaseType.easeOutCubic
			}
		});
		float z = base.transform.localPosition.z;
		iTween.Stop(tweenHost2);
		iTween.ValueTo(tweenHost2, new Hashtable
		{
			{
				"from",
				new Vector3(0f, 0f, z)
			},
			{
				"to",
				new Vector3(0f, -1000f, z)
			},
			{ "onupdatetarget", base.gameObject },
			{ "onupdate", "CloseTween2" },
			{ "delay", 0.2f },
			{ "time", 0.2f },
			{
				"easetype",
				iTween.EaseType.easeInCubic
			}
		});
		Invoke("PlayStarParticles", 0.2f);
		Invoke("OnCloseAnimationStop", 0.3f);
		WebRequest.sInstance.GetPresentList();
	}

	protected override void Close()
	{
	}

	protected override void FinishClose()
	{
		TutorialLine.StopTutorialByNews = false;
		base.gameObject.SetActive(false);
	}

	public void ButtonPressed(ButtonManager iButton)
	{
	}

	public override void ButtonReleased(ButtonManager iButton)
	{
		switch (iButton.name)
		{
		case "CloseButton":
			UIController.CloseDialog(base.name);
			break;
		}
	}

	private void OnEnable()
	{
		base.transform.localScale = new Vector3(0f, 0f, 1f);
	}

	public void LoadWebPage()
	{
		m_WebViewObject = new GameObject("WebViewObject").AddComponent<WebViewObject>();
		m_WebViewObject.Init(OnEvent, string.Empty, string.Empty, string.Empty);
		m_WebViewObject.SetMargins((int)(m_WebViewViewportLandscape.left * (float)Screen.width), (int)(m_WebViewViewportLandscape.top * (float)Screen.height), (int)(m_WebViewViewportLandscape.right * (float)Screen.width), (int)(m_WebViewViewportLandscape.bottom * (float)Screen.height));
		if (CookieManager.HasCookie())
		{
			m_WebViewObject.SetCookie(HTTP.GetHost(), Singleton<CookieManager>.I.getPtCookieName(), Singleton<CookieManager>.I.GetPtCookieValue());
		}
		m_WebViewObject.SetCookie(HTTP.GetHost(), "X-Apv", NetworkNative.getNativeVersionCode().ToString());
		m_WebViewObject.LoadURL(HTTP.CreateNonAjaxURL(false, m_Url));
		m_WebViewObject.SetVisibility(true);
	}

	private void OpenTween1(float t)
	{
		float z = base.transform.localPosition.z;
		base.transform.localPosition = Vector3.Lerp(new Vector3(0f, -1000f, z), new Vector3(0f, 0f, z), t);
		base.transform.localScale = Vector3.Lerp(new Vector3(0f, 0f, 1f), new Vector3(0.7f, 0.7f, 1f), t);
	}

	private void OpenTween2(Vector3 scale)
	{
		base.transform.localScale = scale;
	}

	private void OpenTween2Complete()
	{
		StartCoroutine(WaitUntilReturnRequest());
	}

	private IEnumerator WaitUntilReturnRequest()
	{
		float t = 0f;
		float TimeOut = 15f;
		while (t < TimeOut && !enableLoad)
		{
			t += Time.deltaTime;
			yield return null;
		}
		if (TimeOut <= t)
		{
			Debug.Log("Time Out !!");
			UIController.CloseDialog(base.name);
		}
		else
		{
			Debug.Log("Success Return request. So Load Page!!");
			LoadWebPage();
		}
	}

	private void CloseTween1(Vector3 scale)
	{
		base.transform.localScale = scale;
	}

	private void CloseTween2(Vector3 pos)
	{
		base.transform.localPosition = pos;
	}

	private void OnCloseAnimationStop()
	{
		_isCloseAnimationPlaying = false;
	}

	private void PlayStarParticles()
	{
		ParticleSystem particleSystem = (ParticleSystem)UnityEngine.Object.Instantiate(Resources.Load("Prefabs/DialogNewsStarParticles", typeof(ParticleSystem)));
		particleSystem.Play();
		UnityEngine.Object.Destroy(particleSystem.gameObject, 2f);
	}

	public override bool IsMoneyEnable()
	{
		return false;
	}

	public void EnableLoadWebPage()
	{
		enableLoad = true;
		Debug.Log("Let enable to load web page");
	}
}
