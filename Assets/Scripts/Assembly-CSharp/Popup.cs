using UnityEngine;

public class Popup : MonoBehaviour
{
	[SerializeField]
	private Vector2 cameraMoveOffset;

	private Vector3 showWorldPosition;

	public virtual void OpenByWorldPosition(Vector3 worldPosition, bool isMoveEnable = true)
	{
		if (isMoveEnable)
		{
			GameCamera.MoveHighSpeed((Vector2)worldPosition + cameraMoveOffset);
		}
		showWorldPosition = worldPosition;
		GameObject gameObject = base.gameObject;
		gameObject.SetActive(true);
		gameObject.GetComponent<Animation>().Play("OpenPopUp");
		_UpdatePosition();
	}

	private void _UpdatePosition()
	{
		Vector3 position = GameCamera.Get().WorldToScreenPoint(showWorldPosition);
		Vector3 vector = UICamera.Get().ScreenToWorldPoint(position);
		base.gameObject.transform.position = new Vector3(vector.x, vector.y, base.transform.position.z);
	}

	private void Update()
	{
		_UpdatePosition();
	}

	public bool IsOpened()
	{
		return base.gameObject.activeSelf;
	}

	public virtual void Close()
	{
		base.gameObject.SetActive(false);
	}

	protected virtual void Awake()
	{
		UIController.sInstance.RegisterPopup(this);
	}
}
