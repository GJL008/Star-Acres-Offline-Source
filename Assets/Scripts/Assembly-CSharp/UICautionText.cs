using UnityEngine;

public class UICautionText : MonoBehaviour
{
	public TextMeshHelper m_TextMeshHelper;

	private float m_DeltaTime;

	private Vector3 m_FirstPos = new Vector3(0f, 0f, -40f);

	private Vector3 m_LastPos = new Vector3(0f, 3f, -40f);

	private void Start()
	{
		m_TextMeshHelper = GetComponent<TextMeshHelper>();
	}

	private void Update()
	{
		Animate();
	}

	public void SetParam(string text, Color color, Vector3 pos)
	{
		m_TextMeshHelper.Color = color;
		m_TextMeshHelper.SetText(text);
		m_FirstPos = pos + new Vector3(0f, 0f, -100f);
		base.transform.position = m_FirstPos;
		m_LastPos = new Vector3(m_FirstPos.x, m_FirstPos.y + 100f * base.transform.localScale.x, m_FirstPos.z);
	}

	private void Animate()
	{
		m_DeltaTime += Time.deltaTime / 3f;
		base.transform.position = Vector3.Lerp(m_FirstPos, m_LastPos, m_DeltaTime);
		if (m_DeltaTime > 0.7f)
		{
			float alpha = 1f - (m_DeltaTime - 0.7f) / 0.2f;
			m_TextMeshHelper.SetAlpha(alpha);
		}
		if (m_DeltaTime > 1f)
		{
			Object.Destroy(base.gameObject);
		}
	}
}
