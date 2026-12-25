using UnityEngine;

public class SeedTutorial : MonoBehaviour
{
	public Transform[] m_Filed;

	public GameObject[] m_Texture;

	public GameObject m_Shutter;

	public GameObject m_Focus;

	public GameObject m_handWheat;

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
		m_Shutter.SetActive(false);
		m_handWheat.SetActive(false);
		m_Focus.gameObject.SetActive(false);
	}

	public void Action_0()
	{
		m_Shutter.SetActive(true);
		m_Shutter.GetComponent<Animation>().Play("TutorialShutterOpen");
		EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.BarnEnter);
		EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.PatchTap);
	}

	public void Action_1()
	{
		m_handWheat.SetActive(true);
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
