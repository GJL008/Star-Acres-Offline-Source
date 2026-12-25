using UnityEngine;

public class CatBuildingAnimationManager : MonoBehaviour
{
	public BuildingCoverAnimationManager m_Cover;

	private exSpriteAnimation m_CatAnimation;

	private bool m_AnimationFlag;

	private float m_Timer;

	private Vector3 m_UpPosition = new Vector3(1.7f, 11.8f, -0.05f);

	private Vector3 m_DownPosition = new Vector3(1.7f, 9f, -0.05f);

	private void Awake()
	{
		m_CatAnimation = GetComponent<exSpriteAnimation>();
	}

	private void Update()
	{
		if (m_AnimationFlag)
		{
			CatStartAnimation();
		}
	}

	public void SetAnimationFlag()
	{
		m_AnimationFlag = true;
	}

	public void Turn()
	{
		Vector3 b = new Vector3(-1f, 1f, 1f);
		m_UpPosition = Vector3.Scale(m_UpPosition, b);
		m_DownPosition = Vector3.Scale(m_DownPosition, b);
	}

	public void SetHammerAnimation()
	{
		base.transform.localPosition = m_UpPosition;
		m_Timer = 0f;
		m_AnimationFlag = false;
		HammerAnimation();
	}

	private void CatStartAnimation()
	{
		m_Timer += Time.deltaTime;
		base.transform.localPosition = Vector3.Lerp(m_DownPosition, m_UpPosition, Mathf.Clamp01(m_Timer));
		if (m_Timer > 1f)
		{
			SetHammerAnimation();
		}
	}

	private void HammerAnimation()
	{
		m_CatAnimation.Play("build_1");
		Transform transform = base.transform.Find("Hammer");
		if (transform != null)
		{
			transform.gameObject.SetActive(true);
			base.transform.Find("Hammer").GetComponent<exSpriteAnimation>().Play("hammeLoop");
			transform.GetComponent<exSprite>().HFlip();
		}
		GetComponent<exSprite>().HFlip();
	}

	private void Hit()
	{
		m_Cover.AnimateChildren(m_Cover.transform);
	}
}
