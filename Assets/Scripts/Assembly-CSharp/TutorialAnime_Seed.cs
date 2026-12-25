using UnityEngine;

public class TutorialAnime_Seed : TutorialAnimeBase
{
	public GameObject[] m_Texture;

	public GameObject m_Popup;

	public GameObject m_WheatIcon;

	public GameObject m_PopupWheatIcon;

	public TextMesh m_WheatCounter1;

	public TextMesh m_WheatCounter2;

	[SerializeField]
	private GameObject useItemSpritePrefab;

	private int counter = 8;

	protected override void ResetAnimation()
	{
		base.ResetAnimation();
		for (int i = 0; i < m_Texture.Length; i++)
		{
			m_Texture[i].SetActive(false);
		}
		counter = 8;
		TextMesh wheatCounter = m_WheatCounter1;
		string text = "8";
		m_WheatCounter2.text = text;
		wheatCounter.text = text;
		m_Popup.SetActive(false);
		m_WheatIcon.SetActive(false);
		m_PopupWheatIcon.SetActive(true);
	}

	private void Action(int i)
	{
		GameObject gameObject = m_Texture[i];
		gameObject.SetActive(true);
		CreateUseItemAnimation(gameObject.transform.position, ItemList.WHEAT, gameObject.transform);
		TextMesh wheatCounter = m_WheatCounter1;
		string text = string.Empty + --counter;
		m_WheatCounter2.text = text;
		wheatCounter.text = text;
	}

	private void ActiveWheatIcon()
	{
		m_PopupWheatIcon.SetActive(false);
		m_WheatIcon.SetActive(true);
		EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.PopUpTap);
	}
}
