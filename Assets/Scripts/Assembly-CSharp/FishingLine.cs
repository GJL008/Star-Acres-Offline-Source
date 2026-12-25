using UnityEngine;

public class FishingLine : MonoBehaviour
{
	public enum MODE
	{
		Dangle1 = 0,
		Dangle2 = 1,
		Dangle2To1 = 2,
		Tight = 3
	}

	private LineRenderer lineRenderer;

	private Transform beginTransform;

	private Transform endTransform;

	private Vector3 beginOffset = Vector3.zero;

	private Vector3 endOffset = Vector3.zero;

	private Character chara;

	public MODE Mode = MODE.Tight;

	private MODE beforeMode = MODE.Tight;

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

	public void SetBeginPoint(Transform beginTransform, Vector3 beginOffset)
	{
		this.beginTransform = beginTransform;
		this.beginOffset = beginOffset;
	}

	public void SetEndPoint(Transform endTransform, Vector3 endOffset)
	{
		this.endTransform = endTransform;
		this.endOffset = endOffset;
	}

	public void Setup(Character chara)
	{
		this.chara = chara;
		chara.OnAfterExecuteRoutine -= Sync;
		chara.OnAfterExecuteRoutine += Sync;
		SetActive(true);
	}

	private void OnDestroy()
	{
		chara.OnAfterExecuteRoutine -= Sync;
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
		if (beginTransform == null || endTransform == null)
		{
			return;
		}
		LineRenderer lineRenderer = _GetLineRenderer();
		if (!lineRenderer.enabled)
		{
			return;
		}
		Transform transform = base.transform;
		Vector3 vector = _GetBeginPoint();
		Vector3 vector2 = _GetEndPoint();
		switch (Mode)
		{
		case MODE.Tight:
			lineRenderer.SetVertexCount(2);
			lineRenderer.SetPosition(0, vector);
			lineRenderer.SetPosition(1, vector2);
			break;
		case MODE.Dangle1:
		case MODE.Dangle2:
		case MODE.Dangle2To1:
		{
			Vector3 vector3 = vector;
			Vector3 to = (vector + vector2) * 0.5f;
			float t = 0f;
			float num = dangleParam;
			float num2 = dangle2Param;
			MODE mODE = Mode;
			if (mODE == MODE.Dangle2To1)
			{
				if (beforeMode != MODE.Dangle2To1)
				{
					animeTimeCount = 0f;
					animeTime = (vector2 - vector).magnitude * dangleAnimeTimeParam;
				}
				animeTimeCount += Time.deltaTime;
				float num3 = Mathf.Clamp01(animeTimeCount / animeTime);
				if (num3 < 0.5f)
				{
					num2 = Mathf.Lerp(num2, 1f, num3 * 2f);
					mODE = MODE.Dangle2;
				}
				else
				{
					num = Mathf.Lerp(1f, num, (num3 - 0.5f) * 2f);
					mODE = MODE.Dangle1;
				}
				if (num3 >= 1f)
				{
					Mode = MODE.Dangle1;
				}
			}
			switch (mODE)
			{
			case MODE.Dangle1:
				vector3.y = vector2.y;
				t = num;
				break;
			case MODE.Dangle2:
				vector3.x = vector2.x;
				t = num2;
				break;
			}
			vector3 = Vector3.Lerp(vector3, to, t);
			Bezier2 bezier = new Bezier2(vector, vector3, vector2);
			float num4 = 1f / bezier.GetLength();
			float num5 = 0f;
			int num6 = Mathf.CeilToInt(1f / num4);
			lineRenderer.SetVertexCount(num6 + 1);
			for (int i = 0; i <= num6; i++)
			{
				Vector3 pointAtTime = bezier.GetPointAtTime(Mathf.Clamp01(num5));
				lineRenderer.SetPosition(i, pointAtTime);
				num5 += num4;
			}
			break;
		}
		}
		beforeMode = Mode;
	}
}
