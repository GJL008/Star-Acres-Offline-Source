using UnityEngine;

public class RandomAnimation : MonoBehaviour
{
	private exSpriteAnimation spriteAnimation;

	[SerializeField]
	private float minTime = 10f;

	[SerializeField]
	private float maxTime = 30f;

	private float deltaTime;

	private float randomTime;

	private void Start()
	{
		spriteAnimation = GetComponent<exSpriteAnimation>();
	}

	private void Update()
	{
		if (!(spriteAnimation == null))
		{
			deltaTime += Time.deltaTime;
			if (deltaTime >= randomTime)
			{
				spriteAnimation.Play(spriteAnimation.defaultAnimation.name);
				SetRandomTime();
				ReSetDeltaTime();
			}
		}
	}

	private void SetRandomTime()
	{
		randomTime = Random.Range((int)minTime, (int)maxTime);
	}

	private void ReSetDeltaTime()
	{
		deltaTime = 0f;
	}
}
