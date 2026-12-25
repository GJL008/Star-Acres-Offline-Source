using UnityEngine;

public class BgManager : MonoBehaviour
{
	public GameObject m_Map;

	public Material targetMaterial;

	private Component[] meshFilters;

	private Vector3[] vertices;

	private void Start()
	{
		BgSet();
	}

	private void Update()
	{
	}

	public void BgSet()
	{
		int childCount = m_Map.transform.childCount;
		meshFilters = new Component[childCount];
		for (int i = 0; i < childCount; i++)
		{
			meshFilters[i] = m_Map.transform.GetChild(i);
		}
		CombineInstance[] array = new CombineInstance[meshFilters.Length];
		MeshFilter[] array2 = new MeshFilter[meshFilters.Length];
		for (int j = 0; j < meshFilters.Length; j++)
		{
			array2[j] = meshFilters[j].GetComponent<MeshFilter>();
			array[j].mesh = array2[j].sharedMesh;
			array[j].transform = meshFilters[j].transform.localToWorldMatrix;
			meshFilters[j].gameObject.SetActive(false);
		}
		MonoBehaviour.print(array.Length);
		base.transform.GetComponent<MeshFilter>().mesh = new Mesh();
		base.transform.GetComponent<MeshFilter>().mesh.CombineMeshes(array, true);
		base.transform.gameObject.SetActive(true);
		base.transform.gameObject.GetComponent<Renderer>().material = targetMaterial;
	}
}
