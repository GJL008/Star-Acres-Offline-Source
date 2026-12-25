using UnityEngine;

public class NetworkIcon : MonoBehaviour
{
	private const string IconAnimationName = "runFlont";

	public TextMeshHelper m_NetworkingText;

	public exSpriteAnimation m_IconAnimation;

	private void Start()
	{
		m_NetworkingText.SetTextByKeyString("CONNECTING_MESSAGE", false, string.Empty);
	}

	private void Update()
	{
		if (!m_IconAnimation.IsPlaying("runFlont"))
		{
			m_IconAnimation.Play("runFlont");
		}
	}
}
