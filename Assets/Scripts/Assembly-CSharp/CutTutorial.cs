using UnityEngine;

public class CutTutorial : MonoBehaviour
{
	public Transform[] m_Filed;

	public GameObject[] m_Particle;

	public GameObject[] m_Crop_0;

	public GameObject[] m_Crop_1;

	public GameObject[] m_Texture;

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
			m_Texture[i].SetActive(true);
		}
		for (int j = 0; j < m_Crop_0.Length; j++)
		{
			m_Crop_0[j].GetComponent<Animation>().Stop();
			m_Crop_0[j].SetActive(false);
		}
		for (int k = 0; k < m_Crop_1.Length; k++)
		{
			m_Crop_1[k].GetComponent<Animation>().Stop();
			m_Crop_1[k].SetActive(false);
		}
		for (int l = 0; l < m_Texture.Length; l++)
		{
			m_Particle[l].SetActive(true);
		}
	}

	public void Action_0()
	{
		m_Texture[0].SetActive(false);
		m_Crop_0[0].SetActive(true);
		m_Crop_1[0].SetActive(true);
		m_Crop_0[0].GetComponent<Animation>().Play("TutorialHarvestCrops_0");
		m_Crop_1[0].GetComponent<Animation>().Play("TutorialHarvestCrops_1");
		m_Particle[0].SetActive(false);
		EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.PatchHarvesting);
	}

	public void Action_1()
	{
		m_Texture[1].SetActive(false);
		m_Crop_0[1].SetActive(true);
		m_Crop_1[1].SetActive(true);
		m_Crop_0[1].GetComponent<Animation>().Play("TutorialHarvestCrops_0");
		m_Crop_1[1].GetComponent<Animation>().Play("TutorialHarvestCrops_1");
		m_Particle[1].SetActive(false);
		EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.PatchHarvesting);
	}

	public void Action_2()
	{
		m_Texture[2].SetActive(false);
		m_Crop_0[2].SetActive(true);
		m_Crop_1[2].SetActive(true);
		m_Crop_0[2].GetComponent<Animation>().Play("TutorialHarvestCrops_0");
		m_Crop_1[2].GetComponent<Animation>().Play("TutorialHarvestCrops_1");
		m_Particle[2].SetActive(false);
		EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.PatchHarvesting);
	}

	public void Action_3()
	{
		m_Texture[3].SetActive(false);
		m_Crop_0[3].SetActive(true);
		m_Crop_1[3].SetActive(true);
		m_Crop_0[3].GetComponent<Animation>().Play("TutorialHarvestCrops_0");
		m_Crop_1[3].GetComponent<Animation>().Play("TutorialHarvestCrops_1");
		m_Particle[3].SetActive(false);
		EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.PatchHarvesting);
	}
}
