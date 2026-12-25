using UnityEngine;

public class CropsAnimationManager : MonoBehaviour
{
	public Transform m_Harvest;

	private EX2D_AlphaAnimation m_AlphaScript;

	public GameObject m_UICropObj;

	public ItemList m_GrowItem;

	public bool m_IsSetCrops = true;

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void StartAlphaAnimation()
	{
		exSprite component = GetComponent<exSprite>();
		m_AlphaScript = GetComponent<EX2D_AlphaAnimation>();
		m_AlphaScript.SetAnimation(component, EX2D_AlphaAnimation.AnimationType.FADE_OUT, 0.2f);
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
