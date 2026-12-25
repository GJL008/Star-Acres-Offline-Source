using UnityEngine;

[ExecuteInEditMode]
public class SpringView : MonoBehaviour
{
	[SerializeField]
	public GameObject body;

	private DecopartsManager decoparts;

	private float bodyZ;

	private void Start()
	{
		decoparts = GetComponent<DecopartsManager>();
		bodyZ = body.transform.localPosition.z;
	}

	public void SetSpringBodyRotate(float angle)
	{
		body.transform.localEulerAngles = new Vector3(0f, 0f, angle);
	}
}
