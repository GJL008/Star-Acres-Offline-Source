using UnityEngine;

public class NyankoTapAnimation : MonoBehaviour
{
	[SerializeField]
	private Animation targetAnimation;

	[SerializeField]
	private AnimationClip[] animes;

	private void OnTap()
	{
		if (!targetAnimation.isPlaying && animes.Length != 0)
		{
			AnimationClip animationClip = animes[Random.Range(0, animes.Length)];
			targetAnimation.Play(animationClip.name);
		}
	}
}
