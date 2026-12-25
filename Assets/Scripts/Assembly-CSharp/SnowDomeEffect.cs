using UnityEngine;

public class SnowDomeEffect : MonoBehaviour
{
	public LegacyParticleEmitter effectBack;

	public LegacyParticleEmitter effectFront;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void EffectStart()
	{
		GameObject gameObject = Object.Instantiate(effectBack.gameObject);
		GameObject gameObject2 = Object.Instantiate(effectFront.gameObject);
		gameObject.transform.parent = base.transform;
		gameObject2.transform.parent = base.transform;
		gameObject.transform.localPosition = new Vector3(0f, 3f, 0.1f);
		gameObject2.transform.localPosition = new Vector3(0f, 3f, -0.1f);
	}
}
