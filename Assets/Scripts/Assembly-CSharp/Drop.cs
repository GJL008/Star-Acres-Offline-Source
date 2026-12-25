using UnityEngine;

public class Drop : MonoBehaviour
{
	[SerializeField]
	private exSprite sprite;

	private float t;

	private float lifeTime;

	private float beginScale;

	private float lastScale;

	private Vector3 basePosition;

	private Vector3 position;

	private Vector3 speed;

	private RippleManager manager;

	private Vector2 baseScale;

	private Vector3 beforePosition = Vector3.zero;

	private void Awake()
	{
		baseScale = sprite.scale;
	}

	public void Setup(RippleManager manager)
	{
		this.manager = manager;
		t = 0f;
		lifeTime = Random.Range(manager.minLifeTime, manager.maxLifeTime);
		basePosition = manager.transform.position;
		position = new Vector3(Random.Range(0f - manager.beginPositionX, manager.beginPositionX) + manager.beginPositionOffsetX, Random.Range(0f - manager.beginPositionY, manager.beginPositionY) + manager.beginPositionOffsetY, 0f);
		position = Vector3.Scale(position, manager.transform.lossyScale);
		Quaternion rotation = manager.transform.rotation;
		speed = rotation * manager.speed + Random.insideUnitSphere * manager.randomRange;
		position = rotation * position;
		baseScale.y = ((!(Mathf.Sign(speed.x) > 0f)) ? (0f - Mathf.Abs(baseScale.y)) : Mathf.Abs(baseScale.y));
		beginScale = Random.Range(manager.minFirstScale, manager.maxFirstScale);
		lastScale = beginScale * manager.lastScale;
		beforePosition = basePosition - manager.worldRotate * speed;
		_Update(0f, 0f);
	}

	private void _Update(float dt, float a)
	{
		Color color = Color.Lerp(manager.beginColor, manager.endColor, a);
		sprite.scale = baseScale * Mathf.Lerp(beginScale, lastScale, a);
		sprite.color = color;
		speed += manager.gravity * dt;
		position += speed * dt;
		base.transform.position = basePosition + manager.worldRotate * position;
		Vector2 vector = base.transform.position - beforePosition;
		base.transform.rotation = Quaternion.FromToRotation(Vector3.right, vector);
		beforePosition = base.transform.position;
	}

	private void Update()
	{
		float deltaTime = Time.deltaTime;
		t += deltaTime;
		if (t > lifeTime)
		{
			manager.Release(this);
		}
		else
		{
			_Update(deltaTime, t / lifeTime);
		}
	}
}
