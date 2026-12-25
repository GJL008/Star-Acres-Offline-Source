using UnityEngine;

public class CatOptionAnimationManager : MonoBehaviour
{
	public exSpriteAnimation m_SpriteAnimation;

	private string m_AnimationType = "wait";

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void SetAnimation()
	{
		if (base.gameObject.activeSelf)
		{
			switch (m_AnimationType)
			{
			case "wait":
				m_SpriteAnimation.Play(base.name + "_waitflont_Animation");
				break;
			}
		}
	}
}
