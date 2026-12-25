using UnityEngine;

public class TitleCamera : MonoBehaviour
{
	private static Camera this_;

	public static Camera Get()
	{
		return this_;
	}

	public void Awake()
	{
		this_ = GetComponent<Camera>();
	}

	private void OnDestroy()
	{
		this_ = null;
	}
}
