using UnityEngine;

public class AddToDialogList : MonoBehaviour
{
	private void Awake()
	{
		UIController.AddDialog(base.gameObject);
		base.gameObject.SetActive(false);
	}
}
