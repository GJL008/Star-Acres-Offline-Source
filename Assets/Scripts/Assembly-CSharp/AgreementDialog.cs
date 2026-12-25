using UnityEngine;

public class AgreementDialog : MonoBehaviour
{
	public TextMeshHelper m_TitleText;

	public TextMeshHelper m_AgreementText;

	public TextMeshHelper m_AgreeText;

	public TextMeshHelper m_CheckText;

	public TextMeshHelper m_AdvancedText;

	public GameObject CheckIcon;

	public exSpriteBorder AgreeButton;

	public BoxCollider AgreeButtonBoxCollider;

	public GameObject m_AdvancedButton;

	private bool m_CheckFlag;

	private void Start()
	{
		m_CheckFlag = false;
		CheckIcon.SetActive(false);
		AgreeButtonSet();
		TextSet();
		WebRequest.sInstance.GetAdvancedStatus((AdvancedModel advancedModel) =>
		{
			AdvancedButtonCheck(advancedModel);
		}, false);
	}

	private void Update()
	{
		BootController.sInstance.CheckTouch();
	}

	public void ButtonReleased(ButtonManager iButton)
	{
		switch (iButton.name)
		{
		case "AgreementTextButton":
			UIController.OpenWebView("/help/terms");
			break;
		case "AgreeButton":
			WebRequest.sInstance.CreateUserData();
			break;
		case "CheckBox":
			m_CheckFlag = !m_CheckFlag;
			CheckIcon.SetActive(m_CheckFlag);
			AgreeButtonSet();
			break;
		case "AdvancedButton":
			UIController.OpenDialog("DialogModelChange");
			break;
		}
	}

	private void TextSet()
	{
		m_TitleText.SetTextByKeyString("PROTECTION_TITLE", true, string.Empty);
		m_AgreementText.SetTextByKeyString("TERMS_CONSENT", true, string.Empty);
		m_AgreeText.SetTextByKeyString("TERMS_AGREE", true, string.Empty);
		m_CheckText.SetTextByKeyString("TERMS_MESSAGE", true, string.Empty);
	}

	public void AgreeButtonSet()
	{
		if (m_CheckFlag)
		{
			AgreeButton.color = new Color(0.25f, 0.8f, 0.05f, 1f);
			AgreeButtonBoxCollider.enabled = true;
		}
		else
		{
			AgreeButton.color = Color.gray;
			AgreeButtonBoxCollider.enabled = false;
		}
	}

	public void OpenAnimation()
	{
		GetComponent<Animation>().Play("OpenDialog");
	}

	public void CloseAnimation()
	{
		GetComponent<Animation>().Play("CloseDialog");
	}

	public void AdvancedButtonCheck(AdvancedModel advancedModel)
	{
		if (!advancedModel.isNotOpen)
		{
			AdvancedButtonOn();
		}
	}

	public void AdvancedButtonOn()
	{
		m_AdvancedButton.SetActive(true);
	}
}
