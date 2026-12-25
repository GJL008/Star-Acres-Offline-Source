using UnityEngine;

public class NumberCode : DialogBase
{
	private const string DEFAULT_TEXT = "--------";

	private readonly Color DISABLED_COLOR = new Color(230f / 255f, 230f / 255f, 230f / 255f, 1f);

	private readonly Color ENABLED_COLOR = new Color(64f / 255f, 207f / 255f, 13f / 255f, 1f);

	public static NumberCode sdInstance;

	[SerializeField]
	private int MAX_TEXT_LENGTH;

	[SerializeField]
	private GameObject AlphabetKey;

	[SerializeField]
	private GameObject NumberKey;

	[SerializeField]
	private GameObject m_OkButton;

	[SerializeField]
	private GameObject m_FriendNoticeText;

	[SerializeField]
	private TextMeshHelper m_SwitchButtonText;

	private TextMeshHelper m_cachedTextMesh;

	private int NumberLength;

	private string DefaultText;

	private bool switchKeyboard = true;

	private bool m_AlreadyInactiveNoticeText;

	private Camera m_UICamera
	{
		get
		{
			return (!(UICamera.Get() == null)) ? UICamera.Get() : TitleCamera.Get();
		}
	}

	public new void Start()
	{
		initCode();
	}

	public void initCode()
	{
		m_cachedTextMesh = GetComponentInChildren<TextMeshHelper>();
		NumberLength = 0;
		m_OkButton.GetComponent<BoxCollider>().enabled = false;
		m_OkButton.GetComponent<exSpriteBorder>().color = DISABLED_COLOR;
		Clear();
	}

	public override bool IsMoneyEnable()
	{
		return false;
	}

	public override void ButtonReleased(ButtonManager iButton)
	{
		switch (iButton.name)
		{
		case "ClearButton":
			Delete1char();
			break;
		case "PasteButton":
		{
			string text = Native.PasteText();
			initializeCodeView();
			if (0 >= text.Length || text.Length > MAX_TEXT_LENGTH)
			{
				break;
			}
			char[] array2 = m_cachedTextMesh.text.ToCharArray();
			for (int i = 0; i < text.Length; i++)
			{
				if (MAX_TEXT_LENGTH <= NumberLength)
				{
					break;
				}
				array2[NumberLength] = text.ToCharArray()[i];
				m_cachedTextMesh.SetText(new string(array2));
				NumberLength++;
			}
			if (NumberLength == MAX_TEXT_LENGTH)
			{
				m_OkButton.GetComponent<BoxCollider>().enabled = true;
				m_OkButton.GetComponent<exSpriteBorder>().renderCamera = m_UICamera;
				m_OkButton.GetComponent<exSpriteBorder>().color = ENABLED_COLOR;
			}
			break;
		}
		case "SwitchButton":
			if (switchKeyboard)
			{
				AlphabetKey.SetActive(true);
				NumberKey.SetActive(false);
				m_SwitchButtonText.SetText("123");
				switchKeyboard = !switchKeyboard;
			}
			else
			{
				AlphabetKey.SetActive(false);
				NumberKey.SetActive(true);
				m_SwitchButtonText.SetText("ABC");
				switchKeyboard = !switchKeyboard;
			}
			break;
		case "InputButton":
			if (0 >= NumberLength)
			{
				m_FriendNoticeText.SetActive(false);
				m_AlreadyInactiveNoticeText = true;
				m_cachedTextMesh.SetText("--------");
			}
			break;
		default:
			if (m_cachedTextMesh != null && NumberLength < MAX_TEXT_LENGTH)
			{
				initializeCodeView();
				char[] array = m_cachedTextMesh.text.ToCharArray();
				array[NumberLength] = iButton.name.ToCharArray()[0];
				m_cachedTextMesh.SetText(new string(array));
				NumberLength++;
			}
			if (NumberLength == MAX_TEXT_LENGTH)
			{
				m_OkButton.GetComponent<BoxCollider>().enabled = true;
				m_OkButton.GetComponent<exSpriteBorder>().renderCamera = m_UICamera;
				m_OkButton.GetComponent<exSpriteBorder>().color = ENABLED_COLOR;
			}
			break;
		}
	}

	public string GetText()
	{
		if (NumberLength == 0)
		{
			return string.Empty;
		}
		return m_cachedTextMesh.text.Substring(0, NumberLength);
	}

	public void Delete1char()
	{
		m_OkButton.GetComponent<BoxCollider>().enabled = false;
		m_OkButton.GetComponent<exSpriteBorder>().renderCamera = m_UICamera;
		m_OkButton.GetComponent<exSpriteBorder>().color = DISABLED_COLOR;
		if (NumberLength >= 1)
		{
			char[] array = m_cachedTextMesh.text.ToCharArray();
			NumberLength--;
			array[NumberLength] = '-';
			m_cachedTextMesh.SetText(new string(array));
		}
	}

	private void initializeCodeView()
	{
		if (NumberLength < 1)
		{
			m_cachedTextMesh.SetText("--------");
		}
		if (!m_AlreadyInactiveNoticeText)
		{
			m_FriendNoticeText.SetActive(false);
			m_AlreadyInactiveNoticeText = true;
		}
		GetComponentInChildren<TextMesh>().fontSize = 33;
	}

	public void Clear()
	{
		NumberLength = 0;
		m_cachedTextMesh.SetText(string.Empty);
		m_FriendNoticeText.GetComponent<TextMeshHelper>().SetTextByKeyString("NEW_FRIEND_NUMBERINVITED_TEXT", true, string.Empty);
		m_FriendNoticeText.SetActive(true);
		m_AlreadyInactiveNoticeText = false;
	}
}
