using UnityEngine;

public class SailorCatLoopAnimation : MonoBehaviour
{
	private enum AnimState
	{
		NONE = 0,
		STAY_BACK = 1,
		WAIT_FRONT = 2,
		GLAD_BACK = 3,
		GLAD_BACK_LOOP = 4
	}

	private const string GLAD_BACK_ANIM_TAIL = "_gladBack_Animation";

	private const string WAIT_FRONT_ANIM_TAIL = "_waitFront_Animation";

	private const string STAY_BACK_ANIM_TAIL = "_stayBack_Animation";

	public exSpriteAnimation m_CatAnimation;

	[SerializeField]
	private exSpriteAnimation m_SailorFuku;

	[SerializeField]
	private exSpriteAnimation m_SailorHat;

	private AnimState m_CurrentState;

	private void Update()
	{
		if (m_CurrentState == AnimState.GLAD_BACK_LOOP && !m_CatAnimation.IsPlaying("glad_back"))
		{
			StartGladBackLoop();
		}
		if (m_CurrentState == AnimState.WAIT_FRONT && !m_CatAnimation.IsPlaying("waitflont"))
		{
			StartWaitFront();
		}
	}

	public void StartGladBackLoop()
	{
		if (!m_CatAnimation.IsPlaying("glad_back"))
		{
			m_CatAnimation.Play("glad_back");
			m_SailorHat.Play(m_SailorHat.name + "_gladBack_Animation");
			m_SailorFuku.Play(m_SailorFuku.name + "_gladBack_Animation");
			m_CurrentState = AnimState.GLAD_BACK_LOOP;
		}
	}

	public void StartGladBack()
	{
		if (!m_CatAnimation.IsPlaying("glad_back"))
		{
			m_CatAnimation.Play("glad_back");
			m_SailorHat.Play(m_SailorHat.name + "_gladBack_Animation");
			m_SailorFuku.Play(m_SailorFuku.name + "_gladBack_Animation");
			m_CurrentState = AnimState.GLAD_BACK;
		}
	}

	public void StartStayBack()
	{
		if (!m_CatAnimation.IsPlaying("stayback"))
		{
			m_CatAnimation.Play("stayback");
			m_SailorHat.Play(m_SailorHat.name + "_stayBack_Animation");
			m_SailorFuku.Play(m_SailorFuku.name + "_stayBack_Animation");
			m_CurrentState = AnimState.STAY_BACK;
		}
	}

	public void StartWaitFront()
	{
		if (!m_CatAnimation.IsPlaying("waitflont"))
		{
			m_CatAnimation.Play("waitflont");
			m_SailorHat.Play(m_SailorHat.name + "_waitFront_Animation");
			m_SailorFuku.Play(m_SailorFuku.name + "_waitFront_Animation");
			m_CurrentState = AnimState.WAIT_FRONT;
		}
	}
}
