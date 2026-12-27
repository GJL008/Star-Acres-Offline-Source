using UnityEngine;

public class TextMeshHelper : MonoBehaviour
{
	public Color Color = Color.white;

	private TextMesh m_TextMesh;

	public bool IsShadow;

	public Color ShadowColor = Color.black;

	public Vector2 ShadowOffset = new Vector2(1f, -1f);

	public bool IsOutline;

	public Color OutlineColor = Color.black;

	public float OutlineOffset = 1f;

	public string KeyString;

	public bool useAnimation;

	[SerializeField]
	private GameObject m_ShadowTextMesh;

	private GameObject m_OutlineList;

	private GameObject[] m_OutlineTextMesh = new GameObject[9];

	public bool IsDynamic;

	public bool AdjustLocalizeSize;

	public bool isAutoLineFeed;

	private float m_baseCharacterSize;

	public bool m_ReadAllGameString;

	public bool m_SpeechFlag;

	private bool m_SpeechingFlag;

	public float m_CharacterTimeSpan = 0.03f;

	private float m_TimeSpan;

	private string m_Text;

	private int m_TextIndex;

	public static bool m_IsFinished;

	public string m_GameString = string.Empty;

	public string text
	{
		get
		{
			return m_TextMesh.text;
		}
		set
		{
			SetText(value);
		}
	}

	public static void ResetStaticValues()
	{
		m_IsFinished = false;
	}

	// These restored bitmap fonts already have their own glyph sizes. Imported
    // overrides trigger Unity warnings on every color, timer and outline update.
    private void Awake()
    {
        m_TextMesh = GetComponent<TextMesh>();
        NormalizeFont(m_TextMesh);
    }

    private static void NormalizeFont(TextMesh label)
    {
        if (label == null || label.font == null || label.font.dynamic) return;
        if (label.fontSize != 0) label.fontSize = 0;
        if (label.fontStyle != FontStyle.Normal) label.fontStyle = FontStyle.Normal;
    }

    private void Start()
    {
        m_TextMesh = GetComponent<TextMesh>();
		m_baseCharacterSize = m_TextMesh.characterSize;
		if (m_TextMesh != null)
		{
			m_TextMesh.color = Color;
			m_TextMesh.tabSize = -10f;
			UpdateText();
		}
		if (m_SpeechFlag)
		{
			SpeechStart();
		}
		if (m_GameString.Length > 0)
		{
			SetText(GameString.GetString(m_GameString, true));
		}
		if (GetComponent<Animation>() == null)
		{
			useAnimation = false;
		}
	}

	private void Update()
	{
		if (useAnimation && GetComponent<Animation>() != null && GetComponent<Animation>().isPlaying)
		{
			TextMesh component = GetComponent<TextMesh>();
			SetText(component.text);
		}
		if (m_SpeechingFlag)
		{
			Speech();
		}
	}

	public void UpdateText()
	{
		if (m_ReadAllGameString)
		{
			SetText(GameString.GetAllString() + "0123456789+-");
		}
		else if (!string.IsNullOrEmpty(KeyString))
		{
			SetTextByKeyString(KeyString, true, string.Empty);
		}
		else
		{
			SetText(GetComponent<TextMesh>().text);
		}
	}

	public void SetTextByKeyString(string keyString, bool isAutoLineFeed = true, string extraText = "")
	{
		string text = GameString.GetString(keyString + "_r");
		if (text != null)
		{
			int num = text.IndexOf("(");
			if (num >= 0)
			{
				text = text.Insert(num, (!isAutoLineFeed) ? (extraText + string.Empty) : (extraText + "\n")) + string.Empty;
			}
		}
		else
		{
			text = GameString.GetString(keyString);
			text += extraText;
			if (text == null)
			{
				text = keyString;
			}
		}
		string text2 = text;
		SetText(text2);
		if (AdjustLocalizeSize)
		{
			int stringLength = GameString.GetStringLength(keyString);
			if (stringLength * 2 < text2.Length)
			{
				Debug.Log("before:" + GetComponent<TextMesh>().characterSize);
				GetComponent<TextMesh>().characterSize = m_baseCharacterSize * ((float)(stringLength * 2) / (float)text2.Length);
				Debug.Log("after:" + GetComponent<TextMesh>().characterSize);
			}
		}
	}

