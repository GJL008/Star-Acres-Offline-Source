using UnityEngine;

[ExecuteInEditMode]
public class CameraSizeSwitch : MonoBehaviour
{
	[SerializeField]
	private float[] switchAspect = new float[1] { 1.34f };

	[SerializeField]
	private float[] cameraSize = new float[2] { 400f, 500f };

	public bool alwaysUpdate;

	private void _Resize()
	{
		Camera component = GetComponent<Camera>();
		if (component == null)
		{
			return;
		}
		float num = (float)component.pixelWidth / (float)component.pixelHeight;
		float orthographicSize = cameraSize[0];
		for (int i = 0; i < switchAspect.Length; i++)
		{
			if (switchAspect[i] < num)
			{
				orthographicSize = cameraSize[i + 1];
			}
		}
		GetComponent<Camera>().orthographicSize = orthographicSize;
	}

	private void Awake()
	{
		_Resize();
	}

	private void Update()
	{
		if (alwaysUpdate)
		{
			_Resize();
		}
	}
}
