using System;
using System.Collections;
using UnityEngine;

public class TweetShare : MonoBehaviour
{
	private enum SetImageParam
	{
		NONE = 0,
		SUCCESS = 1,
		FAILURE = 2
	}

	public static TweetShare sInstance;

	private SetImageParam imageParam;

	private Texture2D m_screenShot;

	private static RenderTexture m_renderTex;

	private static Texture2D m_captureTex;

	private static RenderTexture GetRenderTex(int width, int height)
	{
		if (m_renderTex == null || m_renderTex.width != width || m_renderTex.height != height)
		{
			m_renderTex = new RenderTexture(width, height, 24);
		}
		return m_renderTex;
	}

	private static Texture2D GetCaptureTex(int width, int height)
	{
		if (m_captureTex == null || m_captureTex.width != width || m_captureTex.height != height)
		{
			m_captureTex = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false);
		}
		return m_captureTex;
	}

	private void Awake()
	{
		sInstance = this;
	}

	public void Tap(ButtonManager iButton)
	{
		imageParam = SetImageParam.NONE;
		StopCoroutine("OpenDialogWait");
		StartCoroutine(CaptureScreen(true));
		StartCoroutine("OpenDialogWait");
	}

	private IEnumerator OpenDialogWait()
	{
		while (imageParam == SetImageParam.NONE)
		{
			yield return null;
		}
		if (imageParam == SetImageParam.SUCCESS && m_screenShot != null)
		{
			UIController.OpenScreenShotDialog(m_screenShot);
		}
		else
		{
			UIController.OpenScreenShotDialog(null);
		}
	}

	private IEnumerator CaptureScreen(bool willUpload = false)
	{
		yield return new WaitForEndOfFrame();
		UICamera.Get().gameObject.SetActive(false);
		yield return new WaitForEndOfFrame();
		m_screenShot = TakeScreenShotTexture2D();
		UICamera.Get().gameObject.SetActive(true);
		if (m_screenShot == null)
		{
			imageParam = SetImageParam.FAILURE;
			yield break;
		}
		try
		{
			byte[] rawData = m_screenShot.EncodeToPNG();
			Native.SetImage(rawData);
			imageParam = SetImageParam.SUCCESS;
		}
		catch (Exception ex)
		{
			Debug.Log("Set Image Error.¥n" + ex);
			imageParam = SetImageParam.FAILURE;
		}
	}

	private byte[] getScreenShotRawData()
	{
		int width = Screen.width;
		int height = Screen.height;
		Texture2D texture2D = new Texture2D(width, height, TextureFormat.RGB24, false);
		texture2D.ReadPixels(new Rect(0f, 0f, width, height), 0, 0);
		texture2D.Apply();
		m_screenShot = texture2D;
		return texture2D.EncodeToPNG();
	}

	private Texture2D TakeScreenShotTexture2D()
	{
		Camera camera = GameCamera.Get();
		int width = Screen.width;
		int height = Screen.height;
		RenderTexture renderTex = GetRenderTex(width, height);
		Texture2D captureTex = GetCaptureTex(width, height);
		camera.targetTexture = renderTex;
		camera.Render();
		RenderTexture.active = renderTex;
		captureTex.ReadPixels(new Rect(0f, 0f, width, height), 0, 0);
		captureTex.Apply();
		camera.targetTexture = null;
		RenderTexture.active = null;
		UnityEngine.Object.Destroy(renderTex);
		return captureTex;
	}
}
