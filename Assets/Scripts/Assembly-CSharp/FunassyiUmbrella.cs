using System.Collections.Generic;
using UnityEngine;

public class FunassyiUmbrella : FunassyiChair
{
	[SerializeField]
	private List<exSpriteAnimation> m_RainDropAnimations;

	public void PlayRainDropAnimation()
	{
		if (m_RainDropAnimations == null)
		{
			return;
		}
		foreach (exSpriteAnimation rainDropAnimation in m_RainDropAnimations)
		{
			rainDropAnimation.gameObject.SetActive(true);
			rainDropAnimation.Play(rainDropAnimation.defaultAnimation.name);
		}
	}

	public void StopRainDropAnimation()
	{
		if (m_RainDropAnimations == null)
		{
			return;
		}
		foreach (exSpriteAnimation rainDropAnimation in m_RainDropAnimations)
		{
			rainDropAnimation.Stop();
			rainDropAnimation.gameObject.SetActive(false);
		}
	}
}
