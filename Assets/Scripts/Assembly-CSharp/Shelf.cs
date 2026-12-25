using UnityEngine;

public class Shelf : MonoBehaviour
{
	[SerializeField]
	private float mergin = 400f;

	private float cameraPositionY;

	private float inCameraSize;

	private bool beforeActive;

	private int beforeChildCount = -1;

	private void Awake()
	{
		Camera camera = UICamera.Get();
		inCameraSize = camera.orthographicSize + mergin;
	}

	private void LateUpdate()
	{
		_SetChildActive(_IsVisiable());
	}

	private bool _IsVisiable()
	{
		float f = base.transform.parent.localPosition.y + base.transform.localPosition.y;
		return Mathf.Abs(f) < inCameraSize;
	}

	private void _SetChildActive(bool active)
	{
		if (active == beforeActive && base.transform.childCount == beforeChildCount)
		{
			return;
		}
		beforeActive = active;
		beforeChildCount = base.transform.childCount;
		foreach (Transform item in base.transform)
		{
			GameObject gameObject = item.gameObject;
			if (gameObject.activeSelf ^ active)
			{
				gameObject.SetActive(active);
			}
		}
	}

	public void ForceSetChildActive()
	{
		beforeActive = false;
		beforeChildCount = 0;
	}
}
