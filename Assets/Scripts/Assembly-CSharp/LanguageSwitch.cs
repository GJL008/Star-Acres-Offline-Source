using UnityEngine;

public class LanguageSwitch : MonoBehaviour
{
	[SerializeField]
	private GameObject ObjectJP;

	[SerializeField]
	private GameObject ObjectEN;

	[SerializeField]
	private GameObject ObjectCN;

	[SerializeField]
	private GameObject ObjectKR;

	[HideInInspector]
	private GameObject CurrentLanguageObject;

	private void Awake()
	{
		GameObject[] array = new GameObject[4] { ObjectJP, ObjectEN, ObjectKR, ObjectCN };
		int languageIndex = (int)Property.LanguageIndex;
		for (int i = 0; i < array.Length; i++)
		{
			if (!(array[i] == null))
			{
				array[i].SetActive(i == languageIndex);
				if (i == languageIndex)
				{
					CurrentLanguageObject = array[i];
				}
			}
		}
	}
}
