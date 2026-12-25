using UnityEngine;

public class StartActive : MonoBehaviour
{
	private void Start()
	{
		Transform transform = base.transform.Find("Bg");
		if (transform != null)
		{
			transform.gameObject.SetActive(true);
		}
	}
}
