using UnityEngine;

public class FishPath : MonoBehaviour
{
	[SerializeField]
	public Vector3[] Points = new Vector3[0];

	private Vector3[] path;

	private Vector3 beforePosition = Vector3.zero;

	public Vector3[] GetPath()
	{
		_ResetPosition();
		return path;
	}

	private void _ResetPosition()
	{
		Vector3 position = base.transform.position;
		if (path == null)
		{
			path = new Vector3[Points.Length];
		}
		else if (beforePosition == position)
		{
			return;
		}
		beforePosition = position;
		for (int i = 0; i < Points.Length; i++)
		{
			path[i] = position + Points[i];
		}
	}
}
