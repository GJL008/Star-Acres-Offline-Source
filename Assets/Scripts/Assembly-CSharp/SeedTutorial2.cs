using UnityEngine;

public class SeedTutorial2 : MonoBehaviour
{
	public Transform[] m_Filed;

	public GameObject[] m_Texture;

	public GameObject m_PopUp;

	public GameObject m_Icon;

	public GameObject m_Focus;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void Action_Start()
	{
		for (int i = 0; i < m_Texture.Length; i++)
		{
			m_Texture[i].SetActive(false);
		}
		m_PopUp.SetActive(false);
		exSprite component = m_Icon.GetComponent<exSprite>();
		if (component != null)
		{
			component.scale = new Vector2(2f, 2f);
		}
		m_Icon.transform.localPosition = new Vector3(-220f, 100f, -1f);
		m_Focus.gameObject.SetActive(false);
	}

	public void Action_0()
	{
		m_PopUp.SetActive(true);
		m_PopUp.GetComponent<Animation>().Play("TutorialOpenPopUp");
		EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.PatchTap);
	}

	public void Action_1()
	{
		exSprite component = m_Icon.GetComponent<exSprite>();
		if (component != null)
		{
			component.scale = new Vector2(2.5f, 2.5f);
		}
		m_Icon.GetComponent<Animation>().Play("TutorialCorn");
		EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.PopUpTap);
	}

	public void Action_2()
	{
		m_Texture[0].SetActive(true);
		EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.Seeding);
	}

	public void Action_3()
	{
		m_Texture[1].SetActive(true);
		EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.Seeding);
	}

	public void Action_4()
	{
		m_Texture[2].SetActive(true);
		EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.Seeding);
	}

	public void Action_5()
	{
		m_Texture[3].SetActive(true);
		EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.Seeding);
	}
}
