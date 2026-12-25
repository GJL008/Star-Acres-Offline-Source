using System.Collections.Generic;
using UnityEngine;

public class AccessorySubContentsPosSetter : MonoBehaviour
{
	[SerializeField]
	private List<Vector3> ROW_POSITION;

	[SerializeField]
	private List<Vector3> COL_POSITION;

	[SerializeField]
	private List<TextMeshHelper> m_TextContents;

	[SerializeField]
	private GameObject m_ColorVariationLocater;

	[SerializeField]
	private List<exSprite> m_ColorVariations;

	private bool m_IsColorVariationLocaterActived;

	private void Update()
	{
		if (m_ColorVariationLocater.activeSelf && !m_IsColorVariationLocaterActived)
		{
			m_ColorVariationLocater.transform.localPosition = ROW_POSITION[0];
			m_TextContents[0].transform.localPosition = ROW_POSITION[1];
			m_TextContents[1].transform.localPosition = ROW_POSITION[2];
			m_TextContents[2].gameObject.SetActive(false);
			m_ColorVariations[0].transform.localPosition = COL_POSITION[0];
			m_ColorVariations[1].transform.localPosition = COL_POSITION[1];
			m_ColorVariations[2].transform.localPosition = COL_POSITION[2];
			m_IsColorVariationLocaterActived = true;
		}
		if (!m_ColorVariationLocater.activeSelf && m_IsColorVariationLocaterActived)
		{
			m_TextContents[1].transform.localPosition = ROW_POSITION[0];
			m_TextContents[1].transform.localPosition = ROW_POSITION[1];
			m_TextContents[2].transform.localPosition = ROW_POSITION[2];
			m_TextContents[2].gameObject.SetActive(true);
			m_ColorVariations[0].transform.localPosition = COL_POSITION[0];
			m_ColorVariations[1].transform.localPosition = COL_POSITION[1];
			m_ColorVariations[2].transform.localPosition = COL_POSITION[2];
			m_IsColorVariationLocaterActived = false;
		}
	}
}
