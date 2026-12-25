using UnityEngine;

public class UINamePlate : MonoBehaviour
{
	public float POS_OFFSET = 170f;

	public TextMeshHelper m_NName;

	private Character m_Character;

	private Transform m_cacheTrans;

	private void Awake()
	{
		m_cacheTrans = base.transform;
	}

	private void Reset()
	{
		m_NName = base.transform.Find("NamePlate/Name").GetComponent<TextMeshHelper>();
		m_Character = null;
	}

	public void SetUpUI(Character character)
	{
		m_Character = character;
		SetNameText();
	}

	public void ButtonPressed(ButtonManager iButton)
	{
		switch (iButton.name)
		{
		case "ClosetButton":
			if (m_Character != null)
			{
				Transform amuseTransform = GameController.GetAmuseTransform(ItemList.ACCESSORYSHOP.ToString());
				if (amuseTransform != null)
				{
					UIController.OpenDialogAccessoryShop(m_Character);
					CatController.Amuse(amuseTransform.gameObject, m_Character);
					UIController.AllPopUpClose();
					GameCamera.MoveHighSpeed(amuseTransform.transform.position + Vector3.up * 3.8f);
				}
			}
			break;
		}
	}

	private void LateUpdate()
	{
		if (m_Character != null && m_cacheTrans != null && UICamera.Get() != null && GameCamera.Get() != null)
		{
			Vector3 position = GameCamera.Get().WorldToScreenPoint(m_Character.transform.position);
			Vector3 vector = UICamera.Get().ScreenToWorldPoint(position);
			m_cacheTrans.position = new Vector3(vector.x, vector.y, m_cacheTrans.position.z) + Vector3.up * (POS_OFFSET * (8f / GameCamera.Get().orthographicSize));
		}
	}

	private void SetNameText()
	{
		m_NName.SetText(m_Character.m_NName);
		m_NName.GetComponent<TextMesh>().characterSize = ((m_Character.m_NName.Length <= 6) ? 10f : 6.5f);
	}
}
