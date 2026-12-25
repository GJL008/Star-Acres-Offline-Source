using UnityEngine;

public class TutorialFishingLine : MonoBehaviour
{
	[SerializeField]
	private Transform beginTransform;

	[SerializeField]
	private Vector3 beginOffset = Vector3.zero;

	[SerializeField]
	private Transform endTransform;

	[SerializeField]
	private Vector3 endOffset = Vector3.zero;

	private LineRenderer lineRenderer;

	private Vector3 beginPoint = Vector3.zero;

	private Vector3 endPoint = Vector3.zero;

	private float animeTime;

	private float animeTimeCount;

	[SerializeField]
	private float dangleParam = 0.3f;

	[SerializeField]
	private float dangle2Param = 0.3f;

	[SerializeField]
	private float dangleAnimeTimeParam = 0.1f;

	private LineRenderer _GetLineRenderer()
	{
		if (lineRenderer == null)
		{
			lineRenderer = GetComponent<LineRenderer>();
		}
		return lineRenderer;
	}

	private void Update()
	{
		Sync();
	}

	public void SetActive(bool active)
	{
		_GetLineRenderer().enabled = active;
	}

	public float GetLength()
	{
		return (_GetBeginPoint() - _GetEndPoint()).magnitude;
	}

	public float GetLength2D()
	{
		Vector2 vector = _GetBeginPoint();
		Vector2 vector2 = _GetEndPoint();
		return (vector2 - vector).magnitude;
	}

	private Vector3 _GetBeginPoint()
	{
		if (beginTransform != null)
		{
			beginPoint = beginTransform.position + beginOffset;
		}
		return beginPoint;
	}

	private Vector3 _GetEndPoint()
	{
		if (endTransform != null)
		{
			endPoint = endTransform.position + endOffset;
		}
		return endPoint;
	}

	private void Sync()
	{
		if (!(beginTransform == null) && !(endTransform == null))
		{
			LineRenderer lineRenderer = _GetLineRenderer();
			if (lineRenderer.enabled)
			{
				Vector3 position = base.transform.position;
				Vector3 position2 = _GetBeginPoint() - position;
				Vector3 position3 = _GetEndPoint() - position;
				lineRenderer.SetVertexCount(2);
				lineRenderer.SetPosition(0, position2);
				lineRenderer.SetPosition(1, position3);
				lineRenderer.SetWidth(10f, 10f);
			}
		}
	}
}
