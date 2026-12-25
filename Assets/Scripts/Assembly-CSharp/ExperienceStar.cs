using UnityEngine;

public class ExperienceStar : MonoBehaviour
{
	public GameObject m_UIStarObj;

	[EnumProperty("ItemList")]
	public ItemListProperty m_GrowItem = ItemList.WHEAT;

	public bool m_DestroySelfFlag;

	private EX2D_AlphaAnimation m_AlphaScript;

	private void Start()
	{
	}

	private void Update()
	{
		if (m_AlphaScript != null && !m_AlphaScript.IsAnimate())
		{
			SetUIStar();
			m_AlphaScript = null;
			GetComponent<exSprite>().color = Color.white;
			base.gameObject.SetActive(false);
		}
	}

	private void StartAlphaAnimation()
	{
		exSprite component = GetComponent<exSprite>();
		m_AlphaScript = GetComponent<EX2D_AlphaAnimation>();
		m_AlphaScript.SetAnimation(component, EX2D_AlphaAnimation.AnimationType.FADE_OUT, 0.05f);
	}

	public void SetUIStar()
	{
		GameObject gameObject = Object.Instantiate(m_UIStarObj);
		gameObject.transform.parent = UIController.sInstance.m_ExperienceGauge.transform;
		Vector3 vector = GameController.sInstance.m_MainCamera.WorldToScreenPoint(base.transform.position);
		gameObject.transform.position = UIController.sInstance.m_UICamera.ScreenToWorldPoint(new Vector3(vector.x, vector.y, 0f));
		gameObject.transform.localPosition = new Vector3(gameObject.transform.localPosition.x, gameObject.transform.localPosition.y, -6f);
		gameObject.GetComponent<UIExpStarAnimation>().m_AddExpItem = GameController.sInstance.m_ItemList.Param[(int)m_GrowItem].ObjectName;
		gameObject.GetComponent<UIExpStarAnimation>().m_AddExpPoint = GameController.sInstance.m_ItemList.Param[(int)m_GrowItem].ExperiencePoint;
		if (base.transform.parent != null)
		{
			string text = base.transform.parent.name;
			switch (text)
			{
			case "Mole(Clone)":
			case "BigMole(Clone)":
				gameObject.GetComponent<UIExpStarAnimation>().m_AddExpPoint = 1;
				gameObject.GetComponent<UIExpStarAnimation>().m_AddExpItemSpecial = "Animal_" + text;
				break;
			case "Crab(Clone)":
			case "BigCrab(Clone)":
				gameObject.GetComponent<UIExpStarAnimation>().m_AddExpPoint = 2;
				gameObject.GetComponent<UIExpStarAnimation>().m_AddExpItemSpecial = "Animal_" + text;
				break;
			case "Fish(Clone)":
			case "BigFish(Clone)":
				gameObject.GetComponent<UIExpStarAnimation>().m_AddExpPoint = 3;
				gameObject.GetComponent<UIExpStarAnimation>().m_AddExpItemSpecial = "Animal_" + text;
				break;
			}
		}
		if (m_DestroySelfFlag)
		{
			Object.Destroy(base.gameObject);
		}
	}
}
