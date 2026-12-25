using System.Collections;
using UnityEngine;

public class Star : MonoBehaviour
{
	[SerializeField]
	private LegacyParticleEmitter tapParticleEmitter;

	[SerializeField]
	private Camera mainCamera;

	[SerializeField]
	private float minScale = 0.7f;

	[SerializeField]
	private float scaleDownTime = 1f;

	[SerializeField]
	private float backTime = 2f;

	[SerializeField]
	private iTween.EaseType backEaseType = iTween.EaseType.easeOutElastic;

	private SimpleTapUtility tapUtility = new SimpleTapUtility();

	private Vector3 maxRndVelocity;

	public bool EnabledTap
	{
		set
		{
			tapUtility.EnabledTap = value;
		}
	}

	private void Awake()
	{
		maxRndVelocity = tapParticleEmitter.rndVelocity;
	}

	private void Start()
	{
		tapUtility.AddCamera(mainCamera);
	}

	private void _OnTapBegin()
	{
		if (base.tag == "Opening")
		{
			iTween.Stop();
		}
		iTween.ScaleTo(base.gameObject, Vector3.one * minScale, scaleDownTime);
	}

	private void _OnTapEnd()
	{
		if (base.tag == "Opening")
		{
			iTween.Stop();
		}
		Hashtable hashtable = new Hashtable();
		hashtable.Add("scale", Vector3.one);
		hashtable.Add("time", backTime);
		hashtable.Add("easetype", backEaseType);
		iTween.ScaleTo(base.gameObject, hashtable);
		tapParticleEmitter.rndVelocity = maxRndVelocity * Mathf.InverseLerp(1f, minScale, base.gameObject.transform.localScale.x);
		tapParticleEmitter.Emit();
	}

	private void Update()
	{
		tapUtility.CheckTouch();
	}
}
