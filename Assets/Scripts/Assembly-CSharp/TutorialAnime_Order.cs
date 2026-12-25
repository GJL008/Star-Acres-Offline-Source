using UnityEngine;

public class TutorialAnime_Order : TutorialAnimeBase
{
	public GameObject m_icon;

	public GameObject m_label;

	public TextMesh counter1;

	public TextMesh counter2;

	public TextMeshHelper title;

	private void SetCounter(int n)
	{
		TextMesh textMesh = counter1;
		string text = string.Empty + n;
		counter2.text = text;
		textMesh.text = text;
		title.SetTextByKeyString("NORMAL_MEMO_TITLE", true, string.Empty);
	}

	protected override void ResetAnimation()
	{
		base.ResetAnimation();
		SetCounter(3);
		m_icon.SetActive(false);
		m_label.SetActive(true);
	}

	private void ActiveIcon()
	{
		m_icon.SetActive(true);
		m_label.SetActive(false);
		EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.PopUpTap);
	}

	private void DeactiveIcon()
	{
		m_icon.SetActive(false);
		m_label.SetActive(true);
		SetCounter(2);
	}

	private void PlayBasketSE()
	{
		EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.BasketTap);
	}
}
