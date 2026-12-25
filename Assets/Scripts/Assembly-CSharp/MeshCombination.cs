using UnityEngine;

public class MeshCombination : MonoBehaviour
{
	public int MeshNum;

	public MeshFilter[] mesh_Renderer;

	public GameObject m_i;

	private void Start()
	{
	}

	private void Update()
	{
		MeshNum++;
	}
}
