using UnityEngine;

public class BalancoCord : MonoBehaviour
{
	private exSprite cordSprite;

	private float zPosition;

	private float baseY;

	private float baseScaleY;

	public bool isEnable = true;

	[SerializeField]
	private bool isVFlipEnable;

	[SerializeField]
	private float revision = 1f;

	private void Awake()
	{
		_Initialize();
	}

	private void _Initialize()
	{
		cordSprite = GetComponent<exSprite>();
		zPosition = base.transform.localPosition.z;
		baseScaleY = cordSprite.scale.y;
		baseY = cordSprite.height * baseScaleY;
	}

	public void SetPoint(Vector3 begin, Vector3 end)
	{
		if (isEnable)
		{
			if (cordSprite == null)
			{
				_Initialize();
			}
			begin.z = zPosition;
			end.z = zPosition;
			Vector3 localPosition = (begin + end) * 0.5f;
			base.transform.localPosition = localPosition;
			Vector3 vector = end - begin;
			base.transform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(vector.y, vector.x) * 57.29578f - 90f);
			Vector2 scale = cordSprite.scale;
			scale.y = vector.magnitude / baseY * baseScaleY * revision;
			if (isVFlipEnable)
			{
				scale.y *= -1f;
			}
			cordSprite.scale = scale;
		}
	}
}
