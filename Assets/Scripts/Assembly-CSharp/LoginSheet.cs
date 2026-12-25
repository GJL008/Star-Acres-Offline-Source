using UnityEngine;

public class LoginSheet : MonoBehaviour
{
	public enum SheetType
	{
		FIRST = 0,
		SECOND = 1,
		THIRD = 2,
		NONE = 3
	}

	public GameObject m_StarObjectsRoot;

	public GameObject m_SheetBase;

	public TextMesh m_SheetNumber;

	public SheetType m_SheetType;

	public Color m_StarColor;

	public Color m_SheetBaseColor;

	public Color m_NumberColor;

	private void Start()
	{
	}

	private void Update()
	{
	}
}
