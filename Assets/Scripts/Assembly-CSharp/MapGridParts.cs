using UnityEngine;

public class MapGridParts : MonoBehaviour
{
	[SerializeField]
	private TextMeshHelper m_Text;

	public void SetText(string text)
	{
		m_Text.text = text;
	}
}
