using UnityEngine;

public class Shishiodoshi : MonoBehaviour
{
	[SerializeField]
	private GameObject rippleEffect;

	[SerializeField]
	private Vector3 ripplePosition;

	private ObjectManager objManager;

	private void Awake()
	{
		objManager = base.transform.parent.GetComponent<ObjectManager>();
	}

	private void PlayDecopartsSE()
	{
		if (GetComponent<Renderer>().isVisible)
		{
			EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.Shishiodoshi);
		}
	}

	private void PlayParticle()
	{
		if (GetComponent<Renderer>().isVisible)
		{
			GameObject gameObject = Object.Instantiate(rippleEffect);
			if (objManager.TurnFlag)
			{
				gameObject.GetComponent<LegacyParticleEmitter>().localVelocity = new Vector3(1f, 1f, 0f);
			}
			gameObject.SetParent(base.transform);
			gameObject.transform.localPosition = base.transform.localPosition + ripplePosition;
		}
	}
}
