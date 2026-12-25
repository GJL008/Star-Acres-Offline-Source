using System;
using System.Collections;
using System.Text.RegularExpressions;
using UnityEngine;

public class Keyboard : MonoBehaviour
{
	[Serializable]
	public class OpenInfo
	{
		public int text_length_max = 1;

		public TouchScreenKeyboardType type;

		public bool secure;

		public int text_trimming_size;
	}

	public enum RESULT
	{
		SUCCESS = 1,
		ERROR_SPACE_ONLY = -1
	}

	public OpenInfo info;

	public string InputText;

	private Action<RESULT, string> m_OnCompleteHandle;

	private TextMesh m_cachedTextMesh;

	public void Start()
	{
		m_cachedTextMesh = GetComponentInChildren<TextMesh>();
	}

	public void Open(Action<RESULT, string> onCompleteHandle)
	{
		m_OnCompleteHandle = onCompleteHandle;
		StartCoroutine(InputInviteCode());
	}

	private IEnumerator InputInviteCode()
	{
		TouchScreenKeyboard key = TouchScreenKeyboard.Open(InputText, info.type, false, false, info.secure);
		while (!key.done)
		{
			yield return new WaitForEndOfFrame();
		}
		Close(key.text);
	}

	private string ReplaceSurrogateChar(string source, string newValue)
	{
		for (int i = 0; i < source.Length; i++)
		{
			if (char.IsSurrogate(source, i))
			{
				source = source.Remove(i, 2);
				source = source.Insert(i, newValue);
				return ReplaceSurrogateChar(source, newValue);
			}
		}
		return source;
	}

	public void Close(string text)
	{
		text = text.Trim();
		text = ReplaceSurrogateChar(text, string.Empty);
		text = text.Substring(0, Mathf.Min(text.Length, info.text_length_max));
		RESULT arg = RESULT.SUCCESS;
		InputText = text;
		if (m_cachedTextMesh != null)
		{
			m_cachedTextMesh.text = ((!info.secure) ? InputText : new string('*', text.Length));
		}
		if (info.text_trimming_size > 0 && info.text_trimming_size < text.Length)
		{
			m_cachedTextMesh.text = m_cachedTextMesh.text.Substring(0, info.text_trimming_size - 1);
			m_cachedTextMesh.text += "…";
		}
		if (m_OnCompleteHandle != null)
		{
			m_OnCompleteHandle(arg, text);
			m_OnCompleteHandle = null;
		}
	}

	public bool IsEmpty()
	{
		return m_cachedTextMesh.text.Length == 0;
	}

	public bool IsCheckLength()
	{
		return m_cachedTextMesh.text.Length == 0;
	}

	public bool CheckLength(int min, int max = -1)
	{
		if (max == -1)
		{
			max = min;
		}
		return min > m_cachedTextMesh.text.Length || m_cachedTextMesh.text.Length > max;
	}

	public bool CheckAlpabet()
	{
		return Regex.IsMatch(m_cachedTextMesh.text, "^[a-zA-Z0-9_]*$");
	}

	public string GetText()
	{
		return InputText;
	}

	public void SetText(string text)
	{
		m_cachedTextMesh.text = text;
	}

	public void Clear()
	{
		TextMesh componentInChildren = GetComponentInChildren<TextMesh>();
		if (componentInChildren != null)
		{
			componentInChildren.text = string.Empty;
		}
		InputText = string.Empty;
	}
}
