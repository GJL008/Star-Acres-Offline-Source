using UnityEngine;

public class HalfTexture : MonoBehaviour
{
	public Camera m_MainCamera;

	private void Start()
	{
		Half();
	}

	private void Update()
	{
	}

	private void Half()
	{
		MeshFilter component = base.gameObject.GetComponent<MeshFilter>();
		Vector2[] uv = new Vector2[4]
		{
			new Vector2(0f, 0f),
			new Vector2(1f, 0f),
			new Vector2(0f, 1f),
			new Vector2(1f, 1f)
		};
		component.mesh.uv = uv;
	}

	private void check()
	{
		if (Input.GetMouseButtonDown(0))
		{
			Vector2 vector = Input.mousePosition;
			Ray ray = m_MainCamera.ScreenPointToRay(Input.mousePosition);
			RaycastHit hitInfo;
			if (Physics.Raycast(ray, out hitInfo))
			{
				MeshFilter component = hitInfo.transform.GetComponent<MeshFilter>();
			}
		}
	}
}
