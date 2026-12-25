using UnityEngine;

public class TutorialAnime_Seed2 : TutorialAnimeBase
{
	public GameObject[] m_Texture;

	public GameObject m_Popup;

	public GameObject m_Icon;

	public GameObject m_PopupIcon;

	public TextMesh m_WheatCounter1;

	public TextMesh m_WheatCounter2;

	[SerializeField]
	private GameObject useItemSpritePrefab;

	private int counter = 4;

	protected override void ResetAnimation()
	{
		base.ResetAnimation();
		for (int i = 0; i < m_Texture.Length; i++)
		{
			m_Texture[i].SetActive(false);
		}
		counter = 4;
		TextMesh wheatCounter = m_WheatCounter1;
		string text = string.Empty + counter;
		m_WheatCounter2.text = text;
		wheatCounter.text = text;
		m_Popup.SetActive(false);
		m_Icon.SetActive(false);
		m_PopupIcon.SetActive(true);
	}

	private void Action(int i)
	{
		GameObject gameObject = m_Texture[i];
		gameObject.SetActive(true);
		CreateUseItemAnimation(gameObject.transform.position, ItemList.ASTRAGALUS, gameObject.transform);
		TextMesh wheatCounter = m_WheatCounter1;
		string text = string.Empty + --counter;
		m_WheatCounter2.text = text;
		wheatCounter.text = text;
	}

	private void ActiveWheatIcon()
	{
		m_Icon.SetActive(true);
		m_PopupIcon.SetActive(false);
		EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.PopUpTap);
	}
}