	public void SetAlpha(float alpha)
	{
		if (alpha < 0f)
		{
			alpha = 0f;
		}
		TextMesh component = GetComponent<TextMesh>();
		component.color = new Color(component.color.r, component.color.g, component.color.b, alpha);
		SetTagAlpha(component, alpha);
		if (IsShadow && m_ShadowTextMesh != null)
		{
			TextMesh component2 = m_ShadowTextMesh.GetComponent<TextMesh>();
			component2.color = new Color(component2.color.r, component2.color.g, component2.color.b, alpha);
		}
		if (!IsOutline || !(m_OutlineList != null))
		{
			return;
		}
		foreach (Transform item in m_OutlineList.transform)
		{
			TextMesh component3 = item.GetComponent<TextMesh>();
			component3.color = new Color(component3.color.r, component3.color.g, component3.color.b, alpha);
		}
	}

	public void SetColor(Color color)
	{
		if (m_TextMesh != null)
		{
			m_TextMesh.color = color;
			Color = color;
		}
		else
		{
			m_TextMesh = GetComponent<TextMesh>();
			m_TextMesh.color = color;
			Color = color;
		}
	}

	public void SetTagAlpha(TextMesh textMesh, float alpha)
	{
		string value = "<color";
		string value2 = ">";
		string text = "</color>";
		string text2 = ((int)(256f * alpha)).ToString("x");
		text2 = ((text2.Length != 1) ? text2 : ("0" + text2));
		int num = textMesh.text.IndexOf(value);
		while (0 <= num)
		{
			switch (textMesh.text.IndexOf(value2, num) - num)
			{
			case 16:
				textMesh.text = textMesh.text.Insert(textMesh.text.IndexOf(value, num) + 15, text2);
				break;
			case 18:
				textMesh.text = textMesh.text.Remove(textMesh.text.IndexOf(value, num) + 15, 2);
				textMesh.text = textMesh.text.Insert(textMesh.text.IndexOf(value, num) + 15, text2);
				break;
			}
			int num2 = textMesh.text.IndexOf(text, num) + text.Length;
			if (num2 < textMesh.text.Length)
			{
				num = textMesh.text.IndexOf(value, num2);
				continue;
			}
			break;
		}
	}

