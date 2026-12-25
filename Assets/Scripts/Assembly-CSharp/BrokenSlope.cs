using UnityEngine;

public class BrokenSlope : MonoBehaviour
{
	[SerializeField]
	private exSprite m_SlopeSprite;

	private void Update()
	{
		if (m_SlopeSprite.color.a == 0f && TutorialController.IsTutorialEnd("FallOfMeteorite"))
		{
			m_SlopeSprite.color = new Color(1f, 1f, 1f, 1f);
		}
	}
}
