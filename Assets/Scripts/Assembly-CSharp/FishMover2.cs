using UnityEngine;

public class FishMover2 : MonoBehaviour
{
	[SerializeField]
	public FishMoveParam.Param Param;

	[SerializeField]
	private iTween.EaseType moveEaseType;

	private FishPath path;

	private Vector2 targetPosition;

	private bool turnLeft = true;

	[SerializeField]
	private float moveSpeed;

	[SerializeField]
	private float moveSpeedScale;

	private float moveInterval;

	private Vector2 moveVector;

	public void Setup(FishPath path, FishListParam.InnerClass param)
	{
		this.path = path;
		Vector3[] array = path.GetPath();
		Vector3 vector = array[Random.Range(0, array.Length)];
		base.transform.position = vector + (Vector3)(Random.insideUnitCircle * 2f);
		targetPosition = vector;
		Param = FishingController.GetFishMoveParam(param.MoveType);
		base.transform.localPosition = _NormalizePosition(base.transform.localPosition);
		base.transform.localRotation = Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));
		_ResetRandomMoveParam();
	}

	private void _ResetRandomMoveParam()
	{
		moveInterval = Random.Range(Param.MinMoveInterval, Param.MaxMoveInterval);
		Vector3[] array = path.GetPath();
		Vector2 vector = base.transform.position;
		Vector2 vector2 = array[Random.Range(0, array.Length)];
		float num = Random.Range(Param.MinMoveLength, Param.MaxMoveLength);
		Vector2 vector3 = vector2 - vector;
		targetPosition = vector3.normalized * num + vector;
		turnLeft = Vector3.Cross(base.transform.localRotation * Vector3.up, vector3).z < 0f;
		moveSpeed = Random.Range(Param.MinSpeed, Param.MaxSpeed);
		moveSpeedScale = 2f;
	}

	private Vector3 _NormalizePosition(Vector3 p)
	{
		p.z = p.y + 100f;
		return p;
	}

	private void Update()
	{
		float deltaTime = Time.deltaTime;
		moveInterval -= deltaTime;
		if (moveInterval > 0f)
		{
			return;
		}
		Vector2 vector = base.transform.position;
		if ((vector - targetPosition).sqrMagnitude < 0.5f)
		{
			_ResetRandomMoveParam();
			return;
		}
		Vector3 position = base.transform.position;
		Vector2 vector2 = position;
		Quaternion localRotation = base.transform.localRotation;
		Quaternion quaternion = Quaternion.FromToRotation(Vector3.up, targetPosition - vector2);
		float z = localRotation.eulerAngles.z;
		float num = quaternion.eulerAngles.z;
		float num2 = (Param.RotateLimit - moveInterval * Param.RotateLimitTimeParam) * deltaTime;
		if (Mathf.Abs(z - num) > 180f)
		{
			num += ((!(z > num)) ? (-360f) : 360f);
		}
		float num3 = 3f;
		float z2 = ((!turnLeft) ? ((!(z - num3 <= num) || !(num <= z + num2)) ? (z + num2) : num) : ((!(z - num2 <= num) || !(num <= z + num3)) ? (z - num2) : num));
		Quaternion quaternion2 = Quaternion.Euler(0f, 0f, z2);
		position += quaternion2 * Vector3.up * (moveSpeed * deltaTime * moveSpeedScale);
		base.transform.position = position;
		base.transform.localPosition = _NormalizePosition(base.transform.localPosition);
		base.transform.localRotation = quaternion2;
		if (moveSpeedScale > 0.5f)
		{
			moveSpeedScale -= 0.001f;
		}
	}
}
