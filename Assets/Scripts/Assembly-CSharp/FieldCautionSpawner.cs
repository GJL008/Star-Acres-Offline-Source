using UnityEngine;

public class FieldCautionSpawner : MonoBehaviour
{
	private GameObject m_FieldCautionText;

	private void Start()
	{
		m_FieldCautionText = TouchController.sInstance.m_FieldCautionText;
	}

	private void Update()
	{
	}

	public void CreateFieldCaution(Transform hitObj, string text, Color color, int iconCount)
	{
		GameObject gameObject = Object.Instantiate(m_FieldCautionText);
		gameObject.transform.parent = hitObj;
		gameObject.transform.localPosition = new Vector3(0f, 0f, -1f);
		gameObject.GetComponent<FieldText>().SetParam(text, color, iconCount, gameObject.transform.position);
	}

	public void CreateFieldCaution(Transform hitObj, string text, Color color, int iconCount, Vector3 textPos)
	{
		GameObject gameObject = Object.Instantiate(m_FieldCautionText);
		gameObject.transform.parent = hitObj;
		gameObject.transform.position = textPos;
		gameObject.GetComponent<FieldText>().SetParam(text, color, iconCount, textPos);
	}
}
