using System;
using UnityEngine;

public class ShootingStar : MonoBehaviour
{
	[SerializeField]
	private float aliveTime = 2f;

	[SerializeField]
	private float fadeTime = 1f;

	[SerializeField]
	private float particleFadeTiming = 0.3f;

	private float fadeTimeCount;

	private float speed = 100f;

	[SerializeField]
	private exSprite sprite;

	[SerializeField]
	private LegacyParticleAnimator particleAnimator;

	[SerializeField]
	private LegacyParticleEmitter emitter;

	[SerializeField]
	private LegacyParticleEmitter destroyEmittor;

	private float firstSpriteAlpha;

	private float[] firstAlphaColor;

	private Camera targetCamera;

	private float noDestroyTime = 5f;

	private void Start()
	{
		firstSpriteAlpha = sprite.color.a;
		firstAlphaColor = Array.ConvertAll(particleAnimator.colorAnimation, (Color c) => c.a);
		fadeTimeCount = fadeTime;
		sprite.renderCamera = targetCamera;
		emitter = GetComponentInChildren<LegacyParticleEmitter>();
	}

	private void _SetAlpha(float a)
	{
		Color color = sprite.color;
		color.a = a * firstSpriteAlpha;
		sprite.color = color;
	}

	public void SetParameter(float aliveTime_, float fadeTime_, float speed_, float angle, float scale, Camera targetCamera)
	{
		aliveTime /= scale;
		aliveTime = aliveTime_;
		fadeTime = fadeTime_;
		if (scale <= 1f)
		{
			speed = speed_ * (scale * scale);
		}
		else
		{
			speed = speed_ * scale;
		}
		base.transform.localRotation = Quaternion.Euler(0f, 0f, angle);
		base.transform.localScale = Vector3.one * scale;
		_SetParticleScale(emitter, scale);
		_SetParticleScale(destroyEmittor, scale);
		this.targetCamera = targetCamera;
	}

	private static void _SetParticleScale(LegacyParticleEmitter emitter, float scale)
	{
		emitter.minSize *= scale;
		emitter.maxSize *= scale;
		emitter.rndVelocity *= scale;
	}

	private void _SetParticleAlpha(float a)
	{
		Color[] colorAnimation = particleAnimator.colorAnimation;
		for (int i = 0; i < colorAnimation.Length; i++)
		{
			colorAnimation[i].a = a * firstAlphaColor[i];
		}
		particleAnimator.colorAnimation = colorAnimation;
	}

	public void Tap()
	{
		aliveTime = 0f;
		fadeTimeCount = 0f;
		noDestroyTime = 5f;
		if (GetComponent<Collider>() != null)
		{
			GetComponent<Collider>().enabled = false;
		}
	}

	private void Update()
	{
		float deltaTime = Time.deltaTime;
		noDestroyTime -= deltaTime;
		if (noDestroyTime < 0f && !GetComponent<Renderer>().isVisible)
		{
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		Vector3 vector = base.transform.localRotation * Vector3.left * (Time.deltaTime * speed);
		base.transform.localPosition += vector;
		aliveTime -= deltaTime;
		if (aliveTime > 0f)
		{
			return;
		}
		fadeTimeCount -= deltaTime;
		float num = Mathf.Clamp01(fadeTimeCount / fadeTime);
		_SetAlpha(num);
		if (num <= 0f)
		{
			sprite.color = new Color(1f, 1f, 1f, 0f);
			if (emitter != null)
			{
				emitter.emit = false;
			}
			if (destroyEmittor != null && destroyEmittor.gameObject != null)
			{
				destroyEmittor.gameObject.SetActive(true);
			}
		}
		if (!(fadeTimeCount > 0f) && !GetComponent<Renderer>().isVisible)
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}
}
