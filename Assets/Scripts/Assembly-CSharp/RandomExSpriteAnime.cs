using UnityEngine;

public class RandomExSpriteAnime : MonoBehaviour
{
	[SerializeField]
	private float firstMinInterval = 5f;

	[SerializeField]
	private float firstMaxInterval = 5f;

	[SerializeField]
	private float minInterval = 1f;

	[SerializeField]
	private float maxInterval = 3f;

	private exSpriteAnimation exAnimation;

	private float time;

	private float interval;

	private void Awake()
	{
		interval = Random.Range(firstMinInterval, firstMaxInterval);
		exAnimation = GetComponent<exSpriteAnimation>();
	}

	private void _SetInterval()
	{
		float num = 0f;
		num = exAnimation.GetCurrentAnimation().length;
		interval = Random.Range(minInterval, maxInterval) + num;
	}

	private exSpriteAnimClip _GetRandomClip()
	{
		return exAnimation.animations[Random.Range(0, exAnimation.animations.Count - 1)];
	}

	private void Update()
	{
		if (!exAnimation.IsPlaying(string.Empty))
		{
			time += Time.deltaTime;
			if (!(time < interval))
			{
				exSpriteAnimClip exSpriteAnimClip2 = _GetRandomClip();
				exAnimation.Play(exSpriteAnimClip2.name);
				time = 0f;
				_SetInterval();
			}
		}
	}
}
