using System.Linq;
using UnityEngine;

public class VertecColorController : MonoBehaviour
{
	private Mesh m_Mesh;

	[SerializeField]
	private Color m_Color = Color.white;

	public Color VertexColor
	{
		get
		{
			return m_Color;
		}
	}

	private void Awake()
	{
		m_Mesh = base.gameObject.GetComponent<MeshFilter>().mesh;
	}

	private void Update()
	{
		m_Mesh.colors = Enumerable.Repeat(m_Color, m_Mesh.colors.Length).ToArray();
	}
}
