using UnityEngine;

public class TutorialShutter : MonoBehaviour
{
	public GameObject textObject;

	public void EnableTextObject()
	{
		textObject.SetActive(true);
	}

	public void DisableTextObject()
	{
		textObject.SetActive(false);
	}
}
