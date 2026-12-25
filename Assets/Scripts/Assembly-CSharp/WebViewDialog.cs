using System;
using UnityEngine;

public class WebViewDialog : DialogBase
{
	public WebViewObject m_WebViewObject;

	public MarginSet m_WebViewViewportLandscape;

	private string m_Url;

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
			case "restorePurchasedItem":
				Debug.Log("restorePurchasedItem");
				Native.RestorePurchasedItem(true);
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
	}

	protected override void Close()
	{
	}

	protected override void FinishClose()
	{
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

	public override bool IsMoneyEnable()
	{
		return false;
	}
}
