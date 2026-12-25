using UnityEngine;

public class FlowerSeedAnimationManager : MonoBehaviour
{
	private EX2D_AlphaAnimation m_AlphaScript;

	public GameObject m_UICropObj;

	public bool m_IsSetCrops = true;

	public FlowerSeed m_FlowerSeed;

	private void StartAlphaAnimation()
	{
	}

	public void SetUICrops(ItemList item)
	{
		if (m_IsSetCrops)
		{
			GameObject gameObject = Object.Instantiate(m_UICropObj);
			gameObject.transform.parent = UIController.sInstance.m_ShutterIcon;
			Vector3 vector = GameController.sInstance.m_MainCamera.WorldToScreenPoint(base.transform.position);
			gameObject.transform.position = UIController.sInstance.m_UICamera.ScreenToWorldPoint(new Vector3(vector.x, vector.y, 0f));
			gameObject.transform.localPosition = new Vector3(gameObject.transform.localPosition.x, gameObject.transform.localPosition.y, 1f);
			gameObject.GetComponent<UICropAnimation>().SetCropItemSprite(item);
		}
	}
}
