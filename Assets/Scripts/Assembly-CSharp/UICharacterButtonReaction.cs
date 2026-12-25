using UnityEngine;

public class UICharacterButtonReaction : MonoBehaviour
{
	public int m_PushCount;

	public void ButtonReleased(ButtonManager iButton)
	{
		m_PushCount++;
	}
}
