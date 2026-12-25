using UnityEngine;

public class ShootingStarManager : MonoBehaviour
{
	[SerializeField]
	private GameObject shootingStarPrefab;

	[SerializeField]
	private Rect generatePositionRect;

	[SerializeField]
	private float minInterval = 0.5f;

	[SerializeField]
	private float maxInterval = 2f;

	[SerializeField]
	private float minSpeed = 50f;

	[SerializeField]
	private float maxSpeed = 100f;

	[SerializeField]
	private float minAngleRange = 10f;

	[SerializeField]
	private float maxAngleRange = 30f;

	[SerializeField]
	private float minScale = 0.5f;

	[SerializeField]
	private float maxScale = 1f;

	[SerializeField]
	private float minAliveTime = 1.5f;

	[SerializeField]
	private float maxAliveTime = 3f;

	[SerializeField]
	private float minFadeoutTime = 0.5f;

	[SerializeField]
	private float maxFadeoutTime = 0.5f;

	[HideInInspector]
	public bool emit = true;

	private Camera targetCamera;

	private float generateTime;

	private float generateInterval;

	private void Start()
	{
		_ResetInterval();
		ScreenPlacement component = GetComponent<ScreenPlacement>();
		targetCamera = component.m_Camera;
	}

	private void _GenerateShootingStar()
	{
		GameObject gameObject = Object.Instantiate(shootingStarPrefab);
		gameObject.transform.parent = base.transform;
		Vector3 localPosition = _GetGeneratePosition();
		gameObject.transform.localPosition = localPosition;
		float speed_ = Random.Range(minSpeed, maxSpeed);
		float num = Random.Range(minAngleRange, maxAngleRange);
		float num2 = localPosition.x - generatePositionRect.xMin;
		if (!(num2 > generatePositionRect.width * 0.7f) && (num2 < generatePositionRect.width * 0.3f || Random.Range(0, 2) == 0))
		{
			num = 180f - num;
		}
		float scale = Random.Range(minScale, maxScale);
		float fadeTime_ = Random.Range(minFadeoutTime, maxFadeoutTime);
		float aliveTime_ = Random.Range(minAliveTime, maxAliveTime);
		gameObject.GetComponent<ShootingStar>().SetParameter(aliveTime_, fadeTime_, speed_, num, scale, targetCamera);
	}

	private Vector3 _GetGeneratePosition()
	{
		float x = Random.Range(generatePositionRect.xMin, generatePositionRect.xMax);
		float y = Random.Range(generatePositionRect.yMin, generatePositionRect.yMax);
		return new Vector3(x, y, 0f);
	}

	private void _ResetInterval()
	{
		generateTime = 0f;
		generateInterval = Random.Range(minInterval, maxInterval);
	}

	private void Update()
	{
		if (emit)
		{
			_CheckTap();
			generateTime += Time.deltaTime;
			if (!(generateTime < generateInterval))
			{
				_GenerateShootingStar();
				_ResetInterval();
			}
		}
	}

	public void AllStarTap()
	{
		ShootingStar[] componentsInChildren = GetComponentsInChildren<ShootingStar>();
		foreach (ShootingStar shootingStar in componentsInChildren)
		{
			shootingStar.Tap();
		}
	}

	private void _CheckTap()
	{
		Vector3 zero = Vector3.zero;
		bool flag = true;
		if (Input.touchCount > 0)
		{
			zero = Input.touches[0].position;
		}
		else
		{
			if (!Input.GetMouseButton(0))
			{
				return;
			}
			zero = Input.mousePosition;
		}
		Ray ray = targetCamera.ScreenPointToRay(zero);
		RaycastHit[] array = Physics.RaycastAll(ray);
		for (int i = 0; i < array.Length; i++)
		{
			RaycastHit raycastHit = array[i];
			if (raycastHit.transform.name.IndexOf("ShootingStar") == 0)
			{
				ShootingStar component = raycastHit.collider.gameObject.GetComponent<ShootingStar>();
				if (component != null)
				{
					component.Tap();
				}
			}
		}
	}
}
