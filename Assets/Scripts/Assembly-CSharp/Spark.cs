using UnityEngine;

public class Spark : MonoBehaviour
{
	private float time;

	private Vector3 gravity = Vector3.down;

	[SerializeField]
	private Fireworks parent;

	[SerializeField]
	private SpriteRenderer bodyRenderer;

	[SerializeField]
	private TrailRenderer trailRenderer;

	private Vector3 beginBodyScale = Vector3.one;

	private float startWidth;

	private float endWidth;

	private Color bodyColor;

	private Vector3 velocity;

	private float drag;

	private float trailTime = -1f;

	private GameObject scaleObj;

	private Vector3 scale;

	private void Awake()
	{
		if (trailRenderer != null)
		{
			startWidth = trailRenderer.startWidth;
			endWidth = trailRenderer.endWidth;
		}
		if (bodyRenderer != null)
		{
			scaleObj = new GameObject("BodyParent");
			scaleObj.transform.parent = bodyRenderer.transform.parent;
			scaleObj.transform.localPosition = Vector3.zero;
			bodyRenderer.transform.parent = scaleObj.transform;
			scaleObj.transform.localScale = (beginBodyScale = bodyRenderer.transform.localScale);
		}
	}

	private void FixedUpdate()
	{
		float fixedDeltaTime = Time.fixedDeltaTime;
		velocity += gravity * fixedDeltaTime;
		velocity *= drag;
		base.transform.localPosition += velocity * fixedDeltaTime;
	}

	public void Reset(Vector3 localPosition, Vector3 velocity, float gravityMultiplier, float drag, Vector3 scale, Color color, Color trailColor, float trailTime)
	{
		base.gameObject.SetActive(true);
		base.transform.localPosition = localPosition;
		this.scale = scale;
		if (trailRenderer != null)
		{
			float x = scale.x;
			trailRenderer.startWidth = x * startWidth;
			trailRenderer.endWidth = x * endWidth;
			trailRenderer.material = SimpleColorTexture.GetMaterial(trailRenderer.sharedMaterial, trailColor);
		}
		this.velocity = velocity;
		this.drag = drag;
		this.trailTime = trailTime;
		time = 0f;
		bodyColor = color;
		if (bodyRenderer != null)
		{
			bodyRenderer.color = color;
		}
		if (trailRenderer != null)
		{
			trailRenderer.startWidth = startWidth;
			trailRenderer.endWidth = endWidth;
			trailRenderer.time = -1f;
		}
		gravity = Physics.gravity * gravityMultiplier;
	}

	public void DisableTrail()
	{
		trailRenderer.enabled = false;
	}

	private void _SetAlpha(float a)
	{
		Color color = bodyColor;
		color.a *= a;
		if (bodyRenderer != null)
		{
			bodyRenderer.color = color;
		}
	}

	private void Update()
	{
		if (trailRenderer != null && trailRenderer.time < 0f && trailTime > 0f)
		{
			trailRenderer.time = trailTime;
		}
		time += Time.deltaTime;
		if (parent.enableChangeScaleFromLimit && bodyRenderer != null)
		{
			scaleObj.transform.localScale = parent.sparkBodySizeScale * beginBodyScale;
		}
		if (time > parent.sparkTime)
		{
			base.gameObject.SetActive(false);
			parent.NotifySparkInactive();
		}
		else if (time > parent.sparkFadeoutTime)
		{
			float value = (time - parent.sparkFadeoutTime) / (parent.sparkTime - parent.sparkFadeoutTime);
			value = 1f - Mathf.Clamp01(value);
			_SetAlpha(value);
			if (trailRenderer != null)
			{
				float x = scale.x;
				trailRenderer.startWidth = startWidth * (value * x);
				trailRenderer.endWidth = endWidth * (value * x);
			}
		}
	}
}
