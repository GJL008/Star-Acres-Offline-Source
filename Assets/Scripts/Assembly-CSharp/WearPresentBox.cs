using UnityEngine;

public class WearPresentBox : MonoBehaviour
{
	private ItemIconSprite m_Itemsprite;

	public void SetSprite(ItemList item)
	{
		m_Itemsprite.SetSprite(item);
	}
}
