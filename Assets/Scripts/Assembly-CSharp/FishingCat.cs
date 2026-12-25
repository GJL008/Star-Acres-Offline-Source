using UnityEngine;

public class FishingCat : MonoBehaviour
{
	public Animation[] m_AnimationParts;

	public string m_TapActionName = "Tap";

	public Animation m_TapFinishCheckTarget;

	private bool m_TapActionFlag;

	private void Start()
	{
	}

	private void Update()
	{
		if (m_TapActionFlag && !m_TapFinishCheckTarget.IsPlaying(m_TapFinishCheckTarget.clip.name + m_TapActionName))
		{
			m_TapActionFlag = false;
			for (int i = 0; i < m_AnimationParts.Length; i++)
			{
				m_AnimationParts[i].Play(m_AnimationParts[i].clip.name);
			}
		}
	}

	public void TapAction()
	{
		m_TapActionFlag = true;
		for (int i = 0; i < m_AnimationParts.Length; i++)
		{
			m_AnimationParts[i].Play(m_AnimationParts[i].clip.name + m_TapActionName);
		}
	}
}
