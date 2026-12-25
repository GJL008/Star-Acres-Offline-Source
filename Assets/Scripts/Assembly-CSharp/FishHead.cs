using UnityEngine;

public class FishHead : MonoBehaviour
{
	public Fish fish;

	public static FishHead Create(Fish fish, GameObject attachObject)
	{
		FishHead fishHead = attachObject.AddComponent<FishHead>();
		fishHead.fish = fish;
		SphereCollider sphereCollider = attachObject.AddComponent<SphereCollider>();
		sphereCollider.radius = 0.1f;
		sphereCollider.center = new Vector3(0f, -0.15f, 0f);
		Rigidbody rigidbody = attachObject.AddComponent<Rigidbody>();
		rigidbody.useGravity = false;
		rigidbody.isKinematic = true;
		return fishHead;
	}
}
