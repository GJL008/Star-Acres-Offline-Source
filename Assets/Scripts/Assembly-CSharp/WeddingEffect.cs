using UnityEngine;

public class WeddingEffect : MonoBehaviour
{
	public LegacyParticleEmitter effectPink;

	public LegacyParticleEmitter effectYellow;

	public void EffectStart(Vector3 position)
	{
		GameObject gameObject = ((!(0.5f < Random.value)) ? Object.Instantiate(effectYellow.gameObject) : Object.Instantiate(effectPink.gameObject));
		gameObject.transform.parent = base.transform;
		gameObject.transform.localPosition = new Vector3(position.x, position.y, -1f);
	}
}
