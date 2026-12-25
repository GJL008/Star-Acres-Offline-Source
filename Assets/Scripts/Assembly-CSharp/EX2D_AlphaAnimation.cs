using System.Collections.Generic;
using UnityEngine;

public class EX2D_AlphaAnimation : MonoBehaviour
{
	public enum AnimationType
	{
		NONE = 0,
		FADE_IN = 1,
		FADE_OUT = 2
	}

	public float m_AddTime;

	public List<exSprite> m_SpriteList = new List<exSprite>();

	private float m_DeltaTime;

	private bool m_AnimateFlag;

	private AnimationType m_AnimationType;

	private void Start()
	{
	}

	private void Update()
	{
		if (m_AnimateFlag)
		{
			m_DeltaTime += m_AddTime;
			switch (m_AnimationType)
			{
			case AnimationType.FADE_IN:
				FadeIn();
				break;
			case AnimationType.FADE_OUT:
				FadeOut();
				break;
			}
			if (m_DeltaTime > 1f)
			{
				m_DeltaTime = 0f;
				m_AnimateFlag = false;
				m_AnimationType = AnimationType.NONE;
			}
		}
	}

	public bool IsAnimate()
	{
		return m_AnimateFlag;
	}

	public void SetAnimation(exSprite sprite, AnimationType type, float addTime = 0.01f)
	{
		if (sprite != null && type != AnimationType.NONE)
		{
			m_SpriteList.Clear();
			sprite.gameObject.SetActive(true);
			m_SpriteList.Add(sprite);
			m_AnimationType = type;
			m_AddTime = addTime;
			m_AnimateFlag = true;
		}
	}

	public void SetAnimation(exSprite[] spriteList, AnimationType type, float addTime = 0.01f)
	{
		if (spriteList.Length > 0 && type != AnimationType.NONE)
		{
			m_SpriteList.Clear();
			foreach (exSprite exSprite2 in spriteList)
			{
				exSprite2.gameObject.SetActive(true);
				m_SpriteList.Add(exSprite2);
			}
			m_AnimationType = type;
			m_AddTime = addTime;
			m_AnimateFlag = true;
		}
	}

	public void FadeIn()
	{
		foreach (exSprite sprite in m_SpriteList)
		{
			sprite.color = Color.Lerp(new Color(1f, 1f, 1f, 0f), Color.white, m_DeltaTime);
		}
	}

	public void FadeOut()
	{
		foreach (exSprite sprite in m_SpriteList)
		{
			sprite.color = Color.Lerp(Color.white, new Color(1f, 1f, 1f, 0f), m_DeltaTime);
		}
	}
}
