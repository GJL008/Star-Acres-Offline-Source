using System;
using UnityEngine;

public class Bikkuri : MonoBehaviour
{
	private object param;

	private Action<object> touched;

	private bool closing;

	public void Open(Action<object> onTouched = null, object param = null)
	{
		this.param = param;
		touched = onTouched;
	}

	public void Close()
	{
		UnityEngine.Object.Destroy(base.gameObject);
	}

	public void Update()
	{
		if (closing && !GetComponent<Animation>().isPlaying)
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	public void Touch()
	{
		if (!closing && touched != null)
		{
			touched(param);
		}
	}
}
