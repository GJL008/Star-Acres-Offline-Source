using UnityEngine;

public class ShopCatLoopAnimation : MonoBehaviour
{
	public exSpriteAnimation m_Animation;

	public exSpriteAnimation m_ApronAnimation;

	private void Start()
	{
	}

	private void Update()
	{
		if (!m_Animation.IsPlaying(string.Empty))
		{
			m_Animation.Play("waitflont");
			m_ApronAnimation.Play("APRON_waitfront");
		}
	}
}
