using System.Collections.Generic;
using UnityEngine;

public class RippleManager : MonoBehaviour
{
	[SerializeField]
	private GameObject dropPrefab;

	[SerializeField]
	private List<GameObject> drops;

	[SerializeField]
	private float minEmitInterval;

	[SerializeField]
	private float maxEmitInterval;

	[SerializeField]
	private Vector3 worldRotateEuler;

	[SerializeField]
	public float beginPositionX;

	[SerializeField]
	public float beginPositionOffsetX;

	[SerializeField]
	public float beginPositionY;

	[SerializeField]
	public float beginPositionOffsetY;

	[SerializeField]
	public int minSameEmits = 3;

	[SerializeField]
	public int maxSameEmits = 6;

	[SerializeField]
	public Vector3 speed = new Vector3(-2f, 0f, 3f);

	[SerializeField]
	public Vector3 gravity = new Vector3(0f, 0f, -5f);

	[SerializeField]
	public float randomRange = 1f;

	[SerializeField]
	public float minFirstScale = 1f;

	[SerializeField]
	public float maxFirstScale = 2f;

	[SerializeField]
	public float lastScale = 1.5f;

	[SerializeField]
	public float minLifeTime = 1f;

	[SerializeField]
	public float maxLifeTime = 2f;

	[SerializeField]
	public Color beginColor;

	[SerializeField]
	public Color endColor;

	private float emitInterval;

	public Quaternion worldRotate;

	private void Start()
	{
		worldRotate = Quaternion.Euler(worldRotateEuler);
		emitInterval = 0f;
	}

	public void Release(Drop drop)
	{
		drop.gameObject.SetActive(false);
		drops.Add(drop.gameObject);
	}

	private void Update()
	{
		worldRotate = Quaternion.Euler(worldRotateEuler);
		emitInterval -= Time.deltaTime;
		if (emitInterval > 0f)
		{
			return;
		}
		emitInterval = Random.Range(minEmitInterval, maxEmitInterval);
		int num = Random.Range(minSameEmits, maxSameEmits);
		while (num-- > 0)
		{
			GameObject gameObject;
			if (drops.Count > 0)
			{
				gameObject = drops[drops.Count - 1];
				drops.RemoveAt(drops.Count - 1);
				gameObject.gameObject.SetActive(true);
			}
			else
			{
				gameObject = Object.Instantiate(dropPrefab);
				gameObject.transform.parent = base.transform;
			}
			Drop component = gameObject.GetComponent<Drop>();
			component.Setup(this);
		}
	}
}
