using UnityEngine;

public class IslandGroup : MonoBehaviour
{
	public Vector2[] positions;

	public Vector2 GetPosition(int i)
	{
		return positions[i] + (Vector2)base.transform.localPosition;
	}
}
