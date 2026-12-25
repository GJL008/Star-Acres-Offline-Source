using UnityEngine;

public class FishShadowScale : MonoBehaviour
{
	private Transform cache;

	[SerializeField]
	private float minScale = 0.5f;

	private void Awake()
	{
		cache = base.transform;
	}

	private void Update()
	{
		float num = Mathf.Abs(Vector3.Dot(cache.rotation * Vector3.up, Vector3.left));
		num = num * (1f - minScale) + minScale;
		cache.localScale = new Vector3(1f, num, 1f);
	}
}