	public void SetText(string text)
	{
		if (isAutoLineFeed)
		{
			text = AutoLineFeed(text);
		}
		TextMesh component = m_TextMesh != null ? m_TextMesh : GetComponent<TextMesh>();
        if (component == null) return;
        if (m_TextMesh == null) { m_TextMesh = component; NormalizeFont(component); }
        if (component.color != Color) component.color = Color;
        if (component.text != text) component.text = text;
        string plain = IsShadow || IsOutline ? RemoveColorTagText(text ?? string.Empty) : text;
		if (IsShadow)
		{
			if (base.transform.Find("Shadow") == null)
			{
				m_ShadowTextMesh = new GameObject("Shadow");
				m_ShadowTextMesh.transform.parent = base.transform;
				m_ShadowTextMesh.transform.localPosition = new Vector3(ShadowOffset.x, ShadowOffset.y, 0.1f);
				m_ShadowTextMesh.transform.localScale = Vector3.one;
				TextMesh component2 = GetComponent<TextMesh>();
				TextMesh textMesh = m_ShadowTextMesh.AddComponent<TextMesh>();
				textMesh.text = plain;
				if (textMesh.font != component2.font) textMesh.font = component2.font;
				if (component2.font != null && component2.font.dynamic) textMesh.fontSize = component2.fontSize;
				textMesh.characterSize = component2.characterSize;
				textMesh.GetComponent<Renderer>().sharedMaterial = component2.font.material;
				textMesh.anchor = component2.anchor;
				textMesh.alignment = component2.alignment;
				textMesh.color = ShadowColor;
				textMesh.lineSpacing = component2.lineSpacing;
				textMesh.gameObject.layer = component2.gameObject.layer;
			}
			else
			{
				if (m_ShadowTextMesh == null)
				{
					m_ShadowTextMesh = base.transform.Find("Shadow").gameObject;
				}
				TextMesh component3 = GetComponent<TextMesh>();
				TextMesh component4 = m_ShadowTextMesh.GetComponent<TextMesh>();
				if (component4 != null)
				{
					component4.text = plain;
					if (component4.font != component3.font) component4.font = component3.font;
					if (component3.font != null && component3.font.dynamic) component4.fontSize = component3.fontSize;
					component4.characterSize = component3.characterSize;
					component4.GetComponent<Renderer>().sharedMaterial = component3.font.material;
					component4.anchor = component3.anchor;
					component4.alignment = component3.alignment;
					component4.color = ShadowColor;
					component4.lineSpacing = component3.lineSpacing;
					component4.gameObject.layer = component3.gameObject.layer;
				}
			}
		}
		if (!IsOutline)
		{
			return;
		}
		if (base.transform.Find("OutlineList") == null)
		{
			TextMesh component5 = GetComponent<TextMesh>();
			m_OutlineList = new GameObject("OutlineList");
			m_OutlineList.transform.parent = base.transform;
			m_OutlineList.transform.localPosition = Vector3.zero;
			m_OutlineList.transform.localScale = Vector3.one;
			m_OutlineList.transform.localEulerAngles = Vector3.zero;
			m_OutlineList.layer = component5.gameObject.layer;
			float num = 0f - OutlineOffset;
			float num2 = 0f - OutlineOffset;
			for (int i = 0; i < 9; i++)
			{
				if (i != 4)
				{
					m_OutlineTextMesh[i] = new GameObject("Outline_" + i);
					m_OutlineTextMesh[i].transform.parent = m_OutlineList.transform;
					m_OutlineTextMesh[i].transform.localPosition = new Vector3(num, num2, 0.1f);
					m_OutlineTextMesh[i].transform.localScale = Vector3.one;
					m_OutlineTextMesh[i].transform.localEulerAngles = Vector3.zero;
					TextMesh textMesh2 = m_OutlineTextMesh[i].AddComponent<TextMesh>();
					textMesh2.text = plain;
					if (textMesh2.font != component5.font) textMesh2.font = component5.font;
					if (component5.font != null && component5.font.dynamic) textMesh2.fontSize = component5.fontSize;
					textMesh2.characterSize = component5.characterSize;
					textMesh2.GetComponent<Renderer>().sharedMaterial = component5.font.material;
					textMesh2.anchor = component5.anchor;
					textMesh2.alignment = component5.alignment;
					textMesh2.color = OutlineColor;
					textMesh2.lineSpacing = component5.lineSpacing;
					textMesh2.gameObject.layer = component5.gameObject.layer;
				}
				num += OutlineOffset;
				if (i % 3 == 2)
				{
					num = 0f - OutlineOffset;
					num2 += OutlineOffset;
				}
			}
			return;
		}
		if (m_OutlineList == null)
		{
			m_OutlineList = base.transform.Find("OutlineList").gameObject;
		}
		TextMesh component6 = GetComponent<TextMesh>();
		if (!(m_OutlineList != null))
		{
			return;
		}
		foreach (Transform item in m_OutlineList.transform)
		{
			TextMesh component7 = item.GetComponent<TextMesh>();
			component7.text = plain;
			if (component7.font != component6.font) component7.font = component6.font;
			if (component6.font != null && component6.font.dynamic) component7.fontSize = component6.fontSize;
			component7.characterSize = component6.characterSize;
			component7.GetComponent<Renderer>().sharedMaterial = component6.font.material;
			component7.anchor = component6.anchor;
			component7.alignment = component6.alignment;
			component7.color = OutlineColor;
			component7.lineSpacing = component6.lineSpacing;
			component7.gameObject.layer = component6.gameObject.layer;
		}
	}

