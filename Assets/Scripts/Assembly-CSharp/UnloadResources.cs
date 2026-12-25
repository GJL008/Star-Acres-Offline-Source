using UnityEngine;

public class UnloadResources : MonoBehaviour
{
	[SerializeField]
	private Object[] targetResources;

	private void OnDestroy()
	{
		Object[] array = targetResources;
		foreach (Object assetToUnload in array)
		{
			Resources.UnloadAsset(assetToUnload);
		}
	}
}
