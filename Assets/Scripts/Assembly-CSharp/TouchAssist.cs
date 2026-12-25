using UnityEngine;

public class TouchAssist : MonoBehaviour
{
	private void Start()
	{
		Camera camera = null;
		Camera camera2 = null;
		if (TouchController.sInstance != null)
		{
			camera = TouchController.sInstance.m_GameCamera;
		}
		camera2 = GetComponent<Camera>();
		if (camera != null && camera2 != null)
		{
			camera2.orthographicSize = camera.orthographicSize;
		}
	}

	private void Update()
	{
	}
}