	public void DestroyOption(string text)
	{
		if (base.transform.Find("Shadow") != null)
		{
			m_ShadowTextMesh = null;
			Object.Destroy(base.transform.Find("Shadow").gameObject);
		}
		if (base.transform.Find("OutlineList") != null)
		{
			m_OutlineList = null;
			Object.Destroy(base.transform.Find("OutlineList").gameObject);
		}
		SetText(text);
	}

	public void SpeechStart()
	{
		m_TimeSpan = Time.time;
		m_TextIndex = 0;
		m_Text = m_TextMesh.text;
		m_TextMesh.text = string.Empty;
		m_IsFinished = false;
		m_SpeechingFlag = true;
	}

	public void Speech()
	{
		if (m_TextMesh == null || m_Text == null || m_Text.Length <= 0 || Time.time - m_TimeSpan <= m_CharacterTimeSpan)
		{
			return;
		}
		if (m_TextIndex <= m_Text.Length)
		{
			m_TimeSpan = Time.time;
			string text = "<color";
			string text2 = "</color>";
			int num = 0;
			int startIndex = 0;
			int num2 = 0;
			while ((num2 = m_Text.IndexOf(text, startIndex)) != -1 && num2 <= m_TextIndex)
			{
				startIndex = num2 + text.Length + 1;
				num++;
			}
			startIndex = 0;
			while (startIndex < m_Text.Length && (num2 = m_Text.IndexOf(text2, startIndex)) != -1 && num2 <= m_TextIndex)
			{
				startIndex = num2 + text2.Length + 1;
				num--;
			}
			if (m_Text.IndexOf(text, m_TextIndex) == m_TextIndex)
			{
				while (m_TextIndex < m_Text.Length && m_Text[m_TextIndex] != '>')
				{
					m_TextIndex++;
				}
			}
			else if (m_Text.IndexOf(text2, m_TextIndex) == m_TextIndex)
			{
				m_TextIndex += text2.Length;
			}
			if (m_TextIndex < m_Text.Length)
			{
				m_TextIndex++;
			}
			string text3 = m_Text.Substring(0, m_TextIndex);
			if (num != 0)
			{
				text3 += text2;
			}
			m_TextMesh.text = text3;
			if (m_TextIndex == m_Text.Length)
			{
				m_IsFinished = true;
			}
		}
		else
		{
			m_IsFinished = true;
		}
	}

	public void SpeechFinish()
	{
		m_TextIndex = m_Text.Length;
		m_TimeSpan = 0f;
		Speech();
		m_SpeechingFlag = false;
		m_IsFinished = true;
	}

	public string RemoveColorTagText(string text)
	{
		string value = "<color";
		string value2 = ">";
		string oldValue = "</color>";
		text = text.Replace(oldValue, string.Empty);
		while (text.IndexOf(value) != -1)
		{
			text = text.Remove(text.IndexOf(value), text.IndexOf(value2) - text.IndexOf(value) + 1);
		}
		return text;
	}

	public int GetTextLineCount()
	{
		TextMesh component = GetComponent<TextMesh>();
		return component.text.Length - component.text.Replace("\n", string.Empty).Length;
	}

	public void SetEnable(bool enable)
	{
		GetComponent<MeshRenderer>().enabled = enable;
		_SetEnable(base.transform, enable);
	}

	private void _SetEnable(Transform parent, bool enable)
	{
		foreach (Transform item in parent)
		{
			MeshRenderer component = item.GetComponent<MeshRenderer>();
			if (component != null)
			{
				component.enabled = enable;
			}
			_SetEnable(item, enable);
		}
	}

	private string AutoLineFeed(string text)
	{
		int num = 12;
		int num2 = 1;
		string text2 = "\n";
		if (Property.LanguageIndex == Property.LANGUAGES.JP)
		{
			return text;
		}
		if (Property.LanguageIndex != Property.LANGUAGES.JP)
		{
			num = num;
		}
		while (true)
		{
			int num3 = num * num2 + (num2 - 1) * text2.Length;
			if (text.Length > num3)
			{
				text = text.Insert(num3, text2);
				num2++;
				continue;
			}
			break;
		}
		return text;
	}
}
