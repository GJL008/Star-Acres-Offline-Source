using UnityEngine;

public class FishMover : MonoBehaviour
{
	[SerializeField]
	private float speedMultiplierFromScale;

	private FishPath fishPath;

	private bool stop;

	public int GuidePoints = 3;

	public float t;

	public float changePathInterval = 2.5f;

	private int[] guidePoint;

	public Vector3[] guidePath;

	private bool enablePathScale;

	private float pathScale = 1f;

	public float SpeedScale = 1f;

	public float moveSpeed = 2f;

	public Vector3 guide;

	[SerializeField]
	private float minRandomSpeed = 0.8f;

	[SerializeField]
	private float maxRandomSpeed = 1.6f;

	[SerializeField]
	private float minChangeRandomSpeedInterval = 0.5f;

	[SerializeField]
	private float maxChangeRandomSpeedInterval = 1.5f;

	private float randomSpeed = 1f;

	private float changeRandomSpeedInterval = float.MaxValue;

	public void SetScale(float scale)
	{
		SpeedScale *= (scale - 1f) * speedMultiplierFromScale + 1f;
	}

	public void Stop()
	{
		stop = true;
	}

	public void Restart()
	{
		stop = false;
	}

	public void Setup(FishPath fishPath, bool resetPosition)
	{
		this.fishPath = fishPath;
		Vector3[] path = fishPath.GetPath();
		guidePoint = new int[GuidePoints];
		guidePath = new Vector3[GuidePoints];
		for (int i = 0; i < guidePath.Length; i++)
		{
			guidePoint[i] = -1;
		}
		for (int j = 0; j < GuidePoints; j++)
		{
			while (true)
			{
				IL_0059:
				guidePoint[j] = Random.Range(0, path.Length);
				for (int k = 0; k < j; k++)
				{
					if (guidePoint[j] == guidePoint[k])
					{
						goto IL_0059;
					}
				}
				break;
			}
		}
		for (int l = 0; l < guidePoint.Length; l++)
		{
			guidePath[l] = path[guidePoint[l]];
		}
		if (resetPosition)
		{
			base.transform.position = guidePath[0];
			GetComponent<LookToFront>().SetLookDirection(guidePath[1] - guidePath[0]);
		}
	}

	public void SetMovePathScale(float scale)
	{
		if (scale == 1f)
		{
			enablePathScale = false;
			return;
		}
		enablePathScale = true;
		pathScale = scale;
	}

	private Vector3 _GetPoint(int i)
	{
		Vector3 vector = fishPath.GetPath()[i];
		if (enablePathScale)
		{
			Vector3 position = fishPath.transform.position;
			vector = (vector - position) * pathScale + position;
		}
		return vector;
	}

	private int _GetPointCount()
	{
		return fishPath.GetPath().Length;
	}

	private Vector3 _UpdateGuidePoint()
	{
		float num = t / changePathInterval;
		Vector3 vector = iTween.PointOnPath(guidePath, Mathf.Clamp01(1f - num));
		if ((vector - guidePath[1]).sqrMagnitude < 0.05f || num > 1f)
		{
			guidePoint[2] = guidePoint[1];
			guidePoint[1] = guidePoint[0];
			bool flag = false;
			int num2 = 0;
			Vector3 vector2 = _GetPoint(guidePoint[1]);
			Vector3 rhs = _GetPoint(guidePoint[2]) - vector2;
			do
			{
				flag = false;
				guidePoint[0] = Random.Range(0, _GetPointCount());
				for (int i = 1; i < guidePoint.Length; i++)
				{
					if (guidePoint[i] == guidePoint[0])
					{
						flag = true;
						break;
					}
					if (num2 < 12 && Vector3.Dot(_GetPoint(guidePoint[0]) - vector2, rhs) > 0f)
					{
						flag = true;
						num2++;
						break;
					}
				}
			}
			while (flag);
			for (int j = 0; j < guidePoint.Length; j++)
			{
				guidePath[j] = _GetPoint(guidePoint[j]);
			}
			t = 0f;
		}
		return vector;
	}

	private void Update()
	{
		_UpdatePositoin();
	}

	private void _UpdatePositoin()
	{
		if (!stop)
		{
			_UpdateRandomSpeed();
			float num = Time.deltaTime * SpeedScale * randomSpeed;
			t += num;
			guide = _UpdateGuidePoint();
			Vector3 position = base.transform.position;
			Vector3 vector = (guide - position).normalized * (moveSpeed * num);
			Vector3 vector2 = guide - position;
			position += ((!(vector.sqrMagnitude < vector2.sqrMagnitude)) ? vector2 : vector);
			base.transform.position = position;
		}
	}

	public void SetEnableRandomSpeed(bool enable)
	{
		if (enable)
		{
			changeRandomSpeedInterval = 0f;
			return;
		}
		randomSpeed = 1f;
		changeRandomSpeedInterval = float.MaxValue;
	}

	private void _UpdateRandomSpeed()
	{
		changeRandomSpeedInterval -= Time.deltaTime;
		if (!(changeRandomSpeedInterval > 0f))
		{
			changeRandomSpeedInterval = Random.Range(minChangeRandomSpeedInterval, maxChangeRandomSpeedInterval);
			randomSpeed = Random.Range(minRandomSpeed, maxRandomSpeed);
		}
	}
}
