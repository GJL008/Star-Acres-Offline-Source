using UnityEngine;

public class FishAnimalController : MonoBehaviour
{
	public const float anchorOffsetZ = -0.1f;

	private FishAnimalPath[] paths;

	private void Awake()
	{
		paths = GetComponentsInChildren<FishAnimalPath>();
	}

	public Vector3[] GetPath(float moveLength)
	{
		return paths[0].GetPath(moveLength);
	}
}
