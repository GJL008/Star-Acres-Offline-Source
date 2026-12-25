using UnityEngine;

public class RodStatus : MonoBehaviour
{
	private TextMesh m_AttackParamText;

	private TextMesh m_DeffenceParamText;

	private TextMesh m_SpeedParamText;

	private exSpriteBorder m_AttackBorder;

	private exSpriteBorder m_DeffenceBorder;

	private exSpriteBorder m_SpeedBorder;

	private float m_Width;

	public void Init(FishingRodParam.Param param)
	{
		Transform transform = null;
		if (m_AttackParamText == null)
		{
			transform = base.transform.Find("Attack/ParamText");
			if (transform != null)
			{
				m_AttackParamText = transform.GetComponent<TextMesh>();
			}
		}
		if (m_DeffenceParamText == null)
		{
			transform = base.transform.Find("Deffence/ParamText");
			if (transform != null)
			{
				m_DeffenceParamText = transform.GetComponent<TextMesh>();
			}
		}
		if (m_SpeedParamText == null)
		{
			transform = base.transform.Find("Speed/ParamText");
			if (transform != null)
			{
				m_SpeedParamText = transform.GetComponent<TextMesh>();
			}
		}
		if (m_AttackBorder == null)
		{
			transform = base.transform.Find("Attack/Front/Bar/MeterInner");
			if (transform != null)
			{
				m_AttackBorder = transform.GetComponent<exSpriteBorder>();
			}
		}
		if (m_DeffenceBorder == null)
		{
			transform = base.transform.Find("Deffence/Front/Bar/MeterInner");
			if (transform != null)
			{
				m_DeffenceBorder = transform.GetComponent<exSpriteBorder>();
			}
		}
		if (m_SpeedBorder == null)
		{
			transform = base.transform.Find("Speed/Front/Bar/MeterInner");
			if (transform != null)
			{
				m_SpeedBorder = transform.GetComponent<exSpriteBorder>();
			}
			if (m_SpeedBorder != null)
			{
				m_Width = m_SpeedBorder.width;
			}
		}
		if (m_AttackParamText != null)
		{
			m_AttackParamText.text = param.TextAttack.ToString();
		}
		if (m_DeffenceParamText != null)
		{
			m_DeffenceParamText.text = param.TextDeffence.ToString();
		}
		if (m_SpeedParamText != null)
		{
			m_SpeedParamText.text = param.TextSpeed.ToString();
		}
		if (m_AttackBorder != null)
		{
			m_AttackBorder.scale = new Vector2((float)param.TextAttack / 100f, 1f);
		}
		if (m_DeffenceBorder != null)
		{
			m_DeffenceBorder.scale = new Vector2((float)param.TextDeffence / 100f, 1f);
		}
		if (m_SpeedBorder != null)
		{
			m_SpeedBorder.scale = new Vector2((float)param.TextSpeed / 100f, 1f);
		}
	}
}
