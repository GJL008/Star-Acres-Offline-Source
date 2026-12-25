using System.Collections.Generic;
using UnityEngine;

public class MeshCombination2 : MonoBehaviour
{
	public Material targetMaterial;

	public GameObject m_Map;

	private Component[] meshFilters;

	private Vector3[] vertices;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void Test1()
	{
		List<Texture2D> list = new List<Texture2D>();
		MeshRenderer[] componentsInChildren = base.gameObject.GetComponentsInChildren<MeshRenderer>();
		MeshRenderer[] array = componentsInChildren;
		foreach (MeshRenderer meshRenderer in array)
		{
			Material material = meshRenderer.material;
			list.Add(material.mainTexture as Texture2D);
		}
		Texture2D texture2D = new Texture2D(1024, 1024);
		Rect[] array2 = texture2D.PackTextures(list.ToArray(), 0, 1024, true);
		Material material2 = new Material(componentsInChildren[0].material);
		material2.mainTexture = texture2D;
		Dictionary<string, Rect> dictionary = new Dictionary<string, Rect>();
		for (int j = 0; j < componentsInChildren.Length; j++)
		{
			dictionary.Add(componentsInChildren[j].material.mainTexture.name, array2[j]);
		}
		MeshRenderer[] array3 = componentsInChildren;
		foreach (MeshRenderer meshRenderer2 in array3)
		{
			Rect rect = dictionary[meshRenderer2.material.mainTexture.name];
			meshRenderer2.material = material2;
			MeshFilter component = meshRenderer2.gameObject.GetComponent<MeshFilter>();
			Mesh mesh = component.mesh;
			Vector2[] array4 = new Vector2[mesh.uv.Length];
			for (int l = 0; l < array4.Length; l++)
			{
				array4[l] = mesh.uv[l];
			}
			for (int m = 0; m < array4.Length; m++)
			{
				array4[m].x = Mathf.Lerp(rect.xMin, rect.xMax, array4[m].x % 2f);
				array4[m].y = Mathf.Lerp(rect.yMin, rect.yMax, array4[m].y % 2f);
			}
			mesh.uv = array4;
		}
	}

	public void Test2()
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
		MonoBehaviour.print(base.transform);
	}
}
