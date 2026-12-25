using UnityEngine;

public class FireworksCannon : MonoBehaviour
{
	[SerializeField]
	private GameObject[] fireworks;

	[SerializeField]
	private float minInterval;

	[SerializeField]
	private float maxInterval;

	private float interval;

	private void _ResetInterval()
	{
		interval = Random.Range(minInterval, maxInterval);
	}

	private void Update()
	{
		interval -= Time.deltaTime;
		if (interval < 0f)
		{
			GameObject gameObject = Object.Instantiate(fireworks[Random.Range(0, fireworks.Length)]);
			Transform transform = gameObject.transform;
			transform.parent = base.transform;
			transform.localScale = Vector3.one;
			transform.localPosition = Vector3.zero;
			_ResetInterval();
		}
	}
}
