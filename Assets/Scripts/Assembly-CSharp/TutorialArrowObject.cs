using UnityEngine;

public class TutorialArrowObject : MonoBehaviour
{
	public static bool Show = true;

	public static bool ShowOnShopButton = true;

	public bool OnShopButton;

	public void Reset()
	{
		OnShopButton = false;
	}

	private void Update()
	{
		bool flag = Show;
		if (OnShopButton)
		{
			flag &= ShowOnShopButton;
		}
		GetComponent<Renderer>().enabled = flag;
	}
}
