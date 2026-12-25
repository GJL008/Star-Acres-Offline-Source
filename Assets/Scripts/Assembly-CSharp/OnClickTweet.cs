using System;
using System.Collections;
using System.IO;
using UnityEngine;

public class OnClickTweet : MonoBehaviour
{
	private void Start()
	{
		StartCoroutine("ObserveInput");
	}

	private void Tweet(string str)
	{
		Application.OpenURL("https://twitter.com/intent/tweet?text=" + WWW.EscapeURL(str));
	}

	private IEnumerator ObserveInput()
	{
		bool Captured = false;
		while (!Captured)
		{
			if (Input.GetKeyDown(KeyCode.Space))
			{
				StartCoroutine(CaptureScreen(true));
				Captured = true;
			}
			yield return null;
		}
	}

	private IEnumerator CaptureScreen(bool willUpload = false)
	{
		yield return new WaitForEndOfFrame();
		byte[] rawData = getScreenShotRawData();
		Debug.Log("Captured");
		if (!willUpload)
		{
			string path = "Assets/screenShot.png";
			File.WriteAllBytes(path, rawData);
		}
		else
		{
			string tweetText = SetDiaryMessage();
			GameObject.Find("SystemTwitter").GetComponent<SystemTwitter>().PostTweetMedia(tweetText, rawData);
		}
	}

	private byte[] getScreenShotRawData()
	{
		int width = Screen.width;
		int height = Screen.height;
		Texture2D texture2D = new Texture2D(width, height, TextureFormat.RGB24, false);
		texture2D.ReadPixels(new Rect(0f, 0f, width, height), 0, 0);
		texture2D.Apply();
		return texture2D.EncodeToPNG();
	}

	private string SetDiaryMessage()
	{
		DateTime now = DateTime.Now;
		return now.Month + " がつ " + now.Day + " にち  #ほしの島のにゃんこ";
	}
}
