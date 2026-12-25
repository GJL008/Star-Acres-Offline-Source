using UnityEngine;

public class FishMover4 : MonoBehaviour
{
	[SerializeField]
	private float speed;

	private Vector3[] points;

	private float length;

	private float t;

	private float loopTime;

	public void Setup(Vector3[] paths)
	{
		points = paths;
		length = iTween.PathLength(points);
		loopTime = length / speed;
	}

	public void Update()
	{
		if (points != null)
		{
			t += Time.deltaTime;
			if (t > loopTime)
			{
				t -= loopTime;
			}
			float value = t / loopTime;
			base.transform.transform.position = iTween.PointOnPath(points, Mathf.Clamp01(value));
		}
	}
}
