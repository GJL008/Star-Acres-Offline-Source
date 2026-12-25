using UnityEngine;

public class WeddingGlassTower : DecopartsManager
{
	[SerializeField]
	private Animation m_Animation;

	private bool m_IsPouring;

	public override void TapAction()
	{
		if (m_IsPouring)
		{
			m_IsPouring = false;
			m_Animation.Stop();
			m_Animation.Play("GlassTowerReset");
		}
		else
		{
			m_IsPouring = true;
			m_Animation.Play("GlassTower");
			EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.WEDDINGGLASSTOWER);
		}
	}

	protected override void Update()
	{
		base.Update();
		if (!objManager.IsFixed())
		{
			m_IsPouring = false;
			m_Animation.Stop();
			m_Animation.Play("GlassTowerReset");
		}
	}
}
