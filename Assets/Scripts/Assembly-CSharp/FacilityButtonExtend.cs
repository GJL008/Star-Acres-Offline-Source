using UnityEngine;

public class FacilityButtonExtend : MonoBehaviour
{
	[SerializeField]
	public Color DefaultColor;

	[SerializeField]
	public Vector3 m_DefPos;

	private Vector3 m_DefScale = Vector3.one;

	private Vector3 m_DefRotation;

	private ItemList m_SetItem;

	[SerializeField]
	private float m_IconSizeRate = 0.9f;

	private float m_DefaultIconSizeRate = 0.9f;

	private exSpriteBorder m_Frame;

	private exSpriteBorder m_Bg;

	private exSprite m_ItemSprite;

	private Vector3[] buttonPosition_8 = new Vector3[8]
	{
		new Vector3(-200f, 300f, 0f),
		new Vector3(-70f, 300f, 0f),
		new Vector3(60f, 300f, 0f),
		new Vector3(190f, 300f, 0f),
		new Vector3(-200f, 140f, 0f),
		new Vector3(-70f, 140f, 0f),
		new Vector3(60f, 140f, 0f),
		new Vector3(190f, 140f, 0f)
	};

	private Vector3[] buttonPosition_4 = new Vector3[4]
	{
		new Vector3(-200f, 215f, 0f),
		new Vector3(-70f, 215f, 0f),
		new Vector3(60f, 215f, 0f),
		new Vector3(190f, 215f, 0f)
	};

	private Vector3[] buttonPosition_3 = new Vector3[3]
	{
		new Vector3(-175f, 215f, 0f),
		new Vector3(0f, 215f, 0f),
		new Vector3(175f, 215f, 0f)
	};

	private Vector3[] buttonPosition_2 = new Vector3[2]
	{
		new Vector3(-125f, 215f, 0f),
		new Vector3(125f, 215f, 0f)
	};

	private Vector3[] buttonPosition_1 = new Vector3[1]
	{
		new Vector3(0f, 215f, 0f)
	};

	private Vector3 buttonScale_8 = new Vector2(1f, 1f);

	private Vector3 buttonScale_3 = new Vector2(2f, 2f);

	private Vector3 buttonScale_2 = new Vector2(2.3f, 2.3f);

	private void Awake()
	{
		m_Frame = base.transform.GetComponent<exSpriteBorder>();
		m_Bg = base.transform.Find("Bg").GetComponent<exSpriteBorder>();
		m_ItemSprite = base.transform.Find("Item").GetComponent<exSprite>();
		m_DefaultIconSizeRate = m_IconSizeRate;
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void SetDefaultPos()
	{
		m_DefPos = base.transform.localPosition;
		m_DefScale = base.transform.localScale;
		m_DefRotation = base.transform.localEulerAngles;
		ResetButtonStyle();
	}

	public void SetDefaultPos(int allButtonCount, int buttonNum)
	{
		SetDefaultPos(allButtonCount, buttonNum, m_DefaultIconSizeRate);
	}

	public void SetDefaultPos(int allButtonCount, int buttonNum, float iconSize)
	{
		if (allButtonCount > buttonNum)
		{
			Vector3 defPos;
			Vector2 defScale;
			switch (allButtonCount)
			{
			case 4:
				defPos = buttonPosition_4[buttonNum];
				defScale = buttonScale_8;
				break;
			case 3:
				defPos = buttonPosition_3[buttonNum];
				defScale = buttonScale_3;
				break;
			case 2:
				defPos = buttonPosition_2[buttonNum];
				defScale = buttonScale_2;
				break;
			case 1:
				defPos = buttonPosition_1[buttonNum];
				defScale = buttonScale_2;
				break;
			default:
				defPos = buttonPosition_8[buttonNum];
				defScale = buttonScale_8;
				break;
			}
			m_IconSizeRate = iconSize;
			SetDefScale(defScale);
			m_DefPos = defPos;
			m_DefScale = Vector3.one;
			m_DefRotation = Vector3.zero;
			ResetButtonStyle();
		}
	}

	public void ResetButtonStyle()
	{
		base.transform.localPosition = m_DefPos;
		base.transform.localScale = m_DefScale;
		base.transform.localEulerAngles = m_DefRotation;
	}

	private void SetDefScale(Vector2 buttonScale)
	{
		m_Frame.scale = buttonScale;
		m_Bg.scale = buttonScale;
		m_ItemSprite.scale = buttonScale;
		ItemIconSprite component = m_ItemSprite.GetComponent<ItemIconSprite>();
		if (component != null)
		{
			Vector2 scale = Vector2.Scale(new Vector2(m_Frame.width, m_Frame.height), buttonScale) * m_IconSizeRate;
			component.SetScale(scale);
		}
	}

	public void ButtonSelect()
	{
		GetComponent<Animation>().Play("ButtonSelect");
		base.transform.localPosition = m_DefPos + new Vector3(0f, 0f, -5f);
	}

	public void ButtonUnSelect()
	{
		GetComponent<Animation>().Play("ButtonUnSelect");
		base.transform.localPosition = m_DefPos + new Vector3(0f, 0f, -3f);
	}

	public void SetItem(ItemList item)
	{
		m_SetItem = item;
	}

	public ItemList GetItem()
	{
		return m_SetItem;
	}
}
