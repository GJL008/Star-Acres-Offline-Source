using UnityEngine;

public class SampleWebView : MonoBehaviour
{
	private string Url = "htttp://www.yahoo.co.jp";

	private WebViewObject webViewObject;

	private void Start()
	{
		webViewObject = new GameObject("WebViewObject").AddComponent<WebViewObject>();
		webViewObject.Init((string msg) =>
		{
			Debug.Log(string.Format("CallFromJS[{0}]", msg));
		}, string.Empty, string.Empty, string.Empty);
		webViewObject.LoadURL(Url);
		webViewObject.SetVisibility(true);
		RuntimePlatform platform = Application.platform;
		if (platform == RuntimePlatform.OSXEditor || platform == RuntimePlatform.OSXPlayer || platform == RuntimePlatform.IPhonePlayer)
		{
			webViewObject.EvaluateJS("window.addEventListener('load', function() { window.Unity = { call:function(msg) { var iframe = document.createElement('IFRAME'); iframe.setAttribute('src', 'unity:' + msg); document.documentElement.appendChild(iframe); iframe.parentNode.removeChild(iframe); iframe = null; } }}, false);");
		}
		webViewObject.EvaluateJS("window.addEventListener('load', function() { window.addEventListener('click', function() { Unity.call('clicked'); }, false);}, false);");
	}
}
