using UnityEngine;

public class DialogTabJumper : MonoBehaviour
{
	[SerializeField]
	private DialogBase m_TargetDialog;

	[SerializeField]
	private Transform m_TargetTransform;

	[SerializeField]
	private float m_Offset;

	[SerializeField]
	private int m_UnlockLevel;

	[SerializeField]
	private exSprite[] m_Sprites;

	[SerializeField]
	private TextMeshHelper m_Text;

	[SerializeField]
	private float m_DisableAlpha = 125f;

	[SerializeField]
	private float m_EnableAlpha = 255f;

	[SerializeField]
	private BoxCollider m_Collider;

	private int m_CachedCurrentLevel;

	private void Update()
	{
		if (m_CachedCurrentLevel != PlayerController.GetLevel())
		{
			m_CachedCurrentLevel = PlayerController.GetLevel();
			exSprite[] sprites = m_Sprites;
			foreach (exSprite exSprite2 in sprites)
			{
				Color color = exSprite2.color;
				exSprite2.color = ((!IsEnableButton()) ? new Color(color.r, color.g, color.b, m_DisableAlpha / 255f) : new Color(color.r, color.g, color.b, m_EnableAlpha / 255f));
			}
			Color color2 = m_Text.Color;
			m_Text.SetColor((!IsEnableButton()) ? new Color(color2.r, color2.g, color2.b, m_DisableAlpha / 255f) : new Color(color2.r, color2.g, color2.b, 255f));
			m_Collider.enabled = IsEnableButton();
		}
	}

	private void ButtonReleased()
	{
		RequestAutoScroll();
	}

	public void RequestAutoScroll()
	{
		m_TargetDialog.StartAutoScroll(m_TargetTransform.position, m_Offset, () =>
		{
		});
	}

	private bool IsEnableButton()
	{
		return m_UnlockLevel <= PlayerController.GetLevel();
	}
}
