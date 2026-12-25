using UnityEngine;

public class TutorialInit : MonoBehaviour
{
	public Material CurrentMaterial;

	public string AssetName = string.Empty;

	public Texture ResTexture;

	private void Start()
	{
		if (ResTexture == null)
		{
			ResTexture = Resources.Load<Texture>("Tutorial/" + AssetName);
		}
		if (CurrentMaterial != null)
		{
			CurrentMaterial.mainTexture = ResTexture;
		}
	}

	private void OnDestroy()
	{
		if (CurrentMaterial != null)
		{
			CurrentMaterial.mainTexture = null;
		}
		if (ResTexture != null)
		{
			Resources.UnloadAsset(ResTexture);
			ResTexture = null;
		}
	}
}
