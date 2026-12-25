using UnityEngine;

public class OrderShopPositionManager : MonoBehaviour
{
	public static OrderShopPositionManager sInstance;

	public string[] m_TextureName = new string[3];

	public exSprite m_ThisSprite;

	public exCollisionHelper m_CollisionHelper;

	public GameObject[] m_OptionParts = new GameObject[6];

	public Transform m_Bg;

	public Transform m_Cat;

	public exSprite m_Mat;

	public GameObject m_TutorialCover;

	public MeshCollider m_Collider;

	public GameObject m_waitCharaPrefab;

	public Transform m_dummyMap;

	private Character m_waitChara;

	private Vector3 m_counterPosition;

	private Vector3[] m_ShopBgPosition = new Vector3[6]
	{
		new Vector3(2f, 3.3f, 0.2f),
		new Vector3(2f, 3.3f, 0.2f),
		new Vector3(2f, 3.3f, 0.2f),
		new Vector3(2f, 3.3f, 0.2f),
		new Vector3(2f, 3.3f, 0.2f),
		new Vector3(2f, 3.3f, 0.2f)
	};

	private Vector3[] m_ShopCatPosition = new Vector3[6]
	{
		new Vector3(2.15f, 2.6f, 0.1f),
		new Vector3(2.15f, 2.6f, 0.1f),
		new Vector3(2.15f, 2.75f, 0.1f),
		new Vector3(2.15f, 2.75f, 0.1f),
		new Vector3(2.15f, 2.75f, 0.1f),
		new Vector3(2.15f, 2.75f, 0.1f)
	};

	private Vector3[] m_ShopMatPosition = new Vector3[6]
	{
		new Vector3(3.4f, 0.1f, -1.5f),
		new Vector3(3.4f, 0.1f, -1.5f),
		new Vector3(3.4f, 0.1f, -1.5f),
		new Vector3(3.4f, 0.1f, -1.5f),
		new Vector3(3.4f, 0.1f, -1.5f),
		new Vector3(3.4f, 0.1f, -1.5f)
	};

	private Color[] m_ShopMatColor = new Color[6]
	{
		new Color(0.41f, 0.89f, 0.79f, 1f),
		new Color(1f, 0.416f, 0.133f, 1f),
		new Color(0.96f, 0.65f, 0.06f, 1f),
		new Color(0.431f, 1f, 1f, 1f),
		new Color(0.94f, 0.25f, 0.02f, 1f),
		new Color(0.94f, 0.25f, 0.02f, 1f)
	};

	private void Awake()
	{
		sInstance = this;
		Vector3 localPosition = base.transform.localPosition;
		m_dummyMap.transform.localPosition = -localPosition;
	}

	private void _SetWaitShopCat()
	{
		GameObject gameObject = Object.Instantiate(m_waitCharaPrefab);
		m_waitChara = gameObject.GetComponent<Character>();
		m_waitChara.SetStartState(CharacterState.ShopCat);
		m_waitChara.transform.parent = m_dummyMap;
		m_waitChara.SetPositionByMapID(193);
		m_waitChara.SetOption(CharaOption.Apron);
		m_counterPosition = base.transform.localPosition + m_ShopCatPosition[0];
	}

	private void Update()
	{
	}

	public void GladShopCat()
	{
		if ((bool)m_waitChara)
		{
			m_waitChara.PlayLoopAnime(CharaAnime.GladMute);
		}
	}

	public void ActiveCat()
	{
		m_Cat.gameObject.SetActive(true);
	}

	public void SetShop(bool start = false)
	{
		int num = ((!start) ? ShopLevelController.GetShopLevel() : ((ShopLevelController.GetShopLevel() != -1) ? ShopLevelController.GetMaxShopLevel() : ShopLevelController.GetShopLevel()));
		if (num != -1)
		{
			m_TutorialCover.SetActive(false);
			m_ThisSprite.enabled = true;
			m_Collider.enabled = true;
			m_Bg.gameObject.SetActive(true);
			m_Mat.gameObject.SetActive(true);
			for (int i = 0; i < m_OptionParts.Length; i++)
			{
				m_OptionParts[i].gameObject.SetActive(false);
			}
			if (m_waitChara != null)
			{
				m_Cat.gameObject.SetActive(false);
				m_waitChara.GoShopCounter(m_counterPosition);
			}
			else
			{
				m_Cat.gameObject.SetActive(true);
			}
		}
		else
		{
			m_TutorialCover.SetActive(true);
			m_ThisSprite.enabled = false;
			m_Collider.enabled = false;
			m_Bg.gameObject.SetActive(false);
			m_Cat.gameObject.SetActive(false);
			for (int j = 0; j < m_OptionParts.Length; j++)
			{
				m_OptionParts[j].gameObject.SetActive(false);
			}
			m_Mat.gameObject.SetActive(false);
			if (m_waitChara == null)
			{
				_SetWaitShopCat();
			}
		}
		if (num <= 6 && num != -1)
		{
			string text = string.Empty;
			switch (num)
			{
			case 0:
				text = m_TextureName[0];
				m_Bg.transform.localPosition = m_ShopBgPosition[0];
				m_Cat.transform.localPosition = m_ShopCatPosition[0];
				m_Mat.transform.localPosition = m_ShopMatPosition[0];
				m_Mat.color = m_ShopMatColor[0];
				break;
			case 1:
				text = m_TextureName[0];
				m_Bg.transform.localPosition = m_ShopBgPosition[1];
				m_Cat.transform.localPosition = m_ShopCatPosition[1];
				m_Mat.transform.localPosition = m_ShopMatPosition[1];
				m_Mat.color = m_ShopMatColor[1];
				break;
			case 2:
				text = m_TextureName[1];
				m_Bg.transform.localPosition = m_ShopBgPosition[2];
				m_Cat.transform.localPosition = m_ShopCatPosition[2];
				m_Mat.transform.localPosition = m_ShopMatPosition[2];
				m_Mat.color = m_ShopMatColor[2];
				break;
			case 3:
				text = m_TextureName[1];
				m_Bg.transform.localPosition = m_ShopBgPosition[3];
				m_Cat.transform.localPosition = m_ShopCatPosition[3];
				m_Mat.transform.localPosition = m_ShopMatPosition[3];
				m_Mat.color = m_ShopMatColor[3];
				break;
			case 4:
				text = m_TextureName[2];
				m_Bg.transform.localPosition = m_ShopBgPosition[4];
				m_Cat.transform.localPosition = m_ShopCatPosition[4];
				m_Mat.transform.localPosition = m_ShopMatPosition[4];
				m_Mat.color = m_ShopMatColor[4];
				break;
			case 5:
				text = m_TextureName[2];
				m_Bg.transform.localPosition = m_ShopBgPosition[5];
				m_Cat.transform.localPosition = m_ShopCatPosition[5];
				m_Mat.transform.localPosition = m_ShopMatPosition[5];
				m_Mat.color = m_ShopMatColor[5];
				break;
			}
			m_OptionParts[num].gameObject.SetActive(true);
			ShopLineManager.sInstance.UpformLine();
			m_ThisSprite.SetSprite(m_ThisSprite.atlas, m_ThisSprite.atlas.GetIndexByName(text));
			m_CollisionHelper.autoResizeCollision = true;
			m_CollisionHelper.autoLength = true;
		}
	}
}
