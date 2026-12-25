using UnityEngine;

public class UIGetItemAnimation : MonoBehaviour
{
	public ItemList m_GrowItem;

	private float m_DeltaTime;

	private float m_AddTime;

	private float m_AddTimeLimit;

	private Vector3 m_UIItemFirstPos;

	public Vector3 m_UICropGoalPos;

	private bool m_DisableFlag;

	private float m_RotateAngle;

	private exSprite m_ThisSprite;

	private Vector2 m_DefaultScale;

	private Vector2 m_GoalScale;

	private exSprite m_ItemOption;

	private exSprite m_BackLight;

	private Transform m_Particle;

	private float m_AddTime_W;

	private void Awake()
	{
		m_ItemOption = base.transform.Find("UIGetItemOption").GetComponent<exSprite>();
		m_BackLight = base.transform.Find("BackLight").GetComponent<exSprite>();
		m_Particle = base.transform.Find("Particle");
	}

	private void Start()
	{
		m_ThisSprite = GetComponent<exSprite>();
		m_DefaultScale = m_ThisSprite.scale;
		m_UIItemFirstPos = base.transform.localPosition;
		m_UICropGoalPos = new Vector3(1f, 3f, 0f);
		m_GoalScale = new Vector2(0.5f, 0.5f);
		m_AddTime = 0.001f;
		m_AddTimeLimit = 0.02f;
		m_AddTime_W = 0.05f;
	}

	private void Update()
	{
		ItemAnimation();
	}

	public void SetItemSprite(ItemList item)
	{
		if (m_ThisSprite == null)
		{
			m_ThisSprite = GetComponent<exSprite>();
		}
		ItemListParam.InnerClass innerClass = GameController.sInstance.m_ItemList.Param[(int)item];
		ItemIconSprite component = GetComponent<ItemIconSprite>();
		if (innerClass.ShopType != ShopType.DECORATION && innerClass.ShopType != ShopType.SEASON && innerClass.ShopType != ShopType.NONSEASON)
		{
			m_RotateAngle = 720f;
			component.SetSprite(item, new Vector2(150f, 150f));
			SetAnchorMiddleCenter();
		}
		else
		{
			m_RotateAngle = 0f;
			Vector2 value = new Vector2(120f, 120f);
			switch (innerClass.DiamondSide)
			{
			case 1:
				value = new Vector2(150f, 150f);
				break;
			case 4:
				value = new Vector2(350f, 350f);
				break;
			case 9:
				value = new Vector2(400f, 400f);
				break;
			case 16:
				value = new Vector2(250f, 250f);
				break;
			}
			component.SetSprite(item, value);
			SetAnchorBottomCenter();
		}
		m_DefaultScale = m_ThisSprite.scale;
	}

	public void WaitAnimation()
	{
		m_DeltaTime += m_AddTime_W;
		base.transform.localPosition = Vector3.Slerp(m_UIItemFirstPos, new Vector3(m_UIItemFirstPos.x - 20f, m_UIItemFirstPos.y - 5f, m_UIItemFirstPos.z), m_DeltaTime);
		if (m_DeltaTime >= 1f)
		{
			m_DeltaTime = 0f;
			m_UIItemFirstPos = base.transform.localPosition;
		}
	}

	public void ItemAnimation()
	{
		if (m_DeltaTime > 0.1f)
		{
			m_AddTime *= 1.3f;
		}
		if (m_AddTime > m_AddTimeLimit)
		{
			m_AddTime = m_AddTimeLimit;
		}
		m_DeltaTime += Time.deltaTime * 1.2f + m_AddTime;
		base.transform.localPosition = Vector3.Slerp(m_UIItemFirstPos, m_UICropGoalPos, m_DeltaTime);
		if (m_RotateAngle > 0f)
		{
			base.transform.localEulerAngles = Vector3.Lerp(Vector3.zero, new Vector3(0f, 0f, m_RotateAngle), m_DeltaTime);
		}
		m_ThisSprite.scale = Vector2.Lerp(m_DefaultScale, m_GoalScale, m_DeltaTime);
		if (m_ItemOption != null)
		{
			m_ItemOption.scale = Vector2.Lerp(m_DefaultScale, m_GoalScale, m_DeltaTime);
		}
		if (m_DeltaTime > 1f && !m_DisableFlag)
		{
			m_DisableFlag = true;
			GetComponent<exSprite>().color = Color.clear;
			if (m_ItemOption != null)
			{
				m_ItemOption.color = Color.clear;
			}
			if (base.transform.parent.GetComponent<Animation>() != null)
			{
				string animation = "StrageIconShake";
				AnimationState animationState = base.transform.parent.GetComponent<Animation>()[animation];
				if (animationState != null)
				{
					base.transform.parent.GetComponent<Animation>().Play(animation);
				}
			}
			EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.BarnEnter);
		}
		else if (m_DeltaTime > 2f)
		{
			m_DeltaTime = 0f;
			DestroyThis();
		}
	}

	private void DestroyThis()
	{
		Object.Destroy(base.gameObject);
	}

	private void SetAnchorBottomCenter()
	{
		m_ThisSprite.anchor = exPlane.Anchor.BotCenter;
		m_BackLight.anchor = exPlane.Anchor.BotCenter;
		m_Particle.transform.localPosition = new Vector3(m_Particle.transform.localPosition.x, 50f, m_Particle.transform.localPosition.z);
	}

	private void SetAnchorMiddleCenter()
	{
		m_ThisSprite.anchor = exPlane.Anchor.MidCenter;
		m_BackLight.anchor = exPlane.Anchor.MidCenter;
		m_Particle.transform.localPosition = new Vector3(m_Particle.transform.localPosition.x, 0f, m_Particle.transform.localPosition.z);
	}

	public void Setup(ItemList item, Transform parent, Vector3 pos, Vector3 localPos)
	{
		base.transform.parent = parent;
		base.transform.position = pos;
		base.transform.localPosition = localPos;
		SetItemSprite(item);
	}
}
