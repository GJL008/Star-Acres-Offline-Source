using UnityEngine;

public class FishBlock : MonoBehaviour
{
	private void OnTriggerEnter(Collider collider)
	{
		FishHead component = collider.gameObject.GetComponent<FishHead>();
		if (!(component == null))
		{
			component.fish.CollideBlock();
		}
	}
}
