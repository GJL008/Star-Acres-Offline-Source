using UnityEngine;

[ExecuteInEditMode]
public class UICameraScreenPlacement : ScreenPlacement
{
	private new void Awake()
	{
		m_Camera = GameObject.Find("UICamera").GetComponent<Camera>();
		base.Awake();
	}
}
