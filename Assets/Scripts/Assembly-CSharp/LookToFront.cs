using UnityEngine;

public class LookToFront : MonoBehaviour
{
	[SerializeField]
	private Vector2 baseDirection;

	[SerializeField]
	private FishShadow shadow;

	private Vector3 beforePosition;

	[SerializeField]
	public bool limitRotate = true;

	[SerializeField]
	public float maxRotateDegree = 30f;

	public float AngleGap;

	[SerializeField]
	private float param;

	public void SetLookDirection(Vector2 direction)
	{
		base.transform.localRotation = _GetRotate(direction);
		beforePosition = base.transform.position;
	}

	public void SetLookDirectionWithLimit(Vector2 direction, float limit)
	{
		base.transform.localRotation = Quaternion.RotateTowards(base.transform.localRotation, _GetRotate(direction), limit);
	}

	private Quaternion _GetRotate(Vector2 direction)
	{
		direction.Normalize();
		return (!(Vector2.Dot(direction, baseDirection) > 0.99f)) ? Quaternion.FromToRotation(baseDirection, direction) : Quaternion.identity;
	}

	private void Update()
	{
		Vector3 position = base.transform.position;
		Vector2 direction = position - beforePosition;
		Quaternion quaternion = _GetRotate(direction);
		if (beforePosition != position && base.transform.localRotation != quaternion)
		{
			Quaternion localRotation = base.transform.localRotation;
			Quaternion quaternion2 = _GetRotate(direction);
			float z = localRotation.eulerAngles.z;
			float num = quaternion2.eulerAngles.z;
			if (Mathf.Abs(num - z) > 180f)
			{
				num = Mathf.Sign(num - z) * -360f + num;
			}
			float num3;
			if (limitRotate)
			{
				float num2 = maxRotateDegree * Time.deltaTime;
				num3 = Mathf.Clamp(num, z - num2, z + num2);
			}
			else
			{
				num3 = num;
			}
			AngleGap = num - num3;
			base.transform.localRotation = Quaternion.Euler(0f, 0f, num3);
			beforePosition = position;
		}
		else
		{
			AngleGap = 0f;
		}
	}
}
