using UnityEngine;

public class TutorialHand : MonoBehaviour
{
	public GameObject m_CloseButton;

	public CutTutorial m_CutTutorial;

	public SeedTutorial m_SeedTutorial;

	public SeedTutorial2 m_SeedTutorial2;

	public GameObject m_whate;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void CutTutorial_Start()
	{
		m_CutTutorial.Action_Start();
	}

	public void CutTutorial_0()
	{
		m_CutTutorial.Action_0();
	}

	public void CutTutorial_1()
	{
		m_CutTutorial.Action_1();
	}

	public void CutTutorial_2()
	{
		m_CutTutorial.Action_2();
	}

	public void CutTutorial_3()
	{
		m_CutTutorial.Action_3();
	}

	public void SeedTutorial_Start()
	{
		m_SeedTutorial.Action_Start();
	}

	public void SeedTutorial_0()
	{
		m_SeedTutorial.Action_0();
	}

	public void SeedTutorial_1()
	{
		m_SeedTutorial.Action_1();
	}

	public void SeedTutorial_2()
	{
		m_SeedTutorial.Action_2();
	}

	public void SeedTutorial_3()
	{
		m_SeedTutorial.Action_3();
	}

	public void SeedTutorial_4()
	{
		m_SeedTutorial.Action_4();
	}

	public void SeedTutorial_5()
	{
		m_SeedTutorial.Action_5();
	}

	public void SeedTutorial2_Start()
	{
		m_SeedTutorial2.Action_Start();
	}

	public void SeedTutorial2_0()
	{
		m_SeedTutorial2.Action_0();
	}

	public void SeedTutorial2_1()
	{
		m_SeedTutorial2.Action_1();
	}

	public void SeedTutorial2_2()
	{
		m_SeedTutorial2.Action_2();
	}

	public void SeedTutorial2_3()
	{
		m_SeedTutorial2.Action_3();
	}

	public void SeedTutorial2_4()
	{
		m_SeedTutorial2.Action_4();
	}

	public void SeedTutorial2_5()
	{
		m_SeedTutorial2.Action_5();
	}

	public void HandOneActionFinish()
	{
		m_CloseButton.SetActive(true);
		m_whate.SetActive(false);
	}

	private void BgBlackCollision(bool flag)
	{
	}
}
