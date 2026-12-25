using UnityEngine;

public class SimpleTapObject : MonoBehaviour
{
	[SerializeField]
	public GameObject targetObject;

	[SerializeField]
	public string touchStart;

	[SerializeField]
	public string touching;

	[SerializeField]
	public string touchEnd;

	private void _Callback(string method)
	{
		if (!(targetObject == null) && !string.IsNullOrEmpty(method))
		{
			targetObject.SendMessage(method, base.gameObject);
		}
	}

	public void TouchStart()
	{
		_Callback(touchStart);
	}

	public void Touching()
	{
		_Callback(touching);
	}

	public void TouchEnd()
	{
		_Callback(touchEnd);
	}
}
